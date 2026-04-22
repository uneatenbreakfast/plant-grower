# Reload Files and Run Game

Add-Type -AssemblyName System.Windows.Forms
Add-Type -AssemblyName System.Drawing

# Activate Godot window
$godotProcess = Get-Process | Where-Object {$_.ProcessName -like "*Godot*"} | Select-Object -First 1

if ($godotProcess) {
    Write-Host "Activating Godot window..." -ForegroundColor Cyan
    (New-Object -ComObject WScript.Shell).AppActivate($godotProcess.MainWindowTitle)
    Start-Sleep -Milliseconds 1000
    
    # Send Ctrl+Shift+R to reload (or try Alt+R for reload)
    Write-Host "Reloading files (Ctrl+Shift+R)..." -ForegroundColor Cyan
    [System.Windows.Forms.SendKeys]::SendWait("^(+R)")
    Start-Sleep -Milliseconds 2000
    
    # Send F5 to run the game
    Write-Host "Pressing F5 to run game..." -ForegroundColor Cyan
    [System.Windows.Forms.SendKeys]::SendWait("{F5}")
    
    # Wait for game to start
    Write-Host "Waiting for game to start (4 seconds)..." -ForegroundColor Yellow
    Start-Sleep -Seconds 4
    
    # Take screenshot
    Write-Host "Taking screenshot..." -ForegroundColor Cyan
    $bitmap = New-Object System.Drawing.Bitmap([System.Windows.Forms.Screen]::PrimaryScreen.Bounds.Width, [System.Windows.Forms.Screen]::PrimaryScreen.Bounds.Height)
    $graphics = [System.Drawing.Graphics]::FromImage($bitmap)
    $graphics.CopyFromScreen([System.Windows.Forms.Screen]::PrimaryScreen.Bounds.Location, [System.Drawing.Point]::Empty, $bitmap.Size)
    
    # Save
    $screenshotPath = "C:\Repos\plant-grower\screenshots\game_reloaded_$(Get-Date -Format 'yyyyMMdd_HHmmss').png"
    $bitmap.Save($screenshotPath, [System.Drawing.Imaging.ImageFormat]::Png)
    
    Write-Host "Screenshot saved: $screenshotPath" -ForegroundColor Green
    
    # Cleanup
    $graphics.Dispose()
    $bitmap.Dispose()
    
    Write-Output $screenshotPath
} else {
    Write-Host "Godot process not found!" -ForegroundColor Red
}
