using PokerHandUIGame.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokerHandUIGame.Interfaces
{
    public interface IHandEvaluator
    {  
        // Evaluate the hand and return its category (e.g., StraightFlush, FourOfAKind, etc.)
        HandCard EvaluateHand();

        // The kicker values for breaking ties
        List<int> GetKickerValues 
        { 
            get; 
        }

        // The hand evaluation details 
        HandValue HandValues 
        { 
            get; 
        }
    }
}