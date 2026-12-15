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
  <a href="#cómo-funciona">Cómo funciona</a> ·
  <a href="#compilar-desde-el-código">Compilar</a>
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

- Windows 10 u 11 (x64)
- SteelSeries GG con Sonar en modo Streamer
- Arctis Nova Pro Wireless u otros auriculares inalámbricos SteelSeries (consulta [Compatibilidad](#compatibilidad))

## Compatibilidad

NovaSwitch lee el estado del enlace que SteelSeries GG indica para un transmisor inalámbrico. GG trata igual una estación base y un dongle USB (un transmisor emparejado con unos auriculares), así que el método no se limita a las estaciones base. NovaSwitch detecta los auriculares inalámbricos que indica GG y los recuerda. Si GG indica varios, elige uno con **Auriculares** en el panel. Solo se han probado los Arctis Nova Pro Wireless; los demás modelos son experimentales.

| Auriculares | Transmisor | Estado |
| --- | --- | --- |
| Arctis Nova Pro Wireless (PC, PlayStation) | Estación base | Compatibles y probados |
| Arctis Nova Pro Wireless para Xbox (negro, blanco) | Estación base | Experimental: misma estación base, detección automática |
| Arctis Nova Pro Omni | Transmisor | Experimental, sin probar |
| Arctis Nova Elite | Game Hub | Experimental, sin probar |
| Arctis Nova 7, Nova 5, Nova 4, Nova 3 Wireless, Arctis 7+, Arctis 9 | Dongle USB | Experimental, sin probar. GG presenta estos dongles como estaciones base |
| Arctis Pro Wireless (2017) | Estación base | Poco probable: GG no los gestiona como un par de transmisor y auriculares |

Si tienes alguno de estos auriculares, cuéntanos si funciona: ejecuta el [diagnóstico](#diagnóstico) y abre una issue con el resultado.

## Instalación

Descarga `NovaSwitch-Setup.exe` desde la [última versión](https://github.com/mathis-emaille/NovaSwitch/releases/latest) y ejecútalo. NovaSwitch se abre en el área de notificación con su icono y se inicia con Windows por defecto.

## Uso

Haz clic en el icono para abrir el panel de NovaSwitch. Haz clic en cualquier otro sitio o pulsa `Esc` para cerrarlo. El panel sigue el idioma de Windows (inglés, francés, español, alemán, portugués o chino, y si no, inglés). También puedes elegir un idioma en **Idioma** en el panel.

<p align="center"><img src="docs/assets/menu.es.png" alt="El panel de NovaSwitch" width="340"></p>

| Elemento | Significado |
| --- | --- |
| Auriculares conectados | Salida que se usa con los auriculares conectados |
| Auriculares desconectados | Salida que se usa con los auriculares desconectados |
| Cambio automático | Activa o desactiva el cambio automático |
| Idioma | Idioma del panel. Automático sigue a Windows |
| Iniciar con Windows | Inicia NovaSwitch al iniciar sesión. Activado por defecto |
| Estadísticas de uso | Envía estadísticas de uso básicas |
| Actualizaciones | Busca versiones en GitHub Releases |
| Actualizar | Se reconecta a GG y recarga la lista de salidas |
| Salir | Sale. El enrutamiento actual se queda como está |

La parte superior del panel muestra el estado actual, por ejemplo `Conectados → Headset`.

## Cómo funciona

![Cómo funciona NovaSwitch, en cuatro pasos](docs/assets/how-it-works.es.svg)

1. **Encontrar GG.** NovaSwitch lee `%PROGRAMDATA%\SteelSeries\GG\coreProps.json` para obtener las direcciones locales del motor de GG y de Sonar. Solo acepta direcciones `127.0.0.1`.
2. **Leer el enlace de radio.** Cada 500 ms pide `/v1/wirelessDeviceConnectionStatus` al motor de GG y lee `isConnected` de la estación base Nova Pro. Es el enlace de radio entre los auriculares y su base, no un estado USB ni de un dispositivo de audio de Windows.
3. **Confirmar el cambio.** Cuando el estado cambia, espera 150 ms y vuelve a leer el enlace, para que un corte breve no mueva tu audio.
4. **Cambiar el monitoring de Sonar.** Lee la redirección actual del flujo `monitoring` en Sonar y, si hace falta, envía un `PUT` a `/streamRedirections/monitoring/deviceId/{id}` con la salida elegida para ese estado. Después vuelve a leer el valor para confirmar el cambio.
5. **Mantenerse en sincronía.** Cada 30 segundos recarga la lista de salidas y vuelve a aplicar la regla si otra cosa cambió la salida. Si GG o Sonar no responden, lo reintenta cada 6 segundos.

Solo cambia la salida monitoring. La mezcla de streaming y el resto de ajustes de Sonar no se tocan. Salir del alcance tiene el mismo efecto que apagar los auriculares, así que el sonido puede pasar a los altavoces cuando te alejas. Desactiva **Cambio automático** para mantener una elección manual.

## Actualizaciones

Cuando el repositorio sea público, NovaSwitch consultará GitHub Releases y te avisará si hay una versión nueva. Elige **Instalar** en la parte inferior del panel para descargar el instalador, verificar su huella SHA-256 y abrirlo.

## Estadísticas de uso

El ping de uso, opcional, envía al servicio Apps Stats el nombre de la aplicación, un identificador de instalación aleatorio y persistente, la versión de la aplicación y el idioma de la interfaz. Se envía poco después de iniciar y luego cada 12 horas. Las estadísticas están activadas por defecto. Desactiva **Estadísticas de uso** en el panel para dejar de enviarlas.

## Ajustes y desinstalación

Los ajustes se guardan en `%LOCALAPPDATA%\NovaSwitch\settings.json`.

Desinstala NovaSwitch desde Aplicaciones instaladas de Windows. Para borrar también los ajustes, elimina `%LOCALAPPDATA%\NovaSwitch`.

## Compilar desde el código

Con el SDK de .NET 10 en Windows, ejecuta desde PowerShell:

```powershell
.\install.ps1
```

Esto publica la aplicación en `%LOCALAPPDATA%\Programs\NovaSwitch`, crea un acceso directo en el menú Inicio y la inicia. NovaSwitch detecta la salida de los auriculares y busca una salida de altavoces. Puedes elegir ambas salidas desde el panel.

Con NSIS instalado, ejecuta `.\installer\build.ps1` para obtener el instalador x64 autónomo. GitHub Actions lo compila en cada push y pull request. Un tag que coincida con la versión del archivo de proyecto lo publica en Releases.

| Archivo | Función |
| --- | --- |
| `Program.cs` | Icono de la bandeja, sondeo y lógica de cambio |
| `Flyout.cs` | Panel de la bandeja |
| `Sonar.cs` | Llamadas a las API locales de GG y Sonar |
| `Config.cs` | Modelo y almacenamiento de los ajustes |
| `L10n.cs` | Textos de la interfaz en los seis idiomas del README |

### Diagnóstico

Las API de GG y Sonar son internas y pueden cambiar con las actualizaciones de GG. Para comprobar que siguen funcionando:

```powershell
dotnet run -- --check "$PWD\check.txt"
```

Esto lee el estado del enlace y la salida monitoring y los escribe en `check.txt`. Para probar una transición real, silencia la fuente, apaga y enciende los auriculares y mira la salida personal en Sonar en cada paso.

### Visuales del README

`docs/assets/header.svg` y `docs/assets/how-it-works.svg` son SVG animados generados por `docs/assets/build-headers.py`, con un `header.<idioma>.svg` y un `how-it-works.<idioma>.svg` por cada README traducido. Edita el script y vuelve a ejecutarlo, nunca los SVG a mano.

El logo sale de `docs/assets/build-logo.py` (requiere Pillow). Genera `docs/assets/logo.svg`, `docs/assets/logo.png` y `Nova.ico`, el icono de la aplicación, de la bandeja y del instalador. Ejecútalo primero, porque la cabecera incluye el logo:

```powershell
pip install Pillow
python docs/assets/build-logo.py
python docs/assets/build-headers.py
```

`docs/assets/menu.png` lo genera la propia aplicación con contenido de ejemplo: `NovaSwitch.exe --preview docs\assets\menu.png en`, y `menu.<idioma>.png` para cada idioma, por ejemplo `NovaSwitch.exe --preview docs\assets\menu.es.png es`.

## Aviso

NovaSwitch no está afiliado a SteelSeries. Usa API locales no documentadas de SteelSeries GG.
