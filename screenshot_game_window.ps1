# Screenshot Game Window (DEBUG)

Add-Type @"
  using System;
  using System.Runtime.InteropServices;
  public class Win32 {
    [DllImport("user32.dll")] public static extern bool SetForegroundWindow(IntPtr hWnd);
    [DllImport("user32.dll")] public static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);
  }
"@

Add-Type -AssemblyName System.Windows.Forms
Add-Type -AssemblyName System.Drawing

# Get the GAME window (DEBUG)
$gameProcess = Get-Process | Where-Object {$_.MainWindowTitle -like "*DEBUG*"} | Select-Object -First 1

if ($gameProcess) {
    Write-Host "Found GAME window: $($gameProcess.MainWindowTitle)" -ForegroundColor Green
    Write-Host "Window Handle: $($gameProcess.MainWindowHandle)" -ForegroundColor Gray
    
    # Bring game window to foreground
    [Win32]::SetForegroundWindow($gameProcess.MainWindowHandle)
    [Win32]::ShowWindow($gameProcess.MainWindowHandle, 9) # SW_RESTORE
    Start-Sleep -Milliseconds 500
    
    # Take screenshot
    $bitmap = New-Object System.Drawing.Bitmap([System.Windows.Forms.Screen]::PrimaryScreen.Bounds.Width, [System.Windows.Forms.Screen]::PrimaryScreen.Bounds.Height)
    $graphics = [System.Drawing.Graphics]::FromImage($bitmap)
    $graphics.CopyFromScreen([System.Windows.Forms.Screen]::PrimaryScreen.Bounds.Location, [System.Drawing.Point]::Empty, $primaryScreen.Bounds.Size)
    
    # Save
    $screenshotPath = "C:\Repos\plant-grower\screenshots\game_window_$(Get-Date -Format 'yyyyMMdd_HHmmss').png"
    $bitmap.Save($screenshotPath, [System.Drawing.Imaging.ImageFormat]::Png)
    
    Write-Host "Screenshot saved: $screenshotPath" -ForegroundColor Green
    
    # Cleanup
    $graphics.Dispose()
    $bitmap.Dispose()
    
    Write-Output $screenshotPath
} else {
    Write-Host "Game window not found!" -ForegroundColor Red
}
