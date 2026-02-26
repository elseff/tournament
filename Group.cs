using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tournament
{
    public class Group
    {
        public int number;
        public Dictionary<int, Player> players = new Dictionary<int, Player>();
        public int realPlayersCount = 0;
        public int byeCount = 0;

        public Group(int number)
        {
            this.number = number;
        }
        public void ShufflePlayers()
        {
            
        }
    }
}
