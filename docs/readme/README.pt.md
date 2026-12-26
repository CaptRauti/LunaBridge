# LunaBridge

[Български](README.bg.md) | [Hrvatski](README.hr.md) | [Čeština](README.cs.md) | [Dansk](README.da.md) | [Nederlands](README.nl.md) | [English](../../README.md) | [Eesti](README.et.md) | [Suomi](README.fi.md) | [Français](README.fr.md) | [Deutsch](README.de.md) | [Ελληνικά](README.el.md) | [Magyar](README.hu.md) | [Gaeilge](README.ga.md) | [Italiano](README.it.md) | [Latviešu](README.lv.md) | [Lietuvių](README.lt.md) | [Malti](README.mt.md) | [Polski](README.pl.md) | [**Português**](README.pt.md) | [Română](README.ro.md) | [Slovenčina](README.sk.md) | [Slovenščina](README.sl.md) | [Español](README.es.md) | [Svenska](README.sv.md)

**Studio 1.3.0** — Escolha um dos seis estilos integrados ou importe um ficheiro .cube. Ajuste a intensidade (0–100 %) e aplique o estilo à câmara virtual e à saída NDI.

**A sua Insta360 Luna Ultra como uma câmara Windows normal — por Wi-Fi, sem placa de captura, sem HDMI,
sem telefone pelo meio.** Imagem *e* controlo no PC ao mesmo tempo, no software que já
usa: gimbal, zoom com escolha de objetiva, exposição, balanço de brancos, gravação, deep tracking, pré-visualização ao vivo.

> Projeto independente. Não é afiliado, aprovado nem apoiado pela Insta360
> (Arashi Vision Inc.). «Insta360» e «Luna» são marcas comerciais da Arashi Vision Inc.,
> utilizadas aqui apenas para identificação. Não é utilizado nenhum SDK da Insta360.

<p align="center">
  <img src="../images/lunabridge-client.png" alt="LunaBridge no Windows" width="640">
</p>

## O que lhe oferece

**A sua câmara em todas as aplicações que já usa.** A imagem ao vivo é emitida como câmara virtual
(Media Foundation e DirectShow) e como fonte NDI — Teams, Zoom, OBS, a aplicação Câmara do Windows,
Chrome/Edge, vMix. Sem placa de captura, sem HDMI, sem telefone.

**Controlo total a partir da secretária.** Gimbal (pan/tilt), uma barra de zoom com escolha de objetiva (grande angular 1–15×, tele
4.5–22.5×), uma janela de teleobjetiva, exposição e balanço de brancos, iniciar/parar gravação e deep tracking — a partir
do cliente, não da aplicação de telefone da câmara.

**Posições fixas com um toque.** Seis presets por câmara (pan, tilt, passo de zoom e objetiva num só) em
`Ctrl+1` … `Ctrl+6`, mais um endpoint HTTP local que o Stream Deck ou o Bitfocus Companion podem controlar.

**A gravação é executada na câmara, não no PC.** Iniciar e parar a partir do cliente; o ficheiro fica no
próprio cartão da câmara com as definições aí configuradas, e a imagem ao vivo continua
(medido: inalterada ~30 fps).

**Os últimos segundos não se perdem.** **Guardar replay** (`Ctrl+Shift+R`) escreve no disco os últimos segundos a partir
da memória — sem tocar na câmara e sem interromper a gravação.

**Seguimento que pode verificar — e um ponto que a própria câmara mantém.** Iniciar/parar comporta-se como premir
o botão do joystick, e a pré-visualização na aplicação desenha o retângulo de seguimento a vermelho. Durante o deep tracking, a
pessoa seguida é colocada numa das **nove posições fixas** da aplicação Insta360 — ou em qualquer ponto
que ajuste **em frações da imagem** (`±0.45`) — e a **câmara mantém-na aí com o seu próprio circuito
de regulação**. A **patrulha** desloca-se suavemente entre duas posições guardadas; um movimento
manual ou a ativação do seguimento coloca-a em pausa, o mesmo botão retoma-a.

**Bateria, cartão e temperatura num relance.** A linha de estado mostra o que a câmara realmente
comunicou — carga, corrente, espaço livre, tempo de gravação restante, temperatura do sensor — ou «ainda sem
comunicação da câmara» em vez de um 0 % inventado, e fica laranja abaixo de 15 % de bateria, com o cartão
quase cheio ou o sensor quente.

**Clipes fora do cartão sem o retirar.** O navegador de clipes (**Gravações…**) lista os vídeos no
cartão de memória da câmara — data, duração, tamanho — e transfere-os através do próprio serviço de ficheiros
Wi-Fi da câmara. Nada no cartão é tocado: sem eliminação, sem substituição.

**Uma imagem mais nítida onde você decidir.** A ampliação Lanczos, a descodificação por GPU, a nitidez e a redução de ruído
ativam-se como um perfil por câmara (Serviços e ligação → Qualidade da imagem). A câmara envia 720p por
Wi-Fi; ampliá-la uma vez, corretamente, antes de a aplicação a ver fica melhor e consome menos CPU.

**Três disposições — uma para cada tarefa.** *Assistente* coloca as três coisas que realmente faz à frente
(gravar, guardar os últimos segundos, apontar a cabeça) e dobra todo o resto em *Mais*; *Cockpit* é
o painel completo com separadores para câmara, imagem, diagnóstico e registo; *Studio* mantém o controlo à esquerda
e uma pré-visualização grande à direita. O **esquema de cores** (Igual ao Windows, Claro, Escuro) é memorizado, incluindo as
barras de título escuras.

**Funciona sem supervisão.** O serviço liga-se ao Wi-Fi guardado da câmara no arranque e repete a ligação uma vez
por minuto enquanto não chegar imagem; se os fotogramas pararem durante minutos, reconstrói a sessão, e uma cabeça
parada é despertada automaticamente.

**Duas câmaras, dois adaptadores, duas fontes.** Cada Luna Ultra recebe o seu próprio adaptador Wi-Fi e o seu próprio
serviço — duas câmaras virtuais e duas fontes NDI, capturadas de forma independente. Dois ângulos sem um
switcher e sem um segundo PC.

**Gratuito e aberto.** Apache-2.0, sem SDK da Insta360, sem conta, sem telemetria. Windows 10 2004+ ou
Windows 11, 64 bits, **sem instalação do .NET** — o pacote traz o seu próprio runtime. A **Ajuda** na
aplicação funciona sem internet (afinal, está no Wi-Fi da câmara), e **Exportar registos (ZIP)** reúne
num único ficheiro tudo o que um pedido de suporte precisa.

## Por que vale a pena apoiar

A Luna Ultra é uma boa câmara que, de outra forma, só fala com a aplicação de telefone da Insta360 — este projeto
dá-a ao PC. Tudo aqui foi medido em hardware real em vez de adivinhado: o fluxo foi
desmontado, os comandos foram testados na câmara, e os números neste README são o que
voltou (ver [Estado](#status)). É um projeto de uma só pessoa, não há nenhum fabricante por trás dele, e mantém-se
independente de propósito.

Se lhe poupar uma placa de captura, uma segunda pessoa na cabeça ou uma gravação arruinada, pode retribuir
algo:

- **[Buy me a coffee](https://buymeacoffee.com/captrauti)** — o link da página inicial deste repositório.
- **Dê uma estrela e diga a outros.** Para uma ferramenta como esta, uma estrela é a publicidade.
- **Comunique o que se avaria, e como funciona o seu equipamento.** Um ZIP de registos e uma descrição valem mais do que um palpite — os relatos
  de outro hardware são a única forma de manter honestos os números aqui apresentados.

Tudo o que é técnico — instalação, protocolo, arquitetura, medições — está abaixo.


## Transferir e instalar

Windows 10 2004+ ou Windows 11, 64 bits. **Não é necessária instalação do .NET** — o pacote
traz o seu próprio runtime.

1. Transfira `LunaBridge-<version>-win-x64.zip` da
   [versão mais recente](https://github.com/CaptRauti/LunaBridge/releases/latest).
2. Descompacte-o numa pasta permanente e execute **`Install.cmd`** (um pedido do UAC).
3. Ligue-se ao ponto de acesso Wi-Fi da câmara (`Luna Ultra … OSC`) e inicie o **LunaBridge Client** — ou prima
   **Ligar Wi-Fi** no cliente. Se a câmara já for um perfil Wi-Fi guardado, o serviço
   liga-se-lhe sozinho assim que arranca e escreve o resultado no registo.

> **Importante: uma ligação Wi-Fi por câmara.** O LunaBridge associa-se a **um** adaptador
> Wi-Fi (`--if-index`) e mantém permanentemente a sua ligação ao ponto de acesso da câmara. Para isso, use um
> **segundo** adaptador (uma pen Wi-Fi USB) e deixe-o só para a câmara. Quem
> emparelhar a câmara através do único adaptador Wi-Fi do PC perde a internet desse adaptador: o Windows
> não pode estar ao mesmo tempo na sua rede doméstica/de escritório e na rede da câmara no mesmo adaptador.
> Ver [Duas câmaras, dois adaptadores](#two-cameras-two-adapters).

Escolha a câmara na sua aplicação:

| Consumidor | Dispositivo |
| --- | --- |
| Teams, aplicação Câmara, Chrome/Edge | `LunaBridge (Windows virtuelle Kamera)` (Media Foundation) |
| OBS, ffmpeg, aplicações Win32 mais antigas | `LunaBridge Virtual Camera` (DirectShow) |
| OBS (DistroAV), vMix, NDI Studio Monitor | `MACHINENAME (LunaBridge)` — `MACHINENAME (LunaBridge 2)` para a câmara 2 (NDI; requer o runtime NDI gratuito, ver [Saída NDI](#ndi-output)) |

No cliente: **Exportar registos (ZIP)** reúne o registo da GUI, as definições, o estado de ambas as
câmaras, os dados do adaptador/rede e os registos do serviço num único ficheiro para pedidos de suporte.
**Procurar atualizações ao iniciar** (mais *Verificar agora*) obtém novas versões do GitHub, e
**Desinstalar** remove novamente o serviço e a câmara virtual. A opção
**Mover a cabeça em tempo real enquanto o cursor está premido** faz com que o gimbal siga diretamente o cursor —
sem ela, a cabeça só se move quando soltar.

**Bom saber:** o serviço liga-se sozinho ao perfil Wi-Fi guardado da câmara no arranque e repete
a ligação uma vez por minuto enquanto não chegar imagem — por isso a câmara pode ser ligada muito depois do PC.
**Ligar Wi-Fi** no cliente faz o mesmo a pedido, e a **Ajuda** abre um guia de seis passos dentro
da aplicação; funciona no Wi-Fi da câmara, onde não há internet.

Os binários não estão assinados, por isso o SmartScreen avisará uma vez — esperado.
Instruções passo a passo, diagnóstico e desinstalação: [guia de instalação (inglês)](../../packaging/install/README-INSTALL.en.md) · [Alemão](../../packaging/install/README-INSTALL.md).
Manual de utilização completo (da instalação à desinstalação, todas as janelas e mensagens):
[**Manual do Utilizador (PDF)**](../User-Manual.pdf) · [**Manual de instruções (PDF, Alemão)**](../Bedienungsanleitung.pdf) —
ambos vêm no arquivo da versão e junto ao cliente em `help\`.

Recriar o arquivo da versão por si próprio:

```powershell
powershell -ExecutionPolicy Bypass -File packaging\build-release.ps1 -Version 1.2.9
```

## Duas câmaras, dois adaptadores

Cada Luna Ultra recebe **o seu próprio adaptador Wi-Fi** e **o seu próprio serviço**. Ambas as câmaras respondem em
`192.168.42.1` — a única coisa que as distingue é o adaptador (`ifIndex`) ao qual o serviço está
associado.

1. Ligue-se à primeira câmara com o primeiro adaptador, execute `Install.cmd` (câmara 1 → câmara virtual
   `LunaBridge Virtual Camera`).
2. Ligue-se à segunda câmara com o segundo adaptador, depois execute
   [`scripts/install-lunabridge2.ps1`](../../scripts/install-lunabridge2.ps1) **como administrador**
   (câmara 2 → `LunaBridge 2 Virtual Camera`).
3. No cliente LunaBridge, escolha a câmara em cima: a linha **Adaptador Wi-Fi** mostra em que
   rede *essa* câmara está (`WLAN 4 (ifIndex 46)`), para que duas câmaras não sejam confundidas.

Se duas câmaras partilharem um adaptador, o emparelhamento falha ou a ligação de vídeo cai — cada câmara precisa da sua
própria ligação.

## Saída NDI

Cada serviço anuncia também a sua imagem na rede como uma **fonte NDI** — sem software adicional, sem
um segundo fluxo a partir da câmara:

    MACHINENAME (LunaBridge)      câmara 1
    MACHINENAME (LunaBridge 2)    câmara 2

O prefixo do nome da máquina vem do runtime NDI, não do LunaBridge. Requer o runtime NDI
gratuito (NDI 5 ou 6, de ndi.video) na máquina que executa o serviço; sem ele o serviço funciona
inalterado e a linha **NDI:** do cliente indica `runtime not found` — um botão **Transferir runtime do NDI**
junto a essa linha abre a página oficial. Sem nenhum recetor ligado, o
serviço não copia nenhum fotograma e não envia nada — o ring só é lido quando um recetor se liga.
`--no-ndi` desativa a saída, `--ndi-name` renomeia-a (instalador: `-NoNdi`, `-NdiName`). Detalhes:
secção 17 do manual. Os recetores NDI devem procurar na LAN/WLAN normal — não dentro da sub-rede AP isolada
da própria câmara `192.168.42.0/24`.

## Qualidade da imagem (ampliação, descodificação por GPU, nitidez)

Design, medições e o que foi deixado de fora: [`docs/design/upscaling-and-image-quality.md`](../design/upscaling-and-image-quality.md).

A câmara envia 720p por Wi-Fi; o serviço descodifica HEVC e escreve fotogramas NV12 no ring partilhado
que a câmara virtual e o NDI leem. **Como** isso acontece é uma definição do serviço, não um
caminho de código fixo:

| Interruptor do serviço | Valores | Predefinição |
|---|---|---|
| `--upscale` | `off`, `cpu`, `cuda`, `vulkan` | `off` (= comportamento antigo) |
| `--upscale-algo` | `lanczos`, `ewa_lanczos`, `bicubic`, `bilinear`, `spline`, `nearest` | `lanczos` |
| `--hwdec` | `off`, `cuda` | `off` |
| `--sharpen` / `--sharpen-strength` | `off`, `cas`, `unsharp` / `0.1 … 2.0` | `off` / `0.5` |
| `--denoise` | `off`, `hqdn3d` | `off` |
| `--width` / `--height` | geometria publicada (ring, câmara virtual, NDI) | `1280` / `720` |

**Nota prática sobre `--hwdec cuda`:** com a descodificação por hardware, os fotogramas descodificados são copiados de volta
da VRAM para a RAM do sistema (`hwdownload`) antes de chegarem ao ring partilhado `LunaBridgeFrames` e ao NDI. Numa
iGPU fraca, duas câmaras com `--hwdec` significam que esta recópia corre duas vezes no mesmo barramento PCIe — para
720p30, a descodificação puramente por CPU (`off`) pode dar menor carga do barramento e taxas de fotogramas mais estáveis do que `--hwdec`.

Tudo acontece dentro do processo filho ffmpeg (a cadeia `-vf` e as opções de hwaccel). Nenhuma nova
dependência nativa, nenhuma memória de GPU no ring: o ffmpeg continua a escrever exatamente um fotograma NV12 com o
tamanho de destino em `pipe:1`.

**As predefinições reproduzem o comportamento antigo byte a byte.** Um teste unitário compara a lista completa de
argumentos de `VideoPipelineOptions.Default` com a anteriormente fixa no código, para que «nada
selecionado» não possa alterar a imagem de forma silenciosa.

### O que ganha (medido na máquina de desenvolvimento, HEVC 720p → 1080p, tempo de CPU por fotograma)

| Caminho | CPU/fotograma |
|---|---|
| passagem direta 720p (sem ampliação) | ~1.2 ms |
| `scale` CPU bilinear *(o caminho antigo)* | 4.4 ms |
| `scale` CPU lanczos | 5.4 ms |
| CUDA `scale_cuda` lanczos (+ upload/download) | 0.9 ms |
| Descodificação NVDEC + `scale_cuda` | 0.53 ms |
| descodificação por software + lanczos CPU | 8.5 ms |

Duas notas honestas. A ampliação não inventa detalhe — a fonte continua em 720p, e o ganho é *um* bom
passo de ampliação com Lanczos em vez de um segundo, barato, dentro do Teams ou do OBS, mais a nitidez CAS
contra a suavidade que a compressão Wi-Fi deixa para trás. E a saída em 1440p/2160p torna a imagem
maior, não melhor.

### Como alternar

* **No cliente:** *Serviços e ligação → Qualidade da imagem do serviço*, escolha um perfil, **Aplicar**. O botão
  chama `Set-LunaBridgeQuality.ps1`, que reescreve apenas os sinalizadores de qualidade no registo
  do serviço (`sc.exe config`) e reinicia o serviço. O registo da câmara virtual nunca é
  tocado — recriá-lo deixaria entradas duplicadas no Teams e no Zoom. O cartão de estado
  mostra em **Qualidade da imagem:** o que o serviço comunica; um serviço demasiado antigo para conhecer o campo
  não comunica nada e a aplicação di-lo em vez de adivinhar.
* **Num terminal:**
  `powershell -ExecutionPolicy Bypass -File Set-LunaBridgeQuality.ps1 -Upscale cuda -Hwdec cuda -Width 1920 -Height 1080`
  — `-ResetQuality` remove todos os sinalizadores, `-DryRun` apenas imprime, `-NoRestart` escreve sem reiniciar.
* **No momento da instalação ou atualização:** `Install-LunaBridge.ps1` aceita os mesmos interruptores (`-Upscale`,
  `-UpscaleAlgo`, `-Hwdec`, `-Sharpen`, `-SharpenStrength`, `-Denoise`, `-Width`, `-Height`); uma
  atualização sem eles mantém o que o serviço já tinha.

O Windows pede direitos (UAC) para a alteração do perfil, porque o registo do serviço reside em
`HKLM\SYSTEM\CurrentControlSet\Services`. O perfil também aí reside, por isso sobrevive às atualizações e
desaparece com o serviço na desinstalação.

### Porque é que a câmara virtual acompanha

`--width/--height` costumava ser uma armadilha: o ring e o filtro DirectShow estavam fixos em 1280x720, por isso um
ring maior significava que cada fotograma era lido como uma fatia deslocada (escadas diagonais, imagens fantasma, croma
no plano de luma = escala de cinzentos). Tanto o filtro DirectShow como a fonte Media Foundation obtêm agora
a geometria do **cabeçalho do ring** e anunciam exatamente o que o serviço produz, recorrendo
a 1280x720 como alternativa enquanto nenhum ring estiver a funcionar.

## Porque é que isto é possível

A câmara fala o seu próprio protocolo Bluetooth e Wi-Fi. O que este projeto constrói é o
**lado Windows**: um serviço em segundo plano que detém a ligação à câmara e um dispositivo de câmara virtual
que a consome.

## Arquitetura

```
[Luna Ultra] --BLE (BE80/81/82)--> [Serviço controlador]   despertar / emparelhar / desencriptar credenciais Wi-Fi
[Luna Ultra] --Wi-Fi AP 192.168.42.x--> [Serviço controlador]  TCP 6666: handshake UCD2 + ao vivo
                                          |
                                demux UCD2 -> unidades de acesso HEVC Annex-B
                                          |
                                descodificar (filho ffmpeg: CPU ou NVDEC) -> fotogramas NV12,
                                ampliação Lanczos opcional + nitidez CAS (ver «Qualidade da imagem»)
                                          |
                                buffer circular de memória partilhada  <----+
                                                                 |
[OBS / Zoom / Chrome] --enumerate--> [Filtro DirectShow DLL]  lê fotogramas, apresenta um dispositivo de captura
```

* **Serviço controlador** — o produtor. Detém a ligação rádio, faz o handshake
  UCD2, faz o demux dos fotogramas de média tipo 1, descodifica e escreve fotogramas num
  ring partilhado.
* **Filtro de câmara virtual** — um filtro de origem DirectShow fino registado com
  `regsvr32`. É executado dentro do processo da aplicação consumidora e lê fotogramas do
  ring. É o mesmo modelo que a OBS Virtual Camera usa, e é por isso que
  a câmara aparece em todos os consumidores DirectShow.
* **Pipeline de vídeo** — o passo de descodificação é um processo filho ffmpeg, configurado por
  `VideoPipelineOptions` (`src/LunaBridge.Core/Video/`). Os seus sinalizadores são definições do serviço
  (`--upscale`, `--hwdec`, `--sharpen`, `--denoise`, `--width/--height`); as predefinições são o
  pipeline anteriormente fixo no código, verificado por um teste unitário. O cliente alterna-os em
  *Serviços e ligação → Qualidade da imagem do serviço* através de `Set-LunaBridgeQuality.ps1`.

**Rede:** um **segundo adaptador Wi-Fi dedicado** liga-se ao AP da câmara e
transporta uma rota `192.168.42.0/24`, para que o adaptador principal mantenha a internet/LAN.

## Estado

| Fase | Âmbito | Estado |
| --- | --- | --- |
| 0 | Codec UCD2, checksum, servidor de câmara simulado, testes de protocolo | ✅ concluído |
| 1 | Bootstrap BLE (despertar, handshake P-256/AES-GCM, credenciais Wi-Fi) | ✅ verificado (câmara real) |
| 2 | Ligação Wi-Fi no 2.º adaptador + sessão TCP | ✅ verificado (câmara real) |
| 3 | Início ao vivo, demux HEVC, verificação contra a câmara real | ✅ verificado (câmara real) |
| 4 | Descodificação para fotogramas, ring em memória partilhada | ✅ verificado (câmara real, 720p30) |
| 5 | Filtro de câmara virtual DirectShow | ✅ verificado (câmara real, captura ffmpeg) |
| 6 | Empacotamento do serviço, configuração, canal de controlo | ✅ serviço Windows instalado, 720p30 ao vivo |
| 7 | Reformulação da GUI, início ao vivo automático na ligação, controlos do gimbal, instalador | ✅ concluído (pacote 0.1.0 lançado) |
| 8 | Segunda câmara (um serviço por adaptador), exportação de registos (ZIP), atualização automática, desinstalação a partir da GUI, controlo em tempo real | ✅ concluído (pacote 1.1.0) |
| 9 | Ligação Wi-Fi automática no arranque do serviço, botão de reconexão Wi-Fi, ajuda na aplicação, manuais em PDF no arquivo | ✅ concluído (1.1.5) |
| 10 | Repetir a ligação Wi-Fi a cada minuto enquanto não chegar imagem (a câmara pode ser ligada mais tarde) | ✅ concluído (1.1.6) |
| 11 | Corrupção da imagem a partir da câmara virtual: o serviço amplia para o tamanho do ring, o filtro verifica o cabeçalho do ring e devolve preto em vez de uma imagem deslocada | ✅ concluído (1.1.7) |
| 12 | A paralisação resolve-se sozinha: sem fotogramas durante minutos, o serviço reconstrói a sessão por si próprio | ✅ concluído (1.1.8) |
| 13 | Instalador: `-WlanSsid` com espaços já não quebra a câmara 1, e `--if-index` sobrevive ao registo do serviço | ✅ concluído (1.1.9) |
| 14 | Ampliação para o ring com preservação da relação de aspeto (barras pretas em vez de uma imagem esticada) | ✅ concluído (1.1.10) |
| 15 | O emparelhamento BLE conclui em vez de abortar com `erro` | ✅ concluído (1.1.11) |
| 16 | A associação do adaptador sobrevive a um reinício (GUID de interface em vez do número do adaptador) | ✅ concluído (1.1.12) |
| 17 | Barra de zoom e escolha de objetiva (grande angular 1–15×, tele 4.5–22.5×), janela de teleobjetiva | ✅ concluído (1.1.13) |
| 18 | Controlo da câmara a partir do PC: gravação, deep tracking, pré-visualização ao vivo na aplicação, e o nome do ficheiro de uma gravação | ✅ concluído (1.1.14) |
| 19 | A câmara virtual sobrevive a um reinício do serviço (o ring obsoleto é substituído em vez de o dispositivo ficar morto) | ✅ concluído (1.1.15) |
| 20 | Saída NDI: cada serviço anuncia a sua imagem como a sua própria fonte NDI (OBS/DistroAV, vMix) | ✅ concluído (1.1.15) |
| 21 | Qualidade da imagem no serviço: `--upscale`/`--hwdec`/`--sharpen`/`--denoise`, geometria a partir do cabeçalho do ring, perfis no cliente | ✅ concluído (1.2.3) |
| 22 | Controlo de estúdio: seis presets PTZ (cliente, `Ctrl+1`–`Ctrl+6`, `/api/preset/*`), `--flip`/`--mirror`, gravação e fotogramas de tally NDI | ✅ concluído (1.2.4) |
| 23 | Telemetria de hardware: bateria, funcionamento na corrente, espaço do cartão, tempo de gravação restante e temperatura na linha de estado e em `/api/status` | ✅ concluído (1.2.4) |
| 24 | Associação do adaptador, segunda ronda: a ligação volta a resolver o GUID de interface antes de **todas** as tentativas de ligação (medido em 2026-12-05: o mesmo dongle passou do ifIndex 19 para 20, ligação morta até o serviço reiniciar); um `--if-index` sem adaptador Wi-Fi é rejeitado em vez de morrer com «An invalid argument» | ✅ concluído (1.2.4) |
| 25 | Associação de perfil no assistente de configuração: **Associar o perfil apenas a este adaptador** escreve o perfil Wi-Fi da câmara exclusivamente no adaptador selecionado (`interface=`, `user=all`, `autoSwitch=false`) e remove-o de todos os outros adaptadores sem fios (medido em 2026-12-05: o adaptador de internet fica depois sem perfil Luna, ambos os fluxos de volta a 30 fps) | ✅ concluído (1.2.4) |
| 26 | Os adaptadores virtuais Wi-Fi Direct já não são oferecidos na lista de adaptadores (reportam-se como sem fios, mas nunca podem transportar um perfil), e a associação de perfil limpa em relação ao adaptador **selecionado** em vez do GUID armazenado — caso contrário, o adaptador anteriormente associado mantinha o perfil da câmara | ✅ concluído (1.2.4) |
| 27 | Os interruptores de geometria atuam no seu próprio botão **Aplicar geometria** (antes não escreviam nada até se premir o Aplicar do bloco de qualidade, o que parecia «sem função»), e um slot de preset com nome já não fecha o cliente (um `{}` num padrão de formato lançava exceção ao desenhar) | ✅ concluído (1.2.5) |
| 28 | Navegador de clipes: o botão **Gravações…** lista os vídeos no cartão de memória da câmara (`GET_FILE_LIST` cmd 13 através da sessão do serviço **em execução**, `.mp4` + `.lrv` fundidos numa gravação), obtém o tamanho através de um cabeçalho de intervalo (`HEAD` responde `405`), transfere um após outro através do serviço de ficheiros da câmara e deixa um ficheiro abortado como `.part` em vez de fazer passar meio MP4 por completo (medido em 2026-12-06: 53.4 MB byte a byte, `cmd 38` ficou silencioso → data a partir do nome do ficheiro) | ✅ concluído (1.2.6) |
| 29 | Patrulha e desvio de seguimento: movimento suave entre dois slots de presets (passos de 100 ms a partir do tempo realmente decorrido, uma pausa forçada é descartada, a patrulha para em qualquer movimento manual e quando o seguimento é ativado) mais um desvio de enquadramento em **frações da imagem** (±0.45) durante o deep tracking (`/api/patrol/*`, `Patrol`/`TrackingOffset` em `/api/status`) | 🟡 patrulha medida contra a câmara (2026-12-06: a cabeça desloca-se de forma estável 0 ↔ 47° em ~9 s = 6°/s, 3 s de permanência em cada extremo, um ciclo de 22 s, `/api/patrol/start` e `/stop` ambos `200`) — o desvio de seguimento foi **reformulado na 1.2.8**: o ponto já não é seguido por um ciclo de ângulo do lado do cliente (que tremia) mas definido na própria câmara (`cmd 244 SET_PRESET_COMPOSITION`, um ponto para o **centro** da pessoa mais o marcador da aplicação `0.0591 × 0.1051`), que depois o mantém com o seu próprio ciclo; nove posições fixas como a aplicação, controlos livres em frações da imagem; medido no dispositivo em 2026-12-07 (alvo `0.267/0.447` → centro do motivo `0.295/0.454`, linha superior limitada à borda da imagem para uma pessoa alta) (1.2.8) |
| 30 | Repetição instantânea no PC: os últimos segundos ficam na memória do serviço e são escritos num clipe com o premir de um botão (`--replay-seconds`, botão **Guardar replay** ou `Ctrl+Shift+R`, `POST /api/replay/save`, `Replay` em `/api/status`); remux para MP4/hvc1 sem recodificação | ✅ acionada contra a câmara (2026-12-06, `--replay-seconds 15`): o clipe contém 14.95 s / 448 fotogramas e descodifica sem erros (hvc1, 1280×720, 29.97 fps); ao fazê-lo, revelou uma falha na lógica do buffer, agora corrigida — `Take()` começava no keyframe mais recente em vez do mais antigo dentro da janela, por isso o clipe só continha 0.0 s / 1.3 s (1.2.8) |

| 31 | Interface: três disposições (**Assistente** — três botões grandes à frente, o resto em *Mais* —, **Cockpit** — o painel completo com separadores câmara/imagem/diagnóstico/registo —, **Studio** — controlo à esquerda, pré-visualização grande à direita), um **esquema de cores** (sistema/claro/escuro, barras de título escuras, aplicado antes da primeira janela) e **Repor predefinições** em todas as janelas de definições (apenas os campos dessa janela, a ligação à câmara mantida, escrito só ao premir *Guardar*) | ✅ concluído (1.2.8) |
| 32 | Acoplamento e associação WLAN: após o emparelhamento, o perfil WLAN do Windows da câmara é associado a **exatamente um** adaptador e removido de todos os outros; um perfil de câmara alheio no adaptador de destino é comunicado em vez de usado silenciosamente (ambas as câmaras são `192.168.42.1`, só o adaptador as distingue); o êxito é decidido ao reler o armazenamento de perfis, porque o netsh comunica «com êxito» mesmo quando nada foi guardado. Com isso foram corrigidas duas falhas de interface: mudar de câmara volta a associar a pré-visualização (antes, a câmara anterior continuava a pintar na imagem partilhada enquanto a nova ainda não tinha estado — a imagem da câmara 2 no perfil da câmara 1 enquanto o seu serviço estava em baixo), e a **Exportação de registos** está agora também no rodapé junto a *Procurar atualizações* e *Desinstalar* (acessível nas três disposições) | ✅ concluído (1.2.9) |

As fases 0–5 estão verificadas contra uma Luna Ultra real: bootstrap BLE e ligação Wi-Fi no
hardware real, depois demux HEVC ao vivo, descodificação (720p30) para o
ring partilhado e uma captura ffmpeg a partir da câmara virtual DirectShow.

**Várias câmaras funcionam:** cada uma com o seu próprio serviço no seu próprio adaptador — ver
[Duas câmaras, dois adaptadores](#two-cameras-two-adapters); conceção em
[`docs/design/multi-camera-and-cross-platform.md`](../design/multi-camera-and-cross-platform.md).

## Quando a imagem chega torta ou sem cor

Degraus diagonais, fantasmas deslocados várias vezes, escala de cinzentos com um tom de cor: isto não é um problema de formato
do OBS, e a caixa de diálogo de propriedades da câmara não o pode corrigir. A causa é um **desencontro de geometria
entre o ring e quem o lê**: um leitor que assume outro tamanho (ou passo de linha) do que o ring
realmente escreve lê cada fotograma como uma fatia errada.

Desde a correção da ampliação:

- o ffmpeg amplia o fluxo **preservando a relação de aspeto** para o tamanho do ring
  (`-vf scale=W:H:force_original_aspect_ratio=decrease,pad=W:H:(ow-iw)/2:(oh-ih)/2`), para que a imagem se mantenha
  correta mesmo quando a câmara entrega outra coisa. Um fluxo que não seja 16:9 recebe **barras pretas**
  preenchidas; até à 1.1.8 era esticado em vez disso (imagem distorcida, comunicado em 1 Dec 2026). A nitidez
  segue o tamanho do fluxo; o serviço registra um `Hinweis` com ambos os tamanhos e a direção das barras na primeira
  vez que diferem.
- O filtro lê o cabeçalho do ring e, desde a 1.2.1, anuncia **exatamente o tamanho que o ring escreve**
  (recorrendo a 1280×720 enquanto nenhum ring estiver em execução). Se o cabeçalho ainda não corresponder ao que o filtro
  oferece, devolve **preto** e registra o motivo em vez de mostrar uma imagem deslocada. Um tamanho alterado
  via `--width/--height` tem, por isso, efeito sem reinstalar a câmara.

Verificar na máquina do testador:

```powershell
Select-String -Path C:\ProgramData\LunaBridge\service.log -Pattern 'geometry=|WARNUNG' | Select-Object -Last 5
Get-CimInstance Win32_Process -Filter "Name='lunabridge-service.exe'" | Select-Object ProcessId,SessionId,CommandLine
```

Dois processos `lunabridge-service.exe` (um na sessão 0 como serviço, outro iniciado à mão na
sessão 1) escrevem no mesmo ring e produzem fotogramas rasgados com faixas deslocadas — isso não é um
problema de geometria, mas uma operação dupla.

## Compilar e testar

```bash
dotnet build
dotnet test          # 574 testes, incl. uma ida e volta HEVC real verificada com ffprobe
```

## Higiene da sessão (porque é que o gimbal se mantém acordado)

A cabeça estaciona - aponta para baixo, imagem plana/cinzenta - sempre que nada
a segura: é o estado de standby da câmara, e no firmware atual um simples início ao vivo já não
a desdobra. Por isso o serviço

* envia **cmd 118 `{1:5}`** antes de cada início ao vivo (de novo após cada reconexão), e
  nunca envia **118 `{1:1}`**, que é o sinal «dobrar para álbum» da aplicação;
* deteta o estado estacionado a partir dos próprios fotogramas descodificados: `ParkedFrameDetector` observa
  a dispersão de luma e, após ~50 fotogramas planos, volta a despertar a cabeça e reinicia o ao vivo
  (limitado a uma tentativa por cada 15 s; `--no-rewake` desliga-o);
* envia **cmd 2** (parar ao vivo) num encerramento limpo, tal como a aplicação deixa uma sessão.

A câmara ainda estaciona pelo seu próprio temporizador **Desligar automaticamente** quando nenhuma sessão estiver em execução -
defina-o para *Nunca* no dispositivo se a cabeça tiver de ficar de fora.

## Executar a câmara simulada (sem hardware)

```bash
dotnet run --project src/LunaBridge.Mock.Cli -- --port 6666 --loop
# alimentar um fluxo elementar real e dividi-lo em unidades de acesso:
dotnet run --project src/LunaBridge.Mock.Cli -- --port 6666 --hevc tests/LunaBridge.Core.Tests/TestData/preview.hevc
```

## Executar a câmara virtual (sem hardware)

```bash
# 1. câmara simulada: repetir o fixture HEVC como unidades de acesso UCD2
dotnet run --project src/LunaBridge.Mock.Cli -- --port 6666 --loop \
    --hevc tests/LunaBridge.Core.Tests/TestData/preview.hevc

# 2. produtor: ligação à câmara -> demux HEVC -> descodificação -> ring NV12 em memória partilhada
dotnet run --project src/LunaBridge.Service -- --ip 127.0.0.1 --seconds 0

# 3. compilar + registar o filtro (por utilizador, sem necessidade de administrador)
native/LunaBridge.VirtualCam/build.bat
native/LunaBridge.VirtualCam/register-user.bat <path-to-ax printed by build>

# 4. consumi-lo
ffmpeg -f dshow -list_options true -i "video=LunaBridge Virtual Camera"
ffmpeg -f dshow -i "video=LunaBridge Virtual Camera" -frames:v 1 out.png
```

O filtro lê o ring (`LunaBridgeFrames`) e repete o fotograma mais recente a
25 fps; sem produtor em execução, entrega preto em vez de bloquear o grafo.
Contrato entre os dois lados: `[0..4096) header + slots × (stride × height × 3/2)`
bytes, magic `'LBR1'` — `src/LunaBridge.Core/Video/FrameRing.cs` e a
estrutura `RingHeader` no filtro têm de se manter sincronizados.

**Matriz de consumidores (o que realmente vê o dispositivo):** ffmpeg/DirectShow ✅ verificado.
Os consumidores apenas Media Foundation (Chrome, Câmara do Windows 11) não veem um
filtro só DirectShow — é para isso que serve o caminho de câmara virtual MF.

## Estrutura

```
src/LunaBridge.Core/      codec UCD2, checksum, protobuf, Annex-B, tipos de protocolo
src/LunaBridge.Mock/      servidor Luna Ultra falso (UCD2 + streaming de média)
src/LunaBridge.Mock.Cli/  mock executável
src/LunaBridge.Probe/     CLI de arranque: sondar uma câmara real (TCP 6666, captura ao vivo)
src/LunaBridge.Service/   serviço Windows: ligação à câmara, descodificação, ring de fotogramas, pipe de controlo
src/LunaBridge.Client/    aplicação de controlo WPF (estado, ao vivo, gimbal)
native/                   filtro de câmara virtual DirectShow (C++) + fonte Media Foundation
packaging/install/        instalador, atualizador, Set-LunaBridgeQuality.ps1 (qualidade de imagem do serviço)
tests/LunaBridge.Core.Tests/
scripts/                  ajudantes de instalação/desinstalação (serviços, arranque automático)
```

## Créditos

Conhecimento do protocolo e referências públicas:

* [`diamondfsd/luna-ai-cut`](https://github.com/diamondfsd/luna-ai-cut) — codec BLE/TCP, handshake P-256 + AES-GCM (MIT).
* [`erik-sutton95/OpenInstaCine`](https://github.com/erik-sutton95/OpenInstaCine) — manual do protocolo, documentação de live-view e de média (Apache-2.0).
* [`Ripwords/insta360-luna-ultra-desktop`](https://github.com/Ripwords/insta360-luna-ultra-desktop) — IDs de comando e capturas medidos.
* [`iliakonnov/insta360-nas`](https://github.com/iliakonnov/insta360-nas) — esquema protobuf da comunidade.

## Suporte

O LunaBridge é gratuito e continuará gratuito. Se lhe poupou um telefone pelo meio, pode
pagar-me um café — é isso que mantém o trabalho no protocolo a avançar:

[![Buy Me a Coffee](https://img.shields.io/badge/Buy%20Me%20a%20Coffee-captrauti-FFDD00?logo=buy-me-a-coffee&logoColor=black)](https://buymeacoffee.com/captrauti)

## Licença

Apache-2.0 — ver [LICENSE](../../LICENSE). Copyright 2026 CaptRauti.
