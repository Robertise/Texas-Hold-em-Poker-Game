using PokerHandUIGame.Interfaces;
using PokerHandUIGame.Utilities;
using System.Collections.Generic;

namespace PokerHandUIGame.Betting
{
    public class PlayerTracker
    {
        // Fields
        // Player status tracking
        private List<string> _folded;
        private List<string> _allIn;
        private List<string> _winnerMessages;




        // Properties
        public List<string> FoldedPlayers => _folded;
        public List<string> AllInPlayers => _allIn;
        public List<string> WinnerMessages
        {
            get => _winnerMessages;
            set => _winnerMessages = value;
        }



        
        // Constructor
        public PlayerTracker()
        {
            _folded = new List<string>();
            _allIn = new List<string>();
            _winnerMessages = new List<string>();
        }




        // Methods
        public void TrackPlayerAction(IPlayer player, BettingAction action, int amount)
        {
            // Track folded players
            if (action == BettingAction.Fold && !_folded.Contains(player.Name))
            {
                player.SetFolded(true);
                _folded.Add(player.Name);
            }

            // Track all-in players
            bool isAllIn = action == BettingAction.AllIn ||
                          action == BettingAction.Call && amount >= player.Chips ||
                          action == BettingAction.Raise && amount >= player.Chips;

            if (isAllIn && !_allIn.Contains(player.Name))
            {
                _allIn.Add(player.Name);
            }
        }

        public void Reset()
        {
            _folded.Clear();
            _allIn.Clear();
            _winnerMessages.Clear();
        }
    }
}