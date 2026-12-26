using Godot;

public partial class DiceRoller : Control
{
        #region Variables
        // An array of textures for the dice
        // Can be changed/set from inside the engine
        [Export]
        public Texture2D[] FaceTexturesPlayer1 { get; set; } = new Texture2D[6];

        [Export]
        public Texture2D[] FaceTexturesPlayer2 { get; set; } = new Texture2D[6];

        // Define variables
        private Label _resultLabel;
        private Label _scoreLabelPlayer1;
        private Label _scoreLabelPlayer2;
        private Button _rollButton;
        private AudioStreamPlayer _rollSound;
        private Sprite2D _dieSpritePlayer1;
        private Sprite2D _dieSpritePlayer2;
        private Vector2 _dieRestPosPlayer1;
        private Vector2 _dieRestPosPlayer2;
        private Tween _shakeTween;

        // Player 1 and 2 score
        private int _scorePlayer1;
        private int _scorePlayer2;

        // Whos turn it is
        private int _turn;
        #endregion

        /// <summary>
        /// Runs once when the game starts
        /// Used to set variables
        /// </summary>
        public override void _Ready()
        {
                // Set the variables
                _resultLabel = GetNode<Label>("ResultLabel");
                _scoreLabelPlayer1 = GetNode<Label>("ScoreLabelPlayer1");
                _scoreLabelPlayer2 = GetNode<Label>("ScoreLabelPlayer2");
                _rollButton = GetNode<Button>("RollButton");
                _rollSound = GetNode<AudioStreamPlayer>("RollSound");
                _dieSpritePlayer1 = GetNode<Sprite2D>("DiePlayer1");
                _dieSpritePlayer2 = GetNode<Sprite2D>("DiePlayer2");

                // Rest position is the same as texture position
                _dieRestPosPlayer1 = _dieSpritePlayer1.Position;
                _dieRestPosPlayer2 = _dieSpritePlayer2.Position;

                // No score yet :(
                _scorePlayer1 = 0;
                _scorePlayer2 = 0;

                // Basically... it's player 1's turn
                _turn = 1;
        }

        /// <summary>
        /// Roll button in game signals to this function
        /// All the logic that happens when the die is rolled
        /// </summary>
        private void RollDie()
        {
                // If turn is not even it is player 1's turn
                if (_turn % 2 != 0)
                {
                        _scorePlayer1 = PlayerDiceHandler(_scorePlayer1, _dieSpritePlayer1, FaceTexturesPlayer1, _scoreLabelPlayer1, 1, _dieRestPosPlayer1);
                }
                // If turn is even it is player 2's turn
                else
                {
                        _scorePlayer2 = PlayerDiceHandler(_scorePlayer2, _dieSpritePlayer2, FaceTexturesPlayer2, _scoreLabelPlayer2, 2, _dieRestPosPlayer2);
                }
        }

        /// <summary>
        /// Handle all dice logic regardless of player
        /// </summary>
        /// <param name="score"></param>
        /// <param name="dieSprite"></param>
        /// <param name="FaceTextures"></param>
        /// <param name="scoreLabel"></param>
        /// <param name="turn"></param>
        /// <param name="dieRestPos"></param>
        /// <returns></returns>
        private int PlayerDiceHandler(int score, Sprite2D dieSprite, Texture2D[] FaceTextures, Label scoreLabel, int turn, Vector2 dieRestPos)
        {
                // What the roll is, between 1-6
                int roll = GD.RandRange(1, 6);

                // Add the roll to player score
                score += roll;

                // Set the texture of the die to the match the roll
                dieSprite.Texture = FaceTextures[roll - 1];

                // Update labels in game with proper text
                _resultLabel.Text = $"Player {turn} rolled a: {roll}";
                scoreLabel.Text = $"Player {turn} score: {score}";

                // Add one to turn
                _turn++;

                // Play sound
                _rollSound.Play();

                // Call function to "shake" the die
                ShakeDie(dieSprite, dieRestPos);

                return score;
        }

        /// <summary>
        /// Use a tween to animate a sprite roll
        /// </summary>
        /// <param name="dieSprite"></param>
        /// <param name="diceRestPos"></param>
        private void ShakeDie(Sprite2D dieSprite, Vector2 diceRestPos)
        {
                if (_shakeTween != null && _shakeTween.IsValid())
                        _shakeTween.Kill();

                dieSprite.Position = diceRestPos;

                _shakeTween = CreateTween();
                _shakeTween.SetTrans(Tween.TransitionType.Sine);

                // Create a vector array of offsets
                Vector2[] offsets =
                {
                        new(4, -3),
                        new(-4, 3),
                        new(3, 2),
                        new(-3, -2),
                        Vector2.Zero
                };

                // Go through the array of offsets and tween the object accordingly
                foreach (Vector2 offset in offsets)
                {
                        _shakeTween.TweenProperty(
                                dieSprite,
                                "position",
                                diceRestPos + offset,
                                0.05
                        );
                }
        }
}
