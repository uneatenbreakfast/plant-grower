using Godot;

namespace PlantGrower
{
    public partial class ScreenshotManager : Node
    {
        public override void _Ready()
        {
            
        }

        public override void _Input(InputEvent @event)
        {
            if (@event is InputEventKey keyEvent && keyEvent.Pressed)
            {
                if (keyEvent.Keycode == Key.F12)
                {
                    TakeScreenshot();
                }
            }
        }

        public void TakeScreenshot()
        {
            var image = GetViewport().GetTexture().GetImage();
            
            string timestamp = System.DateTime.Now.ToString("yyyyMMdd_HHmmss");
            string filename = $"user://screenshots/game_{timestamp}.png";
            
            using var dir = DirAccess.Open("user://screenshots");
            if (dir == null)
            {
                DirAccess.MakeDirAbsolute("user://screenshots");
            }
            
            var error = image.SavePng(filename);
            
            if (error == Error.Ok)
            {
                GD.Print($"Screenshot saved: {filename}");
                GD.Print($"Full path: {ProjectSettings.GlobalizePath(filename)}");
            }
            else
            {
                GD.PrintErr($"Failed to save screenshot: {error}");
            }
        }
    }
}
