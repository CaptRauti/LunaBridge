# LunaBridge — Manual do utilizador

[Български](USER-MANUAL.bg.md) | [Hrvatski](USER-MANUAL.hr.md) | [Čeština](USER-MANUAL.cs.md) | [Dansk](USER-MANUAL.da.md) | [Nederlands](USER-MANUAL.nl.md) | [English](USER-MANUAL.md) | [Eesti](USER-MANUAL.et.md) | [Suomi](USER-MANUAL.fi.md) | [Français](USER-MANUAL.fr.md) | [Deutsch](BEDIENUNGSANLEITUNG.md) | [Ελληνικά](USER-MANUAL.el.md) | [Magyar](USER-MANUAL.hu.md) | [Gaeilge](USER-MANUAL.ga.md) | [Italiano](USER-MANUAL.it.md) | [Latviešu](USER-MANUAL.lv.md) | [Lietuvių](USER-MANUAL.lt.md) | [Malti](USER-MANUAL.mt.md) | [Polski](USER-MANUAL.pl.md) | [**Português**](USER-MANUAL.pt.md) | [Română](USER-MANUAL.ro.md) | [Slovenčina](USER-MANUAL.sk.md) | [Slovenščina](USER-MANUAL.sl.md) | [Español](USER-MANUAL.es.md) | [Svenska](USER-MANUAL.sv.md)

**Studio 1.3.0** — Escolha um dos seis estilos integrados ou importe um ficheiro .cube. Ajuste a intensidade (0–100 %) e aplique o estilo à câmara virtual e à saída NDI.

Escolha um estilo, desative a comparação e clique em «Apply to virtual camera and NDI». Para editar o estilo, clique em «Disable output and edit». O estilo mantém-se ativo nas saídas até o serviço ser reiniciado. As ferramentas de monitorização só aparecem na pré-visualização.

Este manual cobre **todo o percurso desde a instalação até à imagem a funcionar**: emparelhar a câmara,
ligar-se à sua Wi-Fi, enviar a imagem para o OBS/Teams, mover a cabeça, uma segunda câmara,
a atualização automática, a resolução de problemas e a desinstalação. Aplica-se ao LunaBridge **1.1.5** e mais recente.

* Cópia para impressão: `User-Manual.pdf` (vem no ZIP ao lado deste ficheiro)
* Guia de instalação breve: [`packaging/install/README-INSTALL.en.md`](../packaging/install/README-INSTALL.en.md)
* Arquitetura e estado da fase: [`README.md`](../README.md)

---

## 1. O que é o LunaBridge

A **Insta360 Luna Ultra** envia a sua imagem ao vivo como um fluxo HEVC através da **sua própria Wi-Fi**
(`192.168.42.1`, TCP `6666`). O LunaBridge recebe esse fluxo num **segundo adaptador Wi-Fi**,
descodifica-o na GPU e publica-o como **câmara virtual**.

| Caminho da câmara | Nome apresentado às aplicações | destinado a |
|---|---|---|
| **Media Foundation** | `LunaBridge (Windows virtuelle Kamera)` | Teams, Windows Camera, Chrome/Edge, Windows Studio |
| **DirectShow** | `LunaBridge Virtual Camera` | OBS, VLC, ffmpeg, aplicações Win32 mais antigas |

Ambos os caminhos mostram a mesma imagem. Escolha o dispositivo que a aplicação oferecer.

Estão envolvidos dois programas:

* **Serviço do Windows** (`lunabridge-service.exe`) — detém a ligação à câmara de forma permanente. É executado sem um
  utilizador com sessão iniciada e arranca automaticamente no arranque.
* **Interface de controlo** (`LunaBridge.Client`) — estado, emparelhamento, controlos da cabeça, registos, atualizações. Pode fechar
  a janela em qualquer altura — **a imagem mantém-se**, porque o serviço continua em execução.

---

## 2. Requisitos

| | |
|---|---|
| SO | Windows 10 **2004 ou mais recente** (build 19041) ou Windows 11, 64 bits |
| Disco | ~1 GB livres em `C:` (programa, ffmpeg, runtime) |
| Direitos | **Administrador apenas para a instalação** (serviço + câmara virtual) |
| Wi-Fi | **dois** adaptadores Wi-Fi — ver a nota abaixo |
| .NET | **não necessário** — as aplicações trazem o seu runtime |

> **Importante: um adaptador Wi-Fi por câmara.** O LunaBridge liga-se a **um** adaptador (`--if-guid`,
> com `--if-index` como alternativa) e mantém permanentemente a sua ligação ao AP da câmara. Use um
> **segundo** adaptador (pen Wi-Fi USB) e deixe-o apenas para a câmara. Se emparelhar a câmara através
> do único adaptador Wi-Fi do PC, esse adaptador perde a internet — o Windows não pode estar ao mesmo tempo na
> rede doméstica/de escritório e na rede da câmara.
>
> **A ligação segue o GUID da interface do adaptador, não o seu número.** O Windows atribui o número
> (`--if-index`) de novo a cada arranque — após um reinício, uma reinstalação de controlador ou a religação da pen
> USB, o mesmo adaptador pode subitamente ter outro, e o serviço já não o encontra
> (« kein Adapter mit ifIndex … », a imagem fica preta). O GUID não muda. O instalador
> escreve por isso ambos no serviço; uma instalação mais antiga que só conhece `--if-index` é
> atualizada por si própria na execução seguinte.

---

## 3. Instalação

1. Transfira `LunaBridge-<version>-win-x64.zip` da
   [página de versões](https://github.com/CaptRauti/LunaBridge/releases/latest).
2. Descompacte para uma pasta **permanente**, p. ex. `C:\Tools\LunaBridge-1.1.5`
   (não para `Temp` — as informações de desinstalação apontam para lá).
3. Faça duplo clique em **`Install.cmd`** e confirme o pedido do **UAC**.

O instalador verifica o pacote (SHA256), copia os ficheiros para `C:\ProgramData\LunaBridge`
(subpastas `app`, `client`, `bin`; as definições e os registos também ficam lá), regista o serviço
do Windows e a câmara virtual, e cria atalhos no menu Iniciar e no ambiente de trabalho. Aparece também uma
entrada em **Aplicações e funcionalidades**. Não há um segundo local: o programa é executado inteiramente a partir de
`C:\ProgramData\LunaBridge`, e os atalhos apontam igualmente para lá.

> **SmartScreen.** Os binários não estão assinados (sem certificado de assinatura de código). O Windows comunica um
> « publicador desconhecido » no primeiro arranque → **Mais informações → Executar mesmo assim**. Isto é esperado.

O instalador é bilingue (alemão/inglês, seguindo o idioma de visualização do Windows) e repetível:
**instalar de novo a partir do ZIP é o caminho de atualização** (ver §12).

---

## 4. Primeira execução

Ordem: **adaptador → emparelhamento → ligação → imagem**. A imagem aparece assim que a ligação estiver estabelecida.

### 4.1 Escolher a placa Wi-Fi para a câmara

1. Ligue a câmara (bateria, não apenas alimentação).
2. Inicie o **LunaBridge Client** (menu Iniciar) → **Definições…**
3. No bloco **« Adaptador Wi-Fi para a ligação à câmara »** escolha o **segundo** adaptador.
   « Mostrar apenas adaptadores sem fios » oculta LAN/Bluetooth, « Recarregar » volta a ler a lista.
4. **Guardar**. A linha **Adaptador Wi-Fi** da janela principal mostra agora o adaptador escolhido, incluindo o seu
   `ifIndex` — essa é a associação « esta câmara está neste adaptador ».

Na parte inferior da mesma janela, **Idioma** muda a interface (alemão/inglês); a alteração
só tem efeito depois de reabrir a janela.

Sem uma placa Wi-Fi escolhida nada fica ligado: a linha de estado mantém-se em
« (nenhum adaptador Wi-Fi selecionado — abrir as definições) ».

### 4.2 Emparelhar a câmara (Bluetooth LE)

Em **Definições**, bloco **« Câmara e emparelhamento (Bluetooth LE) »**:

| Campo/botão | Significado |
|---|---|
| **Nome BLE** | opcional. A câmara anuncia apenas o fim do seu número de série, p. ex. `9SVKRS`. Deixar vazio = é escolhido o dispositivo mais forte que oferece o serviço `BE80` e verificado através das suas informações de dispositivo. |
| **SSID da câmara** | nome da Wi-Fi da câmara, p. ex. `Luna Ultra 9SVKRS.OSC`. Definido durante o emparelhamento. |
| **Iniciar emparelhamento** | encontra a câmara por BLE e lê dela o **SSID e a palavra-passe da Wi-Fi**, guardando ambos. |
| **Cancelar** | cancela uma tentativa de emparelhamento em curso. |
| **Simulação (sem câmara)** | execução de teste sem rádio — apenas para resolução de problemas. |

**A câmara pede aprovação no seu próprio ecrã — confirme aí.** O registo de emparelhamento mostra então, p. ex.,
`Emparelhado: … · S/N … · Wi-Fi «Luna Ultra …OSC» (palavra-passe lida, 12 caracteres)`. A palavra-passe é guardada
nas definições e **não** é escrita no registo.

### 4.3 Ligar

1. Na janela principal prima **Ligar** (acontece automaticamente no arranque).
2. Se a Wi-Fi da câmara ainda não estiver ligada, **o serviço liga-se-lhe sozinho no arranque** (ver §7) —
   ou prima **Ligar Wi-Fi**.
3. **Canal de controlo: ligado (pipe '…')** e **Imagem: em execução … fps** confirmam o funcionamento.
4. Selecione a câmara virtual no OBS/Teams/Chrome (§1) — a imagem está lá.

---

## 5. A janela principal

A janela pode ser organizada de três formas em **Interface**, no cabeçalho — **Assistente**, **Cockpit**
e **Studio** (todas as três oferecem as mesmas funções; §25 percorre-as). Ao lado, o seletor do **esquema de**
cores alterna entre **Igual ao Windows** / **Claro** / **Escuro** e repinta as barras de título do Windows
juntamente com a janela.

O resto deste capítulo descreve a disposição **Cockpit**. O seu conteúdo reparte-se por quatro separadores —
o separador **Câmara** contém os controlos da câmara (estado, imagem, gravação, seguimento e cabeça), o
separador **Imagem** as definições de imagem (§18), o separador **Diagnóstico** o estado da imagem e do
fluxo, e o separador **Registo** o registo. Os campos do serviço e da ligação ficam num grupo recolhível
próprio **abaixo dos separadores** (na disposição **Assistente** tudo, exceto os três grandes
botões, está sob *Mais*).

### A disposição Assistente

O **Assistente** coloca em primeiro plano as três ações mais frequentes:

| Botão | Subtítulo |
|---|---|
| **Iniciar gravação** (ou **Parar gravação**, enquanto decorre) | *para o cartão da câmara* / *a decorrer — parar aqui* |
| **Guardar os últimos segundos** | *repetição instantânea da imagem ao vivo* |
| **Alinhar a cabeça** | *centrar, acordar ou chamar um preset* |

Acima delas, uma linha de estado acompanha a câmara — `A verificar a câmara …`, `A câmara <name> está pronta — a imagem está a funcionar a <n> fps.`, `A câmara <name> está ligada — a imagem ainda está pendente.` ou
`Camera <name> is not connected — "Connect Wi-Fi" is under "More".` Tudo o resto — cabeça, presets,
caminho da imagem, ligação, diagnóstico e o registo — está recolhido sob o expansor **Mais — cabeça,
presets, caminho da imagem, ligação, diagnóstico**. O **Cockpit** é a disposição que o resto deste
capítulo descreve; o **Studio** coloca os controlos à esquerda e uma grande pré-visualização à direita.

### Estado

| Linha | Significado |
|---|---|
| **Serviço** | estado do serviço: `Serviço do Windows em execução` / `Serviço do Windows parado` / `a iniciar o serviço do Windows …` / `a parar o serviço do Windows …` / `sem serviço do Windows (compilação de desenvolvimento)` |
| **Canal de controlo** | a ligação desta janela ao serviço: `ligado (pipe '…')` ou `não ligado — inicie o serviço e depois clique em Ligar` |
| **Imagem** | tamanho do ring, cadência de imagens e fotogramas escritos do caminho de câmara ativo (`Ring 3×720 · @ 30 fps · 1234 frames written`) |
| **Ângulo da cabeça** | última posição lida da cabeça (`roll 0,0° · pitch 0,0° · yaw 0,0°`); antes do primeiro « Ler ângulos » indica `(not in status — query with "Read angles")` |
| **Adaptador Wi-Fi** | o adaptador vinculado + `ifIndex` — é isto que distingue duas câmaras; sem seleção `(nenhum adaptador Wi-Fi selecionado — abrir as definições)` |
| **Câmara** | câmara emparelhada (nome/número de série) ou `(não emparelhado)` |
| **NDI** | estado da saída NDI: `ativo (1 receiver)` / `ativo (waiting for receivers)` / `off` / `runtime not found` / `desconhecido`. Enquanto o runtime faltar, um botão **Transferir runtime do NDI** ao lado da linha abre a página oficial (ndi.video). Detalhes: §17. |
| **Hardware** | o que a **própria câmara** comunica: `bateria 99 % · SD free 100 GB of 128 GB · can record 1:30 · camera 38 °C`. Só são mostrados valores comunicados — se a câmara ainda não enviou nada, é indicado `ainda nenhuma informação da câmara` em vez de um 0. A linha fica **laranja** com uma bateria abaixo de 15 %, um cartão quase cheio ou uma temperatura do sensor elevada (uma gravação é vermelha, um aviso é laranja — não os confunda). Os mesmos valores aparecem em `GET /api/status` enquanto o endpoint de controlo local estiver ligado. Detalhes: §20. |
| **Qualidade da imagem** | o que o serviço **realmente** calcula: `off`, ou p. ex. `upscale=cuda(lanczos)+hwdec=cuda+sharpen=cas`. Os indicadores residem no registo do serviço e só o serviço os conhece — a aplicação apenas os espelha aqui. Um serviço demasiado antigo para conhecer o campo comunica `desconhecido (serviço mais antigo)` em vez de uma linha adivinhada. Detalhes: §18. |

### Vídeo

* **Devolver ecrã** — devolve o ecrã à câmara; a imagem ao vivo pausa.
* **Recuperar imagem** — repõe a imagem ao vivo depois de o ecrã ter sido devolvido.
* Nota na janela: o ecrã da câmara e a imagem ao vivo excluem-se mutuamente na compilação
  atual do LunaBridge. Se **ambos ao mesmo tempo** são possíveis é um **ponto de verificação em aberto** desta fase
  do projeto (a aplicação Android da câmara consegue ambos; para o LunaBridge ainda não foi medido). Detalhes: §9.

### Gravação e seguimento

| Elemento | Efeito |
|---|---|
| **Iniciar gravação** / **Parar gravação** | gravação **na câmara** com as definições aí feitas — a imagem ao vivo continua. A linha **Gravação:** mostra `pronto`, `gravação <name>, <n> s` (lâmpada vermelha) e, após a paragem, `Gravação guardada: <path>` — esse caminho está **na câmara**, não no PC. |
| **Iniciar Deep Tracking** / **Parar Deep Tracking** | como um toque no joystick da câmara: a câmara procura o motivo sozinha e segue-o. A linha **Deep Tracking:** mostra `off` ou `ativo <values>`. |

### Pré-visualização ao vivo na aplicação

* **Mostrar pré-visualização** apresenta a imagem da câmara **dentro da janela** (os mesmos fotogramas que no OBS, mas
  sem enviar nada para fora). A pré-visualização lê a mesma memória de imagem que a câmara virtual,
  razão pela qual o fluxo, a pré-visualização e a gravação funcionam ao mesmo tempo; o retângulo seguido é desenhado por cima
  a vermelho. Sem imagem, indica `ainda sem memória de imagem do serviço`.

Gravação, Deep Tracking e pré-visualização em detalhe: §10.

### Serviços e ligação (serviço, ligação, qualidade de imagem, geometria)

Estes botões e campos encontram-se nas disposições **Cockpit** e **Studio**, no grupo recolhível
**Serviços e ligação — serviço, ligação, qualidade de imagem, geometria** abaixo dos separadores; na
disposição **Assistente** estão sob *Mais*. O separador **Diagnóstico** ao lado mostra o estado da
imagem e do fluxo.

| Botão/campo | Efeito |
|---|---|
| **IP da câmara** | predefinição `192.168.42.1` — altere apenas se a câmara responder noutro endereço. |
| **Ligar** | liga esta janela ao serviço em execução (automático no arranque). |
| **Ligar Wi-Fi** | repõe o adaptador desta câmara na Wi-Fi da câmara sem abrir as definições de Wi-Fi do Windows (utiliza o perfil do Windows guardado). O serviço já tenta isto no arranque — o botão destina-se a uma ligação que caiu mais tarde. |
| **Iniciar serviço** / **Parar serviço** | inicia/para o serviço do Windows (o arranque pode exigir direitos de administrador). Se já estiver em execução, nada acontece. |
| **Reiniciar imagem** | primeiros socorros quando a imagem encrava. |
| **Parar imagem** | termina a transmissão ao vivo de forma limpa — a câmara recupera o seu ecrã. |
| **Qualidade da imagem do serviço** | uma lista pendente de perfis predefinidos (720p como antes, 1080p Lanczos, com/sem nitidez CAS, com/sem GPU, 1440p) mais o botão **Aplicar**. A lista é ajustada ao estado **real** do serviço: só quando o pipeline *e* o tamanho da imagem correspondem exatamente a um perfil é que ele fica pré-selecionado; caso contrário nada fica selecionado e a linha abaixo indica o que o serviço comunica — um perfil erradamente pré-selecionado seria uma afirmação sobre uma definição que não está em execução. **Aplicar** pede direitos de administrador (UAC), reinicia o serviço (a imagem cai durante alguns segundos) e só está disponível para a versão **instalada**. Detalhes: §18. |

**Uma instância por câmara.** O serviço é executado normalmente de forma automática em segundo plano.

### Cabeça da câmara

Arraste um controlo e solte — a cabeça desloca-se para essa posição. Os controlos mantêm os valores
**pedidos**, a linha de ângulos acima mostra a posição **real**.

| Elemento | Significado |
|---|---|
| **Panorâmica** | −180° … +180°. 0° aponta para a frente, ±180° para trás. Entre cerca de −58° e −120° existe um **setor bloqueado** (batente); os valores para lá dele (até −180°, traseira esquerda) são acessíveis clicando diretamente. |
| **Inclinação** | −60° … +90°. Abaixo de −60° a cabeça encontra o seu batente, razão pela qual o controlo termina aí. |
| **Objetiva** | **Grande angular** ou **Teleobjetiva** — qual está montada. A teleobjetiva desloca **toda** a janela de zoom: 4.5× … 22.5× em vez de 1× … 15×. O intervalo e os pontos de ancoragem do controlo seguem esta escolha. A leitura mantém-se na escala própria da objetiva; o serviço converte-a para a câmara (tele 4.5× / 9× / 13.5× / 18× / 22.5× → 3× / 6× / 9× / 12× / 15×), caso contrário a câmara não aceita o valor. |
| **Zoom** | 1× … 15× na grande angular, 4.5× … 22.5× com a teleobjetiva. A câmara tem pontos de salto fixos (grande angular 1× / 2× / 3× / 6× / 12× / 15×, tele 4.5× / 9× / 13.5× / 18× / 22.5×); entre eles o intervalo é **contínuo**. O mesmo comando que a barra de zoom da aplicação (cmd 9). A objetiva desloca-se suavemente em vez de saltar — a linha abaixo mostra o valor **lido de volta da câmara**, lido até se estabilizar. Valores fora da janela são **ignorados** pela câmara, não limitados — razão pela qual o controlo termina aí. |
| **Zoom 1×** (**Zoom 4.5×** com a teleobjetiva) | de volta ao início da janela de zoom — o valor para o qual a câmara recua por si própria numa mudança de modo. |
| **Ler ângulos** | lê de volta a posição atual a partir da câmara. |
| **Centro (0°/0°/0°)** | desloca-se para a posição central. |
| **Despertar cabeça** | desperta uma cabeça adormecida. Uma cabeça adormecida **ignora comandos de posição** e comunica disparates — desperte primeiro, depois leia. |
| **Mover a cabeça em tempo real enquanto o cursor está premido** | a cabeça segue enquanto arrasta (máx. ~20 comandos/s); sem a marca, só se move quando solta. |

A rotação (roll) **não tem função** neste dispositivo.

### Registo

Cada ação e cada resposta do serviço, incluindo a automatização Wi-Fi. **Limpar** limpa o painel,
**Deslocamento automático** mantém a linha mais recente visível.

### Versão, atualização, registos, desinstalação, ajuda

| Elemento | Efeito |
|---|---|
| **Versão** | compilação instalada (do ficheiro `VERSION` ao lado do EXE). |
| **Procurar atualizações ao iniciar** / **Verificar agora** | procura a compilação mais recente no GitHub e instala-a a pedido (§12). |
| **Ajuda** | abre o guia rápido dentro da aplicação: seis passos até à imagem, ajuda de Wi-Fi, resolução de problemas — mais botões para este manual em PDF e para a pasta onde se encontra. Funciona sem internet, ou seja, também na WLAN da câmara. |
| **Exportar registos (ZIP)…** | reúne o registo da interface, as definições, o estado da câmara, os dados de adaptador/rede e os registos do serviço num **único ficheiro ZIP** — é o anexo para um pedido de assistência. |
| **Desinstalar…** | remove o serviço e a câmara virtual; as definições em `C:\ProgramData\LunaBridge` são mantidas. |

---

## 6. Uma segunda câmara (adaptador próprio, serviço próprio)

Cada Luna Ultra recebe **o seu próprio adaptador Wi-Fi** e **o seu próprio serviço**; ambas as câmaras são
`192.168.42.1`, só o adaptador (`ifIndex`) as distingue.

1. Emparelhe a segunda câmara com o **segundo** adaptador (definições, §4.1/§4.2).
2. Execute **`Zweite-Kamera.cmd`** a partir do ZIP **como administrador**.
   Pede apenas o **índice do adaptador** (predefinição `46` = `WLAN 4`) e o **SSID da segunda
   câmara** (Enter = derivar dos perfis do Windows guardados). Isto cria o serviço
   **`LunaBridge 2`** com a câmara virtual `LunaBridge 2 Virtual Camera`.
3. No cliente, alterne entre as câmaras no topo (**Gerir câmara:**) — a linha **Adaptador Wi-Fi**
   mostra qual câmara está em qual adaptador.

> Duas câmaras num **único** adaptador não funcionam: o Windows só pode estar numa rede por adaptador.
> A ligação cai então, ou o emparelhamento não vai a lado nenhum.

A partir do repositório (desenvolvimento), isto corresponde a
[`scripts/install-lunabridge2.ps1`](../scripts/install-lunabridge2.ps1) com `-IfIndex` e `-WlanSsid`.

---

## 7. Automatização Wi-Fi e ligações interrompidas

O serviço detém a ligação à câmara — também através de reinícios do PC.

**No arranque do serviço:**

1. A Wi-Fi da câmara está **já ligada** → nada a fazer, o registo di-lo
   (« … ist auf 'WLAN 3' bereits verbunden. »).
2. Não está **ligada** e o SSID é conhecido (`--wlan-ssid`, definido pelo instalador a partir do
   emparelhamento) → o **perfil do Windows guardado** é ligado e o serviço aguarda a ligação
   (predefinição até 20 s, `--wlan-timeout-ms`).
3. **Nenhum** SSID está definido → o serviço deriva-o dos perfis do Windows guardados. Se **duas** redes de
   câmara estiverem guardadas, **não adivinha** — o registo lista ambas e indica o comutador:

   ```
   [wlan ] mehrere Kamera-WLANs gespeichert (Luna Ultra XXXXXX.OSC, Luna Ultra 9SVKRS.OSC) -
           nicht eindeutig, bitte dem Dienst die SSID mitgeben: --wlan-ssid "<ssid>".
   ```

**Em execução — a automatização repete-se:**

A ligação no arranque é apenas a primeira tentativa. **Enquanto não chegar nenhuma imagem**, o serviço tenta
de novo **uma vez por minuto** (`--wlan-retry-sec`, predefinição `60`; `--no-wlan-retry` desliga-a) — assim pode
ligar a câmara mais tarde sem premir nada. Enquanto a imagem estiver a funcionar, o serviço
não pergunta nada e não escreve nada.

```
[wlan ] Wiederholung: alle 60 s, solange kein Bild ankommt
[wlan ] WARNUNG: 'Luna Ultra 9SVKRS.OSC' nach 20 s nicht verbunden (Adapter 'WLAN 4'). Hinweis: …
[wlan ] Wiederholung #2: 'Luna Ultra 9SVKRS.OSC' nach 20 s nicht verbunden (Adapter 'WLAN 4')
[wlan ] Wiederholung #3: kein gespeichertes Windows-Profil 'Luna Ultra 9SVKRS.OSC' (Adapter 'WLAN 4')
[wlan ] 'Luna Ultra 9SVKRS.OSC' auf 'WLAN 4' verbunden (1.2 s, Profil 'Luna Ultra 9SVKRS.OSC').
```

Só a **primeira** falha de cada passagem traz a indicação completa; as repetições nomeiam apenas o motivo
(este manual não se repete a cada minuto). Assim que funcionar, a linha de ligação aparece no
registo — a imagem já pode chegar.

**Se a ligação cair mais tarde**, o botão **Ligar Wi-Fi** da janela principal restabelece-a —
sem as definições de Wi-Fi do Windows. A rede tem de ter sido **ligada manualmente uma vez**: o Windows
guarda o perfil no primeiro emparelhamento, e só esses perfis podem ser ligados pelo serviço.

**Mensagens no registo** (as importantes — exatamente como mostradas na janela):

| Mensagem | Significado / o que fazer |
|---|---|
| `WLAN: verbinde '<ssid>' ueber <Adresse> …` | ligação em curso. |
| `WLAN: '<ssid>' war auf <Adresse> bereits verbunden.` | tudo bem, nenhuma ação necessária. |
| `WLAN: '<ssid>' verbunden auf <Adresse> (x,x s).` | ligação bem-sucedida. |
| `WLAN nicht verbunden: kein gespeichertes Windows-Profil '<ssid>'. Vorhanden: … — die Kamera einmal manuell verbinden.` | a câmara nunca foi ligada manualmente neste adaptador (ou o SSID está mal escrito). As redes listadas têm de pertencer à câmara — caso contrário está selecionada a placa Wi-Fi errada. |
| `WLAN nicht verbunden: kein WLAN-Adapter gefunden (Schnittstellen: …).` | adaptador ausente/desativado ou ligado a outro PC. |
| `WLAN '<ssid>' nach x s nicht verbunden — ist die Kamera eingeschaltet und in Reichweite?` | câmara desligada, fora de alcance, ou o seu AP ainda não está ativo. |
| `WLAN: keine Kamera-SSID eingestellt — bitte in den Einstellungen hinterlegen.` | emparelhe (§4.2) ou introduza o SSID. |
| `WLAN-Verbindung fehlgeschlagen: <Grund>` | o Windows recusou a ligação (p. ex. perfil corrompido) — ligue a rede manualmente uma vez e tente de novo. |

O **serviço** comunica a mesma automatização no seu próprio registo (`C:\ProgramData\LunaBridge\logs`,
prefixado com `[wlan ]`). Duas dessas linhas são relevantes para a configuração, porque ocorrem no arranque e
**não** aparecem na janela:

```
[wlan ] kein gespeichertes Kamera-WLAN-Profil gefunden - die Kamera einmal in den
        Windows-WLAN-Einstellungen verbinden, danach laeuft es hier automatisch.
[wlan ] mehrere Kamera-WLANs gespeichert (Luna Ultra XXXXXX.OSC, Luna Ultra 9SVKRS.OSC) -
        nicht eindeutig, bitte dem Dienst die SSID mitgeben: --wlan-ssid "<ssid>".
```

Outras linhas do serviço: `[wlan ] verbinde '<ssid>' auf '<adapter>' …`,
`[wlan ] WARNUNG: kein Adapter mit ifIndex <n> - WLAN-Verbindung uebersprungen.`,
`[wlan ] automatische WLAN-Verbindung aus (--no-wlan)`.

A automatização **não substitui as definições do Windows**: utiliza perfis existentes mas não
cria nenhum. Após o primeiro emparelhamento já não precisa da lista Wi-Fi do Windows.
Desligue-a com `--no-wlan`.

---

## 8. Executar sem a interface gráfica (serviço à mão)

O serviço é uma aplicação Windows normal e pode ser iniciado diretamente:

```powershell
& "C:\ProgramData\LunaBridge\app\lunabridge-service.exe" `
    --service --ip 192.168.42.1 --if-guid "e076d542-5cb9-4781-b498-a8702205fd78" --if-index 19 `
    --wlan-ssid "Luna Ultra 9SVKRS.OSC" `
    --ffmpeg "C:\ProgramData\LunaBridge\bin\ffmpeg.exe" `
    --vcam-name "LunaBridge (Windows virtuelle Kamera)" `
    --vcam-lifetime session --vcam-access all `
    --log "C:\ProgramData\LunaBridge\logs\service.log"
```

As principais opções:

| Opção | Significado |
|---|---|
| `--ip` | endereço da câmara, predefinição `192.168.42.1` |
| `--if-index` | **adaptador Wi-Fi para esta câmara** — sem ele, duas câmaras não podem ser distinguidas. Apenas como alternativa: o número pode mudar após um reinício |
| `--if-guid` | **ligação de adaptador estável** — GUID da interface do mesmo adaptador (`Get-NetAdapter \| fl InterfaceGuid`). Prevalece sobre `--if-index`; se o adaptador estiver ausente, aplica-se o índice |
| `--wlan-ssid` / `--wlan-profile` | ligar a rede (perfil) da câmara no arranque |
| `--wlan-timeout-ms` (predefinição 20000) / `--no-wlan` | tempo de espera da ligação / desligar a automatização |
| `--wlan-retry-sec` (predefinição 60) / `--no-wlan-retry` | repetir a ligação em execução / sem repetição |
| `--ffmpeg` | caminho para `ffmpeg.exe` (H.265) |
| `--vcam-name`, `--vcam-clsid`, `--vcam-lifetime session|system`, `--vcam-access user|all` | câmara virtual |
| `--no-vcam` | apenas fluxo/descodificação, sem câmara virtual (diagnóstico) |
| `--log <file>` | ficheiro de registo |
| `--no-rewake` | desligar a automatização de re-despertar da cabeça (§11) |
| `--no-stall` / `--no-stall-wake` | watchdog de bloqueio desligado / sem a escada de despertar (§9) |
| `--stall-rebuild <n>` | após n tentativas falhadas, reconstruir a sessão TCP (predefinição 6 ≈ 30 s, `0` = desligado) |
| `--seconds <n>` | terminar após n segundos (0 = continuar) — para testes |

Sem `--service`, o mesmo EXE é executado como processo de consola e permanece controlável pela interface gráfica.

---

## 9. Ecrã e imagem ao vivo

* **Devolver ecrã** liberta o ecrã da câmara, **Recuperar imagem** volta a obtê-lo.
* Ao iniciar a imagem ao vivo, o serviço envia o comando **118 `{1:5}`** (desdobrar a cabeça) e **nunca**
  118 `{1:1}` (o «dobrar para o álbum» da aplicação).
* **Se a cabeça estacionar de qualquer forma** (standby, imagem lisa/cinzenta), o serviço deteta-o a partir
  dos fotogramas descodificados (`ParkedFrameDetector`) e volta a acordar a cabeça — no máximo uma tentativa
  a cada 15 s. Desativar com `--no-rewake`.
* **Se a imagem emperrar enquanto o canal de controlo continua a responder** (o contador `frames=` em
  `service.log` deixa de crescer, `connected=True`, e a câmara confirma todos os comandos), o caminho da imagem ao vivo
  está preso **dentro da câmara** — não no ring, não na câmara virtual, não no Wi-Fi. O serviço
  escala por si só, um passo a cada 5 s: `cmd 1`, a partir da terceira tentativa também a escada de despertar
  (226/248/118), e a partir de `--stall-rebuild` (predefinição: a sexta tentativa, ou seja, após cerca de 30 s) a
  **sessão TCP é largada e reconstruída**. Só uma nova sessão reconstrói o caminho da imagem ao vivo da câmara
  (medido em 2026-12-01: um bloqueio de seis minutos terminou assim que uma sessão nova ficou de pé). Cada passo é
  registado como uma linha `[stall]` (§14); desativar com `--no-stall` / `--no-stall-wake` /
  `--stall-rebuild 0`.
* A câmara estaciona adicionalmente por conta própria no seu temporizador **Desligar automaticamente** quando não há
  nenhuma sessão em curso — defina-o para *Nunca* no dispositivo se a cabeça tiver de permanecer fora.
* **Ponto de verificação em aberto:** se o ecrã da câmara e a imagem ao vivo são possíveis **ao mesmo tempo**.
  Está estabelecido que a aplicação Android da câmara consegue ambos ao mesmo tempo; para o LunaBridge isso não
  foi medido. A nota do cliente formula-o como uma **propriedade do dispositivo** («O ecrã da própria câmara
  e a imagem ao vivo excluem-se mutuamente no dispositivo — é assim que a câmara foi construída, e a
  aplicação oficial comporta-se da mesma forma.») — até agora só a constatação do **LunaBridge** está
  sustentada; a afirmação sobre o próprio dispositivo permanece em aberto até ser medida.

---

## 10. Gravação, Deep Tracking e pré-visualização ao vivo

Estes três controlos comandam a **câmara**, não o PC. Passam pelo serviço (§5, «canal
de controlo») — a aplicação da própria câmara **não** é necessária. Com duas câmaras aplicam-se sempre à
selecionada em cima: selecione a câmara, prima **Ligar** e depois utilize os botões.

### Gravação

| Elemento | Efeito |
|---|---|
| **Iniciar gravação** | inicia a gravação **na câmara**; a imagem ao vivo continua a funcionar |
| **Parar gravação** | termina-a e comunica o nome do ficheiro; o ficheiro permanece na câmara |
| **Gravação:** | linha de estado com uma lâmpada: `pronto` (lâmpada cinzenta), `gravação <name>, <n> s` (lâmpada **vermelha**), após a paragem `Gravação guardada: <path>` (lâmpada cinzenta) |

* **A gravação é executada na câmara, com as definições aí feitas** (resolução, taxa de fotogramas,
  formato). O LunaBridge envia apenas «iniciar»/«parar» — **não** existem definições de gravação na aplicação.
  Se pretender 4K ou uma taxa de fotogramas diferente, defina-a na câmara.
* **Imagem ao vivo e gravação não se excluem mutuamente** (medido em 2026-12-04: ~30 fps
  inalterados durante a gravação, a sessão mantém-se de pé). A imagem que vai para o OBS continua a funcionar.
* **O ficheiro está no cartão de memória da câmara, não no PC.** O caminho apresentado é
  `/DCIM/Camera01/VID_<date>_<time>_<no>.mp4` — deliberadamente não existe no sistema de ficheiros do Windows.
  Para o obter: ligue a câmara por USB ou utilize a aplicação da própria câmara.
* **O nome do ficheiro chega como uma mensagem separada**, cerca de três segundos **depois** do comando de paragem —
  não como sua resposta. Uma linha brevemente vazia não é um erro.
* Não havendo nenhuma gravação em curso, a paragem comunica `A gravação não está a decorrer (…)`; o comando então não
  faz nada.

### Deep Tracking

| Elemento | Efeito |
|---|---|
| **Iniciar Deep Tracking** | como **uma pressão no joystick da câmara**: a câmara procura o motivo sozinha e segue-o |
| **Parar Deep Tracking** | para o seguimento |
| **Deep Tracking:** | `off` ou `ativo <values>` com os valores comunicados pela câmara (`x=0.43 y=0.32 w=0.11 h=0.25`, todos 0…1, relativos à imagem) |

* **Deteção, não seleção manual.** A câmara encontra o motivo por deteção de objetos/rostos.
  Desenhar uma caixa à mão (escolher um alvo) é outra coisa e não é usado aqui.
* **Após a paragem, a câmara continua a detetar** e comunica uma caixa — mas **já não segue o
  motivo**. A linha de estado volta a `off`. Interpretar «está a chegar uma caixa» como «o seguimento está a decorrer»
  avalia mal um seguimento parado.
* Logo após a ligação, o início pode chegar **demasiado cedo**; a câmara recusa-o com um motivo
  (`O seguimento não ativa (…)`). Basta voltar a premir.
* O retângulo seguido é desenhado como um **retângulo vermelho** na pré-visualização ao vivo (abaixo) — apenas
  enquanto o seguimento decorre.

### Pré-visualização ao vivo na aplicação

* **Mostrar pré-visualização** apresenta a imagem da câmara **dentro da janela** (cerca de 230 px de altura) — para verificar
  enquadramento, foco e seguimento sem mudar para o OBS.
* A pré-visualização lê **a mesma memória de imagem que a câmara virtual preenche**; não faz **um segundo
  pedido de imagem** à câmara (a câmara descartaria um segundo pedido). É por isso que o fluxo de vídeo, a pré-visualização
  e a gravação funcionam ao mesmo tempo.
* Se aparecer `ainda sem memória de imagem do serviço`, ainda não foi construída nenhuma imagem — a pré-visualização e o
  fluxo de vídeo chegam juntos. A imagem é apenas apresentada, **não** é guardada nem enviada para lado nenhum; o que
  OBS/Teams recebem é a mesma sequência de fotogramas.
* As linhas do registo do serviço permanecem em **alemão** mesmo na aplicação em inglês (`service.log`), p. ex.
  `Aufnahme gestoppt. gespeichert: …`.

---

## 11. Viver com a cabeça

* Cabeça a dormir: prima primeiro **Despertar cabeça**, depois **Ler ângulos** — o **valor lido
  de volta** é a prova, não a resposta ao comando.
* Após um período de inatividade mais longo, a câmara estaciona por si própria; o serviço acorda-a na imagem seguinte (§9).
* As posições são indicadas em graus; alcançáveis são panorâmica −180…+180° (setor bloqueado −58…−120°),
  inclinação −60…+90°, rotação sem função.

---

## 12. Atualização

* **Automático:** «Procurar atualizações ao iniciar» (predefinição) verifica a página de lançamentos do GitHub. Se
  existir uma compilação mais recente, esta é transferida, a sua **soma de verificação SHA256** verificada, o arquivo descompactado e o
  instalador iniciado com UAC. O LunaBridge é parado antecipadamente e reiniciado em seguida. As definições em
  `C:\ProgramData\LunaBridge` são mantidas.
* **Manual:** transfira o novo ZIP, descompacte-o, execute `Install.cmd` — o instalador reconhece a instalação
  existente e mantém a associação do adaptador (`--if-guid`, mais `--if-index` como alternativa) e o alvo
  Wi-Fi (`--wlan-ssid`). Se a instalação existente só conhecer `--if-index`, o instalador
  deriva daí o GUID enquanto o adaptador ainda responde sob esse número.
  Ficheiros idênticos byte a byte não são tocados, razão pela qual a atualização sobre uma instalação em execução funciona.
* **Soma de verificação não corresponde** → **nada** é instalado (proteção contra transferências defeituosas). Transfira o
  ZIP da página de lançamentos novamente.

---

## 13. Desinstalação

* **Desinstalar…** no cliente (remove o serviço e a câmara virtual) **ou**
* **`Uninstall.cmd`** do ZIP descompactado **como administrador** **ou**
* **Aplicações e funcionalidades** → *LunaBridge*.

As definições, os registos e o emparelhamento guardado da câmara residem em `C:\ProgramData\LunaBridge` e são mantidos
de propósito — para uma remoção completa, elimine essa pasta manualmente.

---

## 14. Registos, diagnóstico, suporte

**`Diagnose.cmd`** (no ZIP) recolhe um relatório de estado do PC (compilação do Windows, serviços,
adaptadores, câmara virtual) e escreve-o ao lado do script. **Exportar registos (ZIP)…** no cliente
recolhe adicionalmente o registo da GUI, as definições, o estado da câmara e os registos do serviço.

Para um pedido de suporte, anexe **um** ZIP de exportação e indique:

1. qual o passo que falha (instalação / emparelhamento / Wi-Fi / imagem / câmara virtual),
2. qual a compilação da câmara (número de série) e qual o adaptador (a linha `Wi-Fi adapter`),
3. a mensagem de registo **literalmente** — para problemas de Wi-Fi, a linha do §7 (o serviço regista em alemão).

---

## 15. Resolução de problemas

| Sintoma | Causa provável | Remédio |
|---|---|---|
| `Control channel: not connected` | serviço não está em execução | **Iniciar serviço** (administrador), depois **Ligar**. |
| Sem imagem no OBS/Teams | dispositivo errado selecionado, ou serviço parado | verifique a lista de dispositivos (§1), **Reiniciar imagem**. |
| Imagem permanece preta, cabeça dobrada | câmara em espera | **Despertar cabeça**, defina `Auto Power Off` para *Nunca*. |
| O emparelhamento não encontra nada | câmara desligada / BLE ocupado / nome errado | ligue a câmara, limpe o nome BLE, **Iniciar emparelhamento** novamente. |
| O emparelhamento é bem-sucedido mas não há imagem | rede da câmara não ligada | prima **Ligar Wi-Fi**, verifique as linhas de registo no §7. |
| Wi-Fi cai após a suspensão | poupança de energia do adaptador | Gestor de Dispositivos → **Gestão de energia**: desmarque «Permitir que o computador desligue este dispositivo». |
| Internet desaparece enquanto a câmara funciona | câmara no único adaptador Wi-Fi | utilize um **segundo adaptador** (§2). |
| A segunda câmara não fornece imagem | mesmo adaptador, mesmo ring | adaptador próprio + serviço próprio (§6). |
| Câmara virtual em falta após uma atualização | filtro não registado | execute `Install.cmd` novamente (administrador). |
| Imagem inclinada, duplicada várias vezes, cinzenta (OBS/Teams/Zoom) | o fluxo de vídeo da câmara e o ring tinham tamanhos diferentes — o filtro foi construído para um 1280×720 fixo | **Instale a atualização** (§12): a partir da 1.1.7 o serviço ajusta o fluxo de vídeo ao tamanho do ring (esticado até à 1.1.8 — ver a linha seguinte). Se o ring continuar a não corresponder, o filtro mostra **preto** em vez de uma imagem deslocada e `service.log` indica ambos os tamanhos («WARNUNG: Ring liefert …») — exporte os registos (§14). |
| A imagem emperra, o canal de controlo responde, `frames=` em `service.log` deixa de crescer | a câmara não fornece vídeo nesta sessão — o seu caminho da imagem ao vivo está preso (não é um problema de Wi-Fi, ring ou filtro) | A partir da **1.1.8** o serviço espera cerca de 30 s e reconstrói a sessão TCP por si próprio (§9); antes disso **Reiniciar imagem** ou reinicie o serviço. Rasto: linhas `[stall]` no registo (§14). |
| Imagem esticada lateralmente ou comprimida verticalmente (proporção incorreta no OBS/Teams/Zoom) | a câmara não transmite 16:9 (p. ex. 4:3 ou vertical), enquanto o ring e o filtro estão fixos em 1280×720. Até à **1.1.8** o ffmpeg **esticava** o fluxo de vídeo à força para 1280×720 | **Instale a 1.1.10** (§12): o serviço amplia preservando a proporção e preenche o resto com **barras pretas** — a imagem fica então correta, com preto nas margens (ou em cima/baixo). Rasto: `[stat ] Hinweis: Kamera streamt WxH …` em `service.log` (§14). |
| Nada está claro | — | **Exportar registos (ZIP)…** e §14. |

---

## 16. Ficheiros no pacote

| Ficheiro | Finalidade |
|---|---|
| `Install.cmd` / `Uninstall.cmd` | instalar / desinstalar (administrador) |
| `Install-LunaBridge.ps1` | o instalador que `Install.cmd` chama |
| `Zweite-Kamera.cmd` | criar o segundo serviço para a segunda câmara |
| `install-lunabridge2.ps1` | o script por trás dele (`-IfIndex`, `-WlanSsid`) |
| `Diagnose.cmd` | relatório de estado do PC |
| `Set-LunaBridgeQuality.ps1` | alterar a qualidade de imagem de um serviço (flags + reinício); é também o que o botão **Aplicar** da aplicação chama (§18) |
| `VERSION` | versão do pacote (o cliente também a mostra) |
| `Bedienungsanleitung.pdf` / `User-Manual.pdf` | este manual em PDF |
| `README-INSTALL.md` / `.en.md` | breve guia de instalação |
| `THIRD-PARTY.md` / `.en.md` | licenças dos componentes de terceiros incluídos |
| `payload\` | programas, ffmpeg, câmara virtual; `payload\client\help\` contém os PDF que o botão Ajuda abre |
| `payload\checksums.sha256` | somas de verificação de todos os ficheiros do pacote (o instalador verifica-as) |

## 17. Saída NDI (OBS, vMix, DistroAV)

Cada serviço anuncia adicionalmente a sua imagem na rede como uma **fonte NDI** — sem software
adicional, sem um segundo fluxo de vídeo da câmara. A fonte chama-se

    MACHINENAME (LunaBridge)        câmara 1
    MACHINENAME (LunaBridge 2)      câmara 2

O nome antes dos parênteses é o nome da máquina Windows; provém do runtime do NDI, não do
LunaBridge. É exatamente essa cadeia que escolhe no OBS (DistroAV/NDI) ou no vMix.

**Custo:** nenhum, enquanto ninguém assistir. Sem nenhum recetor ligado, o serviço não copia nenhum fotograma
e não envia nada; só quando um recetor se liga é que o ring é lido. Observe a linha **NDI:** na
janela principal:

| Apresentação | Significado |
|---|---|
| `ativo (1 receiver)` | um recetor está ligado, os fotogramas estão a fluir |
| `ativo (waiting for receivers)` | a fonte está anunciada, ninguém está a ver |
| `off` | saída NDI desativada (`--no-ndi`) |
| `runtime not found` | o runtime do NDI não está presente neste PC (gratuito em ndi.video) |
| `desconhecido` | o serviço é anterior a esta funcionalidade |

**Requisito:** o runtime gratuito do NDI (NDI 5 ou 6, «NDI Runtime» de ndi.video) na máquina que
executa o serviço. Sem ele, o LunaBridge continua a funcionar sem alterações — apenas a linha NDI indica
`runtime not found`. Enquanto for esse o caso, a janela principal mostra um botão **Transferir runtime do NDI**
ao lado da linha NDI; abre a página oficial de transferência (ndi.video). O NDI Tools inclui o runtime
e é gratuito. Os recetores NDI têm de procurar na LAN/WLAN normal — não dentro da sub-rede AP
isolada da própria câmara `192.168.42.0/24`.

**Desativar ou renomear** — tal como o nome da câmara virtual, uma definição do momento da instalação:

```powershell
.\install-lunabridge.ps1 -NoNdi                    # sem fonte NDI
.\install-lunabridge.ps1 -NdiName "Luna Studio"    # nome de fonte diferente
```

Sem argumentos, o NDI está **ligado** e usa o nome da câmara virtual (`--vcam-name`), ou seja,
`LunaBridge` ou `LunaBridge 2`. A definição reside no registo do serviço; alterá-la mais tarde
implica executar novamente o script de instalação como administrador.

**Duas câmaras, duas fontes:** a câmara 1 e a câmara 2 são executadas como serviços separados com rings separados
(`LunaBridgeFrames`, `LunaBridgeFrames2`) — razão pela qual aparecem no OBS dois dispositivos NDI independentes,
cada um dos quais pode ser capturado por si só.

## 18. Qualidade da imagem (ampliação, GPU, nitidez)

A câmara envia **720p através do Wi-Fi**. O serviço descodifica HEVC e coloca fotogramas NV12 no ring
partilhado de onde a câmara virtual, a pré-visualização e o NDI leem. *Como* o faz é uma
definição do serviço: a predefinição é exatamente o comportamento que já tinha, e a pedido amplia com Lanczos,
descodifica na GPU e aplica nitidez de forma adaptativa ao contraste.

| Interruptor | Valores | Predefinição |
|---|---|---|
| `--upscale` | `off`, `cpu`, `cuda`, `vulkan` | `off` (= comportamento antigo) |
| `--upscale-algo` | `lanczos`, `ewa_lanczos`, `bicubic`, `bilinear`, `spline`, `nearest` | `lanczos` |
| `--hwdec` | `off`, `cuda` | `off` |
| `--sharpen` / `--sharpen-strength` | `off`, `cas`, `unsharp` / `0.1 … 2.0` | `off` / `0.5` |
| `--denoise` | `off`, `hqdn3d` | `off` |
| `--flip` | `on`, `off` | `off` |
| `--mirror` | `on`, `off` | `off` |
| `--width` / `--height` | tamanho anunciado (ring, câmara virtual, NDI) | `1280` / `720` |

**Montagem em teto e espelhamento (`--flip`, `--mirror`).** `--flip on` roda a imagem em 180° — para
câmaras penduradas de cabeça para baixo numa treliça ou num braço. É uma rotação real, não um espelhamento de eixo: o
serviço calcula `hflip,vflip`. `--mirror on` espelha horizontalmente (`hflip`), para teleprompters e
montagens com espelho. Ambos ficam **antes** do ring partilhado, pelo que são calculados uma vez e ficam então corretos para
a câmara virtual, o NDI e a pré-visualização ao mesmo tempo — não três vezes.

Na aplicação, os dois interruptores estão em **Serviços e ligação → Geometria da imagem** («Rodar 180° (montagem em teto ou em braço)» e
«Espelhar horizontalmente»), com o botão **Aplicar geometria** logo abaixo deles. Tal como a ampliação e
a nitidez, pertencem ao registo do serviço, mas têm o seu próprio botão: **Aplicar
geometria** escreve **apenas** `--flip`/`--mirror` e reinicia o serviço (UAC) — tamanho, ampliação e
nitidez permanecem como estão, porque o script transporta os interruptores não indicados a partir do
registo existente. O botão **Aplicar** no bloco de qualidade acima escreve a geometria juntamente
com o perfil selecionado. Ambos os botões reiniciam o serviço e precisam de direitos de administrador. Enquanto
a geometria do serviço em execução for desconhecida, os interruptores ficam bloqueados — é melhor não lhes tocar
do que cancelar acidentalmente uma rotação existente.

**A panorâmica/inclinação seguem a rotação.** Com uma imagem rodada, a aplicação inverte automaticamente a direção do
cursor e dos presets, para que «esquerda» vá mesmo para a esquerda. Com uma imagem espelhada, o eixo horizontal é
invertido; com 180°, ambos os eixos. Isto abrange os cursores, as teclas de seta e os presets — um
preset guardado conduz sempre para o mesmo lugar na imagem, qualquer que seja a geometria em execução.

**Nota prática sobre `--hwdec cuda`:** com a descodificação por hardware, os fotogramas descodificados são copiados de volta da
VRAM para a RAM do sistema (`hwdownload`) antes de chegarem ao ring partilhado `LunaBridgeFrames` e ao NDI. Numa
iGPU fraca, duas câmaras a usar `--hwdec` significam que esta recópia corre duas vezes sobre o mesmo barramento PCIe — para
720p30, a descodificação puramente por CPU (`off`) pode dar menor carga no barramento e taxas de fotogramas mais estáveis do que `--hwdec`.

**Alterá-la na aplicação:** *Serviços e ligação → Qualidade da imagem do serviço* → escolha um perfil → **Aplicar**.
A lista é definida para o estado **real** (ver §5): se o pipeline *e* o tamanho não corresponderem
a nenhum perfil, nada fica pré-selecionado e a linha abaixo diz o que o serviço comunica realmente. **Aplicar** precisa de direitos de
administrador (UAC) e reinicia o serviço — a imagem cai durante alguns segundos. **Depois disso, a pré-visualização,
a câmara virtual e o NDI assumem por si próprios o novo tamanho de imagem** — a aplicação não precisa de
reinício; a pré-visualização reconstrói-se para o novo tamanho. A entrada da câmara no
Teams/OBS mantém-se; a câmara virtual **não** é recriada, porque recriá-la deixaria
entradas duplicadas.

**Alterá-la num terminal** (o mesmo script que o botão chama):

```powershell
# 1080p, Lanczos, descodificação por GPU
.\Set-LunaBridgeQuality.ps1 -Upscale cuda -Hwdec cuda -Width 1920 -Height 1080

# 1080p, Lanczos por CPU + nitidez CAS
.\Set-LunaBridgeQuality.ps1 -Upscale cpu -UpscaleAlgo lanczos -Sharpen cas -SharpenStrength 0.5

# consultar, não alterar nada
.\Set-LunaBridgeQuality.ps1 -DryRun

# voltar à predefinição (720p, sem filtros)
.\Set-LunaBridgeQuality.ps1 -ResetQuality

# sem reinício (as novas flags aplicam-se no próximo arranque do serviço)
.\Set-LunaBridgeQuality.ps1 -Upscale cuda -NoRestart
```

O script precisa de **direitos de administrador** (escreve no registo do serviço). Altera apenas
as flags de qualidade; nome da câmara, adaptador Wi-Fi, nome NDI e tudo o resto no registo permanecem
como estavam. Regista em `C:\ProgramData\LunaBridge\quality.log`.

**No momento da instalação ou da atualização**, `Install-LunaBridge.ps1` aceita as mesmas definições (`-Upscale`,
`-UpscaleAlgo`, `-Hwdec`, `-Sharpen`, `-SharpenStrength`, `-Denoise`, `-Width`, `-Height`). Uma
atualização **sem** esses interruptores mantém o que o serviço já tinha — a definição sobrevive às atualizações,
e a desinstalação remove-a com o serviço.

**Duas notas honestas.** A ampliação não inventa detalhe: a fonte permanece 720p, e o ganho é *um* bom
passo de ampliação com Lanczos em vez de um segundo, barato, dentro do Teams ou do OBS, mais a nitidez CAS
contra a suavidade que a compressão Wi-Fi deixa atrás. 1440p/2160p tornam a imagem maior, não
melhor. E as flags **têm** de corresponder ao tamanho de imagem do ring — razão pela qual a câmara virtual lê
o tamanho do cabeçalho do ring e anuncia exatamente o que o serviço produz; um tamanho alterado à
mão sem reiniciar o serviço dá-lhe zero imagem.

**Duas câmaras:** a definição pertence a *um* serviço cada. Para a câmara 2 escolha o serviço `LunaBridge2`
(`-ServiceName LunaBridge2`), ou mude de câmara na lista de câmaras da aplicação — a lista então
mostra os valores dessa câmara.

---

## 19. Presets, Stream Deck/Companion e tally

### Presets (posições de câmara fixas)

Seis slots por câmara. Cada slot é um botão na barra acima dos eixos: o **clique esquerdo chama**,
o **clique direito** abre o menu (chamar, guardar/substituir, renomear, limpar). O botão **Guardar posição**
guarda a posição atual num slot escolhido.

Um preset memoriza **panorâmica, inclinação, passo de zoom e objetiva** (grande angular ou tele). A objetiva é acionada primeiro,
porque a teleobjetiva desloca toda a janela de zoom — um «6×» da grande angular é um
tamanho de imagem diferente depois. O passo de zoom só é aplicado quando se enquadra no intervalo da objetiva anunciada;
caso contrário, o zoom permanece como está e o movimento continua correto.

**O que é guardado é uma medição.** Ao guardar, a aplicação lê o ângulo de volta da câmara
em vez de tomar a posição do cursor: o cursor é o último *comando*, e uma cabeça adormecida nunca
o executou. Após um movimento manual no gimbal, nenhum preset corresponde ao ângulo real —
o destaque do slot desaparece então por si próprio em vez de continuar aceso.

Os presets pertencem **à câmara**, não à lista: são guardados sob o nome do pipe do serviço.
Duas câmaras têm, portanto, conjuntos separados, e renomear uma câmara na interface não os perde. Eles
residem em `settings.json` junto das outras definições.

| Tecla | Efeito |
|---|---|
| `Ctrl+1` … `Ctrl+6` | chamar o preset 1–6 (teclado numérico também) |
| `Ctrl+R` | iniciar/parar gravação |

Os atalhos funcionam desde que a janela principal tenha o foco — independentemente do campo selecionado.

### Endpoint de controlo local (Stream Deck, Companion)

Um pequeno serviço HTTP em **`127.0.0.1`**, **desligado** por predefinição. Ative-o nas **Definições**
(«Endpoint de controlo local», porta predefinida **17823**). Escuta apenas no loopback, pelo que não
é acessível a partir do exterior; um programa que abre uma porta fá-lo apenas a pedido explícito.

| Chamada | Efeito |
|---|---|
| `POST /api/preset/1` … `/api/preset/6` | chamar o preset |
| `POST /api/recording/start` | iniciar a gravação |
| `POST /api/recording/stop` | parar a gravação |
| `POST /api/recording/toggle` | alternar a gravação |
| `POST /api/tracking/toggle` | alternar o Deep Tracking |
| `POST /api/patrol/start` | iniciar a patrulha (pontos finais e velocidade a partir das definições) |
| `POST /api/patrol/stop` | terminar a patrulha (não pausar — um comando remoto não tem botão de retomar) |
| `POST /api/patrol/toggle` | alternar a patrulha |
| `POST /api/replay/save` | guardar a memória de repetição instantânea |
| `GET /api/status` | estado como JSON |

As respostas são JSON — os erros também, para que `curl | jq` não se engasgue com uma página HTML. Um caminho
desconhecido dá `404`, um verbo errado `405` (um `GET /api/recording/start` não comuta nada), um preset fora de 1–6
`400`. O estado provém da mesma sondagem que a janela mostra; os comandos atualizam-no imediatamente, pelo que uma
consulta logo após um `POST` não comunica o estado anterior. Os campos que o serviço não conhece
são **omitidos** do JSON em vez de comunicarem `0` — «desconhecido» e «0 %» são afirmações diferentes.

```powershell
# consultar
curl.exe -s http://127.0.0.1:17823/api/status | jq

# chamar o preset 3, alternar a gravação
curl.exe -s -X POST http://127.0.0.1:17823/api/preset/3
curl.exe -s -X POST http://127.0.0.1:17823/api/recording/toggle

# patrulha ligada e desligada novamente
curl.exe -s -X POST http://127.0.0.1:17823/api/patrol/toggle
```

No **Bitfocus Companion**, um botão *Generic HTTP* com `POST` para
`http://127.0.0.1:17823/api/preset/3` é suficiente; um campo de estado lê `GET /api/status` e mostra
p. ex. `Recording` ou `Tally`. **Nota:** `/api/replay/save` escreve os segundos em memória como um clipe no
disco — o **serviço** tem de correr com `--replay-seconds <seconds>` para isso. Sem memória intermédia, a chamada
responde honestamente `409` com um motivo (`der Dienst läuft ohne Instant-Replay-Puffer`) em vez de
comunicar sucesso; o caminho escrito está em `Detail`. Ver capítulo 24.

### Indicação de gravação e tally

Na imagem de pré-visualização a aplicação mostra o que a câmara e o recetor NDI comunicam:

| Indicação | Significado |
|---|---|
| moldura vermelha + `REC` | a câmara está a gravar |
| moldura verde + `PROGRAMA` | um recetor NDI tem a imagem no ar (OBS DistroAV, vMix, TriCaster) |
| moldura laranja + `PRÉ-VISUALIZAÇÃO` | um recetor NDI está a mostrá-la em pré-visualização |

O tally vem de `NDIlib_send_get_tally` no emissor NDI do serviço e aparece também em
`GET /api/status` (campo `Tally`). Se o runtime NDI faltar ou o serviço nada disser sobre
o tally, a aplicação não mostra **nenhuma** moldura: uma moldura verde seria aqui uma afirmação, e «ninguém está
a captar» e «não sei» não são a mesma coisa.

---

## 20. Telemetria do hardware da câmara (bateria, cartão SD, temperatura)

A linha **Hardware:** na barra de estado mostra o que a câmara comunica sobre si própria — não o que o
LunaBridge presume:

| Leitura | Origem dentro da câmara |
|---|---|
| `bateria 99 %` | notificação 8195/8196 (`BatteryInfo.level`); sem um campo de escala o valor já é uma percentagem |
| `na corrente` | `power_type = ADAPTER_` na mesma mensagem — isso é funcionamento na corrente |
| `bateria 31 °C` | `BatteryInfo.temperature`, se a câmara o enviar |
| `SD livre 100 GB de 128 GB` | resposta a `cmd 166` (`GetStorageResp`) ou notificação 8198 |
| `sem cartão SD`, `cartão SD cheio`, `cartão SD não formatado`, … | `card_state` da mesma resposta |
| `gravável 1:30` | notificação 8225 (`StorageEncRemainInfo.record_time`, campo 1) |
| `câmara 38 °C` | notificação 8214 (`TempState.value`), com `quente!` em `HIGH`/`HIGH_SHUTDOWN` |

**O que é deliberadamente não mostrado.** Se a câmara ainda não comunicou nada, a linha diz
`ainda nenhuma informação da câmara` — não 0. A diferença importa: uma bateria comunicada de 0 % significa «prestes
a morrer», um relatório em falta significa «não sei». Uma apresentação que confunde as duas abortaria uma
gravação que ainda está a decorrer. Pela mesma razão `GET /api/status` **omite** campos desconhecidos
por completo, em vez de os enviar como 0 ou um substituto nulo.

**Cor.** A linha fica **laranja** quando a bateria desce abaixo de 15 %, menos de 5 % do cartão está
livre, o estado do cartão não permite gravar, ou a temperatura comunica `HIGH`. O laranja é um
aviso; uma gravação em si é **vermelha** (ver §19). Um script de controlo pode ler os mesmos valores de
`/api/status` (`BatteryPercent`, `BatteryCharging`, `SdFreeBytes`, `SdTotalBytes`,
`SdRemainingSeconds`, `Temperature`).

**Por que razão o nível do cartão é sondado.** A bateria chega por si (8195); o nível do cartão não —
a notificação 8198 só dispara numa alteração (cartão inserido/removido, formatação), enquanto o ficheiro continua a crescer
durante uma gravação. O serviço pergunta por isso a `cmd 166` a cada 30 segundos enquanto a ligação está ativa, para que
o valor tenha no máximo meio minuto.

**Estado de verificação.** Os números de campo e os valores de enum vêm do dump do APK; o descodificador está
fixado a uma captura byte-exata de uma mensagem de bateria real e coberto por testes unitários
(`tests/LunaBridge.Core.Tests/LunaTelemetryTests.cs`). Comparar os valores **apresentados** com uma
câmara a funcionar (bateria, cartão, temperatura) ainda está por fazer — até lá: a linha mostra apenas
o que foi comunicado, mas se a câmara envia efetivamente todos os valores não está medido.

## 21. Associar o Wi-Fi da câmara a exatamente um adaptador

Em **Adaptador Wi-Fi** nas definições há um botão **Associar o perfil apenas a este adaptador**. Ele
escreve o perfil Wi-Fi do Windows da câmara no adaptador selecionado e **remove-o de todos os outros
adaptadores sem fios** — o passo que, de outro modo, escreveria à mão na lista Wi-Fi do Windows: procurar
o SSID, introduzir a palavra-passe e esperar que a placa incorporada não encontre a câmara primeiro.

**Por que razão a limpeza é o ponto essencial.** Um perfil guardado sem `interface=` é oferecido em
**todos** os adaptadores sem fios. O Windows prefere então o AP da câmara (192.168.42.x) à rede doméstica assim
que está ao alcance — a ligação à Internet cai a meio de uma gravação sem causa
visível. Numa máquina com três adaptadores sem fios (incorporado, dois USB) o perfil da câmara acaba por isso
em todos os três, embora pertença a um. Esse é o caso normal após uma troca.

**De onde vêm o SSID e a palavra-passe.** Do **emparelhamento** (§4). Sem ele o botão não escreve nenhum
perfil e di-lo. Um adaptador LAN não pode transportar um perfil Wi-Fi; se estiver na lista o botão
recusa, em vez de produzir um erro netsh que parece um problema real.

**Ler o registo.** Cada linha traz um tipo e um resultado:

| Tipo | significa |
|---|---|
| `Preflight` | verificado ou limpo **antes** de escrever (inclui substituir um perfil antigo) |
| `OtherAdapter` | perfil removido de outro adaptador (ou: não estava lá presente) |
| `Import` | perfil escrito no adaptador escolhido — para todos os utilizadores, para que o serviço se possa ligar |
| `Verify` | listas de perfis **lidas de volta** — só esta linha decide |

A razão da última linha: `netsh wlan add profile` comunica «sucesso» mesmo quando nada de útil
resultou, e o seu código de saída não é fiável. Um `Import/Ok` não é por isso prova. Concluído significa
`Verify/Ok` no adaptador de destino **e** `Verify/Ok` em todos os outros.

**Substituir um perfil — e o que o botão da janela principal faz de forma diferente.** O botão das definições
substitui um perfil existente; o Wi-Fi da câmara em funcionamento cai brevemente. O raciocínio: a palavra-passe
vinda da câmara é autoritativa, um perfil de um emparelhamento anterior transporta a chave antiga e falha
com «não é possível ligar» enquanto tudo parece configurado. O botão **Ligar Wi-Fi** na janela principal
funciona de forma diferente: cria um perfil **em falta** (a mesma sequência, e depois volta a ligar-se) mas deixa um
perfil **existente** em paz — para que uma ligação em funcionamento não seja destruída por um clique. Só configura algo quando
o adaptador é o que está **associado nas definições**: só então SSID, adaptador e GUID do adaptador
pertencem comprovadamente um ao outro. Para uma segunda câmara só o serviço conhece o seu adaptador — nada é
escrito aí, em vez de colocar o perfil da primeira câmara no adaptador errado.

**A lista de escolha só mostra placas que podem transportar um perfil.** Os adaptadores virtuais `LAN-Verbindung*`
que o Windows coloca ao lado de cada placa Wi-Fi (Wi-Fi Direct) reportam-se como sem fios mas não estão na
lista: um perfil num tal adaptador nunca é usado. O que resta na lista é o que importa — a placa
incorporada e os dongles USB.

**O que o botão não faz.** Não instala nenhum controlador, não renomeia nenhum adaptador e não toca no emparelhamento
BLE. O **serviço** só assume o adaptador escolhido quando **guarda** as definições (liga-se por
`--if-guid`, ver §8).

**Estado de verificação.** A sequência é testada contra um `netsh` simulado
(`tests/LunaBridge.Core.Tests/WlanAdapterSetupTests.cs`): ordem, limpeza dos outros adaptadores,
substituição e os passos de verificação. Medido num dispositivo real (2026-12-05, três adaptadores sem fios):
após a associação, a câmara 1 (`WLAN 3`) transporta exatamente `Luna Ultra XXXXXX.OSC`, a câmara 2
(`WLAN 4`) exatamente `Luna Ultra 9SVKRS.OSC`, e a placa de Internet (`WLAN 2`) não transporta **nenhum** perfil
Luna; ambos os serviços comunicam depois `connected=True` a 30 fps. O que permanece não medido é o
caso «trocar a placa e associar de imediato» — aí a **ordem** está provada, o comportamento do Windows ao
importar para um adaptador USB **acabado de ligar** não está.

## 22. Retirar as gravações do cartão de memória da câmara

O botão **Gravações…** no cabeçalho da janela principal (ao lado de **Definições**) abre o navegador de clipes:
os vídeos que estão no cartão **dentro da câmara** — vê-los e passá-los para o
PC sem retirar o cartão.

| Coluna | Origem |
|---|---|
| `Ficheiro` | `GET_FILE_LIST` (cmd 13) — **uma** linha por gravação, embora estejam dois ficheiros no cartão (ver abaixo) |
| `Gravado` | `GET_FILEINFO_LIST` (cmd 38); se a câmara se mantiver em silêncio, retirado do **nome do ficheiro** da câmara — marcado `(from the file name)` |
| `Duração` | apenas cmd 38 — caso contrário `–`, nunca adivinhado |
| `Tamanho` | resposta de cabeçalho do serviço de ficheiros da câmara, preenchido depois de a lista ser mostrada |

**A lista vem através do serviço; a transferência vai diretamente para a câmara.** A câmara permite
exatamente **um** cliente de controlo: se o navegador se ligasse uma segunda vez, a câmara deixaria cair a
sessão em direto em curso (medido em 2026-12-06 — a imagem morreu). A lista é por isso obtida pelo
**serviço** na sua própria sessão (cmd 13/38 pelo canal de controlo); só os ficheiros em si vão
diretamente para a câmara, pelo seu serviço de ficheiros HTTP (`192.168.42.1`). Esse serviço também suporta
intervalos de bytes (Range).

**Dois ficheiros, uma gravação.** Ao lado de cada gravação a câmara guarda `VID_*.mp4` e a sua
cópia de baixa resolução `LRV_*.lrv` (o material de pré-visualização da aplicação do telemóvel) — o mesmo timestamp nos dois. O
navegador funde-os numa **única** linha; o ficheiro real `VID_*.mp4` é o que é mostrado e transferido.

**Por que razão o tamanho precisa de um desvio.** A `HEAD` é respondida com `405 Not Allowed` (nginx 1.24.0) — um
pedido de tamanho apenas de cabeçalho não existe aí. Por isso é enviado um pedido de **um** byte
(`Range: bytes=0-0`); a câmara responde `206 Partial Content` com
`Content-Range: bytes 0-0/<total size>`. O corpo nunca é lido — só atravessam o fio os cabeçalhos. Os tamanhos
são obtidos **depois** de a lista estar de pé (seis de cada vez), para que uma câmara que não comunica comprimento não trave
a lista; sem resposta o tamanho fica `desconhecido`.

**Transferir.** Escolha uma pasta de destino (predefinição: a pasta Vídeos do utilizador), depois **Transferir tudo…** ou
**Transferir seleção…**. Sem nada selecionado, **Transferir seleção…** transfere tudo. Os ficheiros são
guardados **um após outro** — a câmara deve continuar a transmitir enquanto se escreve:

- O ficheiro é primeiro escrito em `<target>.part` e só renomeado após o último byte. Um aborto (câmara
  desaparecida) deixa por isso um `.part` obviamente **inacabado** e nunca um MP4 pela metade que parece completo.
  **Cancelar** faz exatamente isso — o `.part` fica como prova.
- Um nome já ocupado recebe ` (1)` acrescentado: uma transferência nunca sobrescreve uma gravação
  existente.
- Cada ficheiro é comunicado por si, nunca como lote: um ficheiro que falha a meio da lista não passa como
  sucesso. No fim a linha diz `x of y saved to <folder>` mais o número de falhas.

**Nada no cartão é alterado.** Aqui não há eliminação, nem renomeação, nem sobrescrita — apenas leitura e
transferência.

**Estado de verificação.** Medido contra a câmara real (2026-12-06, câmara 1, cartão real com
39 gravações): `cmd 13` devolve 78 entradas (`VID_*.mp4` + `LRV_*.lrv` por gravação), `cmd 38` mantém-se
em silêncio — daí a data vir dos nomes dos ficheiros e o **comprimento** ficar aberto. Uma transferência pelo mesmo
caminho foi efetuada ao vivo: **53.4 MB**, byte-exato ao tamanho que a câmara anunciou em `Content-Range`.
Coberto por testes unitários (`tests/LunaBridge.Core.Tests/ClipBrowserTests.cs`,
`LunaClipDownloadTests.cs`: agrupamento, construção de nomes, colisão de nomes, fluxo `.part`) e o
`LunaBridge.Probe` dispõe de `--filelist`, `--filesize`, `--download`.

**O que continua deliberadamente em falta.** As **miniaturas** do pipeline de extensão **não** estão
implementadas — a lista mostra nome, data, comprimento e tamanho, nenhum fotograma fixo. E enquanto a câmara
não responder ao cmd 38, a coluna `Duração` fica vazia; isso é uma propriedade da câmara, não uma
omissão.

---

## 23. Patrulha e desvio de seguimento

Duas peças para a imagem que andam juntas: a câmara deve **mover-se sozinha** (panorâmica de um lado
para o outro entre duas posições) — e, enquanto segue uma pessoa, essa pessoa deve ficar **não exatamente
ao centro** mas bem composta no enquadramento. Ambas residem no separador **Câmara** da janela principal (em
*Mais* na disposição Assistente).

### Patrulha («patrulha suave»)

Duas posições guardadas, de um lado para o outro entre elas — lento e uniforme, não aos saltos. Os pontos finais são
**slots de preset**: escolha *de* e *até* (1–6), mais `speed` em graus por segundo e `dwell per end`
em segundos. **Iniciar patrulha** começa, **Parar patrulha** termina.

| Campo | Intervalo | Predefinição |
|---|---|---|
| Velocidade | 0.5 … 60 °/s (abaixo disso fica parada, acima é um salto) | 6 |
| Permanência nos extremos | 0 … 3600 s | 3 |

**Por que razão não soluça.** A patrulha aciona o **joystick virtual** da câmara (`cmd 226 MOVE` com um
payload `VirtualRC`, solto com um `VirtualRC` vazio) em vez de encadear ângulos alvo. Uma cadeia de
alvos inicia uma nova rampa de entrada/saída a cada passo e parece um motor de passo; um empurrão de
joystick é um comando de **velocidade**, e a cabeça desloca-se suavemente até ser solta. A taxa de troca foi
medida no dispositivo (2026-12-07): joystick 10 → **0.68 °/s**, joystick 30 → **2.05 °/s**, joystick 60 →
**4.13 °/s**, ou seja linear a **0.0688 °/s por unidade de joystick**. Se a câmara rejeitar o comando de movimento,
o registo di-lo (`Patrulha: a câmara recusou o comando de movimento (<reason>) — a patrulha continua, mas não de forma fluida.`) em vez de fingir que a patrulha é suave.

**Manter em vez de lutar.** Qualquer movimento manual da cabeça — **centrar**, chamar um preset, puxar um
controlo de eixo — **suspende** a patrulha em vez de dois locais regularem um contra o outro. O mesmo
acontece assim que o **Deep Tracking** é ativado: a cabeça é então necessária. Em ambos os casos a linha de estado
diz *porque* foi suspensa («movimento manual», «seguimento a decorrer»). Um clique em **Parar patrulha** retoma
no mesmo ponto, um segundo termina-a de vez.

**O que não funciona.** Enquanto a patrulha decorre, pontos finais, velocidade e permanência estão **bloqueados** (alterá-los
a meio da execução dobraria o circuito de controlo em curso a meio caminho). *De* e *até* não podem ser o mesmo
ponto, e um slot vazio é comunicado em vez de ser silenciosamente percorrido até lá. A patrulha pertence à
**câmara** — a sua definição reside em `settings.json` sob o nome do canal do serviço, e uma comutação de canal
assume-a (e suspende uma patrulha em execução).

### Desvio de seguimento (enquadramento durante o Deep Tracking)

O Deep Tracking centra a pessoa seguida por si mesmo. Para a regra dos terços, porém, a pessoa deve
ficar **ao lado** do centro. A caixa de verificação **Manter a pessoa neste ponto** ativa isto, os controlos
`X` (direita/esquerda) e `Y` (cima/baixo) definem o ponto, e **Posições fixas** oferece os mesmos nove
pontos que a aplicação Insta360.

**O ponto é definido uma vez; a câmara mantém-no por si.** Uma alteração envia `cmd 244 SET_PRESET_COMPOSITION`
**uma vez** — o comando transporta o **ponto** onde o centro da pessoa deve assentar (uma fração do
fotograma, ver abaixo) juntamente com a geometria do **marcador** da aplicação (`0.0591 × 0.1051`); a partir daí o próprio
circuito de controlo da câmara faz o seguimento. Já não existe um circuito fechado no PC: uma compilação anterior enviava
pequenos passos angulares a um tick de 250 ms, e esses ticks eram lidos pela câmara como um novo início do seu próprio
controlador e faziam a imagem tremer. A câmara nunca comunica o enquadramento de volta (não há mensagem
`8318`), por isso a interface observa ela própria a caixa de seguimento `0x85` para ver se o ponto
assentou de facto.

**O desvio é em frações do fotograma, não em graus.** `X = 0.15` significa «para a direita 0.15 da
largura do fotograma» — e isso mantém o mesmo enquadramento quer esteja na grande angular quer a 22×
tele; em graus o mesmo valor seria uma imagem completamente diferente com zoom. Os controlos
vão de ±0.45 (a 0.45 a pessoa fica quase na margem) e têm predefinição 0. **Posições fixas** define os
controlos num dos nove pontos; é depois enviado pelo exato mesmo cálculo do ajuste fino livre.

| Posição fixa | x | y |
|---|---|---|
| Esquerda | 0.267 | 0.447 |
| Centro | 0.470 | 0.447 |
| Direita | 0.674 | 0.447 |
| Superior esquerdo | 0.267 | 0.224 |
| Superior | 0.470 | 0.224 |
| Superior direito | 0.674 | 0.224 |
| Inferior esquerdo | 0.267 | 0.671 |
| Inferior | 0.470 | 0.671 |
| Inferior direito | 0.674 | 0.671 |

(x para a direita, y para baixo; estes são os nove pontos da grelha da aplicação como frações do fotograma.)

**A linha de estado** abaixo do bloco diz onde está o ponto:

| Linha | Significado |
|---|---|
| `Desvio desligado.` | a caixa de verificação está desmarcada. |
| `Sem desvio — a câmara centra por si própria.` | ligado, mas X e Y são 0. |
| `À espera do Deep Tracking (o retângulo tem de estar visível).` | ligado, mas ainda sem caixa de seguimento. |
| `A definir o ponto …` | o comando está a caminho. |
| `A manter <spot> — a câmara reenquadrou (<n>× definido).` | a caixa de seguimento moveu-se para o ponto. |
| `Set: <spot> (<n>×) — the camera has not visibly re-framed yet.` | enviado, mas a caixa ainda não se moveu. |
| `A câmara não confirmou o ponto — nova tentativa em breve (não ao ritmo do ciclo, para a imagem se manter estável).` | uma definição falhada é repetida com pausas crescentes (0.6 s, depois até 4 s), não no tick do circuito. |

**Medido no dispositivo (2026-12-07).** Com o alvo em `x 0.267 / y 0.447` a caixa do motivo moveu-se
de `0.400 / 0.191` para `0.149 / 0.111` e assentou com o seu centro em `0.295 / 0.454` — o ponto
pedido, dentro de um centésimo do fotograma. A fila de cima (`y 0.223`) é limitada na margem do fotograma quando a
caixa da pessoa é alta: o marcador não consegue alcançá-la e a câmara fixa-a no topo — esse é o
comportamento da própria câmara, não uma falha no cliente, e é o que a aplicação também mostra. Como a
câmara nunca comunica o enquadramento de volta (nenhum `8318`), «aceite» não é «mantido», razão pela qual a
interface observa ela própria a caixa de seguimento e escreve «reenquadrou» ou «ainda não reenquadrou de forma visível».
E a margem esquerda não é o ponto: o comando quer o ponto do **centro** — enviar o tamanho da pessoa
em vez do marcador faz o comando parecer que não faz nada.

### Através do endpoint de controlo local

`POST /api/patrol/start`, `/api/patrol/stop` e `/api/patrol/toggle` comutam a patrulha (§19). Em
`GET /api/status` o seu estado aparece como os campos **`Patrol`** («Pendelt Slot 1 ↔ Slot 3 …», ausente
quando a patrulha está desligada) e **`TrackingOffset`** («X +0.15 / Y 0», ausente sem um desvio em execução) —
para que uma sala de controlo possa distinguir «desligado» de «o serviço não conhece esse campo».

### Estado de verificação

Ambos são cobertos por **testes unitários** (`tests/LunaBridge.Core.Tests/PatrolRunnerTests.cs`,
`TrackingOffsetTests.cs`): retidão e temporização da patrulha, viragem e permanência, a pausa
forçada, e o cálculo do ponto e as transições de estado do desvio.

**Medido no dispositivo (2026-12-07).** A troca de joystick da patrulha é linear a **0.0688 °/s por
unidade de joystick** (joystick 10 → 0.68 °/s, 30 → 2.05, 60 → 4.13), e o desvio foi medido contra uma pessoa
real: com o alvo em `x 0.267 / y 0.447` a caixa assentou com o seu centro em `0.295 / 0.454`.
O que fica aberto é que estas são medições únicas — se o mesmo se verifica para cada enquadramento e
cada pessoa é o próximo passo de medição, não um resultado terminado.

---

## 24. Repetição instantânea no PC

Os últimos segundos da câmara residem na memória do serviço e podem ser escritos em disco como um clipe
ao premir de um botão — sem tocar na câmara e sem interromper a gravação.

### Ativá-la

A memória intermédia está **desligada por predefinição** (custa memória; quem não precisa dela não deve pagar por ela).
O serviço ativa-a com dois interruptores:

| Interruptor | Significado |
|---|---|
| `--replay-seconds <n>` | comprimento da janela em segundos; `0` (predefinição) significa **desligado** |
| `--replay-dir <folder>` | pasta de destino; a predefinição é `Clips` junto ao exe do serviço |

O que é colocado em memória intermédia são os dados de imagem **codificados** (HEVC), não os fotogramas descodificados: 30 segundos são uns quantos
megabytes em vez de vários gigabytes. Guardar apenas reempacota, **não recodifica** — o clipe
é bit a bit o que a câmara entregou.

### Guardar

Três formas de fazer a mesma coisa:

* O botão **Guardar replay** no bloco *Gravação* da aplicação (visível assim que o serviço corre
  com uma memória intermédia; sem uma memória intermédia o bloco não é mostrado).
* O atalho **`Ctrl+Shift+R`** (`Ctrl+R` sozinho continua a alternar a gravação).
* `POST /api/replay/save` pelo endpoint de controlo local (§19) — p. ex. a partir de Stream Deck ou Companion.

O clipe começa sempre num **keyframe**, para que seja descodificável desde o seu primeiro fotograma. O nome do ficheiro
transporta o momento da gravação (`Replay_2026-12-06_11-04-33.mp4`) — que é o que as pessoas querem dizer com «agora
mesmo». A memória intermédia **não** é limpa ao guardar: duas repetições seguidas são um movimento normal, a segunda
não deve sair vazia.

Abaixo do botão a aplicação mostra quanto está atualmente em memória intermédia (`28,4 s / 41,2 MB gepuffert
(Fenster 30 s)`), o caminho do último clipe escrito — ou a razão da falha da última tentativa (p. ex.
«a memória intermédia está vazia», logo após um arranque).

### Estado de verificação

A memória intermédia e o remux são cobertos por **testes unitários** (`tests/LunaBridge.Core.Tests/ReplayBufferTests.cs`):
janela e teto de bytes, o corte no keyframe, um pedido mais curto, e um clipe sem keyframe (é
então marcado como tal). Um teste aciona o remux **com ffmpeg real** sobre o ficheiro de teste e sonda
o ficheiro de volta (o ffprobe comunica HEVC 1280×720, uma execução de descodificação completa conclui).

**Ainda não foi acionada nenhuma repetição contra uma câmara real** — esse é o próximo passo de medição.

---

## 25. Interface, mundo de cores e reposição

### As três disposições

O cliente pode ser reorganizado em **Interface** no cabeçalho — **Assistente**, **Cockpit** e
**Studio**. Todas as três chamam as **mesmas funções**; só a disposição difere, e a escolha é
memorizada.

| Disposição | O que mostra |
|---|---|
| **Assistente** | as três ações comuns em primeiro plano — **Iniciar gravação** (subtítulo *para o cartão da câmara*, ou **Parar gravação**, *a decorrer — parar aqui*), **Guardar os últimos segundos** (*repetição instantânea da imagem ao vivo*) e **Alinhar a cabeça** (*centrar, acordar ou chamar um preset*). Uma linha de estado acompanha a câmara (`A verificar a câmara …`, `A câmara <name> está pronta — a imagem está a funcionar a <n> fps.`, `A câmara <name> está ligada — a imagem ainda está pendente.`, `Camera <name> is not connected — "Connect Wi-Fi" is under "More".`). Tudo o resto está sob o expansor **Mais — cabeça, presets, caminho da imagem, ligação, diagnóstico**. |
| **Cockpit** | o painel completo — o conteúdo por trás dos separadores **Câmara**, **Imagem**, **Diagnóstico** e **Registo**. Esta é a disposição que §5 descreve. |
| **Studio** | controlo à esquerda, uma grande pré-visualização ao vivo à direita. |

### O mundo de cores

O interruptor do **mundo de cores** fica no cabeçalho (tooltip `Alternar esquema de cores (atual: …)`) e
alterna **Igual ao Windows**, **Claro** e **Escuro**. No mundo escuro as **barras de título** do Windows são
pintadas juntamente com a janela — caso contrário, uma faixa clara ficaria por cima de uma janela escura. O tema é
aplicado antes de a primeira janela ser desenhada, para que nada pisca a branco no arranque.

### Reposição por janela

Cada janela de definições tem um botão **Repor**. Ele repõe **os campos dessa janela** nos seus
valores predefinidos — nada mais. Pede primeiro: *«Repor todos os campos desta janela nos valores predefinidos? O emparelhamento
com a câmara mantém-se.»* O acoplamento à câmara é **mantido** (a chave Wi-Fi, a câmara emparelhada, o
adaptador escolhido) e **nada é escrito até premir Guardar** — o registo diz então *«Campos repostos
nos valores predefinidos — ainda não guardados.»* Uma reposição que não queria ainda pode ser descartada
fechando a janela sem guardar.

Para a janela principal ver §5; para a patrulha e o enquadramento do seguimento ver §23.

---

O LunaBridge é um projeto independente, não afiliado à Insta360 (Arashi Vision Inc.).
«Insta360» e «Luna» são marcas registadas da Arashi Vision Inc., usadas aqui apenas para identificação.
Licença: Apache-2.0.
