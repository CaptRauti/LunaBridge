#include "pch.h"
#include "Undocumented.h"
#include "Tools.h"
#include "EnumNames.h"
#include "MFTools.h"
#include "FrameGenerator.h"
#include "VcamLog.h"

#include <mutex>

namespace
{
	// Drehung des Luna-Bildes in Grad. Vorgabe 180: die Kamera liefert das Bild
	// kopfüber. C:\ProgramData\LunaBridge/rotation.txt (eine Zahl) ueberschreibt
	// den Wert ohne Neubau.
	float RingRotationDegrees()
	{
		static std::once_flag once;
		static float value = 0.0f;
		std::call_once(once, [] {
			FILE* file = nullptr;
			if (0 == fopen_s(&file, "C:\\ProgramData\\LunaBridge/rotation.txt", "r") && file)
			{
				float degrees = 0.0f;
				if (1 == fscanf_s(file, "%f", &degrees))
					value = degrees;
				fclose(file);
			}
			VcamLog("Generate: Ring-Drehung %g Grad", value);
		});
		return value;
	}
}

void FrameGenerator::InvalidateRenderTargetResources()
{
	// Eine D2D-Bitmap ist an die Factory ihres Render-Targets gebunden. Wird der
	// Render-Target ersetzt (typisch: SetD3DManager liefert NACH MediaStream::Start
	// einen DXGI-RT nach), gehoert die alte Bitmap zu einer anderen Factory. Ein
	// DrawBitmap damit endet in D2DERR_WRONG_FACTORY (0x88990012), EndDraw schlaegt
	// fehl, die Zeichnung wird verworfen und die Kamera liefert nur das flache
	// Clear-Bild (gemessen 2026-11-27: mean 29 statt 84). Deshalb: beim RT-Wechsel
	// alles RT-Gebundene verwerfen und im naechsten Frame neu anlegen lassen.
	_ringBitmap.reset();
	_ringBitmapWidth = 0;
	_ringBitmapHeight = 0;
}

HRESULT FrameGenerator::EnsureRenderTarget(UINT width, UINT height)
{
	if (_renderTarget && _width == width && _height == height)
	{
		// Der Render-Target steht schon (typisch: der D3D-Pfad hat ihn gesetzt).
		// Frueher wurde hier bei jedem MediaStream::Start ein neuer WIC-RT samt
		// eigener Factory gebaut und damit die GPU-Kette des Frame-Servers verworfen.
		_prevTime = MFGetSystemTime();
		_frame = 0;
		return S_OK;
	}

	InvalidateRenderTargetResources();

	if (!HasD3DManager())
	{
		// create a D2D1 render target from WIC bitmap
		wil::com_ptr_nothrow<ID2D1Factory> d2d1Factory;
		RETURN_IF_FAILED(D2D1CreateFactory(D2D1_FACTORY_TYPE_MULTI_THREADED, IID_PPV_ARGS(&d2d1Factory)));

		wil::com_ptr_nothrow<IWICImagingFactory> wicFactory;
		RETURN_IF_FAILED(CoCreateInstance(CLSID_WICImagingFactory, nullptr, CLSCTX_ALL, IID_PPV_ARGS(&wicFactory)));

		RETURN_IF_FAILED(wicFactory->CreateBitmap(width, height, GUID_WICPixelFormat32bppPBGRA, WICBitmapCacheOnDemand, &_bitmap));

		D2D1_RENDER_TARGET_PROPERTIES props{};
		props.pixelFormat.format = DXGI_FORMAT_B8G8R8A8_UNORM;
		props.pixelFormat.alphaMode = D2D1_ALPHA_MODE_PREMULTIPLIED;
		RETURN_IF_FAILED(d2d1Factory->CreateWicBitmapRenderTarget(_bitmap.get(), props, &_renderTarget));

		RETURN_IF_FAILED(CreateRenderTargetResources(width, height));
	}

	_prevTime = MFGetSystemTime();
	_frame = 0;
	return S_OK;
}

const bool FrameGenerator::HasD3DManager() const
{
	return _texture != nullptr;
}

HRESULT FrameGenerator::SetD3DManager(IUnknown* manager, UINT width, UINT height)
{
	RETURN_HR_IF_NULL(E_POINTER, manager);
	RETURN_HR_IF(E_INVALIDARG, !width || !height);

	// Der neue DXGI-Render-Target bringt eine neue D2D-Factory mit: alles, was am
	// alten RT haengt, muss vorher weg (sonst D2DERR_WRONG_FACTORY beim Zeichnen).
	InvalidateRenderTargetResources();

	RETURN_IF_FAILED(manager->QueryInterface(&_dxgiManager));
	RETURN_IF_FAILED(_dxgiManager->OpenDeviceHandle(&_deviceHandle));

	wil::com_ptr_nothrow<ID3D11Device> device;
	RETURN_IF_FAILED(_dxgiManager->GetVideoService(_deviceHandle, IID_PPV_ARGS(&device)));

	// create a texture/surface to write
	CD3D11_TEXTURE2D_DESC desc
	(
		DXGI_FORMAT_B8G8R8A8_UNORM,
		width,
		height,
		1,
		1,
		D3D11_BIND_SHADER_RESOURCE | D3D11_BIND_RENDER_TARGET
	);
	RETURN_IF_FAILED(device->CreateTexture2D(&desc, nullptr, &_texture));
	wil::com_ptr_nothrow<IDXGISurface> surface;
	RETURN_IF_FAILED(_texture.copy_to(&surface));

	// create a D2D1 render target from 2D GPU surface
	wil::com_ptr_nothrow<ID2D1Factory> d2d1Factory;
	RETURN_IF_FAILED(D2D1CreateFactory(D2D1_FACTORY_TYPE_MULTI_THREADED, IID_PPV_ARGS(&d2d1Factory)));

	auto props = D2D1::RenderTargetProperties
	(
		D2D1_RENDER_TARGET_TYPE_DEFAULT,
		D2D1::PixelFormat(DXGI_FORMAT_UNKNOWN, D2D1_ALPHA_MODE_PREMULTIPLIED)
	);
	RETURN_IF_FAILED(d2d1Factory->CreateDxgiSurfaceRenderTarget(surface.get(), props, &_renderTarget));

	RETURN_IF_FAILED(CreateRenderTargetResources(width, height));

	// create GPU RGB => NV12 converter
	RETURN_IF_FAILED(CoCreateInstance(CLSID_VideoProcessorMFT, nullptr, CLSCTX_ALL, IID_PPV_ARGS(&_converter)));

	wil::com_ptr_nothrow<IMFAttributes> atts;
	RETURN_IF_FAILED(_converter->GetAttributes(&atts));
	TraceMFAttributes(atts.get(), L"VideoProcessorMFT");

	MFT_OUTPUT_STREAM_INFO info{};
	RETURN_IF_FAILED(_converter->GetOutputStreamInfo(0, &info));
	WINTRACE(L"FrameGenerator::SetD3DManager CLSID_VideoProcessorMFT flags:0x%08X size:%u alignment:%u", info.dwFlags, info.cbSize, info.cbAlignment);

	wil::com_ptr_nothrow<IMFMediaType> inputType;
	RETURN_IF_FAILED(MFCreateMediaType(&inputType));
	inputType->SetGUID(MF_MT_MAJOR_TYPE, MFMediaType_Video);
	inputType->SetGUID(MF_MT_SUBTYPE, MFVideoFormat_RGB32);
	MFSetAttributeSize(inputType.get(), MF_MT_FRAME_SIZE, width, height);
	RETURN_IF_FAILED(_converter->SetInputType(0, inputType.get(), 0));

	wil::com_ptr_nothrow<IMFMediaType> outputType;
	RETURN_IF_FAILED(MFCreateMediaType(&outputType));
	outputType->SetGUID(MF_MT_MAJOR_TYPE, MFMediaType_Video);
	outputType->SetGUID(MF_MT_SUBTYPE, MFVideoFormat_NV12);
	MFSetAttributeSize(outputType.get(), MF_MT_FRAME_SIZE, width, height);
	RETURN_IF_FAILED(_converter->SetOutputType(0, outputType.get(), 0));

	// make sure the video processor works on GPU
	RETURN_IF_FAILED(_converter->ProcessMessage(MFT_MESSAGE_SET_D3D_MANAGER, (ULONG_PTR)manager));
	return S_OK;
}

// common to CPU & GPU
HRESULT FrameGenerator::CreateRenderTargetResources(UINT width, UINT height)
{
	assert(_renderTarget);
	RETURN_IF_FAILED(_renderTarget->CreateSolidColorBrush(D2D1::ColorF(1, 1, 1, 1), &_whiteBrush));

	RETURN_IF_FAILED(DWriteCreateFactory(DWRITE_FACTORY_TYPE_SHARED, __uuidof(IDWriteFactory), (IUnknown**)&_dwrite));
	RETURN_IF_FAILED(_dwrite->CreateTextFormat(L"Segoe UI", nullptr, DWRITE_FONT_WEIGHT_NORMAL, DWRITE_FONT_STYLE_NORMAL, DWRITE_FONT_STRETCH_NORMAL, 40, L"", &_textFormat));
	RETURN_IF_FAILED(_textFormat->SetParagraphAlignment(DWRITE_PARAGRAPH_ALIGNMENT_CENTER));
	RETURN_IF_FAILED(_textFormat->SetTextAlignment(DWRITE_TEXT_ALIGNMENT_CENTER));
	_width = width;
	_height = height;
	return S_OK;
}

// NV12 -> BGRA (BT.709 limited range). Uebernommen aus
// LunaBridgeVirtualCam.cpp, damit beide Endpunkte denselben Ring gleich darstellen.
static void Nv12ToBgra(const unsigned char* nv12, int w, int h, int stride, unsigned char* bgra)
{
	const int yPlane = stride * h;
	for (int y = 0; y < h; y++)
	{
		const unsigned char* yRow = nv12 + (size_t)y * stride;
		const unsigned char* cRow = nv12 + yPlane + (size_t)(y / 2) * stride;
		unsigned char* out = bgra + (size_t)y * w * 4;
		for (int x = 0; x < w; x++)
		{
			const int Y = yRow[x];
			const int U = cRow[(x / 2) * 2] - 128;
			const int V = cRow[(x / 2) * 2 + 1] - 128;
			int c = Y - 16;
			if (c < 0) c = 0;
			const int r = (298 * c + 459 * V + 128) >> 8;
			const int g = (298 * c - 55 * U - 136 * V + 128) >> 8;
			const int b = (298 * c + 541 * U + 128) >> 8;
			out[x * 4 + 0] = (unsigned char)(b < 0 ? 0 : b > 255 ? 255 : b);
			out[x * 4 + 1] = (unsigned char)(g < 0 ? 0 : g > 255 ? 255 : g);
			out[x * 4 + 2] = (unsigned char)(r < 0 ? 0 : r > 255 ? 255 : r);
			out[x * 4 + 3] = 255;
		}
	}
}

HRESULT FrameGenerator::EnsureRingBitmap(UINT width, UINT height)
{
	RETURN_HR_IF_NULL(E_UNEXPECTED, _renderTarget);
	if (_ringBitmap && _ringBitmapWidth == width && _ringBitmapHeight == height)
		return S_OK;

	_ringBitmap.reset();

	const auto props = D2D1::BitmapProperties(
		D2D1::PixelFormat(DXGI_FORMAT_B8G8R8A8_UNORM, D2D1_ALPHA_MODE_IGNORE));

	RETURN_IF_FAILED(_renderTarget->CreateBitmap(D2D1::SizeU(width, height), nullptr, 0, props, &_ringBitmap));
	_ringBitmapWidth = width;
	_ringBitmapHeight = height;
	return S_OK;
}

HRESULT FrameGenerator::Generate(IMFSample* sample, REFGUID format, IMFSample** outSample)
{
	RETURN_HR_IF_NULL(E_POINTER, sample);
	RETURN_HR_IF_NULL(E_POINTER, outSample);
	*outSample = nullptr;

	// Vorrang: echte Luna-Frames aus dem Shared-Memory-Ring. Ohne laufenden Dienst
	// bzw. ohne publizierten Frame faellt die Funktion auf das Testmuster zurueck,
	// damit die Kamera auch ohne Kamera-Signal ein Bild liefert.
	//
	// Wichtig: die Pixel werden als D2D-Bitmap auf den vorhandenen Render-Target
	// gezeichnet, statt den Puffer des Allocators zu ersetzen. Ein ersetzter
	// System-Speicher-Puffer bricht die D3D-Kette des Frame-Servers
	// (MF_E_HW_MFT_FAILED_START_STREAMING, gemessen 2026-11-27).
	bool haveRing = false;
	{
		int ringWidth = 0, ringHeight = 0, ringStride = 0;
		if (_ring.ReadFrame(_ringScratch, ringWidth, ringHeight, ringStride) &&
			ringHeight > 0 && ringStride >= ringWidth)
		{
			const size_t bgraSize = (size_t)ringWidth * (size_t)ringHeight * 4;
			if (_ringBgra.size() < bgraSize)
				_ringBgra.resize(bgraSize);

			Nv12ToBgra(_ringScratch.data(), ringWidth, ringHeight, ringStride, _ringBgra.data());

			const HRESULT hrBitmap = EnsureRingBitmap((UINT)ringWidth, (UINT)ringHeight);
			HRESULT hrCopy = E_FAIL;
			if (SUCCEEDED(hrBitmap) && _ringBitmap)
				hrCopy = _ringBitmap->CopyFromMemory(nullptr, _ringBgra.data(), (UINT32)ringWidth * 4);
			if (FAILED(hrCopy))
			{
				// Neu aufbauen lassen — die Bitmap kann an einen ersetzten RT gebunden sein.
				_ringBitmap.reset();
				_ringBitmapWidth = 0;
				_ringBitmapHeight = 0;
			}

			if (SUCCEEDED(hrBitmap) && SUCCEEDED(hrCopy))
			{
				haveRing = true;
				_ringFrames++;
				if (_ringFrames == 1)
				{
					VcamLog("Generate: Ring-Bild aktiv (%dx%d stride=%d) -> %S",
						ringWidth, ringHeight, ringStride, GUID_ToStringW(format).c_str());
					WINTRACE(L"FrameGenerator: erster Ring-Frame %dx%d stride:%d -> %s",
						ringWidth, ringHeight, ringStride, GUID_ToStringW(format).c_str());
				}
			}
			else
			{
				static bool loggedBitmapFail = false;
				if (!loggedBitmapFail)
				{
					loggedBitmapFail = true;
					VcamLog("Generate: Ring-Daten vorhanden, aber Bitmap/Copy scheitert "
						"(EnsureRingBitmap hr=0x%08X, CopyFromMemory hr=0x%08X, renderTarget=%s, %dx%d)",
						(unsigned)hrBitmap, (unsigned)hrCopy, _renderTarget ? "ja" : "nein", ringWidth, ringHeight);
				}
			}
		}
		else
		{
			static bool loggedNoRing = false;
			if (!loggedNoRing)
			{
				loggedNoRing = true;
				VcamLog("Generate: kein Ring-Frame (ReadFrame liefert false)");
			}
		}
	}

	// render something on image common to CPU & GPU
	if (_renderTarget && _textFormat && _dwrite && _whiteBrush)
	{
		_renderTarget->BeginDraw();
		_renderTarget->Clear(D2D1::ColorF(0, 0, 1, 1));

		if (haveRing)
		{
			// Echtes Luna-Bild formatfuellend (D2D skaliert, falls die Geometrie abweicht).
			static bool loggedDrawRing = false;
			if (!loggedDrawRing)
			{
				loggedDrawRing = true;
				VcamLog("Generate: zeichne Ring-Bild (%dx%d)", _width, _height);
			}
			// Die Luna-Quelle liefert das Bild um 180 Grad gedreht (Gimbal-Montage).
			// Ueber C:\ProgramData\LunaBridge\rotation.txt (eine Zahl in Grad) auch
			// ohne Neubau justierbar.
			const float rotation = RingRotationDegrees();
			if (rotation != 0.0f)
			{
				_renderTarget->SetTransform(D2D1::Matrix3x2F::Rotation(rotation,
					D2D1::Point2F((FLOAT)_width / 2.0f, (FLOAT)_height / 2.0f)));
			}
			_renderTarget->DrawBitmap(_ringBitmap.get(), D2D1::RectF(0.0f, 0.0f, (FLOAT)_width, (FLOAT)_height), 1.0f, D2D1_BITMAP_INTERPOLATION_MODE_LINEAR);
			if (rotation != 0.0f)
				_renderTarget->SetTransform(D2D1::Matrix3x2F::Identity());
		}
		else
		{
			static bool loggedDrawPattern = false;
			if (!loggedDrawPattern)
			{
				loggedDrawPattern = true;
				VcamLog("Generate: zeichne Testmuster");
			}

		// draw some HSL blocks
		const float divisor = 20;
		for (UINT i = 0; i < _width / divisor; i++)
		{
			for (UINT j = 0; j < _height / divisor; j++)
			{
				wil::com_ptr_nothrow<ID2D1SolidColorBrush> brush;
				auto color = HSL2RGB((float)i / (_height / divisor), 1, ((float)j / (_width / divisor)));
				RETURN_IF_FAILED(_renderTarget->CreateSolidColorBrush(color, &brush));
				_renderTarget->FillRectangle(D2D1::Rect(i * divisor, j * divisor, (i + 1) * divisor, (j + 1) * divisor), brush.get());
			}
		}

		auto radius = divisor * 2;
		const float padding = 1;
		_renderTarget->DrawEllipse(D2D1::Ellipse(D2D1::Point2F(radius + padding, radius + padding), radius, radius), _whiteBrush.get());
		_renderTarget->DrawEllipse(D2D1::Ellipse(D2D1::Point2F(radius + padding, _height - radius - padding), radius, radius), _whiteBrush.get());
		_renderTarget->DrawEllipse(D2D1::Ellipse(D2D1::Point2F(_width - radius - padding, radius + padding), radius, radius), _whiteBrush.get());
		_renderTarget->DrawEllipse(D2D1::Ellipse(D2D1::Point2F(_width - radius - padding, _height - radius - padding), radius, radius), _whiteBrush.get());
		_renderTarget->DrawRectangle(D2D1::Rect(radius, radius, _width - radius, _height - radius), _whiteBrush.get());

		// draw resolution at center
		// note: we could optimize here and compute layout only once if text doesn't change (depending on the font, etc.)
		wchar_t text[127];
		wchar_t fmt[15];
		if (format == MFVideoFormat_NV12)
		{
			if (HasD3DManager())
			{
				lstrcpy(fmt, L"NV12 (GPU)");
			}
			else
			{
				lstrcpy(fmt, L"NV12 (CPU)");
			}
		}
		else
		{
			if (HasD3DManager())
			{
				lstrcpy(fmt, L"RGB32 (GPU)");
			}
			else
			{
				lstrcpy(fmt, L"RGB32 (CPU)");
			}
		}

#define FRAMES_FOR_FPS 60 // number of frames to wait to compute fps from last measure
#define NS_PER_MS 10000
#define MS_PER_S 1000

		if (!_fps || !(_frame % FRAMES_FOR_FPS))
		{
			auto time = MFGetSystemTime();
			_fps = (UINT)(MS_PER_S * NS_PER_MS * FRAMES_FOR_FPS / (time - _prevTime));
			_prevTime = time;
		}

		auto len = wsprintf(text, L"Format: %s\nFrame#: %I64i\nFps: %u\nResolution: %u x %u", fmt, _frame, _fps, _width, _height);

		wil::com_ptr_nothrow<IDWriteTextLayout> layout;
		RETURN_IF_FAILED(_dwrite->CreateTextLayout(text, len, _textFormat.get(), (FLOAT)_width, (FLOAT)_height, &layout));

		_renderTarget->DrawTextLayout(D2D1::Point2F(0, 0), layout.get(), _whiteBrush.get());
		_patternFrames++;

		} // Ende Testmuster (kein Ring-Frame vorhanden)

		const HRESULT hrEndDraw = _renderTarget->EndDraw();
		if (FAILED(hrEndDraw))
		{
			_endDrawFailures++;
			if (1 == _endDrawFailures)
			{
				// Einmal pro Fehlerserie die Ring-Bitmap verwerfen: sie kann an einen
				// ersetzten Render-Target (andere Factory) gebunden sein und wird dann
				// gegen den aktuellen neu angelegt — Heilung ohne Neustart des Wirts.
				_ringBitmap.reset();
				_ringBitmapWidth = 0;
				_ringBitmapHeight = 0;
			}
			if (_endDrawFailures <= 3 || 0 == (_endDrawFailures % 300))
			{
				VcamLog("Generate: EndDraw fehlgeschlagen hr=0x%08X (#%llu, Ring-Frames %llu, Testmuster %llu)",
					(unsigned)hrEndDraw, _endDrawFailures, _ringFrames, _patternFrames);
			}
		}
		else if (_endDrawFailures)
		{
			VcamLog("Generate: EndDraw wieder ok (%llu Fehlversuche uebersprungen)", _endDrawFailures);
			_endDrawFailures = 0;
		}
	}

	// build a sample using either D3D/DXGI (GPU) or WIC (CPU)
	wil::com_ptr_nothrow<IMFMediaBuffer> mediaBuffer;
	if (HasD3DManager())
	{
		// remove all existing buffers
		RETURN_IF_FAILED(sample->RemoveAllBuffers());

		// create a buffer from this and add to sample
		RETURN_IF_FAILED(MFCreateDXGISurfaceBuffer(__uuidof(ID3D11Texture2D), _texture.get(), 0, 0, &mediaBuffer));
		RETURN_IF_FAILED(sample->AddBuffer(mediaBuffer.get()));

		// if we're on GPU & format is not RGB, convert using GPU
		if (format == MFVideoFormat_NV12)
		{
			assert(_converter);
			RETURN_IF_FAILED(_converter->ProcessInput(0, sample, 0));

			// let converter build the sample for us, note it works because we gave it the D3DManager
			MFT_OUTPUT_DATA_BUFFER buffer = {};
			DWORD status = 0;
			RETURN_IF_FAILED(_converter->ProcessOutput(0, 1, &buffer, &status));
			*outSample = buffer.pSample;
		}
		else
		{
			sample->AddRef();
			*outSample = sample;
		}

		_frame++;
		return S_OK;
	}

	RETURN_IF_FAILED(sample->GetBufferByIndex(0, &mediaBuffer));
	wil::com_ptr_nothrow<IMF2DBuffer2> buffer2D;
	BYTE* scanline;
	LONG pitch;
	BYTE* start;
	DWORD length;
	RETURN_IF_FAILED(mediaBuffer->QueryInterface(IID_PPV_ARGS(&buffer2D)));
	RETURN_IF_FAILED(buffer2D->Lock2DSize(MF2DBuffer_LockFlags_Write, &scanline, &pitch, &start, &length));

	wil::com_ptr_nothrow<IWICBitmapLock> lock;
	auto hr = _bitmap->Lock(nullptr, WICBitmapLockRead, &lock);
	// now we're using regular COM macros because we want to be sure to unlock (or we could use try/catch)
	if (SUCCEEDED(hr))
	{
		UINT w, h;
		hr = lock->GetSize(&w, &h);
		if (SUCCEEDED(hr))
		{
			UINT wicStride;
			hr = lock->GetStride(&wicStride);
			if (SUCCEEDED(hr))
			{
				UINT wicSize;
				WICInProcPointer wicPointer;
				hr = lock->GetDataPointer(&wicSize, &wicPointer);
				if (SUCCEEDED(hr))
				{
					WINTRACE(L"WIC stride:%u WIC size:%u MF pitch:%u MF length:%u frame:%u format:%s", wicStride, wicSize, pitch, length, _frame, GUID_ToStringW(format).c_str());
					if (format == MFVideoFormat_NV12)
					{
						// note we could use MF's converter too
						hr = RGB32ToNV12(wicPointer, wicSize, wicStride, w, h, scanline, length, pitch);
					}
					else
					{
						hr = (wicSize != length || wicStride != pitch) ? E_FAIL : S_OK;
						if (SUCCEEDED(hr))
						{
							if (assert_true(wicPointer)) // WIC annotation is currently wrong on GetDataPointer wicPointer arg
							{
								CopyMemory(scanline, wicPointer, length);
							}
						}
					}

					if (SUCCEEDED(hr))
					{
						_frame++;
						sample->AddRef();
						*outSample = sample;
					}
				}
			}
		}
		lock.reset();
	}

	buffer2D->Unlock2D();
	return hr;
}
