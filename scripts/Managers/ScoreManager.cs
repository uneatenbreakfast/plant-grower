using Godot;
using System;

namespace PlantGrower
{
    public partial class ScoreManager : Node
    {
        private GridManager _gridManager;
        private DayTimer _dayTimer;

        public int TotalScore { get; private set; }
        public int TilesGrown { get; private set; }
        public int MaxHeight { get; private set; }
        public int MaxDepth { get; private set; }
        public int DaysSurvived { get; private set; }

        public event Action<int> ScoreUpdated;

        public override void _Ready()
        {
            _gridManager = GetNode<GridManager>("/root/Main/GridManager");
            _dayTimer = GetNode<DayTimer>("/root/Main/DayTimer");
        }

        public void CalculateScore()
        {
            TilesGrown = _gridManager.GetTileCount();
            MaxHeight = _gridManager.GetMaxHeight();
            MaxDepth = _gridManager.GetMaxDepth();
            DaysSurvived = _dayTimer.GetCurrentDay();

            int flowerCount = CountFlowers();

            TotalScore = CalculateTotalScore(TilesGrown, MaxHeight, MaxDepth, DaysSurvived, flowerCount);

            ScoreUpdated?.Invoke(TotalScore);
        }

        private int CalculateTotalScore(int tiles, int height, int depth, int days, int flowers)
        {
            int score = 0;

            score += tiles * 10;
            score += height * 50;
            score += depth * 50;
            score += days * 100;
            score += flowers * 100;

            return score;
        }

        private int CountFlowers()
        {
            int count = 0;
            var allTiles = _gridManager.GetAllPlantTiles();
            foreach (var tile in allTiles)
            {
                if (tile.Type == TileType.Flower)
                    count++;
            }
            return count;
        }

        public string GetScoreBreakdown()
        {
            int flowerCount = CountFlowers();
            
            return $"Tiles: {TilesGrown} × 10 = {TilesGrown * 10}\n" +
                   $"Height: {MaxHeight} × 50 = {MaxHeight * 50}\n" +
                   $"Depth: {MaxDepth} × 50 = {MaxDepth * 50}\n" +
                   $"Days: {DaysSurvived} × 100 = {DaysSurvived * 100}\n" +
                   $"Flowers: {flowerCount} × 100 = {flowerCount * 100}\n" +
                   $"\n" +
                   $"TOTAL: {TotalScore}";
        }
    }
}
