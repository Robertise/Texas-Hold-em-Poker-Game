using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokerHandUIGame.Interfaces
{
    // Factory interface
    public interface ICardFactory
    {
        Card CreateCard(Card.Suit suit, Card.Rank rank);
    }
}

