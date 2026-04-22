# Screenshot Capture Script for Plant Grower

Write-Host "Taking screenshot of Godot Editor..." -ForegroundColor Cyan

# Wait for user to switch to Godot window
Write-Host "Please make sure Godot Editor is visible (press Alt+Tab if needed)" -ForegroundColor Yellow
Start-Sleep -Seconds 2

# Take screenshot using PowerShell
Add-Type -AssemblyName System.Windows.Forms
Add-Type -AssemblyName System.Drawing

# Capture entire screen
$bitmap = New-Object System.Drawing.Bitmap([System.Windows.Forms.Screen]::PrimaryScreen.Bounds.Width, [System.Windows.Forms.Screen]::PrimaryScreen.Bounds.Height)
$graphics = [System.Drawing.Graphics]::FromImage($bitmap)
$graphics.CopyFromScreen([System.Windows.Forms.Screen]::PrimaryScreen.Bounds.Location, [System.Drawing.Point]::Empty, $bitmap.Size)

# Save screenshot
$screenshotPath = "C:\Repos\plant-grower\screenshots\game_screenshot_$(Get-Date -Format 'yyyyMMdd_HHmmss').png"
New-Item -ItemType Directory -Force -Path "C:\Repos\plant-grower\screenshots" | Out-Null
$bitmap.Save($screenshotPath, [System.Drawing.Imaging.ImageFormat]::Png)

Write-Host "Screenshot saved to: $screenshotPath" -ForegroundColor Green
Write-Host "Opening screenshot..." -ForegroundColor Cyan

# Open the screenshot
Start-Process $screenshotPath

# Cleanup
$graphics.Dispose()
$bitmap.Dispose()
