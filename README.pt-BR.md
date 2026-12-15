<p align="center">
  <img src="docs/assets/header.pt-BR.svg" alt="NovaSwitch: o áudio do Sonar segue o seu headset Arctis Nova Pro e passa para as caixas de som quando ele desliga" width="100%">
</p>

<h1 align="center">NovaSwitch</h1>

<p align="center">
  <a href="README.md">English</a> ·
  <a href="README.fr.md">Français</a> ·
  <a href="README.es.md">Español</a> ·
  <a href="README.de.md">Deutsch</a> ·
  <b>Português</b> ·
  <a href="README.zh-CN.md">简体中文</a>
</p>

<p align="center">
  <b>Seu som segue o seu headset.</b><br>
  Um pequeno app da bandeja do Windows para o SteelSeries Arctis Nova Pro Wireless. Quando o
  headset desliga ou sai do alcance do rádio, ele muda a saída monitoring do Sonar para as suas
  caixas de som. Quando o headset volta, ele devolve o som ao headset.
</p>

<p align="center">
  <a href="https://github.com/mathis-emaille/NovaSwitch/releases/latest">Baixar</a> ·
  <a href="#uso">Uso</a> ·
  <a href="#como-funciona">Como funciona</a> ·
  <a href="#compilar-a-partir-do-código">Compilar</a>
</p>

<p align="center">
  <a href="https://github.com/mathis-emaille/NovaSwitch/releases/latest"><img src="https://img.shields.io/github/v/release/mathis-emaille/NovaSwitch?label=vers%C3%A3o" alt="Versão mais recente"></a>
  <a href="https://github.com/mathis-emaille/NovaSwitch/releases"><img src="https://img.shields.io/github/downloads/mathis-emaille/NovaSwitch/total?label=downloads" alt="Downloads"></a>
  <img src="https://img.shields.io/badge/plataforma-Windows%2010%20%7C%2011-0078D6?logo=windows&logoColor=white" alt="Windows 10 e 11">
  <img src="https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet&logoColor=white" alt=".NET 10">
  <a href="https://paypal.me/MathisEma"><img src="https://img.shields.io/badge/PayPal-Apoie%20o%20projeto-00457C?logo=paypal&logoColor=white" alt="Apoiar pelo PayPal"></a>
</p>

---

## Requisitos

- Windows 10 ou 11 (x64)
- SteelSeries GG com o Sonar no modo Streamer
- Arctis Nova Pro Wireless ou outro headset sem fio SteelSeries (veja [Compatibilidade](#compatibilidade))

## Compatibilidade

O NovaSwitch lê o estado do link que o SteelSeries GG informa para um transmissor sem fio. O GG trata uma estação base e um dongle USB da mesma forma (um transmissor pareado com um headset), então a ideia não se limita às estações base. O NovaSwitch detecta o headset sem fio que o GG informa e o memoriza. Se o GG informar vários, escolha um em **Headset** no painel. Só o Arctis Nova Pro Wireless foi testado; os outros modelos são experimentais.

| Headset | Transmissor | Situação |
| --- | --- | --- |
| Arctis Nova Pro Wireless (PC, PlayStation) | Estação base | Compatível e testado |
| Arctis Nova Pro Wireless para Xbox (preto, branco) | Estação base | Experimental: mesma estação base, detectado automaticamente |
| Arctis Nova Pro Omni | Transmissor | Experimental, não testado |
| Arctis Nova Elite | Game Hub | Experimental, não testado |
| Arctis Nova 7, Nova 5, Nova 4, Nova 3 Wireless, Arctis 7+, Arctis 9 | Dongle USB | Experimental, não testado. O GG informa esses dongles como estações base |
| Arctis Pro Wireless (2017) | Estação base | Improvável: o GG não o trata como um par de transmissor e headset |

Se você tem um desses headsets, conte se funciona: rode o [diagnóstico](#diagnóstico) e abra uma issue com o resultado.

## Instalação

Baixe o `NovaSwitch-Setup.exe` na [versão mais recente](https://github.com/mathis-emaille/NovaSwitch/releases/latest) e execute. O NovaSwitch abre na área de notificação com o seu ícone e inicia com o Windows por padrão.

## Uso

Clique no ícone para abrir o painel do NovaSwitch. Clique em qualquer outro lugar ou pressione `Esc` para fechar. O painel segue o idioma de exibição do Windows (inglês, francês, espanhol, alemão, português ou chinês, e inglês nos demais casos). Você também pode escolher um idioma em **Idioma** no painel.

<p align="center"><img src="docs/assets/menu.pt-BR.png" alt="O painel do NovaSwitch" width="340"></p>

| Item | Significado |
| --- | --- |
| Headset conectado | Saída usada com o headset conectado |
| Headset desconectado | Saída usada com o headset desconectado |
| Troca automática | Liga ou desliga a troca automática |
| Idioma | Idioma do painel. Automático segue o Windows |
| Iniciar com o Windows | Inicia o NovaSwitch quando você entra no Windows. Ligado por padrão |
| Estatísticas de uso | Envia estatísticas de uso básicas |
| Atualizações | Procura versões no GitHub Releases |
| Atualizar | Reconecta ao GG e recarrega a lista de saídas |
| Sair | Sai. O roteamento atual fica como está |

O topo do painel mostra o estado atual, por exemplo `Conectado → Headset`.

## Como funciona

![Como o NovaSwitch funciona, em quatro passos](docs/assets/how-it-works.pt-BR.svg)

1. **Encontrar o GG.** O NovaSwitch lê `%PROGRAMDATA%\SteelSeries\GG\coreProps.json` para obter os endereços locais do motor do GG e do Sonar. Ele só aceita endereços `127.0.0.1`.
2. **Ler o link de rádio.** A cada 500 ms ele pede `/v1/wirelessDeviceConnectionStatus` ao motor do GG e lê `isConnected` da estação base Nova Pro. É o link de rádio entre o headset e a base, não um estado USB nem de um dispositivo de áudio do Windows.
3. **Confirmar a mudança.** Quando o estado muda, ele espera 150 ms e lê o link de novo, para que uma queda curta não mude o seu áudio.
4. **Trocar o monitoring do Sonar.** Ele lê o redirecionamento atual do fluxo `monitoring` no Sonar e, se preciso, envia um `PUT` para `/streamRedirections/monitoring/deviceId/{id}` com a saída escolhida para esse estado. Depois lê o valor de volta para confirmar a troca.
5. **Manter sincronizado.** A cada 30 segundos ele recarrega a lista de saídas e reaplica a regra se outra coisa mudou a saída. Se o GG ou o Sonar não responderem, ele tenta de novo a cada 6 segundos.

Só a saída monitoring muda. A mixagem de streaming e todas as outras configurações do Sonar ficam intactas. Sair do alcance tem o mesmo efeito de desligar o headset, então o som pode tocar nas caixas quando você se afasta. Desative **Troca automática** para manter uma escolha manual.

## Atualizações

Quando o repositório for público, o NovaSwitch consultará o GitHub Releases e avisará quando houver uma versão nova. Escolha **Instalar** na parte de baixo do painel para baixar o instalador, verificar o hash SHA-256 e abri-lo.

## Estatísticas de uso

O ping de uso, opcional, envia ao serviço Apps Stats o nome do app, um ID de instalação aleatório e persistente, a versão do app e o idioma da interface. Ele é enviado logo após a abertura e depois a cada 12 horas. As estatísticas vêm ativadas por padrão. Desative **Estatísticas de uso** no painel para parar de enviá-las.

## Configurações e desinstalação

As configurações ficam em `%LOCALAPPDATA%\NovaSwitch\settings.json`.

Desinstale o NovaSwitch pelos Aplicativos instalados do Windows. Para apagar também as configurações, exclua `%LOCALAPPDATA%\NovaSwitch`.

## Compilar a partir do código

Com o SDK do .NET 10 no Windows, execute no PowerShell:

```powershell
.\install.ps1
```

Isso publica o app em `%LOCALAPPDATA%\Programs\NovaSwitch`, cria um atalho no menu Iniciar e o abre. O NovaSwitch detecta a saída do headset e procura uma saída de caixas de som. Você pode escolher as duas saídas no painel.

Com o NSIS instalado, execute `.\installer\build.ps1` para gerar o instalador x64 independente. O GitHub Actions o compila a cada push e pull request. Uma tag igual à versão do arquivo de projeto o publica em Releases.

| Arquivo | Função |
| --- | --- |
| `Program.cs` | Ícone da bandeja, consulta e lógica de troca |
| `Flyout.cs` | Painel da bandeja |
| `Sonar.cs` | Chamadas às APIs locais do GG e do Sonar |
| `Config.cs` | Modelo e armazenamento das configurações |
| `L10n.cs` | Textos da interface nos seis idiomas do README |

### Diagnóstico

As APIs do GG e do Sonar são internas e podem mudar com as atualizações do GG. Para verificar se ainda funcionam:

```powershell
dotnet run -- --check "$PWD\check.txt"
```

Isso lê o estado do link e a saída monitoring e grava ambos em `check.txt`. Para testar uma transição real, silencie a fonte, desligue e ligue o headset e observe a saída pessoal no Sonar a cada passo.

### Visuais do README

`docs/assets/header.svg` e `docs/assets/how-it-works.svg` são SVGs animados gerados por `docs/assets/build-headers.py`, com um `header.<idioma>.svg` e um `how-it-works.<idioma>.svg` para cada README traduzido. Edite o script e rode-o de novo, nunca os SVGs à mão.

O logo vem de `docs/assets/build-logo.py` (precisa do Pillow). Ele gera `docs/assets/logo.svg`, `docs/assets/logo.png` e `Nova.ico`, o ícone do app, da bandeja e do instalador. Rode-o primeiro, porque o cabeçalho incorpora o logo:

```powershell
pip install Pillow
python docs/assets/build-logo.py
python docs/assets/build-headers.py
```

`docs/assets/menu.png` é gerado pelo próprio app, com conteúdo de exemplo: `NovaSwitch.exe --preview docs\assets\menu.png en`, e `menu.<idioma>.png` para cada idioma, por exemplo `NovaSwitch.exe --preview docs\assets\menu.pt-BR.png pt-BR`.

## Aviso

O NovaSwitch não é afiliado à SteelSeries. Ele usa APIs locais não documentadas do SteelSeries GG.
