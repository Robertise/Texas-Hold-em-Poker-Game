using PokerHandUIGame.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokerHandUIGame.Players
{
    public class PlayerDecision
    {
        public BettingAction Action
        {
            get;
        }

        public int Amount
        {
            get;
        }


        public PlayerDecision(BettingAction action, int amount)
        {
            Action = action;
            Amount = amount;
        }
    }
}
