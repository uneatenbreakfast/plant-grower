namespace PlantGrower
{
    public static class GameConstants
    {
        public const int GridWidth = 50;
        public const int GridHeight = 50;
        public const int GroundLevel = 16;
        public const int TileSize = 32;

        public const float DayDurationSeconds = 60.0f;
        public const float EventWarningSeconds = 5.0f;

        public const int MaxTileHealth = 100;
        public const int SeedHealth = 100;
        public const int RootHealth = 50;
        public const int StemHealth = 30;
        public const int LeafHealth = 20;
        public const int FlowerHealth = 15;

        public const int RootMineralCost = 5;
        public const int StemMineralCost = 3;
        public const int StemEnergyCost = 5;
        public const int LeafWaterCost = 10;
        public const int LeafMineralCost = 5;

        public const int WaterCollectedPerDay = 1;
        public const int MineralCollectedPerDay = 1;
        public const int EnergyGeneratedPerDay = 1;

        public const int RootWaterCapacity = 10;
        public const int RootMineralCapacity = 10;
        public const int StemWaterCapacity = 20;
        public const int StemEnergyCapacity = 5;
        public const int LeafWaterCapacity = 5;
        public const int LeafEnergyCapacity = 10;
    }
}
