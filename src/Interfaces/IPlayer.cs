using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokerHandUIGame.Interfaces 
{ 
    public interface IPlayer 
    { 
        string Name 
        {
            get; 
        }

        int Chips 
        {
            get; 
        }

        List<Card> PlayerHand 
        {
            get;
        }

        public int TotalBet
        {
            get;
        }



        void Bet(int amount); 

        void TakeChips(int amount);

        void SetFolded(bool folded); 

        bool IsFolded(); bool IsAllIn(); 

        void SetCards(List<Card> cards);
        void AllInState();
    } 
}
