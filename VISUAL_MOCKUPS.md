# Plant Grower - Visual Mockups

## Game Screen Layout

### Initial State (Day 0)

```
┌──────────────────────────────────────────────┐
│ 📅 Day: 0        Next Event: Light Rain (5) │
│                                              │
│  💧 Water: 20  ⛏ Minerals: 15  ⚡ Energy: 10│
│  🌸 Score: 0                        [⏸]    │
└──────────────────────────────────────────────┘

   ┌─────────────────────────────────────────┐
   │  ☀️ ☁️       ☁️         ☁️  (Sky)      │
   │                                         │
   │         [Empty - Grow leaves here]      │
   │                                         │
   ├─────────────────────────────────────────┤
   │  🌿🌿🌿🌿🌿🌿🌿🌿🌿🌿🌿 (Ground Level) │
   │         [Stem tiles grow here]          │
   ├─────────────────────────────────────────┤
   │  ██████████████████████████ (Soil)      │
   │            🌱 (Seed - Starting Point)    │
   │           [Roots grow down]             │
   │                                         │
   │      💧 (Water)     💎 (Minerals)       │
   │                                         │
   └─────────────────────────────────────────┘

   Camera: Pan with drag, Zoom with pinch
```

### After Growing Roots (Day 1)

```
┌──────────────────────────────────────────────┐
│ 📅 Day: 1        Next Event: Light Rain (4) │
│                                              │
│  💧 Water: 20  ⛏ Minerals: 10  ⚡ Energy: 10│
│  🌸 Score: 50                       [⏸]    │
└──────────────────────────────────────────────┘

   ┌─────────────────────────────────────────┐
   │  ☀️ ☁️       ☁️         ☁️             │
   │                                         │
   │                                         │
   │                                         │
   ├─────────────────────────────────────────┤
   │  🌿🌿🌿🌿🌿🌿🌿🌿🌿🌿🌿                 │
   │                                         │
   ├─────────────────────────────────────────┤
   │  ██████████████████████████             │
   │            🌱 (Seed)                    │
   │            │                            │
   │            🌿 (Root)  ← Just grew!      │
   │           💧  (Adjacent water source)   │
   │                                         │
   │      💧          💎                      │
   │                                         │
   └─────────────────────────────────────────┘
   
   [💡 Hint: Roots collect water and minerals!]
```

### After Reaching Stem (Day 4)

```
┌──────────────────────────────────────────────┐
│ 📅 Day: 4        Next Event: Light Rain (1) │
│                                              │
│  💧 Water: 25  ⛏ Minerals: 5  ⚡ Energy: 5  │
│  🌸 Score: 150                      [⏸]    │
└──────────────────────────────────────────────┘

   ┌─────────────────────────────────────────┐
   │  ☀️ ☁️       ☁️         ☁️             │
   │                                         │
   │            🌲 (Stem - Just grew!)       │
   │                                         │
   ├─────────────────────────────────────────┤
   │  🌿🌿🌿🌿🌿🌿🌿🌿🌿🌿🌿                 │
   │            🌲 (Stem reaching up)        │
   ├─────────────────────────────────────────┤
   │  ██████████████████████████             │
   │            🌱                            │
   │            │                            │
   │            🌿 ── 🌿 (Root network)      │
   │           💧                              │
   │                                         │
   │      💧          💎                      │
   │                                         │
   └─────────────────────────────────────────┘
```

### Event Day - Light Rain (Day 5)

```
┌──────────────────────────────────────────────┐
│ ⚠️ LIGHT RAIN in 5 seconds!                 │
│                                              │
│  💧 Water: 30  ⛏ Minerals: 8  ⚡ Energy: 10 │
│  🌸 Score: 200                      [⏸]    │
└──────────────────────────────────────────────┘

   ┌─────────────────────────────────────────┐
   │  ☀️ ☁️       ☁️         ☁️             │
   │        🌧️ 🌧️ 🌧️ 🌧️ 🌧️              │
   │        🌧️ 🌧️ 🌧️ 🌧️ 🌧️ (Rain!)      │
   │            🌲                            │
   ├─────────────────────────────────────────┤
   │  🌿🌿🌿🌿🌿🌿🌿🌿🌿🌿🌿                 │
   │            🌲                            │
   ├─────────────────────────────────────────┤
   │  ██████████████████████████             │
   │         (All tiles wet!)                 │
   │            🌱                            │
   │            │                            │
   │            🌿 ── 🌿                      │
   │           💧 ← +5 Water!                 │
   │                                         │
   └─────────────────────────────────────────┘
   
   [💡 +5 Water collected from rain!]
```

### After Growing Leaves (Day 8)

```
┌──────────────────────────────────────────────┐
│ 📅 Day: 8        Next Event: Lawnmower (2)  │
│                                              │
│  💧 Water: 20  ⛏ Minerals: 5  ⚡ Energy: 15 │
│  🌸 Score: 400                      [⏸]    │
└──────────────────────────────────────────────┘

   ┌─────────────────────────────────────────┐
   │  ☀️ ☁️       ☁️         ☁️             │
   │            🍃 (Leaf - Generates energy) │
   │            │                            │
   │            🌲                            │
   ├─────────────────────────────────────────┤
   │  🌿🌿🌿🌿🌿🌿🌿🌿🌿🌿🌿                 │
   │            🌲                            │
   ├─────────────────────────────────────────┤
   │  ██████████████████████████             │
   │            🌱                            │
   │            │                            │
   │            🌿 ── 🌿 ── 🌿               │
   │           💧      💎                     │
   │                                         │
   │      💧          💎                      │
   │                                         │
   └─────────────────────────────────────────┘
   
   Energy flows: 🍃 → 🌲 → 🌿 → 🌱
```

### Lawnmower Event (Day 10)

```
┌──────────────────────────────────────────────┐
│ ⚠️ LAWNMOWER in 5 seconds!                  │
│                                              │
│  💧 Water: 30  ⛏ Minerals: 10  ⚡ Energy: 20│
│  🌸 Score: 500                      [⏸]    │
└──────────────────────────────────────────────┘

   ┌─────────────────────────────────────────┐
   │  ☀️ ☁️       ☁️         ☁️             │
   │   [MOWER]━━━━━━━━━━━━━━━━━━━━━━━━→     │
   │            🍃 ❌ (Will be destroyed!)   │
   │            │                            │
   │            🌲                            │
   ├─────────────────────────────────────────┤
   │  🌿🌿🌿🌿🌿🌿🌿🌿🌿🌿🌿                 │
   │            🌲                            │
   ├─────────────────────────────────────────┤
   │  ██████████████████████████             │
   │            🌱                            │
   │            │                            │
   │            🌿 ── 🌿 ── 🌿               │
   │           💧      💎                     │
   │                                         │
   └─────────────────────────────────────────┘
   
   [⚠️ 1-3 random above-ground tiles destroyed!]
```

## Tile Type Visual Guide

```
┌─────────────────────────────────────┐
│         TILE REFERENCE              │
├─────────────────────────────────────┤
│                                     │
│  🌱 SEED                            │
│  - Starting point                   │
│  - Underground                      │
│  - HP: 100                          │
│  - Game over if destroyed           │
│                                     │
│  🌿 ROOT                            │
│  - Collects water 💧 & minerals ⛏️ │
│  - Underground only                 │
│  - HP: 50                           │
│  - Cost: 5 minerals                 │
│                                     │
│  🌲 STEM                            │
│  - Transports resources             │
│  - Above ground                     │
│  - HP: 30                           │
│  - Cost: 3 minerals + 5 energy      │
│                                     │
│  🍃 LEAF                            │
│  - Generates energy ⚡              │
│  - Sky layer only                   │
│  - HP: 20                           │
│  - Cost: 10 water + 5 minerals      │
│                                     │
│  🌸 FLOWER                          │
│  - Bonus score (+100 points)        │
│  - Sky layer only                   │
│  - HP: 15                           │
│  - Cost: 10 water + 5 minerals      │
│                                     │
└─────────────────────────────────────┘
```

## Resource Flow Diagram

```
        [SKY LAYER]
            ⬇️
     🍃 Leaf (generates ⚡)
            ⬇️
        🌲 Stem
            ⬇️
     [GROUND LEVEL]
            ⬇️
        🌲 Stem
            ⬇️
     [UNDERGROUND]
            ⬇️
        🌿 Root (collects 💧 & ⛏️)
            ⬇️
         🌱 Seed

Resource Flow:
  Water: 💧 → 🌿 → 🌲 → 🍃 (consumed)
  Minerals: ⛏️ → 🌿 → 🌲 (for growth)
  Energy: ☀️ → 🍃 → 🌲 → 🌿 (for growth)
```

## Event Timeline

```
Day  5: 🌧️  Light Rain        (+5 water to roots)
Day 10: 🚜 Lawnmower          (destroys 1-3 above-ground tiles)
Day 15: 🌧️🌧️ Heavy Rain      (+water, flood risk)
Day 20: ☀️☀️ Drought          (-2 water, leaf damage)
Day 25: 🐝 Bee Swarm          (2x flower score)
Day 30: 💨 Wind Storm         (30% disconnect leaves)
Day 35: 💩 Fertilizer Drop    (+5 minerals)
Day 40: 🐛 Pest Invasion      (root damage)
Day 45: ✨ Perfect Weather   (heal 10 HP)
Day 50: 🚜🚜 Mega Lawnmower  (destroys entire top row)
```

---

**Note**: These are ASCII mockups. Actual game uses 32x32 SVG sprites.
