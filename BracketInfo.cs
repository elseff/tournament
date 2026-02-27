using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tournament
{
    public class BracketInfo
    {
        public int playersCount;
        public int bracketSize;
        public bool isPerfectBracket;
        public int byeCount;
        public int pairedPlayers;
        public int notPairedPlayers;

        public BracketInfo(int playersCount, int bracketSize, int byeCount, bool perfect, int pairedPlayers, int notPairedPlayers)
        {
            this.playersCount = playersCount;
            this.bracketSize = bracketSize;
            this.byeCount = byeCount;
            this.isPerfectBracket = perfect;
            this.pairedPlayers = pairedPlayers;
            this.notPairedPlayers = notPairedPlayers;
        }

        public static BracketInfo convertToBracketInfo(int playersCount)
        {
            if (playersCount < 2 || playersCount > 64)
            {
                return null;
            }
            int bracketSize = 0;
            bool perfect = false;
            if (playersCount >= 2 && playersCount <= 4)
            {
                bracketSize = 4;
                perfect = true;
            }
            else if (playersCount >= 4 && playersCount <= 6)
            {
                bracketSize = 6;
            }
            else if (playersCount >= 4 && playersCount <= 8)
            {
                bracketSize = 8;
                perfect = true;
            }
            else if (playersCount >= 8 && playersCount <= 12)
            {
                bracketSize = 12;
            }
            else if (playersCount >= 12 && playersCount <= 16)
            {
                bracketSize = 16;
                perfect = true;
            }
            else if (playersCount >= 16 && playersCount <= 24)
            {
                bracketSize = 24;
            }
            else if (playersCount >= 24 && playersCount <= 32)
            {
                bracketSize = 32;
                perfect = true;
            }
            else if (playersCount >= 32 && playersCount <= 48)
            {
                bracketSize = 48;
            }
            else if (playersCount >= 48 && playersCount <= 64)
            {
                bracketSize = 64;
                perfect = true;
            }
            int pairedPlayers = 0;
            int notPairedPlayers = 0;
            if (!perfect)
            {
                pairedPlayers = (bracketSize * 2) / 3;
                notPairedPlayers = bracketSize - pairedPlayers;
            }
            else
            {
                pairedPlayers = bracketSize;
                notPairedPlayers = 0;
            }
            int byeCount = bracketSize - playersCount;

            return new BracketInfo(playersCount, bracketSize, byeCount, perfect, pairedPlayers, notPairedPlayers);
        }

        public override string ToString()
        {
            return $"Bracket: {playersCount} players, Bracket Size: {bracketSize}, Byes: {byeCount}, PerfectBracket: {isPerfectBracket}";
        }
    }
}
