# Testa Red Shift Explorer via key press e valida Player.log
$ErrorActionPreference = "Stop"

$GameExe = "d:\Projects\Game\Builds\RedShiftExplorer.exe"
$LogPath = "$env:USERPROFILE\AppData\LocalLow\RedShift Studios\Red Shift Explorer\Player.log"
$ReportPath = "d:\Projects\Game\Logs\test-report.txt"

Add-Type @"
using System;
using System.Runtime.InteropServices;
public class WinInput {
    [DllImport("user32.dll")] public static extern bool SetForegroundWindow(IntPtr hWnd);
    [DllImport("user32.dll")] public static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);
    [DllImport("user32.dll")] public static extern void keybd_event(byte bVk, byte bScan, uint dwFlags, int dwExtraInfo);
    public const int SW_RESTORE = 9;
    public const int KEYEVENTF_KEYUP = 0x0002;
    public static void KeyDown(byte vk) { keybd_event(vk, 0, 0, 0); }
    public static void KeyUp(byte vk) { keybd_event(vk, 0, KEYEVENTF_KEYUP, 0); }
    public static void Tap(byte vk) { KeyDown(vk); System.Threading.Thread.Sleep(50); KeyUp(vk); }
    public static void Hold(byte vk, int ms) { KeyDown(vk); System.Threading.Thread.Sleep(ms); KeyUp(vk); }
}
"@

function Wait-ForWindow([string]$title, [int]$timeoutSec = 30) {
    $deadline = (Get-Date).AddSeconds($timeoutSec)
    while ((Get-Date) -lt $deadline) {
        $p = Get-Process | Where-Object { $_.MainWindowTitle -like "*$title*" -and $_.MainWindowHandle -ne 0 } | Select-Object -First 1
        if ($p) { return $p }
        Start-Sleep -Milliseconds 500
    }
    throw "Janela '$title' nao encontrada em ${timeoutSec}s"
}

function Focus-Game($proc) {
    [WinInput]::ShowWindow($proc.MainWindowHandle, [WinInput]::SW_RESTORE) | Out-Null
    Start-Sleep -Milliseconds 300
    [WinInput]::SetForegroundWindow($proc.MainWindowHandle) | Out-Null
    Start-Sleep -Milliseconds 500
}

function Press-Key([byte]$vk, [string]$label) {
    Write-Host "  >> $label"
    [WinInput]::Tap($vk)
    Start-Sleep -Milliseconds 400
}

function Hold-Key([byte]$vk, [int]$ms, [string]$label) {
    Write-Host "  >> $label (${ms}ms)"
    [WinInput]::Hold($vk, $ms)
    Start-Sleep -Milliseconds 300
}

# VK codes
$B=0x42; $D=0x44; $E=0x45; $A=0x41; $M=0x4D; $R=0x52; $W=0x57; $Left=0x41; $Right=0x44

if (-not (Test-Path $GameExe)) { throw "Executavel nao encontrado: $GameExe" }

$logDir = Split-Path $LogPath
if (Test-Path $LogPath) {
    Copy-Item $LogPath "$LogPath.bak" -Force -ErrorAction SilentlyContinue
    Remove-Item $LogPath -Force -ErrorAction SilentlyContinue
}

Write-Host "=== Iniciando Red Shift Explorer ===" -ForegroundColor Cyan
$game = Start-Process -FilePath $GameExe -PassThru
Start-Sleep -Seconds 4

$proc = Wait-ForWindow "Red Shift"
Focus-Game $proc
Start-Sleep -Seconds 2

Write-Host "`n=== Teste 1: Sair da base [B] ===" -ForegroundColor Yellow
Press-Key $B "B - Sair da base"

Write-Host "`n=== Teste 2: Virar e aproximar do deposito ===" -ForegroundColor Yellow
Hold-Key $Right 2000 "D - Virar nave em direcao ao deposito"
Hold-Key $W 5000 "W - Navegar ate o deposito"

Write-Host "`n=== Teste 3: Scan inicial [E] ===" -ForegroundColor Yellow
Press-Key $E "E - Red Shift scan"
Start-Sleep -Seconds 5

Write-Host "`n=== Teste 4: Voltar a base [B] ===" -ForegroundColor Yellow
Hold-Key $W 2000 "W - Voltar"
Press-Key $B "B - Retornar a base"

Write-Host "`n=== Teste 5: Download de dados [D] x2 ===" -ForegroundColor Yellow
Press-Key $D "D - Download pacote basico"
Start-Sleep -Milliseconds 500
Press-Key $D "D - Download pacote avancado"

Write-Host "`n=== Teste 6: Recarregar bot [R] ===" -ForegroundColor Yellow
Press-Key $R "R - Recarregar bot"

Write-Host "`n=== Teste 7: Segunda expedicao ===" -ForegroundColor Yellow
Press-Key $B "B - Sair da base novamente"
Hold-Key $Right 2000 "D - Virar para deposito"
Hold-Key $W 5000 "W - Aproximar deposito"
Press-Key $E "E - Scan avancado"
Start-Sleep -Seconds 5
Press-Key $A "A - Analise espectral"
Start-Sleep -Seconds 3
Press-Key $M "M - Minerar"
Start-Sleep -Seconds 1

Write-Host "`n=== Encerrando jogo ===" -ForegroundColor Yellow
Start-Sleep -Seconds 2
if (-not $game.HasExited) { $game.CloseMainWindow() | Out-Null; Start-Sleep -Seconds 1 }
if (-not $game.HasExited) { Stop-Process -Id $game.Id -Force -ErrorAction SilentlyContinue }

Start-Sleep -Seconds 1

Write-Host "`n=== Resultados (Player.log) ===" -ForegroundColor Cyan
$checks = @(
    @{ Pattern = "\[Loop\] Saiu da base"; Name = "Sair da base" },
    @{ Pattern = "\[Red Shift\]|\[Scan\]"; Name = "Scanner acionado" },
    @{ Pattern = "\[Base\] Download conclu"; Name = "Download na base" },
    @{ Pattern = "\[Conhecimento\]"; Name = "Ganho de conhecimento" },
    @{ Pattern = "\[Bot\] Energia recarregada"; Name = "Recarga do bot" },
    @{ Pattern = "DESCOBERTA OCULTA|Cristal Prisma|Ferro Regol"; Name = "Material detectado" },
    @{ Pattern = "An.lise\]|\[Análise\]"; Name = "Analise espectral" },
    @{ Pattern = "Minera..o\]|identificado\. Minera"; Name = "Mineracao" }
)

$log = if (Test-Path $LogPath) { Get-Content $LogPath -Raw -Encoding UTF8 } else { "" }
$passed = 0
$results = @()

foreach ($c in $checks) {
    $ok = $log -match $c.Pattern
    if ($ok) { $passed++ }
    $status = if ($ok) { "PASS" } else { "FAIL" }
    $line = "[$status] $($c.Name)"
    Write-Host $line -ForegroundColor $(if ($ok) { "Green" } else { "Red" })
    $results += $line
}

$tailLog = if (Test-Path $LogPath) { (Get-Content $LogPath -Tail 25) -join "`n" } else { "(log nao encontrado)" }

$summary = @"
=== Red Shift Explorer - Test Report ===
Data: $(Get-Date)
Passou: $passed / $($checks.Count)

$($results -join "`n")

--- Ultimas linhas do Player.log ---
$tailLog
"@

$summary | Out-File $ReportPath -Encoding UTF8
Write-Host "`nRelatorio: $ReportPath" -ForegroundColor Cyan
Write-Host "Resultado: $passed/$($checks.Count) testes passaram" -ForegroundColor $(if ($passed -eq $checks.Count) { "Green" } else { "Yellow" })

exit $(if ($passed -ge 5) { 0 } else { 1 })
