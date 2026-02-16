using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tournament
{
    public class Match
    {
        public Player first;
        public Player second;

        public Match(Player first, Player second)
        {
            this.first = first;
            this.second = second;
        }
    }
}
