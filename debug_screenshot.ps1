# Debug Screenshot Script - Fixed

Add-Type -AssemblyName System.Windows.Forms
Add-Type -AssemblyName System.Drawing

Write-Host "=== DEBUGGING SCREENSHOT SCRIPT ===" -ForegroundColor Cyan

# Create bitmap
$bitmap = New-Object System.Drawing.Bitmap(1920, 1080)
Write-Host "Bitmap created" -ForegroundColor Green

# Create graphics
$graphics = [System.Drawing.Graphics]::FromImage($bitmap)
Write-Host "Graphics created" -ForegroundColor Green

# Copy screen using integer coordinates
Write-Host "Copying screen..." -ForegroundColor Cyan
$graphics.CopyFromScreen(0, 0, 0, 0, $bitmap.Size)
Write-Host "Screen copied" -ForegroundColor Green

# Save
$testPath = "C:\Repos\plant-grower\screenshots\debug_test.png"
$bitmap.Save($testPath, [System.Drawing.Imaging.ImageFormat]::Png)
Write-Host "Saved to: $testPath" -ForegroundColor Green

$fileInfo = Get-Item $testPath
Write-Host "File size: $($fileInfo.Length) bytes" -ForegroundColor Gray

# Cleanup
$graphics.Dispose()
$bitmap.Dispose()

Write-Host "=== DONE ===" -ForegroundColor Cyan
