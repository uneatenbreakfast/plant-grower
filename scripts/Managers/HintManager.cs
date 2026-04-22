using Godot;
using System;

namespace PlantGrower
{
    public partial class HintManager : Node
    {
        private bool _hasShownFirstGrowth = false;
        private bool _hasShownFirstResource = false;
        private bool _hasShownFirstEvent = false;

        private Control _hintPanel;
        private Label _hintLabel;
        private Button _dismissButton;

        private GameManager _gameManager;

        public override void _Ready()
        {
            _gameManager = GetNode<GameManager>("/root/Main/GameManager");
            CreateHintPanel();
        }

        private void CreateHintPanel()
        {
            _hintPanel = new PanelContainer();
            _hintPanel.SetAnchorsPreset(Control.LayoutPreset.Center);
            _hintPanel.CustomMinimumSize = new Vector2(400, 200);
            _hintPanel.Visible = false;
            _hintPanel.Modulate = new Color(0.2f, 0.2f, 0.2f, 0.95f);

            var vbox = new VBoxContainer();
            vbox.AddThemeConstantOverride("separation", 10);
            _hintPanel.AddChild(vbox);

            var title = new Label();
            title.Text = "💡 Hint";
            title.AddThemeFontSizeOverride("font_size", 24);
            title.HorizontalAlignment = HorizontalAlignment.Center;
            vbox.AddChild(title);

            _hintLabel = new Label();
            _hintLabel.Text = "";
            _hintLabel.AddThemeFontSizeOverride("font_size", 18);
            _hintLabel.AutowrapMode = TextServer.AutowrapMode.WordSmart;
            _hintLabel.CustomMinimumSize = new Vector2(350, 100);
            _hintLabel.HorizontalAlignment = HorizontalAlignment.Center;
            vbox.AddChild(_hintLabel);

            _dismissButton = new Button();
            _dismissButton.Text = "Got it!";
            _dismissButton.Pressed += HideHint;
            vbox.AddChild(_dismissButton);

            GetNode<CanvasLayer>("/root/Main/UI").AddChild(_hintPanel);
        }

        public void ShowHint(string message)
        {
            _hintLabel.Text = message;
            _hintPanel.Visible = true;
            GetTree().Paused = true;
        }

        private void HideHint()
        {
            _hintPanel.Visible = false;
            GetTree().Paused = false;
        }

        public void OnTileGrown(TileType type)
        {
            if (!_hasShownFirstGrowth && type == TileType.Root)
            {
                _hasShownFirstGrowth = true;
                ShowHint(
                    "🌱 Your first root has grown!\n\n" +
                    "Roots collect water and minerals from sources underground.\n" +
                    "Keep growing roots toward water pools 💧 and mineral deposits ⛏️"
                );
            }
        }

        public void OnResourceCollected(int water, int minerals, int energy)
        {
            if (!_hasShownFirstResource && water > 0)
            {
                _hasShownFirstResource = true;
                ShowHint(
                    "💧 You collected water!\n\n" +
                    "Resources flow through connected tiles.\n" +
                    "Check the HUD at the top to see your totals.\n\n" +
                    "Water 💧 Minerals ⛏ Energy ⚡"
                );
            }
        }

        public void OnEventWarning(EventType eventType)
        {
            if (!_hasShownFirstEvent)
            {
                _hasShownFirstEvent = true;
                bool isGood = eventType == EventType.LightRain || 
                              eventType == EventType.HeavyRain ||
                              eventType == EventType.BeeSwarm ||
                              eventType == EventType.FertilizerDrop ||
                              eventType == EventType.PerfectWeather;

                string message = isGood
                    ? $"🌧️ {eventType} is coming!\n\n" +
                      "This is a good event! Rain waters all tiles.\n" +
                      "You can still grow during the warning."
                    : $"⚠️ {eventType} approaching!\n\n" +
                      "This event will damage your plant!\n" +
                      "Grow strategically to survive.";

                ShowHint(message);
            }
        }

        public void OnGameOverImminent()
        {
            ShowHint(
                "⚠️ Your plant is in danger!\n\n" +
                "The seed's health is low. Protect it by:\n" +
                "• Growing more roots for resources\n" +
                "• Avoiding drought damage\n" +
                "• Preparing for lawnmower events"
            );
        }

        public void Reset()
        {
            _hasShownFirstGrowth = false;
            _hasShownFirstResource = false;
            _hasShownFirstEvent = false;
        }
    }
}
