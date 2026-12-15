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

## Requisitos

- Windows 10 ou 11
- SteelSeries GG com o Sonar no modo Streamer
- Um Arctis Nova Pro Wireless ou outro headset sem fio SteelSeries (veja [Compatibilidade](#compatibilidade))

## Instalação

Baixe o `NovaSwitch-Setup.exe` na [versão mais recente](https://github.com/mathis-emaille/NovaSwitch/releases/latest) e execute. O NovaSwitch fica na área de notificação e inicia com o Windows.

## Uso

Clique no ícone para abrir o painel. Escolha a saída para quando o headset está ligado e a para quando está desligado; o NovaSwitch cuida do resto.

<p align="center"><img src="docs/assets/menu.pt-BR.png" alt="O painel do NovaSwitch" width="368"></p>

O painel segue o idioma do Windows, ou o escolhido em **Idioma**.

## Como funciona

![Como o NovaSwitch funciona, em quatro passos](docs/assets/how-it-works.pt-BR.svg)

O NovaSwitch lê o link sem fio do headset no SteelSeries GG e só muda a saída monitoring do Sonar. Detalhes (em inglês) em [docs/how-it-works.md](docs/how-it-works.md).

## Compatibilidade

| Headset | Situação |
| --- | --- |
| Arctis Nova Pro Wireless | Testado |
| Arctis Nova Pro Wireless para Xbox, Nova Pro Omni, Nova Elite | Experimental |
| Headsets com dongle USB (Nova 7, 5, 4, 3 Wireless, Arctis 7+, 9) | Experimental |
| Arctis Pro Wireless (2017) | Improvável |

Testou outro headset? Abra uma issue com o resultado de `NovaSwitch.exe --check check.txt`.

## Privacidade

O NovaSwitch envia estatísticas de uso anônimas (ID aleatório, versão, idioma). Desative **Estatísticas de uso** no painel para parar de enviá-las. [O que é enviado](docs/how-it-works.md#usage-statistics).

## Compilar

`.\install.ps1` com o SDK do .NET 10. Veja [docs/development.md](docs/development.md).

## Aviso

O NovaSwitch não é afiliado à SteelSeries. Ele usa APIs locais não documentadas do SteelSeries GG.
