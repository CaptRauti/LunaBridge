# LunaBridge — Manual de usuario

[Български](USER-MANUAL.bg.md) | [Hrvatski](USER-MANUAL.hr.md) | [Čeština](USER-MANUAL.cs.md) | [Dansk](USER-MANUAL.da.md) | [Nederlands](USER-MANUAL.nl.md) | [English](USER-MANUAL.md) | [Eesti](USER-MANUAL.et.md) | [Suomi](USER-MANUAL.fi.md) | [Français](USER-MANUAL.fr.md) | [Deutsch](BEDIENUNGSANLEITUNG.md) | [Ελληνικά](USER-MANUAL.el.md) | [Magyar](USER-MANUAL.hu.md) | [Gaeilge](USER-MANUAL.ga.md) | [Italiano](USER-MANUAL.it.md) | [Latviešu](USER-MANUAL.lv.md) | [Lietuvių](USER-MANUAL.lt.md) | [Malti](USER-MANUAL.mt.md) | [Polski](USER-MANUAL.pl.md) | [Português](USER-MANUAL.pt.md) | [Română](USER-MANUAL.ro.md) | [Slovenčina](USER-MANUAL.sk.md) | [Slovenščina](USER-MANUAL.sl.md) | [**Español**](USER-MANUAL.es.md) | [Svenska](USER-MANUAL.sv.md)

**Studio 1.3.0** — Elige uno de los seis estilos integrados o importa un archivo .cube. Ajusta la intensidad (0–100 %) para la cámara virtual y NDI.

Elige un estilo, desactiva la comparación y pulsa «Apply to virtual camera and NDI». Para editarlo, pulsa «Disable output and edit». El estilo permanece activo en la salida hasta que se reinicia el servicio. Las ayudas de monitorización solo aparecen en la vista previa.

Este manual cubre **todo el recorrido, desde la instalación hasta una imagen en funcionamiento**: el emparejamiento de la cámara, la conexión a su Wi-Fi, el envío de la imagen a OBS/Teams, el movimiento del cabezal, una segunda cámara, la actualización automática, la solución de problemas y la desinstalación. Se aplica a LunaBridge **1.1.5** y versiones posteriores.

* Copia imprimible: `User-Manual.pdf` (se incluye en el ZIP junto a este archivo)
* Guía de instalación breve: [`packaging/install/README-INSTALL.en.md`](../packaging/install/README-INSTALL.en.md)
* Arquitectura y estado de las fases: [`README.md`](../README.md)

---

## 1. Qué es LunaBridge

La **Insta360 Luna Ultra** envía su imagen en directo como un flujo HEVC a través de su **propia Wi-Fi**
(`192.168.42.1`, TCP `6666`). LunaBridge recibe ese flujo en un **segundo adaptador Wi-Fi**,
lo decodifica en la GPU y lo publica como una **cámara virtual**.

| Ruta de la cámara | Nombre mostrado a las aplicaciones | pensada para |
|---|---|---|
| **Media Foundation** | `LunaBridge (Windows virtuelle Kamera)` | Teams, Windows Camera, Chrome/Edge, Windows Studio |
| **DirectShow** | `LunaBridge Virtual Camera` | OBS, VLC, ffmpeg, aplicaciones Win32 antiguas |

Ambas rutas muestran la misma imagen. Elija el dispositivo que le ofrezca la aplicación.

Intervienen dos programas:

* **Servicio de Windows** (`lunabridge-service.exe`) — mantiene el enlace con la cámara de forma
  permanente. Se ejecuta sin que haya un usuario con sesión iniciada y arranca automáticamente al
  iniciar el equipo.
* **Interfaz de control** (`LunaBridge.Client`) — estado, emparejamiento, controles deslizantes del
  cabezal, registros, actualizaciones. Puede cerrar la ventana en cualquier momento — **la imagen se
  mantiene**, porque el servicio sigue ejecutándose.

---

## 2. Requisitos

| | |
|---|---|
| SO | Windows 10 **2004 o posterior** (compilación 19041) o Windows 11, 64 bits |
| Disco | ~1 GB libres en `C:` (programa, ffmpeg, runtime) |
| Permisos | **Administrador solo para la instalación** (servicio + cámara virtual) |
| Wi-Fi | **dos** adaptadores Wi-Fi — véase la nota siguiente |
| .NET | **no es necesario** — las aplicaciones incluyen su propio runtime |

> **Importante: un adaptador Wi-Fi por cámara.** LunaBridge se vincula a **un** adaptador (`--if-guid`,
> con `--if-index` como alternativa) y mantiene su conexión al punto de acceso de la cámara de forma
> permanente. Use un **segundo** adaptador (un adaptador Wi-Fi USB) y déjeselo en exclusiva a la cámara.
> Si empareja la cámara a través del único adaptador Wi-Fi del PC, ese adaptador pierde su conexión a
> internet — Windows no puede estar a la vez en la red doméstica/de oficina y en la red de la cámara.
>
> **La vinculación sigue el GUID de interfaz del adaptador, no su número.** Windows asigna el número
> (`--if-index`) de nuevo en cada arranque — tras un reinicio, una reinstalación del controlador o
> volver a enchufar el adaptador USB, el mismo adaptador puede llevar de repente otro distinto, y el
> servicio ya no lo encuentra («kein Adapter mit ifIndex …», la imagen se queda en negro). El GUID no
> cambia. Por eso el instalador escribe ambos en el servicio; una instalación antigua que solo conoce
> `--if-index` se actualiza por sí sola en la siguiente ejecución.

---

## 3. Instalación

1. Descargue `LunaBridge-<version>-win-x64.zip` desde la
   [página de versiones](https://github.com/CaptRauti/LunaBridge/releases/latest).
2. Descomprima en una carpeta **permanente**, p. ej. `C:\Tools\LunaBridge-1.1.5`
   (no en `Temp` — la información de desinstalación apunta allí).
3. Haga doble clic en **`Install.cmd`** y confirme el aviso de **UAC**.

El instalador verifica el paquete (SHA256), copia los archivos a `C:\ProgramData\LunaBridge`
(subcarpetas `app`, `client`, `bin`; allí residen también la configuración y los registros), registra el
servicio de Windows y la cámara virtual, y crea accesos directos en el menú Inicio y en el escritorio.
También aparece una entrada en **Aplicaciones y características**. No hay una segunda ubicación: el
programa se ejecuta por completo desde `C:\ProgramData\LunaBridge`, y los accesos directos apuntan allí
también.

> **SmartScreen.** Los binarios no están firmados (no hay certificado de firma de código). Windows
> muestra «editor desconocido» en el primer inicio → **Más información → Ejecutar de todas formas**. Es
> lo esperado.

El instalador es bilingüe (alemán/inglés, según el idioma de presentación de Windows) y repetible:
**volver a instalar desde el ZIP es la vía de actualización** (véase §12).

---

## 4. Primer inicio

Orden: **adaptador → emparejamiento → conexión → imagen**. La imagen aparece en cuanto se establece el enlace.

### 4.1 Elegir la tarjeta Wi-Fi para la cámara

1. Encienda la cámara (con batería, no solo con el cargador).
2. Inicie el **LunaBridge Client** (menú Inicio) → **Configuración…**
3. En el bloque **«Adaptador Wi-Fi para el enlace con la cámara»** elija el **segundo** adaptador.
   «Mostrar solo adaptadores inalámbricos» oculta LAN/Bluetooth, «Recargar» vuelve a leer la lista.
4. **Guardar**. La fila **Adaptador Wi-Fi** de la ventana principal muestra ahora el adaptador elegido,
   incluido su `ifIndex` — esa es la asignación «esta cámara está en este adaptador».

En la parte inferior de la misma ventana, **Idioma** cambia la interfaz (alemán/inglés); el cambio
surte efecto al volver a abrir la ventana.

Sin una tarjeta Wi-Fi elegida no se conecta nada: la fila de estado se queda en
«(no se ha seleccionado ningún adaptador Wi-Fi — abrir ajustes)».

### 4.2 Emparejar la cámara (Bluetooth LE)

En **Configuración**, el bloque **«Cámara y emparejamiento (Bluetooth LE)»**:

| Campo/botón | Significado |
|---|---|
| **Nombre BLE** | opcional. La cámara solo anuncia el final de su número de serie, p. ej. `9SVKRS`. Dejar vacío = se toma el dispositivo más fuerte que ofrece el servicio `BE80` y se verifica con su información de dispositivo. |
| **SSID de la cámara** | nombre de la Wi-Fi de la cámara, p. ej. `Luna Ultra 9SVKRS.OSC`. Se establece durante el emparejamiento. |
| **Iniciar emparejamiento** | encuentra la cámara por BLE y lee de ella **el SSID y la contraseña de Wi-Fi**, y almacena ambos. |
| **Cancelar** | cancela un intento de emparejamiento en curso. |
| **Simulación (sin cámara)** | prueba sin radio — solo para solución de problemas. |

**La cámara pide la aprobación en su propia pantalla — confírmela allí.** El registro de emparejamiento
muestra entonces, p. ej., `Paired: … · S/N … · Wi-Fi "Luna Ultra …OSC" (password read, 12 characters)`.
La contraseña se almacena en la configuración y **no** se escribe en el registro.

### 4.3 Conexión

1. En la ventana principal, pulse **Conectar** (ocurre automáticamente al iniciar).
2. Si la Wi-Fi de la cámara aún no está conectada, **el servicio se une a ella por sí mismo al iniciar**
   (véase §7) — o pulse **Conectar Wi-Fi**.
3. **Canal de control: conectado (pipe «…»)** y **Vídeo: en ejecución … fps** confirman el funcionamiento.
4. Seleccione la cámara virtual en OBS/Teams/Chrome (§1) — la imagen está ahí.

---

## 5. La ventana principal

La ventana puede organizarse de tres maneras en **Interfaz**, en el encabezado — **Asistente**, **Cockpit**
y **Studio** (las tres ofrecen las mismas funciones; §25 las repasa). Junto a él, el conmutador de **mundo
de color** alterna entre **Igual que Windows** / **Claro** / **Oscuro** y repinta las barras de título de
Windows junto con la ventana.

El resto de este capítulo describe la disposición **Cockpit**. Su contenido está detrás de cuatro pestañas —
la pestaña **Cámara** contiene los controles de la cámara (estado, vídeo, grabación, seguimiento y cabezal),
la pestaña **Imagen** los ajustes de imagen (§18), la pestaña **Diagnóstico** el estado de la imagen y del
flujo, y la pestaña **Registro** el registro. Los campos del servicio y de la conexión están en un grupo
plegable propio **debajo de las pestañas** (en la disposición **Asistente**, todo salvo los tres botones
grandes está en *Más*).

### La disposición Asistente

**Asistente** pone en primer plano las tres acciones más habituales:

| Botón | Subtítulo |
|---|---|
| **Iniciar grabación** (o **Detener grabación**, mientras está en curso) | *en la tarjeta de la cámara* / *en curso — detener aquí* |
| **Guardar los últimos segundos** | *repetición instantánea de la imagen en directo* |
| **Alinear el cabezal** | *centrar, despertar o ir a un preajuste* |

Por encima de ellos, una línea de estado sigue la cámara — `Comprobando la cámara …`, `La cámara <name> está lista — la imagen funciona a <n> fps.`, `La cámara <name> está conectada — la imagen sigue pendiente.` o
`Camera <name> is not connected — "Connect Wi-Fi" is under "More".` Todo lo demás — cabezal, preajustes,
ruta de imagen, conexión, diagnóstico y el registro — está plegado bajo el desplegable **Más — cabezal,
preajustes, ruta de imagen, conexión, diagnóstico**. **Cockpit** es la disposición que describe el resto de
este capítulo; **Studio** pone el control a la izquierda y una vista previa grande a la derecha.

### Estado

| Fila | Significado |
|---|---|
| **Servicio** | estado del servicio: `Servicio de Windows en ejecución` / `Servicio de Windows detenido` / `iniciando el servicio de Windows …` / `deteniendo el servicio de Windows …` / `sin servicio de Windows (compilación de desarrollo)` |
| **Canal de control** | enlace de esta ventana con el servicio: `conectado (pipe «…»)` o `no conectado — inicie el servicio y luego haga clic en «Conectar»` |
| **Vídeo** | tamaño del anillo, velocidad de fotogramas y fotogramas escritos de la ruta de cámara activa (`Ring 3×720 · @ 30 fps · 1234 frames written`) |
| **Ángulo del cabezal** | última posición leída del cabezal (`roll 0,0° · pitch 0,0° · yaw 0,0°`); antes del primer «Leer ángulos» muestra `(not in status — query with "Read angles")` |
| **Adaptador Wi-Fi** | el adaptador vinculado + `ifIndex` — es lo que distingue dos cámaras; sin una selección `(no se ha seleccionado ningún adaptador Wi-Fi — abrir ajustes)` |
| **Cámara** | cámara emparejada (nombre/número de serie) o `(no emparejado)` |
| **NDI** | estado de la salida NDI: `activo (1 receiver)` / `activo (waiting for receivers)` / `off` / `runtime not found` / `desconocido`. Mientras falta el entorno de ejecución, un botón **Descargar el entorno de ejecución de NDI** junto a la línea abre la página oficial (ndi.video). Detalles: §17. |
| **Hardware** | lo que informa la **propia cámara**: `batería 99 % · SD free 100 GB of 128 GB · can record 1:30 · camera 38 °C`. Solo se muestran los valores informados — si la cámara aún no ha enviado nada, muestra `aún no hay informes de la cámara` en lugar de un 0. La línea se vuelve **naranja** con una batería por debajo del 15 %, una tarjeta casi llena o una temperatura alta del sensor (una grabación es roja, un aviso es naranja — no los confunda). Los mismos valores aparecen en `GET /api/status` mientras el endpoint de control local está activado. Detalles: §20. |
| **Calidad de imagen** | lo que el servicio **calcula realmente**: `off`, o p. ej. `upscale=cuda(lanczos)+hwdec=cuda+sharpen=cas`. Los indicadores residen en el registro del servicio y solo el servicio los conoce — la aplicación solo los refleja aquí. Un servicio demasiado antiguo para conocer el campo informa `desconocido (servicio más antiguo)` en lugar de una línea conjeturada. Detalles: §18. |

### Vídeo

* **Devolver la pantalla** — devuelve la pantalla de la cámara; la vista en directo se pausa.
* **Recuperar el vídeo** — recupera la vista en directo tras liberar la pantalla.
* Nota en la ventana: la pantalla de la cámara y la imagen en directo se excluyen mutuamente en la
  compilación actual de LunaBridge. Si **ambas a la vez** es posible es un **punto de verificación abierto**
  de esta fase del proyecto (la aplicación Android de la cámara puede hacer ambas cosas; para LunaBridge
  aún no se ha medido). Detalles: §9.

### Grabación y seguimiento

| Elemento | Efecto |
|---|---|
| **Iniciar grabación** / **Detener grabación** | grabación **en la cámara** con los ajustes realizados allí — la imagen en directo sigue funcionando. La línea **Grabación:** muestra `inactivo`, `grabando <name>, <n> s` (lámpara roja) y, tras detener, `Grabación guardada: <path>` — esa ruta está **en la cámara**, no en el PC. |
| **Iniciar Deep Tracking** / **Detener Deep Tracking** | como una pulsación en el joystick de la cámara: la cámara busca el sujeto por sí misma y lo sigue. La línea **Deep Tracking:** muestra `off` o `activo <values>`. |

### Vista previa en directo en la aplicación

* **Mostrar vista previa** muestra la imagen de la cámara **dentro de la ventana** (los mismos fotogramas
  que en OBS, pero sin enviar nada al exterior). La vista previa lee la misma memoria de imagen que la
  cámara virtual, por eso el flujo, la vista previa y la grabación se ejecutan al mismo tiempo; el
  rectángulo de seguimiento se dibuja encima en rojo. Sin imagen, muestra `aún no hay memoria de imagen del servicio`.

La grabación, el Deep Tracking y la vista previa en detalle: §10.

### Servicios y conexión (servicio, conexión, calidad de imagen, geometría)

Estos botones y campos están en las disposiciones **Cockpit** y **Studio** en el grupo plegable **Servicios
y conexión — servicio, conexión, calidad de imagen, geometría**, debajo de las pestañas; en la **Asistente**
están en *Más*. La pestaña **Diagnóstico** junto a ellos muestra el estado de la imagen y del flujo.

| Botón/campo | Efecto |
|---|---|
| **IP de la cámara** | predeterminado `192.168.42.1` — cámbielo solo si la cámara responde en otra dirección. |
| **Conectar** | conecta esta ventana con el servicio en ejecución (automático al iniciar). |
| **Conectar Wi-Fi** | devuelve el adaptador de esta cámara a la Wi-Fi de la cámara sin abrir la configuración de Wi-Fi de Windows (usa el perfil de Windows guardado). El servicio ya lo intenta al iniciar — el botón es para un enlace que se ha caído después. |
| **Iniciar servicio** / **Detener servicio** | inicia/detiene el servicio de Windows (iniciarlo puede requerir derechos de administrador). Si ya está en ejecución, no ocurre nada. |
| **Reiniciar vídeo** | primeros auxilios cuando la imagen se congela. |
| **Detener vídeo** | termina la transmisión en directo de forma limpia — la cámara recupera su pantalla. |
| **Calidad de imagen del servicio** | una lista desplegable de perfiles predefinidos (720p como antes, 1080p Lanczos, con/sin nitidez CAS, con/sin GPU, 1440p) más el botón **Aplicar**. La lista se ajusta al estado **real** del servicio: solo cuando la canalización *y* el tamaño de imagen coinciden exactamente con un perfil se preselecciona este; de lo contrario no se selecciona nada y la línea de abajo indica lo que informa el servicio — un perfil preseleccionado erróneamente sería una afirmación sobre un ajuste que no está en ejecución. **Aplicar** solicita derechos de administrador (UAC), reinicia el servicio (la imagen se interrumpe unos segundos) y solo está disponible para la versión **instalada**. Detalles: §18. |

**Una instancia por cámara.** El servicio se ejecuta normalmente en segundo plano de forma automática.

### Cabezal de la cámara

Arrastre un control deslizante y suéltelo — el cabezal se desplaza a esa posición. Los controles deslizantes
mantienen los valores **solicitados**; la fila de ángulos de arriba muestra la posición **real**.

| Elemento | Significado |
|---|---|
| **Paneo** | −180° … +180°. 0° es hacia delante, ±180° hacia atrás. Entre unos −58° y −120° hay un **sector bloqueado** (tope); los valores más allá (hasta −180°, la parte trasera izquierda) son alcanzables haciendo clic directamente. |
| **Inclinación** | −60° … +90°. Por debajo de −60° el cabezal topa con su tope, por eso el control deslizante termina allí. |
| **Objetivo** | **Gran angular** o **Teleobjetivo** — cuál está montado. El teleobjetivo desplaza **toda** la ventana de zoom: 4.5× … 22.5× en lugar de 1× … 15×. El rango del control deslizante y los puntos de paso se ajustan a ello. La lectura permanece en la escala propia del objetivo; el servicio la convierte para la cámara (tele 4.5× / 9× / 13.5× / 18× / 22.5× → 3× / 6× / 9× / 12× / 15×), ya que de lo contrario la cámara no acepta el valor. |
| **Zoom** | 1× … 15× con el gran angular, 4.5× … 22.5× con el teleobjetivo. La cámara tiene puntos de paso fijos (gran angular 1× / 2× / 3× / 6× / 12× / 15×, tele 4.5× / 9× / 13.5× / 18× / 22.5×); entre medias, el rango es **continuo**. El mismo comando que la barra de zoom de la aplicación (cmd 9). El objetivo sube de forma progresiva en lugar de saltar — la línea de abajo muestra el valor **leído de vuelta de la cámara**, leído hasta que se estabiliza. Los valores fuera de la ventana son **ignorados** por la cámara, no limitados — por eso el control deslizante termina allí. |
| **Zoom 1×** (**Zoom 4.5×** con el teleobjetivo) | vuelve al inicio de la ventana de zoom — el valor al que la propia cámara recurre en un cambio de modo. |
| **Leer ángulos** | lee de vuelta la posición actual de la cámara. |
| **Centro (0°/0°/0°)** | se desplaza a la posición central. |
| **Despertar el cabezal** | despierta un cabezal dormido. Un cabezal dormido **ignora los comandos de posición** e informa de valores sin sentido — despierte primero, luego lea. |
| **Mover el cabezal en directo mientras se mantiene el control** | el cabezal sigue mientras arrastra (máx. ~20 comandos/s); sin la marca, solo se mueve al soltar. |

El balanceo (rotación) **no tiene función** en este dispositivo.

### Registro

Cada acción y cada respuesta del servicio, incluida la automatización de Wi-Fi. **Borrar** vacía el panel,
**Desplazamiento automático** mantiene visible la línea más reciente.

### Versión, actualización, registros, desinstalación, ayuda

| Elemento | Efecto |
|---|---|
| **Versión** | compilación instalada (del archivo `VERSION` junto al EXE). |
| **Buscar actualizaciones al iniciar** / **Comprobar ahora** | busca la compilación más reciente en GitHub y la instala si se solicita (§12). |
| **Ayuda** | abre la guía rápida dentro de la aplicación: seis pasos hasta la imagen, ayuda con el Wi-Fi, solución de problemas — además de botones para este manual en PDF y para la carpeta en la que reside. Funciona sin internet, es decir, también en la WLAN de la cámara. |
| **Exportar registros (ZIP)…** | recopila el registro de la interfaz, la configuración, el estado de la cámara, los datos del adaptador y de la red y los registros del servicio en **un único archivo ZIP** — ese es el adjunto para una solicitud de soporte. |
| **Desinstalar…** | quita el servicio y la cámara virtual; la configuración en `C:\ProgramData\LunaBridge` se conserva. |

---

## 6. Una segunda cámara (adaptador propio, servicio propio)

Cada Luna Ultra recibe **su propio adaptador Wi-Fi** y **su propio servicio**; ambas cámaras son
`192.168.42.1`, solo el adaptador (`ifIndex`) las distingue.

1. Empareje la segunda cámara con el **segundo** adaptador (configuración, §4.1/§4.2).
2. Ejecute **`Zweite-Kamera.cmd`** del ZIP **como administrador**.
   Solo pregunta por el **índice del adaptador** (predeterminado `46` = `WLAN 4`) y por el **SSID de la segunda
   cámara** (Enter = derivar de los perfiles de Windows guardados). Esto crea el servicio
   **`LunaBridge 2`** con la cámara virtual `LunaBridge 2 Virtual Camera`.
3. En el cliente, cambie de cámara en la parte superior (**Gestionar cámara:**) — la fila **Adaptador Wi-Fi**
   muestra qué cámara está en qué adaptador.

> Dos cámaras en **un** adaptador no funcionan: Windows solo puede estar en una red por adaptador.
> El enlace se cae entonces o el emparejamiento no llega a ninguna parte.

Desde el repositorio (desarrollo) esto es
[`scripts/install-lunabridge2.ps1`](../scripts/install-lunabridge2.ps1) con `-IfIndex` y `-WlanSsid`.

---

## 7. Automatización de Wi-Fi y enlaces caídos

El servicio es el dueño del enlace con la cámara — también a través de reinicios del PC.

**Al iniciar el servicio:**

1. La Wi-Fi de la cámara **ya está conectada** → nada que hacer, el registro lo indica
   («… ist auf 'WLAN 3' bereits verbunden.»).
2. **No** está conectada y se conoce el SSID (`--wlan-ssid`, establecido por el instalador a partir del
   emparejamiento) → se une al **perfil de Windows guardado** y el servicio espera al enlace
   (de forma predeterminada hasta 20 s, `--wlan-timeout-ms`).
3. **No** hay ningún SSID configurado → el servicio lo deriva de los perfiles de Windows guardados. Si hay
   **dos** redes de cámara guardadas, **no adivina** — el registro enumera ambas e indica el cambio:

   ```
   [wlan ] mehrere Kamera-WLANs gespeichert (Luna Ultra XXXXXX.OSC, Luna Ultra 9SVKRS.OSC) -
           nicht eindeutig, bitte dem Dienst die SSID mitgeben: --wlan-ssid "<ssid>".
   ```

**Mientras está en ejecución — la automatización se repite:**

La conexión al iniciar es solo el primer intento. **Mientras no llega ninguna imagen**, el servicio lo vuelve
a intentar **una vez por minuto** (`--wlan-retry-sec`, predeterminado `60`; `--no-wlan-retry` lo desactiva) —
así puede encender la cámara más tarde sin pulsar nada. Mientras la imagen está en funcionamiento, el servicio
no pregunta nada ni escribe nada.

```
[wlan ] Wiederholung: alle 60 s, solange kein Bild ankommt
[wlan ] WARNUNG: 'Luna Ultra 9SVKRS.OSC' nach 20 s nicht verbunden (Adapter 'WLAN 4'). Hinweis: …
[wlan ] Wiederholung #2: 'Luna Ultra 9SVKRS.OSC' nach 20 s nicht verbunden (Adapter 'WLAN 4')
[wlan ] Wiederholung #3: kein gespeichertes Windows-Profil 'Luna Ultra 9SVKRS.OSC' (Adapter 'WLAN 4')
[wlan ] 'Luna Ultra 9SVKRS.OSC' auf 'WLAN 4' verbunden (1.2 s, Profil 'Luna Ultra 9SVKRS.OSC').
```

Solo el **primer** fallo de una ejecución lleva la indicación completa; las repeticiones solo nombran el
motivo (este manual no se repite cada minuto). En cuanto funciona, la línea de conexión aparece en el
registro — la imagen ya puede llegar.

**Si el enlace se cae más tarde**, el botón **Conectar Wi-Fi** de la ventana principal lo reconecta — sin la
configuración de Wi-Fi de Windows. La red debe haberse **conectado manualmente una vez**: Windows guarda el
perfil en el primer emparejamiento, y el servicio solo puede unirse a esos perfiles.

**Mensajes en el registro** (los importantes — exactamente como se muestran en la ventana):

| Mensaje | Significado / qué hacer |
|---|---|
| `WLAN: verbinde '<ssid>' ueber <Adresse> …` | conexión en curso. |
| `WLAN: '<ssid>' war auf <Adresse> bereits verbunden.` | todo correcto, no se requiere ninguna acción. |
| `WLAN: '<ssid>' verbunden auf <Adresse> (x,x s).` | conexión correcta. |
| `WLAN nicht verbunden: kein gespeichertes Windows-Profil '<ssid>'. Vorhanden: … — die Kamera einmal manuell verbinden.` | la cámara nunca se conectó manualmente en este adaptador (o el SSID está mal escrito). Las redes enumeradas deben pertenecer a la cámara — de lo contrario se ha seleccionado la tarjeta Wi-Fi equivocada. |
| `WLAN nicht verbunden: kein WLAN-Adapter gefunden (Schnittstellen: …).` | falta el adaptador, está desactivado o está enchufado a otro PC. |
| `WLAN '<ssid>' nach x s nicht verbunden — ist die Kamera eingeschaltet und in Reichweite?` | la cámara está apagada, fuera de alcance o su punto de acceso aún no está activo. |
| `WLAN: keine Kamera-SSID eingestellt — bitte in den Einstellungen hinterlegen.` | empareje (§4.2) o introduzca el SSID. |
| `WLAN-Verbindung fehlgeschlagen: <Grund>` | Windows rechazó la conexión (p. ej. perfil dañado) — conéctese a la red manualmente una vez y vuelva a intentarlo. |

El **servicio** informa de la misma automatización en su propio registro (`C:\ProgramData\LunaBridge\logs`,
con el prefijo `[wlan ]`). Dos de esas líneas son importantes para la configuración, porque ocurren al iniciar
y **no** aparecen en la ventana:

```
[wlan ] kein gespeichertes Kamera-WLAN-Profil gefunden - die Kamera einmal in den
        Windows-WLAN-Einstellungen verbinden, danach laeuft es hier automatisch.
[wlan ] mehrere Kamera-WLANs gespeichert (Luna Ultra XXXXXX.OSC, Luna Ultra 9SVKRS.OSC) -
        nicht eindeutig, bitte dem Dienst die SSID mitgeben: --wlan-ssid "<ssid>".
```

Otras líneas del servicio: `[wlan ] verbinde '<ssid>' auf '<adapter>' …`,
`[wlan ] WARNUNG: kein Adapter mit ifIndex <n> - WLAN-Verbindung uebersprungen.`,
`[wlan ] automatische WLAN-Verbindung aus (--no-wlan)`.

La automatización **no sustituye a la configuración de Windows**: usa los perfiles existentes, pero no crea
ninguno. Tras el primer emparejamiento ya no necesita la lista de Wi-Fi de Windows.
Desactívela con `--no-wlan`.

---

## 8. Ejecución sin la interfaz (el servicio a mano)

El servicio es una aplicación normal de Windows y puede iniciarse directamente:

```powershell
& "C:\ProgramData\LunaBridge\app\lunabridge-service.exe" `
    --service --ip 192.168.42.1 --if-guid "e076d542-5cb9-4781-b498-a8702205fd78" --if-index 19 `
    --wlan-ssid "Luna Ultra 9SVKRS.OSC" `
    --ffmpeg "C:\ProgramData\LunaBridge\bin\ffmpeg.exe" `
    --vcam-name "LunaBridge (Windows virtuelle Kamera)" `
    --vcam-lifetime session --vcam-access all `
    --log "C:\ProgramData\LunaBridge\logs\service.log"
```

Los principales conmutadores:

| Conmutador | Significado |
|---|---|
| `--ip` | dirección de la cámara, predeterminado `192.168.42.1` |
| `--if-index` | **adaptador Wi-Fi para esta cámara** — sin él, no se pueden distinguir dos cámaras. Solo como alternativa: el número puede cambiar tras un reinicio |
| `--if-guid` | **vinculación estable al adaptador** — GUID de interfaz del mismo adaptador (`Get-NetAdapter \| fl InterfaceGuid`). Prevalece sobre `--if-index`; si falta el adaptador, se aplica el índice |
| `--wlan-ssid` / `--wlan-profile` | conectar a la red de la cámara (perfil) al iniciar |
| `--wlan-timeout-ms` (predeterminado 20000) / `--no-wlan` | tiempo de espera de la conexión / desactivar la automatización |
| `--wlan-retry-sec` (predeterminado 60) / `--no-wlan-retry` | repetir la conexión mientras está en ejecución / sin repetición |
| `--ffmpeg` | ruta a `ffmpeg.exe` (H.265) |
| `--vcam-name`, `--vcam-clsid`, `--vcam-lifetime session|system`, `--vcam-access user|all` | cámara virtual |
| `--no-vcam` | solo flujo/decodificación, sin cámara virtual (diagnóstico) |
| `--log <file>` | archivo de registro |
| `--no-rewake` | desactivar la automatización de redescpertar el cabezal (§11) |
| `--no-stall` / `--no-stall-wake` | desactivar el vigilante de bloqueos / sin la escalera de despertares (§9) |
| `--stall-rebuild <n>` | tras n intentos fallidos, reconstruir la sesión TCP (predeterminado 6 ≈ 30 s, `0` = desactivado) |
| `--seconds <n>` | salir tras n segundos (0 = seguir en ejecución) — para pruebas |

Sin `--service`, el mismo EXE se ejecuta como proceso de consola y sigue siendo controlable desde la interfaz.

---

## 9. Pantalla e imagen en directo

* **Devolver la pantalla** devuelve la pantalla a la cámara; **Recuperar el vídeo** recupera la imagen en directo.
* Al iniciar el vídeo en directo, el servicio envía el comando **118 `{1:5}`** (desplegar el cabezal) y **nunca**
  118 `{1:1}` (el «plegado para el álbum» de la aplicación).
* **Si el cabezal se aparca de todos modos** (reposo, imagen plana o gris), el servicio lo detecta por sí mismo a partir de los
  fotogramas decodificados (`ParkedFrameDetector`) y vuelve a despertar el cabezal — como máximo un intento cada 15 s.
  Se desactiva con `--no-rewake`.
* **Si la imagen se detiene mientras el canal de control sigue respondiendo** (el contador `frames=` de
  `service.log` deja de crecer, `connected=True` y la cámara confirma cada comando), la ruta en directo
  se bloquea **dentro de la cámara** — no es el ring, ni la cámara virtual, ni el Wi-Fi. El servicio
  escala por sí mismo, un paso cada 5 s: `cmd 1`, a partir del tercer intento también la escalera de reactivación
  (226/248/118) y, desde `--stall-rebuild` (predeterminado: el sexto intento, es decir, tras unos 30 s),
  **se cierra y reconstruye la sesión TCP**. Solo una sesión nueva reconstruye la ruta en directo de la cámara
  (medido el 01/12/2026: una parada de seis minutos terminó en cuanto se activó una sesión nueva). Cada paso se
  registra como una línea `[stall]` (§14); se desactiva con `--no-stall` / `--no-stall-wake` /
  `--stall-rebuild 0`.
* Además, la cámara se aparca por su propio temporizador de **Auto Power Off** cuando no hay ninguna sesión en curso —
  ajústelo a *Nunca* en el dispositivo si el cabezal debe permanecer desplegado.
* **Punto por comprobar:** si la pantalla de la cámara y la imagen en directo son posibles **al mismo tiempo**.
  Está establecido que la aplicación Android de la cámara puede hacer ambas cosas a la vez; para LunaBridge esto no se ha
  medido. La nota del cliente lo formula como una **propiedad del dispositivo** («La pantalla de la cámara
  y el vídeo en directo se excluyen mutuamente en el dispositivo — así está construida la cámara, y la
  aplicación oficial se comporta igual».) — hasta ahora solo está respaldado el hallazgo sobre **LunaBridge**;
  la afirmación sobre el dispositivo en sí sigue abierta hasta que se mida.

---

## 10. Grabación, Deep Tracking y vista previa en directo

Estos tres controles gobiernan la **cámara**, no el PC. Pasan por el servicio (§5, «canal de
control») — la aplicación propia de la cámara **no** es necesaria. Con dos cámaras, se aplican siempre a la
seleccionada arriba: seleccione la cámara, pulse **Conectar** y luego use los botones.

### Grabación

| Elemento | Efecto |
|---|---|
| **Iniciar grabación** | inicia la grabación **en la cámara**; la imagen en directo sigue funcionando |
| **Detener grabación** | la finaliza e informa del nombre del archivo; el archivo permanece en la cámara |
| **Grabación:** | línea de estado con una lámpara: `inactivo` (lámpara gris), `grabando <name>, <n> s` (lámpara **roja**), tras la detención `Grabación guardada: <path>` (lámpara gris) |

* **La grabación se ejecuta en la cámara, con los ajustes hechos allí** (resolución, frecuencia de
  fotogramas, formato). LunaBridge solo envía «iniciar»/«detener» — **no** hay ajustes de grabación en la aplicación.
  Si quiere 4K u otra frecuencia de fotogramas, configúrelo en la cámara.
* **La imagen en directo y la grabación no se excluyen mutuamente** (medido el 04/12/2026: ~30 fps sin
  cambios durante la grabación, la sesión se mantiene). La imagen que va a OBS sigue funcionando.
* **El archivo está en la tarjeta de memoria de la cámara, no en el PC.** La ruta mostrada es
  `/DCIM/Camera01/VID_<date>_<time>_<no>.mp4` — deliberadamente no existe en el sistema de
  archivos de Windows. Para obtenerlo: conecte la cámara por USB o use la aplicación propia de la cámara.
* **El nombre del archivo llega como un mensaje aparte**, unos tres segundos **después** del comando de detención —
  no como su respuesta. Una línea brevemente vacía no es un error.
* Si no hay ninguna grabación en curso, la detención informa `La grabación no está en curso (…)`; el comando entonces no
  hace nada.

### Deep Tracking

| Elemento | Efecto |
|---|---|
| **Iniciar Deep Tracking** | como **una pulsación en el joystick de la cámara**: la cámara busca el sujeto por sí misma y lo sigue |
| **Detener Deep Tracking** | detiene el seguimiento |
| **Deep Tracking:** | `off` o `activo <values>` con los valores informados por la cámara (`x=0.43 y=0.32 w=0.11 h=0.25`, todos 0…1, relativos a la imagen) |

* **Detección, no selección manual.** La cámara encuentra el sujeto mediante detección de objetos/rostros.
  Dibujar un recuadro a mano (elegir un objetivo) es otra cosa y no se usa aquí.
* **Tras la detención, la cámara sigue detectando** e informa de un recuadro — pero **ya no sigue al
  sujeto**. La línea de estado vuelve a `off`. Interpretar «llega un recuadro» como «el seguimiento está activo»
  malinterpreta un seguimiento detenido.
* Justo después de conectar, el inicio puede llegar **demasiado pronto**; la cámara lo rechaza con un motivo
  (`El seguimiento no responde (…)`). Basta con volver a pulsar.
* El recuadro rastreado se dibuja como un **marco rojo** en la vista previa en directo (más abajo) — solo mientras el seguimiento
  está activo.

### Vista previa en directo en la aplicación

* **Mostrar vista previa** muestra la imagen de la cámara **dentro de la ventana** (unos 230 px de alto) — para comprobar
  el encuadre, el enfoque y el seguimiento sin cambiar a OBS.
* La vista previa lee **la misma memoria de imagen que llena la cámara virtual**; no hace **una segunda
  solicitud de vídeo** a la cámara (la cámara descartaría una segunda solicitud). Por eso el stream, la vista previa
  y la grabación funcionan al mismo tiempo.
* Si dice `aún no hay memoria de imagen del servicio`, aún no se ha generado ninguna imagen — la vista previa y
  el stream llegan juntos. La imagen solo se muestra, **no** se guarda ni se envía a ningún sitio; lo que
  reciben OBS/Teams es la misma secuencia de fotogramas.
* Las líneas del registro del servicio permanecen **en alemán** incluso en la aplicación en inglés (`service.log`), p. ej.
  `Aufnahme gestoppt. gespeichert: …`.

---

## 11. Convivencia con el cabezal

* Cabezal dormido: pulse primero **Despertar el cabezal** y luego **Leer ángulos** — el **valor leído
  de vuelta** es la prueba, no la respuesta al comando.
* Tras un periodo de inactividad más largo, la cámara se aparca sola; el servicio la despierta con la siguiente imagen (§9).
* Las posiciones se dan en grados; son alcanzables: paneo −180…+180° (sector bloqueado −58…−120°),
  inclinación −60…+90°, rotación sin función.

---

## 12. Actualización

* **Automática:** «Buscar actualizaciones al iniciar» (predeterminado) consulta la página de versiones de GitHub. Si
  existe una compilación más reciente, se descarga, se verifica su **suma de comprobación SHA256**, se desempaqueta el
  archivo y se inicia el instalador con UAC. LunaBridge se detiene antes y se reinicia después. La configuración en
  `C:\ProgramData\LunaBridge` se conserva.
* **Manual:** descargue el nuevo ZIP, descomprímalo y ejecute `Install.cmd` — el instalador reconoce la
  instalación existente y conserva la vinculación del adaptador (`--if-guid`, además de `--if-index` como alternativa) y el
  destino Wi-Fi (`--wlan-ssid`). Si la instalación existente solo conoce `--if-index`, el instalador
  deriva de él el GUID mientras el adaptador sigue respondiendo con ese número.
  Los archivos idénticos byte a byte no se tocan, y por eso actualizar sobre una instalación en ejecución funciona.
* **Suma de comprobación incorrecta** → **no** se instala nada (protección contra descargas dañadas). Descargue
  de nuevo el ZIP desde la página de versiones.

---

## 13. Desinstalación

* **Desinstalar…** en el cliente (elimina el servicio y la cámara virtual) **o**
* **`Uninstall.cmd`** desde el ZIP descomprimido **como administrador** **o**
* **Aplicaciones y características** → *LunaBridge*.

La configuración, los registros y el emparejamiento de cámara almacenado están en `C:\ProgramData\LunaBridge` y se conservan a
propósito — para una eliminación completa, borre esa carpeta manualmente.

---

## 14. Registros, diagnóstico, soporte

**`Diagnose.cmd`** (en el ZIP) recopila un informe de estado del PC (compilación de Windows, servicios,
adaptadores, cámara virtual) y lo escribe junto al script. **Exportar registros (ZIP)…** en el cliente
recopila además el registro de la interfaz, la configuración, el estado de la cámara y los registros del servicio.

Para una solicitud de soporte, adjunte **un** ZIP de exportación e indique:

1. qué paso falla (instalación / emparejamiento / Wi-Fi / imagen / cámara virtual),
2. qué compilación de cámara (número de serie) y qué adaptador (la fila `Wi-Fi adapter`),
3. el mensaje de registro **literal** — para problemas de Wi-Fi, la línea del §7 (el servicio registra en alemán).

---

## 15. Solución de problemas

| Síntoma | Causa probable | Solución |
|---|---|---|
| `Control channel: not connected` | el servicio no está en ejecución | **Iniciar servicio** (administrador), luego **Conectar**. |
| Sin imagen en OBS/Teams | dispositivo equivocado seleccionado o servicio detenido | compruebe la lista de dispositivos (§1), **Reiniciar vídeo**. |
| La imagen permanece negra, cabezal plegado | cámara en reposo | **Despertar el cabezal**, ajuste `Auto Power Off` a *Nunca*. |
| El emparejamiento no encuentra nada | cámara apagada / BLE ocupado / nombre incorrecto | encienda la cámara, borre el nombre BLE, **Iniciar emparejamiento** de nuevo. |
| El emparejamiento funciona pero no hay imagen | red de la cámara no conectada | pulse **Conectar Wi-Fi**, compruebe las líneas de registro del §7. |
| El Wi-Fi se cae tras el reposo | ahorro de energía del adaptador | Administrador de dispositivos → **Administración de energía**: desmarque «Permitir que el equipo apague este dispositivo». |
| Internet perdido mientras la cámara funciona | cámara en el único adaptador Wi-Fi | use un **segundo adaptador** (§2). |
| La segunda cámara no entrega imagen | el mismo adaptador, el mismo ring | adaptador propio + servicio propio (§6). |
| Falta la cámara virtual tras una actualización | filtro no registrado | ejecute `Install.cmd` de nuevo (administrador). |
| Imagen sesgada, duplicada varias veces, gris (OBS/Teams/Zoom) | el stream de la cámara y el ring tenían tamaños distintos — el filtro está hecho para 1280×720 fijos | **Instale la actualización** (§12): desde 1.1.7 el servicio escala el stream al tamaño del ring (estirado hasta 1.1.8 — véase la fila siguiente). Si el ring sigue sin coincidir, el filtro muestra **negro** en lugar de una imagen desplazada y `service.log` indica ambos tamaños ("WARNUNG: Ring liefert …") — exporte los registros (§14). |
| La imagen se detiene, el canal de control responde, `frames=` en `service.log` deja de crecer | la cámara no entrega vídeo en esta sesión — su ruta en directo está bloqueada (no es un problema de Wi-Fi, ring o filtro) | Desde **1.1.8** el servicio espera unos 30 s y reconstruye la sesión TCP por sí mismo (§9); antes de eso, **Reiniciar vídeo** o reiniciar el servicio. Rastro: líneas `[stall]` en el registro (§14). |
| Imagen estirada lateralmente o comprimida verticalmente (relación de aspecto incorrecta en OBS/Teams/Zoom) | la cámara no emite en 16:9 (p. ej. 4:3 o vertical), mientras el ring y el filtro están fijos en 1280×720. Hasta **1.1.8** ffmpeg **estiraba** el stream hasta 1280×720 | **Instale 1.1.10** (§12): el servicio escala conservando la relación de aspecto y rellena el resto con **barras negras** — la imagen entonces es correcta, con negro a los lados (o arriba/abajo). Rastro: `[stat ] Hinweis: Kamera streamt WxH …` en `service.log` (§14). |
| Nada está claro | — | **Exportar registros (ZIP)…** y el §14. |

---

## 16. Archivos del paquete

| Archivo | Finalidad |
|---|---|
| `Install.cmd` / `Uninstall.cmd` | instalar / desinstalar (administrador) |
| `Install-LunaBridge.ps1` | el instalador que llama `Install.cmd` |
| `Zweite-Kamera.cmd` | crea el segundo servicio para la segunda cámara |
| `install-lunabridge2.ps1` | el script que hay detrás (`-IfIndex`, `-WlanSsid`) |
| `Diagnose.cmd` | informe de estado del PC |
| `Set-LunaBridgeQuality.ps1` | cambia la calidad de imagen de un servicio (indicadores + reinicio); también lo que llama el botón **Aplicar** de la aplicación (§18) |
| `VERSION` | versión del paquete (el cliente también la muestra) |
| `Bedienungsanleitung.pdf` / `User-Manual.pdf` | este manual en PDF |
| `README-INSTALL.md` / `.en.md` | guía breve de instalación |
| `THIRD-PARTY.md` / `.en.md` | licencias de los componentes de terceros incluidos |
| `payload\` | programas, ffmpeg, cámara virtual; `payload\client\help\` contiene los PDF que abre el botón Ayuda |
| `payload\checksums.sha256` | sumas de comprobación de todos los archivos del paquete (el instalador verifica con ellas) |

## 17. Salida NDI (OBS, vMix, DistroAV)

Cada servicio anuncia además su imagen en la red como una **fuente NDI** — sin
software adicional, sin un segundo stream desde la cámara. La fuente se llama

    MACHINENAME (LunaBridge)        cámara 1
    MACHINENAME (LunaBridge 2)      cámara 2

El nombre antes de los paréntesis es el nombre de la máquina Windows; proviene del entorno de ejecución NDI, no de
LunaBridge. Esa cadena exacta es la que elige en OBS (DistroAV/NDI) o vMix.

**Coste:** ninguno, siempre que nadie esté viendo. Sin ningún receptor conectado, el servicio no copia ningún fotograma en
absoluto y no envía nada; solo cuando un receptor se conecta se lee el ring. Observe la línea **NDI:** de
la ventana principal:

| Indicación | Significado |
|---|---|
| `activo (1 receiver)` | hay un receptor conectado, los fotogramas fluyen |
| `activo (waiting for receivers)` | la fuente está anunciada, nadie está viendo |
| `off` | salida NDI desactivada (`--no-ndi`) |
| `runtime not found` | falta el entorno de ejecución NDI en este PC (gratuito en ndi.video) |
| `desconocido` | el servicio es anterior a esta función |

**Requisito:** el entorno de ejecución NDI gratuito (NDI 5 o 6, «NDI Runtime» de ndi.video) en la máquina que
ejecuta el servicio. Sin él, LunaBridge sigue funcionando igual — solo la línea NDI informa
`runtime not found`. Mientras sea así, la ventana principal muestra un botón **Descargar el entorno de ejecución de NDI**
junto a la línea NDI; abre la página oficial de descarga (ndi.video). Las NDI Tools incluyen el entorno de ejecución
y son gratuitas. Los receptores NDI deben buscar en la LAN/WLAN normal — no dentro de la subred
AP aislada de la propia cámara `192.168.42.0/24`.

**Desactivar o renombrar** — como el nombre de la cámara virtual, un ajuste de la instalación:

```powershell
.\install-lunabridge.ps1 -NoNdi                    # sin fuente NDI
.\install-lunabridge.ps1 -NdiName "Luna Studio"    # nombre de fuente distinto
```

Sin argumentos, NDI está **activado** y lleva el nombre de la cámara virtual (`--vcam-name`), es decir,
`LunaBridge` o `LunaBridge 2`. El ajuste reside en el registro del servicio; cambiarlo después
significa ejecutar de nuevo el script de instalación como administrador.

**Dos cámaras, dos fuentes:** la cámara 1 y la cámara 2 se ejecutan como servicios separados con rings
separados (`LunaBridgeFrames`, `LunaBridgeFrames2`) — por eso en OBS aparecen dos dispositivos NDI independientes,
cada uno de los cuales se puede capturar por separado.

## 18. Calidad de imagen (escalado, GPU, nitidez)

La cámara envía **720p por Wi-Fi**. El servicio decodifica HEVC y coloca fotogramas NV12 en el
ring compartido del que leen la cámara virtual, la vista previa y NDI. *Cómo* lo hace es un
ajuste del servicio: el valor predeterminado es exactamente el comportamiento que tenía, y a petición escala con Lanczos,
decodifica en la GPU y aplica nitidez de forma adaptable al contraste.

| Opción | Valores | Predeterminado |
|---|---|---|
| `--upscale` | `off`, `cpu`, `cuda`, `vulkan` | `off` (= comportamiento anterior) |
| `--upscale-algo` | `lanczos`, `ewa_lanczos`, `bicubic`, `bilinear`, `spline`, `nearest` | `lanczos` |
| `--hwdec` | `off`, `cuda` | `off` |
| `--sharpen` / `--sharpen-strength` | `off`, `cas`, `unsharp` / `0.1 … 2.0` | `off` / `0.5` |
| `--denoise` | `off`, `hqdn3d` | `off` |
| `--flip` | `on`, `off` | `off` |
| `--mirror` | `on`, `off` | `off` |
| `--width` / `--height` | tamaño anunciado (ring, cámara virtual, NDI) | `1280` / `720` |

**Montaje cenital y reflejo (`--flip`, `--mirror`).** `--flip on` gira la imagen 180° — para
cámaras colgadas boca abajo de una pértiga o un brazo. Es una rotación real, no un reflejo de eje:
el servicio calcula `hflip,vflip`. `--mirror on` refleja horizontalmente (`hflip`), para teleprónter y
montajes con espejo. Ambos actúan **antes** del ring compartido, así se calculan una vez y quedan correctos para
la cámara virtual, NDI y la vista previa a la vez — no tres veces.

En la aplicación, los dos conmutadores están en **Servicios y conexión → Geometría de la imagen** («Girar 180° (montaje cenital o en pértiga)» y
«Reflejar horizontalmente»), con el botón **Aplicar geometría** justo debajo. Al igual que el escalado y
la nitidez, pertenecen al registro del servicio, pero tienen su propio botón: **Aplicar
geometría** escribe **solo** `--flip`/`--mirror` y reinicia el servicio (UAC) — el tamaño, el escalado y
la nitidez permanecen como están, porque el script transfiere los conmutadores que no se indican desde el
registro existente. El botón **Aplicar** del bloque de calidad de arriba escribe la geometría junto
con el perfil seleccionado. Ambos botones reinician el servicio y requieren derechos de administrador. Mientras
la geometría del servicio en ejecución sea desconocida, los conmutadores permanecen bloqueados — es mejor dejarlos en paz
que cancelar sin querer una rotación existente.

**El paneo y la inclinación siguen la rotación.** Con una imagen girada, la aplicación invierte la dirección de los controles deslizantes y de los
preajustes automáticamente, de modo que «izquierda» va realmente a la izquierda. Con una imagen reflejada se
invierte el eje horizontal; con 180°, ambos ejes. Esto abarca los controles deslizantes, las teclas de flecha y los preajustes — un
preajuste guardado conduce siempre al mismo punto de la imagen, sea cual sea la geometría en ejecución.

**Nota práctica sobre `--hwdec cuda`:** con la decodificación por hardware, los fotogramas decodificados se copian de nuevo desde
la VRAM a la RAM del sistema (`hwdownload`) antes de llegar al ring compartido `LunaBridgeFrames` y a NDI. En una
iGPU débil, dos cámaras con `--hwdec` hacen que esta recopia se ejecute dos veces por el mismo bus PCIe — para
720p30, la decodificación puramente por CPU (`off`) puede dar una carga de bus menor y velocidades de fotogramas más estables que `--hwdec`.

**Cambiarlo en la aplicación:** *Servicios y conexión → Calidad de imagen del servicio* → elija un perfil → **Aplicar**.
La lista se ajusta al estado **real** (véase §5): si la canalización *y* el tamaño no coinciden con ningún perfil, no se
preselecciona nada y la línea de abajo dice lo que el servicio informa realmente. **Aplicar** requiere derechos de
administrador (UAC) y reinicia el servicio — la imagen se cae unos segundos. **Después, la vista previa,
la cámara virtual y NDI adoptan por sí mismos el nuevo tamaño de imagen** — la aplicación no necesita
reiniciarse; la vista previa se reconstruye al nuevo tamaño. La entrada de la cámara en
Teams/OBS se mantiene; la cámara virtual **no** se recrea, porque recrearla dejaría
entradas duplicadas.

**Cambiarlo en un terminal** (el mismo script que llama el botón):

```powershell
# 1080p, Lanczos, decodificación por GPU
.\Set-LunaBridgeQuality.ps1 -Upscale cuda -Hwdec cuda -Width 1920 -Height 1080

# 1080p, Lanczos por CPU + nitidez CAS
.\Set-LunaBridgeQuality.ps1 -Upscale cpu -UpscaleAlgo lanczos -Sharpen cas -SharpenStrength 0.5

# consultar, no cambiar nada
.\Set-LunaBridgeQuality.ps1 -DryRun

# volver al valor predeterminado (720p, sin filtros)
.\Set-LunaBridgeQuality.ps1 -ResetQuality

# sin reinicio (los nuevos indicadores se aplican en el siguiente inicio del servicio)
.\Set-LunaBridgeQuality.ps1 -Upscale cuda -NoRestart
```

El script necesita **derechos de administrador** (escribe en el registro del servicio). Solo cambia
los indicadores de calidad; el nombre de la cámara, el adaptador Wi-Fi, el nombre NDI y todo lo demás del registro permanecen
como estaban. Registra en `C:\ProgramData\LunaBridge\quality.log`.

**En el momento de la instalación o actualización**, `Install-LunaBridge.ps1` acepta los mismos ajustes (`-Upscale`,
`-UpscaleAlgo`, `-Hwdec`, `-Sharpen`, `-SharpenStrength`, `-Denoise`, `-Width`, `-Height`). Una
actualización **sin** esos indicadores conserva lo que el servicio ya tenía — el ajuste sobrevive a las actualizaciones
y la desinstalación lo elimina junto con el servicio.

**Dos notas honestas.** El escalado no inventa detalle: la fuente sigue siendo 720p, y la ganancia es *un* buen
paso de escalado con Lanczos en lugar de un segundo paso barato dentro de Teams u OBS, más la nitidez CAS
contra la blandura que deja la compresión Wi-Fi. 1440p/2160p hacen la imagen más grande, no
mejor. Y los indicadores **deben** coincidir con el tamaño de imagen del ring — por eso la cámara virtual lee
el tamaño de la cabecera del ring y anuncia exactamente lo que produce el servicio; un tamaño cambiado
a mano sin reiniciar el servicio no da ninguna imagen.

**Dos cámaras:** el ajuste pertenece a *un* servicio cada una. Para la cámara 2, elija el servicio `LunaBridge2`
(`-ServiceName LunaBridge2`), o cambie de cámara en la lista de cámaras de la aplicación — la lista
muestra entonces los valores de esa cámara.

---

## 19. Preajustes, Stream Deck/Companion y tally

### Preajustes (posiciones de cámara fijas)

Seis ranuras por cámara. Cada ranura es un botón en la barra situada sobre los ejes: **el clic izquierdo recupera**,
**el clic derecho** abre el menú (recuperar, guardar/sobrescribir, cambiar nombre, borrar). El botón **Guardar posición**
guarda la posición actual en una ranura elegida.

Un preajuste recuerda **paneo, inclinación, paso de zoom y objetivo** (gran angular o tele). El objetivo se acciona primero,
porque el teleobjetivo desplaza toda la ventana de zoom — un «6×» del gran angular es un
tamaño de imagen distinto después. El paso de zoom solo se aplica si encaja en el rango del objetivo anunciado;
de lo contrario, el zoom permanece como está y el movimiento sigue siendo correcto.

**Lo que se guarda es una medición.** Al guardar, la aplicación lee el ángulo de vuelta desde la cámara
en lugar de tomar la posición del control deslizante: el control deslizante es el último *comando*, y un cabezal dormido nunca
lo ejecutó. Tras un movimiento manual en el gimbal, ningún preajuste coincide ya con el ángulo real —
el resaltado de la ranura desaparece entonces por sí solo en lugar de seguir encendido.

Los preajustes pertenecen **a la cámara**, no a la lista: se almacenan bajo el nombre del pipe del servicio.
Por eso dos cámaras tienen conjuntos separados, y cambiar el nombre de una cámara en la interfaz no los pierde.
Residen en `settings.json` junto a los demás ajustes.

| Tecla | Efecto |
|---|---|
| `Ctrl+1` … `Ctrl+6` | recuperar el preajuste 1–6 (también el teclado numérico) |
| `Ctrl+R` | iniciar/detener la grabación |

Los atajos funcionan mientras la ventana principal tenga el foco — sea cual sea el campo seleccionado.

### Endpoint de control local (Stream Deck, Companion)

Un pequeño servicio HTTP en **`127.0.0.1`**, **desactivado** por omisión. Actívelo en la **Configuración**
(«Endpoint de control local», puerto predeterminado **17823**). Solo escucha en el loopback, por lo que no
es accesible desde fuera; un programa que abre un puerto lo hace solo a petición explícita.

| Llamada | Efecto |
|---|---|
| `POST /api/preset/1` … `/api/preset/6` | recuperar preajuste |
| `POST /api/recording/start` | iniciar grabación |
| `POST /api/recording/stop` | detener grabación |
| `POST /api/recording/toggle` | activar o desactivar la grabación |
| `POST /api/tracking/toggle` | activar o desactivar el Deep Tracking |
| `POST /api/patrol/start` | iniciar el recorrido (puntos finales y velocidad desde la configuración) |
| `POST /api/patrol/stop` | terminar el recorrido (no pausar — un mando a distancia no tiene botón de reanudar) |
| `POST /api/patrol/toggle` | activar o desactivar el recorrido |
| `POST /api/replay/save` | guardar el búfer de repetición instantánea |
| `GET /api/status` | estado como JSON |

Las respuestas son JSON — los errores también, para que `curl | jq` no se atragante con una página HTML. Una ruta desconocida da
`404`, un verbo incorrecto `405` (un `GET /api/recording/start` no conmuta nada) y un preajuste fuera de 1–6,
`400`. El estado proviene del mismo sondeo que muestra la ventana; los comandos lo actualizan de inmediato, por lo que una
consulta justo después de un `POST` no informa del estado anterior. Los campos que el servicio no
conoce se **omiten** del JSON en lugar de informar `0` — «desconocido» y «0 %» son afirmaciones
distintas.

```powershell
# consultar
curl.exe -s http://127.0.0.1:17823/api/status | jq

# recuperar el preajuste 3, activar o desactivar la grabación
curl.exe -s -X POST http://127.0.0.1:17823/api/preset/3
curl.exe -s -X POST http://127.0.0.1:17823/api/recording/toggle

# recorrido activado y desactivado de nuevo
curl.exe -s -X POST http://127.0.0.1:17823/api/patrol/toggle
```

En **Bitfocus Companion** basta con un botón *Generic HTTP* con `POST` a
`http://127.0.0.1:17823/api/preset/3`; un campo de estado lee `GET /api/status` y muestra,
p. ej., `Recording` o `Tally`. **Nota:** `/api/replay/save` escribe los segundos en búfer en un clip en
disco — para ello el **servicio** debe ejecutarse con `--replay-seconds <seconds>`. Sin búfer, la llamada
responde honestamente `409` con un motivo (`der Dienst läuft ohne Instant-Replay-Puffer`) en lugar de
informar de éxito; la ruta escrita está en `Detail`. Véase el capítulo 24.

### Grabación e indicación tally

En la imagen de vista previa, la aplicación muestra lo que informan la cámara y el receptor NDI:

| Indicación | Significado |
|---|---|
| marco rojo + `REC` | la cámara está grabando |
| marco verde + `PROGRAMA` | un receptor NDI tiene la imagen en el aire (OBS DistroAV, vMix, TriCaster) |
| marco naranja + `VISTA PREVIA` | un receptor NDI la está mostrando en vista previa |

El tally proviene de `NDIlib_send_get_tally` en el emisor NDI del servicio y también aparece en
`GET /api/status` (campo `Tally`). Si falta el entorno de ejecución de NDI o el servicio no informa sobre
el tally, la aplicación **no** muestra ningún marco: un marco verde sería aquí una afirmación, y «nadie
está capturando» y «no lo sé» no son lo mismo.

---

## 20. Telemetría del hardware de la cámara (batería, tarjeta SD, temperatura)

La línea **Hardware:** de la barra de estado muestra lo que la cámara informa sobre sí misma — no lo que
LunaBridge supone:

| Lectura | Origen dentro de la cámara |
|---|---|
| `batería 99 %` | notificación 8195/8196 (`BatteryInfo.level`); sin un campo de escala, el valor ya es un porcentaje |
| `enchufada a la red` | `power_type = ADAPTER_` en el mismo mensaje — esto es funcionamiento con corriente de red |
| `batería 31 °C` | `BatteryInfo.temperature`, si la cámara lo envía |
| `SD libre 100 GB de 128 GB` | respuesta a `cmd 166` (`GetStorageResp`) o notificación 8198 |
| `sin tarjeta SD`, `tarjeta SD llena`, `tarjeta SD sin formatear`, … | `card_state` de la misma respuesta |
| `puede grabar 1:30` | notificación 8225 (`StorageEncRemainInfo.record_time`, campo 1) |
| `cámara 38 °C` | notificación 8214 (`TempState.value`), con `¡caliente!` en `HIGH`/`HIGH_SHUTDOWN` |

**Lo que deliberadamente no se muestra.** Si la cámara aún no ha informado, la línea dice
`aún no hay informes de la cámara` — no 0. La diferencia importa: un 0 % de batería informado significa «a
punto de agotarse», un informe ausente significa «no lo sé». Una visualización que confundiera ambos
abortaría una grabación que sigue en curso. Por el mismo motivo, `GET /api/status` **omite** por completo
los campos desconocidos en lugar de enviarlos como 0 o como un valor sustituto nulo.

**Color.** La línea se vuelve **naranja** cuando la batería baja por debajo del 15 %, queda libre menos del
5 % de la tarjeta, el estado de la tarjeta no permite grabar o la temperatura informa de `HIGH`. El naranja
es un aviso; una grabación en sí es **roja** (véase el §19). Un script de control puede leer los mismos
valores de `/api/status` (`BatteryPercent`, `BatteryCharging`, `SdFreeBytes`, `SdTotalBytes`,
`SdRemainingSeconds`, `Temperature`).

**Por qué se sondea el nivel de la tarjeta.** La batería llega por sí sola (8195); el nivel de la tarjeta
no — la notificación 8198 solo se dispara ante un cambio (inserción o extracción de la tarjeta, formateo),
mientras que el archivo no deja de crecer durante una grabación. Por eso el servicio consulta `cmd 166`
cada 30 segundos mientras el enlace está activo, de modo que el valor tiene como máximo medio minuto.

**Estado de verificación.** Los números de campo y los valores de enumeración provienen del volcado del
APK; el decodificador está fijado a una captura exacta byte por byte de un mensaje de batería real y está
cubierto por pruebas unitarias (`tests/LunaBridge.Core.Tests/LunaTelemetryTests.cs`). Comparar los valores
**mostrados** con una cámara en funcionamiento (batería, tarjeta, temperatura) sigue pendiente — hasta
entonces: la línea muestra solo lo que se informó, pero no está medido si la cámara envía realmente todos
los valores.

## 21. Vincular el Wi-Fi de la cámara a exactamente un adaptador

Bajo **Adaptador Wi-Fi**, en los ajustes, hay un botón **Vincular el perfil solo a este adaptador**. Escribe
el perfil Wi-Fi de Windows de la cámara en el adaptador seleccionado y **lo quita de todos los demás
adaptadores inalámbricos** — el paso que de lo contrario escribiría a mano en la lista de Wi-Fi de Windows:
buscar el SSID, introducir la contraseña y esperar que la tarjeta integrada no encuentre la cámara primero.

**Por qué la limpieza es en realidad lo esencial.** Un perfil guardado sin `interface=` se ofrece en **todos**
los adaptadores inalámbricos. Windows entonces prefiere el punto de acceso de la cámara (192.168.42.x) a la
red doméstica en cuanto está dentro del alcance — la conexión a Internet se cae en medio de una grabación
sin causa visible. En un equipo con tres adaptadores inalámbricos (integrado, dos USB) el perfil de la
cámara acaba por tanto en los tres, aunque pertenece a uno solo. Ese es el caso normal tras un cambio.

**De dónde vienen el SSID y la contraseña.** Del **emparejamiento** (§4). Sin él, el botón no escribe
ningún perfil y lo indica. Un adaptador de LAN no puede llevar un perfil Wi-Fi; si hay uno en la lista, el
botón se niega, en lugar de producir un error de netsh que parezca un problema real.

**Leer el registro.** Cada línea lleva un tipo y un resultado:

| Tipo | Significado |
|---|---|
| `Preflight` | comprobado o limpiado **antes** de escribir (incluye reemplazar un perfil antiguo) |
| `OtherAdapter` | perfil quitado de otro adaptador (o: no estaba presente allí) |
| `Import` | perfil escrito en el adaptador elegido — para todos los usuarios, para que el servicio pueda unirse |
| `Verify` | listas de perfiles **leídas de nuevo** — solo esta línea decide |

El motivo de la última línea: `netsh wlan add profile` informa de «correcto» incluso cuando no resultó nada
utilizable, y su código de salida no es fiable. Un `Import/Ok` no es por tanto una prueba. Hecho significa
`Verify/Ok` en el adaptador de destino **y** `Verify/Ok` en todos los demás.

**Reemplazar un perfil — y en qué se diferencia el botón de la ventana principal.** El botón de los ajustes
reemplaza un perfil existente; el Wi-Fi de la cámara en funcionamiento se cae brevemente. El razonamiento:
la contraseña procedente de la cámara es la válida, un perfil de un emparejamiento anterior lleva la clave
antigua y falla con «no se puede conectar» mientras todo parece configurado. El botón **Conectar Wi-Fi** de
la ventana principal funciona de otro modo: crea un perfil **ausente** (misma secuencia, luego se une de
nuevo) pero deja en paz uno **existente** — así un enlace en funcionamiento no se derriba con un clic. Solo
configura algo cuando el adaptador es el **vinculado en los ajustes**: solo entonces el SSID, el adaptador y
el GUID del adaptador pertenecen demostrablemente juntos. Para una segunda cámara, solo el servicio conoce
su adaptador — allí no se escribe nada, en lugar de poner el perfil de la primera cámara en el adaptador
equivocado.

**La lista de opciones solo muestra tarjetas capaces de llevar un perfil.** Los adaptadores virtuales
`LAN-Verbindung*` que Windows coloca junto a cada tarjeta Wi-Fi (Wi-Fi Direct) se anuncian como inalámbricos
pero no están en la lista: un perfil en un adaptador así nunca se usa. Lo que queda en la lista es lo que
importa — la tarjeta integrada y los adaptadores USB.

**Lo que el botón no hace.** No instala ningún controlador, no renombra ningún adaptador y no toca el
emparejamiento BLE. El **servicio** solo adopta el adaptador elegido cuando **guarda** los ajustes (se
vincula mediante `--if-guid`, véase el §8).

**Estado de verificación.** La secuencia se prueba contra un `netsh` simulado
(`tests/LunaBridge.Core.Tests/WlanAdapterSetupTests.cs`): orden, limpieza de los demás adaptadores,
reemplazo y los pasos de verificación. Medido en una configuración real (2026-12-05, tres adaptadores
inalámbricos): tras la vinculación, la cámara 1 (`WLAN 3`) lleva exactamente `Luna Ultra XXXXXX.OSC`, la
cámara 2 (`WLAN 4`) exactamente `Luna Ultra 9SVKRS.OSC`, y la tarjeta de Internet (`WLAN 2`) no lleva
**ningún** perfil de Luna; ambos servicios informan de `connected=True` a 30 fps después. Lo que queda sin
medir es el caso «cambiar la tarjeta y vincular de inmediato» — allí se prueba el **orden**, pero no el
comportamiento de Windows al importar en un adaptador USB **recién conectado**.

## 22. Extraer las grabaciones de la tarjeta de memoria de la cámara

El botón **Grabaciones…** de la cabecera de la ventana principal (junto a **Configuración**) abre el
explorador de clips: los vídeos que están en la tarjeta **dentro de la cámara** — verlos y pasarlos al PC
sin extraer la tarjeta.

| Columna | Origen |
|---|---|
| `Archivo` | `GET_FILE_LIST` (cmd 13) — **una** fila por grabación, aunque haya dos archivos en la tarjeta (véase más abajo) |
| `Grabado` | `GET_FILEINFO_LIST` (cmd 38); si la cámara permanece en silencio, se toma del **nombre de archivo** de la cámara — marcado `(from the file name)` |
| `Duración` | solo cmd 38 — de lo contrario `–`, nunca adivinado |
| `Tamaño` | respuesta de cabecera del servicio de archivos de la cámara, rellenada después de mostrar la lista |

**La lista llega a través del servicio; la descarga va directamente a la cámara.** La cámara permite
exactamente **un** cliente de control: si el explorador se conectara una segunda vez, la cámara abandonaría
la sesión en directo en curso (medido el 2026-12-06 — la imagen se cayó). Por eso la lista la obtiene el
**servicio** en su propia sesión (cmd 13/38 por el canal de control); solo los propios archivos van
directamente a la cámara, a través de su servicio de archivos HTTP (`192.168.42.1`). Ese servicio también
admite rangos de bytes (Range).

**Dos archivos, una grabación.** Junto a cada grabación, la cámara guarda `VID_*.mp4` y su copia de baja
resolución `LRV_*.lrv` (el material de vista previa de la aplicación del teléfono) — la misma marca de
tiempo en ambos. El explorador los combina en **una** fila; el archivo real `VID_*.mp4` es lo que se muestra
y se descarga.

**Por qué el tamaño necesita un rodeo.** A `HEAD` se responde con `405 Not Allowed` (nginx 1.24.0) — allí no
existe una consulta de tamaño solo por cabecera. Por eso se envía una solicitud de **un** byte
(`Range: bytes=0-0`); la cámara responde `206 Partial Content` con
`Content-Range: bytes 0-0/<total size>`. El cuerpo nunca se lee — solo cruzan la red las cabeceras. Los
tamaños se obtienen **después** de que aparezca la lista (de seis en seis), de modo que una cámara que no
informe de ninguna duración no retiene la lista; sin respuesta, el tamaño queda `desconocido`.

**Descarga.** Elija una carpeta de destino (predeterminada: la carpeta Vídeos del usuario) y luego
**Descargar todo…** o **Descargar selección…**. Sin nada seleccionado, **Descargar selección…** descarga
todo. Los archivos se guardan **uno tras otro** — la cámara debería seguir transmitiendo durante la
escritura:

- El archivo se escribe primero en `<target>.part` y solo se renombra tras el último byte. Un aborto
  (cámara ausente) deja por tanto un `.part` obviamente **inacabado** y nunca un MP4 a medias que parezca
  completo. **Cancelar** hace exactamente eso — el `.part` queda como prueba.
- A un nombre ya ocupado se le añade ` (1)`: una descarga nunca sobrescribe una grabación existente.
- Cada archivo se informa por separado, nunca como un lote: un archivo que falla a mitad de la lista no pasa
  por correcto. Al final la línea dice `x of y saved to <folder>` más el número de fallos.

**No se cambia nada de la tarjeta.** Aquí no hay borrado, ni cambio de nombre, ni sobrescritura — solo
lectura y descarga.

**Estado de verificación.** Medido contra la cámara real (2026-12-06, cámara 1, tarjeta real con 39
grabaciones): `cmd 13` devuelve 78 entradas (`VID_*.mp4` + `LRV_*.lrv` por grabación), `cmd 38` permanece en
silencio — por eso la fecha proviene de los nombres de archivo y la **duración** queda abierta. Se realizó
una descarga en vivo por la misma ruta: **53.4 MB**, exacto al byte respecto al tamaño que la cámara anunció
en `Content-Range`. Cubierto por pruebas unitarias
(`tests/LunaBridge.Core.Tests/ClipBrowserTests.cs`, `LunaClipDownloadTests.cs`: agrupación, construcción de
nombres, colisión de nombres, flujo `.part`) y por los conmutadores de `LunaBridge.Probe` `--filelist`,
`--filesize`, `--download`.

**Lo que deliberadamente sigue faltando.** Las **miniaturas** del flujo de la extensión **no** están
implementadas — la lista muestra nombre, fecha, duración y tamaño, sin fotograma fijo. Y mientras la cámara
no responda a cmd 38, la columna `Duración` permanece vacía; eso es una propiedad de la cámara, no una
omisión.

---

## 23. Recorrido y desfase de seguimiento

Dos piezas de la imagen que van juntas: la cámara debe **moverse por sí sola** (paneo de ida y vuelta entre
dos posiciones) — y mientras sigue a una persona, esa persona debe situarse **no en el centro exacto** sino
bien compuesta en el encuadre. Ambas están en la pestaña **Cámara** de la ventana principal (bajo *Más* en
la disposición Asistente).

### Recorrido («recorrido suave»)

Dos posiciones guardadas, de ida y vuelta entre ellas — lento y uniforme, no a saltos. Los puntos finales
son **ranuras de preajuste**: elija *desde* y *hasta* (1–6), más `speed` en grados por segundo y
`dwell per end` en segundos. **Iniciar recorrido** empieza, **Detener recorrido** lo termina.

| Campo | Intervalo | Predeterminado |
|---|---|---|
| Velocidad | 0.5 … 60 °/s (por debajo se queda quieto, por encima es un salto) | 6 |
| Pausa en los extremos | 0 … 3600 s | 3 |

**Por qué no da tirones.** El recorrido acciona el **joystick virtual** de la cámara (`cmd 226 MOVE` con una
carga útil `VirtualRC`, liberada con un `VirtualRC` vacío) en lugar de encadenar ángulos objetivo. Una
cadena de objetivos inicia una nueva rampa de entrada/salida en cada paso y se ve como un motor paso a paso;
un empuje del joystick es un comando de **velocidad**, y el cabezal se desplaza suavemente hasta que se
libera. La tasa de intercambio se midió en el dispositivo (2026-12-07): joystick 10 → **0.68 °/s**,
joystick 30 → **2.05 °/s**, joystick 60 → **4.13 °/s**, es decir, lineal a **0.0688 °/s por unidad de
joystick**. Si la cámara rechaza el comando de movimiento, el registro lo indica (`Recorrido: la cámara rechazó el comando de movimiento (<reason>) — el recorrido funciona, pero no de forma fluida.`) en lugar de fingir que el
recorrido es suave.

**Retener en lugar de pelearse.** Cualquier movimiento manual del cabezal — **centrar**, recuperar un
preajuste, tirar de un control de eje — **retiene** el recorrido en lugar de que dos sitios se regulen el
uno contra el otro. Lo mismo ocurre en cuanto se activa el **Deep Tracking**: entonces se necesita el
cabezal. En ambos casos la línea de estado dice *por qué* se retuvo («movimiento manual del cabezal», «el
seguimiento está activo»). Un clic en **Detener recorrido** lo reanuda en el mismo punto, un segundo clic lo
termina del todo.

**Lo que no funciona.** Mientras el recorrido está en marcha, los puntos finales, la velocidad y la pausa
están **bloqueados** (cambiarlos a mitad de marcha doblaría a medias el bucle de control en curso). *Desde*
y *hasta* no deben ser el mismo sitio, y una ranura vacía se informa en lugar de desplazarse a ella en
silencio. El recorrido pertenece a la **cámara** — su ajuste reside en `settings.json` bajo el nombre de
canal del servicio, y un cambio de canal lo adopta (y retiene un recorrido en marcha).

### Desfase de seguimiento (encuadre durante el Deep Tracking)

El Deep Tracking centra por sí mismo a la persona seguida. Para la regla de los tercios, sin embargo, la
persona debería situarse **al lado** del centro. La casilla **Mantener a la persona en este punto** lo
activa, los controles `X` (derecha/izquierda) y `Y` (arriba/abajo) fijan el punto, y **Posiciones fijas**
ofrece los mismos nueve puntos que la aplicación Insta360.

**El punto se fija una vez; la cámara lo mantiene por sí misma.** Un cambio envía
`cmd 244 SET_PRESET_COMPOSITION` **una vez** — el comando lleva el **punto** sobre el que debe situarse el
centro de la persona (una fracción del encuadre, véase más abajo) junto con la geometría del **marcador** de
la aplicación (`0.0591 × 0.1051`); a partir de entonces el bucle de control propio de la cámara hace el
seguimiento. Ya no hay ningún bucle cerrado en el PC: una compilación anterior enviaba pequeños pasos de
ángulo cada 250 ms, y esos tics se interpretaban en la cámara como un reinicio de su propio controlador y
hacían vibrar la imagen. La cámara nunca informa de vuelta del encuadre (no hay ningún mensaje `8318`), así
que la interfaz vigila ella misma el recuadro de seguimiento `0x85` para ver si el punto llegó realmente.

**El desfase está en fracciones del encuadre, no en grados.** `X = 0.15` significa «hacia la derecha 0.15 del
ancho del encuadre» — y eso sigue siendo el mismo encuadre ya esté en el gran angular o a 22× de teleobjetivo;
en grados, el mismo valor sería una imagen completamente distinta con el zoom puesto. Los controles van de
±0.45 (a 0.45 la persona está casi en el borde) y por defecto 0. **Posiciones fijas** pone los controles en
uno de nueve puntos; luego se envía mediante exactamente el mismo cálculo que el ajuste fino libre.

| Posición fija | x | y |
|---|---|---|
| Izquierda | 0.267 | 0.447 |
| Centro | 0.470 | 0.447 |
| Derecha | 0.674 | 0.447 |
| Arriba a la izquierda | 0.267 | 0.224 |
| Arriba | 0.470 | 0.224 |
| Arriba a la derecha | 0.674 | 0.224 |
| Abajo a la izquierda | 0.267 | 0.671 |
| Abajo | 0.470 | 0.671 |
| Abajo a la derecha | 0.674 | 0.671 |

(x hacia la derecha, y hacia abajo; estos son los nueve puntos de la cuadrícula de la aplicación como
fracciones del encuadre.)

**La línea de estado** bajo el bloque dice dónde está el punto:

| Línea | Significado |
|---|---|
| `Desfase desactivado.` | la casilla está desmarcada. |
| `Sin desfase — la cámara centra por sí misma.` | activado, pero X e Y son 0. |
| `Esperando al Deep Tracking (el recuadro debe estar visible).` | activado, pero aún no hay recuadro de seguimiento. |
| `Estableciendo el punto …` | el comando está en camino. |
| `Manteniendo <spot> — la cámara ha reencuadrado (<n>× fijado).` | el recuadro de seguimiento se ha movido al punto. |
| `Set: <spot> (<n>×) — the camera has not visibly re-framed yet.` | enviado, pero el recuadro no se ha movido (aún). |
| `La cámara no confirmó el punto — se reintentará en breve (no al ritmo del bucle, para que la imagen permanezca estable).` | un envío fallido se reintenta con pausas crecientes (0.6 s, luego hasta 4 s), no al ritmo del tic del bucle. |

**Medido en el dispositivo (2026-12-07).** Con el objetivo en `x 0.267 / y 0.447`, el recuadro del sujeto se
movió de `0.400 / 0.191` a `0.149 / 0.111` y se estabilizó con su centro en `0.295 / 0.454` — el punto
solicitado, con una centésima de encuadre de margen. La fila superior (`y 0.223`) queda fijada en el borde
del encuadre cuando el recuadro de la persona es alto: el marcador no puede alcanzarlo y la cámara lo fija en
la parte superior — eso es el comportamiento propio de la cámara, no un fallo del cliente, y es también lo
que muestra la aplicación. Como la cámara nunca informa de vuelta del encuadre (sin `8318`), «aceptado» no es
«mantenido», por eso la interfaz vigila ella misma el recuadro de seguimiento y escribe «ha reencuadrado» o
«aún no ha reencuadrado de forma visible». Y el borde izquierdo no es el punto: el comando quiere el punto
**central** — enviar el tamaño de la persona en lugar del marcador hace que el comando parezca no hacer nada.

### A través del endpoint de control local

`POST /api/patrol/start`, `/api/patrol/stop` y `/api/patrol/toggle` controlan el recorrido (§19). En
`GET /api/status` su estado aparece como los campos **`Patrol`** («Recorriendo ranura 1 ↔ ranura 3 …»,
ausente cuando el recorrido está desactivado) y **`TrackingOffset`** («X +0.15 / Y 0», ausente sin un desfase
activo) — así una sala de control puede distinguir «desactivado» de «el servicio no conoce ese campo».

### Estado de verificación

Ambos están cubiertos por **pruebas unitarias** (`tests/LunaBridge.Core.Tests/PatrolRunnerTests.cs`,
`TrackingOffsetTests.cs`): rectitud y cadencia del recorrido, giro y pausa, la pausa forzada, y el cálculo
del punto y las transiciones de estado del desfase.

**Medido en el dispositivo (2026-12-07).** El intercambio de joystick del recorrido es lineal a
**0.0688 °/s por unidad de joystick** (joystick 10 → 0.68 °/s, 30 → 2.05, 60 → 4.13), y el desfase se midió
contra una persona real: con el objetivo en `x 0.267 / y 0.447`, el recuadro se estabilizó con su centro en
`0.295 / 0.454`. Lo que queda abierto es que son mediciones aisladas — si lo mismo se cumple para cada
encuadre y cada persona es el siguiente paso de medición, no un resultado definitivo.

---

## 24. Repetición instantánea en el PC

Los últimos segundos de la cámara residen en la memoria del servicio y pueden escribirse en disco como un
clip con solo pulsar un botón — sin tocar la cámara y sin interrumpir la grabación.

### Activación

El búfer está **desactivado de forma predeterminada** (cuesta memoria; quien no lo necesite no debería
pagarlo). El servicio lo activa con dos conmutadores:

| Conmutador | Significado |
|---|---|
| `--replay-seconds <n>` | duración de la ventana en segundos; `0` (predeterminado) significa **desactivado** |
| `--replay-dir <folder>` | carpeta de destino; de forma predeterminada `Clips` junto al ejecutable del servicio |

Lo que se almacena en el búfer son los datos de imagen **codificados** (HEVC), no los fotogramas
decodificados: 30 segundos son unos pocos megabytes en lugar de varios gigabytes. Guardar solo reempaqueta,
**no vuelve a codificar** — el clip es bit por bit lo que entregó la cámara.

### Guardado

Tres formas de hacer lo mismo:

* El botón **Guardar repetición** del bloque *Grabación* de la aplicación (visible en cuanto el servicio se
  ejecuta con un búfer; sin búfer, el bloque no se muestra en absoluto).
* El atajo **`Ctrl+Shift+R`** (`Ctrl+R` solo sigue activando o desactivando la grabación).
* `POST /api/replay/save` mediante el endpoint de control local (§19) — p. ej. desde Stream Deck o Companion.

El clip siempre empieza en un **fotograma clave**, por lo que es decodificable desde su primer fotograma. El
nombre del archivo lleva el momento del guardado (`Replay_2026-12-06_11-04-33.mp4`) — que es lo que la gente
entiende por «ahora mismo». El búfer **no** se vacía al guardar: dos repeticiones seguidas son una maniobra
normal, la segunda no debe quedar vacía.

Bajo el botón, la aplicación muestra cuánto hay en el búfer en ese momento (`28,4 s / 41,2 MB gepuffert
(Fenster 30 s)`), la ruta del último clip escrito — o el motivo por el que falló el último intento (p. ej.
«el búfer está vacío», justo después de un arranque).

### Estado de verificación

El búfer y el remux están cubiertos por **pruebas unitarias**
(`tests/LunaBridge.Core.Tests/ReplayBufferTests.cs`): ventana y límite de bytes, el corte en el fotograma
clave, una solicitud más corta y un clip sin fotograma clave (entonces se marca como tal). Una prueba acciona
el remux **con ffmpeg real** sobre el archivo de prueba y analiza el archivo de vuelta (ffprobe informa de
HEVC 1280×720, una decodificación completa se ejecuta hasta el final).

**Todavía no se ha activado ninguna repetición contra una cámara real** — ese es el siguiente paso de
medición.

---

## 25. Interfaz, esquema de color y restablecimiento

### Las tres disposiciones

El cliente puede reorganizarse bajo **Interfaz** en la cabecera — **Asistente**, **Cockpit** y **Studio**.
Las tres llaman a las **mismas funciones**; solo cambia la disposición, y la elección se recuerda.

| Disposición | Qué muestra |
|---|---|
| **Asistente** | las tres acciones habituales en primer plano — **Iniciar grabación** (subtítulo *en la tarjeta de la cámara*, o **Detener grabación**, *en curso — detener aquí*), **Guardar los últimos segundos** (*repetición instantánea de la imagen en directo*) y **Alinear el cabezal** (*centrar, despertar o ir a un preajuste*). Una línea de estado sigue la cámara (`Comprobando la cámara …`, `La cámara <name> está lista — la imagen funciona a <n> fps.`, `La cámara <name> está conectada — la imagen sigue pendiente.`, `Camera <name> is not connected — \"Connect Wi-Fi\" is under \"More\".`). Todo lo demás se encuentra bajo el panel **Más — cabezal, preajustes, ruta de imagen, conexión, diagnóstico**. |
| **Cockpit** | el panel completo — el contenido tras las pestañas **Cámara**, **Imagen**, **Diagnóstico** y **Registro**. Esta es la disposición que describe el §5. |
| **Studio** | el control a la izquierda, una gran vista previa en directo a la derecha. |

### El esquema de color

El conmutador de **esquema de color** está en la cabecera (sugerencia `Cambiar el esquema de color (actual: …)`) y
recorre **Igual que Windows**, **Claro** y **Oscuro**. En el mundo oscuro, las **barras de título** de Windows
se pintan junto con la ventana — de lo contrario una franja clara quedaría sobre una ventana oscura. El tema
se aplica antes de dibujar la primera ventana, así que nada parpadea en blanco al iniciar.

### Restablecimiento por ventana

Cada ventana de ajustes tiene un botón **Restablecer**. Devuelve **los campos de esa ventana** a sus valores
predeterminados — nada más. Pregunta primero: *«¿Restaurar todos los campos de esta ventana a sus valores
predeterminados? El emparejamiento con la cámara se mantiene.»* El acoplamiento con la cámara se **mantiene**
(la clave Wi-Fi, la cámara emparejada, el adaptador elegido), y **no se escribe nada hasta que pulse
Guardar** — el registro dice entonces *«Campos restaurados a sus valores predeterminados — aún sin
guardar.»* Un restablecimiento que no quería aún puede descartarse cerrando la ventana sin guardar.

Para la ventana principal, véase el §5; para el recorrido y el encuadre del seguimiento, véase el §23.

---

LunaBridge es un proyecto independiente, sin afiliación con Insta360 (Arashi Vision Inc.).
«Insta360» y «Luna» son marcas registradas de Arashi Vision Inc., utilizadas aquí únicamente a efectos
de identificación.
Licencia: Apache-2.0.
