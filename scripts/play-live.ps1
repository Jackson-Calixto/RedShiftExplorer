# Joga Red Shift Explorer em ritmo lento para acompanhamento visual
$ErrorActionPreference = "Stop"

$GameExe = "d:\Projects\Game\Builds\RedShiftExplorer.exe"

Add-Type @"
using System;
using System.Runtime.InteropServices;
public class WinInput {
    [DllImport("user32.dll")] public static extern bool SetForegroundWindow(IntPtr hWnd);
    [DllImport("user32.dll")] public static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);
    [DllImport("user32.dll")] public static extern void keybd_event(byte bVk, byte bScan, uint dwFlags, int dwExtraInfo);
    public const int SW_RESTORE = 9;
    public const int KEYEVENTF_KEYUP = 0x0002;
    public static void Tap(byte vk) { keybd_event(vk, 0, 0, 0); System.Threading.Thread.Sleep(60); keybd_event(vk, 0, KEYEVENTF_KEYUP, 0); }
    public static void Hold(byte vk, int ms) { keybd_event(vk, 0, 0, 0); System.Threading.Thread.Sleep(ms); keybd_event(vk, 0, KEYEVENTF_KEYUP, 0); }
}
"@

function Wait-ForWindow([string]$title, [int]$timeoutSec = 40) {
    $deadline = (Get-Date).AddSeconds($timeoutSec)
    while ((Get-Date) -lt $deadline) {
        $p = Get-Process | Where-Object { $_.MainWindowTitle -like "*$title*" -and $_.MainWindowHandle -ne 0 } | Select-Object -First 1
        if ($p) { return $p }
        Start-Sleep -Milliseconds 500
    }
    throw "Janela '$title' nao encontrada"
}

function Focus-Game($proc) {
    [WinInput]::ShowWindow($proc.MainWindowHandle, [WinInput]::SW_RESTORE) | Out-Null
    Start-Sleep -Milliseconds 500
    [WinInput]::SetForegroundWindow($proc.MainWindowHandle) | Out-Null
    Start-Sleep -Seconds 1
}

function Step([string]$msg, [int]$waitSec = 4) {
    Write-Host ""
    Write-Host ">> $msg" -ForegroundColor Cyan
    Start-Sleep -Seconds $waitSec
}

if (-not (Test-Path $GameExe)) { throw "Executavel nao encontrado: $GameExe" }

$B=0x42; $D=0x44; $E=0x45; $A=0x41; $M=0x4D; $R=0x52; $W=0x57

Write-Host "=== Red Shift Explorer - Sessao ao vivo ===" -ForegroundColor Green
Write-Host "Acompanhe a janela do jogo na sua tela." -ForegroundColor Yellow

$game = Start-Process -FilePath $GameExe -PassThru
Start-Sleep -Seconds 5
$proc = Wait-ForWindow "Red Shift"
Focus-Game $proc

Step "Voce esta na BASE. Olhe a nave e a estacao." 5

Step "Pressionando [B] - saindo da base..." 2
[WinInput]::Tap($B)

Step "Virando e navegando ate o deposito (W + D)..." 2
[WinInput]::Hold($D, 3000)
[WinInput]::Hold($W, 7000)

Step "Pressionando [E] - scan Red Shift no deposito..." 2
[WinInput]::Tap($E)
Start-Sleep -Seconds 6

Step "Voltando para a base (W + B)..." 2
[WinInput]::Hold($W, 3000)
[WinInput]::Tap($B)
Start-Sleep -Seconds 2

Step "Na base: [D] download Dados Basicos..." 2
[WinInput]::Tap($D)
Start-Sleep -Seconds 2

Step "[D] download Espectro Avancado..." 2
[WinInput]::Tap($D)
Start-Sleep -Seconds 2

Step "[R] recarregando energia do bot..." 2
[WinInput]::Tap($R)
Start-Sleep -Seconds 3

Step "Segunda expedicao - [B] saindo da base..." 2
[WinInput]::Tap($B)
Start-Sleep -Seconds 2

Step "Navegando ao deposito novamente..." 2
[WinInput]::Hold($D, 3000)
[WinInput]::Hold($W, 7000)

Step "[E] scan avancado - revelando materiais ocultos..." 2
[WinInput]::Tap($E)
Start-Sleep -Seconds 6

Step "[A] analise espectral do mineral..." 2
[WinInput]::Tap($A)
Start-Sleep -Seconds 4

Step "[M] minerando! Observe a carga subir no HUD..." 2
[WinInput]::Tap($M)
Start-Sleep -Seconds 3
[WinInput]::Tap($M)
Start-Sleep -Seconds 3

Write-Host ""
Write-Host "=== Fim da demonstracao ===" -ForegroundColor Green
Write-Host "O jogo continua aberto - use WASD, E, A, M, B, D, R para explorar." -ForegroundColor Yellow
Write-Host "Feche a janela do jogo quando quiser." -ForegroundColor Yellow
