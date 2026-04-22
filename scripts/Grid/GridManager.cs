using Godot;
using System.Collections.Generic;

namespace PlantGrower
{
    public partial class GridManager : Node
    {
        private PlantTile[,] _grid;
        private TileMapLayer _tileMap;
        private List<PlantTile> _plantTiles = new List<PlantTile>();
        private List<Vector2I> _waterSources = new List<Vector2I>();
        private List<Vector2I> _mineralDeposits = new List<Vector2I>();

        public override void _Ready()
        {
            InitializeGrid();
        }

        private void InitializeGrid()
        {
            _grid = new PlantTile[GameConstants.GridWidth, GameConstants.GridHeight];
        }

        public bool IsValidPosition(Vector2I pos)
        {
            return pos.X >= 0 && pos.X < GameConstants.GridWidth &&
                   pos.Y >= 0 && pos.Y < GameConstants.GridHeight;
        }

        public bool IsEmpty(Vector2I pos)
        {
            if (!IsValidPosition(pos)) return false;
            return _grid[pos.X, pos.Y] == null;
        }

        public PlantTile GetTileAt(Vector2I pos)
        {
            if (!IsValidPosition(pos)) return null;
            return _grid[pos.X, pos.Y];
        }

        public bool CanGrowTile(Vector2I fromPos, Vector2I toPos)
        {
            if (!IsEmpty(toPos)) return false;
            
            var fromTile = GetTileAt(fromPos);
            if (fromTile == null) return false;

            if (!IsAdjacent(fromPos, toPos)) return false;

            return true;
        }

        public TileType DetermineTileType(Vector2I fromPos, Vector2I toPos)
        {
            var fromTile = GetTileAt(fromPos);
            if (fromTile == null) return TileType.None;

            bool fromIsUnderground = fromPos.Y > GameConstants.GroundLevel;
            bool toIsUnderground = toPos.Y > GameConstants.GroundLevel;
            bool toIsAtGround = toPos.Y == GameConstants.GroundLevel;

            if (fromTile.Type == TileType.Seed)
            {
                if (toIsUnderground)
                    return TileType.Root;
                else if (toIsAtGround)
                    return TileType.Stem;
            }

            if (fromTile.Type == TileType.Root)
            {
                if (toIsUnderground)
                    return TileType.Root;
                else if (toIsAtGround && IsEmpty(toPos))
                    return TileType.Stem;
            }

            if (fromTile.Type == TileType.Stem)
            {
                if (toIsAtGround || toPos.Y < GameConstants.GroundLevel)
                {
                    if (toPos.Y < fromPos.Y)
                        return TileType.Leaf;
                    else
                        return TileType.Stem;
                }
            }

            if (fromTile.Type == TileType.Leaf)
            {
                return TileType.Leaf;
            }

            return TileType.None;
        }

        private bool IsAdjacent(Vector2I a, Vector2I b)
        {
            int dx = Mathf.Abs(a.X - b.X);
            int dy = Mathf.Abs(a.Y - b.Y);
            return (dx <= 1 && dy <= 1) && (dx + dy > 0);
        }

        public List<PlantTile> GetAdjacentTiles(Vector2I pos)
        {
            var adjacent = new List<PlantTile>();
            
            for (int dx = -1; dx <= 1; dx++)
            {
                for (int dy = -1; dy <= 1; dy++)
                {
                    if (dx == 0 && dy == 0) continue;
                    
                    var checkPos = new Vector2I(pos.X + dx, pos.Y + dy);
                    var tile = GetTileAt(checkPos);
                    if (tile != null)
                        adjacent.Add(tile);
                }
            }
            
            return adjacent;
        }

        public List<PlantTile> GetConnectedTiles(Vector2I startPos)
        {
            var connected = new List<PlantTile>();
            var visited = new HashSet<Vector2I>();
            var queue = new Queue<Vector2I>();
            
            queue.Enqueue(startPos);
            visited.Add(startPos);
            
            while (queue.Count > 0)
            {
                var current = queue.Dequeue();
                var tile = GetTileAt(current);
                
                if (tile != null)
                {
                    connected.Add(tile);
                    tile.IsConnectedToSeed = true;
                    
                    var adjacent = GetAdjacentTiles(current);
                    foreach (var adjTile in adjacent)
                    {
                        if (!visited.Contains(adjTile.GridPosition))
                        {
                            visited.Add(adjTile.GridPosition);
                            queue.Enqueue(adjTile.GridPosition);
                        }
                    }
                }
            }
            
            return connected;
        }

        public void PlaceTile(PlantTile tile, Vector2I pos)
        {
            if (!IsValidPosition(pos)) return;
            
            _grid[pos.X, pos.Y] = tile;
            _plantTiles.Add(tile);
            
            AddChild(tile);
            tile.Initialize(tile.Type, pos);
        }

        public void RemoveTile(PlantTile tile)
        {
            _grid[tile.GridPosition.X, tile.GridPosition.Y] = null;
            _plantTiles.Remove(tile);
            RemoveChild(tile);
            tile.QueueFree();
        }

        public void AddWaterSource(Vector2I pos)
        {
            if (!_waterSources.Contains(pos))
                _waterSources.Add(pos);
        }

        public void AddMineralDeposit(Vector2I pos)
        {
            if (!_mineralDeposits.Contains(pos))
                _mineralDeposits.Add(pos);
        }

        public bool IsAdjacentToWaterSource(Vector2I pos)
        {
            foreach (var source in _waterSources)
            {
                if (IsAdjacent(pos, source))
                    return true;
            }
            return false;
        }

        public bool IsAdjacentToMineralDeposit(Vector2I pos)
        {
            foreach (var deposit in _mineralDeposits)
            {
                if (IsAdjacent(pos, deposit))
                    return true;
            }
            return false;
        }

        public List<PlantTile> GetAllPlantTiles()
        {
            return new List<PlantTile>(_plantTiles);
        }

        public int GetTileCount()
        {
            return _plantTiles.Count;
        }

        public int GetMaxHeight()
        {
            int maxHeight = GameConstants.GroundLevel;
            foreach (var tile in _plantTiles)
            {
                if (tile.GridPosition.Y < maxHeight)
                    maxHeight = tile.GridPosition.Y;
            }
            return GameConstants.GroundLevel - maxHeight;
        }

        public int GetMaxDepth()
        {
            int maxDepth = GameConstants.GroundLevel;
            foreach (var tile in _plantTiles)
            {
                if (tile.GridPosition.Y > maxDepth)
                    maxDepth = tile.GridPosition.Y;
            }
            return maxDepth - GameConstants.GroundLevel;
        }
    }
}
