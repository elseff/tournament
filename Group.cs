using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Tournament
{
    public class Group
    {
        public int number;
        public Dictionary<int, Player> players = new Dictionary<int, Player>();
        public int realPlayersCount = 0;
        public int byeCount = 0;
        [JsonIgnore]
        public ListBox listbox;

        public Group(int number, ListBox listbox)
        {
            this.number = number;
            this.listbox = listbox;
        }

        public void addPlayer(Player player)
        {
            players.Add(player.id, player);
            
            if (player.isBye)
            {
                byeCount += 1;
            }
            else
            {
                realPlayersCount += 1;
            }
            updateListBox();
        }

        public void removePlayer(Player player)
        {
            if (player.isBye)
            {
                byeCount -= 1;
            }
            else
            {
                realPlayersCount -= 1;
            }
            
            players.Remove(player.id);
            updateListBox();
        }

        public void clearGroup()
        {
            listbox.DataSource = null;
            players.Clear();
            updateListBox();
            byeCount = 0;
            realPlayersCount = 0;
        }

        public void updateListBox()
        {
            listbox.DataSource = null;
            listbox.DataSource = players.Values.ToList<Player>();
        }


        public void ShufflePlayers()
        {
            
        }
    }
}
