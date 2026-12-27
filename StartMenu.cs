using Godot;

public partial class StartMenu : CanvasLayer
{
        private Popup _helpPopup;
        private Popup _creditsPopup;

        public override void _Ready()
        {
                _helpPopup = GetNode<Popup>("HelpPopup");
                _creditsPopup = GetNode<Popup>("CreditsPopup");
        }
        public void OnStartButtonPressed()
        {
                Hide();

                var game = GetNode<DiceRoller>("../DiceRoller");
                game.NewGame();
                game.Show();
        }

        private void OnHelpButtonPressed()
        {
                _helpPopup.Visible = true;
                GetNode<Timer>("HelpTimer").Start();
        }

        public void OnHelpTimerTimeout()
        {
                _helpPopup.Visible = false;
        }

        private void OnCreditsButtonPressed()
        {
                _creditsPopup.Visible = true;
                GetNode<Timer>("CreditsTimer").Start();
        }

        public void OnCreditsTimerTimeout()
        {
                _creditsPopup.Visible = false;
        }
}
