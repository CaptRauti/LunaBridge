#include "pch.h"
#include "Undocumented.h"
#include "Tools.h"
#include "EnumNames.h"
#include "MFTools.h"
#include "FrameGenerator.h"
#include "VcamLog.h"
#include "MediaStream.h"
#include "MediaSource.h"

// Geometrie-Vorgabe aus der Dienst-Konfiguration. Der Dienst schreibt sie vor dem
// Start der Kamera unter HKLM\SOFTWARE\LunaBridge\Rings\<Ringname>; sie ist damit
// auch dann bekannt, wenn der Ring (noch) nicht offen ist. Das ist wichtig, weil
// der Kamera-Frame-Server die Formate beim Anlegen seiner Geraetesitzung einmalig
// uebernimmt und spaeter nicht mehr nachfragt.
static bool ReadConfiguredGeometry(PCWSTR ringBaseName, UINT* width, UINT* height)
{
	if (ringBaseName == nullptr || *ringBaseName == L'\0' || width == nullptr || height == nullptr)
	{
		return false;
	}

	std::wstring key = L"SOFTWARE\\LunaBridge\\Rings\\";
	key += ringBaseName;

	DWORD value = 0;
	DWORD size = sizeof(value);
	if (RegGetValueW(HKEY_LOCAL_MACHINE, key.c_str(), L"Width", RRF_RT_REG_DWORD,
		nullptr, &value, &size) != ERROR_SUCCESS || value == 0)
	{
		return false;
	}
	UINT w = (UINT)value;

	size = sizeof(value);
	if (RegGetValueW(HKEY_LOCAL_MACHINE, key.c_str(), L"Height", RRF_RT_REG_DWORD,
		nullptr, &value, &size) != ERROR_SUCCESS || value == 0)
	{
		return false;
	}

	*width = w;
	*height = (UINT)value;
	return true;
}


HRESULT MediaStream::Initialize(IMFMediaSource* source, int index, const wchar_t* ringBaseName)
{
	RETURN_HR_IF_NULL(E_POINTER, source);
	_source = source;
	_index = index;

	// Welchen Shared-Memory-Ring liest dieser Stream? Der Name kommt vom
	// Quell-CLSID (siehe dllmain.cpp), damit zwei Kameras getrennte Ringe lesen.
	if (ringBaseName != nullptr && *ringBaseName != L'\0')
	{
		_generator.Ring().SetRingBaseName(ringBaseName);
	}
	VcamLog("MediaStream[%d]: Ring '%S'", index, _generator.Ring().RingBaseName().c_str());

	RETURN_IF_FAILED(SetGUID(MF_DEVICESTREAM_STREAM_CATEGORY, PINNAME_VIDEO_CAPTURE));
	RETURN_IF_FAILED(SetUINT32(MF_DEVICESTREAM_STREAM_ID, index));
	RETURN_IF_FAILED(SetUINT32(MF_DEVICESTREAM_FRAMESERVER_SHARED, 1));
	RETURN_IF_FAILED(SetUINT32(MF_DEVICESTREAM_ATTRIBUTE_FRAMESOURCE_TYPES, MFFrameSourceTypes::MFFrameSourceTypes_Color));

	RETURN_IF_FAILED(MFCreateEventQueue(&_queue));

	// 1 hier auf 2 setzen erzwingt RGB32 als einzigen Typ.
	auto types = wil::make_unique_cotaskmem_array<wil::com_ptr_nothrow<IMFMediaType>>(2);

	// Geometrie: der Ring-Header ist die Wahrheit. Der Dienst skaliert mit
	// --width/--height; Medientyp, Bitrate und Render-Target richten sich danach,
	// damit die Ring-Frames ohne Skalierung durchgehen (und ein per Upscaling
	// vergroesserter Ring nicht mehr am festen 1280x720-Format scheitert).
	{
		int gw = 0, gh = 0, gs = 0;
		if (_generator.Ring().TryGetGeometry(gw, gh, gs))
		{
			_cols = (UINT)gw;
			_rows = (UINT)gh;
			VcamLog("MediaStream[%d]: ring geometry %dx%d (stride %d) -> media types", _index, gw, gh, gs);
		}
		else
		{
			// Kein Ring (mehr) offen: die Geometrie aus der Dienst-Konfiguration
			// lesen, die der Dienst vor dem Start der Kamera unter
			// HKLM\SOFTWARE\LunaBridge\Rings\<Ringname> ablegt. Ohne diesen Wert
			// faellt der Stream auf 1280x720 zurueck, und der Kamera-Frame-Server
			// friert diese Groesse in seiner Geraetesitzung ein: die Kamera bleibt
			// dann dauerhaft 720p, auch wenn der Ring spaeter 1920x1080 liefert
			// (Symptom 2026-12-05: 'LunaBridge 2' meldete 720p, 'LunaBridge' 1080p).
			UINT configuredWidth = 0, configuredHeight = 0;
			if (ReadConfiguredGeometry(_generator.Ring().RingBaseName().c_str(),
			                           &configuredWidth, &configuredHeight))
			{
				_cols = configuredWidth;
				_rows = configuredHeight;
				VcamLog("MediaStream[%d]: no ring geometry yet -> configured %ux%u", _index, _cols, _rows);
			}
			else
			{
				VcamLog("MediaStream[%d]: no ring geometry yet -> advertising default %ux%u",
					_index, _cols, _rows);
			}
		}
	}

	// NV12 zuerst: das ist das Format des Rings und damit der kopierfreie Hauptweg.
	wil::com_ptr_nothrow<IMFMediaType> nv12Type;
	RETURN_IF_FAILED(MFCreateMediaType(&nv12Type));
	nv12Type->SetGUID(MF_MT_MAJOR_TYPE, MFMediaType_Video);
	nv12Type->SetGUID(MF_MT_SUBTYPE, MFVideoFormat_NV12);
	nv12Type->SetUINT32(MF_MT_INTERLACE_MODE, MFVideoInterlace_Progressive);
	nv12Type->SetUINT32(MF_MT_ALL_SAMPLES_INDEPENDENT, TRUE);
	MFSetAttributeSize(nv12Type.get(), MF_MT_FRAME_SIZE, _cols, _rows);
	nv12Type->SetUINT32(MF_MT_DEFAULT_STRIDE, (UINT)(_cols * 1.5));
	MFSetAttributeRatio(nv12Type.get(), MF_MT_FRAME_RATE, 30, 1);
	// frame size * pixel bit size * framerate
	auto bitrate = (uint32_t)(_cols * 1.5 * _rows * 8 * 30);
	nv12Type->SetUINT32(MF_MT_AVG_BITRATE, bitrate);
	MFSetAttributeRatio(nv12Type.get(), MF_MT_PIXEL_ASPECT_RATIO, 1, 1);
	types[0] = nv12Type.detach();

	if (types.size() > 1)
	{
		// RGB32 als Alternative fuer Konsumenten, die kein NV12 annehmen.
		wil::com_ptr_nothrow<IMFMediaType> rgbType;
		RETURN_IF_FAILED(MFCreateMediaType(&rgbType));
		rgbType->SetGUID(MF_MT_MAJOR_TYPE, MFMediaType_Video);
		rgbType->SetGUID(MF_MT_SUBTYPE, MFVideoFormat_RGB32);
		MFSetAttributeSize(rgbType.get(), MF_MT_FRAME_SIZE, _cols, _rows);
		rgbType->SetUINT32(MF_MT_DEFAULT_STRIDE, _cols * 4);
		rgbType->SetUINT32(MF_MT_INTERLACE_MODE, MFVideoInterlace_Progressive);
		rgbType->SetUINT32(MF_MT_ALL_SAMPLES_INDEPENDENT, TRUE);
		MFSetAttributeRatio(rgbType.get(), MF_MT_FRAME_RATE, 30, 1);
		bitrate = (uint32_t)(_cols * _rows * 4 * 8 * 30);
		rgbType->SetUINT32(MF_MT_AVG_BITRATE, bitrate);
		MFSetAttributeRatio(rgbType.get(), MF_MT_PIXEL_ASPECT_RATIO, 1, 1);
		types[1] = rgbType.detach();
	}

	RETURN_IF_FAILED_MSG(MFCreateStreamDescriptor(_index, (DWORD)types.size(), types.get(), &_descriptor), "MFCreateStreamDescriptor failed");

	wil::com_ptr_nothrow<IMFMediaTypeHandler> handler;
	RETURN_IF_FAILED(_descriptor->GetMediaTypeHandler(&handler));
	TraceMFAttributes(handler.get(), L"MediaTypeHandler");
	RETURN_IF_FAILED(handler->SetCurrentMediaType(types[0]));

	return S_OK;
}

HRESULT MediaStream::Start(IMFMediaType* type)
{
	RETURN_HR_IF(MF_E_SHUTDOWN, !_queue || !_allocator);

	if (type)
	{
		RETURN_IF_FAILED(type->GetGUID(MF_MT_SUBTYPE, &_format));
		WINTRACE(L"MediaStream::Start format: %s", GUID_ToStringW(_format).c_str());
		UINT32 fw = 0, fh = 0;
		MFGetAttributeSize(type, MF_MT_FRAME_SIZE, &fw, &fh);
		// Der ausgehandelte Typ ist die bindende Geometrie: er stammt aus unserem
		// Stream-Descriptor (also aus dem Ring-Header) oder von einem Konsumenten,
		// der bewusst etwas anderes gewaehlt hat. Danach richtet sich das
		// Render-Target.
		if (fw != 0 && fh != 0)
		{
			_cols = fw;
			_rows = fh;
		}
		VcamLog("MediaStream::Start format=%S  %ux%u  intermediate buffer from ring: %s",
			GUID_ToStringW(_format).c_str(), fw, fh, _generator.RingFramesSeen() ? "yes" : "not yet");
	}

	// at this point, set D3D manager may have not been called
	// so we want to create a D2D1 renter target anyway
	RETURN_IF_FAILED(_generator.EnsureRenderTarget(_cols, _rows));

	RETURN_IF_FAILED(_allocator->InitializeSampleAllocator(10, type));
	RETURN_IF_FAILED(_queue->QueueEventParamVar(MEStreamStarted, GUID_NULL, S_OK, nullptr));
	_state = MF_STREAM_STATE_RUNNING;
	return S_OK;
}

HRESULT MediaStream::Stop()
{
	RETURN_HR_IF(MF_E_SHUTDOWN, !_queue || !_allocator);

	RETURN_IF_FAILED(_allocator->UninitializeSampleAllocator());
	RETURN_IF_FAILED(_queue->QueueEventParamVar(MEStreamStopped, GUID_NULL, S_OK, nullptr));
	_state = MF_STREAM_STATE_STOPPED;
	return S_OK;
}

MFSampleAllocatorUsage MediaStream::GetAllocatorUsage()
{
	return MFSampleAllocatorUsage_UsesProvidedAllocator;
}

HRESULT MediaStream::SetAllocator(IUnknown* allocator)
{
	RETURN_HR_IF_NULL(E_POINTER, allocator);
	_allocator.reset();
	RETURN_HR(allocator->QueryInterface(&_allocator));
}

HRESULT MediaStream::SetD3DManager(IUnknown* manager)
{
	RETURN_HR_IF_NULL(E_POINTER, manager);

	// comment these 2 lines to force CPU usage
	VcamLog("MediaStream::SetD3DManager -> D3D path active (samples arrive as D3D texture)");
	RETURN_IF_FAILED(_allocator->SetDirectXManager(manager));
	RETURN_IF_FAILED(_generator.SetD3DManager(manager, _cols, _rows));
	return S_OK;
}

void MediaStream::Shutdown()
{
	if (_queue)
	{
		LOG_IF_FAILED_MSG(_queue->Shutdown(), "Queue shutdown failed");
		_queue.reset();
	}

	_descriptor.reset();
	_source.reset();
	_attributes.reset();
}

// IMFMediaEventGenerator
STDMETHODIMP MediaStream::BeginGetEvent(IMFAsyncCallback* pCallback, IUnknown* punkState)
{
	//WINTRACE(L"MediaSource::BeginGetEvent");
	winrt::slim_lock_guard lock(_lock);
	RETURN_HR_IF(MF_E_SHUTDOWN, !_queue);

	RETURN_IF_FAILED(_queue->BeginGetEvent(pCallback, punkState));
	return S_OK;
}

STDMETHODIMP MediaStream::EndGetEvent(IMFAsyncResult* pResult, IMFMediaEvent** ppEvent)
{
	//WINTRACE(L"MediaStream::EndGetEvent");
	RETURN_HR_IF_NULL(E_POINTER, ppEvent);
	*ppEvent = nullptr;
	winrt::slim_lock_guard lock(_lock);
	RETURN_HR_IF(MF_E_SHUTDOWN, !_queue);

	RETURN_IF_FAILED(_queue->EndGetEvent(pResult, ppEvent));
	return S_OK;
}

STDMETHODIMP MediaStream::GetEvent(DWORD dwFlags, IMFMediaEvent** ppEvent)
{
	WINTRACE(L"MediaStream::GetEvent");
	RETURN_HR_IF_NULL(E_POINTER, ppEvent);
	*ppEvent = nullptr;
	winrt::slim_lock_guard lock(_lock);
	RETURN_HR_IF(MF_E_SHUTDOWN, !_queue);

	RETURN_IF_FAILED(_queue->GetEvent(dwFlags, ppEvent));
	return S_OK;
}

STDMETHODIMP MediaStream::QueueEvent(MediaEventType met, REFGUID guidExtendedType, HRESULT hrStatus, const PROPVARIANT* pvValue)
{
	WINTRACE(L"MediaStream::QueueEvent");
	winrt::slim_lock_guard lock(_lock);
	RETURN_HR_IF(MF_E_SHUTDOWN, !_queue);

	RETURN_IF_FAILED(_queue->QueueEventParamVar(met, guidExtendedType, hrStatus, pvValue));
	return S_OK;
}

// IMFMediaStream
STDMETHODIMP MediaStream::GetMediaSource(IMFMediaSource** ppMediaSource)
{
	WINTRACE(L"MediaSource::GetMediaSource");
	RETURN_HR_IF_NULL(E_POINTER, ppMediaSource);
	*ppMediaSource = nullptr;
	RETURN_HR_IF(MF_E_SHUTDOWN, !_source);

	RETURN_IF_FAILED(_source.copy_to(ppMediaSource));
	return S_OK;
}

STDMETHODIMP MediaStream::GetStreamDescriptor(IMFStreamDescriptor** ppStreamDescriptor)
{
	WINTRACE(L"MediaStream::GetStreamDescriptor");
	RETURN_HR_IF_NULL(E_POINTER, ppStreamDescriptor);
	*ppStreamDescriptor = nullptr;
	winrt::slim_lock_guard lock(_lock);
	RETURN_HR_IF(MF_E_SHUTDOWN, !_descriptor);

	RETURN_IF_FAILED(_descriptor.copy_to(ppStreamDescriptor));
	return S_OK;
}

STDMETHODIMP MediaStream::RequestSample(IUnknown* pToken)
{
	//WINTRACE(L"MediaStream::RequestSample pToken:%p", pToken);
	winrt::slim_lock_guard lock(_lock);
	RETURN_HR_IF(MF_E_SHUTDOWN, !_allocator || !_queue);

	wil::com_ptr_nothrow<IMFSample> sample;
	const HRESULT hrAllocate = _allocator->AllocateSample(&sample);
	if (FAILED(hrAllocate))
	{
		VcamLog("RequestSample: AllocateSample hr=0x%08X", (unsigned)hrAllocate);
		return hrAllocate;
	}
	RETURN_IF_FAILED(sample->SetSampleTime(MFGetSystemTime()));
	RETURN_IF_FAILED(sample->SetSampleDuration(333333));

	// generate frame
	wil::com_ptr_nothrow<IMFSample> outSample;
	const HRESULT hrGenerate = _generator.Generate(sample.get(), _format, &outSample);
	if (FAILED(hrGenerate))
	{
		VcamLog("RequestSample: Generate hr=0x%08X", (unsigned)hrGenerate);
		return hrGenerate;
	}

	if (pToken)
	{
		RETURN_IF_FAILED(outSample->SetUnknown(MFSampleExtension_Token, pToken));
	}
	RETURN_IF_FAILED(_queue->QueueEventParamUnk(MEMediaSample, GUID_NULL, S_OK, outSample.get()));
	return S_OK;
}

// IMFMediaStream2
STDMETHODIMP MediaStream::SetStreamState(MF_STREAM_STATE value)
{
	WINTRACE(L"MediaStream::SetStreamState current:%u value:%u", _state, value);
	if (_state = value)
		return S_OK;
	switch (value)
	{
	case MF_STREAM_STATE_PAUSED:
		if (_state != MF_STREAM_STATE_RUNNING)
			RETURN_HR(MF_E_INVALID_STATE_TRANSITION);

		_state = value;
		break;

	case MF_STREAM_STATE_RUNNING:
		RETURN_IF_FAILED(Start(nullptr));
		break;

	case MF_STREAM_STATE_STOPPED:
		RETURN_IF_FAILED(Stop());
		break;

	default:
		RETURN_HR(MF_E_INVALID_STATE_TRANSITION);
		break;
	}
	return S_OK;
}

STDMETHODIMP MediaStream::GetStreamState(MF_STREAM_STATE* value)
{
	WINTRACE(L"MediaStream::GetStreamState state:%u", _state);
	RETURN_HR_IF_NULL(E_POINTER, value);
	*value = _state;
	return S_OK;
}

// IKsControl
STDMETHODIMP_(NTSTATUS) MediaStream::KsProperty(PKSPROPERTY property, ULONG length, LPVOID data, ULONG dataLength, ULONG* bytesReturned)
{
	WINTRACE(L"MediaStream::KsProperty len:%u data:%p dataLength:%u", length, data, dataLength);
	RETURN_HR_IF_NULL(E_POINTER, property);
	RETURN_HR_IF_NULL(E_POINTER, bytesReturned);
	winrt::slim_lock_guard lock(_lock);

	WINTRACE(L"MediaStream::KsProperty prop:%s", PKSIDENTIFIER_ToString(property, length).c_str());

	return HRESULT_FROM_WIN32(ERROR_SET_NOT_FOUND);
}

STDMETHODIMP_(NTSTATUS) MediaStream::KsMethod(PKSMETHOD method, ULONG length, LPVOID data, ULONG dataLength, ULONG* bytesReturned)
{
	WINTRACE(L"MediaStream::KsMethod len:%u data:%p dataLength:%u", length, data, dataLength);
	RETURN_HR_IF_NULL(E_POINTER, method);
	RETURN_HR_IF_NULL(E_POINTER, bytesReturned);
	winrt::slim_lock_guard lock(_lock);

	WINTRACE(L"MediaStream::KsMethod method:%s", PKSIDENTIFIER_ToString(method, length).c_str());

	return HRESULT_FROM_WIN32(ERROR_SET_NOT_FOUND);
}

STDMETHODIMP_(NTSTATUS) MediaStream::KsEvent(PKSEVENT evt, ULONG length, LPVOID data, ULONG dataLength, ULONG* bytesReturned)
{
	WINTRACE(L"MediaStream::KsEvent evt:%p len:%u data:%p dataLength:%u", evt, length, data, dataLength);
	RETURN_HR_IF_NULL(E_POINTER, bytesReturned);
	winrt::slim_lock_guard lock(_lock);

	WINTRACE(L"MediaStream::KsEvent event:%s", PKSIDENTIFIER_ToString(evt, length).c_str());
	return HRESULT_FROM_WIN32(ERROR_SET_NOT_FOUND);
}
