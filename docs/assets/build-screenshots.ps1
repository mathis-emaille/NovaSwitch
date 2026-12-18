# Renders the README pictures of the app, one set per language, with sample data only:
# menu.png and window.png (English), menu.<lang>.png and window.<lang>.png.
# Usage: .\docs\assets\build-screenshots.ps1   (needs the .NET 10 SDK)
$ErrorActionPreference = 'Stop'
$root = Resolve-Path "$PSScriptRoot\..\.."
dotnet build "$root\NovaSwitch.csproj" -c Release --nologo -v quiet
if ($LASTEXITCODE) { throw 'Build failed' }
$exe = Join-Path $root 'bin\Release\net10.0-windows\NovaSwitch.exe'
foreach ($lang in 'en', 'fr', 'es', 'de', 'pt-BR', 'zh-CN') {
    $suffix = if ($lang -eq 'en') { '' } else { ".$lang" }
    & $exe --preview "$PSScriptRoot\menu$suffix.png" $lang | Out-Null
    & $exe --window-preview "$PSScriptRoot\window$suffix.png" $lang | Out-Null
    Write-Output "wrote menu$suffix.png, window$suffix.png"
}
