using PokerHandUIGame.Interfaces;
using PokerHandUIGame.Players;
using PokerHandUIGame.Utilities;
using System;

namespace PokerHandUIGame.Betting
{
    public class BlindManager
    {
        // Fields
        private int _smallBlind;
        private int _bigBlind;
        private int _dealerPosition;
        private int _smallBlindPosition;
        private int _bigBlindPosition;
        private int _playerCount;




        // Properties
        public int PlayerCount
        {
            get
            {
                return _playerCount;
            }

            set
            {
                _playerCount = value;
            }
        }
        public int SmallBlindAmount => _smallBlind;
        public int BigBlindAmount => _bigBlind;




        // Constructor
        public BlindManager(int smallBlind, int bigBlind, int playerCount)
        {
            _smallBlind = smallBlind;
            _bigBlind = bigBlind;
            _playerCount = playerCount;

            // Initialize positions
            _dealerPosition = 0;
            _smallBlindPosition = 1;
            _bigBlindPosition = 2;
        }




        // Methods
        public (int DealerPosition, int SmallBlindPosition, int BigBlindPosition) GetBlindPositions()
        {
            return (_dealerPosition, _smallBlindPosition, _bigBlindPosition);
        }

        public void RotatePositions(int roundCount)
        {
            int blindRound = roundCount % _playerCount;

            if (_playerCount > 2)
            {
                // Rotate dealer button
                _dealerPosition = blindRound;

                // Rotate small blind position
                _smallBlindPosition = (blindRound + 1) % _playerCount;

                // Rotate big blind position
                _bigBlindPosition = (blindRound + 2) % _playerCount;
            }
            else if (_playerCount == 2)
            {
                _dealerPosition = blindRound;
                _smallBlindPosition = blindRound;
                _bigBlindPosition = (blindRound + 1) % _playerCount;
            }
        }

        public int GetPlayerBlindAmount(List<IPlayer> players, IPlayer player, GameState currentGameState)
        {
            // Check if there is a blind amount for this player
            int playerBlindAmount = 0;
            IPlayer smallBlindPlayer = players[_smallBlindPosition];
            IPlayer bigBlindPlayer = players[_bigBlindPosition];
            // Only apply for the pre flop
            if (player == smallBlindPlayer && currentGameState == GameState.PreFlop)
            {
                playerBlindAmount = _smallBlind;
            }
            else if (player == bigBlindPlayer && currentGameState == GameState.PreFlop)
            {
                playerBlindAmount = _bigBlind;
            }
            return playerBlindAmount;
        }
    }
}