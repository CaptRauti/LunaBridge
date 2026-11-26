// dsdump — enumerate the DirectShow video input devices and dump their pins and
// media types. Diagnostic helper for the LunaBridge virtual camera.
#include <windows.h>
#include <dshow.h>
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
        f->Release();
    }

    CoUninitialize();
    return 0;
}
