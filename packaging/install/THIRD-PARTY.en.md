# Third-party components in this archive

**English** | [Deutsch](THIRD-PARTY.md)

## ffmpeg (`payload\bin\ffmpeg.exe`)

* Purpose: decodes the camera's H.265 stream. The service runs as the LocalSystem
  account and sees no user PATH — which is why the file is shipped instead of
  assumed.
* Origin: free static build for Windows x64 (gyan.dev / BtbN build).
* Licence: **GPL** (the build contains x265 among others). Redistribution is
  allowed as long as the licence and the source reference are included.
* Source: <https://ffmpeg.org/download.html> · licence text: <https://ffmpeg.org/legal.html>
* Only this file falls under the GPL; the rest of LunaBridge is independent of it
  (the service calls ffmpeg as a separate program).

When passing this on outside the project, please include the licence text and the
source reference.

## Runtimes (in `payload\app` and `payload\client`)

The .NET 8 runtime is embedded self-contained (MIT licence, Microsoft). That is
why the target PC needs no .NET installation.

## Windows SDK projections

`Microsoft.Windows.SDK.NET.dll` and `WinRT.Runtime.dll` come from the C#/WinRT
projections (MIT, Microsoft) and are part of the published application.
