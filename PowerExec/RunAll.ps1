Add-Type @"
using System;
using System.Runtime.InteropServices;
public class WinAPI {
    [DllImport("user32.dll")]
    public static extern bool MoveWindow(IntPtr hWnd, int X, int Y, int nWidth, int nHeight, bool bRepaint);
    [DllImport("user32.dll")]
    public static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")]
    public static extern bool SetWindowText(IntPtr hWnd, string lpString);
}
"@

$solutionPath = "D:\Projects-PAD\MessagingAgent"


if (!(Test-Path $solutionPath))
{
    Write-Host "Solution path is invalid!" -ForegroundColor Red; exit
}

Set-Location -Path $solutionPath
dotnet build

$brokerExePath = "D:\Projects-PAD\MessagingAgent\Broker\bin\Debug\net9.0\Broker.exe"
$publisherExePath = "D:\Projects-PAD\MessagingAgent\Publisher\bin\Debug\net9.0\Publisher.exe"
$subscriberExePath = "D:\Projects-PAD\MessagingAgent\Subscriber\bin\Debug\net9.0\Subscriber.exe"

if (!(Test-Path $brokerExePath))
{
    Write-Host "Broker path is invalid!" -ForegroundColor Red; exit
}
if (!(Test-Path $publisherExePath))
{
    Write-Host "Publisher path is invalid!" -ForegroundColor Red; exit
}
if (!(Test-Path $subscriberExePath))
{
    Write-Host "Subscriber path is invalid!" -ForegroundColor Red; exit
}

$processes = @()

$proc = Start-Process $brokerExePath -PassThru
Start-Sleep 1
$hwnd = [WinAPI]::GetForegroundWindow()
[WinAPI]::MoveWindow($hwnd, 0, 0, 1200, 600, $true)
[WinAPI]::SetWindowText($hwnd, "BROKER")
$processes += $proc

for ($i = 1; $i -le 2; $i++) {
    $proc = Start-Process $publisherExePath -PassThru
    Start-Sleep 1
    $hwnd = [WinAPI]::GetForegroundWindow()
    $x = if ($i -eq 1)
    {
        0
    }
    else
    {
        610
    }
    [WinAPI]::MoveWindow($hwnd, $x, 610, 600, 400, $true)
    [WinAPI]::SetWindowText($hwnd, "PUBLISHER $i")
    $processes += $proc
}

$subWidth = 600
$subHeight = 250
$subX = 1220
for ($i = 0; $i -lt 4; $i++) {
    $proc = Start-Process $subscriberExePath -PassThru
    Start-Sleep 1
    $hwnd = [WinAPI]::GetForegroundWindow()
    [WinAPI]::MoveWindow($hwnd, $subX, ($i*$subHeight), $subWidth, $subHeight, $true)
    [WinAPI]::SetWindowText($hwnd, "SUBSCRIBER $( $i + 1 )")
    $processes += $proc
}

Write-Host "All windows are opened. Type 'close' to terminate them." -ForegroundColor Green

while ($true)
{
    $input = Read-Host "PS>"
    if ($input -eq "close")
    {
        foreach ($p in $processes)
        {
            if (!$p.HasExited)
            {
                $p.Kill()
            }
        }
        Write-Host "All windows have been closed!" -ForegroundColor Yellow
        Start-Sleep 0.5
        Stop-Process -Id $PID -Force
    }
}
