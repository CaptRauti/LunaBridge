# LunaBridge — Instalar num PC com Windows

[Български](README-INSTALL.bg.md) | [Hrvatski](README-INSTALL.hr.md) | [Čeština](README-INSTALL.cs.md) | [Dansk](README-INSTALL.da.md) | [Nederlands](README-INSTALL.nl.md) | [English](README-INSTALL.en.md) | [Eesti](README-INSTALL.et.md) | [Suomi](README-INSTALL.fi.md) | [Français](README-INSTALL.fr.md) | [Deutsch](README-INSTALL.md) | [Ελληνικά](README-INSTALL.el.md) | [Magyar](README-INSTALL.hu.md) | [Gaeilge](README-INSTALL.ga.md) | [Italiano](README-INSTALL.it.md) | [Latviešu](README-INSTALL.lv.md) | [Lietuvių](README-INSTALL.lt.md) | [Malti](README-INSTALL.mt.md) | [Polski](README-INSTALL.pl.md) | [**Português**](README-INSTALL.pt.md) | [Română](README-INSTALL.ro.md) | [Slovenčina](README-INSTALL.sk.md) | [Slovenščina](README-INSTALL.sl.md) | [Español](README-INSTALL.es.md) | [Svenska](README-INSTALL.sv.md)

O LunaBridge transforma a **Insta360 Luna Ultra** numa câmara normal do Windows. O PC
recebe o fluxo ao vivo da câmara através de Wi-Fi, descodifica-o na GPU e
publica-o em **dois** locais:

| Caminho da câmara | Nome nas aplicações | destinado a |
|---|---|---|
| **Media Foundation** (câmara virtual moderna) | `LunaBridge (Windows Virtual Camera)` | Teams, aplicação Câmara, Chrome/Edge, Windows Studio |
| **DirectShow** | `LunaBridge Virtual Camera` | OBS, VLC, aplicações Win32 mais antigas |

Ambas mostram a mesma imagem. Escolha a que a sua aplicação oferece.

---

## 1. Requisitos

* Windows 10 **2004 ou mais recente** (build 19041) ou Windows 11 — as builds mais
  antigas não têm câmara virtual Media Foundation
* PC de 64 bits, ~1 GB livres em C:
* Direitos de administrador **apenas para a instalação** (serviço do Windows + registo COM)
* Câmara ligada, PC ligado à **própria Wi-Fi** da câmara (`Luna Ultra … OSC`)
* Não é necessário .NET — as aplicações trazem o seu próprio runtime

> **O Windows avisa ao iniciar:** os ficheiros não estão assinados (sem
> certificado de assinatura de código). O SmartScreen reporta um «publicador
> desconhecido» — «Mais informações» → «Executar mesmo assim». Isto é esperado.

## 2. Instalação

1. Descompacte o ZIP numa pasta **permanente**, por exemplo `C:\Temp\LunaBridge-<Version>`
   (instalar diretamente a partir do ZIP funciona, mas a informação de desinstalação
   passa então a apontar para a pasta temporária).
2. Faça duplo clique em **`Install.cmd`** → confirme o pedido do UAC.
3. Aguarde até terminar (`=== installation succeeded ===`). O registo é escrito
   em `C:\ProgramData\LunaBridge\install.log`.

O que o instalador faz:

| Passo | Destino |
|---|---|
| Copiar | `C:\ProgramData\LunaBridge` (`app\` serviço, `client\` interface, `bin\ffmpeg.exe`, filtro, DLL MF) |
| Registar | Câmara Media Foundation + filtro DirectShow, para toda a máquina em `HKLM\SOFTWARE\Classes\CLSID` |
| Serviço | Serviço do Windows `LunaBridge`, arranque automático, reinício após falha, registo `service.log` |
| Atalhos | Menu Iniciar + ambiente de trabalho → `LunaBridge-Client` |
| Entrada | "Aplicações e funcionalidades", desinstalável a partir das definições do Windows |

IP da câmara diferente de `192.168.42.1`? Então numa linha de comandos:

```bat
powershell -ExecutionPolicy Bypass -File Install-LunaBridge.ps1 -Ip 192.168.42.2
```

Todas as mensagens seguem o idioma de visualização do Windows. Force-o com
`-Language de` ou `-Language en`. O mesmo para a verificação:

```bat
powershell -ExecutionPolicy Bypass -File Install-LunaBridge.ps1 -DryRun -Language en
```

### Qualidade da imagem (opcional)

Por predefinição, o serviço fornece **720p sem filtros** — exatamente a imagem que tinha antes. Se
quiser mais, pode indicá-lo no momento da instalação (isto define apenas os indicadores de qualidade do serviço):

```bat
powershell -ExecutionPolicy Bypass -File Install-LunaBridge.ps1 -Upscale cuda -Hwdec cuda -Width 1920 -Height 1080
```

Parâmetros: `-Upscale off|cpu|cuda|vulkan`, `-UpscaleAlgo lanczos|ewa_lanczos|bicubic|bilinear|spline|nearest`,
`-Hwdec off|cuda`, `-Sharpen off|cas|unsharp`, `-SharpenStrength 0.1…2.0`, `-Denoise off|hqdn3d`,
`-Width` / `-Height`. Uma **atualização sem estes parâmetros mantém a definição existente.** Alterá-la
mais tarde funciona a qualquer momento no cliente através de **Serviços e ligação → Qualidade da imagem do serviço** (o mesmo
script `Set-LunaBridgeQuality.ps1`, um pedido do UAC, o serviço reinicia). Detalhes: manual §18.

### Segunda câmara (opcional)

Cada câmara precisa do **seu próprio adaptador Wi-Fi** — o Windows não pode estar na sua rede doméstica/de escritório
e na rede da câmara ao mesmo tempo no mesmo adaptador. Quem emparelhar a câmara através do
único adaptador Wi-Fi do PC perde a internet desse adaptador.

1. Ligue o segundo adaptador Wi-Fi à rede da segunda câmara (`Luna Ultra … OSC`).
2. Execute **`Zweite-Kamera.cmd`** a partir desta pasta (um pedido do UAC). Pede o índice do adaptador
   — Enter assume 46. O cliente mostra o índice na linha **Adaptador Wi-Fi**, ou execute
   `netsh interface ipv4 show interfaces`.
3. A câmara 2 aparece como **`LunaBridge 2 Virtual Camera`** (DirectShow) resp. `LunaBridge 2
   (Windows virtuelle Kamera)` (Media Foundation). Escolha a câmara no topo do cliente —
   a linha **Adaptador Wi-Fi** mostra então a rede *dessa* câmara (`WLAN 4 (ifIndex 46)`).

Também no cliente: **Ajuda** (guia rápida dentro da aplicação, mais os PDFs do pacote — funciona
sem internet, ou seja, também na Wi-Fi da câmara), **Exportar registos (ZIP)** para casos de suporte (registo,
definições, estado de ambas as câmaras, dados do adaptador/rede, registos do serviço), **Procurar atualizações ao
iniciar** com *Verificar agora*, e **Desinstalar** para o serviço e a câmara virtual.

## 3. Ligar a câmara

1. Ligue a câmara (a sua Wi-Fi OSC só arranca nessa altura). Ligue o PC à Wi-Fi
   `Luna Ultra … OSC` **manualmente uma vez** — é aí que o Windows cria o perfil, e só um
   perfil existente pode ser usado pelo serviço mais tarde.
2. Inicie o **`LunaBridge-Client`** (atalho no ambiente de trabalho). **O serviço liga-se sozinho à Wi-Fi guardada da câmara no
   arranque** e escreve o resultado no registo, por exemplo
   `[wlan ] 'Luna Ultra …OSC' auf 'WLAN 4' verbunden (0.8 s, Profil 'Luna Ultra …OSC').` Se
   falhar, o registo contém um aviso com uma indicação em linguagem simples, por exemplo
   `[wlan ] WARNUNG: kein gespeichertes Windows-Profil '…'` ou
   `mehrere Kamera-WLANs gespeichert (…) - nicht eindeutig` (as mensagens do serviço são em alemão).
3. Se a ligação **cair mais tarde**, pressione **`Ligar Wi-Fi`** no cliente — sem as
   definições de Wi-Fi do Windows. Isto continua a exigir uma rede que tenha sido **emparelhada manualmente uma vez**. No entanto, não tem de
   pressionar nada: **enquanto não chegar imagem, o serviço repete a ligação a cada
   minuto** (desligue-o com `--wlan-retry-sec 0`). Assim pode ligar a câmara mais tarde — o
   serviço obtém-na sozinho e regista
   `[wlan ] 'Luna Ultra …OSC' auf 'WLAN 4' verbunden (…, Profil '…').`
4. As linhas no topo mostram o estado: **Serviço**, **Canal de controlo**, **Imagem** (fps, fotogramas),
   **Ângulo da cabeça**, **Adaptador Wi-Fi** (`WLAN 4 (ifIndex 46)`) e **Câmara**. Ao lado delas, os
   botões **Ligar**, **Iniciar/Parar serviço**, **Reiniciar/Parar imagem**, os controlos da cabeça da câmara e
   **Ajuda** (guia rápida dentro da aplicação, mais os PDFs deste pacote).

## 4. Selecionar a câmara numa aplicação

* **Teams / aplicação Câmara / navegador:** câmara `LunaBridge (Windows Virtual Camera)`
* **OBS:** fonte "Dispositivo de captura de vídeo" → `LunaBridge Virtual Camera`

Predefinições (ajustáveis na caixa de diálogo de propriedades do DirectShow): brilho 116,
contraste 128, saturação 128. Os valores residem em
`C:\ProgramData\LunaBridge\procamp.txt` e sobrevivem aos reinícios.

No **OBS** existe também "Configurar vídeo" com formato/taxa — desnecessário para
o LunaBridge: a negociação resulta sempre em NV12 com a dimensão da câmara (por isso as listas
de formato e taxa mostram 0 entradas). A imagem chega conforme configurado.

## 5. Verificação e diagnóstico

```bat
Diagnose.cmd        :: relatório de estado, não requer direitos de administrador, não altera nada
```

Mostra o estado do serviço, os registos, os ficheiros e as últimas linhas do registo do serviço.
Para a verificação completa da carga, incluindo SHA256:

```bat
powershell -ExecutionPolicy Bypass -File Install-LunaBridge.ps1 -DryRun
```

Locais úteis quando algo está errado:

* `C:\ProgramData\LunaBridge\install.log` — o que o instalador fez
* `C:\ProgramData\LunaBridge\service.log` — estado, tentativas de ligação, erros
* Visualizador de Eventos → Registos do Windows → Sistema → origem `Service Control Manager`

**A câmara não aparece?** Reinicie o serviço
(`Restart-Service LunaBridge` numa linha de comandos de administrador) e reinicie a
aplicação. O Teams/Chrome, por vezes, mantém a câmara virtual bloqueada após a saída.

## 6. Desinstalação

`Uninstall.cmd` (confirme como administrador) ou Definições do Windows → Aplicações → "LunaBridge".
Remove o serviço, os dois registos e os atalhos.

```bat
Uninstall.cmd purge      :: eliminar também os registos e as definições
```

Os registos, o `procamp.txt` e as definições mantêm-se por predefinição — útil se quiser apenas
reinstalar.

## 7. Limites conhecidos desta versão

* Sem assinatura de código → aviso do SmartScreen para o instalador, e as aplicações listam
  a câmara sob um fabricante desconhecido.
* **Transmitir e pré-visualizar simultaneamente o ecrã da câmara** continua a ser um objetivo
  em aberto do projeto (a aplicação Android da câmara consegue ambos); em modo Wi-Fi, o LunaBridge só
  transmite.
* Apenas Windows de 64 bits; a câmara virtual requer Windows 10 2004+.
* A **qualidade da imagem** é lida quando o **serviço arranca**: alterá-la custa um reinício do serviço
  (alguns segundos sem imagem). Os valores de ampliação/GPU são medições do ffmpeg dos
  pipelines candidatos, não medidos através do ring; o `vulkan` está implementado mas não foi medido numa
  máquina NVIDIA.
* Um PC por sessão de câmara: enquanto o LunaBridge está em execução, a aplicação do telemóvel não deve
  transmitir ao mesmo tempo.
