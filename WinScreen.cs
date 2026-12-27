using Godot;

public partial class WinScreen : Popup
{
        public void ShowMessage(int player, int rolls)
        {
                var message = GetNode<Label>("WinLabel");
                message.Text = $"Player {player} has won!\nTotal Rolls: {rolls}";
                message.Show();
                Show();

                GetNode<Timer>("MessageTimer").Start();
        }

        public void OnMessageTimerTimeout()
        {
                Hide();
                GetNode<StartMenu>("../../StartMenu").Show();
        }
}
