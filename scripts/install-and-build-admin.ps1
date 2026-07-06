# Execute como Administrador (clique direito > Executar como administrador)
# Instala Unity Editor (se necessário) e gera o build do jogo.

$ErrorActionPreference = "Stop"
$ProjectRoot = Split-Path -Parent $PSScriptRoot
$Installer = Join-Path $ProjectRoot "Logs\UnitySetup64-2022.3.62f3.exe"
$UnityExe = "${env:ProgramFiles}\Unity\Hub\Editor\2022.3.62f3\Editor\Unity.exe"

Write-Host "=== Red Shift Explorer - Install + Build ===" -ForegroundColor Cyan

if (-not (Test-Path $UnityExe)) {
    if (-not (Test-Path $Installer)) {
        Write-Host "Baixando Unity 2022.3.62f3 (~3.6 GB)..." -ForegroundColor Yellow
        New-Item -ItemType Directory -Force -Path (Split-Path $Installer) | Out-Null
        Invoke-WebRequest -Uri "https://download.unity3d.com/download_unity/96770f904ca7/Windows64EditorInstaller/UnitySetup64-2022.3.62f3.exe" -OutFile $Installer
    }

    Write-Host "Instalando Unity Editor..." -ForegroundColor Yellow
    $proc = Start-Process -FilePath $Installer -ArgumentList "/S" -Wait -PassThru
    if ($proc.ExitCode -ne 0 -and -not (Test-Path $UnityExe)) {
        throw "Instalação do Unity falhou (exit $($proc.ExitCode))"
    }
}

if (-not (Test-Path $UnityExe)) {
    throw "Unity não encontrado em $UnityExe"
}

Write-Host "Unity OK: $UnityExe" -ForegroundColor Green
Write-Host "Iniciando build..." -ForegroundColor Yellow

New-Item -ItemType Directory -Force -Path (Join-Path $ProjectRoot "Logs") | Out-Null
$logFile = Join-Path $ProjectRoot "Logs\build.log"

& $UnityExe `
    -batchmode `
    -nographics `
    -quit `
    -projectPath $ProjectRoot `
    -executeMethod RedShift.Editor.BuildScript.Build `
    -logFile $logFile

if ($LASTEXITCODE -ne 0) {
    Write-Host "Build falhou. Log: $logFile" -ForegroundColor Red
    Get-Content $logFile -Tail 40
    exit 1
}

$buildOutput = Join-Path $ProjectRoot "Builds\RedShiftExplorer.exe"
if (Test-Path $buildOutput) {
    Write-Host "Build concluído: $buildOutput" -ForegroundColor Green
} else {
    Write-Host "Build terminou mas executável não encontrado. Veja: $logFile" -ForegroundColor Yellow
}
