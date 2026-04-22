# Plant Grower - Quick Start Guide

## Project Status: ✅ Playable Prototype

### What's Implemented

**Core Systems (100% Complete)**
- ✅ 50x50 grid with tile placement
- ✅ Touch camera controls (pan, pinch-zoom)
- ✅ 5 tile types (Seed, Root, Stem, Leaf, Flower)
- ✅ Resource system (Water, Minerals, Energy)
- ✅ Day/night cycle (60 seconds = 1 day)
- ✅ Event system (Rain, Lawnmower, Drought)
- ✅ Game over detection
- ✅ Score calculation
- ✅ Tutorial hints

**Visuals (100% Complete)**
- ✅ All tile sprites (32x32 SVG)
- ✅ Environment sprites (water, minerals, ground, sky)
- ✅ HUD with resources and day counter
- ✅ Game over screen

### How to Run

1. **Open in Godot 4.6+**
   ```bash
   # Open the project folder in Godot Editor
   godot4 C:\Repos\plant-grower
   ```

2. **Build C# Project**
   - Wait for .NET build to complete
   - Or manually: Build > Build Solution

3. **Run the Game**
   - Press F5 or click Play button
   - Main scene auto-loads

### How to Play

**Objective**: Grow your plant as large as possible before disasters kill it!

**Controls:**
- **Tap tile**: Select or grow (if adjacent to selected tile)
- **Drag**: Pan camera
- **Pinch**: Zoom in/out
- **⏸ Button**: Pause game

**Gameplay:**
1. Game starts with a seed underground
2. Tap adjacent tiles to grow roots (costs 5 minerals)
3. Grow roots toward water 💧 and minerals ⛏️
4. Grow stems above ground (costs 3 minerals + 5 energy)
5. Grow leaves in sky (costs 10 water + 5 minerals)
6. Leaves generate energy ⚡ from sunlight
7. Survive events every 5 days!

**Tile Types:**
- **Root**: Collects water/minerals underground
- **Stem**: Transports resources above ground
- **Leaf**: Generates energy in sky
- **Flower**: Bonus score (100 points each)

**Events:**
- **Day 5**: Light Rain (+5 water to roots)
- **Day 10**: Lawnmower (destroys 1-3 above-ground tiles)
- **Day 15**: Heavy Rain (more water, minor flood risk)
- **Day 20**: Drought (-2 water, damage leaves)

**Scoring:**
```
Tiles × 10
+ Height × 50
+ Depth × 50
+ Days × 100
+ Flowers × 100
= Final Score
```

### Project Structure

```
plant-grower/
├── scripts/              # All C# scripts
│   ├── Data/            # Enums and constants
│   ├── Grid/            # PlantTile, GridManager
│   ├── Managers/        # Game, Resource, DayTimer, Score, Hint
│   └── UI/              # HUD, GameOverScreen
├── Scenes/              # Godot scenes
│   └── Main.tscn        # Main game scene
├── Prefabs/             # Reusable prefabs
│   └── PlantTile.tscn   # Tile prefab
├── assets/sprites/      # All sprites
│   └── tiles/           # Tile sprites (seed, root, stem, leaf, flower)
└── SPECS.md             # Full game design document
```

### Known Issues

1. **No Visual Feedback**: Clicking tiles doesn't show highlight
2. **No Animations**: Growth is instant (animations TODO)
3. **Limited Events**: Only 3 of 10 events implemented
4. **One Seed Type**: Only Common Sprout available
5. **No Save/Load**: Game state lost on close

### Next Development Steps

**Immediate (To Make Playable):**
- [ ] Add tile selection highlight
- [ ] Add resource source visuals (water pools, crystals)
- [ ] Show valid growth tiles
- [ ] Add event warning popups

**Short-term (Polish):**
- [ ] Growth animations (0.5-1 sec)
- [ ] All 10 events with difficulty scaling
- [ ] 5 seed types with unique abilities
- [ ] Sound effects and music

**Long-term (Features):**
- [ ] Save/Load system
- [ ] Seed unlock achievements
- [ ] Leaderboards
- [ ] Mobile build (Android/iOS)

### Debugging

**Console Output:**
- Resources logged each day
- Events logged when triggered
- Game over shows final score

**Common Errors:**
- `NullReferenceException`: Check node paths in `_Ready()`
- `Scene not found`: Ensure `Main.tscn` is in `Scenes/`
- `Script not found`: Build C# solution first

### Performance

**Target**: 60 FPS on mobile
**Current**: Untested
**Optimization**: Not started

### Contributing

1. Read `SPECS.md` for game design
2. Check `IMPLEMENTATION.md` for architecture
3. Follow existing code style
4. Test before committing

### Credits

- **Engine**: Godot 4.6
- **Language**: C# (.NET 6+)
- **Sprites**: Custom SVG (32x32)
- **Design**: Based on user requirements

### License

MIT (or specify your license)

---

**Questions?** Check `SPECS.md` or `IMPLEMENTATION.md` for details.
