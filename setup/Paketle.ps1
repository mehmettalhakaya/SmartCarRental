param(
    [Parameter(Mandatory)] [string] $Iscc
)
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
$publish = Join-Path $root ('artifacts\publish-' + [Guid]::NewGuid().ToString('N'))
$project = Join-Path $root 'src\Kiralama.Win\Kiralama.Win.csproj'
$compiler = (Resolve-Path -LiteralPath $Iscc).Path
dotnet publish $project -c Release -r win-x64 --self-contained true -o $publish -p:DebugType=None -p:DebugSymbols=false
if ($LASTEXITCODE) { throw 'Yayın oluşturulamadı.' }
if (!(Test-Path "$publish\Kiralama.Win.exe") -or !(Test-Path "$publish\coreclr.dll")) {
    throw 'Uygulama veya .NET çalışma zamanı eksik.'
}
& $compiler "/DPublishDir=$publish" (Join-Path $PSScriptRoot 'SmartCarRental.iss')
if ($LASTEXITCODE) { throw 'Kurulum paketi hazırlanamadı.' }
Get-FileHash (Join-Path $root 'artifacts\SmartCarRental-Setup.exe') -Algorithm SHA256

# Kurulum paketine eklenen dizinin tamamını, .NET çalışma zamanı dahil arşivle.
Add-Type -AssemblyName System.IO.Compression.FileSystem
$portable = Join-Path $root 'artifacts\SmartCarRental-Windows-x64.zip'
$tempZip = $publish + '.zip'
[System.IO.Compression.ZipFile]::CreateFromDirectory($publish, $tempZip)
$zip = [System.IO.Compression.ZipFile]::Open($tempZip, 'Update')
try {
    $kisayol = Join-Path $PSScriptRoot 'KisayolOlustur.ps1'
    [void][System.IO.Compression.ZipFileExtensions]::CreateEntryFromFile($zip, $kisayol, 'KisayolOlustur.ps1')
}
finally { $zip.Dispose() }
Move-Item -LiteralPath $tempZip -Destination $portable -Force
Get-FileHash -LiteralPath $portable -Algorithm SHA256
