using Godot;
using System;

namespace PlantGrower
{
    public partial class DebugOverlay : Control
    {
        private Label _debugLabel;
        
        public override void _Ready()
        {
            // Create debug label
            _debugLabel = new Label();
            _debugLabel.Text = "Plant Grower - Game Loaded!";
            _debugLabel.AddThemeFontSizeOverride("font_size", 24);
            _debugLabel.AddThemeColorOverride("font_color", new Color(1, 1, 1));
            _debugLabel.Position = new Vector2(10, 10);
            AddChild(_debugLabel);
            
            GD.Print("=== DEBUG OVERLAY LOADED ===");
            GD.Print($"Screen Size: {GetViewport().GetVisibleRect().Size}");
            GD.Print($"Game Resolution: {GetWindow().Size}");
        }
        
        public void UpdateDebugInfo(string info)
        {
            _debugLabel.Text = info;
            GD.Print(info);
        }
    }
}
