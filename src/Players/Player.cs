using PokerHandUIGame.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokerHandUIGame
{
    public abstract class Player : IPlayer
    {
        // Fields
        protected bool _folded = false;
        protected bool _allin = false;



        // Property
        public string Name
        {
            get;
            protected set;
        }

        public int Chips
        {
            get;
            protected set;
        }

        public List<Card> PlayerHand
        {
            get;
            protected set;
        }

        public int TotalBet 
        {
            get; 
            protected set; 
        }



        // Constructor
        public Player(string name, int startingChips)
        {
            Name = name;
            Chips = startingChips;
            PlayerHand = new List<Card>();
        }



        // Methods
        public virtual void Bet(int amount)
        {
            if (amount > Chips)
            {
                amount = Chips; // Force all-in if betting more than available
                _allin = true;
            }

            Chips -= amount;
            TotalBet += amount; // Update total bet amount
        }

        public virtual void TakeChips(int amount)
        {
            Chips += amount;
        }

        public virtual void SetFolded(bool param)
        {
            this._folded = param;
        }

        public virtual void SetAllIn(bool param)
        {
            this._allin = param;
        }

        public virtual bool IsFolded()
        {
            return _folded;
        }

        public void AllInState()
        {
            _allin = true;
        }

        public virtual bool IsAllIn()
        {
            return _allin;
        }

        public virtual void SetCards(List<Card> hand)
        {
            PlayerHand = hand;
            TotalBet = 0;
        }
    }
}
