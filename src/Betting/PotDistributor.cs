using PokerHandUIGame.Hands;
using PokerHandUIGame.Interfaces;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace PokerHandUIGame.Betting
{
    public class PotDistributor
    {
        // Field
        private List<IPlayer> _winners;



        // Property
        public List<IPlayer> GetWinnerList
        {
            get
            {
                return _winners;
            }
        }



        // Constructor
        public PotDistributor()
        {
            _winners = new List<IPlayer>();
        }




        // Methods

        // This method used to determine winner, divide the chips for both main pot and side pot (if have) 
        public List<string> PotsWinner(List<Card> communityCards, Pot mainPot, List<Pot> sidePots)
        {
            List<string> winnerMss = new List<string>();

            // First process the main pot
            List<IPlayer> eligiblePlayers = GetActivePlayers(mainPot.GetEligiblePlayers);
            if (eligiblePlayers.Count > 0)
            {
                winnerMss.Add(DetermineWinners(eligiblePlayers, communityCards, mainPot, null));
            }

            // Then process each side pot individually
            foreach (Pot sidePot in sidePots)
            {
                eligiblePlayers = GetActivePlayers(sidePot.GetEligiblePlayers);
                if (eligiblePlayers.Count > 0)
                {
                    winnerMss.Add(DetermineWinners(eligiblePlayers, communityCards, null, new List<Pot> { sidePot }));
                }
            }

            return winnerMss;
        }


        // Filter out folded players
        private List<IPlayer> GetActivePlayers(List<IPlayer> players)
        {
            return players.Where(p => !p.IsFolded()).ToList();
        }


        // This method is used to compare between the players hand and determine who is(are) the winner(s)
        private string DetermineWinners(List<IPlayer> eligiblePlayers, List<Card> communityCards, Pot mainPot, List<Pot> sidePots)
        {
            // Clear the list of winners to ensure it will not cause any confliction
            _winners.Clear();

            Dictionary<IPlayer, int> handScore = new Dictionary<IPlayer, int>();
            Dictionary<IPlayer, int> handHigh = new Dictionary<IPlayer, int>();
            Dictionary<IPlayer, List<int>> handKickers = new Dictionary<IPlayer, List<int>>();

            if (eligiblePlayers.Count() == 0)
            {
                return "Invalid players!";
            }

            // Get the score of each player based on their cards
            foreach (IPlayer player in eligiblePlayers)
            {
                IHandEvaluator evaluator = new HandEvaluator(player.PlayerHand, communityCards);
                evaluator.EvaluateHand();

                handScore.Add(player, evaluator.HandValues.HandScore);
                handHigh.Add(player, evaluator.HandValues.HighCardValue);
                handKickers.Add(player, evaluator.GetKickerValues);
            }

            // Grouping by the higher value in the dictionary
            IOrderedEnumerable<IGrouping<int, KeyValuePair<IPlayer, int>>> highScoreGroups = handScore.GroupBy(c => c.Value)
                                                                                                     .OrderByDescending(c => c.Key);

            // Group of players who have high card
            IOrderedEnumerable<IGrouping<int, KeyValuePair<IPlayer, int>>> highCardGroups = handHigh.GroupBy(c => c.Value)
                                                                                                   .OrderByDescending(c => c.Key);

            // Take the highest groups (the first index) of those 2 list of groups
            IGrouping<int, KeyValuePair<IPlayer, int>> highestScoreGroup = highScoreGroups.ElementAt(0);

            if (highestScoreGroup.Count() == 1)
            {
                // If only one player has the highest hand score
                _winners.Add(highestScoreGroup.First().Key);
            }
            else
            {
                // Handle if there are more than one player have the highest hand type
                // Filter the high card winners to only include those who also have the highest hand score
                List<IPlayer> highCardWinners = new List<IPlayer>();

                foreach (IGrouping<int, KeyValuePair<IPlayer, int>> highCardGroup in highCardGroups)
                {
                    // Check each player in this high card group
                    foreach (KeyValuePair<IPlayer, int> playerEntry in highCardGroup)
                    {
                        // If this player is also in the highest score group, add them
                        if (highestScoreGroup.Any(x => x.Key == playerEntry.Key))
                        {
                            highCardWinners.Add(playerEntry.Key);
                        }
                    }

                    // No need to check lower high card groups if there is a winner detected
                    if (highCardWinners.Count > 0)
                    {
                        break;
                    }
                }

                // If only one winner after high card comparison, add them
                if (highCardWinners.Count == 1)
                {
                    _winners.Add(highCardWinners[0]);
                }
                else if (highCardWinners.Count > 1)
                {
                    // Use the method to find winners by comparing all kickers
                    List<IPlayer> kickerWinners = FindWinnersByKickers(highCardWinners, handKickers);
                    _winners.AddRange(kickerWinners);
                }
            }

            // Debugging
            Console.WriteLine($"Winner list contains {_winners.Count} winners:");
            foreach (IPlayer player in _winners)
            {
                Console.WriteLine($"{player.Name}");
            }

            // Distribute the pot
            return DistributePots(mainPot, sidePots);
        }

        private string DistributePots(Pot mainPot, List<Pot> sidePots)
        {
            string mss = "";

            // Process main pot if it exists and has chips
            if (mainPot != null && mainPot.PotChips > 0)
            {
                if (_winners.Count == 1)
                {
                    int winChips = mainPot.AwardToWinner(_winners.First());
                    mss += $"{_winners.First().Name} won: {winChips}\n";
                }
                else if (_winners.Count > 1)
                {
                    int winChips = mainPot.AwardToWinners(_winners);
                    foreach (IPlayer player in _winners)
                    {
                        mss += $"{player.Name} won: {winChips}\n";
                    }
                }
            }

            // Process side pots if they exist
            if (sidePots != null && sidePots.Count > 0)
            {
                foreach (Pot sidePot in sidePots)
                {
                    if (sidePot.PotChips <= 0)
                    {
                        continue; // Skip empty pots
                    }

                    // Filter winners who are eligible for this side pot
                    List<IPlayer> eligibleWinners = _winners.Where(w => sidePot.GetEligiblePlayers.Contains(w)).ToList();

                    if (eligibleWinners.Count == 1)
                    {
                        int winChips = sidePot.AwardToWinner(eligibleWinners.First());
                        mss += $"{eligibleWinners.First().Name} won: {winChips} from {sidePot.GetPotName}\n";
                    }
                    else if (eligibleWinners.Count > 1)
                    {
                        int winChips = sidePot.AwardToWinners(eligibleWinners);
                        foreach (IPlayer player in eligibleWinners)
                        {
                            mss += $"{player.Name} won: {winChips} from {sidePot.GetPotName}\n";
                        }
                    }
                }
            }
            return mss;
        }

        // Method to determine the winner using the kickers (which is the last case in poker calculation)
        private List<IPlayer> FindWinnersByKickers(List<IPlayer> tiedPlayers, Dictionary<IPlayer, List<int>> KickersList)
        {
            List<IPlayer> currentWinners = new List<IPlayer>(tiedPlayers);

            // Determine the maximum number of kickers to compare
            int maxKickerCount = 0;
            foreach (IPlayer player in tiedPlayers)
            {
                maxKickerCount = Math.Max(maxKickerCount, KickersList[player].Count);
            }

            // Compare kickers one by one
            for (int i = 0; i < maxKickerCount && currentWinners.Count > 1; i++)
            {
                int highestKickerValue = -1;
                List<IPlayer> nextRoundWinners = new List<IPlayer>();

                // Find the highest kicker value at this position
                foreach (IPlayer player in currentWinners)
                {
                    List<int> kickers = KickersList[player];
                    if (i < kickers.Count && kickers[i] > highestKickerValue)
                    {
                        highestKickerValue = kickers[i];
                    }
                }

                // Keep only players with the highest kicker value
                foreach (IPlayer player in currentWinners)
                {
                    List<int> kickers = KickersList[player];
                    if (i < kickers.Count && kickers[i] == highestKickerValue)
                    {
                        nextRoundWinners.Add(player);
                    }
                }

                // Update the current winners for the next kicker comparison
                currentWinners = nextRoundWinners;
            }

            return currentWinners;
        }
    }
}