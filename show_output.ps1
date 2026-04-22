Add-Type @"
  using System;
  using System.Runtime.InteropServices;
  public class Win32 {
    [DllImport("user32.dll")] public static extern bool SetForegroundWindow(IntPtr hWnd);
    [DllImport("user32.dll")] public static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);
  }
"@

Add-Type -AssemblyName System.Windows.Forms

# Get Godot process (prefer editor window, not debug)
$godotProcess = Get-Process | Where-Object {$_.ProcessName -like "*Godot*" -and $_.MainWindowTitle -notlike "*DEBUG*"} | Select-Object -First 1

if ($godotProcess) {
    Write-Host "Found Godot Editor: $($godotProcess.MainWindowTitle)" -ForegroundColor Green
    [Win32]::SetForegroundWindow($godotProcess.MainWindowHandle)
    [Win32]::ShowWindow($godotProcess.MainWindowHandle, 9)
    Start-Sleep -Milliseconds 500
    
    # Press Ctrl+Shift+C to open Output panel
    Write-Host "Opening Output panel (Ctrl+Shift+C)..." -ForegroundColor Cyan
    [System.Windows.Forms.SendKeys]::SendWait("^(+C)")
    Start-Sleep -Milliseconds 1000
    
    Write-Host "Output panel should now be visible" -ForegroundColor Green
} else {
    Write-Host "Godot Editor not found! Trying DEBUG window..." -ForegroundColor Yellow
    $godotProcess = Get-Process | Where-Object {$_.ProcessName -like "*Godot*"} | Select-Object -First 1
    if ($godotProcess) {
        [Win32]::SetForegroundWindow($godotProcess.MainWindowHandle)
        [Win32]::ShowWindow($godotProcess.MainWindowHandle, 9)
        Write-Host "Found: $($godotProcess.MainWindowTitle)" -ForegroundColor Gray
    }
}
