# Plant Grower - Documentation Index

## 📚 Complete Documentation

### Quick Links

1. **[README.md](README.md)** - Quick start guide and how to play
2. **[SPECS.md](SPECS.md)** - Complete game design specification
3. **[IMPLEMENTATION.md](IMPLEMENTATION.md)** - Technical architecture and code structure
4. **[TESTING.md](TESTING.md)** - Testing instructions and checklist
5. **[DEV_SUMMARY.md](DEV_SUMMARY.md)** - Development progress and statistics

### Visual References

6. **[VISUAL_MOCKUPS.md](VISUAL_MOCKUPS.md)** - ASCII art mockups of gameplay
7. **[STATUS.html](STATUS.html)** - Visual project status dashboard (open in browser)
8. **[preview.html](preview.html)** - Interactive HTML preview (open in browser)

### Asset Documentation

9. **[assets/sprites/SPRITES.md](assets/sprites/SPRITES.md)** - Sprite reference guide

## 🎮 Project Overview

**Status**: ✅ Playable Prototype (78% complete)  
**Engine**: Godot 4.6+  
**Language**: C# (.NET 8.0)  
**Platform**: Mobile (Android/iOS), Desktop

## 📊 Progress

- **Completed**: 25 tasks
- **Remaining**: 7 tasks
- **Progress**: 78%

## 🚀 Quick Start

### Prerequisites
- Godot 4.6+ (https://godotengine.org/download)
- .NET 8.0 SDK

### Run the Game
```bash
# 1. Open Godot Editor
godot4 C:\Repos\plant-grower

# 2. Import project
#    Click "Import" → Select project.godot → Import & Edit

# 3. Build C# project
#    Build > Build Solution (Ctrl+Shift+B)

# 4. Run
#    Press F5 or click Play button ▶️
```

## 📁 Project Structure

```
plant-grower/
├── README.md              ← You are here
├── SPECS.md               ← Game design
├── IMPLEMENTATION.md      ← Technical docs
├── TESTING.md             ← Testing guide
├── DEV_SUMMARY.md         ← Progress report
├── VISUAL_MOCKUPS.md      ← Visual mockups
├── STATUS.html            ← Status dashboard
├── preview.html           ← HTML preview
│
├── scripts/               ← All C# scripts
│   ├── Data/             ← Enums & constants
│   ├── Grid/             ← Grid system
│   ├── Managers/         ← Game managers
│   └── UI/               ← UI components
│
├── Scenes/               ← Godot scenes
│   └── Main.tscn         ← Main game scene
│
├── Prefabs/              ← Reusable prefabs
│   └── PlantTile.tscn    ← Tile prefab
│
├── assets/               ← All assets
│   └── sprites/          ← Sprite assets
│       └── tiles/        ← Tile sprites (SVG)
│
├── plant-grower.csproj   ← C# project file
└── project.godot         ← Godot config
```

## 🎯 Game Overview

**Objective**: Grow your plant as large as possible before disasters kill it!

**Gameplay**:
- Start with a seed underground
- Grow roots to collect water and minerals
- Grow stems above ground
- Grow leaves to generate energy
- Survive events every 5 days
- Score points based on size and survival

**Controls**:
- **Tap**: Select tile / Grow tile
- **Drag**: Pan camera
- **Pinch**: Zoom in/out
- **⏸ Button**: Pause game

## 📈 Statistics

- **Total Files**: 26
- **C# Scripts**: 14
- **Lines of Code**: ~3,200
- **SVG Sprites**: 9
- **Documentation**: 6 files

## 🔗 External Links

- **Godot Engine**: https://godotengine.org
- **Godot Docs**: https://docs.godotengine.org
- **C# Guide**: https://docs.godotengine.org/en/stable/tutorials/scripting/c_sharp/index.html

## 📝 License

MIT License (or specify your own)

## 🤝 Contributing

1. Read documentation
2. Follow code style
3. Test before committing
4. Create pull request

---

**Last Updated**: April 7, 2026  
**Version**: 0.1.0 (Prototype)
