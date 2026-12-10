param([string]$UnityVersion = "6000.6.2f1")
$ErrorActionPreference = "Stop"
$keytool = "$env:ProgramFiles\Unity\Hub\Editor\$UnityVersion\Editor\Data\PlaybackEngines\AndroidPlayer\OpenJDK\bin\keytool.exe"
if (-not (Test-Path $keytool)) { throw "Install Android Build Support and OpenJDK for this Unity version, or use Keystore Manager in Unity." }
$signingDirectory = Join-Path $env:USERPROFILE "CoinboundSigning"
New-Item -ItemType Directory -Path $signingDirectory -Force | Out-Null
$destination = Join-Path $signingDirectory "coinbound-release.jks"
if (Test-Path $destination) { throw "A signing key already exists at $destination. It was not overwritten." }
Write-Host "Keytool will ask for your private password. Keep the key and password safe; do not send them in chat or put them in Git."
& $keytool -genkeypair -keystore $destination -alias coinbound -keyalg RSA -keysize 2048 -validity 18250
if ($LASTEXITCODE -ne 0) { throw "Key creation did not finish." }
Write-Host "Select this key and alias coinbound in Unity > Player > Publishing Settings: $destination"
