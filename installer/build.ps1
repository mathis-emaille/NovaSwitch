param([string]$Tag, [string]$Makensis = "${env:ProgramFiles(x86)}\NSIS\makensis.exe")
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot
$project = Join-Path $root 'NovaSwitch.csproj'
$version = (dotnet msbuild $project -getProperty:Version).Trim()
if ($LASTEXITCODE -or $version -notmatch '^\d+\.\d+\.\d+$') { throw 'Invalid version' }
if ($Tag -and $Tag -ne "v$version") { throw "Tag must match v$version" }
$publish = Join-Path $root 'bin\setup-publish'
$setup = Join-Path $root 'bin\NovaSwitch-Setup.exe'
dotnet publish $project -c Release -r win-x64 --self-contained -p:PublishSingleFile=true -p:EnableCompressionInSingleFile=true -o $publish
if ($LASTEXITCODE) { throw 'Publish failed' }
& $Makensis "/DPUBLISH_DIR=$publish" "/DSETUP_FILE=$setup" "/DAPP_VERSION=$version" (Join-Path $PSScriptRoot 'NovaSwitch.nsi')
if ($LASTEXITCODE) { throw 'NSIS failed' }
