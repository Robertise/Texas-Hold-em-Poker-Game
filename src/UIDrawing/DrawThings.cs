using PokerHandUIGame.GameManagement;
using PokerHandUIGame;
using SplashKitSDK;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.ConstrainedExecution;
using Microsoft.VisualBasic.FileIO;

namespace PokerHandUIGame.UIDrawing
{
    public class DrawThings
    {
        // Fields
        private Font _ranmorFont;
        private Font _erodedFont;
        private GameManager _gameManager;
        private DrawCards _drawCards;
        private Window _window;

        private int _maxMessages = 10;
        private int _messageScrollOffset = 0;
        private bool _showingPopup = false;
        private bool _isMatchEnded = false;

        private List<string> _messageLog = new List<string>();




        // Properties
        public bool ShowingPopup => _showingPopup;
        public bool IsMatchEnded => _isMatchEnded;




        // Constructor
        public DrawThings(Window window, GameManager gameManager, DrawCards drawCards)
        {
            _gameManager = gameManager;
            _drawCards = drawCards;
            _window = window;
            _ranmorFont = SplashKit.LoadFont("RANMOR", "SplashKitUI/Assets/Fonts/Ranmor.ttf");
            _erodedFont = SplashKit.LoadFont("ERODED", "SplashKitUI/Assets/Fonts/ERODED.ttf");
        }




        // Methods
        
        // Drawing the game state
        public void DrawGameState()
        {
            string stateText = "Waiting...";
            if (_gameManager != null)
            {
                stateText = $"Game State: {_gameManager.GetCurrentGameStateText}";
            }

            SplashKit.DrawText(stateText, Color.White, _ranmorFont, 30, 30, 20);
        }


        // Drawing the game info
        public void DrawBettingInfo()
        {
            if (_gameManager != null)
            {
                string potText = $"Pot: {_gameManager.BettingManager.MainPotChips}";
                string betText = $"Current Bet: {_gameManager.BettingManager.CurrentBet}";

                SplashKit.DrawText(potText, Color.White, _ranmorFont, 20, 30, 65);
                SplashKit.DrawText(betText, Color.White, _ranmorFont, 20, 30, 85);
            }
        }


        // Drawing player chips
        public void DrawPlayerChips()
        {
            if (_gameManager != null)
            {
                SplashKit.DrawText($"Chips: {_gameManager.HumanPlayer.Chips}",
                    Color.Gold, 639, 659);

                // Draw AI player chips
                for (int i = 0; i < _gameManager.AIPlayers.Count; i++)
                {
                    AIPlayer ai = _gameManager.AIPlayers[i];
                    float x = 0, y = 0;

                    switch (i)
                    {
                        case 0: // Right player
                            x = 1040; y = 430;
                            break;

                        case 1: // Left player
                            x = 120; y = 429;
                            break;

                        case 2: // Top player
                            x = 642; y = 155;
                            break;
                    }
                    SplashKit.DrawText($"Chips: {ai.Chips}", Color.Gold, x, y);
                }
            }
        }


        // Drawing the button when not used (in block)
        public void DrawActionButtons()
        {
            // Always draw the buttons, but only make them interactive during player turn
            Color buttonColor = Color.Gray;
            Color textColor = Color.DarkGray;

            // Draw each button
            SplashKit.FillRectangle(buttonColor, 249, 695, 150, 40);
            SplashKit.DrawText("FOLD", textColor, _ranmorFont, 15, 306, 707);

            SplashKit.FillRectangle(buttonColor, 436, 695, 150, 40);
            SplashKit.DrawText("CALL", textColor, _ranmorFont, 15, 493, 707);

            SplashKit.FillRectangle(buttonColor, 626, 695, 150, 40);
            SplashKit.DrawText("CHECK", textColor, _ranmorFont, 15, 676, 707);

            SplashKit.FillRectangle(buttonColor, 813, 695, 150, 40);
            SplashKit.DrawText("ALL IN", textColor, _ranmorFont, 15, 863, 707);

            SplashKit.FillRectangle(buttonColor, 1000, 695, 150, 40);
            SplashKit.DrawText("RAISE", textColor, _ranmorFont, 15, 1051, 707);
        }


        public void DrawShowdownButton()
        {
            int buttonX = 25;
            int buttonY = 120;
            int buttonWidth = 120;
            int buttonHeight = 40;

            if (!_showingPopup)
            {
                // Only show the button when this the showdown state
                if (_gameManager.GetCurrentGameState == PokerHandUIGame.Utilities.GameState.Showdown)
                {
                    if (SplashKit.Button("SHOWDOWN", SplashKit.RectangleFrom(buttonX, buttonY, buttonWidth, buttonHeight)))
                    {
                        _showingPopup = true;
                    }
                }
            }
            else
            {
                // Draw semi-transparent overlay
                SplashKit.FillRectangle(SplashKit.RGBAColor(0, 0, 0, 100), 0, 0, _window.Width, _window.Height);

                // Show the dialog
                _showingPopup = ShowDialog(_window);
            }
        }


        private bool ShowDialog(Window window)
        {
            bool dialogOpen = true;

            // Dialog properties
            int dialogX = 150;
            int dialogY = 70;
            int dialogWidth = 900;
            int dialogHeight = 615;

            // Draw the dialog box
            SplashKit.FillRectangle(Color.LightGray, dialogX, dialogY, dialogWidth, dialogHeight);
            SplashKit.DrawRectangle(Color.Black, dialogX, dialogY, dialogWidth, dialogHeight);

            // Dialog title bar
            SplashKit.FillRectangle(Color.DarkGray, dialogX + 1, dialogY, dialogWidth - 2, 28);
            SplashKit.DrawText("SHOWDOWN BOX", Color.RGBColor(170, 0, 0), dialogX + 11, dialogY + 9);

            // Dialog content
            SplashKit.FillRectangle(Color.RGBColor(195, 195, 195), dialogX + 120, dialogY + 50, dialogWidth - 240, 180);
            SplashKit.FillRectangle(Color.RGBColor(195, 195, 195), dialogX + 19.5, dialogY + 255, 200, 180);
            SplashKit.FillRectangle(Color.RGBColor(195, 195, 195), dialogX + 240, dialogY + 255, 200, 180);
            SplashKit.FillRectangle(Color.RGBColor(195, 195, 195), dialogX + 460, dialogY + 255, 200, 180);
            SplashKit.FillRectangle(Color.RGBColor(195, 195, 195), dialogX + 680.5, dialogY + 255, 200, 180);

            // Drawcards
            ShowdownCards();

            // Draw Winner message
            PrintWinners();

            // Check for click on close button
            if (SplashKit.Button("CLOSE", SplashKit.RectangleFrom(920, 615, 100, 40)))
            {
                dialogOpen = false;
            }
            else if (SplashKit.Button("NEXT MATCH", SplashKit.RectangleFrom(790, 615, 100, 40)))
            {
                dialogOpen = false;
                _isMatchEnded = true;
            }

            return dialogOpen;
        }


        public void ShowdownCards()
        {
            // Draw community cards for showdown
            List<int> communityCardsPosX = new List<int> { 215, 335, 455, 575, 695 };
            _drawCards.DrawCommunityCards(communityCardsPosX, 1, 0.85);


            // Draw human and AIs cards for showdown
            int CardPosX = 97;
            int DistanceX = 0;
            int NamePosX = 235;
            foreach (Player player in _gameManager.GetAllPlayers)
            {
                // Draw AI Name and cards in hand
                SplashKit.DrawText(player.Name.ToUpper(), Color.BlueViolet, _ranmorFont, 20, NamePosX, 318);
                foreach (Card card in player.PlayerHand)
                {
                    _drawCards.DrawCard(card.TakeCardText(), "card", CardPosX + DistanceX, 207, 0.8);
                    CardPosX += 50;
                }

                // Increase for the next player
                DistanceX += 120;
                NamePosX += 221;
            }


            // Set the folded state for better checking
            List<int> foldedPosX = new List<int> { 212, 432, 652, 872 };
            foreach (Player player in _gameManager.GetAllPlayers)
            {
                if (player.IsFolded())
                {
                    // Get the player index for correct fold drawing state
                    int playerIndex = _gameManager.GetAllPlayers.IndexOf(player);

                    // Create a bitmap for the text
                    Bitmap textBitmap = SplashKit.CreateBitmap("FOLDED!", 200, 100);
                    SplashKit.ClearBitmap(textBitmap, Color.RGBAColor(0, 0, 0, 0));

                    SplashKit.DrawTextOnBitmap(textBitmap, "FOLDED!", Color.DarkRed, _erodedFont, 80, 0, 0);

                    Sprite textSprite = SplashKit.CreateSprite(textBitmap);
                    SplashKit.SpriteSetRotation(textSprite, -45f); 
                    SplashKit.DrawSprite(textSprite, foldedPosX.ElementAt(playerIndex), 350);
                }
            }
        }


        public void PrintWinners()
        {
            int mssPosY = 550;
            SplashKit.DrawText("CONGRATULATIONS!!!", Color.Blue, _ranmorFont, 20, 200, 520);
            foreach (string mss in _gameManager.GetWinnerMss)
            {
                SplashKit.DrawText(mss, Color.Blue, _ranmorFont, 20, 200, mssPosY);
                mssPosY += 25;
            }
        }



        // Method to add the message for both console print and UI print
        public void AddMessage(string message)
        {
            _messageLog.Add(message);

            // Keep message log at manageable size
            if (_messageLog.Count > 100)
            {
                _messageLog.RemoveAt(0);
            }

            // Adjust scroll to show latest messages
            _messageScrollOffset = Math.Max(0, _messageLog.Count - _maxMessages);
            Console.WriteLine(message);
        }


        // Draw the message in the UI
        public void DrawMessageLog(int x, int y, int width, int height)
        {
            // Draw background
            SplashKit.FillRectangle(Color.RGBAColor(10, 0, 0, 0.1), x, y, width, height);
            SplashKit.DrawRectangle(Color.LightGray, x, y, width, height);

            // Draw messages
            int messageY = y + 10;
            int startIdx = Math.Max(0, _messageLog.Count - _maxMessages - _messageScrollOffset);
            int endIdx = Math.Min(_messageLog.Count, startIdx + _maxMessages);

            for (int i = startIdx; i < endIdx; i++)
            {
                SplashKit.DrawText(_messageLog[i], Color.White, x + 7, messageY);
                messageY += 13;
            }


            if (_messageLog.Count > _maxMessages)
            {
                _messageScrollOffset = Math.Max(0, _messageScrollOffset - 2);
            }
        }


        // Reset all the things
        public void ResetDrawThings()
        {
            _messageScrollOffset = 0;
            _showingPopup = false;
            _isMatchEnded = false;
            _messageLog = new List<string>();
        }
    }
}
