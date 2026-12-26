// Load the actual .ax class factories without registering them. No capture device enumeration.
#include <streams.h>
#include <cstdio>
#include "../common/RingFrameReader.h"
#define CHECK(x) do { if (!(x)) { fprintf(stderr, "line %d: %s failed\n", __LINE__, #x); exit(1); } } while (0)
#define OK(x) do { HRESULT result = (x); if (FAILED(result)) { fprintf(stderr, "%08lx: ", result); CHECK(false); } } while (0)

struct Publisher {
    HANDLE file;
    BYTE* base;
    int pixels;
    Publisher(const wchar_t* name, int w, int h, BYTE y) : pixels(w*h) {
        file = CreateFileMappingW(INVALID_HANDLE_VALUE, nullptr, PAGE_READWRITE, 0, kHeaderRegion + pixels*6, name);
        CHECK(file && GetLastError() != ERROR_ALREADY_EXISTS); // refuse to touch an active producer
        base = (BYTE*)MapViewOfFile(file, FILE_MAP_WRITE, 0, 0, 0);
        CHECK(base);
        auto& h1 = *reinterpret_cast<RingHeader*>(base);
        h1 = { kRingMagic, 2, w, h, w, pixels*3/2, 4 };
        publish(y, 1);
    }
    void publish(BYTE y, LONG64 seq) {
        BYTE* slot = base + kHeaderRegion + (seq-1)%4 * pixels*3/2;
        memset(slot, y, pixels);
        memset(slot+pixels, 128, pixels/2);
        InterlockedExchange64((LONG64*)(base+32), seq);
    }
    void close() {
        UnmapViewOfFile(base);
        CloseHandle(file);
    }
};

class Sink : public CBaseRenderer {
public:
    int pixels;
    HANDLE ready = CreateEventW(nullptr, FALSE, FALSE, nullptr);
    volatile LONG expected;
    Sink(HRESULT* hr, int n, BYTE y) : CBaseRenderer(CLSID_NULL, L"Test", nullptr, hr), pixels(n), expected(y) {}
    ~Sink() { CloseHandle(ready); }
    HRESULT CheckMediaType(const CMediaType* mt) override {
        return mt->subtype == MEDIASUBTYPE_NV12 && mt->lSampleSize == pixels*3/2 ? S_OK : VFW_E_TYPE_NOT_ACCEPTED;
    }
    HRESULT DoRenderSample(IMediaSample* s) override {
        BYTE* data = nullptr;
        OK(s->GetPointer(&data));
        CHECK(s->GetActualDataLength() == pixels*3/2);
        LONG y = expected;
        if (data[0] == y && data[pixels-1] == y && data[pixels] == 128 && data[pixels*3/2-1] == 128 && expected == y)
            SetEvent(ready);
        return S_OK;
    }
    void wait(LONG y) {
        InterlockedExchange(&expected, y);
        ResetEvent(ready);
        CHECK(WaitForSingleObject(ready, 4000) == WAIT_OBJECT_0);
    }
};

void test(const wchar_t* path, const wchar_t* id, const wchar_t* pinName, Publisher& p, BYTE y) {
    HMODULE module = LoadLibraryW(path);
    CHECK(module);
    auto factory = (HRESULT(STDAPICALLTYPE*)(REFCLSID, REFIID, void**))GetProcAddress(module, "DllGetClassObject");
    CHECK(factory);
    CLSID cls, standard;
    OK(CLSIDFromString(id, &cls));
    OK(CLSIDFromString(L"{7C1B5A10-9F3E-4A11-9D6B-2A1122334455}", &standard));
    IClassFactory* f = nullptr;
    CHECK(FAILED(factory(standard, IID_PPV_ARGS(&f))));
    OK(factory(cls, IID_PPV_ARGS(&f)));
    IBaseFilter* src = nullptr;
    OK(f->CreateInstance(nullptr, IID_PPV_ARGS(&src)));
    f->Release();
    IGraphBuilder* graph = nullptr;
    OK(CoCreateInstance(CLSID_FilterGraph, nullptr, CLSCTX_INPROC_SERVER, IID_PPV_ARGS(&graph)));
    HRESULT hr = S_OK;
    auto sink = new Sink(&hr, p.pixels, y);
    OK(hr);
    OK(graph->AddFilter(src, L"Source"));
    OK(graph->AddFilter(sink, L"Sink"));
    IPin* out = nullptr;
    OK(src->FindPin(L"1", &out));
    PIN_INFO info{};
    OK(out->QueryPinInfo(&info));
    CHECK(!wcscmp(info.achName, pinName));
    info.pFilter->Release();
    OK(graph->ConnectDirect(out, sink->GetPin(0), nullptr));
    IMediaControl* control = nullptr;
    OK(graph->QueryInterface(IID_PPV_ARGS(&control)));
    OK(control->Run());
    sink->wait(y);
    p.publish(y+1, 6);
    sink->wait(y+1);
    InterlockedExchange64((LONG64*)(p.base+32), -1);
    sink->wait(16);
    p.publish(y+2, 7);
    sink->wait(y+2);
    p.close();
    sink->wait(16);
    OK(control->Stop());
    control->Release(); out->Release(); src->Release(); graph->Release();
    wprintf(L"%s: NV12 %d pixels, slot wrap, invalid seq, recovery and stop OK\n", path, p.pixels);
}
int main() {
    OK(CoInitializeEx(nullptr, COINIT_MULTITHREADED));
    Publisher a(L"Local\\LunaBridgeProgram", 1280, 720, 81);
    Publisher b(L"Local\\LunaBridgeBackgroundFrames", 1920, 1080, 41);
    test(L".\\lunabridge_PROGRAM.ax", L"{4ABDE168-39E3-43F8-9243-8179C3727116}", L"Program Out", a, 81);
    test(L".\\lunabridge_BACKGROUND.ax", L"{A39BE686-75EE-43B8-A0FC-57CF6519E7F0}", L"Background Out", b, 41);
    CoUninitialize();
}
