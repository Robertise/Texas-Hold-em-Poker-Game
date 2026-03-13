using PokerHandUIGame.GameManagement;
using SplashKitSDK;
using System.Collections.Generic;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;


namespace PokerHandUIGame
{
    public class Program
    {
        public static void Main()
        {
            GameController game = new GameController();
            do
            {
                SplashKit.ProcessEvents();
                game.HandleInput();
                game.Draw();


                SplashKit.RefreshScreen();
            } 
            while (game.Quit == false);
        }
    }
}

