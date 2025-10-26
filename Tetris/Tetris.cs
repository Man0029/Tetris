using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Tetris
{
    public partial class MainMenuForm : Form
    {

        private string highScoresFile = Path.Combine(Application.StartupPath, "highscores.json");
        private List<Score> highScores = new List<Score>();
        public MainMenuForm()
        {
            InitializeComponent();
            LoadHighScores();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();

            Form1 gameForm = new Form1();

            gameForm.FormClosed += (s, args) => this.Show();

            gameForm.Show();
        }
        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        private void btnHigh_Click(object sender, EventArgs e)
        {
            ScoreFrm scoreFrm = new ScoreFrm(highScores);
            scoreFrm.ShowDialog();
            LoadHighScores();
        }
        private void LoadHighScores()
        {
            try
            {
                if (File.Exists(highScoresFile))
                {
                    string json = File.ReadAllText(highScoresFile);
                    highScores = JsonConvert.DeserializeObject<List<Score>>(json) ?? new List<Score>();
                }
                else
                {
                    highScores = new List<Score>();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load high scores: " + ex.Message);
                highScores = new List<Score>();
            }
        }
    }
}
