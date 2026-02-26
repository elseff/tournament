using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tournament
{
    public class Match
    {
        public int number;
        public Player first;
        public Player second;
        public bool hasTwoPlayers;
        public Player bye;

        public Match(int number, Player first, Player second)
        {
            this.first = first;
            this.second = second;
            this.hasTwoPlayers = first != null && second != null;
            if(first.isBye)
            {
                this.bye = first;
            }else if (second.isBye)
            {
                this.bye = second;
            }
        }

        public override string ToString() => $"(№{number}) {first.fio}(г.{first.group})vs{second.fio}(г.{second.group})";
    }
}
