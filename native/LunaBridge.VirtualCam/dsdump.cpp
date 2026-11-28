// dsdump — enumerate the DirectShow video input devices and dump their pins and
// media types. Diagnostic helper for the LunaBridge virtual camera.
#include <windows.h>
#include <dshow.h>
#include <ocidl.h>   // ISpecifyPropertyPages
#include <stdio.h>

#pragma comment(lib, "strmiids.lib")
#pragma comment(lib, "ole32.lib")
#pragma comment(lib, "oleaut32.lib")

static void PrintGuid(const char* label, const GUID& g)
{
    printf("      %s {%08lX-%04X-%04X-%02X%02X-%02X%02X%02X%02X%02X%02X}\n",
        label, g.Data1, g.Data2, g.Data3,
        g.Data4[0], g.Data4[1], g.Data4[2], g.Data4[3], g.Data4[4], g.Data4[5], g.Data4[6], g.Data4[7]);
}

static const char* PinDirStr(PIN_DIRECTION d) { return d == PINDIR_INPUT ? "in " : "out"; }

// mtype.h's DeleteMediaType lives in the baseclasses; this dump tool stays
// header-light, so free the AM_MEDIA_TYPE by hand.
static void FreeMt(AM_MEDIA_TYPE* f)
{
    if (!f) return;
    if (f->cbFormat && f->pbFormat) CoTaskMemFree(f->pbFormat);
    CoTaskMemFree(f);
}

// ---------------------------------------------------------------------------
// Videoeigenschaften (ProcAmp) pruefen: genau die Anfragen, die der Dialog
// "Video konfigurieren" an das Geraet stellt — ueber alle drei Wege.
// ---------------------------------------------------------------------------
namespace {

struct LB_KSPROPERTY { GUID Set; ULONG Id; ULONG Flags; };
struct LB_VIDEOPROCAMP_S { LB_KSPROPERTY Property; LONG Value; LONG Flags; LONG Capabilities; };

// {C6E13360-30AC-11D0-A18C-00A0C9118956} PROPSETID_VIDCAP_VIDEOPROCAMP
static const GUID kProcAmpSet = { 0xc6e13360, 0x30ac, 0x11d0, { 0xa1, 0x8c, 0x00, 0xa0, 0xc9, 0x11, 0x89, 0x56 } };
// {28F54685-06FD-11D2-B27A-00A0C9223196} IKsControl (ksproxy.h)
static const GUID kIidKsControl = { 0x28f54685, 0x06fd, 0x11d2, { 0xb2, 0x7a, 0x00, 0xa0, 0xc9, 0x22, 0x31, 0x96 } };

// Die Eigenschaftsseiten aus kswdmcap.ax (HKLM\Software\Classes\CLSID)
static const GUID kPageVideoProcAmp      = { 0x71f96464, 0x78f3, 0x11d0, { 0xa1, 0x8c, 0x00, 0xa0, 0xc9, 0x11, 0x89, 0x56 } };
static const GUID kPageCameraControl     = { 0x71f96465, 0x78f3, 0x11d0, { 0xa1, 0x8c, 0x00, 0xa0, 0xc9, 0x11, 0x89, 0x56 } };
static const GUID kPageVideoStreamConfig = { 0x71f96467, 0x78f3, 0x11d0, { 0xa1, 0x8c, 0x00, 0xa0, 0xc9, 0x11, 0x89, 0x56 } };

// Beantwortet Anfragen wahlweise vom Pin oder vom Filter und schreibt mit,
// was gefragt wurde. Damit laesst sich pruefen, ob eine Seite beides braucht.
class CLbCombo : public IUnknown
{
public:
    CLbCombo(IUnknown* pin, IUnknown* filter) : m_pin(pin), m_filter(filter), m_ref(1)
    {
        m_pin->AddRef();
        m_filter->AddRef();
    }

    STDMETHODIMP QueryInterface(REFIID riid, void** ppv) override
    {
        if (ppv == nullptr) return E_POINTER;
        if (riid == IID_IUnknown)
        {
            *ppv = static_cast<IUnknown*>(this);
            AddRef();
            printf("      Kombi: IUnknown -> dieses Objekt\n");
            return S_OK;
        }
        const bool fromFilter = (riid == IID_IBaseFilter || riid == IID_IPersist ||
                                 riid == IID_IMediaFilter || riid == IID_IEnumPins);
        IUnknown* src = fromFilter ? m_filter : m_pin;
        const HRESULT hr = src->QueryInterface(riid, ppv);
        printf("      Kombi: %08lX-%04X-%04X-%02X%02X-%02X%02X%02X%02X%02X%02X -> %s 0x%08lX%s\n",
            (unsigned long)riid.Data1, (unsigned)riid.Data2, (unsigned)riid.Data3,
            riid.Data4[0], riid.Data4[1], riid.Data4[2], riid.Data4[3],
            riid.Data4[4], riid.Data4[5], riid.Data4[6], riid.Data4[7],
            fromFilter ? "FILTER" : "PIN", (unsigned long)hr,
            FAILED(hr) ? "  <== FEHLT" : "");
        return hr;
    }
    STDMETHODIMP_(ULONG) AddRef() override { return (ULONG)InterlockedIncrement(&m_ref); }
    STDMETHODIMP_(ULONG) Release() override
    {
        const ULONG n = (ULONG)InterlockedDecrement(&m_ref);
        if (n == 0) { m_pin->Release(); m_filter->Release(); delete this; }
        return n;
    }

private:
    IUnknown* m_pin;
    IUnknown* m_filter;
    volatile LONG m_ref;
};

// Reicht jede Anfrage an das echte Geraet weiter und schreibt mit, wonach
// gefragt wird. Zeigt, welche Schnittstelle einer Seite noch fehlt, wenn
// SetObjects mit E_NOINTERFACE abbricht.
class CLbSpy : public IUnknown
{
public:
    CLbSpy(IUnknown* inner) : m_inner(inner), m_ref(1) { m_inner->AddRef(); }

    STDMETHODIMP QueryInterface(REFIID riid, void** ppv) override
    {
        printf("      Seite fragt %08lX-%04X-%04X-%02X%02X-%02X%02X%02X%02X%02X%02X\n",
            (unsigned long)riid.Data1, (unsigned)riid.Data2, (unsigned)riid.Data3,
            riid.Data4[0], riid.Data4[1], riid.Data4[2], riid.Data4[3],
            riid.Data4[4], riid.Data4[5], riid.Data4[6], riid.Data4[7]);
        const HRESULT hr = m_inner->QueryInterface(riid, ppv);
        printf("         -> 0x%08lX%s\n", (unsigned long)hr, FAILED(hr) ? "   <== FEHLT" : "");
        return hr;
    }
    STDMETHODIMP_(ULONG) AddRef() override { return (ULONG)InterlockedIncrement(&m_ref); }
    STDMETHODIMP_(ULONG) Release() override
    {
        const ULONG n = (ULONG)InterlockedDecrement(&m_ref);
        if (n == 0) { m_inner->Release(); delete this; }
        return n;
    }

private:
    IUnknown* m_inner;
    volatile LONG m_ref;
};

// CLSID_NullRenderer ist im SDK nicht ueberall deklariert — hier lokal.
static const GUID kClsidNullRenderer =
    { 0xc1f400a4, 0x3f08, 0x11d3, { 0x9f, 0x0b, 0x00, 0x60, 0x08, 0x03, 0x9e, 0x37 } };

// Erster Pin in der gewuenschten Richtung.
static IPin* FindPin(IBaseFilter* f, PIN_DIRECTION dir)
{
    if (f == nullptr) return nullptr;
    IEnumPins* e = NULL;
    if (FAILED(f->EnumPins(&e)) || e == nullptr) return nullptr;
    IPin* p = NULL;
    ULONG got = 0;
    while (e->Next(1, &p, &got) == S_OK && got == 1)
    {
        PIN_DIRECTION d;
        if (SUCCEEDED(p->QueryDirection(&d)) && d == dir) { e->Release(); return p; }
        p->Release();
    }
    e->Release();
    return nullptr;
}

// Der erste Ausgangs-Pin des Filters (fuer Seitentests: der Formatdialog
// arbeitet auf dem Pin, nicht auf dem Filter).
static IUnknown* FirstPin(IBaseFilter* f)
{
    if (f == nullptr) return nullptr;
    IEnumPins* e = NULL;
    if (FAILED(f->EnumPins(&e)) || e == nullptr) return nullptr;
    IPin* p = NULL;
    ULONG got = 0;
    IUnknown* out = nullptr;
    if (SUCCEEDED(e->Next(1, &p, &got)) && got == 1 && p != nullptr) out = p;
    e->Release();
    return out;
}

// Der Dialog gibt jeder Seite einen Platz (IPropertyPageSite) und ein Fenster.
// Ohne beides greift eine Seite ins Leere — der Test muss das nachstellen.
class CLbPageSite : public IPropertyPageSite
{
public:
    CLbPageSite() : m_ref(1) {}

    STDMETHODIMP QueryInterface(REFIID riid, void** ppv) override
    {
        if (ppv == nullptr) return E_POINTER;
        if (riid == IID_IUnknown || riid == IID_IPropertyPageSite)
        {
            *ppv = static_cast<IPropertyPageSite*>(this);
            AddRef();
            return S_OK;
        }
        *ppv = nullptr;
        return E_NOINTERFACE;
    }
    STDMETHODIMP_(ULONG) AddRef() override { return (ULONG)InterlockedIncrement(&m_ref); }
    STDMETHODIMP_(ULONG) Release() override
    {
        const ULONG n = (ULONG)InterlockedDecrement(&m_ref);
        if (n == 0) delete this;
        return n;
    }

    STDMETHODIMP OnStatusChange(DWORD) override
    {
        printf("      Seite meldet: Werte geaendert\n");
        return S_OK;
    }
    STDMETHODIMP GetLocaleID(LCID* pLocaleID) override
    {
        if (pLocaleID == nullptr) return E_POINTER;
        *pLocaleID = 0x0407;   // Deutsch, wie der Dialog es hier zeigt
        return S_OK;
    }
    STDMETHODIMP GetPageContainer(IUnknown** ppUnk) override
    {
        if (ppUnk == nullptr) return E_POINTER;
        *ppUnk = nullptr;
        return E_NOTIMPL;
    }
    STDMETHODIMP TranslateAccelerator(MSG*) override { return S_FALSE; }

private:
    volatile LONG m_ref;
};

// Ein verstecktes Fenster als Elternfenster der Seite.
static HWND HostWindow()
{
    // Achtung: "s_host" ist in winsock2.h ein Alt-Makro (S_un.S_un_b.s_b2) —
    // der Bezeichner wuerde zerlegt.
    static HWND s_pageHost = NULL;
    if (s_pageHost != NULL) return s_pageHost;
    static const char* kClass = "LbPageHost";
    WNDCLASSA wc; ZeroMemory(&wc, sizeof(wc));
    wc.lpfnWndProc = DefWindowProcA;
    wc.hInstance = GetModuleHandleA(NULL);
    wc.lpszClassName = kClass;
    RegisterClassA(&wc);
    s_pageHost = CreateWindowExA(0, kClass, "LbPageHost", WS_OVERLAPPED,
        0, 0, 600, 400, NULL, NULL, wc.hInstance, NULL);
    return s_pageHost;
}

// Kommt die Seite mit unserem Geraet hoch? Erzeugen, IPropertyPage holen,
// unser Objekt hineingeben. Genau das tut der Dialog, bevor er sich zeigt.
static void ProbePropertyPage(IUnknown* obj, const char* who, const GUID& pageClsid, const char* pageName)
{
    printf("-- Eigenschaftsseite %s an %s --\n", pageName, who);
    IPropertyPage* page = NULL;
    HRESULT hr = CoCreateInstance(pageClsid, NULL, CLSCTX_INPROC_SERVER, IID_IPropertyPage, (void**)&page);
    printf("   CoCreateInstance hr=0x%08lX\n", (unsigned long)hr);
    if (FAILED(hr) || !page) { printf("\n"); return; }

    PROPPAGEINFO info; ZeroMemory(&info, sizeof(info));
    if (SUCCEEDED(page->GetPageInfo(&info)))
    {
        printf("   Seite: '%ls' (%lu x %lu)\n", info.pszTitle ? info.pszTitle : L"?",
            (unsigned long)info.size.cx, (unsigned long)info.size.cy);
        if (info.pszTitle) CoTaskMemFree(info.pszTitle);
        if (info.pszDocString) CoTaskMemFree(info.pszDocString);
        if (info.pszHelpFile) CoTaskMemFree(info.pszHelpFile);
    }
    CLbPageSite* site = new CLbPageSite();
    hr = page->SetPageSite(site);
    printf("   SetPageSite hr=0x%08lX\n", (unsigned long)hr);

    hr = page->SetObjects(1, &obj);
    printf("   SetObjects(unser Geraet) hr=0x%08lX\n", (unsigned long)hr);

    // Ab hier laeuft genau das, was der Dialog im Betrieb tut: Fenster
    // erzeugen, Werte lesen, Aenderungen annehmen.
    HWND host = HostWindow();
    if (host != NULL && SUCCEEDED(hr))
    {
        RECT rc; SetRect(&rc, 0, 0, 600, 400);
        hr = page->Activate(host, &rc, FALSE);
        printf("   Activate(verstecktes Fenster) hr=0x%08lX\n", (unsigned long)hr);
        if (SUCCEEDED(hr))
        {
            hr = page->Apply();
            printf("   Apply() hr=0x%08lX\n", (unsigned long)hr);
            page->Deactivate();
            printf("   Deactivate()\n");
        }
    }
    page->SetObjects(0, NULL);
    page->SetPageSite(NULL);
    site->Release();
    page->Release();
    printf("\n");
}

struct ILbKsControlDump : public IUnknown
{
    virtual HRESULT STDMETHODCALLTYPE KsProperty(void* p, ULONG pl, void* d, ULONG dl, ULONG* br) = 0;
    virtual HRESULT STDMETHODCALLTYPE KsMethod(void* m, ULONG ml, void* d, ULONG dl, ULONG* br) = 0;
    virtual HRESULT STDMETHODCALLTYPE KsEvent(void* e, ULONG el, void* d, ULONG dl, ULONG* br) = 0;
};

static void ProbeProcAmp(IUnknown* obj, const char* who)
{
    printf("== Videoeigenschaften an %s ==\n", who);

    // 1) Bietet das Objekt den Dialog an?
    ISpecifyPropertyPages* pages = NULL;
    HRESULT hr = obj->QueryInterface(IID_ISpecifyPropertyPages, (void**)&pages);
    printf("   QI(ISpecifyPropertyPages) hr=0x%08lX\n", (unsigned long)hr);
    if (SUCCEEDED(hr) && pages)
    {
        CAUUID ids; ZeroMemory(&ids, sizeof(ids));
        HRESULT h = pages->GetPages(&ids);
        printf("     GetPages hr=0x%08lX, Seiten=%lu\n", (unsigned long)h, (unsigned long)ids.cElems);
        for (ULONG i = 0; i < ids.cElems; i++) PrintGuid("       Seite", ids.pElems[i]);
        if (ids.pElems) CoTaskMemFree(ids.pElems);
        pages->Release();
    }

    // 2) IAMVideoProcAmp
    IAMVideoProcAmp* amp = NULL;
    hr = obj->QueryInterface(IID_IAMVideoProcAmp, (void**)&amp);
    printf("   QI(IAMVideoProcAmp) hr=0x%08lX\n", (unsigned long)hr);
    if (SUCCEEDED(hr) && amp)
    {
        long mn = 0, mx = 0, step = 0, def = 0, caps = 0, val = 0, fl = 0;
        HRESULT h = amp->GetRange(0, &mn, &mx, &step, &def, &caps);
        printf("     GetRange(0) hr=0x%08lX %ld..%ld, Schritt %ld, Standard %ld, Fahnen 0x%lX\n",
            (unsigned long)h, mn, mx, step, def, (unsigned long)caps);
        h = amp->Get(0, &val, &fl);
        printf("     Get(0)      hr=0x%08lX Wert %ld Fahnen 0x%lX\n", (unsigned long)h, val, (unsigned long)fl);
        const long orig = val;
        const long origFlags = fl;
        h = amp->Set(0, 200, 2);
        printf("     Set(0)=200  hr=0x%08lX\n", (unsigned long)h);
        h = amp->Get(0, &val, &fl);
        printf("     Get(0)      hr=0x%08lX Wert %ld (erwartet 200)\n", (unsigned long)h, val);
        // Ausgangswert zurueckgeben, NICHT den Standard — die Diagnose darf die
        // Einstellungen des Nutzers nicht ueberschreiben.
        amp->Set(0, orig, origFlags ? origFlags : 2);
        printf("     Set(0)=%ld  (Ausgangswert wiederhergestellt)\n", orig);
        amp->Release();
    }

    // 3) IKsPropertySet
    IKsPropertySet* ks = NULL;
    hr = obj->QueryInterface(IID_IKsPropertySet, (void**)&ks);
    printf("   QI(IKsPropertySet) hr=0x%08lX\n", (unsigned long)hr);
    if (SUCCEEDED(hr) && ks)
    {
        DWORD sup = 0, got = 0;
        HRESULT h = ks->QuerySupported(kProcAmpSet, 1, &sup);
        printf("     QuerySupported(Kontrast) hr=0x%08lX Zugriff=0x%lX\n", (unsigned long)h, (unsigned long)sup);
        LB_VIDEOPROCAMP_S v; ZeroMemory(&v, sizeof(v));
        h = ks->Get(kProcAmpSet, 1, NULL, 0, &v, sizeof(v), &got);
        printf("     Get(Kontrast) hr=0x%08lX Wert %ld Fahnen 0x%lX (%lu Byte)\n",
            (unsigned long)h, v.Value, (unsigned long)v.Flags, (unsigned long)got);
        const long origKs = v.Value;
        LB_VIDEOPROCAMP_S s; ZeroMemory(&s, sizeof(s));
        s.Value = 90; s.Flags = 2;
        h = ks->Set(kProcAmpSet, 1, NULL, 0, &s, sizeof(s));
        printf("     Set(Kontrast)=90 hr=0x%08lX\n", (unsigned long)h);
        ZeroMemory(&v, sizeof(v));
        h = ks->Get(kProcAmpSet, 1, NULL, 0, &v, sizeof(v), &got);
        printf("     Get(Kontrast) hr=0x%08lX Wert %ld (erwartet 90)\n", (unsigned long)h, v.Value);
        s.Value = origKs; ks->Set(kProcAmpSet, 1, NULL, 0, &s, sizeof(s));
        printf("     Set(Kontrast)=%ld (Ausgangswert wiederhergestellt)\n", origKs);
        h = ks->QuerySupported(kProcAmpSet, 4, &sup);
        printf("     QuerySupported(Schaerfe) hr=0x%08lX (erwartet: abgelehnt)\n", (unsigned long)h);
        ks->Release();
    }

    // 4) IKsControl
    ILbKsControlDump* kc = NULL;
    hr = obj->QueryInterface(kIidKsControl, (void**)&kc);
    printf("   QI(IKsControl {28F54685-...}) hr=0x%08lX\n", (unsigned long)hr);
    if (SUCCEEDED(hr) && kc)
    {
        LB_KSPROPERTY prop; prop.Set = kProcAmpSet; prop.Id = 3; prop.Flags = 1; // GET Saettigung
        LB_VIDEOPROCAMP_S out; ZeroMemory(&out, sizeof(out));
        ULONG br = 0;
        HRESULT h = kc->KsProperty(&prop, sizeof(prop), &out, sizeof(out), &br);
        printf("     KsProperty(GET Saettigung) hr=0x%08lX Wert %ld (%lu Byte)\n",
            (unsigned long)h, out.Value, (unsigned long)br);
        const long origSat = out.Value;
        prop.Flags = 2; out.Value = 140;
        h = kc->KsProperty(&prop, sizeof(prop), &out, sizeof(out), &br);
        printf("     KsProperty(SET Saettigung=140) hr=0x%08lX\n", (unsigned long)h);
        prop.Flags = 1; ZeroMemory(&out, sizeof(out));
        h = kc->KsProperty(&prop, sizeof(prop), &out, sizeof(out), &br);
        printf("     KsProperty(GET Saettigung) hr=0x%08lX Wert %ld (erwartet 140)\n", (unsigned long)h, out.Value);
        prop.Flags = 2; out.Value = origSat;
        kc->KsProperty(&prop, sizeof(prop), &out, sizeof(out), &br);
        printf("     KsProperty(SET Saettigung)=%ld (Ausgangswert wiederhergestellt)\n", origSat);
        kc->Release();
    }
    printf("\n");
}

} // namespace

static void DumpPins(IBaseFilter* filter, const char* indent)
{
    IEnumPins* pins = NULL;
    if (FAILED(filter->EnumPins(&pins)) || !pins) { printf("%s  EnumPins FAILED\n", indent); return; }

    IPin* pin = NULL;
    int n = 0;
    while (pins->Next(1, &pin, NULL) == S_OK)
    {
        PIN_DIRECTION dir = PINDIR_INPUT;
        PIN_INFO info;
        ZeroMemory(&info, sizeof(info));
        pin->QueryDirection(&dir);
        pin->QueryPinInfo(&info);
        printf("%s  pin[%d] '%ls' %s connected=%d\n", indent, n,
               info.achName, PinDirStr(dir), 0);

        IEnumMediaTypes* types = NULL;
        if (SUCCEEDED(pin->EnumMediaTypes(&types)) && types)
        {
            AM_MEDIA_TYPE* mt = NULL;
            int t = 0;
            while (types->Next(1, &mt, NULL) == S_OK)
            {
                printf("%s    mt[%d] major=", indent, t);
                PrintGuid("", mt->majortype);
                printf("%s         sub  =", indent);
                PrintGuid("", mt->subtype);
                types->Next(1, &mt, NULL); // (no-op guard)
                break; // print the first only
            }
            if (mt) { /* freed by CoTaskMemFree via helper */ }
            types->Release();
        }
        if (info.pFilter) info.pFilter->Release();

        // Who answers IAMStreamConfig - the pin, or the filter it delegates to?
        IAMStreamConfig* cfg = NULL;
        HRESULT hrc = pin->QueryInterface(IID_IAMStreamConfig, (void**)&cfg);
        printf("%s    QI(IAMStreamConfig) on pin hr=0x%08lX\n", indent, hrc);
        if (SUCCEEDED(hrc) && cfg)
        {
            int c = 0, sz = 0;
            HRESULT h1 = cfg->GetNumberOfCapabilities(&c, &sz);
            printf("%s      GetNumberOfCapabilities hr=0x%08lX count=%d size=%d\n", indent, h1, c, sz);

            // This is the exact call ffmpeg/OBS make per capability.
            for (int k = 0; k < c; k++)
            {
                AM_MEDIA_TYPE* s = NULL;
                BYTE vcaps[128];
                memset(vcaps, 0, sizeof(vcaps));
                HRESULT h3 = cfg->GetStreamCaps(k, &s, vcaps);
                if (FAILED(h3) || !s) { printf("%s      GetStreamCaps(%d) hr=0x%08lX (no type)\n", indent, k, h3); continue; }
                printf("%s      GetStreamCaps(%d) hr=0x%08lX cbFormat=%lu", indent, k, h3, (unsigned long)s->cbFormat);
                if (s->formattype == FORMAT_VideoInfo && s->pbFormat)
                {
                    VIDEOINFOHEADER* v = (VIDEOINFOHEADER*)s->pbFormat;
                    printf("  %ldx%ld bitcount=%u compression=0x%08lX sizeImage=%lu avgtime=%I64u",
                           v->bmiHeader.biWidth, v->bmiHeader.biHeight, (unsigned)v->bmiHeader.biBitCount,
                           (unsigned long)v->bmiHeader.biCompression, (unsigned long)v->bmiHeader.biSizeImage,
                           (unsigned long long)v->AvgTimePerFrame);
                }
                printf("\n");
                PrintGuid("        subtype", s->subtype);
                FreeMt(s);
            }
            AM_MEDIA_TYPE* f = NULL;
            HRESULT h2 = cfg->GetFormat(&f);
            printf("%s      GetFormat hr=0x%08lX\n", indent, h2);
            if (SUCCEEDED(h2) && f)
            {
                if (f->formattype == FORMAT_VideoInfo && f->pbFormat)
                {
                    VIDEOINFOHEADER* v = (VIDEOINFOHEADER*)f->pbFormat;
                    printf("%s        %ldx%ld biHeight=%ld compression=0x%08lX fps=%.2f\n", indent,
                           v->bmiHeader.biWidth, v->bmiHeader.biHeight, v->bmiHeader.biHeight,
                           v->bmiHeader.biCompression,
                           v->AvgTimePerFrame ? 10000000.0 / (double)v->AvgTimePerFrame : 0.0);
                }
                PrintGuid("        subtype", f->subtype);
                FreeMt(f);
            }
            cfg->Release();
        }

        ProbeProcAmp(pin, "Pin");
        pin->Release();
        n++;
    }
    printf("%s  -> %d pin(s)\n", indent, n);
    pins->Release();
}

static void DumpCategory(const GUID& cat, const char* label)
{
    printf("== category %s ==\n", label);
    ICreateDevEnum* devEnum = NULL;
    if (FAILED(CoCreateInstance(CLSID_SystemDeviceEnum, NULL, CLSCTX_INPROC_SERVER, IID_ICreateDevEnum, (void**)&devEnum)))
    {
        printf("   CreateDevEnum failed\n");
        return;
    }
    IEnumMoniker* enumMoniker = NULL;
    HRESULT hr = devEnum->CreateClassEnumerator(cat, &enumMoniker, 0);
    if (hr != S_OK || !enumMoniker)
    {
        printf("   CreateClassEnumerator hr=0x%08lX (no devices)\n", hr);
        devEnum->Release();
        return;
    }
    IMoniker* moniker = NULL;
    int i = 0;
    while (enumMoniker->Next(1, &moniker, NULL) == S_OK)
    {
        LPOLESTR name = NULL;
        moniker->GetDisplayName(NULL, NULL, &name);
        printf("   [%d] %ls\n", i, name ? name : L"(?)");
        if (name) CoTaskMemFree(name);

        IPropertyBag* bag = NULL;
        if (SUCCEEDED(moniker->BindToStorage(NULL, NULL, IID_IPropertyBag, (void**)&bag)) && bag)
        {
            VARIANT v; VariantInit(&v);
            if (SUCCEEDED(bag->Read(L"FriendlyName", &v, NULL)))
                printf("       FriendlyName: %ls\n", v.bstrVal);
            VariantClear(&v);
            bag->Release();
        }

        IBaseFilter* filter = NULL;
        hr = moniker->BindToObject(NULL, NULL, IID_IBaseFilter, (void**)&filter);
        if (FAILED(hr) || !filter)
        {
            printf("       BindToObject FAILED hr=0x%08lX\n", hr);
        }
        else
        {
            printf("       BindToObject OK\n");
            DumpPins(filter, "     ");

            IAMStreamConfig* fcfg = NULL;
            HRESULT hrf = filter->QueryInterface(IID_IAMStreamConfig, (void**)&fcfg);
            printf("     QI(IAMStreamConfig) on FILTER hr=0x%08lX\n", hrf);
            if (SUCCEEDED(hrf) && fcfg) fcfg->Release();

            filter->Release();
        }
        moniker->Release();
        i++;
    }
    enumMoniker->Release();
    devEnum->Release();
}

int main()
{
    setvbuf(stdout, NULL, _IONBF, 0);   // ungepuffert: ein Absturz zeigt den Haltepunkt
    CoInitializeEx(NULL, COINIT_MULTITHREADED);

    DumpCategory(CLSID_VideoInputDeviceCategory, "VideoInputDeviceCategory");
    DumpCategory(CLSID_AudioInputDeviceCategory, "AudioInputDeviceCategory");

    printf("== direct CoCreateInstance ==\n");
    // {7C1B5A10-9F3E-4A11-9D6B-2A1122334455}
    const GUID clsid = { 0x7c1b5a10, 0x9f3e, 0x4a11, { 0x9d, 0x6b, 0x2a, 0x11, 0x22, 0x33, 0x44, 0x55 } };
    IBaseFilter* f = NULL;
    HRESULT hr = CoCreateInstance(clsid, NULL, CLSCTX_INPROC_SERVER, IID_IBaseFilter, (void**)&f);
    if (FAILED(hr) || !f)
    {
        printf("   CoCreateInstance FAILED hr=0x%08lX\n", hr);
    }
    else
    {
        printf("   CoCreateInstance OK\n");
        DumpPins(f, "  ");
        ProbeProcAmp(f, "Filter (direkt erzeugt)");

        // Im Betrieb haengt der Pin in einem Graphen und ist verbunden — die
        // Formatseite liest das Gegenueber (IPin::ConnectedTo). Ohne Verbindung
        // arbeitet sie mit einem leeren Zeiger, also erst verbinden.
        IGraphBuilder* graph = NULL;
        CoCreateInstance(CLSID_FilterGraph, NULL, CLSCTX_INPROC_SERVER, IID_IGraphBuilder, (void**)&graph);
        IBaseFilter* nullRend = NULL;
        CoCreateInstance(kClsidNullRenderer, NULL, CLSCTX_INPROC_SERVER, IID_IBaseFilter, (void**)&nullRend);
        if (graph != NULL && nullRend != NULL)
        {
            IPin* pOut = FindPin(f, PINDIR_OUTPUT);
            IPin* pIn = FindPin(nullRend, PINDIR_INPUT);
            HRESULT hc = E_FAIL;
            if (pOut != NULL && pIn != NULL)
            {
                graph->AddFilter(f, L"LunaBridge VirtualCam");
                graph->AddFilter(nullRend, L"Null-Renderer");
                hc = graph->ConnectDirect(pOut, pIn, NULL);
            }
            printf("   Verbunden mit Null-Renderer hr=0x%08lX\n", (unsigned long)hc);
            if (pOut) pOut->Release();
            if (pIn) pIn->Release();
        }
        ProbePropertyPage(f, "Filter (direkt erzeugt)", kPageVideoProcAmp, "VideoProcAmp {71F96464}");
        ProbePropertyPage(f, "Filter (direkt erzeugt)", kPageCameraControl, "CameraControl {71F96465}");
        ProbePropertyPage(f, "Filter (direkt erzeugt)", kPageVideoStreamConfig, "VideoStreamConfig {71F96467}");
        // Der Formatdialog arbeitet auf dem Pin, nicht auf dem Filter.
        IUnknown* pin = FirstPin(f);
        if (pin != nullptr)
        {
            ProbePropertyPage(pin, "Pin", kPageVideoProcAmp, "VideoProcAmp {71F96464}");

            // Zuerst das Kombi-Objekt: ein Absturz in der Formatseite beendet
            // den Lauf, also kommt der wichtige Test zuerst.
            {
                CLbCombo combo(pin, f);
                ProbePropertyPage(&combo, "Pin+Filter", kPageVideoStreamConfig, "VideoStreamConfig {71F96467}");
            }
            ProbePropertyPage(pin, "Pin", kPageVideoStreamConfig, "VideoStreamConfig {71F96467}");
            CLbSpy spy(pin);
            ProbePropertyPage(&spy, "Pin (Protokoll)", kPageVideoStreamConfig, "VideoStreamConfig {71F96467}");
            pin->Release();
        }
        f->Release();
    }

    CoUninitialize();
    return 0;
}
