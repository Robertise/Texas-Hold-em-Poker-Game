using PokerHandUIGame.Betting;
using PokerHandUIGame.Cards;
using PokerHandUIGame.Cards.Factories;
using PokerHandUIGame.Interfaces;
using PokerHandUIGame.Players;
using PokerHandUIGame.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace PokerHandUIGame.GameManagement
{
    public class GameManager
    {
        // Core game components
        private Deck _deck;
        private CommunityCards _communityCards;
        private BettingManager _bettingManager;
        private List<IPlayer> _players;
        private List<IPlayer> _initialPlayersList;
        private HumanPlayer _humanPlayer;
        private List<AIPlayer> _aiPlayers;
        private List<Hand> _hands;
        private int _roundCount;
        private GameState _currentGameState;
        private StandardCardFactory _cardFactory;

        // Game configuration
        private readonly string _playerName;
        private readonly bool _gameCash;


        // Extracted components
        private PlayerTracker _playerTracker;
        private BlindManager _blindManager;
        private ShowdownHandler _showdownHandler;


        // Properties
        public BettingManager BettingManager => _bettingManager;
        public int RoundCount => _roundCount;
        public Deck GetDeck => _deck;
        public List<Card> HumanHand => _humanPlayer.PlayerHand;
        public CommunityCards CommunityCards => _communityCards;
        public List<AIPlayer> AIPlayers => _aiPlayers;
        public HumanPlayer HumanPlayer => _humanPlayer;
        public List<IPlayer> GetAllPlayers => _players;
        public List<string> AllInPlayers => _playerTracker.AllInPlayers;
        public List<string> FoldedPlayers => _playerTracker.FoldedPlayers;
        public List<string> GetWinnerMss => _playerTracker.WinnerMessages;
        public string GetCurrentGameStateText => _currentGameState.ToString();
        public GameState GetCurrentGameState => _currentGameState;




        // Constructor
        public GameManager(int numAIPlayers = 3, int startingChipsAI = 2400, int startingChipsHuman = 2500, int smallBlind = 10, int bigBlind = 20, bool gameCash = true, string playerName = "Huy")
        {
            // Initialize game components
            _cardFactory = new StandardCardFactory();
            _deck = new Deck(_cardFactory);
            _communityCards = new CommunityCards();
            _players = new List<IPlayer>();
            _aiPlayers = new List<AIPlayer>();
            _hands = new List<Hand>();
            _roundCount = 1;
            _playerName = playerName;
            _gameCash = gameCash;

            // Setup players
            SetupPlayers(numAIPlayers, startingChipsAI, startingChipsHuman);
            _initialPlayersList = new List<IPlayer>(_players);

            // Initialize extracted components
            _playerTracker = new PlayerTracker();
            _blindManager = new BlindManager(smallBlind, bigBlind, _players.Count);
            _showdownHandler = new ShowdownHandler(_communityCards);

            // New betting manager
            _bettingManager = new BettingManager(_players);

            // Set current state as preflop
            _currentGameState = GameState.PreFlop;
        }




        private void SetupPlayers(int numAIPlayers, int startingChipsAI, int startingChipsHuman)
        {
            // Create AI players
            string[] aiNames = { "Tunaz", "Kyoma", "Tyler", "Timmy", "Mixue", "NamLe", "Colin", "Norah" };
            Random rnd = new Random();
            List<string> randomizedAINames = aiNames.OrderBy(x => rnd.Next()).ToList();

            for (int i = 0; i < numAIPlayers && i < aiNames.Length; i++)
            {
                Hand aiHand = new Hand(_deck);
                _hands.Add(aiHand);
                AIPlayer aiPlayer = new AIPlayer(randomizedAINames[i], startingChipsAI, aiHand.GetCards);
                _aiPlayers.Add(aiPlayer);
                _players.Add(aiPlayer);
            }

            // Create human player
            Hand humanHand = new Hand(_deck);
            _hands.Add(humanHand);
            _humanPlayer = new HumanPlayer(_playerName, startingChipsHuman, humanHand.GetCards);
            _players.Add(_humanPlayer);
        }

        public string SpecialConditions()
        {
            string mss = null;
            // Handle betting round
            int activePlayers = _players.Count(p => !p.IsFolded());
            if (activePlayers == 1)
            {
                // Only one player left, skip to showdown
                _currentGameState = GameState.Showdown;
                Console.WriteLine("Only one player remaining - skipping to showdown!");
            }
            else if (_playerTracker.AllInPlayers.Count > 0 && activePlayers - _playerTracker.AllInPlayers.Count <= 1)
            {
                // If we are not already at showdown, deal all remaining community cards
                if (_currentGameState != GameState.Showdown)
                {
                    Console.WriteLine("All players are all in or folded - dealing remaining cards!");

                    // Deal all remaining community cards
                    while (_communityCards.Count < 5)
                    {
                        _communityCards.Dealer(_deck, _currentGameState);
                        AdvanceGameState();
                    }
                    _currentGameState = GameState.Showdown;
                }
            }
            return mss;
        }

        public void HandleHumanPlayerTurn(HumanPlayer player, PlayerDecision decision)
        {
            ProcessPlayerTurn(player, decision);
        }

        public void HandleAIPlayerTurn(AIPlayer player, PlayerDecision decision)
        {
            ProcessPlayerTurn(player, decision);
        }

        private void ProcessPlayerTurn(IPlayer player, PlayerDecision decision)
        {
            BettingAction action = decision.Action;
            int amount = decision.Amount;

            // Track player actions
            _playerTracker.TrackPlayerAction(player, action, amount);

            // Process betting action
            int playerBlindAmount = _blindManager.GetPlayerBlindAmount(_players, player, _currentGameState);
            _bettingManager.BlindBet(player, playerBlindAmount);
            _bettingManager.ProcessBettingAction(player, action, amount, playerBlindAmount);

            // Check if round is complete
            if (_bettingManager.IsRoundComplete)
            {
                SpecialConditions();
                AdvanceGameState();
            }
            else
            {
                _bettingManager.MoveToNextPlayer();
            }
        }

        private void AdvanceGameState()
        {
            // Move to next stage of the game
            switch (_currentGameState)
            {
                case GameState.PreFlop:
                    _currentGameState = _communityCards.Dealer(_deck, _currentGameState);
                    _currentGameState = GameState.Flop;
                    break;
                case GameState.Flop:
                    _currentGameState = _communityCards.Dealer(_deck, _currentGameState);
                    _currentGameState = GameState.Turn;
                    break;
                case GameState.Turn:
                    _currentGameState = _communityCards.Dealer(_deck, _currentGameState);
                    _currentGameState = GameState.River;
                    break;
                case GameState.River:
                    _currentGameState = GameState.Showdown;
                    break;
            }

            // Reset tracking list for the new round if we are not at Showdown
            if (_currentGameState != GameState.Showdown)
            {
                _bettingManager.ResetTrackingList();

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\n---------------------------");
                Console.WriteLine("-----NEW BETTING ROUND-----");
                Console.WriteLine("---------------------------\n");
                Console.ResetColor();
                Console.WriteLine($"\nCURRENT POT AMOUNT: {_bettingManager.MainPotChips}");
            }
            else
            {
                HandleShowdown();
            }
        }

        public void AdvanceState()
        {
            AdvanceGameState();
        }

        private void HandleShowdown()
        {
            _playerTracker.WinnerMessages = _showdownHandler.HandleShowdown(
                _players,
                _hands,
                _bettingManager.GetMainPot,
                _bettingManager.GetSidePotList);
        }

        public void ResetForNewHand()
        {
            // Reset player list
            _players = new List<IPlayer>(_initialPlayersList);

            // Reset the deck
            _deck.ResetDeck();

            // Clear community cards
            _communityCards.Clear();

            // Deal new cards to players
            foreach (Hand hand in _hands)
            {
                hand.ResetHand(_deck);
            }

            // Check the new list of players
            List<Player> bankruptPlayers = new List<Player>();
            foreach (Player player in _players)
            {
                // Check for who is already out of chips to continue
                if (player.Chips == 0)
                {
                    bankruptPlayers.Add(player);
                }
                else
                {
                    player.SetAllIn(false);
                }
            }
            if (bankruptPlayers.Count > 0)
            {
                _players.RemoveAll(p => bankruptPlayers.Contains(p));
            }

            if (_players.Count < 2)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("GAME ENDED, NOT ENOUGH PLAYER TO CONTINUE!");
                Console.ResetColor();
                Environment.Exit(0);
            }

            // Update player cards and reset folded status
            for (int i = 0; i < _players.Count; i++)
            {
                _players[i].SetCards(_hands[i].GetCards);
                _players[i].SetFolded(false);
            }

            // Reset tracking lists
            _playerTracker.Reset();

            // Reset betting manager and current state
            _bettingManager.ResetBettingManager(_players);

            // Rotate dealer position for next hand
            _blindManager.PlayerCount = _players.Count;
            _blindManager.RotatePositions(_roundCount);
            _roundCount++;

            // Current state
            _currentGameState = GameState.PreFlop;

            // Special handle for tournament
            if (_gameCash)
            {
                // Post blinds
                PostBlinds();
            }

            Console.WriteLine("Current players:");
            foreach (Player player in _players)
            {
                if (!player.IsFolded() && !player.IsAllIn())
                {
                    Console.WriteLine(player.Name);
                }
            }
        }

        public void PostBlinds()
        {
            var blindPositions = _blindManager.GetBlindPositions();

            // Post small blind
            IPlayer smallBlindPlayer = _players[blindPositions.SmallBlindPosition];
            int smallBlindAmount = Math.Min(_blindManager.SmallBlindAmount, smallBlindPlayer.Chips);
            smallBlindPlayer.Bet(smallBlindAmount);
            _bettingManager.GetMainPot.AddChips(smallBlindAmount);
            Console.WriteLine($"{smallBlindPlayer.Name} posts small blind: {smallBlindAmount}");

            // Post big blind
            IPlayer bigBlindPlayer = _players[blindPositions.BigBlindPosition];
            int bigBlindAmount = Math.Min(_blindManager.BigBlindAmount, bigBlindPlayer.Chips);
            bigBlindPlayer.Bet(bigBlindAmount);
            _bettingManager.GetMainPot.AddChips(bigBlindAmount);
            Console.WriteLine($"{bigBlindPlayer.Name} posts big blind: {bigBlindAmount}");

            // Set current bet to big blind
            _bettingManager.SetCurrentBet(bigBlindAmount);
        }

        public int PlayerBlindAmount(Player player)
        {
            return _blindManager.GetPlayerBlindAmount(_players, player, _currentGameState);
        }

        public bool IsPlayerTurn()
        {
            // Check if it's the human player's turn
            if (_currentGameState == GameState.Showdown)
            {
                return false;
            }

            // Get the current player based on betting manager
            IPlayer currentPlayer = _bettingManager.GetCurrentPlayer();
            return currentPlayer != null && currentPlayer == _humanPlayer;
        }

        public bool IsAITurn()
        {
            if (_currentGameState == GameState.Showdown)
            {
                return false;
            }

            IPlayer currentPlayer = _bettingManager.GetCurrentPlayer();
            return currentPlayer != null &&
                   currentPlayer != _humanPlayer &&
                   !currentPlayer.IsFolded() &&
                   !_playerTracker.AllInPlayers.Contains(currentPlayer.Name);
        }

        public AIPlayer GetCurrentAIPlayer()
        {
            IPlayer currentPlayer = _bettingManager.GetCurrentPlayer();
            return currentPlayer as AIPlayer;
        }
    }
}