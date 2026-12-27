using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Perfect_maze
{
    public partial class Scoreboard : Form
    {
        public Scoreboard()
        {
            InitializeComponent();
            DoubleBuffered = true;
            TPlayerLog.Load();
            comboBox1.DataSource = Enum.GetValues(typeof(TSession.DiffLvls));
            comboBox2.DataSource = Enum.GetValues(typeof(TSession.Modes));
            RefreshScoreboard();
        }

        private void Scoreboard_Load(object sender, EventArgs e)
        {
            RefreshScoreboard();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Main_Menu form2 = new Main_Menu();
            form2.Show();
            Close();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshScoreboard();
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshScoreboard();
        }

        private void RefreshScoreboard()
        {
            if (comboBox1.SelectedItem == null || comboBox2.SelectedItem == null)
                return;
            var selectedDiff = (TSession.DiffLvls)comboBox1.SelectedItem;
            var selectedMode = (TSession.Modes)comboBox2.SelectedItem;
            flowLayoutPanel1.SuspendLayout();
            flowLayoutPanel1.Controls.Clear();
            var top10 = TPlayerLog.GetAll()
                .Where(s => s.Level == selectedDiff && s.Mode == selectedMode)
                .OrderBy(s => s.Time)
                .Take(10)
                .ToList();
            for (int i = 0; i < top10.Count; i++)
            {
                var entry = top10[i];
                var row = new ScoreRow
                {
                    Rank = $"#{i + 1}",
                    PlayerName = entry.Name,
                    Time = entry.Time.ToString(@"mm\:ss\.ff"),
                    PlayedAt = entry.PlayedAt.ToShortDateString()
                };
                row.SetRankStyle(i + 1);
                flowLayoutPanel1.Controls.Add(row);
            }
            flowLayoutPanel1.ResumeLayout();
        }
    }
}
