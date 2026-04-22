using Godot;

namespace PlantGrower
{
    public partial class GameOverScreen : Control
    {
        private Label _titleLabel;
        private Label _scoreLabel;
        private Label _statsLabel;
        private Button _restartButton;
        private Button _quitButton;

        public override void _Ready()
        {
            SetupUI();
        }

        private void SetupUI()
        {
            Modulate = new Color(0, 0, 0, 0.8f);
            SetAnchorsPreset(Control.LayoutPreset.FullRect);

            var container = new VBoxContainer();
            container.SetAnchorsPreset(Control.LayoutPreset.Center);
            container.AddThemeConstantOverride("separation", 20);
            AddChild(container);

            _titleLabel = new Label();
            _titleLabel.Text = "GAME OVER";
            _titleLabel.AddThemeFontSizeOverride("font_size", 48);
            _titleLabel.AddThemeColorOverride("font_color", new Color(1f, 0.3f, 0.3f));
            _titleLabel.HorizontalAlignment = HorizontalAlignment.Center;
            container.AddChild(_titleLabel);

            _scoreLabel = new Label();
            _scoreLabel.Text = "Final Score: 0";
            _scoreLabel.AddThemeFontSizeOverride("font_size", 36);
            _scoreLabel.AddThemeColorOverride("font_color", new Color(1f, 0.9f, 0.2f));
            _scoreLabel.HorizontalAlignment = HorizontalAlignment.Center;
            container.AddChild(_scoreLabel);

            _statsLabel = new Label();
            _statsLabel.Text = "Days: 0\nTiles: 0\nHeight: 0\nDepth: 0";
            _statsLabel.AddThemeFontSizeOverride("font_size", 24);
            _statsLabel.HorizontalAlignment = HorizontalAlignment.Center;
            container.AddChild(_statsLabel);

            var buttonContainer = new HBoxContainer();
            buttonContainer.AddThemeConstantOverride("separation", 20);
            buttonContainer.Alignment = BoxContainer.AlignmentMode.Center;
            container.AddChild(buttonContainer);

            _restartButton = new Button();
            _restartButton.Text = "Play Again";
            _restartButton.CustomMinimumSize = new Vector2(150, 50);
            _restartButton.Pressed += OnRestartPressed;
            buttonContainer.AddChild(_restartButton);

            _quitButton = new Button();
            _quitButton.Text = "Quit";
            _quitButton.CustomMinimumSize = new Vector2(150, 50);
            _quitButton.Pressed += OnQuitPressed;
            buttonContainer.AddChild(_quitButton);
        }

        public void SetScores(int finalScore, int days, int tiles, int height, int depth, string seedType)
        {
            _scoreLabel.Text = $"Final Score: {finalScore}";
            _statsLabel.Text = $"Seed Type: {seedType}\n\nDays Survived: {days}\nTiles Grown: {tiles}\nMax Height: {height}\nMax Depth: {depth}";
        }

        private void OnRestartPressed()
        {
            GetTree().Paused = false;
            GetTree().ReloadCurrentScene();
        }

        private void OnQuitPressed()
        {
            GetTree().Quit();
        }
    }
}
