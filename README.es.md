<p align="center">
  <img src="docs/assets/header.es.svg" alt="NovaSwitch: el audio de Sonar sigue a tus auriculares Arctis Nova Pro y pasa a los altavoces cuando se apagan" width="100%">
</p>

<h1 align="center">NovaSwitch</h1>

<p align="center">
  <a href="README.md">English</a> ·
  <a href="README.fr.md">Français</a> ·
  <b>Español</b> ·
  <a href="README.de.md">Deutsch</a> ·
  <a href="README.pt-BR.md">Português</a> ·
  <a href="README.zh-CN.md">简体中文</a>
</p>

<p align="center">
  <b>Tu sonido sigue a tus auriculares.</b><br>
  Una pequeña aplicación de la bandeja de Windows para los SteelSeries Arctis Nova Pro Wireless.
  Cuando los auriculares se apagan o salen del alcance de radio, mueve la salida monitoring de Sonar
  a tus altavoces. Cuando vuelven, devuelve el sonido a los auriculares.
</p>

<p align="center">
  <a href="https://github.com/mathis-emaille/NovaSwitch/releases/latest">Descargar</a> ·
  <a href="#uso">Uso</a> ·
  <a href="#compatibilidad">Compatibilidad</a> ·
  <a href="#compilar">Compilar</a>
</p>

<p align="center">
  <a href="https://github.com/mathis-emaille/NovaSwitch/releases/latest"><img src="https://img.shields.io/github/v/release/mathis-emaille/NovaSwitch?label=versi%C3%B3n" alt="Última versión"></a>
  <a href="https://github.com/mathis-emaille/NovaSwitch/releases"><img src="https://img.shields.io/github/downloads/mathis-emaille/NovaSwitch/total?label=descargas" alt="Descargas"></a>
  <img src="https://img.shields.io/badge/plataforma-Windows%2010%20%7C%2011-0078D6?logo=windows&logoColor=white" alt="Windows 10 y 11">
  <img src="https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet&logoColor=white" alt=".NET 10">
  <a href="https://paypal.me/MathisEma"><img src="https://img.shields.io/badge/PayPal-Apoyar%20el%20proyecto-00457C?logo=paypal&logoColor=white" alt="Apoyar en PayPal"></a>
</p>

---

## Requisitos

- Windows 10 u 11
- SteelSeries GG con Sonar en modo Streamer
- Unos Arctis Nova Pro Wireless u otros auriculares inalámbricos SteelSeries (consulta [Compatibilidad](#compatibilidad))

## Instalación

Descarga `NovaSwitch-Setup.exe` desde la [última versión](https://github.com/mathis-emaille/NovaSwitch/releases/latest) y ejecútalo. NovaSwitch se queda en el área de notificación y se inicia con Windows.

## Uso

Haz clic en el icono para abrir el panel. Elige la salida para cuando los auriculares están encendidos y la de cuando están apagados; NovaSwitch hace el resto.

<p align="center"><img src="docs/assets/menu.es.png" alt="El panel de NovaSwitch" width="368"></p>

El panel sigue el idioma de Windows, o el que elijas en **Idioma**.

## Cómo funciona

![Cómo funciona NovaSwitch, en cuatro pasos](docs/assets/how-it-works.es.svg)

NovaSwitch lee el enlace inalámbrico de los auriculares en SteelSeries GG y solo cambia la salida monitoring de Sonar. Detalles (en inglés) en [docs/how-it-works.md](docs/how-it-works.md).

## Compatibilidad

| Auriculares | Estado |
| --- | --- |
| Arctis Nova Pro Wireless | Probados |
| Arctis Nova Pro Wireless para Xbox, Nova Pro Omni, Nova Elite | Experimental |
| Auriculares con dongle USB (Nova 7, 5, 4, 3 Wireless, Arctis 7+, 9) | Experimental |
| Arctis Pro Wireless (2017) | Poco probable |

¿Has probado otros auriculares? Abre una issue con el resultado de `NovaSwitch.exe --check check.txt`.

## Privacidad

NovaSwitch envía estadísticas de uso anónimas (ID aleatorio, versión, idioma). Desactiva **Estadísticas de uso** en el panel para dejar de enviarlas. [Qué se envía](docs/how-it-works.md#usage-statistics).

## Compilar

`.\install.ps1` con el SDK de .NET 10. Consulta [docs/development.md](docs/development.md).

## Aviso

NovaSwitch no está afiliado a SteelSeries. Usa API locales no documentadas de SteelSeries GG.
