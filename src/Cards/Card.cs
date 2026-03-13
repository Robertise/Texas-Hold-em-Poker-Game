using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokerHandUIGame
{
    public class Card
    {
        // Enum Suit
        public enum Suit
        {
            Hearts,
            Diamonds,
            Clubs,
            Spades
        }



        // Enum Rank
        public enum Rank
        {
            Two = 2,
            Three,
            Four,
            Five,
            Six,
            Seven,
            Eight,
            Nine,
            Ten,
            Jack,
            Queen,
            King,
            Ace
        }



        // Fields
        private Suit _suit;
        private Rank _rank;


        // Properties
        public Suit MySuit
        {
            get
            {
                return _suit; 
            }

            set
            {
                _suit = value;
            }
        }

        public Rank MyRank
        {
            get
            {
                return _rank;
            }

            set
            {
                _rank = value;
            }
        }



        // Constructor
        // Constructor that takes suit and rank
        public Card(Suit suit, Rank rank)
        {
            _suit = suit;
            _rank = rank;
        }


        public Card()
        {

        }



        // Methods

        // Setting the value of the face cards and ace card
        public string GetRankDisplay()
        {
            switch (MyRank)
            {
                case Rank.Jack:
                    return "J";
                case Rank.Queen:
                    return "Q";
                case Rank.King:
                    return "K";
                case Rank.Ace:
                    return "A";
                default:
                    return ((int)MyRank).ToString();
            }
        }

        public override string ToString()
        {
            return $"{MyRank} of {MySuit}";
        }

        public char FirstLetterSuit(Suit suit)
        {
            // Convert the enum value to string and get the first character in lowercase
            return suit.ToString().ToUpper()[0];
        }


        public string TakeCardText()
        {
            string cardText = $"{(int)MyRank}-{FirstLetterSuit(MySuit)}";
            return cardText;
        }
    }
}
