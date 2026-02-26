using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tournament
{
    public class Round
    {
        int number;
        Dictionary<int, Match> winnerBracketMatches;
        Dictionary<int, Match> loserBracketMatches;
        public Round(int number)
        {
            this.number = number;
            this.winnerBracketMatches = new Dictionary<int, Match>();
            this.loserBracketMatches = new Dictionary<int, Match>();
        }

        public Round(int number, List<Match> winnerBracketMatches, List<Match> loserBracketMatches)
        {
            this.number = number;
            this.winnerBracketMatches = new Dictionary<int, Match>();
            foreach(Match m in winnerBracketMatches)
            {
                this.winnerBracketMatches.Add(m.number, m);
            }
            foreach (Match m in loserBracketMatches)
            {
                this.loserBracketMatches.Add(m.number, m);
            }
        }

        public Round(int number, Dictionary<int, Match> winnerBracketMatches, Dictionary<int, Match> loserBracketMatches)
        {
            this.number = number;
            this.winnerBracketMatches = winnerBracketMatches;
            this.loserBracketMatches = loserBracketMatches;
        }

    }
}
