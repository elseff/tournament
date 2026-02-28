using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tournament
{
    public class Triplet
    {
        public Player first;
        public Player second;
        public Player third;

        public Triplet()
        {

        }

        public Triplet(Player first, Player second, Player third)
        {
            this.first = first;
            this.second = second;
            this.third = third;
        }
    }
}
