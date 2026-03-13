using SplashKitSDK;
using System;
using System.Collections.Generic;
using System.IO;

namespace PokerHandUIGame.UIDrawing
{
    public class CardImageManager
    {
        // Fields
        private Dictionary<string, Bitmap> _cards;
        private Dictionary<string, Bitmap> _cardsBack;




        // Constructor
        public CardImageManager()
        {
            LoadCardImage();
            LoadCardBack();
        }




        // Get the image by its identifier
        public Bitmap GetImage(string imageName, string imageId)
        {
            Dictionary<string, Bitmap> images = new Dictionary<string, Bitmap>();
            switch (imageId.ToLower())
            {
                case "card":
                    images = new Dictionary<string, Bitmap>(_cards);
                    break;

                case "card back":
                    images = new Dictionary<string, Bitmap>(_cardsBack);
                    break;
            }

            if (images.ContainsKey(imageName))
            {
                return images[imageName];
            }
            else
            {
                Console.WriteLine($"Warning: Card image '{imageName}' not found.");
                return null;
            }
        }


        // Load card from path
        private void LoadCardImage()
        {
            _cards = new Dictionary<string, Bitmap>();
            string cardsDirectory = "SplashKitUI/Assets/Cards";     // Path to cards folder
            string[] imageFiles = Directory.GetFiles(cardsDirectory, "*.png");

            foreach (string filePath in imageFiles)
            {
                // Extract the filename (without extension) to use as the key
                string filename = Path.GetFileNameWithoutExtension(filePath);
                string fullPath = Path.Combine(cardsDirectory, Path.GetFileName(filePath));

                try
                {
                    Bitmap cardBitmap = new Bitmap(filename, fullPath);
                    _cards.Add(filename, cardBitmap);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error loading image: {fullPath} - {ex.Message}");
                }
            }
            Console.WriteLine($"Loaded {_cards.Count} card images.");
        }


        // Load the back of the card
        private void LoadCardBack()
        {
            _cardsBack = new Dictionary<string, Bitmap>();
            string cardsDirectory = "SplashKitUI/Assets/CardExtension";     // Path to cards folder
            string[] imageFiles = Directory.GetFiles(cardsDirectory, "*.png");

            foreach (string filePath in imageFiles)
            {
                // Extract the filename (without extension) to use as the key
                string filename = Path.GetFileNameWithoutExtension(filePath);
                string fullPath = Path.Combine(cardsDirectory, Path.GetFileName(filePath));

                try
                {
                    Bitmap cardBitmap = new Bitmap(filename, fullPath);
                    _cardsBack.Add(filename, cardBitmap);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error loading image: {fullPath} - {ex.Message}");
                }
            }
            Console.WriteLine($"Loaded {_cardsBack.Count} card images.");
        }
    }
}