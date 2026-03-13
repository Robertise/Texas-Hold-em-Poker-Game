using PokerHandUIGame.Cards;
using PokerHandUIGame.Hands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace PokerHandUIGame
{
    public class Hand : CardCollection
    {
        // Constructors
        public Hand(Deck deck)
        {
            // Create a hand of 2 cards when initialize
            DrawInitialHand(deck, 2);
        }

        public Hand() : base()
        {

        }



        // Methods

        // Draw the intial hand with 2 cards
        private List<Card> DrawInitialHand(Deck deck, int numOfCards)
        {
            // Clear if there are any existing cards
            Clear();

            List<Card> drawnCards = deck.DrawCard(numOfCards);
            if (drawnCards != null)
            {
                // Add the drawn card to the Card Collection
                foreach (Card card in drawnCards)
                {
                    AddCard(card);
                }
            }
            return _cards;
        }


        public HandCard GetBestHandType(List<Card> communityCards)
        {
            HandEvaluator evaluator = new HandEvaluator(_cards, communityCards);
            return evaluator.EvaluateHand();
        }

        public int GetScore(List<Card> communityCards)
        {
            HandEvaluator totalScore = new HandEvaluator(_cards, communityCards);
            totalScore.EvaluateHand();
            return totalScore.HandValues.HandScore;
        }


        // Sort hand by suit
        public List<Card> HandSortBySuit()
        {
            HandSorter hand = new HandSorter();
            _cards = hand.SortBySuit(_cards);
            return _cards;
        }


        // Sort hand by rank (default)
        public List<Card> HandSortByRankAscending()
        {
            HandSorter hand = new HandSorter();
            _cards = hand.SortByRankAscending(_cards);
            return _cards;
        }

        // Sort hand by rank (descending)
        public List<Card> HandSortByRankDescending()
        {
            HandSorter hand = new HandSorter();
            _cards = hand.SortByRankDescending(_cards);
            return _cards;
        }

        // Reset hand with new cards
        public void ResetHand(Deck deck)
        {
            _cards.Clear();
            DrawInitialHand(deck, 2);
        }
    }
}