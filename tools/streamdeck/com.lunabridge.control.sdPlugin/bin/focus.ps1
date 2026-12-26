# focus.ps1 - holt das Fenster eines laufenden LunaBridge-Clients nach vorn.
#
# Exitcode:
#   0  Fenster gefunden und aktiviert
#   3  Client laeuft nicht        (Aufrufer darf ihn starten)
#   4  Client laeuft, hat aber kein Fenster (z. B. ins Tray gelegt)
#   1  Fehler
#
# Wird vom Stream-Deck-Plugin (bin/plugin.js) aufgerufen.

$ErrorActionPreference = 'Stop'
$procName = 'LunaBridge.Client'

try {
    $procs = @(Get-Process -Name $procName -ErrorAction SilentlyContinue)
} catch {
    $procs = @()
}

if ($procs.Count -eq 0) { exit 3 }

# Prozess mit sichtbarem Hauptfenster suchen (es kann mehrere geben)
$target = $null
foreach ($p in $procs) {
    try { $p.Refresh() } catch {}
    if ($p.MainWindowHandle -ne 0) { $target = $p; break }
}

if ($null -eq $target) { exit 4 }

$hwnd = $target.MainWindowHandle

try {
    Add-Type -TypeDefinition @"
using System;
using System.Runtime.InteropServices;
public static class LunarWin {
    [DllImport("user32.dll")] public static extern bool SetForegroundWindow(IntPtr hWnd);
    [DllImport("user32.dll")] public static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);
    [DllImport("user32.dll")] public static extern bool IsIconic(IntPtr hWnd);
    [DllImport("user32.dll")] public static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")] public static extern uint GetWindowThreadProcessId(IntPtr hWnd, IntPtr lpdwProcessId);
    [DllImport("user32.dll")] public static extern bool AttachThreadInput(uint idAttach, uint idAttachTo, bool fAttach);
    [DllImport("user32.dll")] public static extern bool BringWindowToTop(IntPtr hWnd);
    [DllImport("user32.dll")] public static extern bool SetWindowPos(IntPtr hWnd, IntPtr after, int x, int y, int cx, int cy, uint flags);
    [DllImport("kernel32.dll")] public static extern uint GetCurrentThreadId();
    [DllImport("user32.dll")] public static extern void SwitchToThisWindow(IntPtr hWnd, bool fAltTab);
}
"@

    $SW_RESTORE = 9
    $HWND_TOP = [IntPtr]::Zero
    $SWP_NOMOVE = 0x0002
    $SWP_NOSIZE = 0x0001
    $SWP_SHOWWINDOW = 0x0040

    if ([LunarWin]::IsIconic($hwnd)) { [void][LunarWin]::ShowWindow($hwnd, $SW_RESTORE) }

    # SetForegroundWindow allein wird vom Vordergrund-Schutz des Systems oft ignoriert.
    # Deshalb die Eingabe-Threads von Vordergrund- und Zielfenster kurz verbinden.
    $fg = [LunarWin]::GetForegroundWindow()
    $fgThread = [LunarWin]::GetWindowThreadProcessId($fg, [IntPtr]::Zero)
    $myThread = [LunarWin]::GetCurrentThreadId()

    if ($fgThread -ne 0 -and $fgThread -ne $myThread) {
        [void][LunarWin]::AttachThreadInput($fgThread, $myThread, $true)
    }
    [void][LunarWin]::ShowWindow($hwnd, $SW_RESTORE)
    [void][LunarWin]::BringWindowToTop($hwnd)
    [void][LunarWin]::SetWindowPos($hwnd, $HWND_TOP, 0, 0, 0, 0,
                                   ($SWP_NOMOVE -bor $SWP_NOSIZE -bor $SWP_SHOWWINDOW))
    $ok = [LunarWin]::SetForegroundWindow($hwnd)
    if (-not $ok) { [LunarWin]::SwitchToThisWindow($hwnd, $true) }
    if ($fgThread -ne 0 -and $fgThread -ne $myThread) {
        [void][LunarWin]::AttachThreadInput($fgThread, $myThread, $false)
    }

    exit 0
} catch {
    exit 1
}
