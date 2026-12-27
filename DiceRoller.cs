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
        private Label _currentPlayerLabel;
        private Label _totalRollLabel;
        private Button _rollButton;
        private Sprite2D _dieSpritePlayer1;
        private Sprite2D _dieSpritePlayer2;
        private Label _scoreLabelPlayer1;
        private Label _scoreLabelPlayer2;
        private AudioStreamPlayer _rollSound;
        private Vector2 _dieRestPosPlayer1;
        private Vector2 _dieRestPosPlayer2;
        private Tween _shakeTween;

        // Player 1 and 2 score
        private int _scorePlayer1;
        private int _scorePlayer2;

        // Whos turn it is
        private int _turn;

        // What the die rolls
        private int _roll;
        #endregion

        /// <summary>
        /// Runs once when the game starts
        /// Used to set variables
        /// </summary>
        public override void _Ready()
        {
                // Set the variables
                _resultLabel = GetNode<Label>("ResultLabel");
                _currentPlayerLabel = GetNode<Label>("CurrentPlayerLabel");
                _totalRollLabel = GetNode<Label>("TotalRollLabel");
                _rollButton = GetNode<Button>("RollButton");
                _dieSpritePlayer1 = GetNode<Sprite2D>("DiePlayer1");
                _dieSpritePlayer2 = GetNode<Sprite2D>("DiePlayer2");
                _scoreLabelPlayer1 = GetNode<Label>("ScoreLabelPlayer1");
                _scoreLabelPlayer2 = GetNode<Label>("ScoreLabelPlayer2");
                _rollSound = GetNode<AudioStreamPlayer>("RollSound");

                // Rest position is the same as texture position
                _dieRestPosPlayer1 = _dieSpritePlayer1.Position;
                _dieRestPosPlayer2 = _dieSpritePlayer2.Position;

                NewGame();
        }


        /// <summary>
        /// Fuction to handle a new game
        /// is called when the start button on the main menu is pressed
        /// </summary>
        public void NewGame()
        {
                _resultLabel.Text = "Result";
                _currentPlayerLabel.Text = "Next roll: Player 1";
                _totalRollLabel.Text = "Total Rolls: 0";
                _scoreLabelPlayer1.Text = "Player 1 score: 0";
                _scoreLabelPlayer2.Text = "Player 2 score: 0";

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
                // What the roll is, between 1-6
                _roll = GD.RandRange(1, 6);
                //_roll = 10;
                GD.Print("Roll: " + _roll);

                // If turn is not even it is player 1's turn
                if (_turn % 2 != 0)
                {
                        _scorePlayer2 = OpponentDiceHandler(_scorePlayer2, _scoreLabelPlayer2, 2);
                        _scorePlayer1 = PlayerDiceHandler(_scorePlayer1, _dieSpritePlayer1, FaceTexturesPlayer1, _scoreLabelPlayer1, 1, _dieRestPosPlayer1);
                        _currentPlayerLabel.Text = "Next roll: Player 2";
                }
                // If turn is even it is player 2's turn
                else
                {
                        _scorePlayer1 = OpponentDiceHandler(_scorePlayer1, _scoreLabelPlayer1, 1);
                        _scorePlayer2 = PlayerDiceHandler(_scorePlayer2, _dieSpritePlayer2, FaceTexturesPlayer2, _scoreLabelPlayer2, 2, _dieRestPosPlayer2);
                        _currentPlayerLabel.Text = "Next roll: Player 1";
                }

                int totalRolls = _turn -1;
                _totalRollLabel.Text = $"Total Rolls: {totalRolls}";

                if (_scorePlayer1 >= 10)
                {
                        var winscreen = GetNode<WinScreen>("WinScreen");
                        winscreen.ShowMessage(1, totalRolls);
                }
                else if (_scorePlayer2 >= 10)
                {
                        var winscreen = GetNode<WinScreen>("WinScreen");
                        winscreen.ShowMessage(2, totalRolls);
                }
        }

        /// <summary>
        /// Handle all dice logic regardless of player
        /// </summary>
        /// <param name="score"></param>
        /// <param name="dieSprite"></param>
        /// <param name="FaceTextures"></param>
        /// <param name="scoreLabel"></param>
        /// <param name="nPlayer"></param>
        /// <param name="dieRestPos"></param>
        /// <returns></returns>
        private int PlayerDiceHandler(int score, Sprite2D dieSprite, Texture2D[] FaceTextures, Label scoreLabel, int nPlayer, Vector2 dieRestPos)
        {
                // Add the roll to player score
                score += _roll;
                GD.Print($"Player {nPlayer} positive score: {score}\n");

                // Set the texture of the die to the match the roll
                dieSprite.Texture = FaceTextures[_roll - 1];

                // Update labels in game with proper text
                _resultLabel.Text = $"Player {nPlayer} rolled a: {_roll}";
                scoreLabel.Text = $"Player {nPlayer} score: {score}";

                // Add one to turn
                _turn++;

                // Play sound
                _rollSound.Play();

                // Call function to "shake" the die
                ShakeDie(dieSprite, dieRestPos);

                return score;
        }

        /// <summary>
        /// Handle current opponent score, regardless of current player
        /// </summary>
        /// <param name="score"></param>
        /// <param name="scoreLabel"></param>
        /// <param name="nPlayer"></param>
        /// <returns></returns>
        private int OpponentDiceHandler(int score, Label scoreLabel, int nPlayer)
        {
                // Subtract the roll from opponent score
                score -= _roll;
                GD.Print($"Player {nPlayer} negative score: {score}");

                // Update labels in game with proper text
                scoreLabel.Text = $"Player {nPlayer} score: {score}";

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
