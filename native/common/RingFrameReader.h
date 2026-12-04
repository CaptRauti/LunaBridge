#pragma once
//
// Gemeinsamer Ring-Leser fuer DirectShow-Filter (LunaBridge.VirtualCam) und
// Media-Foundation-Kamera (LunaBridge.MediaSource).
//
// Beide Pfade lesen denselben Shared-Memory-Ring, den der Dienst schreibt
// (Layout identisch zu FrameRing.cs). Diese Klasse ist die einzige Quelle der
// Wahrheit fuer zwei Dinge:
//
//   * Auswahl des Kandidatennamens: Global\<Basis> zuerst (Dienst in Sitzung 0),
//     dann der sitzungslokale Name (von Hand gestarteter Prozess).
//   * Erkennung eines STEHENDEN Rings und selbsttaetiger Wechsel auf den Ring,
//     der tatsaechlich geschrieben wird.
//
// Warum der Wechsel noetig ist (gemessen 04.12.2026): der DirectShow-Filter
// oeffnete beim Anlegen des Streams den sitzungslokalen Ring einer frueheren
// Sitzung - der globale Ring war in dem Moment nicht da (Dienst wurde gerade
// neu installiert). Danach schrieb der Dienst in Global\LunaBridgeFrames, aber
// der Filter hielt den eingefrorenen Ring fest und lieferte dauerhaft das
// letzte Bild ("Bild steht"), waehrend jede frisch oeffnende Vorschau live war.
// Der Filter hatte keinerlei Fortschrittspruefung: ein einmal geoeffnetes
// Mapping wurde nie wieder losgelassen.
//
// Bewertung der Kandidaten (0..3):
//   3  writeSeq steigt  -> dieser Ring wird gerade geschrieben (sicher lebendig)
//   2  Autorprozess lebt, schreibt aber nicht (Kamera aus / Pause)
//   1  Autor unbekannt (Ring aus einer aelteren Version ohne Writer-PID)
//   0  Autorprozess existiert nicht mehr -> verwaister Ring
// Bei Gleichstand gewinnt der fruehere Kandidat (also Global\).
//

#include <windows.h>
#include <stdlib.h>
#include <string>
#include <vector>

// --- Ring-Layout (Spiegel von FrameRing.cs) --------------------------------
static const int kHeaderRegion = 4096;
static const int kRingMagic = 0x3142524C; // 'LBR1'

#pragma pack(push, 1)
struct RingHeader
{
    int magic;             // 0
    int version;           // 4
    int width;             // 8
    int height;            // 12
    int stride;            // 16
    int frameBytes;        // 20
    int slots;             // 24
    int reserved;          // 28
    __int64 writeSeq;      // 32
    __int64 timestampMs;   // 40
    __int64 frameIndex;    // 48
    int writerPid;         // 56  0 = unbekannt (Ring aus einer Version ohne Writer-PID)
    int reserved2;         // 60
    __int64 writerStartMs; // 64  Unix-ms beim Anlegen des Rings, 0 = unbekannt
};
#pragma pack(pop)

// CamLog() (DirectShow-Filter) und VcamLog() (Media Foundation) haben dieselbe
// Signatur: printf-Stil, schmaler Formatstring (%S fuer wchar_t*).
typedef void (*RingLogFn)(const char* format, ...);

static const int   kRingCandidateCount = 2;
static const DWORD kRingStallMs        = 1500; // so lange ohne Fortschritt = steht
static const DWORD kRingReprobeMs      = 2000; // hoechstens so oft neu suchen
static const DWORD kRingProbeGapMs     = 150;  // Messfenster fuer "writeSeq steigt"

class RingFrameReader
{
public:
    RingFrameReader(const wchar_t* baseName, RingLogFn log)
        : m_log(log), m_hMap(NULL), m_base(NULL), m_viewSize(0), m_index(-1),
          m_seq(0), m_frames(0), m_lastChange(0), m_lastProbe(0), m_stallLogged(false), m_openFailLogged(false)
    {
        BuildNames(baseName);
    }

    ~RingFrameReader() { Close(); }

    RingFrameReader(const RingFrameReader&) = delete;
    RingFrameReader& operator=(const RingFrameReader&) = delete;

    void Close()
    {
        if (m_base) { UnmapViewOfFile(m_base); m_base = NULL; }
        if (m_hMap) { CloseHandle(m_hMap); m_hMap = NULL; }
        m_viewSize = 0;
        m_index = -1;
        m_seq = 0;
        m_stallLogged = false;
    }

    // Anderen Ring lesen (zweite Kamera): Name muss VOR dem ersten ReadFrame
    // gesetzt werden. Leerer Name wird ignoriert.
    void SetBaseName(const wchar_t* baseName)
    {
        if (!baseName || !*baseName) return;
        if (m_base && m_names[1] == baseName) return;
        Close();
        BuildNames(baseName);
    }

    unsigned long long FrameCount() const { return m_frames; }
    bool IsOpen() const { return m_base != NULL; }
    const RingHeader* Header() const { return (const RingHeader*)m_base; }
    const wchar_t* CurrentName() const { return m_index >= 0 ? m_names[m_index].c_str() : L""; }

    // Oeffnet den Ring, der tatsaechlich geschrieben wird; wartet bis timeoutMs
    // auf einen lebendigen Kandidaten und nimmt sonst den besten vorhandenen.
    bool Open(unsigned long timeoutMs)
    {
        const DWORD start = GetTickCount();
        for (;;)
        {
            Candidate4 best;
            int index = -1;
            const int score = ChooseBest(best, index);
            if (score >= 2)
            {
                Adopt(best, index, "wird geschrieben");
                return true;
            }
            if (score >= 0 && timeoutMs == 0)
            {
                Adopt(best, index, score == 0 ? "Autor nicht mehr aktiv" : "kein lebendiger Ring");
                return m_base != NULL;
            }
            if (score >= 0) CloseCandidate(best);

            if (timeoutMs != INFINITE && GetTickCount() - start >= timeoutMs) return false;
            Sleep(100);
        }
    }

    // DirectShow-Filter: Frame + Zeitstempel.
    bool ReadFrame(std::vector<unsigned char>& dest, __int64& timestampMs)
    {
        int w = 0, h = 0, s = 0;
        return ReadFrameCore(dest, &w, &h, &s, timestampMs);
    }

    // Media Foundation: Frame + Geometrie.
    bool ReadFrame(std::vector<unsigned char>& dest, int& width, int& height, int& stride)
    {
        __int64 ts = 0;
        return ReadFrameCore(dest, &width, &height, &stride, ts);
    }

private:
    struct Candidate4
    {
        HANDLE h;
        const unsigned char* view;   // Header-grosser Blick (nur zur Pruefung)
        const RingHeader* hdr;
        long long seq;
        int pid;
        SIZE_T fullSize;
        bool ours;

        Candidate4() : h(NULL), view(NULL), hdr(NULL), seq(0), pid(0), fullSize(0), ours(false) {}
    };

    void BuildNames(const wchar_t* baseName)
    {
        m_names[0] = std::wstring(L"Global\\") + (baseName ? baseName : L"");
        m_names[1] = baseName ? baseName : L"";
    }

    static bool ValidHeader(const RingHeader* hdr)
    {
        return hdr && hdr->magic == kRingMagic && hdr->slots > 0 && hdr->frameBytes > 0;
    }

    static SIZE_T FullSize(const RingHeader* hdr)
    {
        return (SIZE_T)((long long)kHeaderRegion + (long long)hdr->frameBytes * hdr->slots);
    }

    static void CloseCandidate(Candidate4& c)
    {
        if (c.view) { UnmapViewOfFile((LPCVOID)c.view); c.view = NULL; }
        if (c.h) { CloseHandle(c.h); c.h = NULL; }
        c.hdr = NULL;
        c.ours = false;
    }

    // 2 = Prozess lebt, 1 = unbekannt (kein PID / Zugriff verweigert),
    // 0 = PID existiert nicht mehr.
    static int WriterAlive(int pid)
    {
        if (pid <= 0) return 1;
        HANDLE h = OpenProcess(PROCESS_QUERY_LIMITED_INFORMATION, FALSE, (DWORD)pid);
        if (h) { CloseHandle(h); return 2; }
        return GetLastError() == ERROR_INVALID_PARAMETER ? 0 : 1;
    }

    void Probe(int index, Candidate4& c)
    {
        CloseCandidate(c);
        HANDLE h = OpenFileMappingW(FILE_MAP_READ, FALSE, m_names[index].c_str());
        if (!h) return;

        const RingHeader* probe = (const RingHeader*)MapViewOfFile(h, FILE_MAP_READ, 0, 0, sizeof(RingHeader));
        if (!probe) { CloseHandle(h); return; }
        if (!ValidHeader(probe))
        {
            UnmapViewOfFile((LPCVOID)probe);   // existiert, ist aber kein LunaBridge-Ring
            CloseHandle(h);
            return;
        }

        c.h = h;
        c.view = (const unsigned char*)probe;
        c.hdr = probe;
        c.seq = probe->writeSeq;
        c.pid = probe->writerPid;
        c.fullSize = FullSize(probe);
        c.ours = true;
    }

    // 3 = writeSeq steigt, 2 = Autor lebt, 1 = unbekannt, 0 = Autor tot, -1 = kein Ring.
    int ScoreCandidate(Candidate4& c)
    {
        if (!c.ours) return -1;
        const long long before = c.seq;
        Sleep(kRingProbeGapMs);
        const long long after = c.hdr->writeSeq;
        if (after > before) return 3;

        const int alive = WriterAlive(c.pid);
        if (alive == 0) return 0;
        if (alive == 2) return 2;
        return 1;
    }

    // Bewertet alle Kandidaten, schliesst die Verlierer und gibt den Gewinner
    // (offenes Handle + Header-Blick) zurueck - adoptieren ODER schliessen.
    int ChooseBest(Candidate4& best, int& bestIndex)
    {
        Candidate4 cands[kRingCandidateCount];
        int scores[kRingCandidateCount];
        for (int i = 0; i < kRingCandidateCount; i++)
            scores[i] = ScoreCandidate((Probe(i, cands[i]), cands[i]));

        int top = -1;
        bestIndex = -1;
        for (int i = 0; i < kRingCandidateCount; i++)
        {
            if (scores[i] < 0) continue;
            if (scores[i] > top) { top = scores[i]; bestIndex = i; }
        }
        if (bestIndex < 0) return -1;

        for (int i = 0; i < kRingCandidateCount; i++)
            if (i != bestIndex) CloseCandidate(cands[i]);

        best = cands[bestIndex];
        cands[bestIndex] = Candidate4(); // Besitz geht an den Aufrufer
        return top;
    }

    bool Adopt(Candidate4& c, int index, const char* reason)
    {
        if (!c.h || !c.hdr) { CloseCandidate(c); return false; }
        const long long seq = c.hdr->writeSeq;
        const int pid = c.pid;
        const int geomW = c.hdr->width;
        const int geomH = c.hdr->height;
        const int geomStride = c.hdr->stride;
        const int geomSlots = c.hdr->slots;
        HANDLE h = c.h;

        const unsigned char* full = (const unsigned char*)MapViewOfFile(h, FILE_MAP_READ, 0, 0, c.fullSize);
        if (c.view) { UnmapViewOfFile((LPCVOID)c.view); c.view = NULL; }
        if (!full) { CloseHandle(h); c.h = NULL; c.hdr = NULL; return false; }

        const bool hadRing = (m_base != NULL);
        const int oldIndex = m_index;
        Close();
        m_hMap = h;
        c.h = NULL;
        m_base = full;
        m_viewSize = c.fullSize;
        m_index = index;
        m_seq = seq;
        m_lastChange = GetTickCount();
        m_lastProbe = m_lastChange;
        m_stallLogged = false;
        m_openFailLogged = false;

        if (m_log)
        {
            if (hadRing && oldIndex >= 0 && oldIndex != index)
                m_log("Ring gewechselt: %S -> %S (Autor PID %d, %dx%d stride=%d, %d Slots, seq %lld, %s)",
                      m_names[oldIndex].c_str(), m_names[index].c_str(), pid, geomW, geomH, geomStride, geomSlots, seq, reason);
            else
                m_log("Ring offen: %S (Autor PID %d, %dx%d stride=%d, %d Slots, seq %lld, %s)",
                      m_names[index].c_str(), pid, geomW, geomH, geomStride, geomSlots, seq, reason);
        }
        return true;
    }

    // Steht der gehaltene Ring seit kRingStallMs, wird nach einem Ring gesucht,
    // der tatsaechlich geschrieben wird (Dienst neu gestartet, verwaister Ring).
    void UpdateLiveness()
    {
        const RingHeader* hdr = Header();
        if (!hdr) return;
        const long long seq = hdr->writeSeq;
        const DWORD now = GetTickCount();

        if (seq != m_seq) { m_seq = seq; m_lastChange = now; m_stallLogged = false; return; }
        if (seq == 0) return;                                    // noch nichts veroeffentlicht
        if (now - m_lastChange < kRingStallMs) return;
        if (now - m_lastProbe < kRingReprobeMs) return;
        m_lastProbe = now;

        Candidate4 best;
        int index = -1;
        const int score = ChooseBest(best, index);
        if (score < 0) return;                                   // kein Kandidat mehr da

        // Wechseln, wenn der Kandidat geschrieben wird (3) - auch bei gleichem
        // Namen: dann zeigt der Name auf ein anderes Objekt als unsere Sicht -
        // oder wenn ein anderer Kandidat nachweislich besser ist (2).
        const bool sameName = (index == m_index);
        if (score == 3 || (!sameName && score >= 2))
        {
            const DWORD stalledMs = now - m_lastChange;
            char reason[128];
            _snprintf_s(reason, _TRUNCATE, "steht seit %lu ms ohne Fortschritt", stalledMs);
            if (Adopt(best, index, reason)) return;
        }
        CloseCandidate(best);

        if (!m_stallLogged)
        {
            m_stallLogged = true;
            if (m_log)
                m_log("Ring steht seit %lu ms ohne Fortschritt (Name %S, seq %lld, Autor PID %d) "
                      "- kein lebendiger Ring gefunden",
                      (unsigned long)(now - m_lastChange), m_names[m_index >= 0 ? m_index : 0].c_str(), seq, hdr->writerPid);
        }
    }

    bool ReadFrameCore(std::vector<unsigned char>& dest, int* width, int* height, int* stride, __int64& timestampMs)
    {
        timestampMs = 0;
        if (width) *width = 0;
        if (height) *height = 0;
        if (stride) *stride = 0;

        // Bis der Dienst den Ring angelegt hat: einmal pro Frame guenstig erneut
        // versuchen (Open(0) nimmt sofort den besten vorhandenen Kandidaten).
        if (!m_base && !Open(0))
        {
            if (!m_openFailLogged && m_log)
            {
                m_openFailLogged = true;
                m_log("Kein LunaBridge-Ring gefunden (Kandidaten %S, %S) - GetLastError=%lu "
                      "(2 = anderer Namensraum, 5 = DACL)",
                      m_names[0].c_str(), m_names[1].c_str(), GetLastError());
            }
            return false;
        }

        const RingHeader* hdr = Header();
        if (!ValidHeader(hdr)) return false;
        if (m_viewSize < FullSize(hdr))
        {
            // Geometrie hat sich geaendert - neu mappen.
            Close();
            if (!Open(0)) return false;
            hdr = Header();
            if (!ValidHeader(hdr)) return false;
        }

        UpdateLiveness();

        hdr = Header();
        if (!ValidHeader(hdr)) return false;
        if (dest.size() < (size_t)hdr->frameBytes) dest.resize((size_t)hdr->frameBytes);

        // Konsistenter Schnappschuss: writeSeq vor und nach dem Kopieren vergleichen.
        for (int attempt = 0; attempt < 16; attempt++)
        {
            const __int64 s1 = hdr->writeSeq;
            if (s1 == 0) return false;
            const int slot = (int)((s1 - 1) % hdr->slots);
            const unsigned char* src = m_base + kHeaderRegion + (size_t)slot * hdr->frameBytes;
            if (width) *width = hdr->width;
            if (height) *height = hdr->height;
            if (stride) *stride = hdr->stride;
            timestampMs = hdr->timestampMs;
            memcpy(dest.data(), src, (size_t)hdr->frameBytes);
            if (s1 == hdr->writeSeq) { m_frames++; return true; }
        }
        return false;
    }

    RingLogFn m_log;
    std::wstring m_names[kRingCandidateCount];
    HANDLE m_hMap;
    const unsigned char* m_base;
    SIZE_T m_viewSize;
    int m_index;
    long long m_seq;
    unsigned long long m_frames;
    DWORD m_lastChange;
    DWORD m_lastProbe;
    bool m_stallLogged;
    bool m_openFailLogged;
};
