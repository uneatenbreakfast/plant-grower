using Godot;
using System;
using System.Collections.Generic;

namespace PlantGrower
{
    public partial class GameManager : Node
    {
        private GridManager _gridManager;
        private ResourceManager _resourceManager;
        private DayTimer _dayTimer;
        private ScoreManager _scoreManager;
        private HintManager _hintManager;
        private CameraController _camera;
        private HUD _hud;
        private PlantTile _selectedTile;
        private PlantTile _seedTile;

        private PackedScene _plantTileScene;

        public event Action GameOver;

        public override void _Ready()
        {
            GD.Print("=== GameManager._Ready() START ===");
            
            _gridManager = GetNode<GridManager>("../GridManager");
            GD.Print($"GridManager: {_gridManager != null}");
            
            _resourceManager = GetNode<ResourceManager>("../ResourceManager");
            GD.Print($"ResourceManager: {_resourceManager != null}");
            
            _dayTimer = GetNode<DayTimer>("../DayTimer");
            GD.Print($"DayTimer: {_dayTimer != null}");
            
            _scoreManager = GetNode<ScoreManager>("../ScoreManager");
            GD.Print($"ScoreManager: {_scoreManager != null}");
            
            _hintManager = GetNode<HintManager>("../HintManager");
            GD.Print($"HintManager: {_hintManager != null}");
            
            _camera = GetNode<CameraController>("../Camera2D");
            GD.Print($"Camera: {_camera != null}");
            
            _hud = GetNode<HUD>("../UI/HUD");
            GD.Print($"HUD: {_hud != null}");

            _plantTileScene = GD.Load<PackedScene>("res://Prefabs/PlantTile.tscn");
            GD.Print($"PlantTileScene loaded: {_plantTileScene != null}");

            InitializeGame();
            ConnectSignals();
            
            GD.Print("=== GameManager._Ready() COMPLETE ===");
        }

        private void InitializeGame()
        {
            GD.Print("=== InitializeGame() START ===");
            
            Vector2I seedPosition = new Vector2I(
                GameConstants.GridWidth / 2,
                GameConstants.GroundLevel + 2
            );
            GD.Print($"Seed position: {seedPosition}");

            PlantTile seed = CreatePlantTile(TileType.Seed, seedPosition);
            GD.Print($"Seed created: {seed != null}");
            
            if (seed != null)
            {
                _gridManager.PlaceTile(seed, seedPosition);
                _seedTile = seed;
                GD.Print($"Seed placed at {seedPosition}");
            }
            else
            {
                GD.PrintErr("FAILED TO CREATE SEED!");
            }

            _resourceManager.InitializeStartingResources(20, 15, 10);
            GD.Print("Resources initialized");

            GenerateResourceSources();
            GD.Print("Resource sources generated");

            _camera.CenterOnGridPosition(seedPosition);
            GD.Print("Camera centered");
            
            GD.Print("=== InitializeGame() COMPLETE ===");
        }

        private void GenerateResourceSources()
        {
            var random = new RandomNumberGenerator();
            random.Randomize();

            int numWaterSources = random.RandiRange(3, 5);
            for (int i = 0; i < numWaterSources; i++)
            {
                Vector2I pos = new Vector2I(
                    random.RandiRange(0, GameConstants.GridWidth - 1),
                    random.RandiRange(GameConstants.GroundLevel + 5, GameConstants.GridHeight - 1)
                );
                _gridManager.AddWaterSource(pos);
            }

            int numMineralDeposits = random.RandiRange(5, 8);
            for (int i = 0; i < numMineralDeposits; i++)
            {
                Vector2I pos = new Vector2I(
                    random.RandiRange(0, GameConstants.GridWidth - 1),
                    random.RandiRange(GameConstants.GroundLevel + 5, GameConstants.GridHeight - 1)
                );
                _gridManager.AddMineralDeposit(pos);
            }
        }

        private void ConnectSignals()
        {
            _dayTimer.DayChanged += OnDayChanged;
            _dayTimer.EventWarning += OnEventWarning;
            _dayTimer.EventTriggered += OnEventTriggered;
            _resourceManager.ResourcesChanged += OnResourcesChanged;
            GameOver += OnGameOver;
        }

        public override void _Input(InputEvent @event)
        {
            if (@event is InputEventScreenTouch touch && touch.Pressed)
            {
                HandleTileClick(touch.Position);
            }
        }

        private void HandleTileClick(Vector2 screenPosition)
        {
            Vector2 worldPosition = _camera.GetScreenToWorldPosition(screenPosition);
            Vector2I gridPosition = new Vector2I(
                (int)(worldPosition.X / GameConstants.TileSize),
                (int)(worldPosition.Y / GameConstants.TileSize)
            );

            var clickedTile = _gridManager.GetTileAt(gridPosition);

            if (clickedTile != null)
            {
                _selectedTile = clickedTile;
                return;
            }

            if (_selectedTile != null)
            {
                TryGrowTile(_selectedTile.GridPosition, gridPosition);
            }
        }

        private void TryGrowTile(Vector2I fromPos, Vector2I toPos)
        {
            if (!_gridManager.CanGrowTile(fromPos, toPos))
                return;

            TileType tileType = _gridManager.DetermineTileType(fromPos, toPos);
            if (tileType == TileType.None)
                return;

            if (!CanAffordTileType(tileType))
                return;

            ConsumeTileCost(tileType);

            PlantTile newTile = CreatePlantTile(tileType, toPos);
            _gridManager.PlaceTile(newTile, toPos);

            newTile.PlayAnimation("grow");
            
            _hintManager.OnTileGrown(tileType);
        }

        private bool CanAffordTileType(TileType type)
        {
            return type switch
            {
                TileType.Root => _resourceManager.CanAffordRoot(),
                TileType.Stem => _resourceManager.CanAffordStem(),
                TileType.Leaf => _resourceManager.CanAffordLeaf(),
                TileType.Flower => _resourceManager.CanAffordLeaf(),
                _ => false
            };
        }

        private void ConsumeTileCost(TileType type)
        {
            switch (type)
            {
                case TileType.Root:
                    _resourceManager.ConsumeRootCost();
                    break;
                case TileType.Stem:
                    _resourceManager.ConsumeStemCost();
                    break;
                case TileType.Leaf:
                case TileType.Flower:
                    _resourceManager.ConsumeLeafCost();
                    break;
            }
        }

        private PlantTile CreatePlantTile(TileType type, Vector2I gridPos)
        {
            GD.Print($"CreatePlantTile called: type={type}, pos={gridPos}");
            
            if (_plantTileScene == null)
            {
                GD.PrintErr("PlantTileScene is NULL!");
                return null;
            }
            
            var tile = _plantTileScene.Instantiate<PlantTile>();
            if (tile == null)
            {
                GD.PrintErr("Failed to instantiate PlantTile!");
                return null;
            }
            
            tile.Initialize(type, gridPos);
            GD.Print($"PlantTile created successfully: {type}");
            
            return tile;
        }

        private void OnDayChanged(int day)
        {
            _resourceManager.CollectResources();
            
            CheckGameOver();
        }

        private void OnEventWarning(int day)
        {
            EventType eventType = _dayTimer.GetEventTypeForDay(day);
            GD.Print($"Event warning: {eventType} on day {day}");
            _hintManager.OnEventWarning(eventType);
        }

        private void OnEventTriggered(int day)
        {
            EventType eventType = _dayTimer.GetEventTypeForDay(day);
            ExecuteEvent(eventType, day);
        }

        private void ExecuteEvent(EventType eventType, int day)
        {
            switch (eventType)
            {
                case EventType.LightRain:
                    ExecuteRainEvent(false);
                    break;
                case EventType.HeavyRain:
                    ExecuteRainEvent(true);
                    break;
                case EventType.Lawnmower:
                    ExecuteLawnmowerEvent(day);
                    break;
                case EventType.Drought:
                    ExecuteDroughtEvent(day);
                    break;
            }
        }

        private void ExecuteRainEvent(bool isHeavy)
        {
            var tiles = _gridManager.GetAllPlantTiles();
            foreach (var tile in tiles)
            {
                tile.IsWet = true;
                if (tile.Type == TileType.Root)
                {
                    tile.AddWater(isHeavy ? 6 : 5);
                }
            }
            _resourceManager.CollectResources();
        }

        private void ExecuteLawnmowerEvent(int day)
        {
            var tiles = _gridManager.GetAllPlantTiles();
            var aboveGroundTiles = new List<PlantTile>();
            
            foreach (var tile in tiles)
            {
                if (tile.GridPosition.Y <= GameConstants.GroundLevel && tile.Type != TileType.Seed)
                {
                    aboveGroundTiles.Add(tile);
                }
            }

            int tilesToDestroy = Math.Min(3, aboveGroundTiles.Count);
            var random = new RandomNumberGenerator();
            random.Randomize();

            for (int i = 0; i < tilesToDestroy; i++)
            {
                if (aboveGroundTiles.Count == 0) break;
                int index = random.RandiRange(0, aboveGroundTiles.Count - 1);
                var tile = aboveGroundTiles[index];
                aboveGroundTiles.RemoveAt(index);
                _gridManager.RemoveTile(tile);
            }
        }

        private void ExecuteDroughtEvent(int day)
        {
            var tiles = _gridManager.GetAllPlantTiles();
            foreach (var tile in tiles)
            {
                tile.WaterStored = Math.Max(0, tile.WaterStored - 2);
                if (tile.Type == TileType.Leaf && tile.WaterStored < 5)
                {
                    tile.TakeDamage(10);
                }
            }
            _resourceManager.CollectResources();
        }

        private void OnResourcesChanged(int water, int minerals, int energy)
        {
            GD.Print($"Resources: Water={water}, Minerals={minerals}, Energy={energy}");
            _hintManager.OnResourceCollected(water, minerals, energy);
        }

        private void CheckGameOver()
        {
            if (_seedTile == null || _seedTile.Health <= 0)
            {
                TriggerGameOver();
                return;
            }

            var allTiles = _gridManager.GetAllPlantTiles();
            if (allTiles.Count == 0)
            {
                TriggerGameOver();
                return;
            }

            if (_seedTile.Health <= 30)
            {
                _hintManager.OnGameOverImminent();
            }
        }

        private void TriggerGameOver()
        {
            _dayTimer.Pause();
            _scoreManager.CalculateScore();
            
            int finalScore = _scoreManager.TotalScore;
            int days = _scoreManager.DaysSurvived;
            int tiles = _scoreManager.TilesGrown;
            int height = _scoreManager.MaxHeight;
            int depth = _scoreManager.MaxDepth;

            _hud.ShowGameOver(finalScore, days, tiles, height, depth, "Common Sprout");
            
            GameOver?.Invoke();
        }

        private void OnGameOver()
        {
            GD.Print($"Game Over! Final Score: {_scoreManager.TotalScore}");
        }
    }
}
