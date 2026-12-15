$ErrorActionPreference = 'Stop'
$folder = Join-Path $env:LOCALAPPDATA 'Programs\NovaSwitch'
$exe = Join-Path $folder 'NovaSwitch.exe'
dotnet publish "$PSScriptRoot\NovaSwitch.csproj" -c Release --no-self-contained -o "$PSScriptRoot\bin\publish"
if ($LASTEXITCODE) { throw 'Compilation failed' }
Get-Process NovaSwitch -ErrorAction SilentlyContinue | Where-Object Path -eq $exe | ForEach-Object { $_.Kill(); $_.WaitForExit() }
New-Item $folder -ItemType Directory -Force | Out-Null
Copy-Item "$PSScriptRoot\bin\publish\*" $folder -Force
$link = (New-Object -ComObject WScript.Shell).CreateShortcut((Join-Path ([Environment]::GetFolderPath('Programs')) 'NovaSwitch.lnk'))
$link.TargetPath = $exe
$link.Save()
Start-Process $exe
