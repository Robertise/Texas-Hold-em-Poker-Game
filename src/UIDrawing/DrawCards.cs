using PokerHandUIGame.GameManagement;
using SplashKitSDK;
using System;
using System.Collections.Generic;
using System.Linq;

namespace PokerHandUIGame.UIDrawing
{
    public class DrawCards
    {
        // Fields
        private Dictionary<string, (float X, float Y, bool Moving)> _cardPositions; // Track animation per card
        private GameManager _gameManager;
        private CardImageManager _cardImageManager;

        private string _currentAnimatingCard;
        private bool _dealing;
        private int _currentCardIndex = 0;
        private bool _isDealing = false;
        private bool _cardAnimationFinished = false;

        private List<int> _communityCardPositionX = new List<int> { 215, 335, 455, 575, 695 };
        private List<string> _dealtCards;         // Track cards that have been dealt
        private List<float> _dealtCardPositionsX; // Store X positions
        private List<float> _dealtCardPositionsY; // Store Y positions




        // Properties
        public bool IsDealing => _isDealing;
        public int CurrentCardIndex => _currentCardIndex;




        // Constructor
        public DrawCards(Window gameWindow, GameManager gameManager)
        {
            _cardImageManager = new CardImageManager();
            _dealing = false;
            _cardPositions = new Dictionary<string, (float, float, bool)>();

            // Initialize lists for the game
            _dealtCards = new List<string>();
            _dealtCardPositionsX = new List<float>();
            _dealtCardPositionsY = new List<float>();

            _currentAnimatingCard = string.Empty;
            _gameManager = gameManager;
        }




        // Methods

        // Default draw card
        public void DrawCard(string cardName, string cardId, float x, float y, double size = 1, double X = 82.6f, double Y = 117.6f, bool vertical = true)
        {
            Bitmap card = _cardImageManager.GetImage(cardName, cardId);
            if (card != null)
            {
                if (!vertical)
                {
                    X = 117.6f * size;
                    Y = 82.6f * size;
                }

                double scaleX = X / card.Width;
                double scaleY = Y / card.Height;

                SplashKit.DrawBitmap(card, x, y, SplashKit.OptionScaleBmp(scaleX, scaleY));
            }
        }


        // Draw cards for human player
        public bool DrawHandCard(int index)
        {
            int baseX = 428;
            int baseY = 380;
            int spacing = 60;

            int cardPositionX = baseX + index * spacing;
            int cardPositionY = baseY;

            try
            {
                string cardName = _gameManager.HumanHand[index].TakeCardText();
                return DrawCardWithAnimation(cardName, "card", cardPositionX, cardPositionY);
            }
            catch (Exception e)
            {
                Console.WriteLine($"Cannot take the card {_gameManager.HumanHand[index]}");
                return false;
            }
        }


        // Draw cards for AI 
        public bool DrawAICard(int index)
        {
            int baseX = 0;
            int baseY = 0;
            string cardName = "cardBack2";
            float originX = 1070.0f;
            float originY = 20.0f;

            try
            {
                switch (index)
                {
                    case 2:
                        baseX = 1050;
                        baseY = 315;
                        break;

                    case 3:
                        baseX = 565;
                        baseY = 27;
                        cardName = "cardBack";
                        return DrawCardWithAnimation(cardName, "card back", baseX, baseY, originX, originY + 10.0f);

                    case 4:
                        baseX = 27;
                        baseY = 315;
                        break;
                }
                return DrawCardWithAnimation(cardName, "card back", baseX, baseY, originX, originY, 117.6f, 82.6f);
            }
            catch (Exception e)
            {
                Console.WriteLine($"Cannot take the card {_gameManager.HumanHand[index]}");
                return false;
            }
        }


        // Draw community cards
        public void DrawCommunityCards(List<int> positionX = null, int positionY = 150, double size = 1)
        {
            // Position of communitycard
            if (positionX != null)
            {
                _communityCardPositionX = new List<int>(positionX);
            }
            int cardPositionY = positionY;

            List<Card> communityCards = new List<Card>(_gameManager.CommunityCards.GetCards);
            for (int i = 0; i < communityCards.Count; i++)
            {
                try
                {
                    string cardName = communityCards.ElementAt(i).TakeCardText();
                    DrawCard(cardName, "card", _communityCardPositionX.ElementAt(i), cardPositionY, size, 106.2f, 151.2f);
                }
                catch (Exception e)
                {
                    Console.WriteLine($"Cannot take the card {communityCards.ElementAt(i).ToString()}");
                }
            }
        }

        // Draw a deck
        public void DrawCardDeck(float x, float y)
        {
            try
            {
                Bitmap deck = new Bitmap("Deck", "SplashKitUI/Assets/CardExtension/deck.png");

                double scaleX = 80.0f / deck.Width;
                double scaleY = 118.0f / deck.Height;

                SplashKit.DrawBitmap(deck, x, y, SplashKit.OptionScaleBmp(scaleX, scaleY));
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unable to load: {ex.Message}!!");
            }
        }




        ///////////////////////////////////
        /// CARD WITH DEALING ANIMATION ///
        ///////////////////////////////////



        // Draw all cards that have been dealt and completed their animation
        public void DrawDealtCards()
        {
            for (int i = 0; i < _dealtCards.Count; i++)
            {
                if (_dealtCards[i] == "cardBack")
                {
                    DrawCard(_dealtCards[i], "card back", _dealtCardPositionsX[i], _dealtCardPositionsY[i]);
                }
                else if (_dealtCards[i] == "cardBack2")
                {
                    DrawCard(_dealtCards[i], "card back", _dealtCardPositionsX[i], _dealtCardPositionsY[i], 1, 0, 0, false);
                }
                else
                {
                    DrawCard(_dealtCards[i], "card", _dealtCardPositionsX[i], _dealtCardPositionsY[i]);
                }
            }
        }


        public bool DrawCardWithAnimation(
                        string cardName,
                        string cardId,
                        float targetX,
                        float targetY,
                        float originX = 1000.0f,
                        float originY = -170.0f,
                        double X = 0,
                        double Y = 0)
        {
            Bitmap card = _cardImageManager.GetImage(cardName, cardId);
            if (card == null)
            {
                return false;
            }

            double scaleX = X == 0 ? 82.6f / card.Width : X / card.Width;
            double scaleY = Y == 0 ? 117.6f / card.Height : Y / card.Height;

            // If this is a new card or we are starting a new dealing animation
            if (!_cardPositions.ContainsKey(cardName) || _dealing)
            {
                _currentAnimatingCard = cardName;

                _cardPositions[cardName] = (originX, originY, true);
                _dealing = false;
            }

            // Only animate if this is the current animating card
            if (_currentAnimatingCard == cardName)
            {
                float currentX = _cardPositions[cardName].X;
                float currentY = _cardPositions[cardName].Y;
                bool isMoving = _cardPositions[cardName].Moving;

                if (isMoving)
                {
                    float speedFactor = 0.1f;
                    currentX += (targetX - currentX) * speedFactor;
                    currentY += (targetY - currentY) * speedFactor;

                    // Check if the card has reached its final position
                    bool hasReachedPosition = Math.Abs(currentX - targetX) < 2 && Math.Abs(currentY - targetY) < 2;
                    if (hasReachedPosition)
                    {
                        currentX = targetX;
                        currentY = targetY;
                        isMoving = false;
                    }

                    // Update the card's position in the dictionary
                    _cardPositions[cardName] = (currentX, currentY, isMoving);
                }

                // Draw the card at its current position
                SplashKit.DrawBitmap(card, currentX, currentY, SplashKit.OptionScaleBmp(scaleX, scaleY));

                // Return true if the card has finished animating
                return !isMoving;
            }
            return true;
        }


        // Draw cards constantly to make an effect of dealing
        public void DrawHandCardsSequentially(int baseX = 428, int baseY = 380, int spacing = 0, bool humanHand = true)
        {
            if (!_isDealing)
            {
                return;
            }

            if (_currentCardIndex < 5)
            {
                bool currentCardFinished = false;
                if (humanHand && _currentCardIndex < 2)
                {
                    currentCardFinished = DrawHandCard(_currentCardIndex);
                }
                else
                {
                    currentCardFinished = DrawAICard(_currentCardIndex);
                }

                // If the current card has finished animating, move to the next card
                if (currentCardFinished && !_cardAnimationFinished)
                {
                    _cardAnimationFinished = true;

                    string cardName = "";
                    if (humanHand && _currentCardIndex < 2)
                    {
                        cardName = _gameManager.HumanHand[_currentCardIndex].TakeCardText();
                        spacing = 60;
                    }
                    else
                    {
                        cardName = "cardBack2";
                        switch (_currentCardIndex)
                        {
                            case 2:
                                baseX = 1050;
                                baseY = 315;
                                break;

                            case 3:
                                baseX = 565;
                                baseY = 27;
                                cardName = "cardBack";
                                break;

                            case 4:
                                baseX = 27;
                                baseY = 315;
                                break;
                        }
                    }

                    float cardX = baseX + _currentCardIndex * spacing;
                    float cardY = baseY;

                    _dealtCards.Add(cardName);
                    _dealtCardPositionsX.Add(cardX);
                    _dealtCardPositionsY.Add(cardY);

                    _currentCardIndex++;

                    if (_currentCardIndex < 5)
                    {
                        _cardAnimationFinished = false;
                        StartDealing();
                    }
                    else
                    {
                        _isDealing = false;
                    }
                }
            }
        }


        // Setting variables if the we are at the dealing cards
        public void StartDealingCards()
        {
            _isDealing = true;
            _currentCardIndex = 0;
            _cardAnimationFinished = false;
            _dealtCards.Clear();
            _dealtCardPositionsX.Clear();
            _dealtCardPositionsY.Clear();
            StartDealing();
        }


        public void StartDealing()
        {
            _dealing = true;
        }


        public void ResetDrawCards()
        {
            _currentCardIndex = 0;
            _isDealing = false;
            _cardAnimationFinished = false;

            _dealing = false;
            _cardPositions = new Dictionary<string, (float, float, bool)>();

            // Initialize lists for the game
            _dealtCards = new List<string>();
            _dealtCardPositionsX = new List<float>();
            _dealtCardPositionsY = new List<float>();
        }
    }
}