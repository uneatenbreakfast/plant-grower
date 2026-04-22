using Godot;
using System;

namespace PlantGrower
{
    public partial class HUD : Control
    {
        private Label _dayLabel;
        private Label _eventLabel;
        private Label _waterLabel;
        private Label _mineralsLabel;
        private Label _energyLabel;
        private Label _scoreLabel;
        private Button _pauseButton;
        private TextureRect _waterIcon;
        private TextureRect _mineralsIcon;
        private TextureRect _energyIcon;

        private GameManager _gameManager;
        private ResourceManager _resourceManager;
        private DayTimer _dayTimer;
        private GridManager _gridManager;

        public override void _Ready()
        {
            SetupUI();
            ConnectToManagers();
        }

        private void SetupUI()
        {
            var font = new SystemFont();
            
            var topBar = new HBoxContainer();
            topBar.SetAnchorsPreset(Control.LayoutPreset.TopWide);
            topBar.OffsetTop = 10;
            topBar.OffsetLeft = 10;
            topBar.OffsetRight = -10;
            AddChild(topBar);

            var dayContainer = new VBoxContainer();
            _dayLabel = new Label();
            _dayLabel.Text = "Day: 0";
            _dayLabel.AddThemeFontSizeOverride("font_size", 24);
            dayContainer.AddChild(_dayLabel);
            
            _eventLabel = new Label();
            _eventLabel.Text = "Next Event: --";
            _eventLabel.AddThemeFontSizeOverride("font_size", 16);
            _eventLabel.AddThemeColorOverride("font_color", new Color(0.8f, 0.8f, 0.2f));
            dayContainer.AddChild(_eventLabel);
            topBar.AddChild(dayContainer);

            topBar.AddChild(new Control() { SizeFlagsHorizontal = SizeFlags.Expand });

            var resourcesContainer = new HBoxContainer();
            resourcesContainer.AddThemeConstantOverride("separation", 20);

            _waterLabel = new Label();
            _waterLabel.Text = "💧 0";
            _waterLabel.AddThemeFontSizeOverride("font_size", 20);
            resourcesContainer.AddChild(_waterLabel);

            _mineralsLabel = new Label();
            _mineralsLabel.Text = "⛏ 0";
            _mineralsLabel.AddThemeFontSizeOverride("font_size", 20);
            resourcesContainer.AddChild(_mineralsLabel);

            _energyLabel = new Label();
            _energyLabel.Text = "⚡ 0";
            _energyLabel.AddThemeFontSizeOverride("font_size", 20);
            resourcesContainer.AddChild(_energyLabel);

            _scoreLabel = new Label();
            _scoreLabel.Text = "🌸 0";
            _scoreLabel.AddThemeFontSizeOverride("font_size", 20);
            resourcesContainer.AddChild(_scoreLabel);

            topBar.AddChild(resourcesContainer);

            _pauseButton = new Button();
            _pauseButton.Text = "⏸";
            _pauseButton.CustomMinimumSize = new Vector2(50, 50);
            _pauseButton.Pressed += OnPausePressed;
            topBar.AddChild(_pauseButton);

            var bottomBar = new HBoxContainer();
            bottomBar.SetAnchorsPreset(Control.LayoutPreset.BottomWide);
            bottomBar.OffsetBottom = -10;
            bottomBar.OffsetLeft = 10;
            bottomBar.OffsetRight = -10;
            bottomBar.AddChild(new Control() { SizeFlagsHorizontal = SizeFlags.Expand });
            AddChild(bottomBar);
        }

        private void ConnectToManagers()
        {
            _gameManager = GetNode<GameManager>("/root/Main/GameManager");
            _resourceManager = GetNode<ResourceManager>("/root/Main/ResourceManager");
            _dayTimer = GetNode<DayTimer>("/root/Main/DayTimer");
            _gridManager = GetNode<GridManager>("/root/Main/GridManager");

            _dayTimer.DayChanged += OnDayChanged;
            _dayTimer.EventWarning += OnEventWarning;
            _resourceManager.ResourcesChanged += OnResourcesChanged;
        }

        private void OnDayChanged(int day)
        {
            _dayLabel.Text = $"Day: {day}";
            UpdateEventLabel(day);
            UpdateScore();
        }

        private void OnEventWarning(int day)
        {
            EventType eventType = _dayTimer.GetEventTypeForDay(day);
            _eventLabel.Text = $"⚠️ {eventType} in 5s!";
            _eventLabel.AddThemeColorOverride("font_color", new Color(1f, 0.3f, 0.3f));
        }

        private void OnResourcesChanged(int water, int minerals, int energy)
        {
            _waterLabel.Text = $"💧 {water}";
            _mineralsLabel.Text = $"⛏ {minerals}";
            _energyLabel.Text = $"⚡ {energy}";
        }

        private void UpdateEventLabel(int currentDay)
        {
            int nextEvent = _dayTimer.GetNextEventDay(currentDay);
            EventType eventType = _dayTimer.GetEventTypeForDay(nextEvent);
            int daysUntil = nextEvent - currentDay;
            
            _eventLabel.Text = $"Next: {eventType} (Day {nextEvent})";
            _eventLabel.AddThemeColorOverride("font_color", new Color(0.8f, 0.8f, 0.2f));
        }

        private void UpdateScore()
        {
            int tiles = _gridManager.GetTileCount();
            int height = _gridManager.GetMaxHeight();
            int depth = _gridManager.GetMaxDepth();
            int days = _dayTimer.GetCurrentDay();

            int score = tiles * 10 + height * 50 + depth * 50 + days * 100;
            _scoreLabel.Text = $"🌸 {score}";
        }

        private void OnPausePressed()
        {
            GetTree().Paused = !GetTree().Paused;
            _pauseButton.Text = GetTree().Paused ? "▶" : "⏸";
        }

        public void ShowGameOver(int finalScore, int days, int tiles, int height, int depth, string seedType)
        {
            var gameOverScreen = new GameOverScreen();
            gameOverScreen.SetScores(finalScore, days, tiles, height, depth, seedType);
            AddChild(gameOverScreen);
        }
    }
}
