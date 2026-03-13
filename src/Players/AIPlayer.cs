using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;
using PokerHandUIGame.Utilities;
using PokerHandUIGame.Players;

namespace PokerHandUIGame
{
    ///////////////////////////////////////////////////////////////////////
    ///     THIS AI PLAYER CLASS IS USING THE MISTRAL AI TO HANDLE      ///
    ///////////////////////////////////////////////////////////////////////


    ///         INSTALL INSTRUCTION (IF UNABLE TO RUN)          ///
    ///   INSTALL "Newtonsoft.Json" IN "NuGet Package Manager"  ///


    public class AIPlayer : Player
    {
        // Fields       
        private readonly HttpClient _httpClient;
        private readonly string _apiKey = "tKy3C4xsVNPFhTRgv2EYa0EtEg1M3Tbr";   // API key of the Mistral AI
        private readonly string _apiUrl = "https://api.mistral.ai/v1/chat/completions";

        // Backup API credentials
        private readonly string _backupApiKey = "UA2nlgdMfoCmMSyPjuu5xq3OrjoMGf13";      
        private int _delayTime;



        // Property
        public int DelayTime => _delayTime;




        // Constructor
        public AIPlayer(string name, int startingChips, List<Card> handCards) : base(name, startingChips)
        {
            _httpClient = new HttpClient();
            _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {_apiKey}");
            PlayerHand = handCards;

            // Create a random delay time 
            Random rnd = new Random();
            _delayTime = rnd.Next(1000, 5000);
        }



        // Methods

        // Method to prepare things to send a prompt and get decision
        public async Task<PlayerDecision> MakeDecision(
            int potSize,
            int currentBet,
            List<Card> communityCards,
            int playerBlindAmount,
            string deal,
            Dictionary<string, int> playerChips,    // A mapping of the name and chips of a player
            List<string> folded,
            List<string> allIn,
            List<string> actionHistory)
        {
            // Construct a detailed prompt for the Mistral
            string prompt = ConstructPokerPrompt(
                potSize,
                currentBet,
                communityCards,
                playerBlindAmount,
                deal,
                playerChips,
                folded,
                allIn,
                actionHistory);
            string aiResponse = await SendPromptToMistral(prompt);

            // Parse the response to determine action and bet amount
            return ParseMistralResponse(aiResponse, currentBet, playerBlindAmount);
        }


        private string ConstructPokerPrompt(
            int potSize,
            int currentBet,
            List<Card> communityCards,
            int playerBlindAmount,
            string deal,
            Dictionary<string, int> playerChips,
            List<string> folded,
            List<string> allIn,
            List<string> actionHistory)
        {
            // Reformat the hand for readable
            string handDesc = string.Join(", ", PlayerHand.Select(c => $"{c.MyRank} of {c.MySuit}"));

            // Reformat the commnunity cards
            string communityCardsDesc = "No community cards yet!";
            if (communityCards.Count > 0)
            {
                communityCardsDesc = string.Join(", ", communityCards.Select(c => $"{c.MyRank} of {c.MySuit}"));
            }

            // Reformat player status
            string playersStatus = string.Join("\n", playerChips.Select(p => $"- {p.Key}: {p.Value} chips" + (folded.Contains(p.Key) ? " (folded)" : "")));

            // Reformat the action history
            string history = string.Join("\n", actionHistory);

            // Determine the current stage
            bool isFlop = deal == "Flop";
            bool isTurn = deal == "Turn";
            bool isRiver = deal == "River";

            // Determine the current bet if there is a blind amount (player dont need to call if their blind amount equals to the current bet - just for the preflop)
            bool isBlindAmount = playerBlindAmount > 0;

            // Give the Mistral a prompt as detailed as possible to improve the AI decision
            return $@"
                You are an expert Texas Hold'em Poker player analyzing the current game state.

                GAME CONTEXT:
                Your name: {Name.ToUpper()}
                Your hand: {handDesc}
                Your chips: {Chips}
                Community cards: {communityCardsDesc}
                Current pot: {potSize}
                Current bet to call: {(isBlindAmount ? (currentBet - playerBlindAmount) : currentBet)}
                Current dealing stage: {deal}

                Players:
                {playersStatus}

                Recent actions:
                {history}


                {(isFlop || isTurn ? @"EARLY ROUND STRATEGY (Flop/Turn):

                HAND POTENTIAL ANALYSIS:
                1. Drawing Opportunities
                - Identify potential hand improvements
                - Calculate odds of completing draws
                - Assess straight and flush possibilities
                - Evaluate open-ended or gut-shot straight draws

                2. Strategic Considerations
                - Look for semi-bluffing opportunities
                - Protect promising drawing hands
                - Minimize risk while maintaining potential
                - Balance aggression with caution

                3. Pot Management
                - Consider implied odds
                - Evaluate cost of calling vs. potential future winnings
                - Assess pot size relative to your hand's potential
                - Determine optimal bet sizing to maximize value" : "")}

                {(isRiver ? @"FINAL ROUND (RIVER) STRATEGY:
                
                COMPREHENSIVE HAND EVALUATION:
                1. Absolute Hand Strength
                - Definitively assess your final hand
                - Compare to potential opponent hand ranges
                - Determine precise hand ranking
                - Identify vulnerabilities and strengths

                2. Strategic Positioning
                - Analyze table position critically
                - Evaluate impact on decision-making
                - Understand how position influences opponents' perceptions

                3. Situational Deep Dive
                - Reconstruct entire hand's betting narrative
                - Identify opponent betting patterns
                - Detect potential tells or strategic maneuvering
                - Assess overall table dynamics

                4. Probabilistic Analysis
                - Calculate precise winning probability
                - Compare potential returns against risk
                - Compute expected value of potential actions
                - Estimate opponent hand likelihood

                5. Psychological Warfare
                - Read subtle betting pattern nuances
                - Manipulate perceived hand strength
                - Consider strategic bluffing opportunities
                - Exploit opponents' potential hesitations" : "")}

                UNIVERSAL DECISION FRAMEWORK:
                Key Analytical Dimensions:
                - Hand potential and current strength
                - Drawing opportunities
                - Opponent behavior patterns
                - Pot odds and implied odds
                - Table position
                - Risk-reward calculation

                FINANCIAL CONSTRAINT ANALYSIS:
                - Your Total Available Chips: {Chips}
                - Current Bet to Call: {currentBet}
                - Potential Raise Limit: Maximum {Chips} chips
                - Risk of Elimination: Protect your chip stack at all costs!

                CHIP USAGE STRATEGY (IMPORTANT):
                - NEVER commit more chips than you can afford to lose
                - Calculate potential bet amounts relative to your total chip stack
                - Consider long-term tournament strategy, not just current hand

                DECISION OPTIONS:
                1. FOLD (When winning probability is extremely low)
                2. CHECK (No bet to call, marginal hand)
                3. CALL (Match current bet)
                4. RAISE (Extract value or apply pressure, but the raising amount must below {Chips})
                5. ALL IN (Extreme confidence scenario)

                CRITICAL THINKING REQUIREMENTS:
                Your decision must demonstrate:
                - Comprehensive scenario understanding
                - Logical, multi-dimensional reasoning
                - Clear strategic intent
                - Awareness of game dynamics

                CRITICAL RESPONSE INSTRUCTION:
                - Respond ONLY with your poker decision in this format: 
                  ACTION [Amount if applicable]
                - Examples: 
                  RAISE 800
                  CALL 400
                  FOLD
                  ALL IN
                - NO additional conversation or explanation
                - Strictly use UPPERCASE
                - Provide ONLY the decision text
            ";
        }

        private async Task<string> SendPromptToMistral(string prompt)
        {
            try
            {
                // Ensure API key and URL are set correctly
                _httpClient.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", _apiKey);

                ChatRequest requestData = new ChatRequest
                {
                    model = "open-mixtral-8x7b", // Exact model name
                    max_tokens = 150,
                    temperature = 1,
                    messages = new ChatMessage[]
                    {
                    new ChatMessage
                    {
                        role = "system",
                        content = "You are a poker player AI. You respond with short, direct poker actions based on the game state."
                    },
                    new ChatMessage
                    {
                        role = "user",
                        content = prompt
                    }
                    }
                };

                // Convert the request, prompt,.. to the json formatted string, because the Mistral API expects json formated input, not a normal C# object
                string json = JsonConvert.SerializeObject(requestData, new JsonSerializerSettings
                {
                    NullValueHandling = NullValueHandling.Ignore
                });
                StringContent content = new StringContent(json, Encoding.UTF8, "application/json");


                // Send the request to the Mistral AI using the API key and convert the response back to the C# object
                HttpResponseMessage response = await _httpClient.PostAsync(_apiUrl, content);
                string responseString = await response.Content.ReadAsStringAsync();


                //Console.WriteLine($"Request JSON: {json}\n");
                /*// Checking response 
                Console.WriteLine($"Response Status: {response.StatusCode}");
                Console.WriteLine($"Response Content: {responseString}"); */

                // Check for errors - note we're checking for specific status codes instead of using EnsureSuccessStatusCode()
                if (response.StatusCode == System.Net.HttpStatusCode.TooManyRequests)
                {
                    Console.WriteLine("Rate limited by primary API. Switching to secondary API...");
                    return await SendPromptToSecondaryApi(prompt);
                }

                // For any other error
                if (!response.IsSuccessStatusCode)
                {
                    Console.WriteLine($"Primary API error: {response.StatusCode} - {responseString}");
                    return await SendPromptToSecondaryApi(prompt);
                }

                // Parse the JSON response
                JObject jsonResponse = JObject.Parse(responseString);
                return jsonResponse["choices"][0]["message"]["content"].ToString().Trim();
            }
            catch (Exception e)
            {
                Console.WriteLine($"Exception with primary API: {e.Message}");
                return await SendPromptToSecondaryApi(prompt);
            }
        }


        private async Task<string> SendPromptToSecondaryApi(string prompt)
        {
            try
            {
                // Ensure API key and URL are set correctly
                _httpClient.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", _backupApiKey);

                ChatRequest requestData = new ChatRequest
                {
                    model = "open-mixtral-8x7b", 
                    max_tokens = 150,
                    temperature = 1,
                    messages = new ChatMessage[]
                    {
                    new ChatMessage
                    {
                        role = "system",
                        content = "You are a poker player AI. You respond with short, direct poker actions based on the game state."
                    },
                    new ChatMessage
                    {
                        role = "user",
                        content = prompt
                    }
                    }
                };

                string json = JsonConvert.SerializeObject(requestData, new JsonSerializerSettings
                {
                    NullValueHandling = NullValueHandling.Ignore
                });
                StringContent content = new StringContent(json, Encoding.UTF8, "application/json");


                HttpResponseMessage response = await _httpClient.PostAsync(_apiUrl, content);
                string responseString = await response.Content.ReadAsStringAsync();


                if (!response.IsSuccessStatusCode)
                {
                    Console.WriteLine($"Secondary API error: {response.StatusCode} - {responseString}");
                    // Both APIs failed, return a safe default
                    return "CALL";
                }


                // Parse the JSON response
                JObject jsonResponse = JObject.Parse(responseString);
                return jsonResponse["choices"][0]["message"]["content"].ToString().Trim();
            }
            catch (Exception e)
            {
                Console.WriteLine($"Exception with secondary API: {e.Message}");
                // Both APIs failed, return a safe default
                return "CALL";
            }
        }




        private PlayerDecision ParseMistralResponse(string response, int currentBet, int playerBlindAmount)
        {
            response = response.ToUpper();

            // EVEN THOUGH THIS CHECKING SIMILAR TO THE DEFAULT BELOW, BUT IT NEEDS TO BE CHECKED FOR SOME SENSITIVE CASES OF AI RESPONSE
            if (response.Contains("CALL"))
            {
                if ((currentBet - playerBlindAmount) == 0)
                {
                    return new PlayerDecision(BettingAction.Check, 0);
                }
                return new PlayerDecision(BettingAction.Call, currentBet - playerBlindAmount);  // playerBlindAmount will be 0 in normal case
            }
            
            if (response.Contains("RAISE"))
            {
                // Try to take the raising amount
                try
                {
                    // Take everything after the raise
                    int startIndex = response.IndexOf("RAISE") + 5;
                    string amountText = response.Substring(startIndex).Trim();

                    // Simply take the first number found
                    string numberStr = new string(amountText.Where(c => char.IsDigit(c)).ToArray());
                    double raiseAmount = int.Parse(numberStr);

                    raiseAmount = Math.Ceiling(raiseAmount / 5) * 5;
                    raiseAmount += currentBet;

                    // Consider as allin if the raise amount = the current chips
                    if (raiseAmount == Chips)
                    {
                        return new PlayerDecision(BettingAction.AllIn, Chips);
                    }
                    else if (raiseAmount > Chips)
                    {
                        if (currentBet == 0 || (currentBet - playerBlindAmount) == 0)
                        {
                            return new PlayerDecision(BettingAction.Check, 0);
                        }
                        // Return as call if invalid chips (for better handling)
                        return new PlayerDecision(BettingAction.Call, currentBet - playerBlindAmount);
                    }

                    return new PlayerDecision(BettingAction.Raise, (int)raiseAmount);
                }
                catch
                {
                    if (currentBet == 0)
                    {
                        return new PlayerDecision(BettingAction.Check, currentBet);
                    }
                    else if (Chips < (currentBet * 2))
                    {
                        return new PlayerDecision(BettingAction.Call, currentBet - playerBlindAmount);
                    }

                    // If parsing fails, default to a standard raise
                    return new PlayerDecision(BettingAction.Raise, currentBet * 2);
                }
            }
            
            if (response.Contains("ALL"))
            {
                return new PlayerDecision(BettingAction.AllIn, Chips);
            }

            if (response.Contains("CHECK"))
            {
                if ((currentBet - playerBlindAmount) > 0)
                {
                    return new PlayerDecision(BettingAction.Call, currentBet - playerBlindAmount);
                }
                return new PlayerDecision(BettingAction.Check, 0);
            }

            if (response.Contains("FOLD"))
            {
                return new PlayerDecision(BettingAction.Fold, 0);
            }

            // If cannot verify the response, just consider as a call or ckeck
            if ((currentBet - playerBlindAmount) == 0)
            {
                return new PlayerDecision(BettingAction.Check, 0);
            }
            return new PlayerDecision(BettingAction.Call, currentBet - playerBlindAmount);
        }


        // Method to get the action of the AI with the dalay time
        public PlayerDecision MakeFinalDecision(
            int potSize,
            int currentBet,
            List<Card> communityCards,
            int playerBlindAmount,
            string deal,
            Dictionary<string, int> playerChips,    // A mapping of the name and chips of a player
            List<string> folded,
            List<string> allIn,
            List<string> actionHistory,
            List<Card> cardList,
            string AIName,
            int handChips)
        {
            // Add a delay message
            Console.WriteLine($"{Name} is considering...");
            //Thread.Sleep(_delayTime);

            // Making the decision
            return MakeDecision(
                potSize,
                currentBet,
                communityCards,
                playerBlindAmount,
                deal,
                playerChips,
                folded,
                allIn,
                actionHistory)
            .GetAwaiter().GetResult();
        }
    }
}
