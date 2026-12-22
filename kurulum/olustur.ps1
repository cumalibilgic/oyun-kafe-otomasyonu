# Uygulamayi .NET ile birlikte yayimlar ve kurulum dosyasini olusturur.
# Gereken: .NET 10 SDK ve Inno Setup 6 (https://jrsoftware.org/isinfo.php)
# Cikti: kurulum\cikti\OyunKafeKurulum.exe
$ErrorActionPreference = 'Stop'

$yayin = Join-Path $PSScriptRoot 'publish'
$proje = Join-Path $PSScriptRoot '..\OyunKafe\OyunKafe.UI\OyunKafe.UI.csproj'

if (Test-Path $yayin) { Remove-Item $yayin -Recurse -Force }

# self-contained: kurulan bilgisayarda ayrica .NET gerekmez
dotnet publish $proje -c Release -r win-x64 --self-contained true -o $yayin
if ($LASTEXITCODE -ne 0) { throw 'Yayimlama basarisiz.' }

$iscc = @(
    "${env:ProgramFiles(x86)}\Inno Setup 6\ISCC.exe",
    "$env:LOCALAPPDATA\Programs\Inno Setup 6\ISCC.exe"
) | Where-Object { Test-Path $_ } | Select-Object -First 1
if (-not $iscc) { throw 'Inno Setup 6 bulunamadi. Once onu kurun.' }

& $iscc (Join-Path $PSScriptRoot 'OyunKafe.iss')
if ($LASTEXITCODE -ne 0) { throw 'Kurulum dosyasi olusturulamadi.' }
