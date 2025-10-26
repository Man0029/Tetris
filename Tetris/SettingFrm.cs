using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Tetris
{
    public partial class SettingFrm : Form
    {
        public SettingFrm()
        {
            InitializeComponent();
        }
        private void SettingFrm_Load(object sender, EventArgs e)
        {
            chkMusic.Checked = Properties.Settings.Default.MusicEnabled;
            trackVolume.Value = Properties.Settings.Default.MusicVolume;

            chkSFX.Checked = Properties.Settings.Default.SfxEnabled;
            trackVolumeSFX.Value = Properties.Settings.Default.SfxVolume;

            chkAutoLevel.Checked = Properties.Settings.Default.AutoLevelEnabled;

            numStartingLevel.Value = Properties.Settings.Default.StartingLevel;

        }

        private void chkMusic_CheckedChanged(object sender, EventArgs e)
        {
            if (chkMusic.Checked)
            {
                MusicManager.IsMuted = false;
                MusicManager.Play();
            }
            else
            {
                MusicManager.IsMuted = true;
                MusicManager.Pause();
            }
        }

        private void trackVolume_Scroll(object sender, EventArgs e)
        {
            MusicManager.Volume = trackVolume.Value;
        }

        private void chkSFX_CheckedChanged(object sender, EventArgs e)
        {
            bool enabled = chkSFX.Checked;
            SoundManager.SetMuted(!enabled);
        }

        private void trackVolumeSFX_Scroll(object sender, EventArgs e)
        {
            int volume = trackVolumeSFX.Value;
            SoundManager.SetVolume(volume);
        }
        private void btnOK_Click(object sender, EventArgs e)
        {
            Properties.Settings.Default.MusicEnabled = chkMusic.Checked;
            Properties.Settings.Default.MusicVolume = trackVolume.Value;

            Properties.Settings.Default.SfxEnabled = chkSFX.Checked;
            Properties.Settings.Default.SfxVolume = trackVolumeSFX.Value;

            Properties.Settings.Default.AutoLevelEnabled = chkAutoLevel.Checked;
            Properties.Settings.Default.StartingLevel = (int)numStartingLevel.Value;
            Properties.Settings.Default.Save();
        }

        private void chkAutoLevel_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void numStartingLevel_ValueChanged(object sender, EventArgs e)
        {

        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
