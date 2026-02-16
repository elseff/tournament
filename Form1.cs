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
    public partial class Form1 : Form
    {
        public int counter = 0;
        public int totalCount;
        public Dictionary<int, Player> players = new Dictionary<int, Player>();

        public Dictionary<int, Group> groups = new Dictionary<int, Group>();
        

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            comboBox1.SelectedIndex = 0;
            comboBox2.SelectedIndex = 3;
            button13.Enabled = false;
            label8.Text = "0";

            groups.Add(1, new Group(1));
            groups.Add(2, new Group(2));
            groups.Add(3, new Group(3));
            groups.Add(4, new Group(4));
            groups.Add(5, new Group(5));

            addPlayer(new Player(counter++, 1, "Иванов"));
            addPlayer(new Player(counter++, 1, "Петров"));
            addPlayer(new Player(counter++, 1, "Сидоров"));
            addPlayer(new Player(counter++, 2, "Терещ"));
            addPlayer(new Player(counter++, 2, "Смирнов"));
            addPlayer(new Player(counter++, 2, "Захаров"));
            addPlayer(new Player(counter++, 3, "Семенов"));
            addPlayer(new Player(counter++, 4, "Остапов"));
            addPlayer(new Player(counter++, 4, "Сергей)"));
            addPlayer(new Player(counter++, 4, "Злодей"));
            addPlayer(new Player(counter++, 5, "Добряк"));
            addPlayer(new Player(counter++, 5, "крутой"));
            addPlayer(new Player(counter++, 5, "Добрый"));
            addPlayer(new Player(counter++, 5, "Злой"));
            addPlayer(new Player(counter++, 5, "Штат"));
            addPlayer(new Player(counter++, 5, "Секрет"));
            addPlayer(new Player(counter++, 1, "Иванов"));
            addPlayer(new Player(counter++, 1, "Петров"));
            addPlayer(new Player(counter++, 1, "Сидоров"));
            addPlayer(new Player(counter++, 2, "Терещ"));
            addPlayer(new Player(counter++, 2, "Смирнов"));
            addPlayer(new Player(counter++, 2, "Захаров"));
            addPlayer(new Player(counter++, 3, "Семенов"));
            addPlayer(new Player(counter++, 4, "Остапов"));
            addPlayer(new Player(counter++, 4, "Сергей)"));
            addPlayer(new Player(counter++, 4, "Злодей"));
            addPlayer(new Player(counter++, 5, "Добряк"));
            addPlayer(new Player(counter++, 5, "крутой"));
            addPlayer(new Player(counter++, 5, "Добрый"));
            addPlayer(new Player(counter++, 5, "Злой"));
            addPlayer(new Player(counter++, 5, "Штат"));
            addPlayer(new Player(counter++, 5, "Секрет"));


        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == null || textBox1.Text.Length <= 0)
            {
                MessageBox.Show("Введите ФИО участника");
                return;
            }
            int id = counter++;
            int group = comboBox1.SelectedIndex+1;
            Player player = new Player(id, group, textBox1.Text);
            addPlayer(player);
            
            textBox1.Text = "";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            removePlayer(players[((Player)listBox1.SelectedItem).id]);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            clearGroup(1);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            removePlayer(players[((Player)listBox2.SelectedItem).id]);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            clearGroup(2);
        }

        private void button6_Click(object sender, EventArgs e)
        {
            removePlayer(players[((Player)listBox3.SelectedItem).id]);
        }

        private void button7_Click(object sender, EventArgs e)
        {
            clearGroup(3);
        }

        private void button8_Click(object sender, EventArgs e)
        {
            removePlayer(players[((Player)listBox4.SelectedItem).id]);
        }

        private void button9_Click(object sender, EventArgs e)
        {
            clearGroup(4);
        }
        private void button10_Click(object sender, EventArgs e)
        {
            removePlayer(players[((Player) listBox5.SelectedItem).id]);
        }

        private void button11_Click(object sender, EventArgs e)
        {
            clearGroup(5);
        }

        private void updateTotalCount()
        {
            totalCount = players.Count;
            if (int.Parse(comboBox2.Text) <= totalCount)
            {
                button1.Enabled = false;
                button13.Enabled = true;
            }
            else
            {
                button13.Enabled = false;
                button1.Enabled = true;
            }
            label8.Text = totalCount.ToString();
        }

        private void addPlayer(Player player)
        {
            players.Add(player.id, player);
            groups[player.group].players.Add(player.id, player);
            switch (player.group)
            {
                case 1:
                    updateListBox(listBox1, groups[player.group].players.Values.ToList<Player>());
                    break;
                case 2:
                    updateListBox(listBox2, groups[player.group].players.Values.ToList<Player>());
                    break;
                case 3:
                    updateListBox(listBox3, groups[player.group].players.Values.ToList<Player>());
                    break;
                case 4:
                    updateListBox(listBox4, groups[player.group].players.Values.ToList<Player>());
                    break;
                case 5:
                    updateListBox(listBox5, groups[player.group].players.Values.ToList<Player>());
                    break;
            }
            updateListBox(listBox6, players.Values.ToList<Player>());
            updateTotalCount();
        }

        private void removePlayer(Player player)
        {
            listBox6.DataSource = null;
            players.Remove(player.id);
            listBox6.DataSource = players.Values.ToList<Player>();
            switch (player.group)
            {
                case 1:
                    listBox1.DataSource = null;
                    groups[player.group].players.Remove(player.id);
                    updateListBox(listBox1, groups[player.group].players.Values.ToList<Player>());
                    break;
                case 2:
                    listBox2.DataSource = null;
                    groups[player.group].players.Remove(player.id);
                    updateListBox(listBox2, groups[player.group].players.Values.ToList<Player>());
                    break;
                case 3:
                    listBox3.DataSource = null;
                    groups[player.group].players.Remove(player.id);
                   updateListBox(listBox3, groups[player.group].players.Values.ToList<Player>());
                    break;
                case 4:
                    listBox5.DataSource = null;
                    groups[player.group].players.Remove(player.id);
                    updateListBox(listBox4, groups[player.group].players.Values.ToList<Player>());
                    break;
                case 5:
                    listBox5.DataSource = null;
                    groups[player.group].players.Remove(player.id);
                    updateListBox(listBox5, groups[player.group].players.Values.ToList<Player>());
                    break;
            }
            updateTotalCount();
        }

        private void clearGroup(int groupNumber)
        {
            foreach(KeyValuePair<int, Player> p in players.Where(p=>p.Value.group == groupNumber).ToList())
            {
                players.Remove(p.Value.id);
            }
            listBox6.DataSource = null;
            listBox6.DataSource = players.Values.ToList<Player>();

            switch (groupNumber)
            {
                case 1:
                    listBox1.DataSource = null;
                    groups[groupNumber].players.Clear();
                    updateListBox(listBox1, groups[groupNumber].players.Values.ToList<Player>());
                    break;
                case 2:
                    listBox2.DataSource = null;
                    groups[groupNumber].players.Clear();
                    updateListBox(listBox2, groups[groupNumber].players.Values.ToList<Player>());
                    break;
                case 3:
                    listBox3.DataSource = null;
                    groups[groupNumber].players.Clear();
                    updateListBox(listBox3, groups[groupNumber].players.Values.ToList<Player>());
                    break;
                case 4:
                    listBox4.DataSource = null;
                    groups[groupNumber].players.Clear();
                    updateListBox(listBox4, groups[groupNumber].players.Values.ToList<Player>());
                    break;
                case 5:
                    listBox5.DataSource = null;
                    groups[groupNumber].players.Clear();
                    updateListBox(listBox5, groups[groupNumber].players.Values.ToList<Player>());
                    break;
            }
            updateTotalCount();
        }

        private void updateListBox(ListBox listBox, object dataSource)
        {
            listBox.DataSource = null;
            listBox.DataSource = dataSource;
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (int.Parse(comboBox2.Text) <= totalCount)
            {
                button1.Enabled = false;
                button13.Enabled = true;
            }
            else
            {
                button13.Enabled = false;
                button1.Enabled = true;
            }
        }

        private Random rand = new Random();

        private List<Match> CreatePairs()
        {
            List<Match> pairs = new List<Match>();
            var tempGroups = new Dictionary<int, List<Player>>(); // ВРЕМЕННЫЕ копии!

            // 1. Создаем КОПИИ групп для обработки (группы НЕ изменяются!)
            for (int g = 1; g <= 5; g++)
            {
                if (groups.ContainsKey(g))
                {
                    tempGroups[g] = new List<Player>(groups[g].players.Values); // КОПИЯ!
                    Shuffle(tempGroups[g]);
                }
            }

            // 2. Парируем по группам слева→направо
            for (int groupNum = 1; groupNum <= 5; groupNum++)
            {
                if (!tempGroups.ContainsKey(groupNum)) continue;

                var currentGroup = tempGroups[groupNum];

                // Пары внутри группы
                while (currentGroup.Count >= 2)
                {
                    Player p1 = currentGroup[0];
                    Player p2 = currentGroup[1];
                    pairs.Add(new Match(p1, p2));
                    currentGroup.RemoveRange(0, 2);
                }

                // Остался 1? Берем из следующей группы (ТОЛЬКО из копии!)
                if (currentGroup.Count == 1 && groupNum < 5)
                {
                    int nextGroup = groupNum + 1;
                    if (tempGroups.ContainsKey(nextGroup) && tempGroups[nextGroup].Count > 0)
                    {
                        Player leftover = currentGroup[0];
                        Player partner = tempGroups[nextGroup][0];
                        pairs.Add(new Match(leftover, partner));
                        tempGroups[nextGroup].RemoveAt(0); // Только из КОПИИ!
                    }
                }
            }

            return pairs;
        }


        private void Shuffle(List<Player> list)
        {
            int n = list.Count;
            while (n > 1)
            {
                n--;
                int k = rand.Next(n + 1);
                Player value = list[k];
                list[k] = list[n];
                list[n] = value;
            }
        }

        // Кнопка для создания пар (добавить в Form1)
        private void buttonCreatePairs_Click(object sender, EventArgs e)
        {
            // Проверяем корректность заполнения (как в button13)
            if (!IsValidGroups())
            {
                MessageBox.Show("Заполнено неверно! Проверьте группы.");
                return;
            }

            var pairs = CreatePairs();

            // ГРУППЫ НЕ ИЗМЕНЯЮТСЯ - НЕ нужно UpdateAllListBoxes()!
            new TournamentGrid(totalCount, pairs).Show();
            MessageBox.Show($"Создано {pairs.Count} пар из {totalCount} игроков:\n\n" +
                           string.Join("\n", pairs.Select((p, i) => $"{i + 1}. ({p.first.id}){p.first.fio} vs ({p.second.id}){p.second.fio}")));
        }

        private bool IsValidGroups()
        {
            bool valid = true;
            bool checkNext = true;

            if (listBox1.Items.Count % 2 == 1)
            {
                valid = valid && listBox2.Items.Count > 0;
                checkNext = false;
            }
            if (checkNext && listBox2.Items.Count % 2 == 1)
            {
                valid = valid && listBox3.Items.Count > 0;
                checkNext = false;
            }
            if (checkNext && listBox3.Items.Count % 2 == 1)
            {
                valid = valid && listBox4.Items.Count > 0;
                checkNext = false;
            }
            if (checkNext && listBox4.Items.Count % 2 == 1)
            {
                valid = valid && listBox5.Items.Count > 0;
            }
            return valid;
        }

        private void UpdateAllListBoxes()
        {
            updateListBox(listBox1, groups[1].players.Values.ToList<Player>());
            updateListBox(listBox2, groups[2].players.Values.ToList<Player>());
            updateListBox(listBox3, groups[3].players.Values.ToList<Player>());
            updateListBox(listBox4, groups[4].players.Values.ToList<Player>());
            updateListBox(listBox5, groups[5].players.Values.ToList<Player>());
            updateListBox(listBox6, players.Values.ToList<Player>());
        }

    }
}
