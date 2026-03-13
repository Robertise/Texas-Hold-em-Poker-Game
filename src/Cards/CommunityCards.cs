using PokerHandUIGame.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace PokerHandUIGame.Cards
{
    public class CommunityCards : CardCollection
    {
        // Constructor
        public CommunityCards() : base()
        {

        }



        // Methods

        // The dealer burns (discards) one card.
        // Then, three community cards are dealt face-up on the table. This is called "the flop."
        private GameState DealFlop(Deck deck)
        {
            deck.RemoveCard(1);
            List<Card> communityCards = deck.DrawCard(3);
            if (communityCards != null) 
            {
                AddCards(communityCards);
            }
            return GameState.Flop;
        }


        // The dealer burns another card.
        // Then, a fourth community card is dealt face-up. This is called "the turn."
        private GameState DealTurn(Deck deck)
        {
            deck.RemoveCard(1);
            List<Card> communityCards = deck.DrawCard(1);
            if (communityCards != null) 
            {
                AddCards(communityCards);
            }
            return GameState.Turn;
        }


        // The dealer burns one more card.
        // Then, a fifth and final community card is dealt face-up.This is called "the river."
        private GameState DealRiver(Deck deck)
        {
            deck.RemoveCard(1);
            List<Card> communityCards = deck.DrawCard(1);
            if (communityCards != null) 
            {
                AddCards(communityCards);
            }
            return GameState.River;
        }

        // Method to automatically draw community cards 
        public GameState Dealer(Deck deck, GameState currentState = GameState.NotStarted)
        {
            if (currentState == GameState.PreFlop && _cards.Count == 0)
            {
                return DealFlop(deck);
            }
            else if (currentState == GameState.Flop && _cards.Count == 3)
            {
                return DealTurn(deck);
            }
            else if (currentState == GameState.Turn && _cards.Count == 4)
            {
                return DealRiver(deck);
            }
            return currentState; // Return current game state if no changes
        }
    }
}
