using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Tournament
{
    public partial class MainForm : Form
    {
        public int counter = 0;
        public Dictionary<int, Player> players = new Dictionary<int, Player>();
        public Dictionary<int, Group> groups = new Dictionary<int, Group>();

        public MainForm()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            playerGroupCombobox.SelectedIndex = 0;
            countPlayersLabel.Text = "0";

            groups.Add(1, new Group(1, firstGroupListbox));
            groups.Add(2, new Group(2, secondGroupListbox));
            groups.Add(3, new Group(3, thirdGroupListbox));
            groups.Add(4, new Group(4, fourthGroupListbox));
            groups.Add(5, new Group(5, fifthGroupListbox));

            addPlayer(new Player(counter++, 1, "Иванов", false));
            addPlayer(new Player(counter++, 1, "Петров", false));
            addPlayer(new Player(counter++, 1, "Сидоров", false));
            addPlayer(new Player(counter++, 2, "Терещ", false));
            addPlayer(new Player(counter++, 2, "Смирнов", false));
            addPlayer(new Player(counter++, 2, "Захаров", false));
            addPlayer(new Player(counter++, 3, "Семенов", false));
            addPlayer(new Player(counter++, 4, "Остапов", false));
            addPlayer(new Player(counter++, 4, "Сергей12", false));
            addPlayer(new Player(counter++, 1, "Петров", false));
            addPlayer(new Player(counter++, 1, "Сидоров", false));
            addPlayer(new Player(counter++, 2, "Терещ", false));
            addPlayer(new Player(counter++, 2, "Смирнов", false));
            addPlayer(new Player(counter++, 2, "Захаров", false));
            addPlayer(new Player(counter++, 3, "Семенов123", false));
            addPlayer(new Player(counter++, 4, "Остапов", false));
            addPlayer(new Player(counter++, 4, "Сергей)", false));
            addPlayer(new Player(counter++, 4, "Злодей", false));
            addPlayer(new Player(counter++, 5, "Добряк", false));
            addPlayer(new Player(counter++, 5, "крутой", false));
            addPlayer(new Player(counter++, 5, "Добрый", false));
            addPlayer(new Player(counter++, 5, "Злой", false));
            addPlayer(new Player(counter++, 5, "Штат", false));
            addPlayer(new Player(counter++, 5, "Секрет", false));
        }

        private void updateTotalCount()
        {
            countPlayersLabel.Text = players.Count.ToString();
        }

        private void addPlayer(Player player)
        {
            players.Add(player.id, player);
            groups[player.group].addPlayer(player);
            updateListBox(allPlayersListbox, players.Values.ToList<Player>());
        }

        private void removePlayer(Player player)
        {
            groups[player.group].removePlayer(player);
            players.Remove(player.id);
            updateListBox(allPlayersListbox, players.Values.ToList<Player>());
        }

        private void clearGroup(int groupNumber)
        {
            foreach (KeyValuePair<int, Player> p in players.Where(p => p.Value.group == groupNumber).ToList())
            {
                players.Remove(p.Value.id);
            }
            groups[groupNumber].clearGroup();
            updateListBox(allPlayersListbox, players.Values.ToList<Player>()); 
        }

        private void updateListBox(ListBox listBox, object dataSource)
        {
            listBox.DataSource = null;
            listBox.DataSource = dataSource;
            updateTotalCount();
        }

        private List<Match> CreatePairs(BracketInfo bracketInfo)
        {
            List<Match> pairs = new List<Match>();

            var tempGroups = Utils.deepCopy(groups);

            if (!bracketInfo.isPerfectBracket)
            {

            }

            for (int i = 0; i < tempGroups.Values.Count; i++)
            {
                Group group = tempGroups.Values.ElementAt(i);
                for (int j = 0; j < group.players.Count; j++)
                {
                    if (group.byeCount > 0)
                    {

                    }
                    else
                    {

                    }
                }
            }

            return pairs;
        }

        private void createByes(BracketInfo bracketInfo)
        {
            if (bracketInfo == null || bracketInfo.byeCount == 0)
            {
                return;
            }
            int tempByeCount = bracketInfo.byeCount;
            int startGroupIndex = 1;
            Group currentGroup = groups[startGroupIndex];

            while (tempByeCount > 0)
            {
                currentGroup = groups[startGroupIndex];
                if (currentGroup.realPlayersCount <= currentGroup.byeCount)
                {
                    startGroupIndex++;
                    continue;
                }
                addPlayer(new Player(counter++, startGroupIndex, "BYE", true));
                tempByeCount--;
            }
        }

        private void UpdateAllListBoxes()
        {
            foreach (Group group in groups.Values) 
            {
                group.updateListBox();
            }
            updateListBox(allPlayersListbox, players.Values.ToList<Player>());
        }
















        //     /$$$$$$$  /$$   /$$ /$$$$$$$$ /$$$$$$$$ /$$$$$$  /$$   /$$        /$$$$$$  /$$       /$$$$$$  /$$$$$$  /$$   /$$       /$$   /$$  /$$$$$$  /$$   /$$ /$$$$$$$  /$$       /$$$$$$$$ /$$$$$$$   /$$$$$$ 
        //    | $$__  $$| $$  | $$|__  $$__/|__  $$__//$$__  $$| $$$ | $$       /$$__  $$| $$      |_  $$_/ /$$__  $$| $$  /$$/      | $$  | $$ /$$__  $$| $$$ | $$| $$__  $$| $$      | $$_____/| $$__  $$ /$$__  $$
        //    | $$  \ $$| $$  | $$   | $$      | $$  | $$  \ $$| $$$$| $$      | $$  \__/| $$        | $$  | $$  \__/| $$ /$$/       | $$  | $$| $$  \ $$| $$$$| $$| $$  \ $$| $$      | $$      | $$  \ $$| $$  \__/
        //    | $$$$$$$ | $$  | $$   | $$      | $$  | $$  | $$| $$ $$ $$      | $$      | $$        | $$  | $$      | $$$$$/        | $$$$$$$$| $$$$$$$$| $$ $$ $$| $$  | $$| $$      | $$$$$   | $$$$$$$/|  $$$$$$ 
        //    | $$__  $$| $$  | $$   | $$      | $$  | $$  | $$| $$  $$$$      | $$      | $$        | $$  | $$      | $$  $$        | $$__  $$| $$__  $$| $$  $$$$| $$  | $$| $$      | $$__/   | $$__  $$ \____  $$
        //    | $$  \ $$| $$  | $$   | $$      | $$  | $$  | $$| $$\  $$$      | $$    $$| $$        | $$  | $$    $$| $$\  $$       | $$  | $$| $$  | $$| $$\  $$$| $$  | $$| $$      | $$      | $$  \ $$ /$$  \ $$
        //    | $$$$$$$/|  $$$$$$/   | $$      | $$  |  $$$$$$/| $$ \  $$      |  $$$$$$/| $$$$$$$$ /$$$$$$|  $$$$$$/| $$ \  $$      | $$  | $$| $$  | $$| $$ \  $$| $$$$$$$/| $$$$$$$$| $$$$$$$$| $$  | $$|  $$$$$$/
        //    |_______/  \______/    |__/      |__/   \______/ |__/  \__/       \______/ |________/|______/ \______/ |__/  \__/      |__/  |__/|__/  |__/|__/  \__/|_______/ |________/|________/|__/  |__/ \______/ 
        

        private void addPlayerButton_Click(object sender, EventArgs e)
        {
            if (addPlayerTextbox.Text == null || addPlayerTextbox.Text.Length <= 0)
            {
                MessageBox.Show("Введите ФИО участника");
                return;
            }
            int id = counter++;
            int group = playerGroupCombobox.SelectedIndex + 1;
            Player player = new Player(id, group, addPlayerTextbox.Text, false);
            addPlayer(player);

            addPlayerTextbox.Text = "";
        }

        private void firstGroupRemovePlayerButton_Click(object sender, EventArgs e)
        {
            removePlayer(players[((Player)firstGroupListbox.SelectedItem).id]);
        }

        private void firstGroupClearButton_Click(object sender, EventArgs e)
        {
            clearGroup(1);
        }

        private void secondGroupRemovePlayerButton_Click(object sender, EventArgs e)
        {
            removePlayer(players[((Player)secondGroupListbox.SelectedItem).id]);
        }

        private void secondGroypClearButton_Click(object sender, EventArgs e)
        {
            clearGroup(2);
        }

        private void thirdGroypRemovePlayerButton_Click(object sender, EventArgs e)
        {
            removePlayer(players[((Player)thirdGroupListbox.SelectedItem).id]);
        }

        private void thirdGroupClearButton_Click(object sender, EventArgs e)
        {
            clearGroup(3);
        }

        private void fourthGroupRemovePlayerButton_Click(object sender, EventArgs e)
        {
            removePlayer(players[((Player)fourthGroupListbox.SelectedItem).id]);
        }

        private void fourthGroupClearButton_Click(object sender, EventArgs e)
        {
            clearGroup(4);
        }
        private void fifthGroupRemovePlayerButton_Click(object sender, EventArgs e)
        {
            removePlayer(players[((Player)fifthGroupListbox.SelectedItem).id]);
        }

        private void fifthGroupClearButton_Click(object sender, EventArgs e)
        {
            clearGroup(5);
        }


        private void updateListsButton_Click(object sender, EventArgs e)
        {
            this.UpdateAllListBoxes();
        }

        private void CreatePairsButton_Click(object sender, EventArgs e)
        {
            MessageBox.Show(players.Count.ToString());

            BracketInfo bracketInfo = BracketInfo.convertToBracketInfo(players.Count);
            MessageBox.Show(bracketInfo.ToString());

            this.createByes(bracketInfo);
            var pairs = CreatePairs(bracketInfo);


            // ГРУППЫ НЕ ИЗМЕНЯЮТСЯ - НЕ нужно UpdateAllListBoxes()!
            //new TournamentGrid(totalCount, pairs).Show();
            //MessageBox.Show($"Создано {pairs.Count} пар из {totalCount} игроков:\n\n" +
            //               string.Join("\n", pairs.Select((p, i) => $"{i + 1}. ({p.first.id}){p.first.fio} vs ({p.second.id}){p.second.fio}")));
        }
    }
}
