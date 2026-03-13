using PokerHandUIGame.Interfaces;
using PokerHandUIGame.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokerHandUIGame.GameManagement
{
    public class BettingManager
    {
        // Fields
        private List<IPlayer> _players;           // The list of players
        private int _currentBet;                  // The current highest bet
        private List<int> _bets;                  // Track how much each player has bet in the round
        private Pot _mainPot;                     // The main Pot, holds all chips until the end of game
        private List<Pot> _sidePots;              // Used for the All In with different amount, hold the Pot for each player All In - chips
        private List<IPlayer> _trackingPlayers;   // Used to track if the round is completed or not
        private List<string> _actionHistory;
        private bool _isRoundComplete;
        private int _currentPlayerIdx = 0;



        // Properties
        public int MainPotChips => _mainPot.PotChips;
        public int CurrentBet => _currentBet;
        public Pot GetMainPot => _mainPot;
        public List<Pot> GetSidePotList => _sidePots;
        public List<IPlayer> GetPlayerTrackingList => _trackingPlayers;
        public List<string> GetActionHistory => _actionHistory;
        public bool IsRoundComplete => _isRoundComplete;




        // Constructor
        public BettingManager(List<IPlayer> players)
        {
            ResetBettingManager(players);
        }




        // Methods

        // Intialize method
        public void InitializeBettingManager(List<IPlayer> players)
        {
            _players = new List<IPlayer>(players);
            _trackingPlayers = new List<IPlayer>(players);

            // Initialize the contribution for each player at the start as 0
            _bets = new int[players.Count].ToList();

            _currentBet = 0;
            _actionHistory = new List<string>();
        }


        public void ProcessBettingAction(IPlayer player, BettingAction action, int amount, int playerBlindAmount)
        {
            int playerIndex = _players.IndexOf(player);

            // Get the player's current contribution in this round (the chips already bet)
            int playerCurrentContribution = _bets[playerIndex];


            string playerAction = "";
            switch (action)
            {
                case BettingAction.Call:
                    // Calculate how much more the player needs to contribute
                    int callAmount = _currentBet - playerCurrentContribution;

                    if (player.Chips >= callAmount)
                    {
                        // Update the player's bet in the tracking list
                        _bets[_players.IndexOf(player)] += callAmount;

                        _mainPot.AddChips(callAmount);

                        // Subtract the player chips with the calling amount
                        player.Bet(callAmount);
                        playerAction = $"{player.Name} call: {callAmount} chips!";
                    }
                    else if (player.Chips > 0)
                    {
                        // The player is not enough chips to call
                        Console.WriteLine($"{player.Name}: going to all in...");
                        goto case BettingAction.AllIn; // Redirect to the all in state
                    }

                    // Because the player called, we should remove them from the tracking list
                    _trackingPlayers.Remove(player);

                    break;


                case BettingAction.Raise:
                    if (player.Chips > amount)
                    {
                        _bets[_players.IndexOf(player)] = amount;

                        if (amount > _currentBet)
                        {
                            _currentBet = amount;
                        }

                        _mainPot.AddChips(amount);

                        player.Bet(amount);
                        playerAction = $"{player.Name} raise: {amount} chips!";
                    }
                    else if (player.Chips <= amount && player.Chips > 0)
                    {
                        Console.WriteLine($"{player.Name}: going to all in...");
                        goto case BettingAction.AllIn;
                    }

                    // Because the player raise, we should intialize this list again with all active players
                    _trackingPlayers.Clear();
                    foreach (Player p in _players)
                    {
                        // Since folded and all in players are not able to bet, so they need to be out of the list
                        if (!p.IsFolded() && !p.IsAllIn())
                        {
                            _trackingPlayers.Add(p);
                        }
                    }

                    // Except the raiser because he already done the betting
                    _trackingPlayers.Remove(player);

                    break;


                case BettingAction.AllIn:
                    int allInAmount = player.Chips;
                    int totalContribution = playerCurrentContribution + allInAmount;

                    _bets[_players.IndexOf(player)] = totalContribution;

                    _mainPot.AddChips(allInAmount);

                    // Set player as all-in before processing side pots
                    player.Bet(allInAmount);
                    player.AllInState();

                    // Recalculate side pots based on all current all-in players
                    CalculateSidePots(playerBlindAmount);

                    if (totalContribution > _currentBet)
                    {
                        _currentBet = totalContribution;
                    }

                    playerAction = $"{player.Name} all in: {allInAmount} chips!";

                    // Similar to the tracking list in the raise
                    _trackingPlayers.Clear();
                    foreach (Player p in _players)
                    {
                        if (!p.IsFolded() && !p.IsAllIn())
                        {
                            _trackingPlayers.Add(p);
                        }
                    }

                    if (_trackingPlayers.Count == 0)
                    {
                        _isRoundComplete = true;
                    }
                    break;


                case BettingAction.Fold:
                    player.SetFolded(true);
                    playerAction = $"{player.Name} fold!";
                    _trackingPlayers.Remove(player);    // Because the player folded, we should remove them from the tracking list
                    break;


                case BettingAction.Check:
                    playerAction = $"{player.Name} check!";
                    _trackingPlayers.Remove(player);    // Because the player checked, we should remove them from the tracking list
                    break;
            }

            if (!string.IsNullOrEmpty(playerAction))
            {
                Console.ForegroundColor = ConsoleColor.DarkYellow;
                Console.WriteLine(playerAction);
                Console.ResetColor();
                _actionHistory.Add(playerAction);
            }


            if (IsBettingRoundComplete())              // Reset before starts a new round
            {
                _isRoundComplete = true;
                InitializeBettingManager(_players);
            }
        }

        // Build all side pots based on current players state
        public void CalculateSidePots(int playerBlindAmount)
        {
            // Sort players by the amount they have bet, ascending order
            List<IPlayer> activePlayers = _players.Where(p => p.IsAllIn() || !p.IsFolded()).OrderBy(p => p.TotalBet).ToList();

            int remainingPot = _players.Sum(p => p.TotalBet); // Sum of all contributions
            int lastBet = playerBlindAmount;
            int potIndex = 0;
            _sidePots.Clear();
            _mainPot.PotChips = 0;


            while (activePlayers.Count > 0 && remainingPot > 0)
            {
                int currentMinBet = activePlayers.First().TotalBet; // Smallest bet remaining
                int potAmount = (currentMinBet - lastBet) * activePlayers.Count;

                if (potAmount > remainingPot)
                {
                    potAmount = remainingPot;       // Avoid exceeding the total pot
                }

                if (_mainPot.PotChips == 0)
                {
                    _mainPot.PotChips = potAmount;  // First bet + blinds included
                }
                else
                {
                    Pot newSidePot = new Pot(activePlayers, $"Side Pot {potIndex + 1}", potAmount);
                    _sidePots.Add(newSidePot);
                    potIndex++;
                }

                remainingPot -= potAmount;
                lastBet = currentMinBet;

                // Remove players who have fully contributed to their total bet
                activePlayers = activePlayers.Where(p => p.TotalBet > lastBet).ToList();
            }

            // If any remaining chips exist, add them to the last side pot
            if (remainingPot > 0 && _sidePots.Any())
            {
                _sidePots[_sidePots.Count - 1].PotChips += remainingPot;
            }
        }





        // Set the bet amount for the players if they are already have contribution in the blind amount
        public void BlindBet(IPlayer player, int playerBlindAmount)
        {
            if (playerBlindAmount > 0)
            {
                int playerIndex = _players.IndexOf(player);
                _bets[playerIndex] = playerBlindAmount;
            }
        }


        public bool IsBettingRoundComplete()
        {
            // If the list is empty, that means all players are done for the betting processs
            if (_trackingPlayers.Count() == 0)
            {
                return true;
            }

            // Double check if there are still folded or all in player in the tracking list
            List<IPlayer> inactivePlayers = new List<IPlayer>(_trackingPlayers);
            foreach (IPlayer player in inactivePlayers)
            {
                if (player.IsFolded() || player.IsAllIn())
                {
                    _trackingPlayers.Remove(player);
                }
            }
            return false;
        }


        public void ResetTrackingList()
        {
            // Reset the round complete
            _isRoundComplete = false;
            // Reset the tracking list with all players who haven't folded or gone all-in
            _trackingPlayers.Clear();
            foreach (Player p in _players)
            {
                if (!p.IsFolded() && !p.IsAllIn())
                {
                    _trackingPlayers.Add(p);
                }
            }
        }


        public void ResetBettingManager(List<IPlayer> players)
        {
            _players = new List<IPlayer>(players);
            _trackingPlayers = new List<IPlayer>(players);

            _mainPot = new Pot(players, "Main Pot", 0);
            _sidePots = new List<Pot>();

            // Initialize the contribution for each player at the start as 0
            _bets = new int[players.Count].ToList();

            _currentBet = 0;
            _actionHistory = new List<string>();

            _isRoundComplete = false;
        }


        // Set the current bet
        public void SetCurrentBet(int amount)
        {
            _currentBet = amount;
        }


        public IPlayer GetCurrentPlayer()
        {
            if (_trackingPlayers.Count == 0)
                return null;

            if (_currentPlayerIdx >= _trackingPlayers.Count)
                _currentPlayerIdx = 0;

            return _trackingPlayers[_currentPlayerIdx];
        }

        public void MoveToNextPlayer()
        {
            List<string> allInPlayers = new List<string>();
            foreach (Player p in _players)
            {
                if (p.IsAllIn())
                {
                    allInPlayers.Add(p.Name);
                }
            }

            // Move to next active player
            do
            {
                _currentPlayerIdx = (_currentPlayerIdx + 1) % _trackingPlayers.Count;

                // Break if we've gone full circle (meaning round is complete)
                if (_currentPlayerIdx == 0)
                {
                    break;
                }

            } while (_trackingPlayers[_currentPlayerIdx].IsFolded() || allInPlayers.Contains(_trackingPlayers[_currentPlayerIdx].Name));
        }
    }
}
