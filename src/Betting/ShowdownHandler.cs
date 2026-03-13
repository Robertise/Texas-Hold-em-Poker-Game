using PokerHandUIGame.Cards;
using PokerHandUIGame.Interfaces;
using PokerHandUIGame.Players;
using PokerHandUIGame.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace PokerHandUIGame.Betting
{
    public class ShowdownHandler
    {
        // Field
        private readonly CommunityCards _communityCards;


        

        // Constructor
        public ShowdownHandler(CommunityCards communityCards)
        {
            _communityCards = communityCards;
        }



        // Methods
        public List<string> HandleShowdown(List<IPlayer> players, List<Hand> hands, Pot mainPot, List<Pot> sidePots)
        {
            List<string> winnerMessages = new List<string>();

            // Showdown display
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n---------------------------");
            Console.WriteLine("---------SHOWDOWN!---------");
            Console.WriteLine("---------------------------\n");
            Console.ResetColor();

            // Display all player cards
            foreach (Player player in players)
            {
                if (!player.IsFolded())
                {
                    Console.WriteLine($"{player.Name}'s hand:");
                    Hand playerHand = hands.FirstOrDefault(h => h.GetCards == player.PlayerHand);
                    if (playerHand != null)
                    {
                        playerHand.DisplayCards();
                    }
                    else
                    {
                        // Fallback display
                        foreach (Card card in player.PlayerHand)
                        {
                            Console.WriteLine($"{card.MyRank} of {card.MySuit}");
                        }
                    }
                    Console.WriteLine();
                }
            }

            Console.WriteLine("Community cards:");
            _communityCards.DisplayCards();

            // Determine winners
            Console.WriteLine($"\nMain Pot has {mainPot.PotChips} chips");
            foreach (Pot sidePot in sidePots)
            {
                Console.WriteLine($"Side Pot {sidePots.IndexOf(sidePot) + 1}: {sidePot.PotChips} chips");
            }

            List<IPlayer> activePlayers = players.Where(p => !p.IsFolded()).ToList();
            PotDistributor determineWinners = new PotDistributor();
            winnerMessages = determineWinners.PotsWinner(_communityCards.GetCards, mainPot, sidePots);

            foreach (string message in winnerMessages)
            {
                Console.WriteLine(message);
            }

            return winnerMessages;
        }
    }
}