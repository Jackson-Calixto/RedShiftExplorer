$ErrorActionPreference = "Stop"
$ProjectPath = Split-Path -Parent (Split-Path -Parent $MyInvocation.MyCommand.Path)

function Find-UnityEditor {
    $version = "2022.3.62f3"
    $candidates = @(
        "${env:ProgramFiles}\Unity\Hub\Editor\$version\Editor\Unity.exe",
        "d:\Projects\Game\Tools\Unity\Editor\Editor\Unity.exe",
        "d:\Projects\Game\Tools\Unity\Editor\Unity.exe"
    )

    $hubEditors = "${env:ProgramFiles}\Unity\Hub\Editor"
    if (Test-Path $hubEditors) {
        $editors = Get-ChildItem $hubEditors -Directory | Sort-Object Name -Descending
        foreach ($editor in $editors) {
            $unity = Join-Path $editor.FullName "Editor\Unity.exe"
            if (Test-Path $unity) { return $unity }
        }
    }

    foreach ($path in $candidates) {
        if (Test-Path $path) { return $path }
    }

    throw "Unity Editor não encontrado. Execute scripts\install-tools.ps1 como Administrador."
}

$unity = Find-UnityEditor
Write-Host "Usando: $unity"
Write-Host "Projeto: $ProjectPath"

& $unity `
    -batchmode `
    -nographics `
    -quit `
    -projectPath $ProjectPath `
    -executeMethod RedShift.Editor.BuildScript.Build `
    -logFile "$ProjectPath\Logs\build.log"

if ($LASTEXITCODE -ne 0) {
    Write-Error "Build falhou. Veja Logs\build.log"
}

Write-Host "Build concluído: $ProjectPath\Builds\RedShiftExplorer.exe"
