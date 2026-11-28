//---------------------------------------------------------------------------
// LunaBridge virtual camera — DirectShow source filter.
//
// Publishes the NV12 frames that lunabridge-service writes into the
// "LunaBridgeFrames" shared-memory ring as a video capture device, so that
// OBS, Zoom, Teams, ffmpeg, ... can select "LunaBridge Virtual Camera".
//
// Registered under CLSID_VideoInputDeviceCategory.
//---------------------------------------------------------------------------

#include <initguid.h>
#include <streams.h>
#include <dvdmedia.h>
#include <stdio.h>
#include <string.h>
#include <vector>
#include <string>
#include <mutex>
#include <stdarg.h>

#pragma comment(lib, "winmm.lib")

// Der Filter laeuft im Client-Prozess (OBS, Teams, ffmpeg ...); Fehler dort
// waeren sonst unsichtbar. Eine eigene Logdatei pro Prozess, im Share-Modus
// "Lesen erlaubt", bleibt auch waehrend des Schreibens lesbar.
namespace
{
    const char* const kLogDir = "C:/ProgramData/LunaBridge";

    FILE* LogFile()
    {
        static FILE* file = nullptr;
        static bool tried = false;
        if (!tried)
        {
            tried = true;
            CreateDirectoryA(kLogDir, nullptr);
            char path[MAX_PATH] = {};
            sprintf_s(path, "%s/vcam_%lu.log", kLogDir, GetCurrentProcessId());
            file = _fsopen(path, "w", _SH_DENYNO);
            if (!file)
            {
                char tmp[MAX_PATH] = {};
                if (GetTempPathA(MAX_PATH, tmp))
                {
                    sprintf_s(path, "%svcam_%lu.log", tmp, GetCurrentProcessId());
                    file = _fsopen(path, "w", _SH_DENYNO);
                }
            }
        }
        return file;
    }

    void CamLog(const char* format, ...)
    {
        FILE* file = LogFile();
        if (!file) return;
        SYSTEMTIME st{};
        GetLocalTime(&st);
        fprintf(file, "[%02d:%02d:%02d.%03d] ", st.wHour, st.wMinute, st.wSecond, st.wMilliseconds);
        va_list args;
        va_start(args, format);
        vfprintf(file, format, args);
        va_end(args);
        fputc('\n', file);
        fflush(file);
    }

    // Der Ring liefert das Bild bereits aufrecht (vom Betreiber bestaetigt:
    // OBS war vor der Drehung richtig). Vorgabe daher 0; wer die Kamera
    // kopfüber montiert, setzt C:/ProgramData/LunaBridge/rotation.txt auf 180.
    // Unterstuetzt werden 0 und 180 Grad.
    float ReadRotationDegrees()
    {
        static std::once_flag once;
        static float value = 0.0f;
        std::call_once(once, [] {
            FILE* file = nullptr;
            if (0 == fopen_s(&file, "C:/ProgramData/LunaBridge/rotation.txt", "r") && file)
            {
                float degrees = 0.0f;
                if (1 == fscanf_s(file, "%f", &degrees))
                    value = degrees;
                fclose(file);
            }
            CamLog("Bilddrehung: %g Grad", value);
        });
        return value;
    }

    // 180-Grad-Drehung in NV12: Y-Ebene zeilen- und spaltenweise spiegeln; die
    // Chroma-Paare wandern an die gespiegelte Position, U bleibt vor V.
    void RotateNv12_180(const unsigned char* src, unsigned char* dst, int width, int height, int stride)
    {
        for (int y = 0; y < height; ++y)
        {
            const unsigned char* srcRow = src + (size_t)(height - 1 - y) * stride;
            unsigned char* dstRow = dst + (size_t)y * stride;
            for (int x = 0; x < width; ++x)
                dstRow[x] = srcRow[width - 1 - x];
        }

        const size_t yPlane = (size_t)stride * height;
        const int pairsPerRow = width / 2;
        for (int y = 0; y < height / 2; ++y)
        {
            const unsigned char* srcRow = src + yPlane + (size_t)(height / 2 - 1 - y) * stride;
            unsigned char* dstRow = dst + yPlane + (size_t)y * stride;
            for (int p = 0; p < pairsPerRow; ++p)
            {
                dstRow[p * 2]     = srcRow[(pairsPerRow - 1 - p) * 2];
                dstRow[p * 2 + 1] = srcRow[(pairsPerRow - 1 - p) * 2 + 1];
            }
        }
    }
}

extern HINSTANCE g_hInst; // defined in baseclasses dllentry.cpp

// {7C1B5A10-9F3E-4A11-9D6B-2A1122334455}
DEFINE_GUID(CLSID_LunaBridgeVirtualCam,
    0x7c1b5a10, 0x9f3e, 0x4a11, 0x9d, 0x6b, 0x2a, 0x11, 0x22, 0x33, 0x44, 0x55);

#define LBCAM_FRIENDLY_NAME L"LunaBridge Virtual Camera"
#define LBCAM_PIN_NAME      L"LunaBridge Out"

static const wchar_t* kRingName = L"LunaBridgeFrames";
static const int kWidth = 1280;
static const int kHeight = 720;
static const int kFps = 25;
static const REFERENCE_TIME kFrameLength = 10000000LL / kFps;
static const int kNv12Bytes = kWidth * kHeight * 3 / 2;

//---------------------------------------------------------------------------
// Shared-memory ring reader (mirrors FrameRing.cs)
//---------------------------------------------------------------------------
#pragma pack(push, 1)
struct RingHeader
{
    int magic;        // 0   0x3142524C 'LBR1'
    int version;      // 4
    int width;        // 8
    int height;       // 12
    int stride;       // 16
    int frameBytes;   // 20
    int slots;        // 24
    int reserved;     // 28
    __int64 writeSeq; // 32
    __int64 timestampMs; // 40
    __int64 frameIndex;  // 48
};
#pragma pack(pop)

static const int kHeaderRegion = 4096;
static const int kRingMagic = 0x3142524C;

class FrameRingReader
{
public:
    FrameRingReader() : m_hMap(NULL), m_base(NULL), m_viewSize(0) {}
    ~FrameRingReader() { Close(); }

    void Close()
    {
        if (m_base) { UnmapViewOfFile(m_base); m_base = NULL; }
        if (m_hMap) { CloseHandle(m_hMap); m_hMap = NULL; }
        m_viewSize = 0;
    }

    // Beide Namensraeume: ein Dienst (oder LocalService) erzeugt den Ring in Global\,
    // ein von Hand gestarteter Benutzerprozess nur in seiner Sitzung. Reihenfolge
    // global -> sitzungslokal deckt beide Faelle ab.
    bool Open(DWORD timeoutMs)
    {
        const wchar_t* names[] = { L"Global\\LunaBridgeFrames", L"LunaBridgeFrames" };

        DWORD start = GetTickCount();
        for (;;)
        {
            for (int i = 0; i < _countof(names); i++)
            {
                Close();
                HANDLE h = OpenFileMappingW(FILE_MAP_READ, FALSE, names[i]);
                if (!h) continue;

                // Validate the magic on a header-sized view, then map the whole
                // region — m_base must point at real memory afterwards, otherwise
                // ReadFrame would bail out on every call.
                const RingHeader* probe = (const RingHeader*)MapViewOfFile(h, FILE_MAP_READ, 0, 0, sizeof(RingHeader));
                if (!probe) { CloseHandle(h); continue; }

                bool ours = (probe->magic == kRingMagic && probe->slots > 0 && probe->frameBytes > 0);
                long long need = 0;
                if (ours) need = (long long)kHeaderRegion + (long long)probe->frameBytes * probe->slots;
                UnmapViewOfFile((LPCVOID)probe);

                if (!ours) { CloseHandle(h); continue; } // exists but is not ours

                m_hMap = h;
                m_base = (const unsigned char*)MapViewOfFile(h, FILE_MAP_READ, 0, 0, (SIZE_T)need);
                if (!m_base) { CloseHandle(h); m_hMap = NULL; continue; }
                m_viewSize = (SIZE_T)need;
                CamLog("Ring offen: %S", names[i]);
                return true;
            }

            if (timeoutMs != INFINITE && GetTickCount() - start > timeoutMs) return false;
            Sleep(250);
        }
    }

    const RingHeader* Header() const { return (const RingHeader*)m_base; }

    // Copy the newest complete frame; returns false when nothing was published yet.
    bool ReadFrame(std::vector<unsigned char>& dest, __int64& timestampMs)
    {
        // Open() maps the whole region. Until the service creates the ring we
        // just retry once per frame — cheap, and it survives a late start.
        if (!m_base && !Open(0)) return false;
        const RingHeader* hdr = Header();
        if (hdr->magic != kRingMagic || hdr->slots <= 0 || hdr->frameBytes <= 0) return false;

        long long viewNeeded = (long long)kHeaderRegion + (long long)hdr->frameBytes * hdr->slots;
        if (viewNeeded <= 0) return false;
        if (m_viewSize < (SIZE_T)viewNeeded)
        {
            // geometry changed under us — remap at the new size
            Close();
            if (!Open(0)) return false;
            hdr = Header();
            if (hdr->magic != kRingMagic || hdr->slots <= 0 || hdr->frameBytes <= 0) return false;
        }

        hdr = Header();
        if (dest.size() < (size_t)hdr->frameBytes) dest.resize(hdr->frameBytes);

        for (int attempt = 0; attempt < 16; attempt++)
        {
            __int64 s1 = hdr->writeSeq;
            if (s1 == 0) return false;
            int slot = (int)((s1 - 1) % hdr->slots);
            const unsigned char* src = m_base + kHeaderRegion + (size_t)slot * hdr->frameBytes;
            timestampMs = hdr->timestampMs;
            memcpy(dest.data(), src, (size_t)hdr->frameBytes);
            __int64 s2 = hdr->writeSeq;
            if (s1 == s2) return true;
        }
        return false;
    }

private:
    HANDLE m_hMap;
    const unsigned char* m_base;
    SIZE_T m_viewSize;
};

// BGRA conversion (BT.709 limited range), for consumers that ask for RGB32.
static void Nv12ToBgra(const unsigned char* nv12, int w, int h, int stride, unsigned char* bgra)
{
    int yPlane = stride * h;
    for (int y = 0; y < h; y++)
    {
        const unsigned char* yRow = nv12 + (size_t)y * stride;
        const unsigned char* cRow = nv12 + yPlane + (size_t)(y / 2) * stride;
        unsigned char* out = bgra + (size_t)y * w * 4;
        for (int x = 0; x < w; x++)
        {
            int Y = yRow[x];
            int U = cRow[(x / 2) * 2] - 128;
            int V = cRow[(x / 2) * 2 + 1] - 128;
            int c = Y - 16; if (c < 0) c = 0;
            int r = (298 * c + 459 * V + 128) >> 8;
            int g = (298 * c - 55 * U - 136 * V + 128) >> 8;
            int b = (298 * c + 541 * U + 128) >> 8;
            out[x * 4 + 0] = (unsigned char)(b < 0 ? 0 : b > 255 ? 255 : b);
            out[x * 4 + 1] = (unsigned char)(g < 0 ? 0 : g > 255 ? 255 : g);
            out[x * 4 + 2] = (unsigned char)(r < 0 ? 0 : r > 255 ? 255 : r);
            out[x * 4 + 3] = 255;
        }
    }
}

// DShow-RGB32 ist klassisch bottom-up: positives biHeight in der
// Medienbeschreibung heisst "unterste Zeile zuerst". Nv12ToBgra schreibt die
// Zeilen von oben nach unten, also hier umkehren, damit das ausgegebene Bild
// zur angekuendigten Lage passt. Die NV12-Ausgabe bleibt unveraendert.
static void FlipRgb32Rows(unsigned char* base, int rowBytes, int height)
{
    std::vector<unsigned char> row((size_t)rowBytes);
    for (int y = 0; y < height / 2; ++y)
    {
        unsigned char* top = base + (size_t)y * rowBytes;
        unsigned char* bottom = base + (size_t)(height - 1 - y) * rowBytes;
        memcpy(row.data(), top, rowBytes);
        memcpy(top, bottom, rowBytes);
        memcpy(bottom, row.data(), rowBytes);
    }
}

//---------------------------------------------------------------------------
// Output pin / stream
//---------------------------------------------------------------------------
class CLunaBridgeStream : public CSourceStream, public IAMStreamConfig, public IKsPropertySet
{
public:
    // Resolves the IUnknown that arrives via IAMStreamConfig (and routes
    // QueryInterface through NonDelegatingQueryInterface, as the baseclasses
    // expect). GetOwner() points at our non-delegating unknown.
    DECLARE_IUNKNOWN

    CLunaBridgeStream(HRESULT* phr, CSource* pParent, LPCWSTR pPinName);
    ~CLunaBridgeStream();

    HRESULT FillBuffer(IMediaSample* pSample) override;
    HRESULT GetMediaType(int iPosition, CMediaType* pMediaType) override;
    HRESULT CheckMediaType(const CMediaType* pMediaType) override;
    HRESULT DecideBufferSize(IMemAllocator* pAlloc, ALLOCATOR_PROPERTIES* pRequest) override;
    HRESULT OnThreadCreate() override;

    // IUnknown: consumers query the *pin* for IAMStreamConfig.
    STDMETHODIMP NonDelegatingQueryInterface(REFIID riid, void** ppv) override;

    // IAMStreamConfig — required by ffmpeg/OBS/... to pick a capture format.
    STDMETHODIMP SetFormat(AM_MEDIA_TYPE* pmt) override;
    STDMETHODIMP GetFormat(AM_MEDIA_TYPE** ppmt) override;
    STDMETHODIMP GetNumberOfCapabilities(int* piCount, int* piSize) override;
    STDMETHODIMP GetStreamCaps(int iIndex, AM_MEDIA_TYPE** ppmt, BYTE* pSCC) override;

    // IKsPropertySet — how every consumer classifies a pin as a capture video
    // pin (AMPROPSETID_Pin / AMPROPERTY_PIN_CATEGORY -> PIN_CATEGORY_CAPTURE).
    // Without it ffmpeg does not see a usable output pin at all.
    STDMETHODIMP Set(REFGUID guidPropSet, DWORD dwPropID, LPVOID pInstanceData,
                     DWORD cbInstanceData, LPVOID pPropData, DWORD cbPropData) override;
    STDMETHODIMP Get(REFGUID guidPropSet, DWORD dwPropID, LPVOID pInstanceData,
                     DWORD cbInstanceData, LPVOID pPropData, DWORD cbPropData,
                     DWORD* pcbReturned) override;
    STDMETHODIMP QuerySupported(REFGUID guidPropSet, DWORD dwPropID, DWORD* pTypeSupport) override;

private:
    FrameRingReader m_ring;
    std::vector<unsigned char> m_frame;
    std::vector<unsigned char> m_rotated;  // Zielpuffer der 180-Grad-Drehung
    bool m_rotate180;
    bool m_loggedFirstFrame;
    bool m_bRgb32;
    bool m_rgb32BottomUp;
    REFERENCE_TIME m_rtNext;
    DWORD m_lastTick;
};

CLunaBridgeStream::CLunaBridgeStream(HRESULT* phr, CSource* pParent, LPCWSTR pPinName)
    : CSourceStream(L"LunaBridge", phr, pParent, pPinName),
      m_rotate180(false), m_loggedFirstFrame(false), m_bRgb32(false), m_rgb32BottomUp(true), m_rtNext(0), m_lastTick(0)
{
    m_frame.resize(kNv12Bytes);
    m_rotated.resize(kNv12Bytes);
    m_rotate180 = (ReadRotationDegrees() == 180.0f);
    m_ring.Open(0);
    CamLog("Stream angelegt: %dx%d@%d, Ring offen=%s, Drehung=%s",
        kWidth, kHeight, kFps, m_ring.Header() ? "ja" : "nein", m_rotate180 ? "180" : "0");
    if (phr) *phr = S_OK;
}

CLunaBridgeStream::~CLunaBridgeStream()
{
    m_ring.Close();
}

HRESULT CLunaBridgeStream::OnThreadCreate()
{
    m_lastTick = timeGetTime();
    return S_OK;
}

HRESULT CLunaBridgeStream::FillBuffer(IMediaSample* pSample)
{
    BYTE* pData = NULL;
    if (FAILED(pSample->GetPointer(&pData)) || pData == NULL) return E_FAIL;

    __int64 ts = 0;
    const bool haveFrame = m_ring.ReadFrame(m_frame, ts);
    if (!haveFrame)
    {
        // no publisher yet: deliver black rather than stalling the graph
        memset(m_frame.data(), 0x10, kNv12Bytes);
    }
    else if (!m_loggedFirstFrame)
    {
        m_loggedFirstFrame = true;
        CamLog("Erstes Ring-Bild: %dx%d, Format %s, Zeitstempel %lld ms",
            kWidth, kHeight, m_bRgb32 ? "RGB32" : "NV12", ts);
    }

    const unsigned char* frame = m_frame.data();
    if (m_rotate180)
    {
        RotateNv12_180(m_frame.data(), m_rotated.data(), kWidth, kHeight, kWidth);
        frame = m_rotated.data();
    }

    if (m_bRgb32)
    {
        Nv12ToBgra(frame, kWidth, kHeight, kWidth, pData);
        // Nur umkehren, wenn bottom-up angefragt wurde (positives biHeight)
        if (m_rgb32BottomUp) FlipRgb32Rows((unsigned char*)pData, kWidth * 4, kHeight);
    }
    else memcpy(pData, frame, kNv12Bytes);

    REFERENCE_TIME rtStart = m_rtNext;
    REFERENCE_TIME rtStop = rtStart + kFrameLength;
    m_rtNext = rtStop;
    pSample->SetTime(&rtStart, &rtStop);
    pSample->SetSyncPoint(TRUE);
    pSample->SetDiscontinuity(FALSE);

    // pace at ~kFps in wall-clock time so consumers get a real-time stream
    DWORD now = timeGetTime();
    DWORD target = m_lastTick + (DWORD)(1000 / kFps);
    int wait = (int)(target - now);
    if (wait > 0) Sleep((DWORD)wait);
    else if (wait < -500) m_lastTick = now; // fell behind: resync
    m_lastTick = (wait > 0) ? target : now;

    return S_OK;
}

HRESULT CLunaBridgeStream::GetMediaType(int iPosition, CMediaType* pmt)
{
    if (iPosition < 0) return E_INVALIDARG;
    if (iPosition > 1) return VFW_S_NO_MORE_ITEMS;

    VIDEOINFOHEADER vih;
    ZeroMemory(&vih, sizeof(vih));
    vih.bmiHeader.biSize = sizeof(BITMAPINFOHEADER);
    vih.bmiHeader.biWidth = kWidth;
    vih.bmiHeader.biHeight = kHeight;   // top-down for direct fan-out
    vih.bmiHeader.biPlanes = 1;
    vih.AvgTimePerFrame = kFrameLength;
    RECT rc = { 0, 0, kWidth, kHeight };
    vih.rcSource = rc;
    vih.rcTarget = rc;

    pmt->SetType(&MEDIATYPE_Video);
    pmt->SetFormatType(&FORMAT_VideoInfo);
    pmt->SetTemporalCompression(FALSE);

    if (iPosition == 0)
    {
        vih.bmiHeader.biBitCount = 12;
        vih.bmiHeader.biCompression = MAKEFOURCC('N', 'V', '1', '2');
        vih.bmiHeader.biSizeImage = kNv12Bytes;
        pmt->SetSubtype(&MEDIASUBTYPE_NV12);
        pmt->SetSampleSize(kNv12Bytes);
    }
    else
    {
        vih.bmiHeader.biBitCount = 32;
        vih.bmiHeader.biCompression = BI_RGB;
        vih.bmiHeader.biSizeImage = kWidth * kHeight * 4;
        pmt->SetSubtype(&MEDIASUBTYPE_RGB32);
        pmt->SetSampleSize(kWidth * kHeight * 4);
    }

    pmt->SetFormat((BYTE*)&vih, sizeof(VIDEOINFOHEADER));
    return S_OK;
}

HRESULT CLunaBridgeStream::CheckMediaType(const CMediaType* pmt)
{
    if (pmt->majortype != MEDIATYPE_Video) return E_INVALIDARG;
    if (pmt->formattype != FORMAT_VideoInfo) return E_INVALIDARG;

    bool isNv12 = (pmt->subtype == MEDIASUBTYPE_NV12);
    bool isRgb32 = (pmt->subtype == MEDIASUBTYPE_RGB32);
    if (!isNv12 && !isRgb32) return E_INVALIDARG;

    VIDEOINFOHEADER* pvih = (VIDEOINFOHEADER*)pmt->pbFormat;
    if (pvih == NULL) return E_INVALIDARG;
    // Das Vorzeichen von biHeight bestimmt die Zeilenlage: positiv = bottom-up
    // (DShow-Standard fuer unkomprimiertes RGB), negativ = top-down. Beide
    // annehmen und die Ausgabe danach richten.
    if (pvih->bmiHeader.biWidth != kWidth || abs((int)pvih->bmiHeader.biHeight) != kHeight)
        return E_INVALIDARG;

    m_rgb32BottomUp = (pvih->bmiHeader.biHeight > 0);
    if (m_bRgb32 != isRgb32)
        CamLog("Pin-Format: %s, Zeilenlage %s", isRgb32 ? "RGB32" : "NV12",
            m_rgb32BottomUp ? "bottom-up" : "top-down");
    m_bRgb32 = isRgb32;
    return S_OK;
}

HRESULT CLunaBridgeStream::DecideBufferSize(IMemAllocator* pAlloc, ALLOCATOR_PROPERTIES* pRequest)
{
    HRESULT hr;
    CAutoLock cAutoLock(m_pFilter->pStateLock());

    if (pRequest->cBuffers == 0) pRequest->cBuffers = 2;

    const int bytes = m_bRgb32 ? kWidth * kHeight * 4 : kNv12Bytes;
    if (pRequest->cbBuffer < (long)bytes) pRequest->cbBuffer = bytes;

    ALLOCATOR_PROPERTIES actual;
    hr = pAlloc->SetProperties(pRequest, &actual);
    if (FAILED(hr)) return hr;
    if (actual.cbBuffer < (long)bytes) return E_FAIL;
    return S_OK;
}

//---------------------------------------------------------------------------
// IAMStreamConfig
//---------------------------------------------------------------------------
STDMETHODIMP CLunaBridgeStream::NonDelegatingQueryInterface(REFIID riid, void** ppv)
{
    if (ppv == NULL) return E_POINTER;
    if (riid == IID_IAMStreamConfig)
        return GetInterface(static_cast<IAMStreamConfig*>(this), ppv);
    if (riid == IID_IKsPropertySet)
        return GetInterface(static_cast<IKsPropertySet*>(this), ppv);
    return CSourceStream::NonDelegatingQueryInterface(riid, ppv);
}

static void FillVideoCaps(const VIDEOINFOHEADER& vih, VIDEO_STREAM_CONFIG_CAPS& caps)
{
    ZeroMemory(&caps, sizeof(caps));
    caps.guid = FORMAT_VideoInfo;
    caps.VideoStandard = AnalogVideo_None;
    caps.InputSize.cx = vih.bmiHeader.biWidth;
    caps.InputSize.cy = vih.bmiHeader.biHeight;
    caps.MinCroppingSize = caps.InputSize;
    caps.MaxCroppingSize = caps.InputSize;
    caps.CropGranularityX = 1;
    caps.CropGranularityY = 1;
    caps.CropAlignX = 1;
    caps.CropAlignY = 1;
    caps.MinOutputSize = caps.InputSize;
    caps.MaxOutputSize = caps.InputSize;
    caps.OutputGranularityX = 1;
    caps.OutputGranularityY = 1;
    caps.StretchTapsX = 1;
    caps.StretchTapsY = 1;
    caps.ShrinkTapsX = 1;
    caps.ShrinkTapsY = 1;
    caps.MinFrameInterval = vih.AvgTimePerFrame;
    caps.MaxFrameInterval = vih.AvgTimePerFrame;
    const double fps = 10000000.0 / (double)vih.AvgTimePerFrame;
    caps.MinBitsPerSecond = (LONG)((double)vih.bmiHeader.biSizeImage * 8.0 * fps);
    caps.MaxBitsPerSecond = caps.MinBitsPerSecond;
}

STDMETHODIMP CLunaBridgeStream::GetNumberOfCapabilities(int* piCount, int* piSize)
{
    if (piCount == NULL || piSize == NULL) return E_POINTER;
    *piCount = 2;                              // NV12 and RGB32
    *piSize = sizeof(VIDEO_STREAM_CONFIG_CAPS); // the caller sizes its caps buffer from this
    return S_OK;
}

STDMETHODIMP CLunaBridgeStream::GetStreamCaps(int iIndex, AM_MEDIA_TYPE** ppmt, BYTE* pSCC)
{
    if (ppmt == NULL) return E_POINTER;
    if (iIndex < 0 || iIndex > 1) return S_FALSE;

    CMediaType mt;
    HRESULT hr = GetMediaType(iIndex, &mt);
    if (FAILED(hr)) return hr;

    AM_MEDIA_TYPE* pmt = CreateMediaType(&mt);
    if (pmt == NULL) return E_OUTOFMEMORY;

    if (pSCC != NULL && pmt->pbFormat != NULL)
        FillVideoCaps(*(VIDEOINFOHEADER*)pmt->pbFormat, *(VIDEO_STREAM_CONFIG_CAPS*)pSCC);

    *ppmt = pmt;
    return S_OK;
}

STDMETHODIMP CLunaBridgeStream::GetFormat(AM_MEDIA_TYPE** ppmt)
{
    if (ppmt == NULL) return E_POINTER;

    CMediaType mt;
    HRESULT hr = GetMediaType(m_bRgb32 ? 1 : 0, &mt);
    if (FAILED(hr)) return hr;

    *ppmt = CreateMediaType(&mt);
    return *ppmt ? S_OK : E_OUTOFMEMORY;
}

STDMETHODIMP CLunaBridgeStream::SetFormat(AM_MEDIA_TYPE* pmt)
{
    if (pmt == NULL) return E_INVALIDARG;
    if (pmt->majortype != MEDIATYPE_Video) return E_INVALIDARG;
    if (pmt->formattype != FORMAT_VideoInfo) return E_INVALIDARG;

    const bool isNv12 = (pmt->subtype == MEDIASUBTYPE_NV12);
    const bool isRgb32 = (pmt->subtype == MEDIASUBTYPE_RGB32);
    if (!isNv12 && !isRgb32) return E_INVALIDARG;

    if (pmt->pbFormat == NULL) return E_INVALIDARG;
    VIDEOINFOHEADER* pvih = (VIDEOINFOHEADER*)pmt->pbFormat;
    if (pvih->bmiHeader.biWidth != kWidth || pvih->bmiHeader.biHeight != kHeight)
        return E_INVALIDARG; // we publish one fixed geometry

    m_bRgb32 = isRgb32;
    return S_OK;
}

//---------------------------------------------------------------------------
// IKsPropertySet
//---------------------------------------------------------------------------
STDMETHODIMP CLunaBridgeStream::Set(REFGUID, DWORD, LPVOID, DWORD, LPVOID, DWORD)
{
    return E_PROP_SET_UNSUPPORTED; // the pin category is read-only metadata
}

STDMETHODIMP CLunaBridgeStream::Get(REFGUID guidPropSet, DWORD dwPropID, LPVOID, DWORD,
                                    LPVOID pPropData, DWORD cbPropData, DWORD* pcbReturned)
{
    if (IsEqualGUID(guidPropSet, AMPROPSETID_Pin) && dwPropID == AMPROPERTY_PIN_CATEGORY)
    {
        if (pcbReturned == NULL) return E_POINTER;
        *pcbReturned = sizeof(GUID);
        if (pPropData == NULL) return S_OK;              // size query only
        if (cbPropData < sizeof(GUID)) return E_UNEXPECTED;
        *(GUID*)pPropData = PIN_CATEGORY_CAPTURE;
        return S_OK;
    }
    return E_PROP_ID_UNSUPPORTED;
}
STDMETHODIMP CLunaBridgeStream::QuerySupported(REFGUID guidPropSet, DWORD dwPropID, DWORD* pTypeSupport)
{
    if (pTypeSupport == NULL) return E_POINTER;
    if (IsEqualGUID(guidPropSet, AMPROPSETID_Pin) && dwPropID == AMPROPERTY_PIN_CATEGORY)
    {
        *pTypeSupport = KSPROPERTY_SUPPORT_GET;           // read-only
        return S_OK;
    }
    return E_PROP_SET_UNSUPPORTED;
}

//---------------------------------------------------------------------------
// Filter
//---------------------------------------------------------------------------
class CLunaBridgeFilter : public CSource
{
public:
    static CUnknown* WINAPI CreateInstance(LPUNKNOWN lpunk, HRESULT* phr);

private:
    CLunaBridgeFilter(LPUNKNOWN lpunk, HRESULT* phr)
        : CSource(LBCAM_FRIENDLY_NAME, lpunk, CLSID_LunaBridgeVirtualCam)
    {
        m_paStreams = (CSourceStream**)new CLunaBridgeStream * [1];
        if (phr) *phr = S_OK;
        m_paStreams[0] = new CLunaBridgeStream(phr, this, LBCAM_PIN_NAME);
    }
};

CUnknown* WINAPI CLunaBridgeFilter::CreateInstance(LPUNKNOWN lpunk, HRESULT* phr)
{
    return new CLunaBridgeFilter(lpunk, phr);
}

//---------------------------------------------------------------------------
// Setup data (used for registration)
//---------------------------------------------------------------------------
AMOVIESETUP_MEDIATYPE sudPinTypes[] =
{
    { &MEDIATYPE_Video, &MEDIASUBTYPE_NV12 },
    { &MEDIATYPE_Video, &MEDIASUBTYPE_RGB32 },
};

AMOVIESETUP_PIN sudPins[] =
{
    {
        L"Output",            // pin name
        FALSE,                // is it rendered
        TRUE,                 // is it an output
        FALSE,                // can we have zero instances
        FALSE,                // can we have multiple instances
        NULL,                 // connects to filter (only for bridge pins)
        NULL,                 // connects to pin (only for bridge pins)
        sizeof(sudPinTypes) / sizeof(AMOVIESETUP_MEDIATYPE),
        sudPinTypes
    }
};

AMOVIESETUP_FILTER sudFilter =
{
    &CLSID_LunaBridgeVirtualCam,
    LBCAM_FRIENDLY_NAME,
    MERIT_DO_NOT_USE,
    sizeof(sudPins) / sizeof(AMOVIESETUP_PIN),
    sudPins
};

CFactoryTemplate g_Templates[] =
{
    {
        LBCAM_FRIENDLY_NAME,
        &CLSID_LunaBridgeVirtualCam,
        CLunaBridgeFilter::CreateInstance,
        NULL,
        &sudFilter
    }
};
int g_cTemplates = sizeof(g_Templates) / sizeof(g_Templates[0]);

//---------------------------------------------------------------------------
// Registration
//---------------------------------------------------------------------------
static const wchar_t* kClsidString = L"{7C1B5A10-9F3E-4A11-9D6B-2A1122334455}";

static HRESULT RegisterClsidKey(bool reg)
{
    HKEY hKey;
    LONG r = RegCreateKeyExW(HKEY_CLASSES_ROOT, (std::wstring(L"CLSID\\") + kClsidString).c_str(),
                             0, NULL, 0, KEY_WRITE, NULL, &hKey, NULL);
    if (r != ERROR_SUCCESS) return HRESULT_FROM_WIN32(r);

    wchar_t module[MAX_PATH];
    GetModuleFileNameW(g_hInst, module, MAX_PATH);

    if (reg)
    {
        HKEY hInproc;
        if (RegCreateKeyExW(hKey, L"InprocServer32", 0, NULL, 0, KEY_WRITE, NULL, &hInproc, NULL) == ERROR_SUCCESS)
        {
            RegSetValueExW(hInproc, NULL, 0, REG_SZ, (const BYTE*)module, (DWORD)((wcslen(module) + 1) * sizeof(wchar_t)));
            const wchar_t* threading = L"Both";
            RegSetValueExW(hInproc, L"ThreadingModel", 0, REG_SZ, (const BYTE*)threading, (DWORD)((wcslen(threading) + 1) * sizeof(wchar_t)));
            RegCloseKey(hInproc);
        }
        RegSetValueExW(hKey, NULL, 0, REG_SZ, (const BYTE*)LBCAM_FRIENDLY_NAME, (DWORD)((wcslen(LBCAM_FRIENDLY_NAME) + 1) * sizeof(wchar_t)));
    }
    RegCloseKey(hKey);

    if (!reg)
        RegDeleteTreeW(HKEY_CLASSES_ROOT, (std::wstring(L"CLSID\\") + kClsidString).c_str());

    return S_OK;
}

static HRESULT RegisterWithMapper(bool reg)
{
    IFilterMapper2* pFM2 = NULL;
    HRESULT hr = CoCreateInstance(CLSID_FilterMapper2, NULL, CLSCTX_INPROC_SERVER, IID_IFilterMapper2, (void**)&pFM2);
    if (FAILED(hr)) return hr;

    if (reg)
    {
        REGPINTYPES rgPinTypes[2] =
        {
            { &MEDIATYPE_Video, &MEDIASUBTYPE_NV12 },
            { &MEDIATYPE_Video, &MEDIASUBTYPE_RGB32 },
        };

        REGFILTERPINS rgPins;
        ZeroMemory(&rgPins, sizeof(rgPins));
        rgPins.strName = L"Output";
        rgPins.bOutput = TRUE;
        rgPins.nMediaTypes = 2;
        rgPins.lpMediaType = rgPinTypes;

        REGFILTER2 rf2;
        ZeroMemory(&rf2, sizeof(rf2));
        rf2.dwVersion = 1;
        rf2.dwMerit = MERIT_DO_NOT_USE;
        rf2.cPins = 1;
        rf2.rgPins = &rgPins;

        IMoniker* pMoniker = NULL;
        hr = pFM2->RegisterFilter(CLSID_LunaBridgeVirtualCam, LBCAM_FRIENDLY_NAME, &pMoniker,
                                  &CLSID_VideoInputDeviceCategory, NULL, &rf2);
        if (pMoniker) pMoniker->Release();
    }
    else
    {
        hr = pFM2->UnregisterFilter(&CLSID_VideoInputDeviceCategory, NULL, CLSID_LunaBridgeVirtualCam);
    }

    pFM2->Release();
    return hr;
}

STDAPI DllRegisterServer()
{
    HRESULT hr = RegisterClsidKey(true);
    if (FAILED(hr)) return hr;
    return RegisterWithMapper(true);
}

STDAPI DllUnregisterServer()
{
    RegisterWithMapper(false);
    return RegisterClsidKey(false);
}
