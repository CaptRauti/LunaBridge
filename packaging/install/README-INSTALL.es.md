# LunaBridge — Instalación en un PC con Windows

[Български](README-INSTALL.bg.md) | [Hrvatski](README-INSTALL.hr.md) | [Čeština](README-INSTALL.cs.md) | [Dansk](README-INSTALL.da.md) | [Nederlands](README-INSTALL.nl.md) | [English](README-INSTALL.en.md) | [Eesti](README-INSTALL.et.md) | [Suomi](README-INSTALL.fi.md) | [Français](README-INSTALL.fr.md) | [Deutsch](README-INSTALL.md) | [Ελληνικά](README-INSTALL.el.md) | [Magyar](README-INSTALL.hu.md) | [Gaeilge](README-INSTALL.ga.md) | [Italiano](README-INSTALL.it.md) | [Latviešu](README-INSTALL.lv.md) | [Lietuvių](README-INSTALL.lt.md) | [Malti](README-INSTALL.mt.md) | [Polski](README-INSTALL.pl.md) | [Português](README-INSTALL.pt.md) | [Română](README-INSTALL.ro.md) | [Slovenčina](README-INSTALL.sk.md) | [Slovenščina](README-INSTALL.sl.md) | [**Español**](README-INSTALL.es.md) | [Svenska](README-INSTALL.sv.md)

LunaBridge convierte la **Insta360 Luna Ultra** en una cámara normal de Windows. El PC
recibe el flujo en directo de la cámara por Wi-Fi, lo decodifica en la GPU y
lo publica en **dos** sitios:

| Ruta de la cámara | Nombre en las aplicaciones | prevista para |
|---|---|---|
| **Media Foundation** (cámara virtual moderna) | `LunaBridge (Windows Virtual Camera)` | Teams, aplicación Cámara, Chrome/Edge, Windows Studio |
| **DirectShow** | `LunaBridge Virtual Camera` | OBS, VLC, aplicaciones Win32 más antiguas |

Ambas muestran la misma imagen. Elija la que ofrezca su aplicación.

---

## 1. Requisitos

* Windows 10 **2004 o posterior** (compilación 19041) o Windows 11 — las compilaciones
  más antiguas no tienen cámara virtual de Media Foundation
* PC de 64 bits, ~1 GB libre en C:
* Derechos de administrador **solo para la instalación** (servicio de Windows + registro COM)
* Cámara encendida, PC conectado a la **propia Wi-Fi** de la cámara (`Luna Ultra … OSC`)
* No se necesita .NET — las aplicaciones incluyen su propio entorno de ejecución

> **Windows avisa al iniciarse:** los archivos no están firmados (sin certificado de
> firma de código). SmartScreen informa de un «editor desconocido» — «Más información» →
> «Ejecutar de todas formas». Esto es lo esperado.

## 2. Instalación

1. Descomprima el ZIP en una carpeta **permanente**, p. ej. `C:\Temp\LunaBridge-<Version>`
   (instalar directamente desde el ZIP funciona, pero entonces la información de
   desinstalación apunta a la carpeta temporal).
2. Haga doble clic en **`Install.cmd`** → confirme el aviso de UAC.
3. Espere a que termine (`=== installation succeeded ===`). El registro se escribe
   en `C:\ProgramData\LunaBridge\install.log`.

Lo que hace el instalador:

| Paso | Destino |
|---|---|
| Copiar | `C:\ProgramData\LunaBridge` (servicio `app\`, interfaz `client\`, `bin\ffmpeg.exe`, filtro, DLL de MF) |
| Registrar | cámara de Media Foundation + filtro de DirectShow, para todo el equipo en `HKLM\SOFTWARE\Classes\CLSID` |
| Servicio | servicio de Windows `LunaBridge`, inicio automático, reinicio tras fallo, registro `service.log` |
| Accesos directos | menú Inicio + escritorio → `LunaBridge-Client` |
| Entrada | «Aplicaciones y características», desinstalable desde la configuración de Windows |

¿La IP de la cámara es distinta de `192.168.42.1`? Entonces, en un símbolo del sistema:

```bat
powershell -ExecutionPolicy Bypass -File Install-LunaBridge.ps1 -Ip 192.168.42.2
```

Todos los mensajes siguen el idioma de presentación de Windows. Fuérzelo con
`-Language de` o `-Language en`. Lo mismo para la comprobación:

```bat
powershell -ExecutionPolicy Bypass -File Install-LunaBridge.ps1 -DryRun -Language en
```

### Calidad de imagen (opcional)

De forma predeterminada, el servicio entrega **720p sin filtros** — exactamente la imagen que tenía antes. Si
quiere más, puede indicarlo en el momento de la instalación (esto solo establece los indicadores de calidad del servicio):

```bat
powershell -ExecutionPolicy Bypass -File Install-LunaBridge.ps1 -Upscale cuda -Hwdec cuda -Width 1920 -Height 1080
```

Conmutadores: `-Upscale off|cpu|cuda|vulkan`, `-UpscaleAlgo lanczos|ewa_lanczos|bicubic|bilinear|spline|nearest`,
`-Hwdec off|cuda`, `-Sharpen off|cas|unsharp`, `-SharpenStrength 0.1…2.0`, `-Denoise off|hqdn3d`,
`-Width` / `-Height`. Una **actualización sin estos conmutadores mantiene la configuración existente.** Cambiarla
más tarde funciona en cualquier momento en el cliente a través de **Servicios y conexión → Calidad de imagen del servicio** (el mismo
script `Set-LunaBridgeQuality.ps1`, un aviso de UAC, el servicio se reinicia). Detalles: manual §18.

### Segunda cámara (opcional)

Cada cámara necesita **su propio adaptador Wi-Fi** — Windows no puede estar en su red doméstica/de oficina
y en la red de la cámara con el mismo adaptador al mismo tiempo. Quien empareje la cámara con el
único adaptador Wi-Fi del PC pierde el internet de ese adaptador.

1. Conecte el segundo adaptador Wi-Fi a la red de la segunda cámara (`Luna Ultra … OSC`).
2. Ejecute **`Zweite-Kamera.cmd`** desde esta carpeta (un aviso de UAC). Pregunta por el índice del adaptador
   — Intro acepta 46. El cliente muestra el índice en la fila **Adaptador Wi-Fi**, o ejecute
   `netsh interface ipv4 show interfaces`.
3. La cámara 2 aparece como **`LunaBridge 2 Virtual Camera`** (DirectShow) o `LunaBridge 2
   (Windows virtuelle Kamera)` (Media Foundation). Elija la cámara en la parte superior del cliente —
   la fila **Adaptador Wi-Fi** muestra entonces la red de *esa* cámara (`WLAN 4 (ifIndex 46)`).

También en el cliente: **Ayuda** (guía rápida dentro de la aplicación más los PDF del paquete — funciona
sin internet, es decir, también en la Wi-Fi de la cámara), **Exportar registros (ZIP)** para casos de soporte (registro,
configuración, estado de ambas cámaras, datos de adaptador/red, registros del servicio), **Buscar actualizaciones al
iniciar** con *Comprobar ahora*, y **Desinstalar** para el servicio y la cámara virtual.

## 3. Conexión de la cámara

1. Encienda la cámara (su Wi-Fi OSC solo se inicia entonces). Conecte el PC a la Wi-Fi
   `Luna Ultra … OSC` **manualmente una vez** — es entonces cuando Windows crea el perfil, y solo un
   perfil existente puede usarlo el servicio después.
2. Inicie **`LunaBridge-Client`** (acceso directo del escritorio). **El servicio se une por sí mismo a la
   Wi-Fi guardada de la cámara al iniciarse** y escribe el resultado en el registro, p. ej.
   `[wlan ] 'Luna Ultra …OSC' auf 'WLAN 4' verbunden (0.8 s, Profil 'Luna Ultra …OSC').` Si
   falla, el registro incluye un aviso con una indicación en lenguaje sencillo, p. ej.
   `[wlan ] WARNUNG: kein gespeichertes Windows-Profil '…'` o
   `mehrere Kamera-WLANs gespeichert (…) - nicht eindeutig` (los mensajes del servicio están en alemán).
3. Si el enlace **se cae más tarde**, pulse **`Conectar Wi-Fi`** en el cliente — sin la configuración de Wi-Fi
   de Windows. Aun así requiere una red que se haya **emparejado manualmente una vez**. No obstante, no tiene que
   pulsar nada: **mientras no llegue ninguna imagen, el servicio repite la unión cada
   minuto** (desactívelo con `--wlan-retry-sec 0`). Así, puede encender la cámara más tarde — el
   servicio la busca por sí mismo y registra
   `[wlan ] 'Luna Ultra …OSC' auf 'WLAN 4' verbunden (…, Profil '…').`
4. Las filas de la parte superior muestran el estado: **Servicio**, **Canal de control**, **Vídeo** (fps, fotogramas),
   **Ángulo del cabezal**, **Adaptador Wi-Fi** (`WLAN 4 (ifIndex 46)`) y **Cámara**. Junto a ellas, los
   botones **Conectar**, **Iniciar/Detener servicio**, **Reiniciar/Detener vídeo**, los controles deslizantes del cabezal de la cámara y
   **Ayuda** (guía rápida dentro de la aplicación, más los PDF de este paquete).

## 4. Selección de la cámara en una aplicación

* **Teams / aplicación Cámara / navegador:** cámara `LunaBridge (Windows Virtual Camera)`
* **OBS:** fuente «Dispositivo de captura de vídeo» → `LunaBridge Virtual Camera`

Valores predeterminados (ajustables en el cuadro de diálogo de propiedades de DirectShow): brillo 116,
contraste 128, saturación 128. Los valores residen en
`C:\ProgramData\LunaBridge\procamp.txt` y sobreviven a los reinicios.

En **OBS** también existe «Configurar vídeo» con formato/frecuencia — innecesario para
LunaBridge: la negociación siempre da NV12 al tamaño de la cámara (por eso los desplegables de formato y frecuencia
muestran 0 entradas). La imagen llega según lo configurado.

## 5. Comprobación y diagnóstico

```bat
Diagnose.cmd        :: status report, needs no admin rights, changes nothing
```

Muestra el estado del servicio, las inscripciones COM, los archivos y las últimas líneas del registro del servicio.
Para la comprobación completa del contenido, incluido SHA256:

```bat
powershell -ExecutionPolicy Bypass -File Install-LunaBridge.ps1 -DryRun
```

Lugares útiles cuando algo va mal:

* `C:\ProgramData\LunaBridge\install.log` — lo que hizo el instalador
* `C:\ProgramData\LunaBridge\service.log` — estado, intentos de conexión, errores
* Visor de eventos → Registros de Windows → Sistema → origen `Service Control Manager`

**¿No aparece la cámara?** Reinicie el servicio
(`Restart-Service LunaBridge` en un símbolo del sistema de administrador) y reinicie la
aplicación. A veces Teams/Chrome mantienen bloqueada la cámara virtual tras cerrarse.

## 6. Desinstalación

`Uninstall.cmd` (confirme como administrador) o Configuración de Windows → Aplicaciones → «LunaBridge».
Elimina el servicio, ambas inscripciones y los accesos directos.

```bat
Uninstall.cmd purge      :: also delete logs and settings
```

Los registros, `procamp.txt` y la configuración se conservan de forma predeterminada — útil si solo quiere
reinstalar.

## 7. Límites conocidos de esta versión

* Sin firma de código → aviso de SmartScreen para el instalador, y las aplicaciones muestran
  la cámara bajo un fabricante desconocido.
* **La emisión y la vista previa de la pantalla de la cámara al mismo tiempo** sigue siendo un objetivo
  de proyecto abierto (la aplicación Android de la cámara puede hacer ambas cosas); en modo Wi-Fi, LunaBridge solo
  emite.
* Solo Windows de 64 bits; la cámara virtual necesita Windows 10 2004 o posterior.
* La **calidad de imagen** se lee cuando **se inicia el servicio**: cambiarla cuesta un reinicio del servicio
  (unos segundos sin imagen). Las cifras de escalado/GPU son mediciones de ffmpeg de las
  canalizaciones candidatas, no medidas a través del anillo; `vulkan` está implementado pero no medido en un
  equipo NVIDIA.
* Un PC por sesión de cámara: mientras LunaBridge está en ejecución, la aplicación del teléfono no
  debería emitir al mismo tiempo.
