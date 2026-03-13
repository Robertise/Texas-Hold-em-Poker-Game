using PokerHandUIGame.UIDrawing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokerHandUIGame.Cards
{
    public abstract class CardCollection
    {
        // Fields
        protected List<Card> _cards;



        // Properties
        public List<Card> GetCards
        {
            get
            {
                return _cards;
            }
        }

        public int Count
        {
            get
            {
                return _cards.Count;
            }
        }

        // Return true if the collection is empty
        public bool IsEmpty
        {
            get
            {
                if (_cards.Count == 0)
                {
                    return true;
                }
                return false;
            }
        }



        // Constructor
        public CardCollection()
        {
            _cards = new List<Card>();
        }



        // Methods
        public void AddCard(Card card)
        {
            _cards.Add(card);
        }


        // Add mult cards
        public void AddCards(List<Card> cards)
        {
            foreach (Card card in cards)
            {
                _cards.Add(card);
            }
        }


        // Clear the collection
        public void Clear()
        {
            _cards.Clear();
        }


        // Check if a specific card exist
        public bool Contains(Card card)
        {
            if (_cards.Contains(card))
            {
                return true;
            }
            return false;
        }


        // Randomize the card order
        public void Shuffle()
        {
            Random rnd = new Random();
            int n = _cards.Count;
            while (n > 1)                 // The loop swaps the position of a random card and the card at index n,
            {                             // and repeats it untill reaches 1
                n--;
                int k = rnd.Next(n + 1);  // Intialize a random position (index) named k
                Card value = _cards[k];   // Store it to value
                _cards[k] = _cards[n];
                _cards[n] = value;        // Move the current card to position at index k
            }
        }

        public void DisplayCards()
        {
            foreach (Card card in _cards)
            {
                Console.Write(DrawingSuit.DrawCardSuit(card));
            }
            Console.ResetColor();
            Console.Write("\n");
        }
    }
}
