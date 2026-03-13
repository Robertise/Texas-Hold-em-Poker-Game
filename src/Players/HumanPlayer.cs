using PokerHandUIGame.GameManagement;
using PokerHandUIGame.Players;
using PokerHandUIGame.Utilities;
using SplashKitSDK;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml.Linq;
using static System.Collections.Specialized.BitVector32;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace PokerHandUIGame
{
    public class HumanPlayer : Player
    {
        // Fields
        private bool _isPlayerTurn = false;
        private bool _isRaising = false;




        // Property
        public bool IsPlayerTurn
        {
            get
            {
                return _isPlayerTurn;
            }

            set
            {
                _isPlayerTurn = value;
            }
        }




        // Constructor
        public HumanPlayer(string name, int startingChips, List<Card> handCards) : base(name, startingChips)
        {
            PlayerHand = handCards;
        }



        // Methods
        public PlayerDecision HandlePlayerActions(int currentBet, int playerBlindAmount, int potAmount)
        {
            // Allow player to make decisions only on their turn

            // FOLD
            if (SplashKit.Button("FOLD", SplashKit.RectangleFrom(243, 690, 150, 40)))
            {
                _isPlayerTurn = false;
                return new PlayerDecision(BettingAction.Fold, 0);
            }

            // CALL
            else if (SplashKit.Button("CALL", SplashKit.RectangleFrom(430, 690, 150, 40)))
            {
                _isPlayerTurn = false;

                BettingAction action = BettingAction.Call;
                int callChips = 0;

                if ((currentBet - playerBlindAmount) == 0)
                {
                    action = BettingAction.Check;
                }
                else if (playerBlindAmount > 0)
                {
                    callChips = (currentBet - playerBlindAmount);
                }
                else
                {
                    callChips = currentBet;
                }
                return new PlayerDecision(action, callChips);
            }

            // CHECK
            else if (SplashKit.Button("CHECK", SplashKit.RectangleFrom(620, 690, 150, 40)))
            {
                _isPlayerTurn = false;
                if (currentBet > 0)
                {
                    return new PlayerDecision(BettingAction.Call, currentBet);
                }
                return new PlayerDecision(BettingAction.Check, 0);
            }

            // ALL IN
            else if (SplashKit.Button("ALL IN", SplashKit.RectangleFrom(807, 690, 150, 40)))
            {
                _isPlayerTurn = false;
                return new PlayerDecision(BettingAction.AllIn, Chips);
            }

            // RAISE
            else if (SplashKit.Button("RAISE", SplashKit.RectangleFrom(994, 690, 150, 40)))
            {
                _isRaising = true;
            }

            if (_isRaising)
            {
                if (SplashKit.Button("100", SplashKit.RectangleFrom(994, 640, 65, 30)))
                {
                    _isPlayerTurn = false;
                    _isRaising = false;
                    return new PlayerDecision(BettingAction.Raise, currentBet + 100);
                }
                else if (SplashKit.Button("200", SplashKit.RectangleFrom(1079, 640, 65, 30)))
                {
                    _isPlayerTurn = false;
                    _isRaising = false;
                    return new PlayerDecision(BettingAction.Raise, currentBet + 200);
                }
                else if (SplashKit.Button("400", SplashKit.RectangleFrom(1079, 590, 65, 30)))
                {
                    _isPlayerTurn = false;
                    _isRaising = false;
                    return new PlayerDecision(BettingAction.Raise, currentBet + 400);
                }
                else if (SplashKit.Button("1/2 POT", SplashKit.RectangleFrom(994, 590, 65, 30)))
                {
                    int raiseAmount = potAmount / 2;
                    _isPlayerTurn = false;
                    _isRaising = false;
                    return new PlayerDecision(BettingAction.Raise, currentBet + raiseAmount);
                }
            }

            return null;
        }
    }
}
