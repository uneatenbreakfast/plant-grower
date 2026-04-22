# Focus and Screenshot Godot Window

Add-Type -AssemblyName System.Windows.Forms
Add-Type -AssemblyName System.Drawing

# Find Godot window
$godotProcess = Get-Process | Where-Object {$_.ProcessName -like "*Godot*"} | Select-Object -First 1

if ($godotProcess) {
    Write-Host "Found Godot window: $($godotProcess.MainWindowTitle)" -ForegroundColor Green
    
    # Activate the window
    (New-Object -ComObject WScript.Shell).AppActivate($godotProcess.MainWindowTitle)
    Start-Sleep -Milliseconds 500
    
    # Take screenshot
    $bitmap = New-Object System.Drawing.Bitmap([System.Windows.Forms.Screen]::PrimaryScreen.Bounds.Width, [System.Windows.Forms.Screen]::PrimaryScreen.Bounds.Height)
    $graphics = [System.Drawing.Graphics]::FromImage($bitmap)
    $graphics.CopyFromScreen([System.Windows.Forms.Screen]::PrimaryScreen.Bounds.Location, [System.Drawing.Point]::Empty, $bitmap.Size)
    
    # Save
    $screenshotPath = "C:\Repos\plant-grower\screenshots\godot_focused_$(Get-Date -Format 'yyyyMMdd_HHmmss').png"
    $bitmap.Save($screenshotPath, [System.Drawing.Imaging.ImageFormat]::Png)
    
    Write-Host "Screenshot saved: $screenshotPath" -ForegroundColor Green
    
    # Cleanup
    $graphics.Dispose()
    $bitmap.Dispose()
    
    # Output path for upload
    Write-Output $screenshotPath
} else {
    Write-Host "Godot process not found!" -ForegroundColor Red
}
