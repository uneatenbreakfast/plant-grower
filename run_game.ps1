# Run Game in Godot

Add-Type @"
  using System;
  using System.Runtime.InteropServices;
  public class Win32 {
    [DllImport("user32.dll")] public static extern bool SetForegroundWindow(IntPtr hWnd);
    [DllImport("user32.dll")] public static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);
  }
"@

Add-Type -AssemblyName System.Windows.Forms

# Get Godot process
$godotProcess = Get-Process | Where-Object {$_.ProcessName -like "*Godot*"} | Select-Object -First 1

if ($godotProcess) {
    Write-Host "Bringing Godot to foreground..." -ForegroundColor Cyan
    [Win32]::SetForegroundWindow($godotProcess.MainWindowHandle)
    [Win32]::ShowWindow($godotProcess.MainWindowHandle, 9)
    Start-Sleep -Milliseconds 500
    
    # Press F5 to run
    Write-Host "Pressing F5 to run game..." -ForegroundColor Cyan
    [System.Windows.Forms.SendKeys]::SendWait("{F5}")
    
    Write-Host "Game should be starting..." -ForegroundColor Green
}
