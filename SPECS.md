# Plant Grower - Game Design Specification

## Overview

A survival-puzzle mobile game where players grow a plant as large as possible before natural disasters strike. The game combines resource management, strategic tile placement, and risk/reward decisions in a 2D grid-based world.

## Core Pillars

1. **Survival** - Race against time before disasters strike
2. **Strategy** - Decide where to grow roots vs stems vs leaves
3. **Resource Balance** - Manage water, minerals, and energy
4. **Risk/Reward** - Grow fast for size vs prepare for disasters

---

## Gameplay Loop

### Time System

- **1 minute real-time = 1 in-game day**
- Game runs in real-time while app is open
- Natural events occur on specific days (5, 10, 15, etc.)
- Player can pause/suspend growth to plan

### Session Flow

```
Game Start
	↓
Receive random seed type (buried underground)
	↓
Each Day (1 minute):
	├─ Plant consumes resources (water, energy)
	├─ Player clicks adjacent tiles to grow
	└─ Resource flows through plant network
	↓
Event Day (Day 5, 10, 15...)
	├─ Good Event: Rain (wets soil), Fertilizer drop
	└─ Bad Event: Lawnmower, Drought, Pests
	↓
Plant Survives → Continue growing
Plant Dies → Game Over, show final size/stats
	↓
Restart with new seed type
```

### Core Mechanics

**Grid System:**
```
┌─────────────────────────────────┐
│  Sky Layer (above ground)       │
│  - Sunlight source              │
│  - Leaves collect energy here   │
├─────────────────────────────────┤
│  Ground Level                   │
│  - Stem tiles grow here         │
│  - Lawnmower threat area        │
├─────────────────────────────────┤
│  Underground Layer              │
│  - Seed starts here             │
│  - Root tiles grow here         │
│  - Water sources                │
│  - Mineral deposits             │
└─────────────────────────────────┘
```

**Tile Growth:**
- Player clicks empty tile adjacent to existing plant piece
- Tile type chosen based on direction:
  - Underground + adjacent to root → Root tile
  - Above ground + adjacent to stem → Stem tile  
  - Adjacent to stem with space → Leaf tile
- Each tile costs resources to grow

**Resource Flow:**
```
Water: Water source → Roots → Stem → Leaves (consumed)
Minerals: Mineral deposit → Roots → Stem (growth material)
Energy: Sunlight → Leaves → Stem → Roots (growth fuel)
```

---

## Plant System

### Plant Tile Types

| Tile | Layer | Function | Resource Cost |
|------|-------|----------|---------------|
| **Seed** | Underground | Starting point, stores initial resources | Given at start |
| **Root** | Underground | Collects water/minerals, transports to stem | 5 minerals |
| **Stem** | Ground | Transport hub, structural support | 3 minerals + 5 energy |
| **Leaf** | Sky | Photosynthesis (energy generation) | 10 water + 5 minerals |
| **Flower** | Sky | Reproduction (bonus seeds/score) | 20 energy + 10 water |

### Resource System

**Resources:**

| Resource | Source | Use | Storage |
|----------|--------|-----|---------|
| **Water** | Water sources underground | Leaf creation, energy production | Roots + Stem |
| **Minerals** | Mineral deposits underground | Root + Stem + Leaf creation | Roots |
| **Energy** | Sunlight via photosynthesis | Growth, survival during disasters | Stem + Roots |

**Resource Generation:**
- **Water**: Root tiles adjacent to water source collect 1 water/day
- **Minerals**: Root tiles adjacent to mineral deposit collect 1 mineral/day  
- **Energy**: Leaf tiles generate 1 energy/day (if connected to stem)

**Resource Limits:**
- Each root tile stores: 10 water, 10 minerals
- Each stem tile stores: 20 water, 5 energy (transports minerals)
- Each leaf tile stores: 5 water, 10 energy
- Resources flow through connected tiles (must be path to source)

### Plant Piece Properties

**Root Tile:**
- Collects from adjacent sources
- Health: 50 HP
- Destroyed by: Underground pests, rot from flooding

**Stem Tile:**
- Transport corridor
- Health: 30 HP  
- Destroyed by: Lawnmower, wind, animals

**Leaf Tile:**
- Energy generator
- Health: 20 HP
- Destroyed by: Lawnmower, drought, disease

**Flower Tile:**
- Score multiplier
- Health: 15 HP
- Destroyed by: Same as leaf

---

## Events System

### Natural Events Timeline

Events occur every 5 days, alternating between beneficial and harmful:

| Day | Event | Type | Effect |
|-----|-------|------|--------|
| **5** | Light Rain | Good | All soil tiles become wet, +5 water to adjacent roots |
| **10** | Lawnmower | Bad | Destroys 1-3 random above-ground tiles (stem/leaf/flower) |
| **15** | Heavy Rain | Good | Floods underground, all roots collect water, minor flood risk |
| **20** | Drought | Bad | -2 water from all tiles, leaves take 10 damage if no water |
| **25** | Bee Swarm | Good | All flowers produce 2x score bonus |
| **30** | Wind Storm | Bad | 30% chance to disconnect each leaf/flower from stem |
| **35** | Fertilizer Drop | Good | All mineral deposits +5 minerals |
| **40** | Pest Invasion | Bad | 1-2 root tiles take 30 damage |
| **45** | Perfect Weather | Good | All tiles regenerate 10 HP |
| **50** | Mega Lawnmower | Bad | Destroys entire top row of above-ground tiles |

### Event Details

**Event Warnings:**
- All events have 5-second warning before execution
- Warning shows event name + icon in center of screen
- Audio alert plays during warning (varies by severity)
- Player can still grow tiles during warning

**Warning Audio by Event Type:**
```
Good Events:     Cheerful chime, birds chirping
Minor Bad:       Subtle warning tone
Moderate Bad:    Alarm beep (2 seconds)
Major Bad:       Loud siren/horn (5 seconds)
Extreme:         Extended alarm (7 seconds)
```

**Rain Events:**
```
Light Rain: 
  - All soil tiles become wet
  - Roots adjacent to wet soil collect +5 water instantly
  - Visual: Rain drops, soil darkens

Heavy Rain:
  - All effects of Light Rain
  - Risk: 20% chance each root tile gets "rot" condition (5 damage/day for 3 days)
  - Visual: Heavy downpour, puddles
```

**Lawnmower Events:**
```
Lawnmower (Day 10):
  - Targets above-ground tiles only
  - Destroys 1-3 random tiles (prioritizes leaves/flowers)
  - Player sees warning 5 seconds before
  - Visual: Lawnmower sprite moves across screen

Mega Lawnmower (Day 50):
  - Destroys entire top row of plant
  - Cannot be avoided, player must grow multiple rows deep
  - Visual: Large lawnmower, louder sound
```

**Other Events:**
```
Drought:
  - All tiles lose 2 water
  - Leaves take 10 damage if water < 5
  - Visual: Sun intensifies, soil cracks

Wind Storm:
  - 30% chance per leaf/flower to disconnect
  - Disconnected tiles die (no resource flow)
  - Visual: Strong wind, tiles shake

Pest Invasion:
  - Underground pests attack roots
  - 1-2 root tiles take 30 damage
  - Player can see pests approaching (warning)
  - Visual: Bug sprites, root tiles flash red
```

---

## Grid Layout & Camera

### Grid Structure

```
Dimensions: 50 x 50 tiles (can expand)
Layer Separation:
  - Sky: Rows 0-15 (above ground)
  - Ground: Row 16 (surface level)
  - Underground: Rows 17-49

Tile Size: 32 x 32 pixels (mobile-friendly)
Camera: Pan/zoom with touch controls
  - Pinch to zoom (0.5x - 2x)
  - Drag to pan
  - Double-tap to center on seed
```

### Resource Sources in Grid

**Water Sources:**
```
Underground pools (rivers, lakes)
Generation: Random 3-5 pools per game
Size: 2x2 to 5x5 tiles each
Yield: 1 water per adjacent root per day
```

**Mineral Deposits:**
```
Underground crystals/nodes
Generation: Random 5-8 deposits per game  
Size: 1x1 to 3x3 tiles each
Yield: 1 mineral per adjacent root per day
```

**Sunlight:**
```
Sky layer (rows 0-15)
Intensity: 1 energy per leaf per day
Bonus: +0.5 energy for leaves above row 10 (high altitude)
```

---

## Seed Types

### Starting Seeds (Random at Game Start)

| Seed Type | Growth Bonus | Special Ability | Starting Resources |
|-----------|--------------|-----------------|-------------------|
| **Common Sprout** | None | Balanced stats | 20 water, 15 minerals, 10 energy |
| **Desert Succulent** | +50% water efficiency | Drought resistance | 10 water, 20 minerals, 15 energy |
| **Water Lily** | +100% in wet soil | Double water collection | 30 water, 10 minerals, 5 energy |
| **Vine** | +1 tile reach | Can grow diagonally | 15 water, 15 minerals, 15 energy |
| **Tree** | +50 HP to stems | Higher HP all tiles | 15 water, 20 minerals, 10 energy |

### Seed Distribution

- **60%** Common Sprout
- **15%** Desert Succulent  
- **15%** Water Lily
- **5%** Vine
- **5%** Tree

---

## Game Over & Scoring

### Win/Loss Conditions

**Game Over Triggers:**
1. **Complete Death**: All plant tiles destroyed
2. **Seed Death**: Seed tile HP reaches 0
3. **Disaster Kill**: Mega Lawnmower destroys last stem tile

**Survival Goal:**
- Survive as many days as possible
- No "win" state, only high scores

### Scoring System

```
Final Score = 
  (Total Tiles × 10) + 
  (Max Height × 50) + 
  (Max Depth × 50) + 
  (Days Survived × 100) +
  (Flower Tiles × 100) +
  (Seed Type Bonus)
```

**Score Breakdown:**
| Metric | Points | Description |
|--------|--------|-------------|
| Tiles | 10 each | Total plant pieces grown |
| Height | 50 per tile | Highest tile above ground |
| Depth | 50 per tile | Deepest root tile |
| Days | 100 each | Total days survived |
| Flowers | 100 each | Flower tiles at game end |
| Seed Bonus | 0-500 | Based on seed type difficulty |

**Leaderboards:**
- Daily (last 24 hours)
- Weekly (last 7 days)  
- All-time
- By seed type

---

## Visual Style

### Art Direction

- **Palette**: Earthy greens, browns, bright sky blues
- **Style**: Pixel art, 2D top-down view
- **Animation**: Growth animations, particle effects for resources

### Tile Visuals

```
Underground Layers:
  ┌─────┐
  │ ∼∼∼ │  Water source (blue, wavy)
  │ ◊◊◊ │  Mineral deposit (purple crystals)
  │ ═══ │  Root tile (brown, root texture)
  │  ●  │  Seed (large brown circle)
  └─────┘

Ground Level:
  ┌─────┐
  │ ███ │  Soil/surface (dark brown)
  │ ┃┃┃ │  Stem tile (green, vertical)
  └─────┘

Sky Layer:
  ┌─────┐
  │ ╱╲  │  Leaf tile (bright green, leaf shape)
  │ ❀  │  Flower tile (colorful, bloom)
  │ ☀  │  Sun indicator (corner of screen)
  └─────┘
```

### UI Design

**HUD (Always Visible):**
```
┌──────────────────────────────────┐
│ Day: 15    Next Event: Rain (0:30)│
│                                  │
│ 💧 Water: 45  ⛏ Minerals: 23     │
│ ⚡ Energy: 18  🌸 Score: 1,240    │
│                                  │
│ [Pause] [Grid View] [Help]       │
└──────────────────────────────────┘
```

### Tile Growth Animation

**Animation Flow:**
```
1. Player taps valid adjacent tile
2. Tile highlights with preview sprite
3. 0.5-1 second growth animation plays:
   - Ground cracks (root)
   - Stem shoots up (stem)  
   - Leaf unfurls (leaf)
4. Tile becomes active
5. Player can immediately tap next tile
```

**No Cooldown**: Player can tap next tile while animation plays. Multiple animations can queue/play simultaneously.

### Resource Management

**Storage:**
- All resources stored in plant tiles
- HUD shows TOTALS across all connected tiles
- Disconnected tiles: resources trapped, not counted

**No Decay:**
- Resources never decrease except for growth
- Can stockpile indefinitely
- Encourages strategic resource banking

**Collection:**
- Roots collect from adjacent sources automatically each day
- All connected tiles pool resources in HUD
- Player sees: "💧 45  ⛏ 23  ⚡ 18"

---

## Tutorial System

### Helpful Hints (Contextual Tooltips)

Hints appear contextually during first playthrough:

**On Game Start:**
```
┌─────────────────────────────────┐
│ 🌱 Your seed has begun growing! │
│                                 │
│ Tap adjacent tiles to grow      │
│ roots underground.              │
│                                 │
│ [Got it]                        │
└─────────────────────────────────┘
```

**When Resources Available:**
```
┌─────────────────────────────────┐
│ You have enough resources!      │
│                                 │
│ 💧 45  ⛏ 23  ⚡ 18             │
│                                 │
│ Root: 5 minerals                │
│ Stem: 3 minerals + 5 energy     │
│ Leaf: 10 water + 5 minerals     │
│                                 │
│ [Continue]                      │
└─────────────────────────────────┘
```

**Before First Event (Day 5):**
```
┌─────────────────────────────────┐
│ ⚠️ Event incoming in 5 seconds! │
│                                 │
│ 🌧️ Light Rain is approaching   │
│                                 │
│ Rain helps - it waters all      │
│ your tiles!                     │
│                                 │
│ [Continue]                      │
└─────────────────────────────────┘
```

**Hint Triggers:**
1. First tile growth
2. First resource collected
3. Before each event type (first occurrence only)
4. When plant reaches milestones (height/depth)
5. When game over imminent (low HP)

**Hint Settings:**
- Can be disabled in settings
- "Don't show again" checkbox on each hint
- Re-enable hints in settings menu

---

## Game Flow

### Start Sequence

```
App Opens
	↓
[No Menu Screen]
	↓
Fade In → Grid Visible
	↓
Seed animates into ground
	↓
First Hint: "Your seed has begun growing!"
	↓
Day counter starts (Day 0)
	↓
Player can immediately tap tiles
	↓
HUD appears after first growth
```

**No Menu Screen:**
- Game starts immediately
- Pause button in top-right corner
- Settings accessible from pause menu
- Stats accessible from pause menu

### Session Flow

```
Day Cycle (60 seconds):
├─ Second 0-50: Normal gameplay
├─ Second 55: Event warning (if event day)
│   ├─ Visual: Event name + icon
│   ├─ Audio: Warning sound
│   └─ Player can still grow
├─ Second 60: Day advances
│   ├─ Resources collected from sources
│   ├─ Event executes (if event day)
│   └─ Day counter increments
└─ Repeat

Game Over:
├─ All tiles destroyed OR seed HP = 0
├─ Screen fades to grayscale
├─ Game Over screen appears:
│   ├─ Final Score: 1,240
│   ├─ Days Survived: 23
│   ├─ Tiles Grown: 87
│   ├─ Max Height: 12
│   ├─ Max Depth: 8
│   └─ Seed Type: Common Sprout
└─ [Play Again] [Share Score] [Leaderboard]
```

---

## Seed Unlock System

### Unlockable Seed Types

| Seed | Unlock Condition | Reward |
|------|-----------------|--------|
| **Common Sprout** | Start with this | Balanced stats |
| **Desert Succulent** | Survive 10 days | Water efficiency |
| **Water Lily** | Collect 100 water total | Double water collection |
| **Vine** | Grow 50 tiles | Diagonal growth |
| **Tree** | Reach height of 15 tiles | +50 HP to stems |

### Seed Selection UI

```
After Unlocking Multiple Seeds:

┌─────────────────────────────────┐
│ Choose Your Seed                │
│                                 │
│ [Random] - Surprise me!         │
│                                 │
│ 🌱 Common Sprout (balanced)     │
│ 🌵 Desert Succulent (efficient) │
│ 🪷 Water Lily (water specialist)│
│ 🌿 Vine (flexible growth)       │
│ 🌳 Tree (hardy)                 │
│                                 │
│ 🔒 Unlock more by completing    │
│    achievements!                │
└─────────────────────────────────┘
```

**Selection Flow:**
1. Game starts → Random seed (first playthrough)
2. After unlocking 2+ seeds → Seed selection screen appears
3. Player chooses or picks "Random"
4. Selected seed starts in grid center

---

## Audio Design

### Music

- **Ambient**: Soft nature sounds (birds, wind, rustling leaves)
- **Event Music**: Intensifies during disasters (lawnmower, pests)
- **Success Stings**: Happy chime when growing tiles

### Sound Effects

| Event | Sound |
|-------|-------|
| Tile Growth | Soft pop + rustle |
| Water Collect | Gentle bubbling |
| Energy Generate | Soft hum, chime |
| Lawnmower | Loud engine, grass cutting |
| Rain | Patter, splash |
| Pest Attack | Chewing, squeaking |
| Game Over | Wilting sound, thud |

### Event Warning Sounds

| Event Severity | Warning Sound | Duration |
|----------------|---------------|----------|
| **Good Events** (Rain, Fertilizer) | Cheerful chime + birds | 3 sec |
| **Minor Bad** (Drought) | Subtle warning tone | 2 sec |
| **Moderate Bad** (Wind, Pests) | Alarm beep pattern | 4 sec |
| **Major Bad** (Lawnmower) | Loud siren/horn | 5 sec |
| **Extreme** (Mega Lawnmower) | Extended alarm | 7 sec |

---

## Questions to Clarify

### All Design Decisions Answered ✓

**Growth & Resources:**
1. ✅ Growth Speed: Animated (0.5-1 sec), can queue multiple growths
2. ✅ Resource Decay: None - only consumed for growth
3. ✅ Resource UI: Totals in HUD only
4. ✅ Tile Costs: Balanced as proposed

**Game Flow:**
5. ✅ Start Screen: Jump straight into game
6. ✅ Tutorial: Helpful hints/tooltips only (contextual)
7. ✅ Seed Selection: Random until unlocked
8. ✅ Offline Mode: Pause when closed

**Events & Difficulty:**
9. ✅ Event Warnings: 5 seconds with audio alerts
10. ✅ Difficulty Scaling: Yes - events get harder over time

**Additional:**
11. ✅ Grid: Fixed 50x50, no expansion
12. ✅ Art Style: Pixel art, 32x32 tiles
13. ✅ Monetization: Start free/ad-free prototype

---

## Summary

**Core Loop:** Grow plant by tapping tiles → Collect resources → Survive events → Score high

**Unique Selling Points:**
- Tile-based strategic growth (roots underground, stems above, leaves sky)
- Real-time survival (1 minute = 1 day)
- Resource management with no decay
- Progressive difficulty (events scale harder)
- Unlockable seed types with unique abilities

**Target Experience:**
- Quick sessions (5-15 minutes)
- Strategic depth (growth direction, resource priority)
- Tension (event warnings, survival pressure)
- Replayability (different seeds, score chasing)

---

## Controls (Mobile Touch)

### Touch Gestures

| Gesture | Action |
|---------|--------|
| **Tap** | Select tile / Grow tile (if adjacent) |
| **Long Press** | Tile info popup |
| **Drag** | Pan camera |
| **Pinch** | Zoom in/out |
| **Double Tap** | Center camera on seed |
| **Two-finger Tap** | Quick pause |

### UI Buttons

```
[⏸ Pause]       - Pause game (time stops)
[🗺 Grid View]   - Toggle grid overlay
[❓ Help]        - Show tutorial
[🔄 Restart]    - New game (with confirmation)
[📊 Stats]       - Detailed plant stats
[⚙ Settings]    - Audio, controls, accessibility
```

---

## Technical Architecture (Godot 4.6)

### Scene Structure

```
Main.tscn
├── Grid (Node2D)
│   ├── TileMap (TileMapLayer)
│   ├── PlantTiles (Node2D)
│   │   └── PlantTile (x instances, Sprite2D)
│   ├── ResourceSources (Node2D)
│   │   ├── WaterSource (Area2D)
│   │   └── MineralDeposit (Area2D)
│   └── Effects (Node2D)
│       ├── RainParticles (GPUParticles2D)
│       └── GrowthAnimation (AnimatedSprite2D)
├── Camera (Camera2D)
│   └── Touch controls (pan/zoom)
├── UI (CanvasLayer)
│   ├── HUD (Control)
│   ├── EventPopup (Control - hidden)
│   ├── GameOverScreen (Control - hidden)
│   └── PauseMenu (Control - hidden)
└── Systems (Node)
	├── GridManager (Node)
	├── PlantManager (Node)
	├── ResourceManager (Node)
	├── EventManager (Node)
	├── ScoreManager (Node)
	└── SaveManager (Node)
```

### Core Scripts

```csharp
// PlantTile.cs
public enum TileType { Seed, Root, Stem, Leaf, Flower }

public class PlantTile : Node2D {
	public TileType Type { get; set; }
	public Vector2I GridPosition { get; set; }
	public int Health { get; set; }
	public int WaterStored { get; set; }
	public int MineralsStored { get; set; }
	public int EnergyStored { get; set; }
	public List<PlantTile> ConnectedTiles { get; set; }
	
	public void GrowTo(Vector2I targetPos);
	public void CollectResources();
	public void TakeDamage(int amount);
	public bool IsConnectedToSeed();
}

// SeedData.cs (Resource)
public partial class SeedData : Resource {
	public string Name { get; set; }
	public float WaterEfficiency { get; set; }
	public float GrowthBonus { get; set; }
	public int HealthBonus { get; set; }
	public int StartingWater { get; set; }
	public int StartingMinerals { get; set; }
	public int StartingEnergy { get; set; }
	public bool CanGrowDiagonal { get; set; }
	public Texture2D[] TileSprites { get; set; }
}
```

### Data Structures

```csharp
// Save data structure
public class SaveData {
	public int CurrentDay { get; set; }
	public float TimeUntilNextDay { get; set; }
	public SeedData CurrentSeed { get; set; }
	public List<TileSaveData> PlantTiles { get; set; }
	public List<SourceSaveData> WaterSources { get; set; }
	public List<SourceSaveData> MineralDeposits { get; set; }
	public int TotalScore { get; set; }
	public int MaxHeight { get; set; }
	public int MaxDepth { get; set; }
}

public class TileSaveData {
	public TileType Type { get; set; }
	public Vector2I GridPos { get; set; }
	public int Health { get; set; }
	public int Water { get; set; }
	public int Minerals { get; set; }
	public int Energy { get; set; }
}
```

### Key Systems

**1. GridManager**
```csharp
public class GridManager : Node {
	// 50x50 grid stored as 2D array
	// Handles tile placement, adjacency checks
	// Manages grid expansion if needed
	public bool CanGrowTile(Vector2I fromPos, Vector2I toPos);
	public TileType GetTileTypeForPosition(Vector2I pos, Vector2I targetPos);
	public List<PlantTile> GetAdjacentTiles(Vector2I pos);
}
```

**2. ResourceManager**
```csharp
public class ResourceManager : Node {
	// Calculates resource flow through plant network
	// Water flows: source → root → stem → leaf
	// Energy flows: leaf → stem → root (reverse)
	// Updates every game tick
	public void CalculateResourceFlow();
	public int GetTotalResource(ResourceType type);
}
```

**3. EventManager**
```csharp
public class EventManager : Node {
	// Tracks day count, triggers events
	// Handles event execution (rain, lawnmower, etc.)
	// Shows event warnings
	public void CheckForEvent(int day);
	public void ExecuteEvent(GameEvent gameEvent);
	public void ShowEventWarning(GameEvent gameEvent, float secondsBefore);
}
```

**4. PlantManager**
```csharp
public class PlantManager : Node {
	// Manages all plant tiles
	// Handles growth, death, connections
	// Checks for game over conditions
	public void GrowTile(Vector2I targetPos);
	public void RemoveTile(PlantTile tile);
	public bool IsGameOver();
}
```

---

## Content Roadmap

### Content Roadmap

### Phase 1: Core Prototype (Weeks 1-2)
- [ ] Grid system with TileMap (50x50)
- [ ] Camera pan/zoom controls (touch)
- [ ] Seed placement at grid center
- [ ] Tile data structure (HP, position, type)
- [ ] Basic tile growth (root, stem, leaf)
- [ ] Resource tracking (water, minerals, energy)

### Phase 2: Resource Systems (Weeks 3-4)
- [ ] Water source generation (3-5 pools)
- [ ] Mineral deposit generation (5-8 deposits)
- [ ] Resource collection logic (adjacent roots)
- [ ] Resource flow through connected tiles
- [ ] Energy generation from leaves
- [ ] Total resource display in HUD

### Phase 3: Events System (Weeks 5-6)
- [ ] Day/night cycle (1 minute = 1 day)
- [ ] Day counter in HUD
- [ ] Event triggers on day 5, 10, 15...
- [ ] Rain event (visual + gameplay effect)
- [ ] Lawnmower event (tile destruction)
- [ ] Event warning system (5 sec before)
- [ ] Event popup/announcement

### Phase 4: Polish & UI (Weeks 7-8)
- [ ] All 5 seed types implemented
- [ ] Growth animations (0.5-1 sec each)
- [ ] Particle effects (rain, growth sparkles)
- [ ] Sound effects (growth, events, UI)
- [ ] Background music (ambient nature)
- [ ] HUD implementation (resources, day, score)
- [ ] Game over screen with final score
- [ ] Score calculation and display

### Phase 5: Advanced Features (Weeks 9-10)
- [ ] All 10 events implemented
- [ ] Flower tiles for bonus score
- [ ] Seed type randomization
- [ ] Touch control refinement
- [ ] Tutorial/tooltips
- [ ] Save/Load system (pause on close)
- [ ] Statistics tracking

### Phase 6: Launch Prep (Weeks 11-12)
- [ ] Performance optimization (60 FPS target)
- [ ] Memory optimization (< 200MB)
- [ ] Mobile optimization (touch, battery)
- [ ] Bug fixes and balancing
- [ ] Leaderboards implementation
- [ ] Build for Android (primary)
- [ ] Build for iOS (secondary)
- [ ] Playtesting and polish

---

## Questions to Clarify

### Design Decisions (Answered)

1. **Resource Decay**: Resources do NOT decay over time. Only consumed when growing tiles. Players can stockpile without penalty.

2. **Resource Visuals**: Show TOTALS in HUD only. Per-tile amounts not displayed. Simpler UI, easier to track.

3. **Event Warnings**: 5-10 seconds warning before events (proposed: 5 seconds).

4. **Growth Speed**: Animated growth (0.5-1 second animation). Not instant, not cooldown-based. Polished feel with pacing.

5. **Tile Costs**: Balanced as proposed (Root: 5 minerals, Stem: 3 minerals + 5 energy, Leaf: 10 water + 5 minerals).

6. **Grid Expansion**: Fixed 50x50 from start. No dynamic expansion needed.

7. **Offline Progress**: Game PAUSES when closed. State saved at exit. No background progression. Player-friendly.

8. **Multiplayer**: Leaderboards/achievements planned. Primarily single-player.

9. **Monetization**: TBD. Start with free/ad-free prototype.

10. **Art Style**: Pixel art, 32x32 tiles confirmed.

### Remaining Questions (Answered)

1. **Tile growth cooldown**: Can queue multiple growths during animation. No cooldown, animations play simultaneously.

2. **Event warning sound**: YES - audio alert plays during event warnings.

3. **Tutorial depth**: Helpful hints/tooltips only. No full tutorial level. Players learn by playing.

4. **Start screen**: Jump straight into game. No menu screen before gameplay.

5. **Seed selection**: Random seed forced until player unlocks different seed types through achievements.

6. **Difficulty progression**: YES - events scale harder over time. Later events more severe.

---

## Event Difficulty Scaling

Events become more challenging as days progress:

```
Tier 1 (Days 5-20):    Light threats
Tier 2 (Days 25-40):   Medium threats  
Tier 3 (Days 45-60):   Heavy threats
Tier 4 (Days 65+):     Extreme threats
```

**Scaling Examples:**

| Event | Days 5-20 | Days 25-40 | Days 45-60 | Days 65+ |
|-------|-----------|------------|------------|----------|
| **Lawnmower** | 1-3 tiles | 2-4 tiles | 3-5 tiles | Entire row |
| **Drought** | -2 water | -3 water | -4 water | -5 water |
| **Pests** | 1-2 roots, 30 dmg | 2-3 roots, 35 dmg | 3-4 roots, 40 dmg | 4-5 roots, 50 dmg |
| **Wind** | 30% disconnect | 40% disconnect | 50% disconnect | 60% disconnect |

**Good events scale too:**
- Rain: +5 water → +6 water → +7 water → +8 water
- Fertilizer: +5 minerals → +6 minerals → +7 minerals → +8 minerals

---

## Appendix: Example Game Session

### First 5 Days (5 Minutes)

```
Day 0 (Start):
  - Player gets Common Sprout seed
  - Seed buried at grid position (25, 30) underground
  - Starting resources: 20 water, 15 minerals, 10 energy
  - HUD shows: "Day 0 - Next event: Light Rain (Day 5)"

Day 1:
  - Player taps tile left of seed → grows ROOT tile (cost: 5 minerals)
  - Player taps tile above seed → grows ROOT tile
  - Resources: 20 water, 5 minerals, 10 energy
  - No water sources adjacent yet, so no water collection

Day 2:
  - Player grows 2 more roots reaching toward right side
  - One root becomes adjacent to water source!
  - End of day: +1 water collected
  - Resources: 21 water, 0 minerals, 10 energy

Day 3:
  - Player can't grow (no minerals)
  - Must wait for roots to collect more minerals from deposits
  - Player grows ROOT upward toward ground level
  - Resources: 22 water, 1 minerals (from deposit), 10 energy

Day 4:
  - Player grows ROOT to ground level
  - Player grows first STEM tile (cost: 3 minerals + 5 energy)
  - Resources: 23 water, 0 minerals, 5 energy

Day 5 (EVENT - Light Rain):
  - Event warning: "Light Rain approaching in 5 seconds!"
  - Rain falls, all soil tiles become wet
  - All roots collect +5 bonus water
  - Resources: 50+ water, 2 minerals, 5 energy
  - Player can now grow more!
```

### Decision Points

1. **Growth Direction**: Roots (underground) vs Stem (above ground) vs Leaves (sky)
2. **Resource Priority**: Collect water (survival) vs minerals (growth) vs energy (leaves)
3. **Risk Management**: Grow tall (score) vs grow wide (survive lawnmower)
4. **Event Prep**: Save resources for post-event recovery vs spend now

---

## Appendix: Tile Adjacency Rules

### Growth Validity

```
Can grow from SEED:
  ┌───────┐
  │   ?   │  Can grow root in any adjacent tile
  │ ? ● ? │  (underground only)
  │   ?   │
  └───────┘

Can grow from ROOT:
  ┌───────┐
  │   ?   │  Can grow root (underground)
  │ ? ═ ? │  Can grow stem (if at ground level)
  │   ?   │  
  └───────┘

Can grow from STEM:
  ┌───────┐
  │   L   │  Can grow leaf (sky layer)
  │ L ┃ L │  Can grow stem (up/down/sides)
  │   L   │  Can grow flower (at top)
  └───────┘

Can grow from LEAF:
  ┌───────┐
  │   ?   │  Can grow leaf (sides)
  │ ? ╱╲ ?│  Can grow flower (if conditions met)
  │   ?   │  
  └───────┘
```

---

## Appendix: Resource Flow Diagram

```
Underground:
┌─────────────────────────────┐
│  Water Source   Mineral Dep │
│      ∼∼∼           ◊◊       │
│       ↓             ↓        │
│  [Root] ←─────── [Root]     │
│       ↓                      │
│    [Root] ←─── [Root]        │
│       ↓                      │
└───────┼─────────────────────┘
        │
Ground: │
┌───────┼─────────────────────┐
│     [Stem] ← [Stem]        │
│        ↓                    │
│      [Stem]                 │
└───────┼─────────────────────┘
        │
Sky:    │
┌───────┼─────────────────────┐
│     [Leaf] ← [Leaf]         │
│        ↓ ↑                  │
│      [Leaf]                 │
│        ↑                    │
│     [Flower]                │
└─────────────────────────────┘

Flow:
  Water:  ∼∼ → Root → Root → Stem → Leaf (consumed)
  Minerals: ◊ → Root → Stem → Leaf (for growth)
  Energy:  ☀ → Leaf → Stem → Root (for growth)
```

---

## Future Expansion Ideas

- **Seed Collection**: Unlock new seed types through achievements
- **Achievements**: "Survive 100 days", "Grow 500 tiles", "Reach max height"
- **Daily Challenges**: Specific seed types, modified event schedules
- **Visual Themes**: Different garden skins (desert, forest, swamp)
- **Power-ups**: Temporary boosts (faster growth, disaster resistance)
- **Custom Seeds**: Create your own seed type with custom stats
