using PokerHandUIGame;
using PokerHandUIGame.GameManagement;
using PokerHandUIGame.Interfaces;
using SplashKitSDK;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace PokerHandUIGame.UIDrawing
{
    public class DrawAvatars
    {
        // Fields
        private List<int> _avatarIndex;
        private Dictionary<string, Bitmap> _avatars;




        // Constructor
        public DrawAvatars()
        {
            _avatarIndex = new List<int>();
            _avatars = new Dictionary<string, Bitmap>();
            LoadAvatars();
        }




        // Methods

        // Main draw avatars (for other classes to call)
        public void DrawPlayerAvatars(GameManager gameManager)
        {
            Random rnd = new Random();
            List<string> avatarName = new List<string>();
            for (int i = 1; i < 9; i++)
            {
                avatarName.Add($"Avatar{i}");
            }

            if (_avatarIndex.Count == 0)
            {
                int index = 0;
                for (int i = 0; i < 4; i++)
                {
                    // Prevent the same avatar
                    index = rnd.Next(avatarName.Count);
                    if (_avatarIndex.Contains(index))
                    {
                        i--;
                    }
                    else
                    {
                        _avatarIndex.Add(index);
                    }
                }
            }


            DrawPlayerAvatars(avatarName[_avatarIndex[0]], 820, 105); // D
            SplashKit.DrawText(gameManager.HumanPlayer.Name, Color.White, 527, 659);

            DrawPlayerAvatars(avatarName[_avatarIndex[1]], 312, 355); // R
            SplashKit.DrawText(gameManager.AIPlayers.ElementAt(0).Name, Color.White, 1040, 410);

            DrawPlayerAvatars(avatarName[_avatarIndex[3]], -205, 105); // T
            SplashKit.DrawText(gameManager.AIPlayers.ElementAt(2).Name, Color.White, 532, 155);

            DrawPlayerAvatars(avatarName[_avatarIndex[2]], 315, -150); // L
            SplashKit.DrawText(gameManager.AIPlayers.ElementAt(1).Name, Color.White, 120, 410);

        }


        // Draw avatars
        private void DrawPlayerAvatars(string avatarName, float x, float y, double X = 0, double Y = 0)
        {
            Bitmap avatar = GetAvatars(avatarName);
            if (avatar != null)
            {
                double scaleX = 0;
                double scaleY = 0;
                if (X == 0 && Y == 0)
                {
                    scaleX = 50.0f / avatar.Width;
                    scaleY = 50.0f / avatar.Height;
                }
                else
                {
                    scaleX = X / avatar.Width;
                    scaleY = Y / avatar.Height;
                }

                SplashKit.DrawBitmap(avatar, x, y, SplashKit.OptionScaleBmp(scaleX, scaleY));
            }
        }


        // Get the avatar for drawing
        public Bitmap GetAvatars(string avatarName)
        {
            if (_avatars.ContainsKey(avatarName))
            {
                return _avatars[avatarName];
            }
            else
            {
                Console.WriteLine($"Warning: Card image '{avatarName}' not found.");
                return null;
            }
        }


        // Load avatars from path
        public void LoadAvatars()
        {
            _avatars = new Dictionary<string, Bitmap>();
            string avatarDirectory = "SplashKitUI/Assets/Players";
            string[] avatarFiles = Directory.GetFiles(avatarDirectory, "*.png");

            foreach (string filePath in avatarFiles)
            {
                // Extract the filename (without extension) to use as the key
                string filename = Path.GetFileNameWithoutExtension(filePath);
                string fullPath = Path.Combine(avatarDirectory, Path.GetFileName(filePath));

                try
                {
                    Bitmap avatarBitmap = new Bitmap(filename, fullPath);
                    _avatars.Add(filename, avatarBitmap);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error loading image: {fullPath} - {ex.Message}");
                }
            }
            Console.WriteLine($"Loaded {_avatars.Count} avatar images.");
        }
    }
}
