# LunaBridge

[Български](README.bg.md) | [Hrvatski](README.hr.md) | [Čeština](README.cs.md) | [Dansk](README.da.md) | [Nederlands](README.nl.md) | [English](../../README.md) | [Eesti](README.et.md) | [Suomi](README.fi.md) | [Français](README.fr.md) | [Deutsch](README.de.md) | [Ελληνικά](README.el.md) | [Magyar](README.hu.md) | [Gaeilge](README.ga.md) | [Italiano](README.it.md) | [Latviešu](README.lv.md) | [Lietuvių](README.lt.md) | [Malti](README.mt.md) | [Polski](README.pl.md) | [Português](README.pt.md) | [Română](README.ro.md) | [Slovenčina](README.sk.md) | [Slovenščina](README.sl.md) | [**Español**](README.es.md) | [Svenska](README.sv.md)

**Studio 1.3.0** — Elige uno de los seis estilos integrados o importa un archivo .cube. Ajusta la intensidad (0–100 %) para la cámara virtual y NDI.

**Tu Insta360 Luna Ultra como una cámara Windows normal — por Wi-Fi, sin tarjeta capturadora, sin HDMI, sin
móvil de por medio.** Imagen *y* control en el PC al mismo tiempo, en el software que ya
utilizas: estabilizador (gimbal), zoom con elección de objetivo, exposición, balance de blancos, grabación, seguimiento profundo, vista previa en directo.

> Proyecto independiente. Sin afiliación, respaldo ni soporte de Insta360
> (Arashi Vision Inc.). «Insta360» y «Luna» son marcas registradas de Arashi Vision Inc.,
> usadas aquí únicamente a efectos de identificación. No se utiliza ningún SDK de Insta360.

<p align="center">
  <img src="../images/lunabridge-client.png" alt="LunaBridge en Windows" width="640">
</p>

## Qué te aporta

**Tu cámara en todas las aplicaciones que ya usas.** La imagen en directo se emite como cámara virtual
(Media Foundation y DirectShow) y como fuente NDI — Teams, Zoom, OBS, la aplicación Cámara de Windows,
Chrome/Edge, vMix. Sin tarjeta capturadora, sin HDMI, sin móvil.

**Control total desde el escritorio.** Estabilizador (paneo/inclinación), una barra de zoom con elección de objetivo (gran angular 1–15×, tele
4,5–22,5×), una ventana de tele, exposición y balance de blancos, inicio/parada de grabación y seguimiento profundo — desde
el cliente, no desde la aplicación móvil de la cámara.

**Posiciones fijas con una sola pulsación.** Seis preajustes por cámara (paneo, inclinación, paso de zoom y objetivo en uno) en
`Ctrl+1` … `Ctrl+6`, además de un endpoint HTTP local que Stream Deck o Bitfocus Companion pueden controlar.

**La grabación se ejecuta en la cámara, no en el PC.** Inicio y parada desde el cliente; el archivo llega a la
propia tarjeta de la cámara con los ajustes configurados allí, y la imagen en directo sigue funcionando
(medido: sin cambios ~30 fps).

**Los últimos segundos no se pierden.** **Guardar repetición** (`Ctrl+Shift+R`) escribe los últimos segundos desde la
memoria al disco — sin tocar la cámara y sin interrumpir la grabación.

**Un seguimiento que puedes verificar — y un punto que la cámara mantiene por sí misma.** Inicio/parada se comporta como pulsar
el botón del joystick, y la vista previa integrada dibuja el recuadro de seguimiento en rojo. Durante el seguimiento profundo la
persona seguida se coloca en una de las **nueve posiciones fijas** de la aplicación Insta360 — o en cualquier punto
que ajustes **en fracciones de imagen** (`±0.45`) — y la **cámara la mantiene ahí con su propio bucle de control
**. El **recorrido** (patrol) panea suavemente entre dos posiciones guardadas; un movimiento manual o activar el seguimiento lo
pausa, y el mismo botón lo reanuda.

**Batería, tarjeta y temperatura de un vistazo.** La línea de estado muestra lo que la cámara realmente
informó — carga, corriente de red, espacio libre, tiempo de grabación restante, temperatura del sensor — o «aún no hay informes
de la cámara» en lugar de un 0 % inventado, y se vuelve naranja por debajo del 15 % de batería, con una tarjeta casi llena
o un sensor caliente.

**Clips de la tarjeta sin sacarla.** El navegador de clips (**Grabaciones…**) lista los vídeos de la
tarjeta de memoria de la cámara — fecha, duración, tamaño — y los descarga a través del propio servicio de archivos Wi-Fi
de la cámara. No se toca nada de la tarjeta: sin borrar, sin sobrescribir.

**Una imagen más nítida donde tú lo decides.** El reescalado Lanczos, la decodificación GPU, la nitidez y la reducción de ruido
se activan como perfil por cámara (Servicios y conexión → Calidad de imagen). La cámara envía 720p por
Wi-Fi; reescalarlo una vez, bien, antes de que la aplicación lo vea se ve mejor y consume menos CPU.

**Tres interfaces — una para cada tarea.** *Asistente* pone las tres cosas que realmente haces en primer
plano (grabar, guardar los últimos segundos, apuntar el cabezal) y pliega todo lo demás bajo *Más*; *Cockpit* es
el panel completo con pestañas para cámara, imagen, diagnóstico y registro; *Studio* mantiene el control a la izquierda
y una gran vista previa a la derecha. El **mundo de color** (Igual que Windows, Claro, Oscuro) se recuerda, incluidas las
barras de título oscuras.

**Funciona sin supervisión.** El servicio se une a la Wi-Fi guardada de la cámara al arrancar y repite la unión una vez
por minuto mientras no llega ninguna imagen; si los fotogramas se atascan durante minutos, reconstruye la sesión, y un cabezal
aparcado se despierta automáticamente.

**Dos cámaras, dos adaptadores, dos fuentes.** Cada Luna Ultra recibe su propio adaptador Wi-Fi y su propio
servicio — dos cámaras virtuales y dos fuentes NDI, capturadas de forma independiente. Dos ángulos sin un
conmutador y sin un segundo PC.

**Libre y abierto.** Apache-2.0, sin SDK de Insta360, sin cuenta, sin telemetría. Windows 10 2004+ o
Windows 11, 64 bits, **sin instalación de .NET** — el paquete incluye su propio entorno de ejecución. La **Ayuda** integrada
funciona sin internet (estás en la Wi-Fi de la cámara, después de todo), y **Exportar registros (ZIP)** recopila
todo lo que necesita una solicitud de soporte en un solo archivo.

## Por qué merece la pena apoyarlo

La Luna Ultra es una buena cámara que, por lo demás, solo habla con la aplicación móvil de Insta360 — este proyecto
se la entrega al PC. Todo lo de aquí se midió en hardware real en lugar de suponerse: se
desmontó el flujo, se sondearon los comandos en la cámara, y los números de este README son lo que volvió
(ver [Estado](#status)). Es un proyecto de una sola persona, no hay ningún fabricante detrás, y se mantiene
independiente a propósito.

Si te ahorra una tarjeta capturadora, una segunda persona en el cabezal o una toma arruinada, puedes devolver
algo:

- **[Invítame a un café](https://buymeacoffee.com/captrauti)** — el enlace de la página principal de este repositorio.
- **Dale una estrella y cuéntaselo a otros.** Para una herramienta como esta, una estrella es el anuncio.
- **Informa de lo que falla y de cómo va tu equipo.** Un ZIP de registros y una descripción valen más que una suposición — los informes
  de otro hardware son la única forma de que los números de aquí sigan siendo honestos.

Todo lo técnico — instalación, protocolo, arquitectura, mediciones — está más abajo.


## Descarga e instalación

Windows 10 2004+ o Windows 11, 64 bits. **No hace falta instalar .NET** — el paquete
incluye su propio entorno de ejecución.

1. Descarga `LunaBridge-<version>-win-x64.zip` desde la
   [última versión](https://github.com/CaptRauti/LunaBridge/releases/latest).
2. Descomprímelo en una carpeta permanente y ejecuta **`Install.cmd`** (un aviso de UAC).
3. Únete al AP Wi-Fi de la cámara (`Luna Ultra … OSC`) e inicia **LunaBridge Client** — o pulsa
   **Conectar Wi-Fi** en el cliente. Si la cámara ya es un perfil Wi-Fi guardado, el servicio
   se une a él por sí mismo en cuanto arranca y escribe el resultado en el registro.

> **Importante: una conexión Wi-Fi por cámara.** LunaBridge se vincula a **un** adaptador Wi-Fi
> (`--if-index`) y mantiene su enlace al punto de acceso de la cámara activo de forma permanente. Usa un
> **segundo** adaptador (un lápiz USB Wi-Fi) para eso y déjaselo solo a la cámara. Quien
> empareje la cámara usando el único adaptador Wi-Fi del PC pierde el internet de ese adaptador: Windows
> no puede estar en tu red doméstica/de oficina y en la red de la cámara con el mismo adaptador al mismo
> tiempo. Ver [Dos cámaras, dos adaptadores](#two-cameras-two-adapters).

Elige la cámara en tu aplicación:

| Consumidor | Dispositivo |
| --- | --- |
| Teams, aplicación Cámara, Chrome/Edge | `LunaBridge (Windows virtuelle Kamera)` (Media Foundation) |
| OBS, ffmpeg, aplicaciones Win32 antiguas | `LunaBridge Virtual Camera` (DirectShow) |
| OBS (DistroAV), vMix, NDI Studio Monitor | `MACHINENAME (LunaBridge)` — `MACHINENAME (LunaBridge 2)` para la cámara 2 (NDI; requiere el entorno de ejecución NDI gratuito, ver [Salida NDI](#ndi-output)) |

En el cliente: **Exportar registros (ZIP)** recopila el registro de la GUI, los ajustes, el estado de ambas
cámaras, los datos de adaptador/red y los registros del servicio en un solo archivo para solicitudes de soporte.
**Buscar actualizaciones al iniciar** (más *Comprobar ahora*) obtiene nuevas versiones de GitHub, y
**Desinstalar** elimina el servicio y la cámara virtual de nuevo. La opción
**Mover el cabezal en directo mientras se mantiene el control** hace que el estabilizador siga el control deslizante directamente —
sin ella el cabezal solo se mueve cuando lo sueltas.

**Conviene saberlo:** el servicio se une al perfil Wi-Fi guardado de la cámara por sí mismo al arrancar y repite
la unión una vez por minuto mientras no llega ninguna imagen — así que la cámara puede encenderse mucho después del PC.
**Conectar Wi-Fi** en el cliente hace lo mismo bajo demanda, y **Ayuda** abre una guía de seis pasos dentro
de la aplicación; funciona en la Wi-Fi de la cámara, donde no hay internet.

Los binarios no están firmados, así que SmartScreen avisará una vez — es lo esperado.
Instrucciones paso a paso, diagnóstico y desinstalación: [guía de instalación (inglés)](../../packaging/install/README-INSTALL.en.md) · [Deutsch](../../packaging/install/README-INSTALL.md).
Manual de uso completo (de la instalación a la desinstalación, cada ventana y mensaje):
[**User Manual (PDF)**](../User-Manual.pdf) · [**Bedienungsanleitung (PDF, Deutsch)**](../Bedienungsanleitung.pdf) —
ambos se incluyen en el archivo de la versión y junto al cliente en `help\`.

Para reconstruir tú mismo el archivo de la versión:

```powershell
powershell -ExecutionPolicy Bypass -File packaging\build-release.ps1 -Version 1.2.9
```

## Dos cámaras, dos adaptadores

Cada Luna Ultra recibe **su propio adaptador Wi-Fi** y **su propio servicio**. Ambas cámaras responden en
`192.168.42.1` — lo único que las distingue es el adaptador (`ifIndex`) al que está
vinculado el servicio.

1. Únete a la primera cámara con el primer adaptador, ejecuta `Install.cmd` (cámara 1 → cámara virtual
   `LunaBridge Virtual Camera`).
2. Únete a la segunda cámara con el segundo adaptador, luego ejecuta
   [`scripts/install-lunabridge2.ps1`](../../scripts/install-lunabridge2.ps1) **como administrador**
   (cámara 2 → `LunaBridge 2 Virtual Camera`).
3. En el cliente de LunaBridge elige la cámara en la parte superior: la fila **Adaptador Wi-Fi** muestra en qué
   red está *esa* cámara (`WLAN 4 (ifIndex 46)`) para que dos cámaras no se puedan confundir.

Si dos cámaras comparten un adaptador, el emparejamiento falla o el enlace de vídeo se cae — cada cámara necesita su
propia conexión.

## Salida NDI

Cada servicio también anuncia su imagen como **fuente NDI** en la red — sin software adicional, sin
segundo flujo desde la cámara:

    MACHINENAME (LunaBridge)      cámara 1
    MACHINENAME (LunaBridge 2)    cámara 2

El prefijo del nombre de equipo proviene del entorno de ejecución NDI, no de LunaBridge. Requiere el entorno de ejecución NDI
gratuito (NDI 5 o 6, de ndi.video) en la máquina que ejecuta el servicio; sin él el servicio funciona
sin cambios y la línea **NDI:** del cliente muestra `runtime not found` — un botón **Descargar el entorno de ejecución de NDI** junto a esa línea abre la página oficial. Sin ningún receptor conectado el
servicio no copia ningún fotograma y no envía nada — el anillo solo se lee una vez que se conecta un receptor.
`--no-ndi` desactiva la salida, `--ndi-name` la renombra (instalador: `-NoNdi`, `-NdiName`). Detalles:
sección 17 del manual. Los receptores NDI deben buscar en la LAN/WLAN normal — no dentro de la propia
subred AP aislada de la cámara `192.168.42.0/24`.

## Calidad de imagen (reescalado, decodificación GPU, nitidez)

Diseño, mediciones y lo que se dejó fuera: [`docs/design/upscaling-and-image-quality.md`](../design/upscaling-and-image-quality.md).

La cámara envía 720p por Wi-Fi; el servicio decodifica HEVC y escribe fotogramas NV12 en el anillo
compartido que leen la cámara virtual y NDI. **Cómo** ocurre eso es un ajuste del servicio, no una
ruta de código fija:

| Conmutador del servicio | Valores | Predeterminado |
|---|---|---|
| `--upscale` | `off`, `cpu`, `cuda`, `vulkan` | `off` (= comportamiento anterior) |
| `--upscale-algo` | `lanczos`, `ewa_lanczos`, `bicubic`, `bilinear`, `spline`, `nearest` | `lanczos` |
| `--hwdec` | `off`, `cuda` | `off` |
| `--sharpen` / `--sharpen-strength` | `off`, `cas`, `unsharp` / `0.1 … 2.0` | `off` / `0.5` |
| `--denoise` | `off`, `hqdn3d` | `off` |
| `--width` / `--height` | geometría publicada (anillo, cámara virtual, NDI) | `1280` / `720` |

**Nota práctica sobre `--hwdec cuda`:** con la decodificación por hardware los fotogramas decodificados se copian de vuelta desde
la VRAM a la RAM del sistema (`hwdownload`) antes de llegar al anillo compartido `LunaBridgeFrames` y a NDI. En una
iGPU débil, dos cámaras con `--hwdec` significan que esta lectura de vuelta se ejecuta dos veces sobre el mismo bus PCIe — para
720p30, la decodificación puramente por CPU (`off`) puede dar una carga de bus menor y tasas de fotogramas más estables que `--hwdec`.

Todo ocurre dentro del proceso hijo de ffmpeg (la cadena `-vf` y las opciones de hwaccel). Sin nueva
dependencia nativa, sin memoria de GPU en el anillo: ffmpeg sigue escribiendo exactamente un fotograma NV12 del
tamaño objetivo en `pipe:1`.

**Los valores predeterminados reproducen el comportamiento anterior byte por byte.** Una prueba unitaria compara la lista
completa de argumentos de `VideoPipelineOptions.Default` con la previamente codificada de forma fija, así que «nada
seleccionado» no puede cambiar la imagen en silencio.

### Qué aporta (medido en la máquina de desarrollo, HEVC 720p → 1080p, tiempo de CPU por fotograma)

| Ruta | CPU/fotograma |
|---|---|
| passthrough 720p (sin escalado) | ~1.2 ms |
| `scale` CPU bilinear *(la ruta anterior)* | 4.4 ms |
| `scale` CPU lanczos | 5.4 ms |
| CUDA `scale_cuda` lanczos (+ subida/bajada) | 0.9 ms |
| decodificación NVDEC + `scale_cuda` | 0.53 ms |
| decodificación por software + Lanczos CPU | 8.5 ms |

Dos notas honestas. El reescalado no inventa detalle — la fuente sigue siendo 720p, y la ganancia es *un* buen
paso de escalado con Lanczos en lugar de un segundo, barato, dentro de Teams u OBS, más la nitidez CAS
contra la suavidad que deja la compresión Wi-Fi. Y una salida 1440p/2160p hace la imagen
más grande, no mejor.

### Cómo cambiarlo

* **En el cliente:** *Servicios y conexión → Calidad de imagen del servicio*, elige un perfil, **Aplicar**. El botón
  llama a `Set-LunaBridgeQuality.ps1`, que reescribe solo los indicadores de calidad en el registro
  del servicio (`sc.exe config`) y reinicia el servicio. El registro de la cámara virtual nunca
  se toca — recrearlo dejaría entradas duplicadas en Teams y Zoom. La tarjeta de estado
  muestra bajo **Calidad de imagen:** lo que informa el servicio; un servicio demasiado antiguo para conocer el campo
  no informa nada y la aplicación lo dice en lugar de suponer.
* **En un terminal:**
  `powershell -ExecutionPolicy Bypass -File Set-LunaBridgeQuality.ps1 -Upscale cuda -Hwdec cuda -Width 1920 -Height 1080`
  — `-ResetQuality` elimina todos los indicadores, `-DryRun` solo imprime, `-NoRestart` escribe sin reiniciar.
* **En el momento de instalar o actualizar:** `Install-LunaBridge.ps1` acepta los mismos conmutadores (`-Upscale`,
  `-UpscaleAlgo`, `-Hwdec`, `-Sharpen`, `-SharpenStrength`, `-Denoise`, `-Width`, `-Height`); una
  actualización sin ellos conserva lo que el servicio ya tenía.

Windows pide permisos (UAC) para el cambio de perfil, porque el registro del servicio se encuentra en
`HKLM\SYSTEM\CurrentControlSet\Services`. El perfil también está allí, así que sobrevive a las actualizaciones y
desaparece con el servicio al desinstalar.

### Por qué la cámara virtual lo sigue

`--width/--height` solía ser una trampa: el anillo y el filtro DirectShow estaban codificados de forma fija a 1280x720, así que un
anillo mayor significaba que cada fotograma se leía como una franja desplazada (escaleras diagonales, imágenes fantasma, croma
en el plano de luma = escala de grises). Tanto el filtro DirectShow como la fuente Media Foundation ahora toman
la geometría de la **cabecera del anillo** y anuncian exactamente lo que produce el servicio, recurriendo
a 1280x720 mientras no se ejecuta ningún anillo.

## Por qué esto es posible

La cámara habla su propio protocolo Bluetooth y Wi-Fi. Lo que construye este proyecto es el
**lado Windows**: un servicio en segundo plano que posee el enlace con la cámara y un dispositivo de cámara
virtual que lo consume.

## Arquitectura

```
[Luna Ultra] --BLE (BE80/81/82)--> [Controller service]   wake / pair / decrypt Wi-Fi credentials
[Luna Ultra] --Wi-Fi AP 192.168.42.x--> [Controller service]  TCP 6666: UCD2 handshake + live
                                          |
                                UCD2 demux -> HEVC Annex-B access units
                                          |
                                decode (ffmpeg child: CPU or NVDEC) -> NV12 frames,
                                optional Lanczos scale + CAS sharpen (see "Image quality")
                                          |
                                shared-memory ring buffer  <----+
                                                                 |
[OBS / Zoom / Chrome] --enumerate--> [DirectShow filter DLL]  reads frames, presents a capture device
```

* **Controller service** — el productor. Posee el enlace de radio, hace el handshake
  UCD2, demultiplexa fotogramas de medios de tipo 1, decodifica, escribe fotogramas en un anillo
  compartido en memoria.
* **Virtual camera filter** — un filtro fuente DirectShow fino registrado con
  `regsvr32`. Se ejecuta dentro del proceso de la aplicación consumidora y lee fotogramas del
  anillo. Es el mismo modelo que usa OBS Virtual Camera, y es por lo que
  la cámara aparece en todos los consumidores de DirectShow.
* **Video pipeline** — el paso de decodificación es un proceso hijo de ffmpeg, configurado por
  `VideoPipelineOptions` (`src/LunaBridge.Core/Video/`). Sus indicadores son ajustes del servicio
  (`--upscale`, `--hwdec`, `--sharpen`, `--denoise`, `--width/--height`); los valores predeterminados son la
  canalización previamente codificada de forma fija, verificada por una prueba unitaria. El cliente los cambia en
  *Servicios y conexión → Calidad de imagen del servicio* mediante `Set-LunaBridgeQuality.ps1`.

**Redes:** un **segundo adaptador Wi-Fi dedicado** se une al AP de la cámara y
lleva una ruta `192.168.42.0/24`, de modo que el adaptador principal conserva internet/LAN.

## Estado

| Fase | Alcance | Estado |
| --- | --- | --- |
| 0 | Códec UCD2, checksum, servidor de cámara simulado, pruebas de protocolo | ✅ hecho |
| 1 | Arranque BLE (wake, handshake P-256/AES-GCM, credenciales Wi-Fi) | ✅ verificado (cámara real) |
| 2 | Unión Wi-Fi en el 2º adaptador + sesión TCP | ✅ verificado (cámara real) |
| 3 | Inicio en directo, demux HEVC, verificación contra la cámara real | ✅ verificado (cámara real) |
| 4 | Decodificación a fotogramas, anillo en memoria compartida | ✅ verificado (cámara real, 720p30) |
| 5 | Filtro de cámara virtual DirectShow | ✅ verificado (cámara real, captura con ffmpeg) |
| 6 | Empaquetado del servicio, config, canal de control | ✅ servicio de Windows instalado, 720p30 en directo |
| 7 | Reelaboración de la GUI, directo automático al conectar, deslizadores del estabilizador, instalador | ✅ hecho (paquete 0.1.0 publicado) |
| 8 | Segunda cámara (un servicio por adaptador), exportación de registros (ZIP), actualización automática, desinstalación desde la GUI, deslizador en directo | ✅ hecho (paquete 1.1.0) |
| 9 | Unión Wi-Fi automática al arrancar el servicio, botón de reconexión Wi-Fi, ayuda integrada, manuales como PDF en el archivo | ✅ hecho (1.1.5) |
| 10 | Repetir la unión Wi-Fi cada minuto mientras no llega ninguna imagen (la cámara puede encenderse más tarde) | ✅ hecho (1.1.6) |
| 11 | Corrupción de imagen desde la cámara virtual: el servicio escala al tamaño del anillo, el filtro comprueba la cabecera del anillo y devuelve negro en lugar de una imagen desplazada | ✅ hecho (1.1.7) |
| 12 | El atasco se cura solo: sin fotogramas durante minutos, el servicio reconstruye la sesión por sí mismo | ✅ hecho (1.1.8) |
| 13 | Instalador: `-WlanSsid` con espacios ya no rompe la cámara 1, y `--if-index` sobrevive al registro del servicio | ✅ hecho (1.1.9) |
| 14 | Escalado que conserva la relación de aspecto hacia el anillo (barras negras en lugar de una imagen estirada) | ✅ hecho (1.1.10) |
| 15 | El emparejamiento BLE se completa en lugar de abortar con `error` | ✅ hecho (1.1.11) |
| 16 | El vínculo al adaptador sobrevive a un reinicio (GUID de interfaz en lugar del número de adaptador) | ✅ hecho (1.1.12) |
| 17 | Barra de zoom y elección de objetivo (gran angular 1–15×, tele 4,5–22,5×), ventana de tele | ✅ hecho (1.1.13) |
| 18 | Control de la cámara desde el PC: grabación, seguimiento profundo, vista previa en directo en la aplicación, y el nombre de archivo de una grabación | ✅ hecho (1.1.14) |
| 19 | La cámara virtual sobrevive a un reinicio del servicio (el anillo obsoleto se reemplaza en lugar de que el dispositivo quede muerto) | ✅ hecho (1.1.15) |
| 20 | Salida NDI: cada servicio anuncia su imagen como su propia fuente NDI (OBS/DistroAV, vMix) | ✅ hecho (1.1.15) |
| 21 | Calidad de imagen en el servicio: `--upscale`/`--hwdec`/`--sharpen`/`--denoise`, geometría desde la cabecera del anillo, perfiles en el cliente | ✅ hecho (1.2.3) |
| 22 | Control de estudio: seis preajustes PTZ (cliente, `Ctrl+1`–`Ctrl+6`, `/api/preset/*`), `--flip`/`--mirror`, fotogramas de tally de grabación y NDI | ✅ hecho (1.2.4) |
| 23 | Telemetría de hardware: batería, funcionamiento con corriente, espacio de la tarjeta, tiempo de grabación restante y temperatura en la línea de estado y en `/api/status` | ✅ hecho (1.2.4) |
| 24 | Vínculo al adaptador, segunda ronda: el enlace re-resuelve el GUID de interfaz antes de **cada** intento de conexión (medido 2026-12-05: el mismo dongle pasó de ifIndex 19 a 20, enlace muerto hasta que se reinició el servicio); un `--if-index` sin adaptador Wi-Fi se rechaza en lugar de morir con «An invalid argument» | ✅ hecho (1.2.4) |
| 25 | Vínculo del perfil en el asistente de configuración: **Vincular el perfil solo a este adaptador** escribe el perfil Wi-Fi de la cámara exclusivamente en el adaptador seleccionado (`interface=`, `user=all`, `autoSwitch=false`) y lo borra de todos los demás adaptadores inalámbricos (medido 2026-12-05: el adaptador de internet no tiene ningún perfil de Luna después, ambos flujos de vuelta a 30 fps) | ✅ hecho (1.2.4) |
| 26 | Los adaptadores virtuales Wi-Fi Direct ya no se ofrecen en la lista de adaptadores (se reportan como inalámbricos pero nunca pueden llevar un perfil), y el vínculo del perfil se limpia en relación con el adaptador **seleccionado** en lugar del GUID almacenado — de lo contrario el adaptador previamente vinculado conservaba el perfil de la cámara | ✅ hecho (1.2.4) |
| 27 | Los conmutadores de geometría actúan con su propio botón **Aplicar geometría** (antes no escribían nada hasta que se pulsaba Aplicar del bloque de calidad, lo que parecía «sin función»), y una ranura de preajuste con nombre ya no cierra el cliente (un `{}` en un patrón de formato lanzaba una excepción al dibujar) | ✅ hecho (1.2.5) |
| 28 | Navegador de clips: el botón **Grabaciones…** lista los vídeos de la tarjeta de memoria de la cámara (`GET_FILE_LIST` cmd 13 a través de la sesión del servicio **en ejecución**, `.mp4` + `.lrv` fusionados en una grabación), obtiene el tamaño mediante una cabecera de rango (`HEAD` responde `405`), descarga uno tras otro a través del servicio de archivos de la cámara y deja un archivo abortado como `.part` en lugar de hacer pasar un MP4 a medias por completo (medido 2026-12-06: 53,4 MB byte a byte, `cmd 38` permaneció en silencio → fecha a partir del nombre del archivo) | ✅ hecho (1.2.6) |
| 29 | Recorrido y desfase de seguimiento: movimiento suave entre dos ranuras de preajuste (pasos de 100 ms desde el tiempo realmente transcurrido, una pausa forzada se descarta, el recorrido se detiene en cualquier movimiento manual y cuando se activa el seguimiento) más un desfase de composición en **fracciones de imagen** (±0.45) durante el seguimiento profundo (`/api/patrol/*`, `Patrol`/`TrackingOffset` en `/api/status`) | 🟡 recorrido medido contra la cámara (2026-12-06: el cabezal se mueve de forma constante 0 ↔ 47° en ~9 s = 6°/s, 3 s de pausa en ambos extremos, un ciclo 22 s, `/api/patrol/start` y `/stop` ambos `200`) — el desfase de seguimiento se **reelaboró en 1.2.8**: el punto ya no se sigue con un bucle de ángulo del lado del cliente (que temblaba) sino que se fija en la propia cámara (`cmd 244 SET_PRESET_COMPOSITION`, un punto para el **centro** de la persona más el marcador de la aplicación `0.0591 × 0.1051`), que luego lo mantiene con su propio bucle; nueve posiciones fijas como la aplicación, deslizadores libres en fracciones de imagen; medido en el dispositivo 2026-12-07 (objetivo `0.267/0.447` → centro del sujeto `0.295/0.454`, fila superior recortada en el borde del encuadre para una persona alta) (1.2.8) |
| 30 | Repetición instantánea en el PC: los últimos segundos residen en la memoria del servicio y se escriben en un clip con una pulsación de botón (`--replay-seconds`, botón **Guardar repetición** o `Ctrl+Shift+R`, `POST /api/replay/save`, `Replay` en `/api/status`); remux a MP4/hvc1 sin recodificar | ✅ activado contra la cámara (2026-12-06, `--replay-seconds 15`): el clip contiene 14,95 s / 448 fotogramas y se decodifica sin errores (hvc1, 1280×720, 29.97 fps); hacerlo descubrió un fallo en la lógica del búfer que ahora está corregido — `Take()` empezaba en el keyframe más reciente en lugar del más antiguo dentro de la ventana, así que el clip solo contenía 0,0 s / 1.3 s (1.2.8) |

| 31 | Interfaz: tres disposiciones (**Asistente** — tres botones grandes delante, el resto bajo *Más* —, **Cockpit** — el panel completo con pestañas de cámara/imagen/diagnóstico/registro —, **Studio** — control a la izquierda, gran vista previa a la derecha), un **mundo de color** (sistema/claro/oscuro, barras de título oscuras, aplicado antes de la primera ventana) y **Restablecer los valores predeterminados** en cada ventana de ajustes (solo los campos de esa ventana, el enlace con la cámara se conserva, se escribe solo al pulsar *Guardar*) | ✅ hecho (1.2.8) |
| 32 | Acoplamiento y vínculo WLAN: tras el emparejamiento, el perfil WLAN de Windows de la cámara se vincula a **exactamente un** adaptador y se elimina de todos los demás; un perfil de otra cámara en el adaptador de destino se informa en lugar de usarse en silencio (ambas cámaras son `192.168.42.1`, solo el adaptador las distingue); el éxito se decide releyendo el almacén de perfiles, porque netsh informa «successful» incluso cuando no se guardó nada. Se corrigen con ello dos fallos de interfaz: cambiar la cámara vuelve a vincular la vista previa (antes, la cámara anterior seguía pintando en la imagen compartida mientras la nueva aún no tenía estado — la imagen de la cámara 2 en el perfil de la cámara 1 mientras su servicio estaba caído), y la **Exportación de registros** ahora también está en el pie junto a *Buscar actualizaciones* y *Desinstalar* (accesible en las tres disposiciones) | ✅ hecho (1.2.9) |

Las fases 0–5 están verificadas contra una Luna Ultra real: arranque BLE y unión Wi-Fi en
el hardware real, luego demux HEVC en directo, decodificación (720p30) hacia el
anillo compartido y una captura con ffmpeg desde la cámara virtual DirectShow.

**Varias cámaras funcionan:** cada una con su propio servicio en su propio adaptador — ver
[Dos cámaras, dos adaptadores](#two-cameras-two-adapters); diseño en
[`docs/design/multi-camera-and-cross-platform.md`](../design/multi-camera-and-cross-platform.md).

## Cuando la imagen llega sesgada o sin color

Escaleras diagonales, varios fantasmas desplazados, escala de grises con dominante de color: esto no es un problema de
formato de OBS, y el diálogo de propiedades de la cámara no puede solucionarlo. La causa es una **falta de coincidencia de geometría
entre el anillo y quien lo lee**: un lector que asume otro tamaño (o zancada de fila) que el que el anillo
realmente escribe lee cada fotograma como una franja equivocada.

Desde la corrección del escalado:

- ffmpeg escala el flujo **conservando la relación de aspecto** al tamaño del anillo
  (`-vf scale=W:H:force_original_aspect_ratio=decrease,pad=W:H:(ow-iw)/2:(oh-ih)/2`), así la imagen se mantiene
  correcta incluso cuando la cámara entrega otra cosa. Un flujo que no es 16:9 recibe **barras negras**
  rellenadas; hasta 1.1.8 se estiraba en su lugar (imagen distorsionada, informado el 1 dic 2026). La nitidez
  sigue el tamaño del flujo; el servicio registra un `Hinweis` con ambos tamaños y la dirección de las barras la primera
  vez que difieren.
- El filtro lee la cabecera del anillo y, desde 1.2.1, anuncia **exactamente el tamaño que el anillo escribe**
  (recurriendo a 1280×720 mientras no se ejecuta ningún anillo). Si la cabecera sigue sin coincidir con lo que el filtro
  ofrece, devuelve **negro** y registra el motivo en lugar de mostrar una imagen desplazada. Un tamaño cambiado
  mediante `--width/--height` por lo tanto surte efecto sin reinstalar la cámara.

Comprobación en la máquina del probador:

```powershell
Select-String -Path C:\ProgramData\LunaBridge\service.log -Pattern 'geometry=|WARNUNG' | Select-Object -Last 5
Get-CimInstance Win32_Process -Filter "Name='lunabridge-service.exe'" | Select-Object ProcessId,SessionId,CommandLine
```

Dos procesos `lunabridge-service.exe` (uno en la sesión 0 como el servicio, otro iniciado a mano en la
sesión 1) escriben en el mismo anillo y producen fotogramas desgarrados con bandas desplazadas — eso no es un
problema de geometría sino de doble funcionamiento.

## Compilar y probar

```bash
dotnet build
dotnet test          # 574 tests, incl. a real HEVC round trip verified with ffprobe
```

## Higiene de sesión (por qué el estabilizador permanece despierto)

El cabezal se aparca — apunta hacia abajo, imagen plana/gris — siempre que nada lo sostiene: ese es
el estado de reposo de la cámara, y en el firmware actual un simple inicio-en-directo ya no lo
despliega. Así que el servicio

* envía **cmd 118 `{1:5}`** antes de cada inicio-en-directo (de nuevo tras cada reconexión), y
  nunca envía **118 `{1:1}`**, que es la señal de «plegar para el álbum» de la aplicación;
* detecta el estado aparcado a partir de los fotogramas decodificados por sí mismo: `ParkedFrameDetector` vigila
  la dispersión de luma y, tras ~50 fotogramas planos, vuelve a despertar el cabezal y reinicia el directo
  (limitado a un intento cada 15 s; `--no-rewake` lo desactiva);
* envía **cmd 2** (detener directo) en un apagado limpio, tal como la aplicación deja una sesión.

La cámara sigue aparcándose por su propio temporizador **Auto Power Off** una vez que no se ejecuta ninguna sesión -
ajústalo a *Never* en el dispositivo si el cabezal debe permanecer desplegado.

## Ejecutar la cámara simulada (sin hardware)

```bash
dotnet run --project src/LunaBridge.Mock.Cli -- --port 6666 --loop
# feed a real elementary stream and split it into access units:
dotnet run --project src/LunaBridge.Mock.Cli -- --port 6666 --hevc tests/LunaBridge.Core.Tests/TestData/preview.hevc
```

## Ejecutar la cámara virtual (sin hardware)

```bash
# 1. mock camera: loop the HEVC fixture as UCD2 access units
dotnet run --project src/LunaBridge.Mock.Cli -- --port 6666 --loop \
    --hevc tests/LunaBridge.Core.Tests/TestData/preview.hevc

# 2. producer: camera link -> HEVC demux -> decode -> NV12 shared-memory ring
dotnet run --project src/LunaBridge.Service -- --ip 127.0.0.1 --seconds 0

# 3. build + register the filter (per-user, no admin required)
native/LunaBridge.VirtualCam/build.bat
native/LunaBridge.VirtualCam/register-user.bat <path-to-ax printed by build>

# 4. consume it
ffmpeg -f dshow -list_options true -i "video=LunaBridge Virtual Camera"
ffmpeg -f dshow -i "video=LunaBridge Virtual Camera" -frames:v 1 out.png
```

El filtro lee el anillo (`LunaBridgeFrames`) y repite el fotograma más reciente a
25 fps; sin ningún productor en ejecución entrega negro en lugar de bloquear el grafo.
Contrato entre ambos lados: `[0..4096) header + slots × (stride × height × 3/2)`
bytes, magic `'LBR1'` — `src/LunaBridge.Core/Video/FrameRing.cs` y la
estructura `RingHeader` del filtro deben permanecer en sincronía.

**Matriz de consumidores (lo que realmente ve el dispositivo):** ffmpeg/DirectShow ✅ verificado.
Los consumidores solo de Media Foundation (Chrome, Cámara de Windows 11) no ven un
filtro solo de DirectShow — para eso está la ruta de la cámara virtual MF.

## Estructura

```
src/LunaBridge.Core/      UCD2 codec, checksum, protobuf, Annex-B, protocol types
src/LunaBridge.Mock/      fake Luna Ultra server (UCD2 + media streaming)
src/LunaBridge.Mock.Cli/  runnable mock
src/LunaBridge.Probe/     bring-up CLI: probe a real camera (TCP 6666, live capture)
src/LunaBridge.Service/   Windows service: camera link, decode, frame ring, control pipe
src/LunaBridge.Client/    WPF control app (status, live, gimbal)
native/                   DirectShow virtual-camera filter (C++) + Media Foundation source
packaging/install/        installer, updater, Set-LunaBridgeQuality.ps1 (service image quality)
tests/LunaBridge.Core.Tests/
scripts/                  install/uninstall helpers (services, autostart)
```

## Créditos

Conocimiento del protocolo y referencias públicas:

* [`diamondfsd/luna-ai-cut`](https://github.com/diamondfsd/luna-ai-cut) — códec BLE/TCP, handshake P-256 + AES-GCM (MIT).
* [`erik-sutton95/OpenInstaCine`](https://github.com/erik-sutton95/OpenInstaCine) — manual del protocolo, documentación de vista en directo y medios (Apache-2.0).
* [`Ripwords/insta360-luna-ultra-desktop`](https://github.com/Ripwords/insta360-luna-ultra-desktop) — IDs de comando y capturas medidos.
* [`iliakonnov/insta360-nas`](https://github.com/iliakonnov/insta360-nas) — esquema protobuf de la comunidad.

## Soporte

LunaBridge es gratuito y seguirá siéndolo. Si te ahorró un móvil de por medio, puedes
invitarme a un café — eso es lo que mantiene vivo el trabajo del protocolo:

[![Buy Me a Coffee](https://img.shields.io/badge/Buy%20Me%20a%20Coffee-captrauti-FFDD00?logo=buy-me-a-coffee&logoColor=black)](https://buymeacoffee.com/captrauti)

## Licencia

Apache-2.0 — ver [LICENSE](../../LICENSE). Copyright 2026 CaptRauti.
