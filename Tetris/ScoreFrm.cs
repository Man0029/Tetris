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
    public partial class ScoreFrm : Form
    {
        private List<Score> scores;
        private string highScoresFile = Path.Combine(Application.StartupPath, "highscores.json");
        public ScoreFrm(List<Score> highScores)
        {
            InitializeComponent();
            scores = highScores ?? new List<Score>();
            LoadScores();
        }

        private void ScoreFrm_Load(object sender, EventArgs e)
        {

        }

        private void LoadScores()
        {
            listViewScores.Items.Clear();
            foreach (var score in scores)
            {
                var item = new ListViewItem(score.Points.ToString());
                item.SubItems.Add(score.Date.ToString("dd/MM/yyyy HH:mm"));
                item.SubItems.Add(score.PlayerName);
                item.SubItems.Add(score.MaxLevel.ToString());
                item.SubItems.Add(score.LinesCleared.ToString());
                listViewScores.Items.Add(item);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc muốn xóa toàn bộ scores?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                scores.Clear();
                File.WriteAllText(highScoresFile, JsonConvert.SerializeObject(scores));
                LoadScores();
            }
        }
    }
}
