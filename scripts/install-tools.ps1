# Instala ferramentas de build do Red Shift Explorer
# Execute como Administrador: clique direito > "Executar como administrador"

$ErrorActionPreference = "Stop"

Write-Host "=== Red Shift Explorer - Setup de Ferramentas ===" -ForegroundColor Cyan

function Test-Admin {
    $current = [Security.Principal.WindowsPrincipal][Security.Principal.WindowsIdentity]::GetCurrent()
    return $current.IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)
}

if (-not (Test-Admin)) {
    Write-Warning "Execute este script como Administrador para instalar Unity Hub e .NET SDK."
    Write-Host "Clique direito em scripts/install-tools.ps1 > Executar como administrador"
}

$ProjectRoot = Split-Path -Parent $PSScriptRoot
$toolsDir = Join-Path $ProjectRoot "Tools"
New-Item -ItemType Directory -Force -Path $toolsDir | Out-Null

# .NET SDK 8
if (-not (Get-Command dotnet -ErrorAction SilentlyContinue)) {
    Write-Host "`n[1/3] Instalando .NET SDK 8..." -ForegroundColor Yellow
    winget install -e --id Microsoft.DotNet.SDK.8 --accept-package-agreements --accept-source-agreements
} else {
    Write-Host "`n[1/3] .NET SDK já instalado: $(dotnet --version)" -ForegroundColor Green
}

# Unity Hub
$hubPath = "${env:ProgramFiles}\Unity Hub\Unity Hub.exe"
if (-not (Test-Path $hubPath)) {
    Write-Host "`n[2/3] Instalando Unity Hub..." -ForegroundColor Yellow
    winget install -e --id Unity.UnityHub --accept-package-agreements --accept-source-agreements
} else {
    Write-Host "`n[2/3] Unity Hub já instalado." -ForegroundColor Green
}

# Unity Editor 2022.3 LTS
$unityVersion = "2022.3.62f3"
$unityExe = "${env:ProgramFiles}\Unity\Hub\Editor\$unityVersion\Editor\Unity.exe"
$localInstaller = Join-Path $ProjectRoot "Logs\UnitySetup64-$unityVersion.exe"

if (-not (Test-Path $unityExe)) {
    Write-Host "`n[3/3] Instalando Unity Editor $unityVersion (pode demorar 10-20 min)..." -ForegroundColor Yellow

    if (-not (Test-Path $localInstaller)) {
        Write-Host "Baixando instalador (~3.6 GB)..." -ForegroundColor Yellow
        New-Item -ItemType Directory -Force -Path (Split-Path $localInstaller) | Out-Null
        Invoke-WebRequest -Uri "https://download.unity3d.com/download_unity/96770f904ca7/Windows64EditorInstaller/UnitySetup64-$unityVersion.exe" -OutFile $localInstaller
    }

    $proc = Start-Process -FilePath $localInstaller -ArgumentList "/S" -Wait -PassThru
    if (-not (Test-Path $unityExe)) {
        Write-Host "Instalação do Unity falhou. Execute scripts\install-and-build-admin.ps1 como Administrador." -ForegroundColor Red
        exit 1
    }
} else {
    Write-Host "`n[3/3] Unity Editor $unityVersion já instalado." -ForegroundColor Green
}

Write-Host "`n=== Setup concluído ===" -ForegroundColor Cyan
Write-Host "Próximo passo: abra o Unity Hub > Add > d:\Projects\Game"
Write-Host "Build: .\scripts\build.ps1"
