# Game Window Screenshot - Final Version

Add-Type @"
  using System;
  using System.Runtime.InteropServices;
  public class Win32 {
    [DllImport("user32.dll")] public static extern bool SetForegroundWindow(IntPtr hWnd);
    [DllImport("user32.dll")] public static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);
    [DllImport("user32.dll")] public static extern bool GetWindowRect(IntPtr hWnd, out RECT rect);
  }
  
  public struct RECT {
    public int Left;
    public int Top;
    public int Right;
    public int Bottom;
  }
"@

Add-Type -AssemblyName System.Windows.Forms
Add-Type -AssemblyName System.Drawing

# Get game process - look for (DEBUG) in title (running game)
$gameProcess = Get-Process | Where-Object {$_.MainWindowTitle -like "*(DEBUG)*"} | Select-Object -First 1

if ($null -eq $gameProcess) {
    Write-Host "ERROR: Game window not found!" -ForegroundColor Red
    exit
}

Write-Host "Found game window: $($gameProcess.MainWindowTitle)" -ForegroundColor Green

# Bring to foreground
[Win32]::SetForegroundWindow($gameProcess.MainWindowHandle) | Out-Null
[Win32]::ShowWindow($gameProcess.MainWindowHandle, 9) | Out-Null
Start-Sleep -Milliseconds 500

# Get window bounds
$rect = New-Object RECT
[Win32]::GetWindowRect($gameProcess.MainWindowHandle, [ref]$rect) | Out-Null

$width = $rect.Right - $rect.Left
$height = $rect.Bottom - $rect.Top

Write-Host "Window position: ($($rect.Left), $($rect.Top))" -ForegroundColor Gray
Write-Host "Window size: ${width}x${height}" -ForegroundColor Gray

# Capture game window region
$bitmap = New-Object System.Drawing.Bitmap($width, $height)
$graphics = [System.Drawing.Graphics]::FromImage($bitmap)
$graphics.CopyFromScreen($rect.Left, $rect.Top, 0, 0, $bitmap.Size)

# Save
$screenshotPath = "C:\Repos\plant-grower\screenshots\game_capture_$(Get-Date -Format 'yyyyMMdd_HHmmss').png"
$bitmap.Save($screenshotPath, [System.Drawing.Imaging.ImageFormat]::Png)

$fileInfo = Get-Item $screenshotPath
Write-Host "Screenshot saved: $screenshotPath" -ForegroundColor Green
Write-Host "File size: $($fileInfo.Length) bytes" -ForegroundColor Gray

# Cleanup
$graphics.Dispose()
$bitmap.Dispose()

# Return path for upload
Write-Output $screenshotPath
