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
    [Win32]::SetForegroundWindow($godotProcess.MainWindowHandle)
    [Win32]::ShowWindow($godotProcess.MainWindowHandle, 9)
    Start-Sleep -Milliseconds 500
    
    # Press Escape to stop game
    [System.Windows.Forms.SendKeys]::SendWait("{ESC}")
    
    Write-Host "Pressed Escape - game should stop"
}
