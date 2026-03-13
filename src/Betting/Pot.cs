using PokerHandUIGame.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace PokerHandUIGame
{
    public class Pot
    {
        // Fields
        private int _potAmount;
        private List<IPlayer> _eligiblePlayers;
        private string _potName;



        // Properties
        public int PotChips     // Get amount of chips in pot
        {
            get
            {
                return _potAmount;
            }

            set
            {
                _potAmount = value;
            }
        }


        // 
        public string GetPotName
        {
            get
            {
                return _potName;
            }
        }


        // Get all players who can win the pot
        public List<IPlayer> GetEligiblePlayers
        {
            get
            {
                return _eligiblePlayers;
            }
        }



        // Constructors
        public Pot(List<IPlayer> eligiblePlayers)  // Base contructor
        {
            _eligiblePlayers = eligiblePlayers;
        }


        public Pot(string potName, int amount)
        {
            _potName = potName;
            _potAmount = amount;
            _eligiblePlayers = new List<IPlayer>();
        }


        public Pot(List<IPlayer> eligiblePlayers, string potName, int amount)
        {
            _eligiblePlayers = eligiblePlayers;
            _potName = potName;
            _potAmount = amount;
        }



        // Methods

        // Add chips to the pot
        public void AddChips(int amount)
        {
            // Avoid adding negative chips
            if (amount > 0)
            {
                _potAmount += amount;
            }
        }


        // Remove chips to the pot
        public void RemoveChips(int amount)
        {
            if ((amount > 0) && ((_potAmount - amount) >= 0))
            {
                // Avoid negative number
                _potAmount -= amount;
            }
        }


        // Transder the chips from a pot to another
        public void TransferChips(Pot pot, int transferAmount)
        {
            pot.AddChips(transferAmount);
            RemoveChips(transferAmount);
        }


        // Add the player who can win the pot
        public void AddEligiblePlayer(IPlayer player)
        {
            _eligiblePlayers.Add(player);
        }


        // Remove the player from eligibility
        public void RemoveEligible(IPlayer player)
        {
            _eligiblePlayers.Remove(player);
        }


        // Check if the player can win the pot
        public bool IsPlayerEligible(IPlayer player)
        {
            if (_eligiblePlayers.Contains(player))
            {
                return true;
            }
            return false;
        }


        // Award the pot to the winner
        public int AwardToWinner(IPlayer winner)
        {
            int winChips = _potAmount;
            winner.TakeChips(winChips);
            RemoveChips(_potAmount);
            return winChips;
        }


        // Splitting the pot when there are multiple winners
        public int AwardToWinners(List<IPlayer> winners)
        {
            double winChips = _potAmount / winners.Count();
            
            // Imagine that the other redundant chips will be taken as a fee for dealer
            winChips = Math.Floor(winChips / 5) * 5;

            foreach (IPlayer winner in winners)
            {
                winner.TakeChips((int)winChips);
            }

            RemoveChips(_potAmount);

            return (int)winChips;
        }


        // Clear pot when finished
        public void ClearPot()
        {
            this.PotChips = 0;
        }
    }
}
