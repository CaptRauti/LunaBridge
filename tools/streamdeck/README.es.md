# LunaBridge en el Stream Deck

[Deutsch](README.de.md) | [English](README.md) | [**Español**](README.es.md) | [Français](README.fr.md) | [Italiano](README.it.md) | [Nederlands](README.nl.md) | [Polski](README.pl.md)

Siete teclas para el cliente de LunaBridge: grabación, seguimiento profundo, patrulla, guardar el
replay, los seis preajustes PTZ, una tecla de estado y una que trae al frente la ventana del cliente.
Todo va por el punto de mando local del cliente, `http://127.0.0.1:17823` — sin nube, sin cuenta,
sin segundo programa.

> Proyecto independiente. Ni afiliado a Elgato o Insta360 (Arashi Vision Inc.), ni apadrinado ni
> sostenido por ellos. Los nombres son marcas de sus titulares y aquí sólo sirven para identificarlos.

## Lo que hace falta

- Windows 10 u 11, 64 bits.
- **Software de Stream Deck 6.5 o más nuevo** de Elgato, con un deck conectado.
- LunaBridge instalado **y en marcha** en el mismo PC — con quien habla este plugin es con el
  cliente. La cámara no importa aquí; el cliente sí.

## Instalación

1. Descargue `com.lunabridge.control.streamDeckPlugin` de la
   [página de versiones](https://github.com/CaptRauti/LunaBridge/releases).
2. **Haga doble clic en el archivo.** Stream Deck ofrece instalar el plugin — confirme.
3. La categoría **LunaBridge** aparece en la lista de acciones, a la derecha. Arrastre las teclas
   que quiera al deck.

Eso es toda la instalación: no hay instalador aparte ni hacen falta derechos de administrador, el
archivo se instala solo. **No está firmado**, así que SmartScreen de Windows avisará una vez —
*Más información* → *Ejecutar de todos modos* es la respuesta esperada.

Si copia la carpeta a mano, **cierre Stream Deck por completo y vuelva a arrancarlo**: la aplicación
sólo lee la carpeta de plugins al arrancar.

## Las siete teclas

Las etiquetas en la aplicación están en alemán; esta tabla dice qué hace cada una.

| Tecla en la app | Una pulsación hace | Estado |
| --- | --- | --- |
| **Aufnahme** (grabación) | arrancar / parar la grabación en la cámara | rojo mientras la cámara graba |
| **Tracking** | seguimiento profundo encendido / apagado | azul mientras el seguimiento corre |
| **Pendelfahrt** (patrulla) | patrulla entre las dos posiciones guardadas, encendida / apagada | amarillo mientras corre |
| **Replay speichern** | escribir los últimos segundos de la memoria del servicio en un clip | parpadea 2 s |
| **Preset** | ir al preajuste N | — (N se pone en los ajustes) |
| **Status** | sólo visualización; una pulsación refresca al instante | título `86% REC TRK`; cara de aviso bajo 15 % de batería o mientras la cámara no está conectada |
| **LunaBridge öffnen** | traer al frente la ventana del cliente; arranca el cliente si no corre | — (ruta en los ajustes) |

Estado y títulos vienen del cliente en marcha: el plugin consulta el punto de mando justo después de
cada pulsación y luego una vez por segundo mientras una tecla está visible. Si el cliente no se
alcanza, la tecla de estado se pone gris y los títulos mantienen su último valor.

Una pulsación sobre una tecla en la aplicación abre a la derecha su **inspector de propiedades**: ahí
están **Endpoint** (por defecto `http://127.0.0.1:17823`) y **Client path** (un ajuste para todas las
teclas), más el número de preajuste para la tecla de preajuste.

## Ajustes

- **Endpoint** — cámbielo sólo si el cliente escucha en otro sitio. Sin barra al final.
- **Client path** — la tecla *LunaBridge öffnen* sólo lo necesita si el cliente está instalado en un
  sitio poco habitual.

Sin ruta de cliente puesta, el plugin busca
`%ProgramData%\LunaBridge\client\LunaBridge.Client.exe` (donde lo pone el instalador de LunaBridge),
luego `%LOCALAPPDATA%\LunaBridge\LunaBridge.Client.exe`. Si no encuentra nada, la tecla muestra
**`Pfad fehlt`** en vez de no hacer nada en silencio.

## Cuando algo no funciona

| Lo que ve | Causa y remedio |
| --- | --- |
| la tecla de estado dice **offline** | el cliente no corre, o el punto de mando es falso. Arranque LunaBridge y pulse otra vez. |
| falta la categoría **LunaBridge** | Stream Deck no leyó la carpeta de plugins. Cierre Stream Deck por completo y arranque de nuevo. |
| una tecla muestra `Pfad fehlt` | ninguna ruta de cliente puesta y ninguna hallada. Póngala en el inspector de propiedades. |
| las teclas reaccionan pero la cámara no hace nada | el cliente corre pero no está conectado a la cámara. Mire el cliente de LunaBridge, no el deck. |
| una tecla de preajuste no hace nada | ningún número de preajuste puesto, o ese preajuste está vacío en la cámara. |

## Desinstalación

Quite el plugin en la lista de plugins del propio Stream Deck, o — con Stream Deck cerrado — borre la
carpeta `%APPDATA%\Elgato\StreamDeck\Plugins\com.lunabridge.control.sdPlugin`.

## Bueno saber

- Las etiquetas de las teclas están ahora **en alemán** en todas las lenguas, porque el plugin trae
  etiquetas alemanas; la tabla de arriba traduce cada una. Etiquetas traducidas son un paso siguiente,
  no una promesa.
- Construir, probar y publicar el plugin: [DEVELOPMENT.md](DEVELOPMENT.md) (en alemán).

## Licencia

Apache-2.0, como LunaBridge mismo — véase [LICENSE](../../LICENSE).