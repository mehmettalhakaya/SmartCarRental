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
& $compiler /CP65001 "/DPublishDir=$publish" (Join-Path $PSScriptRoot 'SmartCarRental.iss')
if ($LASTEXITCODE) { throw 'Kurulum paketi hazırlanamadı.' }
Get-FileHash (Join-Path $root 'artifacts\SmartCarRental-Setup.exe') -Algorithm SHA256
