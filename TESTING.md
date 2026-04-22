# Plant Grower - Visual Test Guide

## Current State

The game is ready to test but requires Godot Editor to run. Here's what you should see:

## Expected Visual Output

### 1. Startup Screen
```
┌────────────────────────────────────┐
│  Day: 0    Next Event: Rain (5)   │
│                                    │
│  💧 20  ⛏ 15  ⚡ 10  🌸 0       │
│                                    │
│                            [⏸]    │
└────────────────────────────────────┘

        [Sky Layer - Blue with Sun]
        
        [Ground Level - Grass Line]
        
        [Underground - Brown Soil]
              🌱 (Seed)
              
```

### 2. After Growing First Root
```
┌────────────────────────────────────┐
│  Day: 0    Next Event: Rain (5)   │
│                                    │
│  💧 20  ⛏ 10  ⚡ 10  🌸 0       │
│                                    │
│                            [⏸]    │
└────────────────────────────────────┘

        [Sky Layer - Blue]
        
        [Ground Level]
        
        [Underground]
              🌱
              │
              🌿 (Root)
              
```

### 3. After Reaching Water Source
```
┌────────────────────────────────────┐
│  Day: 1    Next Event: Rain (4)   │
│                                    │
│  💧 21  ⛏ 10  ⚡ 10  🌸 0       │
│                                    │
│                            [⏸]    │
└────────────────────────────────────┘

        [Sky Layer]
        
        [Ground Level]
        
        [Underground]
              🌱
              │
              🌿 ─── 💧 (Water Source)
              
```

### 4. Growing Stem Above Ground
```
┌────────────────────────────────────┐
│  Day: 2    Next Event: Rain (3)   │
│                                    │
│  💧 25  ⛏ 8  ⚡ 8  🌸 0        │
│                                    │
│                            [⏸]    │
└────────────────────────────────────┘

        [Sky Layer]
              🌲 (Stem)
        [Ground Level]
              │
        [Underground]
              🌱
              │
              🌿 ─── 💧
              
```

### 5. Growing Leaves
```
┌────────────────────────────────────┐
│  Day: 3    Next Event: Rain (2)   │
│                                    │
│  💧 20  ⛏ 7  ⚡ 9  🌸 0        │
│                                    │
│                            [⏸]    │
└────────────────────────────────────┘

        [Sky Layer]
              🍃 (Leaf)
              │
              🌲
        [Ground Level]
              │
        [Underground]
              🌱
              │
              🌿 ─── 💧
              
```

## How to Test

### Step 1: Open in Godot Editor

1. **Download Godot 4.6+** from https://godotengine.org/download
2. **Extract and run** `Godot_v4.6-stable_win64.exe`
3. **Import Project**: Click "Import" and navigate to `C:\Repos\plant-grower`
4. **Select `project.godot`** and click "Import & Edit"

### Step 2: Build C# Project

1. Wait for .NET build to auto-start
2. Or manually: **Build > Build Solution** (Ctrl+Shift+B)
3. Check Output panel for build errors

### Step 3: Run Game

1. Press **F5** or click Play button ▶️
2. Main scene should load automatically
3. Game starts immediately (no menu)

### Step 4: Test Gameplay

1. **Camera Pan**: Click and drag on empty space
2. **Zoom**: Use mouse wheel or pinch gesture
3. **Grow Tile**: Click on seed, then click adjacent tile
4. **Check Console**: View debug output at bottom

## Expected Console Output

```
Resources: Water=20, Minerals=15, Energy=10
Day: 1
Resources: Water=21, Minerals=15, Energy=10
Event warning: LightRain on day 5
Day: 5
Event executed: LightRain
Resources: Water=45, Minerals=15, Energy=10
```

## Visual Elements to Check

### Sprites (32x32)

✅ **Seed**: Brown circular seed
- Should appear at grid center (row 18)
- Underground layer (brown background)

✅ **Root**: Brown branching roots
- Should appear adjacent to seed
- Extending underground

✅ **Stem**: Green vertical stem
- Should appear at ground level (row 16)
- Above seed

✅ **Leaf**: Bright green leaf
- Should appear above ground
- In sky layer

✅ **Water Source**: Blue wavy water
- Should spawn randomly underground
- 3-5 pools per game

✅ **Mineral Deposit**: Purple crystals
- Should spawn randomly underground
- 5-8 deposits per game

## Common Issues

### 1. Blank Screen
- **Cause**: Main scene not set
- **Fix**: Project Settings > Application > Run > Main Scene: `res://Scenes/Main.tscn`

### 2. No Sprites
- **Cause**: SVG not imported
- **Fix**: Import assets in FileSystem, or use PNG instead

### 3. Script Errors
- **Cause**: C# not built
- **Fix**: Build > Build Solution (Ctrl+Shift+B)

### 4. Touch Not Working
- **Cause**: Desktop testing
- **Fix**: Use mouse clicks, touch only works on mobile/web export

## Performance Checklist

- [ ] Game runs at 60 FPS
- [ ] No console errors
- [ ] Camera pans smoothly
- [ ] Tiles grow correctly
- [ ] Resources update in HUD
- [ ] Events trigger on correct days
- [ ] Game over screen appears when seed dies

## Next Steps After Testing

1. **Fix Bugs**: Address any issues found
2. **Add Visual Feedback**: Tile highlights, valid moves
3. **Implement Animations**: Growth animations
4. **Add Sound**: Event warnings, growth sounds
5. **Mobile Build**: Export to Android/iOS

## Screenshots Location

When you run the game, you can take screenshots:
- **Godot Editor**: Debug > Take Screenshot
- **Windows**: Win+Shift+S
- **Save to**: `C:\Repos\plant-grower\screenshots\`

---

**Need Help?** Check `IMPLEMENTATION.md` for architecture details.
