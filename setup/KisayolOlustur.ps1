param(
    [string] $Uygulama = $PSScriptRoot,
    [string] $Klasor = [Environment]::GetFolderPath('Desktop')
)

$ErrorActionPreference = 'Stop'
$exe = Join-Path $Uygulama 'Kiralama.Win.exe'
if (!(Test-Path -LiteralPath $exe -PathType Leaf)) {
    throw 'Kiralama.Win.exe bulunamadı. Önce ZIP dosyasının tamamını bir klasöre çıkarın.'
}
$exe = (Resolve-Path -LiteralPath $exe).Path
$yol = Join-Path (Resolve-Path -LiteralPath $Klasor).Path 'SmartCarRental.lnk'
$kabuk = New-Object -ComObject WScript.Shell
$kisayol = $kabuk.CreateShortcut($yol)
if (Test-Path -LiteralPath $yol) {
    if ([IO.Path]::GetFileName($kisayol.TargetPath) -ne 'Kiralama.Win.exe' -or $kisayol.Arguments) {
        throw 'Aynı isimde farklı bir kısayol var. Mevcut kısayol değiştirilmedi.'
    }
}
$kisayol.TargetPath = $exe
$kisayol.WorkingDirectory = Split-Path -LiteralPath $exe
# Ayrı bir simge yolu eski klasöre bağlı kalabilir. Windows hedef EXE'nin simgesini kullansın.
$kisayol.IconLocation = ',0'
$kisayol.Save()
Write-Output $yol
