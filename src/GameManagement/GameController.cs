using PokerHandUIGame;
using PokerHandUIGame.Betting;
using PokerHandUIGame.Cards;
using PokerHandUIGame.UIDrawing;
using PokerHandUIGame.GameManagement;
using PokerHandUIGame.Interfaces;
using PokerHandUIGame.Players;
using PokerHandUIGame.Utilities;
using SplashKitSDK;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace PokerHandUIGame.GameManagement
{
    public class GameController
    {
        // Fields
        private Window _GameWindow;
        private Bitmap _BackgroundBitmap;
        private DrawCards _cardImage;
        private DrawAvatars _drawAvatar;
        private DrawThings _drawThings;
        private DrawInfo _drawInfo;
        private GameManager _gameManager;
        private PlayerDecision _pendingPlayerDecision = null;
        private DateTime _lastAIActionTime = DateTime.MinValue;
        private TimeSpan _aiActionDelay = TimeSpan.FromSeconds(1.5);

        // Initialize font
        private Font _universidadFont;
        private Font _texastangoFont;

        private string _playerName = "G.Huy";
        private bool _showingIntro = true;




        // Properties
        public bool Quit
        {
            get;
            set;
        }




        public GameController()
        {
            // Load fonts first for better usage
            _universidadFont = SplashKit.LoadFont("UNIVERSIDAD", "SplashKitUI/Assets/Fonts/UNIVERSIDAD.ttf");
            _texastangoFont = SplashKit.LoadFont("TEXASTANGO", "SplashKitUI/Assets/Fonts/TEXASTANGO.ttf");



            GetUserInput();
            IntroScreen();



            _gameManager = new GameManager(
                numAIPlayers: 3,
                startingChipsAI: 1400,
                startingChipsHuman: 1600,
                smallBlind: 10,
                bigBlind: 20,
                true,
                _playerName);


            _cardImage = new DrawCards(_GameWindow, _gameManager);
            _drawAvatar = new DrawAvatars();
            _drawThings = new DrawThings(_GameWindow, _gameManager, _cardImage);
            _drawInfo = new DrawInfo(_GameWindow, _cardImage);


            ConsoleIntro introConsole = new ConsoleIntro();
            introConsole.Run();



            _gameManager.PostBlinds();


            Quit = false;
        }




        // Methods
        public void GetUserInput()
        {
            do
            {
                Console.WriteLine("Enter your name:");
                string playerName = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(playerName))
                {
                    Console.WriteLine("Invalid Name!!");
                }
                _playerName = playerName;
            }
            while (string.IsNullOrWhiteSpace(_playerName));
        }


        public void HandleInput()
        {
            // Quit the game if the escape key is pressed or the window is closed
            if (SplashKit.KeyDown(KeyCode.EscapeKey) || _GameWindow.CloseRequested)
            {
                Quit = true;
                return;
            }

            // If in intro screen, start the game on button press
            if (_showingIntro)
            {
                IntroScreen();
                return;
            }

            // If we're dealing cards, don't handle other input
            if (!_cardImage.IsDealing && _cardImage.CurrentCardIndex < 5)
            {
                _cardImage.StartDealingCards();
                return;
            }


            // Handle player turn actions
            if (_gameManager.HumanPlayer.IsPlayerTurn && _cardImage.CurrentCardIndex >= 5)
            {
                // Get player action and print it out
                int playerBlindAmount = _gameManager.PlayerBlindAmount(_gameManager.HumanPlayer);
                _pendingPlayerDecision = _gameManager.HumanPlayer.HandlePlayerActions(_gameManager.BettingManager.CurrentBet, playerBlindAmount, _gameManager.BettingManager.MainPotChips);

                if (_pendingPlayerDecision != null)
                {
                    switch (_pendingPlayerDecision.Action)
                    {
                        case BettingAction.Check:
                            _drawThings.AddMessage($"{_playerName} checks!!!");
                            break;

                        case BettingAction.Call:
                            _drawThings.AddMessage($"{_playerName} calls {_pendingPlayerDecision.Amount}");
                            break;

                        case BettingAction.Fold:
                            _drawThings.AddMessage($"{_playerName} folds!!!");
                            break;

                        case BettingAction.AllIn:
                            _drawThings.AddMessage($"{_playerName} all in {_pendingPlayerDecision.Amount}");
                            break;

                        case BettingAction.Raise:
                            _drawThings.AddMessage($"{_playerName} raises {_pendingPlayerDecision.Amount}");
                            break;
                    }
                }
            }
            else if (!_gameManager.HumanPlayer.IsPlayerTurn && _cardImage.CurrentCardIndex >= 5)
            {
                // Process AI turns with timing
                ProcessAITurn();
            }
        }


        // Draws all active game objects on screen
        public void Draw()
        {
            _GameWindow.Clear(Color.Black);
            _BackgroundBitmap.Draw(0, 0);


            // Draw game state information
            _drawThings.DrawGameState();


            // Draw the cards
            _cardImage.DrawCardDeck(1087, 20);
            _cardImage.DrawDealtCards();
            if (_cardImage.CurrentCardIndex < 5)
            {
                _cardImage.DrawHandCardsSequentially();
            }


            // Draw community cards if they're visible
            if (_gameManager.CommunityCards.Count > 0)
            {
                _cardImage.DrawCommunityCards();
            }


            // Draw player avatars and information
            _drawAvatar.DrawPlayerAvatars(_gameManager);
            _drawThings.DrawPlayerChips();


            // Draw message log
            _drawThings.DrawMessageLog(30, 512, 210, 150);


            // Draw betting information
            _drawThings.DrawBettingInfo();


            // Draw player action buttons (only enabled during player turn)
            _drawThings.DrawActionButtons();


            // Draw showdown button
            _drawThings.DrawShowdownButton();


            // Draw info button
            _drawInfo.InfoButton();


            // Next match
            if (_drawThings.IsMatchEnded)
            {
                _pendingPlayerDecision = null;
                _gameManager.ResetForNewHand();
                _cardImage.ResetDrawCards();
                _drawThings.ResetDrawThings();
            }

            SplashKit.DrawInterface();
            _GameWindow.Refresh(60);
        }



        public void IntroScreen()
        {
            _BackgroundBitmap = new Bitmap("Menu", "SplashKitUI/Assets/Background/bg1.png");
            _GameWindow = new Window("Poker Hand", _BackgroundBitmap.Width, _BackgroundBitmap.Height);

            // Show the intro screen until space is pressed
            bool btnClicked = false; 
            bool isLoading = false;
            DateTime loadStartTime = DateTime.Now;
            Random rnd = new Random();
            int loadDuration = rnd.Next(5, 12);
            //int loadDuration = 0;

            while (!btnClicked)
            {
                // Process events to capture key presses
                SplashKit.ProcessEvents();


                // Check if window close was requested
                if (_GameWindow.CloseRequested)
                {
                    Quit = true;
                    return;
                }


                // Draw the intro screen
                _GameWindow.Clear(Color.Black);
                _BackgroundBitmap.Draw(0, 0);


                // The game title
                SplashKit.DrawText("WELCOME TO", Color.White, _texastangoFont, 30, 528, 115);
                SplashKit.DrawText("TEXAS HOLD'EM", Color.White, _universidadFont, 70, 300, 150);
                SplashKit.DrawText("POKER", Color.White, _universidadFont, 70, 477, 220);
                SplashKit.DrawText("MADE BY DO GIA HUY", Color.White, 762, 220);


                bool isCashGame = SplashKit.Button("PLAY", SplashKit.RectangleFrom(360, 560, 200, 70));
                bool isQUit = SplashKit.Button("QUIT", SplashKit.RectangleFrom(620, 560, 200, 70));


                if (isCashGame)
                {
                    Console.WriteLine("MATCHING...");
                    isLoading = true;
                    loadStartTime = DateTime.Now;
                }
                else if (isQUit)
                {
                    Quit = true;
                    Environment.Exit(0);
                }


                // Display loading icon
                if (isLoading)
                {
                    double elapsedTime = (DateTime.Now - loadStartTime).TotalSeconds;

                    // Draw a rotating loading circle
                    int centerX = 600;
                    int centerY = 380;
                    int radius = 20;
                    double angle = elapsedTime * 360 % 360; // Rotate based on time

                    // Calculate rotating point position
                    double radian = angle * (Math.PI / 180);
                    int loadX = centerX + (int)(radius * Math.Cos(radian));
                    int loadY = centerY + (int)(radius * Math.Sin(radian));

                    SplashKit.FillCircle(Color.White, loadX, loadY, 5);
                    SplashKit.DrawCircle(Color.White, centerX, centerY, radius);
                    SplashKit.DrawText("MATCHING...", Color.White, centerX - 35, centerY + 45);

                    // End loading after duration
                    if (elapsedTime >= loadDuration)
                    {
                        isLoading = false;
                        btnClicked = true;
                    }
                }


                SplashKit.DrawInterface();
                SplashKit.RefreshScreen(60);
            }


            Thread.Sleep(2000);
            _BackgroundBitmap = new Bitmap("Main Game", "SplashKitUI/Assets/Background/bg3.png");
            _showingIntro = false;
        }


        private void ProcessAITurn()
        {
            // Only process AI turns at a reasonable pace
            if (DateTime.Now - _lastAIActionTime < _aiActionDelay)
            {
                return; 
            }
    

    
            if (_gameManager != null && _gameManager.IsAITurn())
            {
                AIPlayer currentPlayer = _gameManager.GetCurrentAIPlayer();
                if (currentPlayer != null)
                {
                    // Dictionary to track player chip counts
                    Dictionary<string, int> playerChips = new Dictionary<string, int>();
                    foreach (IPlayer eligiblePlayer in _gameManager.GetAllPlayers)
                    {
                        playerChips.Add(eligiblePlayer.Name, eligiblePlayer.Chips);
                    }

                    int playerBlindAmount = _gameManager.PlayerBlindAmount(currentPlayer);

                    // Get AI decision (non-async version)
                    PlayerDecision decision = currentPlayer.MakeFinalDecision(
                        _gameManager.BettingManager.MainPotChips,
                        _gameManager.BettingManager.CurrentBet,
                        _gameManager.CommunityCards.GetCards,
                        playerBlindAmount,
                        _gameManager.GetCurrentGameStateText,
                        playerChips,
                        _gameManager.FoldedPlayers,
                        _gameManager.AllInPlayers,
                        _gameManager.BettingManager.GetActionHistory,
                        currentPlayer.PlayerHand,
                        currentPlayer.Name,
                        currentPlayer.Chips
                        );
                
                    // Process the decision
                    _gameManager.HandleAIPlayerTurn(currentPlayer, decision);
            
                    // Add message about what happened
                    _drawThings.AddMessage($"{currentPlayer.Name} {GetActionText(decision.Action)} {GetAmountText(decision)}");
            
                    // Mark the time of this action
                    _lastAIActionTime = DateTime.Now;
                }
                else
                {
                    // Move to next state if no AI player is current
                    _gameManager.AdvanceState();
                    _lastAIActionTime = DateTime.Now;
                }
            }
            else if (_pendingPlayerDecision != null)
            {
                // Process player decision that was made
                _gameManager.HandleHumanPlayerTurn(_gameManager.HumanPlayer, _pendingPlayerDecision);
                _pendingPlayerDecision = null;
                _lastAIActionTime = DateTime.Now;
            }
            else if (_gameManager.IsPlayerTurn())
            {
                _gameManager.HumanPlayer.IsPlayerTurn = true;
                _drawThings.AddMessage($"It's your turn, {_playerName}");
            }
        }


        private string GetActionText(BettingAction action)
        {
            switch (action)
            {
                case BettingAction.Fold: return "folds";
                case BettingAction.Check: return "checks";
                case BettingAction.Call: return "calls";
                case BettingAction.Raise: return "raises to";
                case BettingAction.AllIn: return "goes ALL IN with";
                default: return "acts with";
            }
        }


        private string GetAmountText(PlayerDecision decision)
        {
            if (decision.Action == BettingAction.Fold || decision.Action == BettingAction.Check)
            {
                return "";
            }
            return decision.Amount.ToString();
        }
    }
}