using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokerHandUIGame.UIDrawing
{
    //                                                           //
    //     THIS CLASS IS ONLY USED FOR THE CONSOLE POKER GAME    //
    //                                                           //

    public class DrawingSuit
    {       
        public static string DrawCardSuit(Card card)
        {
            string cardSuit = "";
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            switch (card.MySuit)
            {
                // Need to install the NuGet Package: System.Text.Encoding.CodePages
                case (Card.Suit.Hearts):
                    cardSuit = "\u2665";
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;

                case (Card.Suit.Diamonds):
                    cardSuit = "\u2666";
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;

                case (Card.Suit.Clubs):
                    cardSuit = "\u2663";
                    Console.ForegroundColor = ConsoleColor.Blue;
                    break;

                case (Card.Suit.Spades):
                    cardSuit = "\u2660";
                    Console.ForegroundColor = ConsoleColor.Blue;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.White;
                    break;
            }


            // Display the suit along with the rank
            string cardText = $"{card.GetRankDisplay()} {cardSuit}   ";
            return cardText;
        }
    }
}
