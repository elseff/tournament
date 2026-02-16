using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Tournament
{
    public partial class TournamentGrid : Form
    {
        private List<Match> pairs;
        public Panel mainPanel;
        public Panel contentPanel;
        int panelWidth = 0;
        int panelHeight = 0;
        int borderMargin = 0;
        int blockMargin = 0;
        int extraHorizontalMargin = 0;
        int leftX = 0;

        List<GridLevel> levels = new List<GridLevel>();
        public TournamentGrid(int totalCount, List<Match> nodes)
        {
            InitializeComponent();  // ДОЛЖЕН быть ПЕРВЫМ!
            this.pairs = nodes;

            // НЕ вызываем Load здесь!
            this.Text = $"Турнирная сетка ({pairs.Count} пар)";
            this.Size = new Size(1280, 720);
            extraHorizontalMargin = 50;
            if (pairs.Count == 8 || pairs.Count == 16)
            {
                panelWidth = 150;
                panelHeight = 50;
                borderMargin = 20;
                blockMargin = 25;

                leftX = borderMargin;
            }
            else if (pairs.Count == 4)
            {
                panelWidth = 200;
                panelHeight = 100;
                borderMargin = 50;
                blockMargin = 25;

                leftX = borderMargin;
            }
            else if (pairs.Count == 2)
            {
                panelWidth = 200;
                panelHeight = 100;
                borderMargin = 50;
                blockMargin = 25;

                leftX = borderMargin;
            }
        }

        private void TournamentGrid_Load(object sender, EventArgs e)
        {
            mainPanel = new CustomPanel();
            mainPanel.Location = new Point(0, 0);
            //mainPanel.Size = new Size(1260, 720);  // Размер формы
            mainPanel.AutoScroll = true;  // ✅ ТОЛЬКО ЭТО нужно!
            //mainPanel.BackColor = Color.Transparent;
            this.BackgroundImage = Properties.Resources.bilyard;
            this.BackgroundImageLayout = ImageLayout.Stretch;

            // ✅ ОТКЛЮЧАЕМ МЕРЦАНИЕ
            this.DoubleBuffered = true;
            this.SetStyle(ControlStyles.AllPaintingInWmPaint |
                              ControlStyles.UserPaint |
                              ControlStyles.OptimizedDoubleBuffer, true);
            mainPanel.Dock = DockStyle.Fill;
            this.Controls.Add(mainPanel);  // ✅ Добавляем на форму ПЕРВЫМ!

            contentPanel = new CustomPanel();
            contentPanel.Location = new Point(0, 0);
            contentPanel.Size = new Size(2000, borderMargin + (pairs.Count * (panelHeight * 2 + blockMargin)));
            //contentPanel.BackColor = Color.Transparent;
            //contentPanel.Size = new Size(1200, borderMargin * 2 + (pairs.Count * (panelHeight * 2 + blockMargin)) * 2);
            //contentPanel.BackgroundImage = Properties.Resources.bilyard;
            //contentPanel.BackgroundImageLayout = ImageLayout.Stretch;
            //contentPanel.AutoScroll = true;

            mainPanel.Controls.Add(contentPanel);




            for (int i = 0; i < pairs.Count; i++)
            {
                Panel panel = new CustomPanel();
                panel.BorderStyle = BorderStyle.Fixed3D;
                panel.Size = new Size(panelWidth, panelHeight);
                panel.BackColor = Color.Gray;
                panel.Location = new Point(leftX, borderMargin + (panelHeight * 2 + blockMargin) * i);
                //panel.Click += Panel_Click;

                Label label = new Label();
                label.Location = new Point(10, 20);
                label.ForeColor = Color.Black;
                Player first = pairs[i].first;
                label.Text = first.ToString();
                panel.Controls.Add(label);
                contentPanel.Controls.Add(panel);

                Panel panel1 = new CustomPanel();
                panel1.BorderStyle = BorderStyle.Fixed3D;
                panel1.Size = new Size(panelWidth, panelHeight);
                panel1.BackColor = Color.LightGray;
                panel1.Location = new Point(leftX, borderMargin + panelHeight + (panelHeight * 2 + blockMargin) * i);
                //panel1.Click += Panel_Click;

                Label label1 = new Label();
                label1.Location = new Point(10, 20);
                label1.ForeColor = Color.Black;
                Player second = pairs[i].second;
                label1.Text = second.ToString();
                panel1.Controls.Add(label1);
                contentPanel.Controls.Add(panel1);
            }


            int temp = pairs.Count;
            int counter = 0;
            int totalFirstLevelHeight = (panelHeight * 2 * pairs.Count + ((pairs.Count - 1) * blockMargin));
            for (int i = temp / 2; i >= 1; i /= 2)
            {
                int totalNextLevelHeight = (panelHeight * 2 * i + ((i - 1) * blockMargin));
                int startY = totalFirstLevelHeight / 2 - totalNextLevelHeight / 2;
                for (int j = 0; j < i; j++)
                {
                    Panel panel = new CustomPanel();
                    panel.BorderStyle = BorderStyle.Fixed3D;
                    panel.Size = new Size(panelWidth, panelHeight);
                    panel.BackColor = Color.Gray;
                    int x = borderMargin + panelWidth + blockMargin + (extraHorizontalMargin * (counter + 1)) + (panelWidth + blockMargin) * counter;
                    int y = startY + borderMargin + (panelHeight * 2 + blockMargin) * j;
                    panel.Location = new Point(x, y);

                    contentPanel.Controls.Add(panel);

                    Panel panel1 = new CustomPanel();
                    panel1.BorderStyle = BorderStyle.Fixed3D;
                    panel1.Size = new Size(panelWidth, panelHeight);
                    panel1.BackColor = Color.LightGray;
                    int x1 = borderMargin + panelWidth + blockMargin + (extraHorizontalMargin * (counter + 1)) + (panelWidth + blockMargin) * counter;
                    int y1 = startY + borderMargin + panelHeight + (panelHeight * 2 + blockMargin) * j;
                    panel1.Location = new Point(x1, y1);
                    contentPanel.Controls.Add(panel1);
                }
                counter++;
            }
        }
    }
}
