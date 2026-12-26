#pragma once
// FrameRing v2, packed NV12. Never probe a service mapping. Release the
// view between samples: background.py needs exclusive creation on restart.
class SessionReader
{
    const wchar_t* name;
    RingHeader snapshot{};
    struct View {
        HANDLE file;
        const BYTE* data;
        explicit View(const wchar_t* name) : file(OpenFileMappingW(FILE_MAP_READ, FALSE, name)),
            data(file ? static_cast<const BYTE*>(MapViewOfFile(file, FILE_MAP_READ, 0, 0, 0)) : nullptr) {}
        ~View() { if (data) UnmapViewOfFile(data); if (file) CloseHandle(file); }
    };
    bool Capture(std::vector<BYTE>* frame)
    {
        View view(name);
        MEMORY_BASIC_INFORMATION info{};
        if (!view.data || !VirtualQuery(view.data, &info, sizeof(info)) || info.RegionSize < kHeaderRegion) return false;
        const auto* live = reinterpret_cast<const volatile RingHeader*>(view.data);
        for (int attempt = 0; attempt < 3; ++attempt) {
            const auto seq = live->writeSeq;
            MemoryBarrier();
            RingHeader h;
            memcpy(&h, view.data, sizeof(h));
            // Validate private values only; never index using mutable mapping fields.
            if (h.magic != kRingMagic || h.version != 2 || h.slots != 4 ||
                h.width < 2 || h.width > 8192 || h.height < 2 || h.height > 4320 ||
                ((h.width | h.height) & 1) || h.stride != h.width ||
                h.frameBytes != h.width * h.height * 3 / 2 ||
                info.RegionSize < kHeaderRegion + size_t(h.frameBytes) * h.slots) return false;
            if (frame) {
                if (seq <= 0) return false;
                frame->resize(h.frameBytes);
                memcpy(frame->data(), view.data + kHeaderRegion + ((seq - 1) % h.slots) * h.frameBytes, h.frameBytes);
            }
            MemoryBarrier();
            if (seq == live->writeSeq) { snapshot = h; return true; }
        }
        return false;
    }
public:
    SessionReader(const wchar_t* localName, RingLogFn) : name(localName) {}
    bool Open(DWORD) { return Capture(nullptr); }
    void Close() { snapshot = {}; }
    const RingHeader* Header() const { return snapshot.magic ? &snapshot : nullptr; }
    bool ReadFrame(std::vector<BYTE>& frame, __int64& ts) {
        if (!Capture(&frame)) return false;
        ts = snapshot.timestampMs;
        return true;
    }
};
