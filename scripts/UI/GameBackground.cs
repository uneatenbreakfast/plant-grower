using Godot;

namespace PlantGrower
{
    public partial class GameBackground : ColorRect
    {
        public override void _Ready()
        {
            Color = new Color(0.2f, 0.6f, 0.2f); // Green background
            SetAnchorsPreset(LayoutPreset.FullRect);
            
            GD.Print("=== GameBackground loaded - GREEN SCREEN ===");
        }
    }
}
