# Screenshot Godot Window Specifically

Add-Type @"
  using System;
  using System.Runtime.InteropServices;
  public class Win32 {
    [DllImport("user32.dll")] public static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")] public static extern bool SetForegroundWindow(IntPtr hWnd);
    [DllImport("user32.dll")] public static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);
  }
"@

Add-Type -AssemblyName System.Windows.Forms
Add-Type -AssemblyName System.Drawing

# Get Godot process
$godotProcess = Get-Process | Where-Object {$_.ProcessName -like "*Godot*"} | Select-Object -First 1

if ($godotProcess) {
    Write-Host "Found Godot window: $($godotProcess.MainWindowTitle)" -ForegroundColor Green
    Write-Host "Window Handle: $($godotProcess.MainWindowHandle)" -ForegroundColor Gray
    
    # Bring Godot to foreground
    [Win32]::SetForegroundWindow($godotProcess.MainWindowHandle)
    [Win32]::ShowWindow($godotProcess.MainWindowHandle, 9) # SW_RESTORE
    Start-Sleep -Milliseconds 500
    
    # Take screenshot of all screens
    $screens = [System.Windows.Forms.Screen]::AllScreens
    Write-Host "Found $($screens.Count) screens" -ForegroundColor Cyan
    
    foreach ($screen in $screens) {
        Write-Host "Screen: $($screen.DeviceName) - Bounds: $($screen.Bounds)" -ForegroundColor Gray
    }
    
    # Capture primary screen
    $primaryScreen = [System.Windows.Forms.Screen]::PrimaryScreen
    $bitmap = New-Object System.Drawing.Bitmap($primaryScreen.Bounds.Width, $primaryScreen.Bounds.Height)
    $graphics = [System.Drawing.Graphics]::FromImage($bitmap)
    $graphics.CopyFromScreen($primaryScreen.Bounds.Location, [System.Drawing.Point]::Empty, $primaryScreen.Bounds.Size)
    
    # Save
    $screenshotPath = "C:\Repos\plant-grower\screenshots\godot_window_$(Get-Date -Format 'yyyyMMdd_HHmmss').png"
    $bitmap.Save($screenshotPath, [System.Drawing.Imaging.ImageFormat]::Png)
    
    Write-Host "Screenshot saved: $screenshotPath" -ForegroundColor Green
    
    # Cleanup
    $graphics.Dispose()
    $bitmap.Dispose()
    
    Write-Output $screenshotPath
} else {
    Write-Host "Godot process not found!" -ForegroundColor Red
}
