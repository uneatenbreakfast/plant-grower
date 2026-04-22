using Godot;

namespace PlantGrower
{
    public partial class TestLabel : Label
    {
        public override void _Ready()
        {
            Text = "GAME LOADED - TEST LABEL";
            AddThemeFontSizeOverride("font_size", 48);
            AddThemeColorOverride("font_color", new Color(1, 0, 0)); // Red
            Position = new Vector2(100, 100);
            
            GD.Print("=== TEST LABEL LOADED ===");
            GD.Print($"Label position: {Position}");
            GD.Print($"Label text: {Text}");
            GD.Print($"Label size: {Size}");
        }
    }
}
