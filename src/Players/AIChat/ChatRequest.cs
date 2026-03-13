using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokerHandUIGame
{
    public class ChatRequest
    {
        public string model
        {
            get;
            set;
        }

        public int max_tokens
        {
            get;
            set;
        }

        public double temperature
        {
            get;
            set;
        }

        public ChatMessage[] messages
        {
            get;
            set;
        }
    }
}
