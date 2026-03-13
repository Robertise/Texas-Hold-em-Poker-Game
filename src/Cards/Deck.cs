using PokerHandUIGame.Cards;
using PokerHandUIGame.Cards.Factories;
using PokerHandUIGame.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Security;
using System.Text;
using System.Threading.Tasks;

namespace PokerHandUIGame
{
    public class Deck : CardCollection
    {
        // Fields
        private readonly ICardFactory _cardFactory;



        // Properties



        // Constructor
        public Deck(ICardFactory cardFactory)
        {
            _cardFactory = cardFactory;
            // Create 52 slots card
            _cards = new List<Card>(52);
            StandardDeck();
        }

        // Default constructor that uses StandardCardFactory
        public Deck() : this(new StandardCardFactory())
        {

        }



        // Methods

        // Create a standard deck with 52 cards, 13 cards for each suit
        public void StandardDeck()
        {
            foreach (Card.Suit s in Enum.GetValues(typeof(Card.Suit)))
            {
                foreach (Card.Rank r in Enum.GetValues(typeof(Card.Rank)))
                {
                    _cards.Add(_cardFactory.CreateCard(s, r));
                }
            }
            Shuffle();
        }


        // Reset Deck
        public void ResetDeck()
        {
            _cards.Clear();
            StandardDeck();
        }



        // Draw Card
        public List<Card> DrawCard(int numOfCards)
        {
            List<Card> cards = new List<Card>();
            if (_cards.Count < numOfCards)
            {
                return null;
            }
            for (int i = 0; i < numOfCards; i++)
            {
                // Check if the deck is not empty for drawing a card
                if (_cards.Count > 0)
                {
                    // Take the top card (the last index) and remove it from the deck
                    Card card = _cards[^1];
                    _cards.RemoveAt(_cards.Count - 1);
                    cards.Add(card);
                }
            }
            return cards;
        }


        // Remove the top card
        public void RemoveCard(int numOfCards = 1)
        {
            for (int i = 0; i < numOfCards; i++)
            {
                _cards.RemoveAt(_cards.Count - 1);
            }
        }
    }
}
