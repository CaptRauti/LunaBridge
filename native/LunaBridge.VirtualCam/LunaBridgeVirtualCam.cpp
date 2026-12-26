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
#include <ocidl.h>   // ISpecifyPropertyPages / CAUUID

#if defined(LB_PROGRAM) || defined(LB_BACKGROUND)
#define LB_STUDIO
#endif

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
#ifdef LB_STUDIO
        return; // No shared ProgramData files for session outputs.
#endif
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
            CamLog("frame rotation: %g degrees", value);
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

#if defined(LB_PROGRAM) && defined(LB_BACKGROUND)
#error Choose one session output
#elif defined(LB_PROGRAM)
DEFINE_GUID(CLSID_LunaBridgeVirtualCam,
    0x4abde168, 0x39e3, 0x43f8, 0x92, 0x43, 0x81, 0x79, 0xc3, 0x72, 0x71, 0x16);
#define LBCAM_FRIENDLY_NAME L"LunaBridge Program"
#define LBCAM_PIN_NAME L"Program Out"
static const wchar_t* kRingName = L"Local\\LunaBridgeProgram";
#elif defined(LB_BACKGROUND)
DEFINE_GUID(CLSID_LunaBridgeVirtualCam,
    0xa39be686, 0x75ee, 0x43b8, 0xa0, 0xfc, 0x57, 0xcf, 0x65, 0x19, 0xe7, 0xf0);
#define LBCAM_FRIENDLY_NAME L"LunaBridge Background"
#define LBCAM_PIN_NAME L"Background Out"
static const wchar_t* kRingName = L"Local\\LunaBridgeBackgroundFrames";
#else
// {7C1B5A10-9F3E-4A11-9D6B-2A1122334455}
DEFINE_GUID(CLSID_LunaBridgeVirtualCam,
    0x7c1b5a10, 0x9f3e, 0x4a11, 0x9d, 0x6b, 0x2a, 0x11, 0x22, 0x33, 0x44, 0x55);

#define LBCAM_FRIENDLY_NAME L"LunaBridge Virtual Camera"
#define LBCAM_PIN_NAME      L"LunaBridge Out"

static const wchar_t* kRingName = L"LunaBridgeFrames";
#endif
// Vorgabe-Geometrie, solange (noch) kein Ring laeuft. Sobald ein Ring offen ist,
// gilt die Geometrie aus dem Ring-Header: der Dienst bestimmt sie mit
// --width/--height, und dieser Filter kuendigt dann genau das an, was er
// tatsaechlich vorfindet - kein Format-Mismatch mehr, wenn der Dienst z.B. auf
// 1920x1080 hochskaliert.
static const int kDefaultWidth = 1280;
static const int kDefaultHeight = 720;
static const int kFps = 25;
static const REFERENCE_TIME kFrameLength = 10000000LL / kFps;

//---------------------------------------------------------------------------
// Shared-memory ring reader — gemeinsam mit LunaBridge.MediaSource, inklusive
// Erkennung eines stehenden Rings (Dienst neu gestartet / verwaister Ring) und
// selbsttaetigem Wechsel auf den Ring, der tatsaechlich geschrieben wird.
//---------------------------------------------------------------------------
#include "../common/RingFrameReader.h"
#ifdef LB_STUDIO
#include "SessionReader.h"
#endif

// Ring-Leser kommt aus ../common/RingFrameReader.h (gemeinsam mit der
// Media-Foundation-Kamera).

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
// Video-Eigenschaften (ProcAmp) — der Dialog "Video konfigurieren" unter OBS
//
// Consumer holen den Dialog ueber ISpecifyPropertyPages ab. Die Standardseite
// liefert kswdmcap.ax: "VideoProcAmp Property Page"
// {71F96464-78F3-11D0-A18C-00A0C9118956}. Sie fragt unser Objekt nach dem
// Eigenschaftssatz PROPSETID_VIDCAP_VIDEOPROCAMP
// {C6E13360-30AC-11D0-A18C-00A0C9118956} — je nach Consumer ueber
// IKsPropertySet, IKsControl oder IAMVideoProcAmp. Alle drei Wege landen auf
// demselben Kern.
//
// Umgesetzt und im Ausgabepuffer angewendet werden Helligkeit, Kontrast und
// Saettigung. Alles andere wird abgelehnt, damit die Seite es als nicht
// verfuegbar zeigt, statt Regler anzubieten, die nichts bewirken.
//
// Jede Anfrage wird protokolliert (C:/ProgramData/LunaBridge/vcam_<pid>.log).
//---------------------------------------------------------------------------
namespace
{
    DEFINE_GUID(PROPSETID_LB_VIDEOPROCAMP,
        0xc6e13360, 0x30ac, 0x11d0, 0xa1, 0x8c, 0x00, 0xa0, 0xc9, 0x11, 0x89, 0x56);

    // {71F96464-78F3-11D0-A18C-00A0C9118956} "VideoProcAmp Property Page" (kswdmcap.ax)
    DEFINE_GUID(CLSID_LB_VideoProcAmpPage,
        0x71f96464, 0x78f3, 0x11d0, 0xa1, 0x8c, 0x00, 0xa0, 0xc9, 0x11, 0x89, 0x56);

    // {71F96467-78F3-11D0-A18C-00A0C9118956} "VideoStreamConfig Property Page"
    // (dieselbe Datei) — der Dialog "Datenstromformat", den UVC-Kameras zeigen.
    DEFINE_GUID(CLSID_LB_VideoStreamConfigPage,
        0x71f96467, 0x78f3, 0x11d0, 0xa1, 0x8c, 0x00, 0xa0, 0xc9, 0x11, 0x89, 0x56);

    // {28F54685-06FD-11D2-B27A-00A0C9223196} IKsControl. Eigener Name bei echter
    // IID, damit kein SDK-Header kollidieren kann; die Aufrufparameter werden als
    // void* gefuehrt, was zur echten Signatur ABI-gleich ist. Die IID steht
    // ausgeschrieben, weil __uuidof in einem namenlosen Namensraum nicht traegt.
    static const GUID IID_LB_IKsControl =
    { 0x28f54685, 0x06fd, 0x11d2, { 0xb2, 0x7a, 0x00, 0xa0, 0xc9, 0x22, 0x31, 0x96 } };

    struct ILbKsControl : public IUnknown
    {
        virtual HRESULT STDMETHODCALLTYPE KsProperty(void* property, ULONG propertyLength,
            void* propertyData, ULONG dataLength, ULONG* bytesReturned) = 0;
        virtual HRESULT STDMETHODCALLTYPE KsMethod(void* method, ULONG methodLength,
            void* methodData, ULONG dataLength, ULONG* bytesReturned) = 0;
        virtual HRESULT STDMETHODCALLTYPE KsEvent(void* event, ULONG eventLength,
            void* eventData, ULONG dataLength, ULONG* bytesReturned) = 0;
    };

    // KSPROPERTY-Ids des Video-Proc-Amp-Satzes (ksmedia.h); Reihenfolge = Id.
    enum
    {
        LB_VPAC_BRIGHTNESS = 0, LB_VPAC_CONTRAST = 1, LB_VPAC_HUE = 2, LB_VPAC_SATURATION = 3,
        LB_VPAC_SHARPNESS = 4, LB_VPAC_GAMMA = 5, LB_VPAC_COLORENABLE = 6, LB_VPAC_WHITEBALANCE = 7,
        LB_VPAC_BACKLIGHT = 8, LB_VPAC_GAIN = 9,
    };

    const ULONG LB_KSPROPERTY_TYPE_GET = 1;
    const ULONG LB_KSPROPERTY_TYPE_SET = 2;
    const ULONG LB_KSPROPERTY_TYPE_BASICSUPPORT = 0x200;
    const ULONG LB_KSPROPERTY_SUPPORT_GET = 1;
    const ULONG LB_KSPROPERTY_SUPPORT_SET = 2;
    const LONG  LB_VPAC_FLAGS_MANUAL = 2;   // VideoProcAmp_Flags_Manual

    struct LB_KSPROPERTY { GUID Set; ULONG Id; ULONG Flags; };
    struct LB_VIDEOPROCAMP_S { LB_KSPROPERTY Property; LONG Value; LONG Flags; LONG Capabilities; };

    struct LbPropDesc { ULONG id; const char* name; LONG min; LONG max; LONG def; bool implemented; };

    const LbPropDesc kLbProps[] =
    {
        { LB_VPAC_BRIGHTNESS,   "brightness",    0, 255, 128, true  },
        { LB_VPAC_CONTRAST,     "contrast",      0, 255, 128, true  },
        { LB_VPAC_HUE,          "hue",           0, 255, 128, false },
        { LB_VPAC_SATURATION,   "saturation",    0, 255, 128, true  },
        { LB_VPAC_SHARPNESS,    "sharpness",     0, 255, 128, false },
        { LB_VPAC_GAMMA,        "gamma",         0, 255, 128, false },
        { LB_VPAC_COLORENABLE,  "color",         0, 255,   0, false },
        { LB_VPAC_WHITEBALANCE, "white balance", 0, 255, 128, false },
        { LB_VPAC_BACKLIGHT,    "backlight",     0, 255, 128, false },
        { LB_VPAC_GAIN,         "gain",          0, 255, 128, false },
    };
    const int kLbPropCount = _countof(kLbProps);

    class CLbProcAmp
    {
    public:
        // Neben dem Protokoll: der Stand der Regler soll den Neustart von OBS
        // oder des Browsers ueberleben.
        static const char* Path() { return "C:/ProgramData/LunaBridge/procamp.txt"; }

        CLbProcAmp()
        {
            for (int i = 0; i < kLbPropCount; i++) m_value[i] = kLbProps[i].def;
            Load();
        }

        LONG Value(int slot) const { return m_value[slot]; }

        void Store(int slot, LONG v)
        {
            const LbPropDesc& d = kLbProps[slot];
            m_value[slot] = (v < d.min) ? d.min : ((v > d.max) ? d.max : v);
            Save();
        }

        // Je Zeile "Id=Wert". Unlesbare Zeilen und unbekannte Ids werden
        // uebergangen; eine halb geschriebene Datei kostet also nur den Wert.
        void Load()
        {
#ifndef LB_STUDIO
            FILE* f = fopen(Path(), "rb");
            if (f == nullptr)
            {
                CamLog("ProcAmp: no file, controls at default");
                return;
            }
            char line[128];
            int n = 0;
            while (fgets(line, sizeof(line), f))
            {
                const char* p = line;
                ULONG id = 0; bool any = false;
                while (*p >= '0' && *p <= '9') { id = id * 10 + (ULONG)(*p - '0'); p++; any = true; }
                if (!any || *p != '=') continue;
                p++;
                LONG v = 0; any = false;
                while (*p >= '0' && *p <= '9') { v = v * 10 + (LONG)(*p - '0'); p++; any = true; }
                const int slot = any ? SlotForId(id) : -1;
                if (slot < 0 || !kLbProps[slot].implemented) continue;
                const LbPropDesc& d = kLbProps[slot];
                m_value[slot] = (v < d.min) ? d.min : ((v > d.max) ? d.max : v);
                n++;
            }
            fclose(f);
            CamLog("ProcAmp loaded (%d value(s)): brightness %ld, contrast %ld, saturation %ld", n,
                Value(LB_VPAC_BRIGHTNESS), Value(LB_VPAC_CONTRAST), Value(LB_VPAC_SATURATION));
#endif
        }

        void Save() const
        {
#ifndef LB_STUDIO
            FILE* f = fopen(Path(), "wb");
            if (f == nullptr)
            {
                CamLog("ProcAmp: '%s' not writable, state kept in memory only", Path());
                return;
            }
            for (int i = 0; i < kLbPropCount; i++)
                if (kLbProps[i].implemented) fprintf(f, "%lu=%ld\n", kLbProps[i].id, (long)m_value[i]);
            fclose(f);
            CamLog("ProcAmp saved: %s", Path());
#endif
        }

        static int SlotForId(ULONG id)
        {
            for (int i = 0; i < kLbPropCount; i++) if (kLbProps[i].id == id) return i;
            return -1;
        }

        // 128 ist in allen drei Reglern die neutrale Stellung.
        bool Neutral() const
        {
            return Value(LB_VPAC_BRIGHTNESS) == 128 && Value(LB_VPAC_CONTRAST) == 128
                && Value(LB_VPAC_SATURATION) == 128;
        }

    private:
        volatile LONG m_value[kLbPropCount];
    };

    LONG LbClamp(LONG v, LONG lo, LONG hi) { return v < lo ? lo : (v > hi ? hi : v); }

    // Gemeinsamer Kern. data zeigt auf den Nutzteil; der Aufrufer hat entweder
    // den vollen KSPROPERTY_VIDEOPROCAMP_S uebergeben oder nur dessen letzte
    // drei Felder (Value/Flags/Capabilities) — beides wird erkannt.
    HRESULT LbProcAmpKs(CLbProcAmp& amp, const char* who, ULONG id, ULONG kspFlags,
                        void* data, ULONG dataLen, ULONG* bytesReturned)
    {
        if (bytesReturned) *bytesReturned = 0;

        const int slot = CLbProcAmp::SlotForId(id);
        if (slot < 0 || !kLbProps[slot].implemented)
        {
            CamLog("%s Id %lu -> not supported", who, id);
            return E_PROP_ID_UNSUPPORTED;
        }

        const LbPropDesc& d = kLbProps[slot];
        const bool wantSet = (kspFlags & LB_KSPROPERTY_TYPE_SET) != 0;
        const bool wantGet = (kspFlags & LB_KSPROPERTY_TYPE_GET) != 0;

        // Wertebereich-Auskunft. Sie kommt mit GET im Flags-Feld, meint aber
        // keine Werte, sondern eine Beschreibung — deshalb vor allem anderen.
        if (kspFlags & LB_KSPROPERTY_TYPE_BASICSUPPORT)
        {
            // KSPROPERTY_DESCRIPTION (28 Byte) + Mitgliederliste (16) + ein
            // Eintrag als Schrittweite mit Grenzen (16) = 60 Byte.
            const ULONG descSize = 60;
            CamLog("%s Id %lu (%s) BASICSUPPORT: buffer %lu bytes", who, id, d.name, dataLen);
            if (data != nullptr && dataLen >= 28)
            {
                BYTE* p = (BYTE*)data;
                memset(p, 0, dataLen);
                *(ULONG*)(p + 0) = LB_KSPROPERTY_SUPPORT_GET | LB_KSPROPERTY_SUPPORT_SET;
                *(ULONG*)(p + 4) = descSize;
                *(ULONG*)(p + 24) = 1;              // MembersListCount
                if (dataLen >= descSize)
                {
                    *(ULONG*)(p + 28) = 1;          // MembersFlags = Bereich
                    *(ULONG*)(p + 32) = 16;         // MembersSize
                    *(ULONG*)(p + 36) = 1;          // MembersCount
                    *(ULONG*)(p + 44) = 1;          // SteppingDelta
                    *(LONG*)(p + 52) = d.min;
                    *(LONG*)(p + 56) = d.max;
                    CamLog("   -> range %ld..%ld, step 1", d.min, d.max);
                }
            }
            if (bytesReturned) *bytesReturned = descSize;
            return S_OK;
        }

        BYTE* fields = (BYTE*)data;
        ULONG payload = dataLen;
        if (data != nullptr && dataLen >= sizeof(LB_VIDEOPROCAMP_S))
        {
            fields += sizeof(LB_KSPROPERTY);              // Nutzteil im vollen Satz
            payload = dataLen - (ULONG)sizeof(LB_KSPROPERTY);
        }
        const bool haveFields = (fields != nullptr) && (payload >= 3 * sizeof(LONG));

        CamLog("%s Id %lu (%s) %s: data=%lu payload=%lu", who, id, d.name,
            wantSet ? "SET" : (wantGet ? "GET" : "OTHER"), dataLen, payload);

        if (wantSet)
        {
            if (!haveFields) return E_INVALIDARG;
            LONG v = LbClamp(((LONG*)fields)[0], d.min, d.max);
            amp.Store(slot, v);
            CamLog("   -> set: %s = %ld", d.name, v);
            return S_OK;
        }

        if (wantGet)
        {
            if (!haveFields) return E_INVALIDARG;
            LONG* out = (LONG*)fields;
            out[0] = amp.Value(slot);
            out[1] = LB_VPAC_FLAGS_MANUAL;
            out[2] = LB_VPAC_FLAGS_MANUAL;
            if (bytesReturned) *bytesReturned = (ULONG)(3 * sizeof(LONG));
            CamLog("   -> delivered: %s = %ld (min %ld, max %ld, default %ld)",
                d.name, out[0], d.min, d.max, d.def);
            return S_OK;
        }

        // Unbekannte Anforderung: protokollieren und nichts behaupten, statt
        // Werte zu liefern, die der Aufrufer falsch auslegt.
        CamLog("   -> unknown request (flags 0x%lX), no data delivered",
            (unsigned long)kspFlags);
        return S_OK;
    }

    // Wendet die drei Regler auf NV12 an. Die neutrale Stellung (128) ist
    // Durchgriff — der Normalfall kostet also nichts. Der Y-Wert bleibt im
    // begrenzten Hub 16..235, weil das Ringbild begrenzt ist.
    void LbApplyProcAmp(unsigned char* nv12, int w, int h, int stride,
                        LONG brightness, LONG contrast, LONG saturation)
    {
        const int offset = (int)brightness - 128;
        const int gain = (int)contrast;
        const int sat = (int)saturation;

        if (offset != 0 || gain != 128)
        {
            for (int y = 0; y < h; ++y)
            {
                unsigned char* row = nv12 + (size_t)y * stride;
                for (int x = 0; x < w; ++x)
                {
                    int v = ((row[x] - 128) * gain) / 128 + 128 + offset;
                    row[x] = (unsigned char)LbClamp(v, 16, 235);
                }
            }
        }

        if (sat != 128)
        {
            unsigned char* chroma = nv12 + (size_t)stride * h;
            const size_t bytes = (size_t)stride * (h / 2);
            for (size_t i = 0; i < bytes; ++i)
            {
                int v = 128 + ((int)chroma[i] - 128) * sat / 128;
                chroma[i] = (unsigned char)(v < 0 ? 0 : (v > 255 ? 255 : v));
            }
        }
    }

    // IAMVideoProcAmp als eigenes Objekt: ihre Get/Set haben andere Signaturen
    // als die von IKsPropertySet, und beide im selben Interface zu erben laesst
    // die Namen kollidieren. who unterscheidet im Protokoll, wer gefragt hat.
    class CLbVideoProcAmp : public IAMVideoProcAmp
    {
    public:
        CLbVideoProcAmp(CLbProcAmp* state, const char* who) : m_state(state), m_who(who), m_ref(1) {}

        STDMETHODIMP QueryInterface(REFIID riid, void** ppv) override
        {
            if (ppv == nullptr) return E_POINTER;
            if (riid == IID_IUnknown || riid == IID_IAMVideoProcAmp)
            {
                *ppv = static_cast<IAMVideoProcAmp*>(this);
                AddRef();
                return S_OK;
            }
            *ppv = nullptr;
            CamLog("%s IAMVideoProcAmp: other interface requested -> rejected", m_who);
            return E_NOINTERFACE;
        }
        STDMETHODIMP_(ULONG) AddRef() override { return (ULONG)InterlockedIncrement(&m_ref); }
        STDMETHODIMP_(ULONG) Release() override
        {
            const ULONG n = (ULONG)InterlockedDecrement(&m_ref);
            if (n == 0) delete this;
            return n;
        }

        STDMETHODIMP GetRange(long Property, long* pMin, long* pMax, long* pSteppingDelta,
                              long* pDefault, long* pCapsFlags) override
        {
            const int slot = CLbProcAmp::SlotForId((ULONG)Property);
            if (slot < 0 || !kLbProps[slot].implemented) return E_INVALIDARG;
            const LbPropDesc& d = kLbProps[slot];
            if (pMin) *pMin = d.min;
            if (pMax) *pMax = d.max;
            if (pSteppingDelta) *pSteppingDelta = 1;
            if (pDefault) *pDefault = d.def;
            if (pCapsFlags) *pCapsFlags = LB_VPAC_FLAGS_MANUAL;
            CamLog("%s IAMVideoProcAmp GetRange(%s) -> %ld..%ld, step 1, default %ld",
                m_who, d.name, d.min, d.max, d.def);
            return S_OK;
        }

        STDMETHODIMP Set(long Property, long lValue, long Flags) override
        {
            const int slot = CLbProcAmp::SlotForId((ULONG)Property);
            if (slot < 0 || !kLbProps[slot].implemented) return E_INVALIDARG;
            const LbPropDesc& d = kLbProps[slot];
            const LONG v = LbClamp(lValue, d.min, d.max);
            m_state->Store(slot, v);
            CamLog("%s IAMVideoProcAmp Set(%s) = %ld (flags %ld)", m_who, d.name, v, Flags);
            return S_OK;
        }

        STDMETHODIMP Get(long Property, long* lValue, long* Flags) override
        {
            const int slot = CLbProcAmp::SlotForId((ULONG)Property);
            if (slot < 0 || !kLbProps[slot].implemented) return E_INVALIDARG;
            if (lValue) *lValue = m_state->Value(slot);
            if (Flags) *Flags = LB_VPAC_FLAGS_MANUAL;
            CamLog("%s IAMVideoProcAmp Get(%s) = %ld", m_who, kLbProps[slot].name,
                lValue ? (long)*lValue : -1);
            return S_OK;
        }

    private:
        CLbProcAmp* m_state;
        const char* m_who;
        LONG m_ref;
    };

    // Manche Consumer legen statt dwPropID ein KSPROPERTY in die Instanzdaten.
    // Beides annehmen und im Protokoll festhalten, was tatsaechlich kam.
    void LbDecodeInstanceData(LPVOID pInstanceData, DWORD cbInstanceData, DWORD dwPropID,
                              ULONG fallbackFlags, ULONG& id, ULONG& flags)
    {
        id = dwPropID;
        flags = fallbackFlags;
        if (pInstanceData && cbInstanceData >= sizeof(LB_KSPROPERTY))
        {
            const LB_KSPROPERTY* p = (const LB_KSPROPERTY*)pInstanceData;
            id = p->Id;
            if (p->Flags) flags = p->Flags;
            CamLog("   instance data: set %s, Id %lu, flags %lu",
                IsEqualGUID(p->Set, PROPSETID_LB_VIDEOPROCAMP) ? "ProcAmp" : "foreign", p->Id, p->Flags);
        }
    }

    // Die drei Wege, die eine Eigenschaftsseite nehmen kann, enden hier.
    HRESULT LbProcAmpSet(CLbProcAmp& amp, const char* who, REFGUID guidPropSet, DWORD dwPropID,
                         LPVOID pInstanceData, DWORD cbInstanceData, LPVOID pPropData, DWORD cbPropData)
    {
        if (!IsEqualGUID(guidPropSet, PROPSETID_LB_VIDEOPROCAMP)) return E_PROP_SET_UNSUPPORTED;
        ULONG id = dwPropID;
        ULONG flags = LB_KSPROPERTY_TYPE_SET;
        LbDecodeInstanceData(pInstanceData, cbInstanceData, dwPropID, flags, id, flags);
        ULONG dummy = 0;
        return LbProcAmpKs(amp, who, id, flags, pPropData, cbPropData, &dummy);
    }

    HRESULT LbProcAmpGet(CLbProcAmp& amp, const char* who, REFGUID guidPropSet, DWORD dwPropID,
                         LPVOID pInstanceData, DWORD cbInstanceData, LPVOID pPropData, DWORD cbPropData,
                         DWORD* pcbReturned)
    {
        if (!IsEqualGUID(guidPropSet, PROPSETID_LB_VIDEOPROCAMP)) return E_PROP_SET_UNSUPPORTED;
        ULONG id = dwPropID;
        ULONG flags = LB_KSPROPERTY_TYPE_GET;
        LbDecodeInstanceData(pInstanceData, cbInstanceData, dwPropID, flags, id, flags);
        ULONG got = 0;
        const HRESULT hr = LbProcAmpKs(amp, who, id, flags, pPropData, cbPropData, &got);
        if (pcbReturned) *pcbReturned = got;
        return hr;
    }

    HRESULT LbProcAmpQuerySupported(const char* who, REFGUID guidPropSet, DWORD dwPropID, DWORD* pTypeSupport)
    {
        if (!IsEqualGUID(guidPropSet, PROPSETID_LB_VIDEOPROCAMP)) return E_PROP_SET_UNSUPPORTED;
        const int slot = CLbProcAmp::SlotForId(dwPropID);
        if (slot < 0 || !kLbProps[slot].implemented)
        {
            CamLog("%s QuerySupported Id %lu -> not supported", who, dwPropID);
            return E_PROP_ID_UNSUPPORTED;
        }
        if (pTypeSupport) *pTypeSupport = LB_KSPROPERTY_SUPPORT_GET | LB_KSPROPERTY_SUPPORT_SET;
        CamLog("%s QuerySupported(%s) -> read and write", who, kLbProps[slot].name);
        return S_OK;
    }

    HRESULT LbProcAmpKsProperty(CLbProcAmp& amp, const char* who, void* property, ULONG propertyLength,
                                void* propertyData, ULONG dataLength, ULONG* bytesReturned)
    {
        if (property == nullptr || propertyLength < sizeof(LB_KSPROPERTY)) return E_INVALIDARG;
        const LB_KSPROPERTY* p = (const LB_KSPROPERTY*)property;
        if (!IsEqualGUID(p->Set, PROPSETID_LB_VIDEOPROCAMP))
        {
            CamLog("%s KsProperty: foreign set -> rejected", who);
            return E_PROP_SET_UNSUPPORTED;
        }
        return LbProcAmpKs(amp, who, p->Id, p->Flags, propertyData, dataLength, bytesReturned);
    }

    // Die Standardseite kommt aus kswdmcap.ax; sie braucht keine eigene
    // Registrierung, nur ihre CLSID in der Antwort.
    HRESULT LbFillProcAmpPages(CAUUID* pPages)
    {
        if (pPages == nullptr) return E_POINTER;
        CamLog("GetPages: \"video proc amp\" + \"stream format\" offered");
        pPages->cElems = 2;
        pPages->pElems = (GUID*)CoTaskMemAlloc(2 * sizeof(GUID));
        if (pPages->pElems == nullptr) { pPages->cElems = 0; return E_OUTOFMEMORY; }
        pPages->pElems[0] = CLSID_LB_VideoProcAmpPage;
        pPages->pElems[1] = CLSID_LB_VideoStreamConfigPage;
        return S_OK;
    }
}

//---------------------------------------------------------------------------
// Output pin / stream
//---------------------------------------------------------------------------
class CLunaBridgeStream : public CSourceStream, public IAMStreamConfig, public IKsPropertySet,
                          public ILbKsControl, public ISpecifyPropertyPages,
                          public IAMVideoCompression
{
public:
    // Resolves the IUnknown that arrives via IAMStreamConfig (and routes
    // QueryInterface through NonDelegatingQueryInterface, as the baseclasses
    // expect). GetOwner() points at our non-delegating unknown.
    DECLARE_IUNKNOWN

    // pProcAmp gehoert dem Filter und ist mit ihm geteilt: die
    // Eigenschaftsseite soll denselben Stand sehen, egal wen sie fragt.
    CLunaBridgeStream(HRESULT* phr, CSource* pParent, LPCWSTR pPinName, CLbProcAmp* pProcAmp);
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

    // IAMVideoCompression — der Dialog "Datenstromformat" verlangt sie zusaetzlich
    // zu IAMStreamConfig und IPin. Unser Bild ist unkomprimiert: Qualitaet und
    // Fenstergroesse werden beantwortet, Schluesselbilder gibt es nicht.
    STDMETHODIMP put_KeyFrameRate(long KeyFrameRate) override;
    STDMETHODIMP get_KeyFrameRate(long* pKeyFrameRate) override;
    STDMETHODIMP put_PFramesPerKeyFrame(long PFramesPerKeyFrame) override;
    STDMETHODIMP get_PFramesPerKeyFrame(long* pPFramesPerKeyFrame) override;
    STDMETHODIMP put_Quality(double Quality) override;
    STDMETHODIMP get_Quality(double* pQuality) override;
    STDMETHODIMP put_WindowSize(DWORDLONG WindowSize) override;
    STDMETHODIMP get_WindowSize(DWORDLONG* pWindowSize) override;
    STDMETHODIMP GetInfo(LPWSTR pszVersion, int* pcbVersion, LPWSTR pszDescription,
        int* pcbDescription, long* pDefaultKeyFrameRate, long* pDefaultPFramesPerKey,
        double* pDefaultQuality, long* pCapabilities) override;
    STDMETHODIMP OverrideKeyFrame(long FrameNumber) override;
    STDMETHODIMP OverrideFrameSize(long FrameNumber, long Size) override;

    // IKsPropertySet — how every consumer classifies a pin as a capture video
    // pin (AMPROPSETID_Pin / AMPROPERTY_PIN_CATEGORY -> PIN_CATEGORY_CAPTURE).
    // Without it ffmpeg does not see a usable output pin at all.
    STDMETHODIMP Set(REFGUID guidPropSet, DWORD dwPropID, LPVOID pInstanceData,
                     DWORD cbInstanceData, LPVOID pPropData, DWORD cbPropData) override;
    STDMETHODIMP Get(REFGUID guidPropSet, DWORD dwPropID, LPVOID pInstanceData,
                     DWORD cbInstanceData, LPVOID pPropData, DWORD cbPropData,
                     DWORD* pcbReturned) override;
    STDMETHODIMP QuerySupported(REFGUID guidPropSet, DWORD dwPropID, DWORD* pTypeSupport) override;

    // ILbKsControl — der Weg, den die Seite aus kswdmcap.ax voraussichtlich
    // nimmt (KsProperty mit vollem KSPROPERTY).
    STDMETHODIMP KsProperty(void* property, ULONG propertyLength,
                            void* propertyData, ULONG dataLength, ULONG* bytesReturned) override;
    STDMETHODIMP KsMethod(void* method, ULONG methodLength,
                          void* methodData, ULONG dataLength, ULONG* bytesReturned) override;
    STDMETHODIMP KsEvent(void* event, ULONG eventLength,
                         void* eventData, ULONG dataLength, ULONG* bytesReturned) override;

    // ISpecifyPropertyPages — der Dialog "Video konfigurieren".
    STDMETHODIMP GetPages(CAUUID* pPages) override;

    // IAMVideoProcAmp steckt in einem eigenen Objekt (siehe CLbVideoProcAmp).
    CLbVideoProcAmp* ProcAmpInterface();

private:
    // Uebernimmt die Geometrie aus dem Ring-Header (falls ein Ring offen ist).
    // Ohne Ring bleibt es bei kDefaultWidth x kDefaultHeight.
    void RefreshGeometry();

#ifdef LB_STUDIO
    SessionReader m_ring;
#else
    RingFrameReader m_ring;
#endif
    CLbProcAmp* m_procAmp;
    CLbVideoProcAmp* m_procAmpInterface;
    std::vector<unsigned char> m_frame;
    std::vector<unsigned char> m_rotated;  // Zielpuffer der 180-Grad-Drehung
    bool m_rotate180;
    bool m_loggedFirstFrame;
    bool m_geometryMismatch;
    bool m_bRgb32;
    bool m_rgb32BottomUp;
    REFERENCE_TIME m_rtNext;
    DWORD m_lastTick;

    // Geometrie, die dieser Pin ankuendigt. Kommt aus dem Ring-Header und wird
    // vor der Typaushandlung gesetzt (RefreshGeometry); Vorgabe = kDefault*.
    int m_width;
    int m_height;
    int m_stride;
    int m_frameBytes;   // NV12: stride * height * 3 / 2
};

// Geometrie aus dem Ring-Header uebernehmen. Der Dienst schreibt genau die
// Groesse, die er mit --width/--height skaliert hat, und der Header sagt es uns.
// Ohne (lebendigen) Ring bleibt die Vorgabe stehen; sobald er hochkommt, wird
// beim naechsten Ankuendigen/Aushandeln nachgezogen.
void CLunaBridgeStream::RefreshGeometry()
{
#ifdef LB_STUDIO
    // A connected allocator cannot follow a new producer's dimensions.
    if (IsConnected()) return;
    if (!m_ring.Open(0)) return;
#endif
    const RingHeader* hdr = m_ring.Header();
    if (!hdr || hdr->width <= 0 || hdr->height <= 0 || hdr->stride <= 0)
        return;
    if (hdr->width == m_width && hdr->height == m_height && hdr->stride == m_stride)
        return;
    m_width = hdr->width;
    m_height = hdr->height;
    m_stride = hdr->stride;
    m_frameBytes = m_stride * m_height * 3 / 2;
}

CLunaBridgeStream::CLunaBridgeStream(HRESULT* phr, CSource* pParent, LPCWSTR pPinName, CLbProcAmp* pProcAmp)
    : CSourceStream(L"LunaBridge", phr, pParent, pPinName),
      m_ring(kRingName, &CamLog),
      m_procAmp(pProcAmp), m_procAmpInterface(nullptr),
      m_rotate180(false), m_loggedFirstFrame(false), m_geometryMismatch(false), m_bRgb32(false), m_rgb32BottomUp(true), m_rtNext(0), m_lastTick(0),
      m_width(kDefaultWidth), m_height(kDefaultHeight), m_stride(kDefaultWidth),
      m_frameBytes(kDefaultWidth * kDefaultHeight * 3 / 2)
{
#ifndef LB_STUDIO
    m_rotate180 = (ReadRotationDegrees() == 180.0f);
#endif
    if (m_procAmp) m_procAmpInterface = new CLbVideoProcAmp(m_procAmp, "Pin/ProcAmp");
    // Kurz auf einen lebendigen Ring warten: liegt beim Anlegen des Streams noch
    // ein verwaister Ring (Dienst gerade gestoppt/installiert), wird nicht mehr
    // dieser, sondern der geschriebene genommen.
#ifndef LB_STUDIO
    m_ring.Open(1500);
#endif
    // Geometrie VOR der Typaushandlung uebernehmen: sie bestimmt, was dieser Pin
    // ankuendigt und wie gross die Puffer sind. Ein spaeterer Wechsel laesst sich
    // in einem laufenden Graphen nicht mehr aushandeln (siehe FillBuffer).
    RefreshGeometry();
    m_frame.resize(m_frameBytes);
    m_rotated.resize(m_frameBytes);
    CamLog("Stream created: %dx%d (stride %d, %d bytes/frame)@%d, ring open=%s, rotation=%s%s",
        m_width, m_height, m_stride, m_frameBytes, kFps,
        m_ring.Header() ? "yes" : "no", m_rotate180 ? "180" : "0",
        m_ring.Header() ? "" : " (no ring yet - default geometry, taken over when it appears)");
    if (phr) *phr = S_OK;
}

CLunaBridgeStream::~CLunaBridgeStream()
{
    if (m_procAmpInterface) m_procAmpInterface->Release();
    m_procAmpInterface = nullptr;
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
#ifdef LB_STUDIO
    const long bytes = m_bRgb32 ? m_width * m_height * 4 : m_frameBytes;
    if (pSample->GetSize() < bytes) return E_FAIL;
    if (FAILED(pSample->SetActualDataLength(bytes))) return E_FAIL;
#endif

    __int64 ts = 0;
    const bool haveFrame = m_ring.ReadFrame(m_frame, ts);

    // Der Ring-Header ist die Wahrheit ueber die Geometrie, und dieser Filter
    // kuendigt bei der Aushandlung genau die an, die er vorfindet (RefreshGeometry).
    // Aendert der Dienst sie danach (Neustart mit anderen --width/--height), laesst
    // sich das in einem laufenden Graphen nicht mehr nachverhandeln: dann wuerde
    // ein falscher Ausschnitt entstehen (Stride-Versatz: diagonale Treppen,
    // Geisterbilder, Chroma landet im Y-Bereich = Graustufen). Dann lieber schwarz
    // als Muell — und den Grund laut ins Log.
    const RingHeader* hdr = m_ring.Header();
    const int rw = hdr ? hdr->width : 0;
    const int rh = hdr ? hdr->height : 0;
    const int rs = hdr ? hdr->stride : 0;
    const bool mismatch = haveFrame && hdr &&
                          (rw != m_width || rh != m_height || rs != m_stride);
    if (mismatch != m_geometryMismatch)
    {
        m_geometryMismatch = mismatch;
        if (mismatch)
            CamLog("warning: ring now provides %dx%d (Stride %d), but this pin negotiated %dx%d "
                   "(Stride %d) - so black is delivered instead of a shifted frame. Fix: reconnect "
                   "this pin, or restart the consumer, so the ring geometry is negotiated again.",
                rw, rh, rs, m_width, m_height, m_stride);
        else
            CamLog("ring again %dx%d (Stride %d) - frame is back", rw, rh, rs);
    }

    if (haveFrame && !m_loggedFirstFrame)
    {
        m_loggedFirstFrame = true;
        CamLog("first ring frame: %dx%d, Stride %d, format %s, timestamp %lld ms",
            rw, rh, rs, m_bRgb32 ? "RGB32" : "NV12", ts);
    }

    // Invariante: die Puffer unten sind immer mindestens m_frameBytes gross
    // (ReadFrame waechst nur, die Groesse kann also je nach Ring schwanken).
    if (m_frame.size() < (size_t)m_frameBytes) m_frame.resize(m_frameBytes);
    if (m_rotated.size() < (size_t)m_frameBytes) m_rotated.resize(m_frameBytes);

    if (!haveFrame || m_geometryMismatch)
    {
        // no publisher yet / falsche Geometrie: schwarz liefern statt den Graphen zu blockieren
        memset(m_frame.data(), 0x10, m_frameBytes);
#ifdef LB_STUDIO
        memset(m_frame.data() + m_stride * m_height, 128, m_frameBytes / 3);
#endif
    }

    // Die Regler wirken auf unsere Kopie (m_frame/m_rotated), nie auf den
    // geteilten Ring — andere Verbraucher sehen das unveraenderte Bild.
    const unsigned char* frame = m_frame.data();
    if (m_rotate180)
    {
        RotateNv12_180(m_frame.data(), m_rotated.data(), m_width, m_height, m_stride);
        frame = m_rotated.data();
        if (m_procAmp && !m_procAmp->Neutral())
            LbApplyProcAmp(m_rotated.data(), m_width, m_height, m_stride,
                m_procAmp->Value(LB_VPAC_BRIGHTNESS), m_procAmp->Value(LB_VPAC_CONTRAST),
                m_procAmp->Value(LB_VPAC_SATURATION));
    }
    else if (m_procAmp && !m_procAmp->Neutral())
    {
        LbApplyProcAmp(m_frame.data(), m_width, m_height, m_stride,
            m_procAmp->Value(LB_VPAC_BRIGHTNESS), m_procAmp->Value(LB_VPAC_CONTRAST),
            m_procAmp->Value(LB_VPAC_SATURATION));
    }

    if (m_bRgb32)
    {
        Nv12ToBgra(frame, m_width, m_height, m_stride, pData);
        // Nur umkehren, wenn bottom-up angefragt wurde (positives biHeight)
        if (m_rgb32BottomUp) FlipRgb32Rows((unsigned char*)pData, m_width * 4, m_height);
    }
    else memcpy(pData, frame, m_frameBytes);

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

    // Der Ring kann seit dem Anlegen des Streams erst hochgekommen sein: vor dem
    // Ankuendigen noch einmal nachsehen, welche Geometrie tatsaechlich anliegt.
    RefreshGeometry();

    VIDEOINFOHEADER vih;
    ZeroMemory(&vih, sizeof(vih));
    vih.bmiHeader.biSize = sizeof(BITMAPINFOHEADER);
    vih.bmiHeader.biWidth = m_width;
    vih.bmiHeader.biHeight = m_height;   // top-down for direct fan-out
    vih.bmiHeader.biPlanes = 1;
    vih.AvgTimePerFrame = kFrameLength;
    RECT rc = { 0, 0, m_width, m_height };
    vih.rcSource = rc;
    vih.rcTarget = rc;

    pmt->SetType(&MEDIATYPE_Video);
    pmt->SetFormatType(&FORMAT_VideoInfo);
    pmt->SetTemporalCompression(FALSE);

    if (iPosition == 0)
    {
        vih.bmiHeader.biBitCount = 12;
        vih.bmiHeader.biCompression = MAKEFOURCC('N', 'V', '1', '2');
        vih.bmiHeader.biSizeImage = m_frameBytes;
        pmt->SetSubtype(&MEDIASUBTYPE_NV12);
        pmt->SetSampleSize(m_frameBytes);
    }
    else
    {
        vih.bmiHeader.biBitCount = 32;
        vih.bmiHeader.biCompression = BI_RGB;
        vih.bmiHeader.biSizeImage = m_width * m_height * 4;
        pmt->SetSubtype(&MEDIASUBTYPE_RGB32);
        pmt->SetSampleSize(m_width * m_height * 4);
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
    RefreshGeometry();
    if (pvih->bmiHeader.biWidth != m_width || abs((int)pvih->bmiHeader.biHeight) != m_height)
        return E_INVALIDARG;

    m_rgb32BottomUp = (pvih->bmiHeader.biHeight > 0);
    if (m_bRgb32 != isRgb32)
        CamLog("pin format: %s, row order %s", isRgb32 ? "RGB32" : "NV12",
            m_rgb32BottomUp ? "bottom-up" : "top-down");
    m_bRgb32 = isRgb32;
    return S_OK;
}

HRESULT CLunaBridgeStream::DecideBufferSize(IMemAllocator* pAlloc, ALLOCATOR_PROPERTIES* pRequest)
{
    HRESULT hr;
    CAutoLock cAutoLock(m_pFilter->pStateLock());

    if (pRequest->cBuffers == 0) pRequest->cBuffers = 2;

    const int bytes = m_bRgb32 ? m_width * m_height * 4 : m_frameBytes;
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
    // Kein Protokoll je Anfrage: die interessanten Schnittstellen melden sich
    // weiter unten selbst (Formatdialog), der Rest waere nur Rauschen.
    if (riid == IID_IAMStreamConfig)
        return GetInterface(static_cast<IAMStreamConfig*>(this), ppv);
    if (riid == IID_IAMVideoCompression)
    {
        CamLog("Pin: IAMVideoCompression requested (format dialog)");
        return GetInterface(static_cast<IAMVideoCompression*>(this), ppv);
    }
    if (riid == IID_IKsPropertySet)
        return GetInterface(static_cast<IKsPropertySet*>(this), ppv);
    if (IsEqualGUID(riid, IID_LB_IKsControl))
        return GetInterface(static_cast<ILbKsControl*>(this), ppv);
    if (riid == __uuidof(ISpecifyPropertyPages))
        return GetInterface(static_cast<ISpecifyPropertyPages*>(this), ppv);
    if (riid == IID_IAMVideoProcAmp)
    {
        CamLog("Pin: IAMVideoProcAmp requested");
        return m_procAmpInterface ? m_procAmpInterface->QueryInterface(riid, ppv) : E_NOINTERFACE;
    }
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
    CamLog("Pin/IAMStreamConfig: GetNumberOfCapabilities");
    if (piCount == NULL || piSize == NULL) return E_POINTER;
    *piCount = 2;                              // NV12 and RGB32
    *piSize = sizeof(VIDEO_STREAM_CONFIG_CAPS); // the caller sizes its caps buffer from this
    return S_OK;
}

STDMETHODIMP CLunaBridgeStream::GetStreamCaps(int iIndex, AM_MEDIA_TYPE** ppmt, BYTE* pSCC)
{
    CamLog("Pin/IAMStreamConfig: GetStreamCaps");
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
    CamLog("Pin/IAMStreamConfig: GetFormat");
    if (ppmt == NULL) return E_POINTER;

    CMediaType mt;
    HRESULT hr = GetMediaType(m_bRgb32 ? 1 : 0, &mt);
    if (FAILED(hr)) return hr;

    *ppmt = CreateMediaType(&mt);
    return *ppmt ? S_OK : E_OUTOFMEMORY;
}

STDMETHODIMP CLunaBridgeStream::SetFormat(AM_MEDIA_TYPE* pmt)
{
    CamLog("Pin/IAMStreamConfig: SetFormat");
    if (pmt == NULL) return E_INVALIDARG;
    if (pmt->majortype != MEDIATYPE_Video) return E_INVALIDARG;
    if (pmt->formattype != FORMAT_VideoInfo) return E_INVALIDARG;

    const bool isNv12 = (pmt->subtype == MEDIASUBTYPE_NV12);
    const bool isRgb32 = (pmt->subtype == MEDIASUBTYPE_RGB32);
    if (!isNv12 && !isRgb32) return E_INVALIDARG;

    if (pmt->pbFormat == NULL) return E_INVALIDARG;
    VIDEOINFOHEADER* pvih = (VIDEOINFOHEADER*)pmt->pbFormat;
    RefreshGeometry();
    if (pvih->bmiHeader.biWidth != m_width || pvih->bmiHeader.biHeight != m_height)
        return E_INVALIDARG; // we only publish the geometry the ring currently has

    m_bRgb32 = isRgb32;
    return S_OK;
}

//---------------------------------------------------------------------------
// IKsPropertySet / IKsControl / ISpecifyPropertyPages
//---------------------------------------------------------------------------
STDMETHODIMP CLunaBridgeStream::Set(REFGUID guidPropSet, DWORD dwPropID, LPVOID pInstanceData,
                                    DWORD cbInstanceData, LPVOID pPropData, DWORD cbPropData)
{
    if (IsEqualGUID(guidPropSet, PROPSETID_LB_VIDEOPROCAMP))
    {
        if (!m_procAmp) return E_PROP_SET_UNSUPPORTED;
        return LbProcAmpSet(*m_procAmp, "Pin/ProcAmp", guidPropSet, dwPropID,
                            pInstanceData, cbInstanceData, pPropData, cbPropData);
    }
    return E_PROP_SET_UNSUPPORTED; // the pin category is read-only metadata
}

STDMETHODIMP CLunaBridgeStream::Get(REFGUID guidPropSet, DWORD dwPropID, LPVOID pInstanceData,
                                    DWORD cbInstanceData, LPVOID pPropData, DWORD cbPropData,
                                    DWORD* pcbReturned)
{
    if (IsEqualGUID(guidPropSet, PROPSETID_LB_VIDEOPROCAMP))
    {
        if (!m_procAmp) return E_PROP_SET_UNSUPPORTED;
        return LbProcAmpGet(*m_procAmp, "Pin/ProcAmp", guidPropSet, dwPropID,
                            pInstanceData, cbInstanceData, pPropData, cbPropData, pcbReturned);
    }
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
    if (IsEqualGUID(guidPropSet, PROPSETID_LB_VIDEOPROCAMP))
        return LbProcAmpQuerySupported("Pin/ProcAmp", guidPropSet, dwPropID, pTypeSupport);
    if (IsEqualGUID(guidPropSet, AMPROPSETID_Pin) && dwPropID == AMPROPERTY_PIN_CATEGORY)
    {
        *pTypeSupport = KSPROPERTY_SUPPORT_GET;           // read-only
        return S_OK;
    }
    return E_PROP_SET_UNSUPPORTED;
}

STDMETHODIMP CLunaBridgeStream::KsProperty(void* property, ULONG propertyLength,
                                           void* propertyData, ULONG dataLength, ULONG* bytesReturned)
{
    if (!m_procAmp) return E_PROP_SET_UNSUPPORTED;
    return LbProcAmpKsProperty(*m_procAmp, "Pin/ProcAmp", property, propertyLength,
                               propertyData, dataLength, bytesReturned);
}

STDMETHODIMP CLunaBridgeStream::KsMethod(void*, ULONG, void*, ULONG, ULONG*)
{
    CamLog("Pin/ProcAmp: KsMethod requested -> not supported");
    return E_NOTIMPL;
}

STDMETHODIMP CLunaBridgeStream::KsEvent(void*, ULONG, void*, ULONG, ULONG*)
{
    CamLog("Pin/ProcAmp: KsEvent requested -> not supported");
    return E_NOTIMPL;
}

STDMETHODIMP CLunaBridgeStream::GetPages(CAUUID* pPages)
{
    CamLog("Pin: GetPages requested (property dialog)");
    return LbFillProcAmpPages(pPages);
}

CLbVideoProcAmp* CLunaBridgeStream::ProcAmpInterface()
{
    return m_procAmpInterface;
}

//---------------------------------------------------------------------------
// IAMVideoCompression (am Pin)
//---------------------------------------------------------------------------
STDMETHODIMP CLunaBridgeStream::put_KeyFrameRate(long)
{
    CamLog("Pin/IAMVideoCompression: key frame rate -> rejected (uncompressed)");
    return E_NOTIMPL;
}

STDMETHODIMP CLunaBridgeStream::get_KeyFrameRate(long* pKeyFrameRate)
{
    CamLog("Pin/IAMVideoCompression: get_KeyFrameRate");
    if (pKeyFrameRate == nullptr) return E_POINTER;
    *pKeyFrameRate = 0;   // unkomprimiert: keine Schluesselbilder
    return S_OK;
}

STDMETHODIMP CLunaBridgeStream::put_PFramesPerKeyFrame(long)
{
    CamLog("Pin/IAMVideoCompression: put_PFramesPerKeyFrame");
    return E_NOTIMPL;
}

STDMETHODIMP CLunaBridgeStream::get_PFramesPerKeyFrame(long* pPFramesPerKeyFrame)
{
    CamLog("Pin/IAMVideoCompression: get_PFramesPerKeyFrame");
    if (pPFramesPerKeyFrame == nullptr) return E_POINTER;
    *pPFramesPerKeyFrame = 0;
    return S_OK;
}

STDMETHODIMP CLunaBridgeStream::put_Quality(double)
{
    CamLog("Pin/IAMVideoCompression: put_Quality");
    return S_OK;    // ohne Wirkung: das Bild kommt unkomprimiert aus dem Ring
}

STDMETHODIMP CLunaBridgeStream::get_Quality(double* pQuality)
{
    CamLog("Pin/IAMVideoCompression: get_Quality");
    if (pQuality == nullptr) return E_POINTER;
    *pQuality = 1.0;
    return S_OK;
}

STDMETHODIMP CLunaBridgeStream::put_WindowSize(DWORDLONG)
{
    CamLog("Pin/IAMVideoCompression: put_WindowSize");
    return S_OK;
}

STDMETHODIMP CLunaBridgeStream::get_WindowSize(DWORDLONG* pWindowSize)
{
    CamLog("Pin/IAMVideoCompression: get_WindowSize");
    if (pWindowSize == nullptr) return E_POINTER;
    *pWindowSize = 0;
    return S_OK;
}

STDMETHODIMP CLunaBridgeStream::GetInfo(LPWSTR pszVersion, int* pcbVersion, LPWSTR pszDescription,
    int* pcbDescription, long* pDefaultKeyFrameRate, long* pDefaultPFramesPerKey,
    double* pDefaultQuality, long* pCapabilities)
{
    CamLog("Pin/IAMVideoCompression: GetInfo");

    // Die Puffergroessen kommen in Byte und gehen in Byte zurueck.
    auto copyText = [](LPWSTR dst, int* pcb, const wchar_t* src)
    {
        if (dst == nullptr || pcb == nullptr || *pcb <= 0) return;
        const int room = *pcb / (int)sizeof(WCHAR);
        int i = 0;
        for (; i < room - 1 && src[i] != 0; i++) dst[i] = src[i];
        dst[i] = 0;
        *pcb = (i + 1) * (int)sizeof(WCHAR);
    };
    copyText(pszVersion, pcbVersion, L"1.0");
    copyText(pszDescription, pcbDescription, L"LunaBridge NV12, uncompressed");

    if (pDefaultKeyFrameRate) *pDefaultKeyFrameRate = 0;
    if (pDefaultPFramesPerKey) *pDefaultPFramesPerKey = 0;
    if (pDefaultQuality) *pDefaultQuality = 1.0;
    if (pCapabilities) *pCapabilities = 0;
    return S_OK;
}

STDMETHODIMP CLunaBridgeStream::OverrideKeyFrame(long)
{
    CamLog("Pin/IAMVideoCompression: OverrideKeyFrame");
    return E_NOTIMPL;
}

STDMETHODIMP CLunaBridgeStream::OverrideFrameSize(long, long)
{
    CamLog("Pin/IAMVideoCompression: OverrideFrameSize");
    return E_NOTIMPL;
}

//---------------------------------------------------------------------------
// Filter
//---------------------------------------------------------------------------
// Der Dialog "Datenstromformat" (CLSID {71F96467} aus kswdmcap.ax) fragt den
// FILTER nach IAMStreamConfig. Unser Filter hat genau einen Pin, der die
// Schnittstelle schon fuehrt — also reichen wir die vier Aufrufe dorthin
// weiter, statt die Formate ein zweites Mal zu beschreiben.
class CLbFilterStreamConfig : public IAMStreamConfig
{
public:
    CLbFilterStreamConfig(CSource* owner, const char* who)
        : m_owner(owner), m_who(who), m_ref(1) {}

    STDMETHODIMP QueryInterface(REFIID riid, void** ppv) override
    {
        if (ppv == nullptr) return E_POINTER;
        if (riid == IID_IUnknown || riid == IID_IAMStreamConfig)
        {
            *ppv = static_cast<IAMStreamConfig*>(this);
            AddRef();
            return S_OK;
        }
        *ppv = nullptr;
        CamLog("%s: other interface requested -> rejected", m_who);
        return E_NOINTERFACE;
    }
    STDMETHODIMP_(ULONG) AddRef() override { return (ULONG)InterlockedIncrement(&m_ref); }
    STDMETHODIMP_(ULONG) Release() override
    {
        const ULONG n = (ULONG)InterlockedDecrement(&m_ref);
        if (n == 0) delete this;
        return n;
    }

    STDMETHODIMP SetFormat(AM_MEDIA_TYPE* pmt) override
    { return Forward(&IAMStreamConfig::SetFormat, pmt); }
    STDMETHODIMP GetFormat(AM_MEDIA_TYPE** ppmt) override
    { return Forward(&IAMStreamConfig::GetFormat, ppmt); }
    STDMETHODIMP GetNumberOfCapabilities(int* piCount, int* piSize) override
    { return Forward(&IAMStreamConfig::GetNumberOfCapabilities, piCount, piSize); }
    STDMETHODIMP GetStreamCaps(int iIndex, AM_MEDIA_TYPE** ppmt, BYTE* pSCC) override
    { return Forward(&IAMStreamConfig::GetStreamCaps, iIndex, ppmt, pSCC); }

private:
    // Der Pin wird erst hier geholt: er existiert erst nach dem Filter.
    IAMStreamConfig* Pin()
    {
        if (m_owner == nullptr || m_owner->GetPinCount() < 1) return nullptr;
        IAMStreamConfig* cfg = nullptr;
        CBasePin* pin = m_owner->GetPin(0);
        if (pin != nullptr && FAILED(pin->QueryInterface(IID_IAMStreamConfig, (void**)&cfg)))
            cfg = nullptr;
        return cfg;
    }

    template <typename Fn, typename... Args>
    HRESULT Forward(Fn method, Args... args)
    {
        IAMStreamConfig* p = Pin();
        if (p == nullptr)
        {
            CamLog("%s: no pin available -> E_FAIL", m_who);
            return E_FAIL;
        }
        const HRESULT hr = (p->*method)(args...);
        p->Release();
        return hr;
    }

    CSource* m_owner;
    const char* m_who;
    volatile LONG m_ref;
};

class CLunaBridgeFilter : public CSource, public IKsPropertySet, public ILbKsControl,
                          public ISpecifyPropertyPages
{
public:
    // Mehrere zusaetzliche Schnittstellen zu erben heisst: jede bringt ihr
    // eigenes IUnknown mit. Das Makro stellt die drei Methoden fuer alle bereit.
    DECLARE_IUNKNOWN

    static CUnknown* WINAPI CreateInstance(LPUNKNOWN lpunk, HRESULT* phr);

    // Der Dialog fragt den Filter nach der Seite und danach nach dem
    // Eigenschaftssatz — deshalb beantwortet er dieselben Anfragen wie der Pin.
    STDMETHODIMP NonDelegatingQueryInterface(REFIID riid, void** ppv) override;

    STDMETHODIMP Set(REFGUID guidPropSet, DWORD dwPropID, LPVOID pInstanceData,
                     DWORD cbInstanceData, LPVOID pPropData, DWORD cbPropData) override;
    STDMETHODIMP Get(REFGUID guidPropSet, DWORD dwPropID, LPVOID pInstanceData,
                     DWORD cbInstanceData, LPVOID pPropData, DWORD cbPropData,
                     DWORD* pcbReturned) override;
    STDMETHODIMP QuerySupported(REFGUID guidPropSet, DWORD dwPropID, DWORD* pTypeSupport) override;

    STDMETHODIMP KsProperty(void* property, ULONG propertyLength,
                            void* propertyData, ULONG dataLength, ULONG* bytesReturned) override;
    STDMETHODIMP KsMethod(void* method, ULONG methodLength,
                          void* methodData, ULONG dataLength, ULONG* bytesReturned) override;
    STDMETHODIMP KsEvent(void* event, ULONG eventLength,
                         void* eventData, ULONG dataLength, ULONG* bytesReturned) override;

    STDMETHODIMP GetPages(CAUUID* pPages) override;

    // IAMStreamConfig am Filter (siehe CLbFilterStreamConfig).
    CLbFilterStreamConfig* StreamConfigInterface();

private:
    CLunaBridgeFilter(LPUNKNOWN lpunk, HRESULT* phr)
        : CSource(LBCAM_FRIENDLY_NAME, lpunk, CLSID_LunaBridgeVirtualCam),
          m_procAmpInterface(nullptr), m_streamConfigInterface(nullptr)
    {
        m_paStreams = (CSourceStream**)new CLunaBridgeStream * [1];
        if (phr) *phr = S_OK;
        // Filter und Pin teilen sich einen Stand der Regler.
        m_procAmpInterface = new CLbVideoProcAmp(&m_procAmp, "Filter/ProcAmp");
        m_paStreams[0] = new CLunaBridgeStream(phr, this, LBCAM_PIN_NAME, &m_procAmp);
    }

    ~CLunaBridgeFilter()
    {
        if (m_procAmpInterface) m_procAmpInterface->Release();
        m_procAmpInterface = nullptr;
        if (m_streamConfigInterface) m_streamConfigInterface->Release();
        m_streamConfigInterface = nullptr;
    }

    CLbProcAmp m_procAmp;
    CLbVideoProcAmp* m_procAmpInterface;
    CLbFilterStreamConfig* m_streamConfigInterface;
};

CUnknown* WINAPI CLunaBridgeFilter::CreateInstance(LPUNKNOWN lpunk, HRESULT* phr)
{
    return new CLunaBridgeFilter(lpunk, phr);
}

//---------------------------------------------------------------------------
// Filter: Eigenschaftsdialog
//---------------------------------------------------------------------------
STDMETHODIMP CLunaBridgeFilter::NonDelegatingQueryInterface(REFIID riid, void** ppv)
{
    if (ppv == NULL) return E_POINTER;
    if (riid == IID_IKsPropertySet)
        return GetInterface(static_cast<IKsPropertySet*>(this), ppv);
    if (IsEqualGUID(riid, IID_LB_IKsControl))
        return GetInterface(static_cast<ILbKsControl*>(this), ppv);
    if (riid == __uuidof(ISpecifyPropertyPages))
        return GetInterface(static_cast<ISpecifyPropertyPages*>(this), ppv);
    if (riid == IID_IAMVideoProcAmp)
    {
        CamLog("Filter: IAMVideoProcAmp requested");
        return m_procAmpInterface ? m_procAmpInterface->QueryInterface(riid, ppv) : E_NOINTERFACE;
    }
    if (riid == IID_IAMStreamConfig)
    {
        CamLog("Filter: IAMStreamConfig requested (format dialog)");
        CLbFilterStreamConfig* cfg = StreamConfigInterface();
        return cfg ? cfg->QueryInterface(riid, ppv) : E_NOINTERFACE;
    }
    if (riid == IID_IAMVideoCompression || riid == IID_IPin)
    {
        // Der Formatdialog fragt alles drei am selben Objekt an: StreamConfig,
        // VideoCompression und IPin. Je nach Gegenueber ist das der Filter —
        // dann reichen wir an unseren Ausgangs-Pin weiter (der Dialog arbeitet
        // dort mit ConnectedTo/QueryAccept weiter).
        CamLog(riid == IID_IPin
            ? "Filter: IPin requested (format dialog)"
            : "Filter: IAMVideoCompression requested (format dialog)");
        CBasePin* p = GetPin(0);
        return p ? p->QueryInterface(riid, ppv) : E_NOINTERFACE;
    }
    return CSource::NonDelegatingQueryInterface(riid, ppv);
}

STDMETHODIMP CLunaBridgeFilter::Set(REFGUID guidPropSet, DWORD dwPropID, LPVOID pInstanceData,
                                    DWORD cbInstanceData, LPVOID pPropData, DWORD cbPropData)
{
    return LbProcAmpSet(m_procAmp, "Filter/ProcAmp", guidPropSet, dwPropID,
                        pInstanceData, cbInstanceData, pPropData, cbPropData);
}

STDMETHODIMP CLunaBridgeFilter::Get(REFGUID guidPropSet, DWORD dwPropID, LPVOID pInstanceData,
                                    DWORD cbInstanceData, LPVOID pPropData, DWORD cbPropData,
                                    DWORD* pcbReturned)
{
    if (pcbReturned) *pcbReturned = 0;
    return LbProcAmpGet(m_procAmp, "Filter/ProcAmp", guidPropSet, dwPropID,
                        pInstanceData, cbInstanceData, pPropData, cbPropData, pcbReturned);
}

STDMETHODIMP CLunaBridgeFilter::QuerySupported(REFGUID guidPropSet, DWORD dwPropID, DWORD* pTypeSupport)
{
    if (pTypeSupport == NULL) return E_POINTER;
    return LbProcAmpQuerySupported("Filter/ProcAmp", guidPropSet, dwPropID, pTypeSupport);
}

STDMETHODIMP CLunaBridgeFilter::KsProperty(void* property, ULONG propertyLength,
                                           void* propertyData, ULONG dataLength, ULONG* bytesReturned)
{
    return LbProcAmpKsProperty(m_procAmp, "Filter/ProcAmp", property, propertyLength,
                               propertyData, dataLength, bytesReturned);
}

STDMETHODIMP CLunaBridgeFilter::KsMethod(void*, ULONG, void*, ULONG, ULONG*)
{
    CamLog("Filter/ProcAmp: KsMethod requested -> not supported");
    return E_NOTIMPL;
}

STDMETHODIMP CLunaBridgeFilter::KsEvent(void*, ULONG, void*, ULONG, ULONG*)
{
    CamLog("Filter/ProcAmp: KsEvent requested -> not supported");
    return E_NOTIMPL;
}

STDMETHODIMP CLunaBridgeFilter::GetPages(CAUUID* pPages)
{
    CamLog("Filter: GetPages requested (property dialog)");
    return LbFillProcAmpPages(pPages);
}

// Erst hier erzeugt: die Klasse braucht einen vollstaendigen Filter.
CLbFilterStreamConfig* CLunaBridgeFilter::StreamConfigInterface()
{
    if (m_streamConfigInterface == nullptr)
        m_streamConfigInterface = new CLbFilterStreamConfig(this, "Filter/StreamConfig");
    return m_streamConfigInterface;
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


// Vom Linker gesetzte Basis DIESES Moduls. Anders als g_hInst immer korrekt.
extern "C" IMAGE_DOS_HEADER __ImageBase;

static HRESULT RegisterClsidKey(bool reg)
{
    wchar_t kClsidString[40];
    if (!StringFromGUID2(CLSID_LunaBridgeVirtualCam, kClsidString, 40)) return E_FAIL;
    // HKEY_CLASSES_ROOT ist eine zusammengesetzte Sicht: wohin ein Schreibzugriff faellt,
    // haengt vom Token ab. Hier landet er trotz erhoehter Rechte in HKCU\Software\Classes -
    // die Kamera waere dann nur fuer einen Benutzer sichtbar. Fuer eine maschinenweite
    // Installation wird deshalb explizit HKLM adressiert.
    HKEY hKey;
    LONG r = RegCreateKeyExW(HKEY_LOCAL_MACHINE, (std::wstring(L"Software\\Classes\\CLSID\\") + kClsidString).c_str(),
                             0, NULL, 0, KEY_WRITE, NULL, &hKey, NULL);
    if (r != ERROR_SUCCESS) return HRESULT_FROM_WIN32(r);

    // NICHT g_hInst verwenden: ist es NULL (das baseclasses-DllMain laeuft hier nicht),
    // liefert GetModuleFileNameW den HOSTPROZESS - bei "regsvr32 /s foo.ax" also
    // C:\Windows\system32\regsvr32.exe. COM wuerde dann regsvr32 als In-Proc-Server
    // laden und die Kamera erschiene nie. __ImageBase ist die Modulbasis und immer richtig.
    wchar_t module[MAX_PATH];
    if (GetModuleFileNameW((HMODULE)&__ImageBase, module, MAX_PATH) == 0)
        return HRESULT_FROM_WIN32(GetLastError());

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
        RegDeleteTreeW(HKEY_LOCAL_MACHINE, (std::wstring(L"Software\\Classes\\CLSID\\") + kClsidString).c_str());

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
