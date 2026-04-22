using Godot;
using System;
using System.Collections.Generic;

namespace PlantGrower
{
    public partial class ResourceManager : Node
    {
        private int _totalWater = 0;
        private int _totalMinerals = 0;
        private int _totalEnergy = 0;

        private GridManager _gridManager;

        public event Action<int, int, int> ResourcesChanged;

        public override void _Ready()
        {
            _gridManager = GetNode<GridManager>("/root/Main/GridManager");
        }

        public void InitializeStartingResources(int water, int minerals, int energy)
        {
            _totalWater = water;
            _totalMinerals = minerals;
            _totalEnergy = energy;
            ResourcesChanged?.Invoke(_totalWater, _totalMinerals, _totalEnergy);
        }

        public void CollectResources()
        {
            var plantTiles = _gridManager.GetAllPlantTiles();
            var connectedTiles = GetConnectedTilesFromSeed(plantTiles);

            foreach (var tile in connectedTiles)
            {
                if (tile.Type == TileType.Root)
                {
                    CollectFromRoot(tile);
                }
                else if (tile.Type == TileType.Leaf)
                {
                    CollectFromLeaf(tile);
                }
            }

            UpdateTotalResources(connectedTiles);
        }

        private void CollectFromRoot(PlantTile root)
        {
            if (_gridManager.IsAdjacentToWaterSource(root.GridPosition))
            {
                root.AddWater(GameConstants.WaterCollectedPerDay);
            }

            if (_gridManager.IsAdjacentToMineralDeposit(root.GridPosition))
            {
                root.AddMinerals(GameConstants.MineralCollectedPerDay);
            }
        }

        private void CollectFromLeaf(PlantTile leaf)
        {
            if (leaf.IsConnectedToSeed && leaf.GridPosition.Y < GameConstants.GroundLevel)
            {
                leaf.AddEnergy(GameConstants.EnergyGeneratedPerDay);
            }
        }

        private void UpdateTotalResources(List<PlantTile> connectedTiles)
        {
            _totalWater = 0;
            _totalMinerals = 0;
            _totalEnergy = 0;

            foreach (var tile in connectedTiles)
            {
                _totalWater += tile.WaterStored;
                _totalMinerals += tile.MineralsStored;
                _totalEnergy += tile.EnergyStored;
            }

            ResourcesChanged?.Invoke(_totalWater, _totalMinerals, _totalEnergy);
        }

        private List<PlantTile> GetConnectedTilesFromSeed(List<PlantTile> allTiles)
        {
            PlantTile seed = null;
            foreach (var tile in allTiles)
            {
                if (tile.Type == TileType.Seed)
                {
                    seed = tile;
                    break;
                }
            }

            if (seed == null) return new List<PlantTile>();

            seed.IsConnectedToSeed = true;
            return _gridManager.GetConnectedTiles(seed.GridPosition);
        }

        public bool CanAffordRoot()
        {
            return _totalMinerals >= GameConstants.RootMineralCost;
        }

        public bool CanAffordStem()
        {
            return _totalMinerals >= GameConstants.StemMineralCost &&
                   _totalEnergy >= GameConstants.StemEnergyCost;
        }

        public bool CanAffordLeaf()
        {
            return _totalWater >= GameConstants.LeafWaterCost &&
                   _totalMinerals >= GameConstants.LeafMineralCost;
        }

        public void ConsumeRootCost()
        {
            ConsumeResources(0, GameConstants.RootMineralCost, 0);
        }

        public void ConsumeStemCost()
        {
            ConsumeResources(0, GameConstants.StemMineralCost, GameConstants.StemEnergyCost);
        }

        public void ConsumeLeafCost()
        {
            ConsumeResources(GameConstants.LeafWaterCost, GameConstants.LeafMineralCost, 0);
        }

        private void ConsumeResources(int water, int minerals, int energy)
        {
            var connectedTiles = GetConnectedTilesFromSeed(_gridManager.GetAllPlantTiles());
            
            int waterNeeded = water;
            int mineralsNeeded = minerals;
            int energyNeeded = energy;

            foreach (var tile in connectedTiles)
            {
                if (waterNeeded > 0 && tile.WaterStored > 0)
                {
                    int take = Math.Min(waterNeeded, tile.WaterStored);
                    tile.WaterStored -= take;
                    waterNeeded -= take;
                }

                if (mineralsNeeded > 0 && tile.MineralsStored > 0)
                {
                    int take = Math.Min(mineralsNeeded, tile.MineralsStored);
                    tile.MineralsStored -= take;
                    mineralsNeeded -= take;
                }

                if (energyNeeded > 0 && tile.EnergyStored > 0)
                {
                    int take = Math.Min(energyNeeded, tile.EnergyStored);
                    tile.EnergyStored -= take;
                    energyNeeded -= take;
                }
            }

            UpdateTotalResources(connectedTiles);
        }

        public int GetTotalWater() => _totalWater;
        public int GetTotalMinerals() => _totalMinerals;
        public int GetTotalEnergy() => _totalEnergy;
    }
}
