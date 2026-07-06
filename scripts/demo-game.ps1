# Demonstracao jogavel do Red Shift Explorer com screenshots
$ErrorActionPreference = "Stop"

$GameExe = "d:\Projects\Game\Builds\RedShiftExplorer.exe"
$ShotDir = "d:\Projects\Game\Logs\demo"
$LogPath = "$env:USERPROFILE\AppData\LocalLow\RedShift Studios\Red Shift Explorer\Player.log"

if (-not (Test-Path $GameExe)) { throw "Executavel nao encontrado: $GameExe" }
New-Item -ItemType Directory -Force -Path $ShotDir | Out-Null
Get-ChildItem $ShotDir -Filter "*.png" | Remove-Item -Force -ErrorAction SilentlyContinue

Add-Type -ReferencedAssemblies System.Drawing @"
using System;
using System.Runtime.InteropServices;
using System.Drawing;
public class WinInput {
    [DllImport("user32.dll")] public static extern bool SetForegroundWindow(IntPtr hWnd);
    [DllImport("user32.dll")] public static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);
    [DllImport("user32.dll")] public static extern void keybd_event(byte bVk, byte bScan, uint dwFlags, int dwExtraInfo);
    [DllImport("user32.dll")] public static extern bool GetWindowRect(IntPtr hWnd, out RECT lpRect);
    public const int SW_RESTORE = 9;
    public const int KEYEVENTF_KEYUP = 0x0002;
    [StructLayout(LayoutKind.Sequential)]
    public struct RECT { public int Left, Top, Right, Bottom; }
    public static void Tap(byte vk) { keybd_event(vk, 0, 0, 0); System.Threading.Thread.Sleep(50); keybd_event(vk, 0, KEYEVENTF_KEYUP, 0); }
    public static void Hold(byte vk, int ms) { keybd_event(vk, 0, 0, 0); System.Threading.Thread.Sleep(ms); keybd_event(vk, 0, KEYEVENTF_KEYUP, 0); }
    public static void Capture(IntPtr hwnd, string path) {
        RECT r;
        if (!GetWindowRect(hwnd, out r)) return;
        int w = r.Right - r.Left;
        int h = r.Bottom - r.Top;
        if (w < 100 || h < 100) return;
        using (var bmp = new Bitmap(w, h)) {
            using (var g = Graphics.FromImage(bmp))
                g.CopyFromScreen(r.Left, r.Top, 0, 0, new Size(w, h));
            bmp.Save(path);
        }
    }
}
"@

function Wait-ForWindow([string]$title, [int]$timeoutSec = 30) {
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
    Start-Sleep -Milliseconds 400
    [WinInput]::SetForegroundWindow($proc.MainWindowHandle) | Out-Null
    Start-Sleep -Milliseconds 600
}

function Shot($proc, [string]$name) {
    Start-Sleep -Milliseconds 800
    $path = Join-Path $ShotDir "$name.png"
    [WinInput]::Capture($proc.MainWindowHandle, $path)
    Write-Host "  [foto] $name.png"
    return $path
}

$B=0x42; $D=0x44; $E=0x45; $A=0x41; $M=0x4D; $R=0x52; $W=0x57

Write-Host "=== Demo Red Shift Explorer ===" -ForegroundColor Cyan
$game = Start-Process -FilePath $GameExe -PassThru
Start-Sleep -Seconds 5
$proc = Wait-ForWindow "Red Shift"
Focus-Game $proc

Shot $proc "01-base-inicial"

Write-Host "Saindo da base..." -ForegroundColor Yellow
[WinInput]::Tap($B)
Start-Sleep -Seconds 1
Shot $proc "02-expedicao"

Write-Host "Navegando ao deposito..." -ForegroundColor Yellow
[WinInput]::Hold($D, 2500)
[WinInput]::Hold($W, 6000)
Shot $proc "03-aproximando-deposito"

Write-Host "Scan Red Shift..." -ForegroundColor Yellow
[WinInput]::Tap($E)
Start-Sleep -Seconds 4
Shot $proc "04-scan-red-shift"

Write-Host "Retornando a base..." -ForegroundColor Yellow
[WinInput]::Hold($W, 2500)
[WinInput]::Tap($B)
Start-Sleep -Seconds 1
Shot $proc "05-de-volta-base"

Write-Host "Downloads de conhecimento..." -ForegroundColor Yellow
[WinInput]::Tap($D)
Start-Sleep -Milliseconds 600
[WinInput]::Tap($D)
Start-Sleep -Seconds 1
[WinInput]::Tap($R)
Start-Sleep -Seconds 1
Shot $proc "06-base-upgrades"

Write-Host "Segunda expedicao - cristal..." -ForegroundColor Yellow
[WinInput]::Tap($B)
Start-Sleep -Seconds 1
[WinInput]::Hold($D, 2500)
[WinInput]::Hold($W, 6000)
[WinInput]::Tap($E)
Start-Sleep -Seconds 5
Shot $proc "07-scan-avancado"

Write-Host "Analise e mineracao..." -ForegroundColor Yellow
[WinInput]::Tap($A)
Start-Sleep -Seconds 2
Shot $proc "08-analise-espectral"
[WinInput]::Tap($M)
Start-Sleep -Seconds 2
Shot $proc "09-mineracao"

if (-not $game.HasExited) { $game.CloseMainWindow() | Out-Null; Start-Sleep -Seconds 1 }
if (-not $game.HasExited) { Stop-Process -Id $game.Id -Force -ErrorAction SilentlyContinue }

$shots = Get-ChildItem $ShotDir -Filter "*.png" | Sort-Object Name
Write-Host "`nScreenshots: $($shots.Count) em $ShotDir" -ForegroundColor Green
$shots | ForEach-Object { $_.FullName }
