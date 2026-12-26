using System;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Reflection;
using System.Security.Principal;

internal static class Setup
{
    static void Extract(string dir)
    {
        using (var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("release.zip"))
        using (var archive = new ZipArchive(stream)) archive.ExtractToDirectory(dir);
    }

    static int Run(ProcessStartInfo info)
    {
        using (var child = Process.Start(info)) { child.WaitForExit(); return child.ExitCode; }
    }

    static int Main(string[] args)
    {
        try
        {
            var admin = new WindowsPrincipal(WindowsIdentity.GetCurrent()).IsInRole(WindowsBuiltInRole.Administrator);
            if (args.Length == 2 && args[0] == "/extract")
            {
                if (admin || Directory.Exists(args[1])) return 2;
                Extract(args[1]);
                return 0;
            }
            if (args.Length > 1 || (args.Length == 1 && args[0] != "/quiet")) return 2;
            if (!admin) return Run(new ProcessStartInfo(Assembly.GetExecutingAssembly().Location, String.Join(" ", args))
                { UseShellExecute = true, Verb = "runas" });

            // Extract only after elevation, under a machine-controlled parent.
            string dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),
                                      "LunaBridge-Setup-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(dir);
            try
            {
                Extract(dir);
                string ps = Path.Combine(Environment.SystemDirectory, @"WindowsPowerShell\v1.0\powershell.exe");
                return Run(new ProcessStartInfo(ps, "-NoProfile -NonInteractive -ExecutionPolicy Bypass -File \"" +
                    Path.Combine(dir, "Install-LunaBridge.ps1") + "\"") {
                    WorkingDirectory = dir, UseShellExecute = false, CreateNoWindow = args.Length == 1 });
            }
            finally { Directory.Delete(dir, true); }
        }
        catch (Exception ex) { Console.Error.WriteLine(ex.Message); return 1; }
    }
}
