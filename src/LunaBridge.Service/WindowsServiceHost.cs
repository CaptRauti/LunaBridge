using System.ServiceProcess;
using System.Text;

namespace LunaBridge.Service;

/// <summary>
/// Windows-Dienst-Wirt fuer lunabridge-service.
///
/// Der SCM startet die EXE ohne Argumente; IP, Ring und ffmpeg-Pfad stehen im
/// binPath der Registrierung (siehe install-service.bat). Ohne <c>--service</c>
/// laeuft dieselbe EXE unveraendert als Konsolenprozess weiter - der Weg, den die
/// WPF-Steuerung (LunaBridge.Client) benutzt.
///
/// Ein Dienst hat keine Konsole: alles, was die Engine auf Console schreibt, wird
/// hier in eine Logdatei umgeleitet (Standard: C:\ProgramData\LunaBridge\service.log).
/// </summary>
internal sealed class LunaBridgeWindowsService : ServiceBase
{
    public const string DefaultServiceName = "LunaBridge";

    private readonly string[] _args;
    private readonly string _logPath;
    private CancellationTokenSource? _cts;
    private Task<int>? _engine;
    private StreamWriter? _log;

    public LunaBridgeWindowsService(string[] args)
    {
        _args = args;
        ServiceName = DefaultServiceName;
        CanStop = true;
        CanShutdown = true;

        var log = ArgValue(args, "--log");
        _logPath = string.IsNullOrWhiteSpace(log)
            ? Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),
                "LunaBridge", "service.log")
            : log;
    }

    protected override void OnStart(string[] args)
    {
        RedirectConsole();
        _cts = new CancellationTokenSource();
        _engine = Task.Run(() => LunaBridgeEngine.RunAsync(_args, _cts.Token));
        Console.WriteLine($"[svc  ] Dienst '{ServiceName}' gestartet (PID {Environment.ProcessId}), Log: {_logPath}");
    }

    protected override void OnStop()
    {
        Console.WriteLine("[svc  ] Stop angefordert");
        try { _cts?.Cancel(); } catch { }
        try { _engine?.Wait(TimeSpan.FromSeconds(15)); } catch { }
        Console.WriteLine("[svc  ] beendet");
        try { _log?.Flush(); } catch { }
    }

    protected override void OnShutdown() => OnStop();

    /// <summary>Konsole in die Logdatei spiegeln; bei > 8 MB vorher rotieren.</summary>
    private void RedirectConsole()
    {
        try
        {
            var dir = Path.GetDirectoryName(_logPath);
            if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);

            if (File.Exists(_logPath) && new FileInfo(_logPath).Length > 8 * 1024 * 1024)
            {
                var old = _logPath + ".old";
                try { if (File.Exists(old)) File.Delete(old); File.Move(_logPath, old); } catch { }
            }

            // ShareReadWrite, damit man waehrend des Betriebs mitlesen kann.
            _log = new StreamWriter(
                new FileStream(_logPath, FileMode.Append, FileAccess.Write, FileShare.ReadWrite),
                new UTF8Encoding(false)) { AutoFlush = true };
            Console.SetOut(_log);
            Console.SetError(_log);
        }
        catch
        {
            // Kein Log ist kein Grund, den Dienst nicht zu starten.
        }
    }

    private static string? ArgValue(string[] args, string name)
    {
        for (int i = 0; i < args.Length - 1; i++)
            if (string.Equals(args[i], name, StringComparison.OrdinalIgnoreCase)) return args[i + 1];
        return null;
    }
}
