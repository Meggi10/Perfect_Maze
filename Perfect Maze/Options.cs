using NAudio.Wave;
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
    public partial class Options : Form
    {
        private readonly TGameSoundtrack soundtrack = new TGameSoundtrack();
        public Options()
        {
            InitializeComponent();
            DoubleBuffered = true;
            musicTrackBar.Value = (int)(soundtrack.Volume * 100);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Main_Menu form2 = new Main_Menu();
            form2.Show();
            Close();
        }

        private void musicTrackBar_Scroll(object sender, EventArgs e)
        {
            TGameSettings.SavedVolume = musicTrackBar.Value / 100f;
            TGameSettings.Soundtrack.Volume = TGameSettings.SavedVolume;
            if (TGameSettings.Soundtrack.Volume == 0.0f)
                checkBox1.Checked = true;
            else if (TGameSettings.Soundtrack.Volume > 0.0f)
                checkBox1.Checked = false;
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            TGameSettings.IsMuted = checkBox1.Checked;
            TGameSettings.Soundtrack.Volume = TGameSettings.IsMuted ? 0f : TGameSettings.SavedVolume;
        }

        private void Options_Load(object sender, EventArgs e)
        {
            musicTrackBar.Value = (int)(TGameSettings.SavedVolume * 100);
            checkBox1.Checked = TGameSettings.IsMuted;
        }
    }
}
