using System.IO.MemoryMappedFiles;
using System.Runtime.InteropServices;

namespace LunaBridge.Core.Video;

/// <summary>
/// Single-writer / many-reader shared-memory ring of NV12 frames.
/// The controller service is the writer; the DirectShow filter (and any
/// diagnostic reader) open the same named mapping read-only.
///
/// Layout:
///   [0 .. 4096)   header
///   [4096 + i*frameBytes)  slot i   (i = 0 .. slots-1)
///
/// Header (little-endian, fixed offsets):
///   0  int  magic
///   4  int  formatVersion
///   8  int  width
///   12 int  height
///   16 int  stride
///   20 int  frameBytes
///   24 int  slots
///   32 long writeSeq    (incremented *after* a slot is fully written)
///   40 long timestampMs
///   48 long frameIndex
///   56 int  writerPid       (0 = unbekannt, Ring von einer aelteren Version)
///   64 long writerStartMs   (Unix ms beim Anlegen, 0 = unbekannt)
///
/// Leser beobachten den Ring, den sie halten. Bleibt er stehen (der schreibende
/// Prozess wurde neu gestartet, oder das gehaltene Mapping zeigt auf einen
/// verwaisten Ring einer frueheren Sitzung), oeffnen sie den Namen neu und
/// wechseln auf den Ring, der tatsaechlich geschrieben wird. Ohne das zeigt ein
/// Leser, der den Ring einmal geoeffnet hat, fuer immer das letzte Bild - genau
/// der Befund "In OBS steht das Bild" vom 04.12.2026, wo OBS einen stehenden
/// sitzungslokalen Ring hielt, waehrend der Dienst laengst nach
/// Global\LunaBridgeFrames schrieb.
/// </summary>
public sealed class FrameRing : IDisposable
{
    public const string DefaultName = "LunaBridgeFrames";

    /// <summary>
    /// Praefix des globalen Objektnamensraums. Ein Mapping, das ein Benutzerprozess
    /// anlegt, lebt in den BaseNamedObjects SEINER Sitzung - der Frame Server laeuft
    /// in Sitzung 0 und sieht es gar nicht (GetLastError=2, nicht 5). Global\ ist aus
    /// jeder Sitzung sichtbar; nur das ERZEUGEN braucht SeCreateGlobalPrivilege
    /// (Dienste und LocalService haben es, ein normaler Benutzerprozess nicht).
    /// </summary>
    public const string GlobalPrefix = @"Global\";

    /// <summary>Expliziten Namensraum beibehalten, sonst erst global, dann sitzungslokal.</summary>
    public static IEnumerable<string> Candidates(string name)
    {
        if (name.StartsWith(GlobalPrefix, StringComparison.OrdinalIgnoreCase) ||
            name.StartsWith(@"Local\", StringComparison.Ordinal))
        {
            yield return name;
            yield break;
        }
        yield return GlobalPrefix + name;
        yield return name;
    }
    private const int Magic = 0x3142524C; // 'LBR1'
    private const int FormatVersion = 2;  // 2 = mit writerPid/writerStartMs
    private const int HeaderSize = 4096;
    private const int DefaultSlots = 4;

    // header offsets
    private const int OffMagic = 0, OffVersion = 4, OffWidth = 8, OffHeight = 12,
                      OffStride = 16, OffFrameBytes = 20, OffSlots = 24,
                      OffWriteSeq = 32, OffTimestamp = 40, OffFrameIndex = 48,
                      OffWriterPid = 56, OffWriterStartMs = 64;

    // Lebendigkeitspruefung der Leser-Seite: so lange ohne Fortschritt gilt der Ring
    // als stehend, und hoechstens so oft wird nach einem besseren Kandidaten gesucht.
    private const long StallMs = 1500;
    private const long ReprobeMs = 2000;

    private MemoryMappedFile _mmf;
    private MemoryMappedViewAccessor _acc;
    private bool _ownsMapping = true;
    private readonly bool _isWriter;
    private readonly string[] _candidates;  // Namen, die diese Instanz oeffnen darf (Reihenfolge = Vorliebe)
    private readonly IntPtr _creatorHandle; // haelt das vorab erzeugte Mapping mit permissiver DACL am Leben
    private byte[] _scratch = Array.Empty<byte>();

    // Zustand des gehaltenen Rings
    private int _index;              // Kandidat, der gerade gehalten wird
    private int _identityPid;        // writerPid des gehaltenen Rings
    private long _identityStartMs;   // writerStartMs des gehaltenen Rings
    private long _holdSeq;           // zuletzt gesehener writeSeq
    private long _lastChangeTicks;   // TickCount64 des letzten Fortschritts
    private long _lastProbeTicks;    // TickCount64 der letzten Kandidatensuche
    private bool _stallLogged;
    private readonly long[] _probeSeq; // letzter writeSeq je Kandidat (erkennt "wird geschrieben")

    public string Name { get; private set; }
    public int Width { get; private set; }
    public int Height { get; private set; }
    public int Stride { get; private set; }
    public int FrameBytes { get; private set; }
    public int Slots { get; private set; }

    private FrameRing(string name, MemoryMappedFile mmf, MemoryMappedViewAccessor acc,
                      bool isWriter, int width, int height, int stride, int slots,
                      string[] candidates, int index, IntPtr creatorHandle = default)
    {
        Name = name; _mmf = mmf; _acc = acc; _isWriter = isWriter;
        _creatorHandle = creatorHandle;
        _candidates = candidates;
        _index = index;
        _probeSeq = new long[candidates.Length];
        for (int i = 0; i < _probeSeq.Length; i++) _probeSeq[i] = -1;
        SetGeometry(width, height, stride, slots);
        _identityPid = acc.ReadInt32(OffWriterPid);
        _identityStartMs = acc.ReadInt64(OffWriterStartMs);
        _holdSeq = acc.ReadInt64(OffWriteSeq);
        _lastChangeTicks = Environment.TickCount64;
        _lastProbeTicks = _lastChangeTicks;
    }

    private void SetGeometry(int width, int height, int stride, int slots)
    {
        Width = width; Height = height; Stride = stride; Slots = slots;
        FrameBytes = stride * height * 3 / 2;
    }

    /// <summary>Reader: uebernimmt eine Geometrie, die ein neu gestarteter Schreiber in DENSELBEN
    /// Ring geschrieben hat. Der Dienst legt seinen Ring per CreateOrOpen an; haelt ein Leser
    /// (Client-Vorschau, DirectShow-Filter, NDI) das Objekt noch offen, findet der neue Dienst es
    /// vor, verwendet es weiter und schreibt nur den Kopf um - das Objekt bleibt, die Groesse
    /// aendert sich. Ohne diese Pruefung rechnet der Leser mit der alten Stride weiter: die
    /// Vorschau zeigt dann ein schraeg verzogenes Bild und konvertiert die viel groessere alte
    /// Flaeche (gemessen 05.12.2026: Wechsel 1080p -> 720p bei offener App: Streifenmuster, ~1,4
    /// statt 30 Bilder/s). Der Kopf wird doppelt gelesen, damit ein halb geschriebener Stand
    /// nicht als neue Groesse durchgeht.</summary>
    public bool RefreshGeometry()
    {
        if (_isWriter) return false;
        for (int attempt = 0; attempt < 4; attempt++)
        {
            int w1 = _acc.ReadInt32(OffWidth), h1 = _acc.ReadInt32(OffHeight),
                s1 = _acc.ReadInt32(OffStride), n1 = _acc.ReadInt32(OffSlots);
            int w2 = _acc.ReadInt32(OffWidth), h2 = _acc.ReadInt32(OffHeight),
                s2 = _acc.ReadInt32(OffStride), n2 = _acc.ReadInt32(OffSlots);
            if (w1 != w2 || h1 != h2 || s1 != s2 || n1 != n2) continue;   // halb geschrieben
            if (w1 <= 0 || h1 <= 0 || s1 <= 0 || n1 <= 0) return false;   // Kopf noch nicht gefuellt
            if (w1 == Width && h1 == Height && s1 == Stride && n1 == Slots) return false;
            SetGeometry(w1, h1, s1, n1);
            return true;
        }
        return false;
    }

    public static long RequiredSize(int stride, int height, int slots = DefaultSlots)
        => HeaderSize + (long)stride * height * 3 / 2 * slots;

    // Das Mapping muss auch von Prozessen gelesen werden koennen, die unter einem
    // anderen Konto laufen: der Media-Foundation-Frame-Server laeuft als
    // NT AUTHORITY\LocalService. Die Default-DACL eines interaktiven
    // Benutzerprozesses schliesst dieses Konto aus - dann schlaegt
    // OpenFileMapping im Frame-Server mit "Zugriff verweigert" fehl und die
    // virtuelle Kamera bleibt beim Ersatzbild. Deshalb wird das Objekt vorab mit
    // einer permissiven DACL erzeugt (nur lokaler Dev-Ring).
    private const string RingSddl = "D:(A;;GA;;;WD)";

    [StructLayout(LayoutKind.Sequential)]
    private struct SECURITY_ATTRIBUTES
    {
        public int nLength;
        public IntPtr lpSecurityDescriptor;
        public int bInheritHandle;
    }

    [DllImport("advapi32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
    private static extern bool ConvertStringSecurityDescriptorToSecurityDescriptorW(
        string stringSecurityDescriptor, uint stringSDRevision,
        out IntPtr securityDescriptor, out uint securityDescriptorSize);

    [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
    private static extern IntPtr CreateFileMappingW(
        IntPtr hFile, ref SECURITY_ATTRIBUTES lpFileMappingAttributes, uint flProtect,
        uint dwMaximumSizeHigh, uint dwMaximumSizeLow, string lpName);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool CloseHandle(IntPtr hObject);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern IntPtr LocalFree(IntPtr hMem);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern IntPtr OpenProcess(uint dwDesiredAccess, bool bInheritHandle, int dwProcessId);

    /// <summary>
    /// Legt das Mapping mit einer DACL an, die jeden lokalen Kontoinhaber lesen
    /// laesst, und gibt ein offen zu haltendes Handle zurueck (IntPtr.Zero, wenn
    /// das Objekt schon existiert - dann gilt die bereits gesetzte DACL).
    /// </summary>
    private static IntPtr PrecreateWithOpenDacl(string name, long size)
    {
        if (!ConvertStringSecurityDescriptorToSecurityDescriptorW(RingSddl, 1, out var sd, out _))
            return IntPtr.Zero;

        try
        {
            var sa = new SECURITY_ATTRIBUTES
            {
                nLength = Marshal.SizeOf<SECURITY_ATTRIBUTES>(),
                lpSecurityDescriptor = sd,
                bInheritHandle = 0,
            };
            const uint PageReadWrite = 0x04;
            var handle = CreateFileMappingW(new IntPtr(-1), ref sa, PageReadWrite, 0, (uint)size, name);
            return handle; // Handle offen halten: solange lebt das Objekt
        }
        finally
        {
            LocalFree(sd);
        }
    }

    /// <summary>Create (and own) the ring. Only one writer at a time.</summary>
    public static FrameRing Create(string name, int width, int height, int stride, int slots = DefaultSlots)
    {
        var size = RequiredSize(stride, height, slots);
        Exception? last = null;
        var candidates = Candidates(name).ToArray();

        for (int i = 0; i < candidates.Length; i++)
        {
            var candidate = candidates[i];
            IntPtr creatorHandle = IntPtr.Zero;
            try
            {
                creatorHandle = PrecreateWithOpenDacl(candidate, size);

                // Ein unprivilegierter Prozess (Konsole bzw. GUI-Start ohne --service) darf kein
                // Objekt im globalen Namensraum anlegen; CreateFileMappingW meldet dann Fehler statt
                // des Objekts (Handle 0). NICHT trotzdem CreateOrOpen darauf rufen: existiert das
                // Objekt noch nicht, laeuft der Aufruf in eine InvalidOperationException
                // ("Cannot create file mapping.") - gemessen erst nach 82 s (29.11.2026, normaler
                // Benutzerprozess; der sitzungslokale Kandidat danach in 0 ms). Vorher billig
                // pruefen - ist das Objekt wirklich da (vom Dienst angelegt), gilt die bereits
                // gesetzte DACL und CreateOrOpen ist sofort erfolgreich.
                if (creatorHandle == IntPtr.Zero &&
                    candidate.StartsWith(GlobalPrefix, StringComparison.OrdinalIgnoreCase))
                {
                    try { using var present = MemoryMappedFile.OpenExisting(candidate); }
                    catch { continue; } // hier nicht anlegbar -> sitzungslokalen Namen versuchen
                }

                var mmf = MemoryMappedFile.CreateOrOpen(candidate, size);
                var acc = mmf.CreateViewAccessor(0, size);
                var ring = new FrameRing(candidate, mmf, acc, true, width, height, stride, slots, candidates, i, creatorHandle);
                acc.Write(OffMagic, Magic);
                acc.Write(OffVersion, FormatVersion);
                acc.Write(OffWidth, width);
                acc.Write(OffHeight, height);
                acc.Write(OffStride, stride);
                acc.Write(OffFrameBytes, ring.FrameBytes);
                acc.Write(OffSlots, slots);
                acc.Write(OffWriteSeq, 0L);
                acc.Write(OffTimestamp, 0L);
                acc.Write(OffFrameIndex, 0L);
                // Identitaet des Rings: damit Leser erkennen, ob ein Name noch auf
                // denselben Ring zeigt oder auf einen neuen (Dienst neu gestartet).
                acc.Write(OffWriterPid, Environment.ProcessId);
                acc.Write(OffWriterStartMs, DateTimeOffset.UtcNow.ToUnixTimeMilliseconds());
                ring._scratch = new byte[ring.FrameBytes];
                return ring;
            }
            catch (Exception ex)
            {
                last = ex;
                if (creatorHandle != IntPtr.Zero) CloseHandle(creatorHandle);
            }
        }

        throw new InvalidOperationException(
            $"could not create frame ring '{name}' (tried '{GlobalPrefix}{name}' and '{name}')", last);
    }

    /// <summary>Open an existing ring for reading. Throws if it is absent or malformed.
    /// Tries the global namespace first, then the session-local one.</summary>
    public static FrameRing Open(string name) => OpenCandidates(Candidates(name).ToArray());

    /// <summary>Wait until the ring exists (writer may still be starting).</summary>
    public static FrameRing OpenWhenReady(string name, TimeSpan timeout)
        => OpenCandidates(Candidates(name).ToArray(), timeout);

    /// <summary>
    /// Open one of exactly these names, in this order (Diagnose/Tests: laesst zwei
    /// bekannte Ringe gegeneinander antreten - der Leser wechselt dann selbsttaetig
    /// auf den geschriebenen).
    /// </summary>
    public static FrameRing OpenAny(params string[] candidates)
        => OpenCandidates(candidates, TimeSpan.Zero);

    private static FrameRing OpenCandidates(string[] candidates, TimeSpan timeout = default)
    {
        var until = DateTime.UtcNow + timeout;
        Exception? last = null;
        while (true)
        {
            for (int i = 0; i < candidates.Length; i++)
            {
                try { return OpenExact(candidates[i], candidates, i); }
                catch (Exception ex) { last = ex; }
            }
            if (DateTime.UtcNow >= until) break;
            Thread.Sleep(200);
        }
        throw new FileNotFoundException(
            $"frame ring '{string.Join("' / '", candidates)}' not found", last);
    }

    private static FrameRing OpenExact(string name, string[] candidates, int index)
    {
        var mmf = MemoryMappedFile.OpenExisting(name);
        var acc = mmf.CreateViewAccessor();
        if (acc.ReadInt32(OffMagic) != Magic)
        {
            acc.Dispose(); mmf.Dispose();
            throw new InvalidDataException($"'{name}' is not a LunaBridge frame ring (bad magic).");
        }
        int width = acc.ReadInt32(OffWidth), height = acc.ReadInt32(OffHeight);
        int stride = acc.ReadInt32(OffStride), slots = acc.ReadInt32(OffSlots);
        return new FrameRing(name, mmf, acc, false, width, height, stride, slots, candidates, index);
    }

    /// <summary>Writer: publish one NV12 frame (stride == Stride).</summary>
    public void WriteFrame(ReadOnlySpan<byte> nv12, long timestampMs)
    {
        if (!_isWriter) throw new InvalidOperationException("This handle is read-only.");
        if (nv12.Length < FrameBytes) throw new ArgumentException("frame too small", nameof(nv12));

        long seq = _acc.ReadInt64(OffWriteSeq);
        int slot = (int)(seq % Slots);
        long off = HeaderSize + (long)slot * FrameBytes;

        nv12[..FrameBytes].CopyTo(_scratch);
        _acc.WriteArray(off, _scratch, 0, FrameBytes);
        _acc.Write(OffTimestamp, timestampMs);
        _acc.Write(OffFrameIndex, seq);
        // Publish last: a reader that sees the new seq sees a complete slot.
        _acc.Write(OffWriteSeq, seq + 1);
    }

    /// <summary>Reader: copy the newest complete frame. Returns false before the first write
    /// or when a torn frame was observed on every attempt. Wechselt selbsttaetig auf den
    /// Ring, der tatsaechlich geschrieben wird, wenn der gehaltene stehen bleibt.</summary>
    public bool TryReadLatest(byte[] dest, out long timestampMs, out long seq)
    {
        timestampMs = 0; seq = 0;
        if (!_isWriter)
        {
            UpdateLiveness(_acc.ReadInt64(OffWriteSeq));
            // Der Dienst benutzt denselben Ring weiter, wenn er neu startet (CreateOrOpen) und
            // schreibt dabei eine neue Groesse in den Kopf - ohne diese Auffrischung rendert der
            // Leser mit der alten Stride (verzogenes Bild) und liest eine zu grosse Flaeche.
            RefreshGeometry();
        }
        for (int attempt = 0; attempt < 16; attempt++)
        {
            if (dest.Length < FrameBytes) return false; // nach einem Wechsel ggf. zu klein
            long s1 = _acc.ReadInt64(OffWriteSeq);
            if (s1 == 0) return false;
            int slot = (int)((s1 - 1) % Slots);
            long off = HeaderSize + (long)slot * FrameBytes;
            long ts = _acc.ReadInt64(OffTimestamp);
            _acc.ReadArray(off, dest, 0, FrameBytes);
            long s2 = _acc.ReadInt64(OffWriteSeq);
            if (s1 == s2) { timestampMs = ts; seq = s1; return true; }
        }
        return false;
    }

    /// <summary>Reader: frame index currently published (monotonic) of the held ring.</summary>
    public long PublishedSeq => _acc.ReadInt64(OffWriteSeq);

    /// <summary>Name des gerade gehaltenen Rings (Diagnose).</summary>
    public string CurrentName => Name;

    // ------------------------------------------------------------------
    // Lebendigkeit / Wechsel auf den tatsaechlich geschriebenen Ring
    // ------------------------------------------------------------------

    /// <summary>0 = Prozess existiert nicht mehr, 1 = unbekannt (kein PID oder kein
    /// Zugriffsrecht: der Dienst laeuft als SYSTEM), 2 = lebt.</summary>
    private static int WriterAlive(int pid)
    {
        if (pid <= 0) return 1;
        const uint PROCESS_QUERY_LIMITED_INFORMATION = 0x1000;
        var h = OpenProcess(PROCESS_QUERY_LIMITED_INFORMATION, false, pid);
        if (h != IntPtr.Zero) { CloseHandle(h); return 2; }
        return 1; // ERROR_ACCESS_DENIED ist der Normalfall, wenn der Dienst als SYSTEM laeuft
    }

    private void UpdateLiveness(long seq)
    {
        long now = Environment.TickCount64;
        if (seq != _holdSeq) { _holdSeq = seq; _lastChangeTicks = now; _stallLogged = false; return; }
        if (seq == 0) return;
        if (now - _lastChangeTicks < StallMs || now - _lastProbeTicks < ReprobeMs) return;
        _lastProbeTicks = now;
        TrySwitchToLive(now);
    }

    private void TrySwitchToLive(long now)
    {
        FrameRing? best = null;
        int bestIndex = -1, bestScore = -1;

        for (int i = 0; i < _candidates.Length; i++)
        {
            FrameRing? probe;
            try { probe = OpenExact(_candidates[i], _candidates, i); }
            catch { _probeSeq[i] = -1; continue; }

            long probeSeq = probe._holdSeq;
            int score;
            if (i == _index)
            {
                // Gleicher Name: zeigt er noch auf unser Objekt oder auf ein neueres
                // (Dienst neu gestartet, der alte Ring ist tot)? Und schreibt er wieder?
                bool sameObject = probe._identityPid == _identityPid && probe._identityStartMs == _identityStartMs;
                score = !sameObject ? 3 : (probeSeq != _probeSeq[i] ? 3 : 1);
            }
            else
            {
                bool writing = _probeSeq[i] >= 0 && probeSeq != _probeSeq[i];
                int alive = WriterAlive(probe._identityPid);
                score = writing ? 3 : (alive == 2 ? 2 : (alive == 0 ? 0 : 1));
            }
            _probeSeq[i] = probeSeq;

            if (score > bestScore)
            {
                best?.Dispose();
                best = probe; bestIndex = i; bestScore = score;
            }
            else probe.Dispose();
        }

        int currentScore = Math.Max(WriterAlive(_identityPid), 1);
        if (best == null || bestScore <= currentScore || (bestIndex == _index && bestScore < 3))
        {
            best?.Dispose();
            if (!_stallLogged)
            {
                _stallLogged = true;
                Console.Error.WriteLine(
                    $"[FrameRing] '{Name}' has made no progress for {now - _lastChangeTicks} ms " +
                    $"(seq {_holdSeq}, author PID {_identityPid}) - no better ring found " +
                    $"(candidates: {string.Join(", ", _candidates)})");
            }
            return;
        }

        // Wechseln: der lebendige Ring wird uebernommen, der gehaltene geschlossen.
        var oldName = Name;
        var oldMmf = _mmf;
        var oldAcc = _acc;
        long stallMs = now - _lastChangeTicks;
        _mmf = best._mmf; _acc = best._acc;
        best._ownsMapping = false; // Besitz geht an diese Instanz
        Name = best.Name;
        _index = bestIndex;
        SetGeometry(best.Width, best.Height, best.Stride, best.Slots);
        _identityPid = best._identityPid;
        _identityStartMs = best._identityStartMs;
        _holdSeq = best._holdSeq;
        _lastChangeTicks = now;
        _lastProbeTicks = now;
        _stallLogged = false;
        best = null;

        oldAcc.Dispose();
        oldMmf.Dispose();

        Console.Error.WriteLine(
            $"[FrameRing] ring switched: '{oldName}' -> '{Name}' (author PID {_identityPid}, " +
            $"{Width}x{Height}, seq {_holdSeq}, stalled {stallMs} ms)");
    }

    public void Dispose()
    {
        if (!_ownsMapping) return; // Mapping wurde an einen Wechsel uebergeben
        _acc.Dispose();
        _mmf.Dispose();
        if (_creatorHandle != IntPtr.Zero)
            CloseHandle(_creatorHandle);
    }
}
