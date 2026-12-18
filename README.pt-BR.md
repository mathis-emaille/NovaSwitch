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
  Um pequeno app da bandeja do Windows para headsets sem fio SteelSeries. Desligue o headset ou saia do alcance, e o NovaSwitch passa o Sonar para os alto-falantes. Ligue de novo, e tudo volta: saída, microfone, equalizador e volumes.
</p>

<p align="center">
  <a href="https://github.com/mathis-emaille/NovaSwitch/releases/latest">Baixar</a> ·
  <a href="#recursos">Recursos</a> ·
  <a href="#uso">Uso</a> ·
  <a href="#compatibilidade">Compatibilidade</a> ·
  <a href="#compilar">Compilar</a>
</p>

<p align="center">
  <a href="https://github.com/mathis-emaille/NovaSwitch/releases/latest"><img src="https://img.shields.io/github/v/release/mathis-emaille/NovaSwitch?label=vers%C3%A3o" alt="Versão mais recente"></a>
  <a href="https://github.com/mathis-emaille/NovaSwitch/releases"><img src="https://img.shields.io/github/downloads/mathis-emaille/NovaSwitch/total?label=downloads" alt="Downloads"></a>
  <img src="https://img.shields.io/badge/plataforma-Windows%2010%20%7C%2011-0078D6?logo=windows&logoColor=white" alt="Windows 10 e 11">
  <img src="https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet&logoColor=white" alt=".NET 10">
  <a href="https://paypal.me/MathisEma"><img src="https://img.shields.io/badge/PayPal-Apoie%20o%20projeto-00457C?logo=paypal&logoColor=white" alt="Apoiar pelo PayPal"></a>
</p>

---

## Recursos

- **Dois perfis.** O perfil A é aplicado com o headset conectado, e o perfil B quando ele não está.
- **Controle total do Sonar.** Saída de escuta, microfone, o perfil de equalizador de cada canal, e o volume e o mudo de cada canal, no mix de escuta e no mix da transmissão.
- **Só o que você escolher.** Cada ajuste é opcional: deixado em *Não alterar*, o NovaSwitch nunca mexe nele.
- **Copiar do Sonar.** Ajuste o Sonar do seu jeito e salve em um perfil com um clique.
- **Quatro modos.** **Auto** segue o headset; **Perfil A** ou **Perfil B** mantém um; **Pausa** não muda nada.
- **Leve.** Quase nada de CPU em repouso. A janela só usa memória enquanto está aberta.

## Requisitos

- Windows 10 ou 11
- SteelSeries GG com o Sonar no modo Streamer
- Um Arctis Nova Pro Wireless ou outro headset sem fio SteelSeries (veja [Compatibilidade](#compatibilidade))

## Instalação

Baixe o `NovaSwitch-Setup.exe` da [versão mais recente](https://github.com/mathis-emaille/NovaSwitch/releases/latest) e execute. O NovaSwitch fica na área de notificação e inicia com o Windows. Seus ajustes de uma versão anterior são mantidos.

## Uso

### A janela

<img src="docs/assets/window.pt-BR.png" alt="A janela do NovaSwitch" width="400" align="right">

Clique duas vezes no ícone, ou escolha **Abrir o NovaSwitch** no painel.

- **No topo**: o estado do headset e o modo.
- **Perfil A · Headset conectado** e **Perfil B · Headset desconectado**: o que o NovaSwitch aplica em cada caso.
- **Roteamento**: saída de escuta e microfone. *Detectado* segue o seu headset.
- **Equalizador**: um perfil do Sonar por canal. Seus perfis e favoritos aparecem primeiro, com busca.
- **Mix de escuta** e **Mix da transmissão**: ative uma linha para guardar o volume e o mudo dela no perfil.
- **Copiar do Sonar** preenche o perfil com o estado atual do Sonar.

Editar o perfil ativo aplica na hora. O equalizador e os volumes são aplicados na troca de perfil, então você ainda pode ajustá-los à mão no Sonar.

<br clear="right">

### O painel

<img src="docs/assets/menu.pt-BR.png" alt="O painel do NovaSwitch" width="300" align="right">

Clique no ícone para o essencial: o estado atual, o modo, o headset se você tiver vários, e **Iniciar com o Windows**.

O NovaSwitch segue o idioma do Windows, ou o escolhido em **Idioma** na janela.

<br clear="right">

## Como funciona

![Como o NovaSwitch funciona, em quatro passos](docs/assets/how-it-works.pt-BR.svg)

O NovaSwitch lê a conexão sem fio do headset no SteelSeries GG e aplica o perfil correspondente pela API local do Sonar, enviando só o que muda. Detalhes (em inglês) em [docs/how-it-works.md](docs/how-it-works.md).

## Compatibilidade

| Headset | Status |
| --- | --- |
| Arctis Nova Pro Wireless | Testado |
| Arctis Nova Pro Wireless para Xbox, Nova Pro Omni, Nova Elite | Experimental |
| Headsets com dongle USB (Nova 7, 5, 4, 3 Wireless, Arctis 7+, 9) | Experimental |
| Arctis Pro Wireless (2017) | Improvável |

Testou outro headset? Abra uma issue com a saída de `NovaSwitch.exe --check check.txt`.

## Privacidade

O NovaSwitch envia estatísticas de uso anônimas (ID aleatório, versão, idioma). Desative **Estatísticas de uso** na janela para não enviar. [O que é enviado](docs/how-it-works.md#usage-statistics).

## Compilar

`.\install.ps1` com o SDK do .NET 10. Veja [docs/development.md](docs/development.md).

## Aviso

O NovaSwitch não é afiliado à SteelSeries. Ele usa APIs locais não documentadas do SteelSeries GG.
