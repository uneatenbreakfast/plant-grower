# Plant Grower - Sprite Reference

## Created Sprites (32x32 SVG)

### Plant Tiles

#### Seed (seed.svg)
- Brown circular seed
- Light brown highlight
- Dark brown shadow
- **Use**: Starting tile, placed underground

#### Root (root.svg)
- Brown vertical root with branches
- Left and right branching
- Circular connection points
- **Use**: Underground, collects water/minerals

#### Stem (stem.svg)
- Green vertical stem
- Light green highlights at top/bottom
- **Use**: Above ground, transports resources

#### Leaf (leaf.svg)
- Bright green elliptical leaf
- Central vein
- Side veins branching
- **Use**: Sky layer, generates energy

#### Flower (flower.svg)
- Golden center
- Pink petals (4)
- Orange inner circle
- **Use**: Sky layer, score bonus

### Environment

#### Water Source (water_source.svg)
- Blue wavy water
- Light blue wave lines
- White bubbles
- **Use**: Underground pools, water collection

#### Mineral Deposit (mineral_deposit.svg)
- Purple crystal formations
- Various heights
- Pink/white crystal highlights
- **Use**: Underground deposits, mineral collection

#### Ground (ground.svg)
- Sky blue top half
- Brown bottom half
- Green grass line
- Small grass blades
- **Use**: Ground level tile (row 16)

#### Sky (sky.svg)
- Light blue background
- Yellow sun (top-right)
- White clouds
- **Use**: Sky layer background

#### Underground (underground.png)
- Dark brown soil
- Darker brown rocks
- **Use**: Underground background tiles

## Usage in Code

```csharp
// Loading sprites
var seedTexture = GD.Load<Texture2D>("res://assets/sprites/tiles/seed.svg");
var rootTexture = GD.Load<Texture2D>("res://assets/sprites/tiles/root.svg");

// Setting sprite based on tile type
private void SetSpriteForType(TileType type)
{
    _sprite.Texture = type switch
    {
        TileType.Seed => _seedTexture,
        TileType.Root => _rootTexture,
        TileType.Stem => _stemTexture,
        TileType.Leaf => _leafTexture,
        TileType.Flower => _flowerTexture,
        _ => null
    };
}
```

## Visual Style

- **Resolution**: 32x32 pixels
- **Style**: Simple pixel art
- **Colors**: Earthy greens/browns, bright blues, warm yellows
- **Format**: SVG (scalable, small file size)

## Next Steps

1. Add animation frames for growth
2. Create wet/dry variants
3. Add health state overlays (cracked, wilted)
4. Create particle effects (rain, growth sparkles)

## File Locations

```
assets/sprites/tiles/
├── seed.svg
├── root.svg
├── stem.svg
├── leaf.svg
├── flower.svg
├── water_source.svg
├── mineral_deposit.svg
├── ground.svg
├── sky.svg
└── underground.png
```
