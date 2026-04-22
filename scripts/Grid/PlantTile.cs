using Godot;
using System;

namespace PlantGrower
{
    public partial class PlantTile : Node2D
    {
        public TileType Type { get; set; } = TileType.None;
        public Vector2I GridPosition { get; set; }
        
        public int Health { get; set; }
        public int MaxHealth { get; set; }
        
        public int WaterStored { get; set; }
        public int MineralsStored { get; set; }
        public int EnergyStored { get; set; }
        
        public int WaterCapacity { get; set; }
        public int MineralCapacity { get; set; }
        public int EnergyCapacity { get; set; }
        
        public bool IsConnectedToSeed { get; set; }
        public bool IsWet { get; set; }
        
        private Sprite2D _sprite;
        private AnimationPlayer _animationPlayer;
        
        private Texture2D _seedTexture;
        private Texture2D _rootTexture;
        private Texture2D _stemTexture;
        private Texture2D _leafTexture;
        private Texture2D _flowerTexture;

        public override void _Ready()
        {
            _sprite = GetNode<Sprite2D>("Sprite2D");
            _animationPlayer = GetNode<AnimationPlayer>("AnimationPlayer");
            
            LoadTextures();
        }

        private void LoadTextures()
        {
            _seedTexture = GD.Load<Texture2D>("res://assets/sprites/tiles/seed.svg");
            _rootTexture = GD.Load<Texture2D>("res://assets/sprites/tiles/root.svg");
            _stemTexture = GD.Load<Texture2D>("res://assets/sprites/tiles/stem.svg");
            _leafTexture = GD.Load<Texture2D>("res://assets/sprites/tiles/leaf.svg");
            _flowerTexture = GD.Load<Texture2D>("res://assets/sprites/tiles/flower.svg");
        }

        public void Initialize(TileType type, Vector2I gridPos)
        {
            Type = type;
            GridPosition = gridPos;
            
            SetHealthForType(type);
            SetCapacityForType(type);
            SetSpriteForType(type);
            
            Position = new Vector2(
                gridPos.X * GameConstants.TileSize,
                gridPos.Y * GameConstants.TileSize
            );
        }

        private void SetSpriteForType(TileType type)
        {
            if (_sprite == null) return;
            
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

        private void SetHealthForType(TileType type)
        {
            MaxHealth = type switch
            {
                TileType.Seed => GameConstants.SeedHealth,
                TileType.Root => GameConstants.RootHealth,
                TileType.Stem => GameConstants.StemHealth,
                TileType.Leaf => GameConstants.LeafHealth,
                TileType.Flower => GameConstants.FlowerHealth,
                _ => 0
            };
            Health = MaxHealth;
        }

        private void SetCapacityForType(TileType type)
        {
            switch (type)
            {
                case TileType.Seed:
                    WaterCapacity = 20;
                    MineralCapacity = 15;
                    EnergyCapacity = 10;
                    break;
                case TileType.Root:
                    WaterCapacity = GameConstants.RootWaterCapacity;
                    MineralCapacity = GameConstants.RootMineralCapacity;
                    EnergyCapacity = 5;
                    break;
                case TileType.Stem:
                    WaterCapacity = GameConstants.StemWaterCapacity;
                    MineralCapacity = 10;
                    EnergyCapacity = GameConstants.StemEnergyCapacity;
                    break;
                case TileType.Leaf:
                    WaterCapacity = GameConstants.LeafWaterCapacity;
                    MineralCapacity = 5;
                    EnergyCapacity = GameConstants.LeafEnergyCapacity;
                    break;
                case TileType.Flower:
                    WaterCapacity = 5;
                    MineralCapacity = 5;
                    EnergyCapacity = 15;
                    break;
            }
        }

        public void TakeDamage(int amount)
        {
            Health = Math.Max(0, Health - amount);
            
            if (Health <= 0)
            {
                Die();
            }
        }

        public void Heal(int amount)
        {
            Health = Math.Min(MaxHealth, Health + amount);
        }

        public void Die()
        {
            PlayAnimation("death");
        }

        public void PlayAnimation(string animationName)
        {
            if (_animationPlayer != null && _animationPlayer.HasAnimation(animationName))
            {
                _animationPlayer.Play(animationName);
            }
        }

        public bool CanStoreWater(int amount) => WaterStored + amount <= WaterCapacity;
        public bool CanStoreMinerals(int amount) => MineralsStored + amount <= MineralCapacity;
        public bool CanStoreEnergy(int amount) => EnergyStored + amount <= EnergyCapacity;

        public void AddWater(int amount)
        {
            WaterStored = Math.Min(WaterCapacity, WaterStored + amount);
        }

        public void AddMinerals(int amount)
        {
            MineralsStored = Math.Min(MineralCapacity, MineralsStored + amount);
        }

        public void AddEnergy(int amount)
        {
            EnergyStored = Math.Min(EnergyCapacity, EnergyStored + amount);
        }
    }
}
