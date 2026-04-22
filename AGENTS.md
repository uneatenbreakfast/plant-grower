# Plant Grower - AGENTS.md

## Project Overview
Mobile plant growing survival game built in Godot 4.6 using GDScript.

## How to Run Godot

### Godot Installation Path
```
D:\Program Files\Godot_v4.6.2-stable_mono_win64\Godot_v4.6.2-stable_mono_win64_console.exe
```

### Starting Godot from Command Line
```powershell
# Method 1: Use Start-Process with full path
Start-Process "D:\Program Files\Godot_v4.6.2-stable_mono_win64\Godot_v4.6.2-stable_mono_win64_console.exe" -ArgumentList "--path", "C:\Repos\plant-grower"

# Method 2: Run via cmd
cmd /c start "" "D:\Program Files\Godot_v4.6.2-stable_mono_win64\Godot_v4.6.2-stable_mono_win64_console.exe" --path "C:\Repos\plant-grower"

# Method 3: Direct invocation (blocks terminal)
& "D:\Program Files\Godot_v4.6.2-stable_mono_win64\Godot_v4.6.2-stable_mono_win64_console.exe" --path "C:\Repos\plant-grower"
```

### Checking if Godot is Running
```powershell
Get-Process | Where-Object {$_.ProcessName -like "*godot*"} | Select-Object ProcessName, Id, MainWindowTitle
```

### Reloading Scene in Godot
Once Godot is running, send F5 to reload the scene:
```powershell
$wshell = New-Object -ComObject WScript.Shell
$wshell.AppActivate('plant-grower')
Start-Sleep -Milliseconds 500
$wshell.SendKeys('{F5}')
```

### Stopping Godot
```powershell
Stop-Process -Name "Godot*" -Force
```

## Project Structure

### Active Files
- `scripts/Main.gd` - Main game controller (GDScript)
- `Scenes/MainGD.tscn` - Active scene
- `project.godot` - Project configuration

### Assets
- `assets/sprites/tiles/` - SVG sprites for tiles

### Inactive (C# - Not Working)
- `scripts/Data/` - C# enums
- `scripts/Grid/` - C# grid system
- `scripts/Managers/` - C# managers
- `scripts/UI/` - C# UI components
- `Scenes/Main.tscn` - C# scene

## Testing

### Screenshot Capture
```powershell
powershell -ExecutionPolicy Bypass -File C:\Repos\plant-grower\screenshot_game_final.ps1
```

Screenshots are saved to: `C:\Repos\plant-grower\screenshots\`

### Image Analysis
```bash
python C:\Repos\plant-grower\analyze_screenshots.py
```

## Known Issues

1. **C# doesn't work** - Use GDScript only
2. **Screenshot captures entire screen** - Fixed in screenshot_game_final.ps1 (now captures window region)
3. **Test mode creates duplicate visuals** - Disabled test_mode in Main.gd

## Development Workflow

1. Edit Main.gd
2. Reload scene with F5
3. Capture screenshot
4. Analyze screenshot or ask user for feedback
5. Iterate

## Test Mode

To enable automated testing, set `test_mode = true` in Main.gd:
```gdscript
var test_mode = true  # Set to false for normal gameplay
```

Test mode will:
- Automatically click on seed
- Grow adjacent tiles
- Advance days
- Trigger events
- Log results to console

## Current Game State

- Day counter: 0
- Resources: Water=20, Minerals=15, Energy=10
- Seed at position: (25, 18)
- Grid: 50x50 tiles, 32x32 pixel tile size
- Ground level: row 16
- Day duration: 60 seconds real-time
