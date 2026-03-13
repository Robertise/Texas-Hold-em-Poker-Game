using PokerHandUIGame.GameManagement;
using SplashKitSDK;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokerHandUIGame.UIDrawing
{
    public class DrawInfo
    {
        // Fields
        private DrawCards _drawCards;
        private Window _window;

        private bool _showInfo = false;




        // Properties



        // Constructor
        public DrawInfo(Window window, DrawCards drawCards)
        {
            _window = window;
            _drawCards = drawCards;
        }




        // Methods
        public void InfoButton()
        {
            if (!_showInfo)
            {
                if (SplashKit.Button("GAME INFO", SplashKit.RectangleFrom(53, 690, 150, 40)))
                {
                    _showInfo = true;
                }
            }
            else
            {
                // Draw semi-transparent overlay
                SplashKit.FillRectangle(SplashKit.RGBAColor(0, 0, 0, 100), 0, 0, _window.Width, _window.Height);

                // Show the dialog
                _showInfo = ShowInfo();
            }
        }


        private bool ShowInfo()
        {
            bool dialogOpen = true;

            // Dialog properties
            int dialogX = 150;
            int dialogY = 25;
            int dialogWidth = 900;
            int dialogHeight = 660;

            // Draw the dialog box
            SplashKit.FillRectangle(Color.LightGray, dialogX, dialogY, dialogWidth, dialogHeight);
            SplashKit.DrawRectangle(Color.Black, dialogX, dialogY, dialogWidth, dialogHeight);

            // Dialog title bar
            SplashKit.FillRectangle(Color.DarkGray, dialogX + 1, dialogY, dialogWidth - 2, 25);
            SplashKit.DrawText("GAME INFO", Color.RGBColor(170, 0, 0), dialogX + 11, dialogY + 7);

            // Dialog content
            int x = 170;
            int y = 70;
            int width = 420;
            int height = 120;
            // Left side
            for (int i = 0; i < 4; i++)
            {
                SplashKit.FillRectangle(Color.RGBColor(195, 195, 195), x, y, width, height);
                y += 140;
            }

            y = 70;

            // Right side
            for (int i = 0; i < 4; i++)
            {
                SplashKit.FillRectangle(Color.RGBColor(195, 195, 195), x + 440, y, width, height);
                y += 140;
            }

            ShowInfoCards();


            // Check for click on close button
            if (SplashKit.Button("CLOSE", SplashKit.RectangleFrom(165, 625, 860, 35)))
            {
                dialogOpen = false;
            }

            return dialogOpen;
        }

        private void ShowInfoCards()
        {
            int cardPosX = 80;
            int cardPosY = -75;
            SplashKit.DrawText("1. Straight Flush", Color.Blue, 311, cardPosY + 142);
            List<string> straightFlush = new List<string> { "11-S", "10-S", "9-S", "8-S", "7-S" };
            foreach (string card in straightFlush)
            {
                _drawCards.DrawCard(card, "card", cardPosX, cardPosY, 1.2, 66.08f, 94.08f);
                cardPosX += 75;
            }



            cardPosX = 80;
            cardPosY += 140;
            SplashKit.DrawText("2. Four Of A Kind", Color.Blue, 308, cardPosY + 142);
            List<string> fourOfAKind = new List<string> { "13-H", "13-C", "13-D", "13-S" };
            foreach (string card in fourOfAKind)
            { 
                _drawCards.DrawCard(card, "card", cardPosX, cardPosY, 1.2, 66.08f, 94.08f);
                cardPosX += 75;
            }



            cardPosX = 80;
            cardPosY += 140;
            SplashKit.DrawText("3. Full House", Color.Blue, 325, cardPosY + 142);
            List<string> fullHouse = new List<string> { "14-H", "14-C", "14-D", "9-H", "9-C" };
            foreach (string card in fullHouse)
            {
                _drawCards.DrawCard(card, "card", cardPosX, cardPosY, 1.2, 66.08f, 94.08f);
                cardPosX += 75;
            }



            cardPosX = 80;
            cardPosY += 140;
            SplashKit.DrawText("4. Flush", Color.Blue, 345, cardPosY + 142);
            List<string> flush = new List<string> { "11-S", "2-S", "5-S", "14-S", "7-S" };
            foreach (string card in flush)
            {
                _drawCards.DrawCard(card, "card", cardPosX, cardPosY, 1.2, 66.08f, 94.08f);
                cardPosX += 75;
            }


            /////////////////////////////////////////////
            /////////////////////////////////////////////
            

            cardPosX = 520;
            cardPosY = -75;
            SplashKit.DrawText("5. Straight", Color.Blue, 773, cardPosY + 142);
            List<string> straight = new List<string> { "11-H", "10-C", "9-S", "8-S", "7-D" };
            foreach (string card in straight)
            {
                _drawCards.DrawCard(card, "card", cardPosX, cardPosY, 1.2, 66.08f, 94.08f);
                cardPosX += 75;
            }



            cardPosX = 520;
            cardPosY += 140;
            SplashKit.DrawText("6. Three Of A Kind", Color.Blue, 750, cardPosY + 142);
            List<string> threeOfAKind = new List<string> { "13-H", "13-C", "13-D" };
            foreach (string card in threeOfAKind)
            {
                _drawCards.DrawCard(card, "card", cardPosX, cardPosY, 1.2, 66.08f, 94.08f);
                cardPosX += 75;
            }



            cardPosX = 520;
            cardPosY += 140;
            SplashKit.DrawText("7. Two Pair", Color.Blue, 773, cardPosY + 142);
            List<string> twoPair = new List<string> { "14-H", "14-C", "9-D", "9-S" };
            foreach (string card in twoPair)
            {
                _drawCards.DrawCard(card, "card", cardPosX, cardPosY, 1.2, 66.08f, 94.08f);
                cardPosX += 75;
            }



            cardPosX = 520;
            cardPosY += 140;
            SplashKit.DrawText("8. A Pair", Color.Blue, 780, cardPosY + 142);
            List<string> pair = new List<string> { "13-H", "13-C" };
            foreach (string card in pair)
            {
                _drawCards.DrawCard(card, "card", cardPosX, cardPosY, 1.2, 66.08f, 94.08f);
                cardPosX += 75;
            }
        }
    }
}
