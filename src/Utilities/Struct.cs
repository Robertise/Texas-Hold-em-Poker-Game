using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokerHandUIGame.Utilities
{  
    //                                                  //
    //        THIS IS USED TO STORE ALL STRUCTS         //
    //                                                  //


    // This struct is used for the Hand.... classes 
    public struct HandValue
    {
        public int HandScore
        {
            get;
            set;
        }

        public int HighCardValue
        {
            get;
            set;
        }

        public List<Card> BestHand
        {
            get;
            set;
        }
    }
}
