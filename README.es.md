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
  Una pequeña aplicación de la bandeja de Windows para los auriculares inalámbricos SteelSeries. Apaga los auriculares o sal de su alcance, y NovaSwitch pasa Sonar a tus altavoces. Enciéndelos de nuevo y todo vuelve: salida, micrófono, ecualizador y volúmenes.
</p>

<p align="center">
  <a href="https://github.com/mathis-emaille/NovaSwitch/releases/latest">Descargar</a> ·
  <a href="#funciones">Funciones</a> ·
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

## Funciones

- **Dos perfiles.** El perfil A se aplica con los auriculares conectados y el perfil B cuando no lo están.
- **Control completo de Sonar.** Salida de escucha, micrófono, el perfil de ecualizador de cada canal, y el volumen y el silencio de cada canal, en la mezcla de escucha y en la del stream.
- **Solo lo que eliges.** Cada ajuste es opcional: si lo dejas en *No modificar*, NovaSwitch nunca lo toca.
- **Copiar de Sonar.** Ajusta Sonar a tu gusto y guárdalo en un perfil con un clic.
- **Cuatro modos.** **Auto** sigue a los auriculares; **Perfil A** o **Perfil B** mantiene uno; **Pausa** no cambia nada.
- **Ligera.** Casi nada de CPU en reposo. La ventana solo usa memoria mientras está abierta.

## Requisitos

- Windows 10 u 11
- SteelSeries GG con Sonar en modo Streamer
- Unos Arctis Nova Pro Wireless u otros auriculares inalámbricos SteelSeries (ver [Compatibilidad](#compatibilidad))

## Instalación

Descarga `NovaSwitch-Setup.exe` de la [última versión](https://github.com/mathis-emaille/NovaSwitch/releases/latest) y ejecútalo. NovaSwitch vive en el área de notificación y se inicia con Windows. Se conservan tus ajustes de una versión anterior.

## Uso

### La ventana

<img src="docs/assets/window.es.png" alt="La ventana de NovaSwitch" width="400" align="right">

Haz doble clic en el icono, o elige **Abrir NovaSwitch** en el panel.

- **Arriba**: el estado de los auriculares y el modo.
- **Perfil A · Auriculares conectados** y **Perfil B · Auriculares desconectados**: lo que NovaSwitch aplica en cada caso.
- **Enrutamiento**: salida de escucha y micrófono. *Detectados* sigue a tus auriculares.
- **Ecualizador**: un perfil de Sonar por canal. Tus perfiles y favoritos aparecen primero, con un buscador.
- **Mezcla de escucha** y **Mezcla del stream**: activa una fila para guardar su volumen y su silencio en el perfil.
- **Copiar de Sonar** rellena el perfil con el estado actual de Sonar.

Al editar el perfil activo se aplica al momento. El ecualizador y los volúmenes se aplican al cambiar de perfil, así que puedes seguir ajustándolos a mano en Sonar.

<br clear="right">

### El panel

<img src="docs/assets/menu.es.png" alt="El panel de NovaSwitch" width="300" align="right">

Haz clic en el icono para lo esencial: el estado actual, el modo, los auriculares si tienes varios, e **Iniciar con Windows**.

NovaSwitch sigue el idioma de Windows, o el que elijas en **Idioma** en la ventana.

<br clear="right">

## Cómo funciona

![Cómo funciona NovaSwitch, en cuatro pasos](docs/assets/how-it-works.es.svg)

NovaSwitch lee el enlace inalámbrico de los auriculares en SteelSeries GG y aplica el perfil correspondiente mediante la API local de Sonar, enviando solo lo que cambia. Detalles (en inglés) en [docs/how-it-works.md](docs/how-it-works.md).

## Compatibilidad

| Auriculares | Estado |
| --- | --- |
| Arctis Nova Pro Wireless | Probado |
| Arctis Nova Pro Wireless para Xbox, Nova Pro Omni, Nova Elite | Experimental |
| Auriculares con dongle USB (Nova 7, 5, 4, 3 Wireless, Arctis 7+, 9) | Experimental |
| Arctis Pro Wireless (2017) | Poco probable |

¿Has probado otros auriculares? Abre una issue con el resultado de `NovaSwitch.exe --check check.txt`.

## Privacidad

NovaSwitch envía estadísticas de uso anónimas (ID aleatorio, versión, idioma). Desactiva **Estadísticas de uso** en la ventana para no enviarlas. [Qué se envía](docs/how-it-works.md#usage-statistics).

## Compilar

`.\install.ps1` con el SDK de .NET 10. Ver [docs/development.md](docs/development.md).

## Aviso

NovaSwitch no está afiliado a SteelSeries. Usa API locales no documentadas de SteelSeries GG.
