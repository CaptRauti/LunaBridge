#pragma once

#include "RingFrameSource.h"

class FrameGenerator
{
	UINT _width;
	UINT _height;
	ULONGLONG _frame;
	MFTIME _prevTime;
	UINT _fps;
	HANDLE _deviceHandle;
	wil::com_ptr_nothrow<ID3D11Texture2D> _texture;
	wil::com_ptr_nothrow<ID2D1RenderTarget> _renderTarget;
	wil::com_ptr_nothrow<ID2D1SolidColorBrush> _whiteBrush;
	wil::com_ptr_nothrow<IDWriteTextFormat> _textFormat;
	wil::com_ptr_nothrow<IDWriteFactory> _dwrite;
	wil::com_ptr_nothrow<IMFTransform> _converter;
	wil::com_ptr_nothrow<IWICBitmap> _bitmap;
	wil::com_ptr_nothrow<IMFDXGIDeviceManager> _dxgiManager;

	// Echte Luna-Frames aus dem Shared-Memory-Ring (Vorrang vor dem Testmuster)
	RingFrameSource _ring;
	std::vector<unsigned char> _ringScratch;
	std::vector<unsigned char> _ringBgra;
	wil::com_ptr_nothrow<ID2D1Bitmap> _ringBitmap;
	UINT _ringBitmapWidth;
	UINT _ringBitmapHeight;
	unsigned long long _ringFrames;
	unsigned long long _patternFrames;

	// Legt die D2D-Bitmap fuer das Ring-Bild an (bzw. neu bei Geometriewechsel).
	HRESULT EnsureRingBitmap(UINT width, UINT height);

	// Verwirft alles, was an den aktuellen Render-Target gebunden ist (Ring-Bitmap).
	void InvalidateRenderTargetResources();
	unsigned long long _endDrawFailures;

	HRESULT CreateRenderTargetResources(UINT width, UINT height);

public:
	FrameGenerator() :
		_width(0),
		_height(0),
		_frame(0),
		_fps(0),
		_deviceHandle(nullptr),
		_ringBitmapWidth(0),
		_ringBitmapHeight(0),
		_ringFrames(0),
		_patternFrames(0),
		_endDrawFailures(0),
		_prevTime(MFGetSystemTime())
	{

	}

	~FrameGenerator()
	{
		if (_dxgiManager && _deviceHandle)
		{
			auto hr = _dxgiManager->CloseDeviceHandle(_deviceHandle); // don't report error at that point
			if (FAILED(hr))
			{
				WINTRACE(L"FrameGenerator CloseDeviceHandle: 0x%08X", hr);
			}
		}
	}

	HRESULT SetD3DManager(IUnknown* manager, UINT width, UINT height);
	const bool HasD3DManager() const;
	HRESULT EnsureRenderTarget(UINT width, UINT height);
	HRESULT Generate(IMFSample* sample, REFGUID format, IMFSample** outSample);

	// Zugriff auf den Ringleser, damit der Aufrufer den Ringnamen pro Instanz
	// setzen kann (zwei Quell-CLSIDs => zwei Ringe, siehe dllmain.cpp: kSources[]).
	RingFrameSource& Ring() { return _ring; }

	// Diagnose: wie viele Frames kamen aus dem Ring bzw. aus dem Testmuster?
	unsigned long long RingFramesSeen() const { return _ringFrames; }
	unsigned long long PatternFramesSeen() const { return _patternFrames; }
};