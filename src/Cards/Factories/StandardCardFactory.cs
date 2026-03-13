using PokerHandUIGame.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokerHandUIGame.Cards.Factories
{
    public class StandardCardFactory : ICardFactory
    {
        public Card CreateCard(Card.Suit suit, Card.Rank rank)
        {
            return new Card
            {
                MySuit = suit,
                MyRank = rank
            };
        }
    }
}
