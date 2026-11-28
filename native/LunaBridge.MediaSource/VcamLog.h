#pragma once

// Minimales Text-Log in eine Datei. Die Media Source laeuft im Prozess des
// Frame-Servers (NT AUTHORITY\LocalService, keine Konsole) - Fehler sind dort
// sonst unsichtbar. Loggt nach C:\ProgramData\LunaBridge\logs\vcamsample.log,
// legt die Datei pro Prozessstart neu an, wirft nie.
void VcamLog(const char* format, ...);
