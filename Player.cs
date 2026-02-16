using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tournament
{
    public class Player
    {
        public string fio;
        public int id;
        public int group;

        public Player(int id, int group, string fio)
        {
            this.id = id;
            this.group = group;
            this.fio = fio;
        }

        public override string ToString() => $"({id}) {fio} (гр.{group})";
    }
}
