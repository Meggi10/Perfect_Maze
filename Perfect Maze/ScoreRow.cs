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
    public partial class ScoreRow : UserControl
    {
        public string Rank { set => label1.Text = value; }
        public string PlayerName { set => label2.Text = value; }
        public string Time { set => label3.Text = value; }
        public string PlayedAt { set => label4.Text = value; }
        public ScoreRow()
        {
            InitializeComponent();
        }
        public void SetRankStyle(int position)
        {
            if (position == 1) label1.ForeColor = Color.Gold;
            else if (position == 2) label1.ForeColor = Color.Silver;
            else if (position == 3) label1.ForeColor = Color.SandyBrown;
        }
    }
}
