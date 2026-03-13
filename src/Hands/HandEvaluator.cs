using PokerHandUIGame.Interfaces;
using PokerHandUIGame.Utilities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokerHandUIGame.Hands
{
    public class HandEvaluator : IHandEvaluator
    {
        // Fields
        private List<Card> _cards = new List<Card>();
        private List<Card> _communityCards = new List<Card>();
        private int _highestKickers;
        private List<int> _kickerValues = new List<int>();
        private HandValue _handValue;



        // Properties
        public HandValue HandValues
        {
            get
            {
                return _handValue;
            }

            set
            {
                _handValue = value;
            }
        }

        public List<Card> Cards
        {
            get
            {
                return _cards;
            }

            set
            {
                _cards.Clear();
                _cards.AddRange(value);
            }
        }

        public List<int> GetKickerValues
        {
            get
            {
                return _kickerValues;
            }
        }



        // Constructor
        public HandEvaluator(List<Card> cards, List<Card> communityCards)
        {
            _cards = cards;   // Assign the _cards list to the hand
            _communityCards = communityCards;
            _handValue = new HandValue();
            _handValue.BestHand = new List<Card>();
            _highestKickers = 0;
            _kickerValues = new List<int>();
        }



        // Methods
        public HandCard EvaluateHand()
        {
            // Create a new list of cards that contains both community and hand cards
            List<Card> totalCards = new List<Card>();
            totalCards.AddRange(_cards);
            totalCards.AddRange(_communityCards);

            // Evaluate the highest card (used for compare kicker)
            CalculateKickers(totalCards);


            if (IsStraightFlush(totalCards))
            {
                _handValue.HandScore = 10;
                return HandCard.StraightFlush;
            }
            else if (IsFourOfAKind(totalCards))
            {
                _handValue.HandScore = 9;
                return HandCard.FourOfAKind;
            }
            else if (IsFullHouse(totalCards))
            {
                _handValue.HandScore = 8;
                return HandCard.FullHouse;
            }
            else if (IsFlush(totalCards))
            {
                _handValue.HandScore = 7;
                return HandCard.Flush;
            }
            else if (IsStraight(totalCards))
            {
                _handValue.HandScore = 6;
                return HandCard.Straight;
            }
            else if (IsThreeOfAKind(totalCards))
            {
                _handValue.HandScore = 5;
                return HandCard.ThreeOfAKind;
            }
            else if (IsTwoPair(totalCards))
            {
                _handValue.HandScore = 3;
                return HandCard.TwoPair;
            }
            else if (IsOnePair(totalCards))
            {
                _handValue.HandScore = 2;
                return HandCard.OnePair;
            }
            else
            {
                _handValue.HandScore = 1;

                IEnumerable<IGrouping<Card.Rank, Card>> rankGroups = totalCards.GroupBy(card => card.MyRank)
                                                                               .OrderByDescending(card => card.Key); // Reorder
                // Taking the first card, which is the highest card
                _handValue.HighCardValue = (int)rankGroups.First().Key;
                _handValue.BestHand.Add(totalCards.First());
                return HandCard.HighCard;
            }
        }


        private void CalculateKickers(List<Card> cards)
        {
            // Clear any previous kicker values
            _kickerValues.Clear();

            // Get all single cards (not part of pairs, etc.) as potential kickers
            IOrderedEnumerable<IGrouping<Card.Rank, Card>> kickerCards = cards.GroupBy(card => card.MyRank)
                                                                             .Where(card => card.Count() < 2)
                                                                             .OrderByDescending(card => card.Key);

            // Store all kicker values in descending order
            foreach (var group in kickerCards)
            {
                _kickerValues.Add((int)group.Key);
            }

            // Set the highest kicker for backward compatibility
            if (_kickerValues.Count > 0)
            {
                _highestKickers = _kickerValues[0];
            }
        }


        private bool IsStraightFlush(List<Card> totalCards) 
        {
            // Clear a list to avoid collision
            _handValue.BestHand.Clear();

            // Grouping cards that have the same suit
            IEnumerable<IGrouping<Card.Suit, Card>> suitGroups = totalCards.GroupBy(card => card.MySuit)
                                                                           .Where(card => card.Count() >= 5);    // Skip group with fewer than 5 cards
            

            // Return false if no suit group with 5 or more cards, so it's not a straight flush
            if (!suitGroups.Any())
            {
                return false; 
            }

            // Grouping cards by rank using the suitGroups
            IEnumerable<IGrouping<Card.Rank, Card>> rankGroups = suitGroups.ElementAt(0).GroupBy(card => card.MyRank)
                                                                                        .OrderByDescending(card => card.Key); // Reorder


            // Initialize a variable that need for the loop checking below
            bool haveAStraight = false;


            // Checking the standard straight
            // Need to have at least 5 rankGroups to be a straight
            if (rankGroups.Count() >= 5)
            {
                for (int i = 0; i < rankGroups.Count() - 1; i++)
                {
                    // Check if the rank (Key) of the card at index i equals to the card at index i + 1
                    if (rankGroups.ElementAt(i).Key == rankGroups.ElementAt(i + 1).Key + 1)
                    {
                        // Add the value of that card to the straigh list
                        _handValue.BestHand.Add(rankGroups.ElementAt(i).First());
                        haveAStraight = true;

                        // We need to check the list right there to avoid the case id the remaining group(s) does not meet the conditions
                        if (haveAStraight && _handValue.BestHand.Count() == 4) // Because the loop just iterate 4 times so that the number of elements in straight should be 4 
                        {
                            _handValue.BestHand.Add(rankGroups.ElementAt(i + 1).First());
                            _handValue.HighCardValue = (int)_handValue.BestHand.First().MyRank;
                            return true;
                        }
                    }
                    else
                    {
                        // Clear the straight list if the conditions were not met
                        _handValue.BestHand.Clear();
                        haveAStraight = false;
                    }
                }
            }


            // Checking for the special case of "Ace 2 3 4 5", which also consider as a straight (lowest straight in poker)
            if (!haveAStraight)
            {
                foreach (IGrouping<Card.Rank, Card> group in rankGroups)
                {
                    // Cheking if there are Ace || 2 || 3 || 4 || 5 in the rankGroups (Ace represents for 14)
                    if ((int)group.Key == 14 || (int)group.Key == 2 || (int)group.Key == 3 || (int)group.Key == 4 || (int)group.Key == 5)
                    {
                        _handValue.BestHand.Add(group.First());
                        if (_handValue.BestHand.Count() == 5)
                        {
                            _handValue.HighCardValue = 5;
                            return true;
                        }
                    }
                }
            }
            return false;
        }


        private bool IsFourOfAKind(List<Card> totalCards)   
        {
            // Clear a list to avoid collision
            _handValue.BestHand.Clear();

            // Grouping cards that have the same rank
            IEnumerable<IGrouping<Card.Rank, Card>> groups = totalCards.GroupBy(card => card.MyRank);

            // Check if there are 4 cards with the same rank (value)
            foreach (IGrouping<Card.Rank, Card> group in groups)
            {
                if (group.Count() == 4)
                {
                    _handValue.BestHand.AddRange(group.ToList());
                    _handValue.HighCardValue = (int)group.Key;
                    return true;
                }
            }
            return false;
        }


        private bool IsFullHouse(List<Card> totalCards)
        {
            // Clear a list to avoid collision
            _handValue.BestHand.Clear();

            // Grouping cards by rank
            IEnumerable<IGrouping<Card.Rank, Card>> groups = totalCards.GroupBy(card => card.MyRank)
                                                                       .OrderByDescending(card => card.Count());    // Reorder by the number of cards in each group


            // Check if the first group has exactly 3 cards and the second group has at least 2 cards
            if (groups.ElementAt(0).Count() == 3 && groups.ElementAt(1).Count() >= 2)
            {
                _handValue.BestHand.AddRange(groups.ElementAt(0).ToList());
                List<Card> cards = groups.ElementAt(1).ToList();
                for (int i = 0; i < 2; i++)
                {
                    // Ensure that if the second groups of cards has more than 2 cards, it will only take the value of the first 2 cards in the group
                    _handValue.BestHand.Add(cards[i]);
                }
                _handValue.HighCardValue = (int)groups.ElementAt(0).Key;
                return true;
            }
            return false;
        }


        private bool IsFlush(List<Card> totalCards)
        {
            // Clear a list to avoid collision
            _handValue.BestHand.Clear();

            // Grouping cards that have the same suit
            IEnumerable<IGrouping<Card.Suit, Card>> groups = totalCards.GroupBy(card => card.MySuit);
                
            // Check if there are 5 cards with the same suit
            foreach (IGrouping<Card.Suit, Card> group in groups)
            {
                if (group.Count() >= 5)
                {
                    // Reorder the flush to descending
                    IOrderedEnumerable<Card> groupRank = group.OrderByDescending(card => card.MyRank);

                    _handValue.BestHand.AddRange(groupRank.ToList());

                    // Taking the highest card in the flush as the HighCardValue
                    _handValue.HighCardValue = (int)groupRank.ElementAt(0).MyRank;
                    return true;
                }
            }                
            return false;
        }


        private bool IsStraight(List<Card> totalCards)
        {
            // Clear a list to avoid collision
            _handValue.BestHand.Clear();

            // Grouping cards by rank
            IEnumerable<IGrouping<Card.Rank, Card>> groups = totalCards.GroupBy(card => card.MyRank)
                                                                   .OrderByDescending(card => card.Key);  // Reorder


            // Initialize a variable that need for the loop checking below
            bool haveAStraight = false;

            // Checking the standard straight
            // Need to have at least 5 groups to be a straight
            if (groups.Count() >= 5)  
            {
                for (int i = 0; i < groups.Count() - 1; i++)
                {
                    // Check if the rank (Key) of the card at index i equals to the card at index i + 1
                    if (groups.ElementAt(i).Key == groups.ElementAt(i + 1).Key + 1)
                    {
                        // Add the value of that card to the straigh list
                        _handValue.BestHand.Add(groups.ElementAt(i).First());
                        haveAStraight = true;

                        // We need to check the list right there to avoid the case id the remaining group(s) does not meet the conditions
                        if (haveAStraight && _handValue.BestHand.Count() == 4) // Because the loop just iterate 4 times so that the number of elements in straight should be 4 
                        {
                            _handValue.BestHand.Add(groups.ElementAt(i + 1).First());
                            _handValue.HighCardValue = (int)_handValue.BestHand.First().MyRank;
                            return true;
                        }
                    }
                    else
                    {
                        // Clear the straight list if the conditions were not met
                        _handValue.BestHand.Clear();
                        haveAStraight = false;
                    }
                }
            }
            

            // Checking for the special case of "Ace 2 3 4 5", which also consider as a straight (lowest straight in poker)
            if (!haveAStraight)
            {
                foreach (IGrouping<Card.Rank, Card> group in groups)
                {
                    // Cheking if there are Ace || 2 || 3 || 4 || 5 in the groups (Ace represents for 14)
                    if ((int)group.Key == 14 || (int)group.Key == 2 || (int)group.Key == 3 || (int)group.Key == 4 || (int)group.Key == 5)
                    {
                        _handValue.BestHand.Add(group.First());
                        if (_handValue.BestHand.Count() == 5)
                        {
                            // Set the HighCardValue to the highest card in the straight (in this case Ace was counted as 1, so 5 is the highest)
                            _handValue.HighCardValue = 5;
                            return true;
                        }
                        _handValue.BestHand.Clear();
                    }
                }
            }
            return false;
        }


        private bool IsThreeOfAKind(List<Card> totalCards)
        {
            // Clear a list to avoid collision
            _handValue.BestHand.Clear();

            // Grouping cards that have the same rank
            IEnumerable<IGrouping<Card.Rank, Card>> groups = totalCards.GroupBy(card => card.MyRank);

            // Check if there are 3 cards with the same rank (value)
            foreach (IGrouping<Card.Rank, Card> group in groups)
            {
                if (group.Count() == 3)
                {
                    _handValue.BestHand.AddRange(group.ToList());
                    _handValue.HighCardValue = (int)group.Key;
                    return true;
                }
            }
            return false;
        }


        private bool IsTwoPair(List<Card> totalCards)
        {
            // Clear a list to avoid collision
            _handValue.BestHand.Clear();

            // Grouping cards that have the same rank
            IEnumerable<IGrouping<Card.Rank, Card>> groups = totalCards.GroupBy(card => card.MyRank)
                                                                   .Where(card => card.Count() >= 2)        // Skip group with fewer than 2 cards
                                                                   .OrderByDescending(card => card.Key);    // Reorder
            

            // Check if there are more than 2 groups (two pairs) 
            if (groups.Count() >= 2)
            {
                for (int i = 0; i < 2; i++)
                {
                    _handValue.BestHand.AddRange(groups.ElementAt(i).ToList());
                }
                _handValue.HighCardValue = (int)groups.ElementAt(0).Key;
                return true;
            }
            return false;
        }


        private bool IsOnePair(List<Card> totalCards)
        {
            // Clear a list to avoid collision
            _handValue.BestHand.Clear();

            // Grouping cards that have the same rank
            IEnumerable<IGrouping<Card.Rank, Card>> groups = totalCards.GroupBy(card => card.MyRank)
                                                                   .Where(card => card.Count() >= 2)
                                                                   .OrderByDescending(card => card.Key);    // Reorder
                                                                   

            // Check if there are only one pair
            if (groups.Count() == 1)
            {
                _handValue.BestHand.AddRange(groups.ElementAt(0).ToList());
                _handValue.HighCardValue = (int)groups.ElementAt(0).Key;
                return true;
            }
            return false;
        }
    }
}