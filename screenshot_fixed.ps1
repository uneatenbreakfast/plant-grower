# Fixed Screenshot Script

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
    
    # Bring game window to foreground
    [Win32]::SetForegroundWindow($gameProcess.MainWindowHandle)
    [Win32]::ShowWindow($gameProcess.MainWindowHandle, 9)
    Start-Sleep -Milliseconds 1000
    
    # Get screen bounds
    $screen = [System.Windows.Forms.Screen]::PrimaryScreen
    $bounds = $screen.Bounds
    
    Write-Host "Screen bounds: $bounds" -ForegroundColor Gray
    
    # Create bitmap with correct size
    $bitmap = New-Object System.Drawing.Bitmap($bounds.Width, $bounds.Height)
    $graphics = [System.Drawing.Graphics]::FromImage($bitmap)
    
    # Copy screen - FIXED: Use correct parameter order
    $graphics.CopyFromScreen($bounds.X, $bounds.Y, 0, 0, $bounds.Size)
    
    # Save
    $screenshotPath = "C:\Repos\plant-grower\screenshots\game_fixed_$(Get-Date -Format 'yyyyMMdd_HHmmss').png"
    $bitmap.Save($screenshotPath, [System.Drawing.Imaging.ImageFormat]::Png)
    
    Write-Host "Screenshot saved: $screenshotPath" -ForegroundColor Green
    Write-Host "File size: $((Get-Item $screenshotPath).Length) bytes" -ForegroundColor Gray
    
    # Cleanup
    $graphics.Dispose()
    $bitmap.Dispose()
    
    Write-Output $screenshotPath
} else {
    Write-Host "Game window not found!" -ForegroundColor Red
}
