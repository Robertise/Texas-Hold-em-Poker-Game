using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using static PokerHandUIGame.Card;

namespace PokerHandUIGame.Hands
{
    public class HandSorter
    {
        // Sorting hand by rank from the low to high (default)
        public List<Card> SortByRankAscending(List<Card> hand)
        {
            return hand.OrderBy(card => (int)card.MyRank).ToList();
        }

        // Sorting hand by rank from the high to low
        public List<Card> SortByRankDescending(List<Card> hand)
        {
            return hand.OrderByDescending(card => (int)card.MyRank).ToList();
        }

        // Sorting hand by suit from hearts to spades
        public List<Card> SortBySuit(List<Card> hand)
        {
            return hand.OrderBy(card => (int)card.MySuit).ToList();
        }
    }
}
