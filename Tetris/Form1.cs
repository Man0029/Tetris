using Microsoft.VisualBasic;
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
using WMPLib;

namespace Tetris
{
    public partial class Form1 : Form
    {
        private readonly GameState gameState = new GameState(22,10);
        private readonly int tileSize = 25;
        private int gridRows = 22;
        private int gridColumns = 10;
        private readonly Color[] tileColors = new Color[]
        {
        Color.White,    // 0: ô trống
        Color.Cyan,     // 1: Khối I
        Color.Blue,     // 2: Khối J
        Color.Orange,   // 3: Khối L
        Color.Yellow,   // 4: Khối O
        Color.Green,    // 5: Khối S
        Color.Purple,   // 6: Khối T
        Color.Red,      // 7: Khối Z
        };
        private readonly Timer gameTimer = new Timer();

        private string highScoresFile = Path.Combine(Application.StartupPath, "highscores.json");
        private List<Score> highScores = new List<Score>();

        public Form1()
        {
            InitializeComponent();
            gameTimer.Interval = 200;
            gameTimer.Tick += GameTimer_Tick;
            gameTimer.Start();
            gameState = new GameState(22,10);
            gameBoardPictureBox.Width = gridColumns * tileSize;
            gameBoardPictureBox.Height = gridRows * tileSize;
            gameState.LevelUpEvent += OnLevelUp;
            this.DoubleBuffered = true;
            LoadHighScores();
            SetTimerInterval();
            UpdateUI();
        }

        private void UpdateUI()
        {
            scoreLabel.Text = "Score: " + gameState.Score.ToString();
            levelLabel.Text = "Level: " + gameState.Level.ToString();
            gameBoardPictureBox.Invalidate();
            nextBlockPictureBox.Invalidate();
        }

        private void GameTimer_Tick(object sender, EventArgs e)
        {
            gameState.MoveBlockDown();
            UpdateUI();

            if (gameState.GameOver)
            {
                gameTimer.Stop();
                ShowGameOver();


            }
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            string musicPath = Application.StartupPath + "\\Resources\\bgm.mp3";
            MusicManager.Init(musicPath);
            SoundManager.Init();

            MusicManager.Volume = Properties.Settings.Default.MusicVolume;
            MusicManager.IsMuted = !Properties.Settings.Default.MusicEnabled;

            SoundManager.SetMuted(!Properties.Settings.Default.SfxEnabled);
            SoundManager.SetVolume(Properties.Settings.Default.SfxVolume);

            gameBoardPictureBox.Width = gridColumns * tileSize;
            gameBoardPictureBox.Height = gridRows * tileSize;

            if (Properties.Settings.Default.MusicEnabled)
                MusicManager.Play();
        }
        private void FormMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            Properties.Settings.Default.MusicEnabled = !MusicManager.IsMuted;
            Properties.Settings.Default.MusicVolume = MusicManager.Volume;

            Properties.Settings.Default.SfxEnabled = !SoundManager.IsMuted;
            Properties.Settings.Default.SfxVolume = SoundManager.GetVolume;

            Properties.Settings.Default.Save();
            if (gameState.Score > 0)
            {
                UpdateHighScores(gameState.Score, gameState.Level, gameState.TotalLinesCleared, "Anonymous");
            }
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (gameState.GameOver)
            {
                return;
            }
            if (!gameTimer.Enabled)
            {
                switch(e.KeyCode)
                {
                    case Keys.R:
                        gameTimer.Start();
                        break;
                }
            }
            if (gameTimer.Enabled)
            {
                switch (e.KeyCode)
                {
                    case Keys.Left:
                        gameState.MoveBlockLeft();
                        break;
                    case Keys.Right:
                        gameState.MoveBlockRight();
                        break;
                    case Keys.Down:
                        gameState.MoveBlockDown();
                        break;
                    case Keys.Up:
                        gameState.RotateBlockCW();
                        break;
                    case Keys.Space:
                        gameState.HardDrop();
                        SoundManager.PlayHDrop();
                        break;
                    case Keys.P:
                        gameTimer.Stop();
                        break;

                }
            }
            UpdateUI();
        }

        private void gameBoardPictureBox_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            for (int r = 0; r < gameState.GameGrid.Rows; r++)
            {
                for (int c = 0; c < gameState.GameGrid.Columns; c++)
                {
                    int blockId = gameState.GameGrid[r, c];
                    if (blockId != 0)
                    {
                        g.FillRectangle(new SolidBrush(tileColors[blockId]), c * tileSize, r * tileSize, tileSize, tileSize);
                        g.DrawRectangle(Pens.Black, c * tileSize, r * tileSize, tileSize, tileSize);
                    }
                }
            }

            if (gameState.CurrentBlock != null)
            {
                foreach (Position p in gameState.CurrentBlock.TilesPositions())
                {
                    g.FillRectangle(new SolidBrush(tileColors[gameState.CurrentBlock.Id]), p.Column * tileSize, p.Row * tileSize, tileSize, tileSize);
                    g.DrawRectangle(Pens.Black, p.Column * tileSize, p.Row * tileSize, tileSize, tileSize);
                }
            }
        }

        private void nextBlockPictureBox_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Block nextBlock = gameState.BlockQueue.NextBlock;

            if (nextBlock != null)
            {
                int containerWidth = nextBlockPictureBox.Width;
                int containerHeight = nextBlockPictureBox.Height;

                int blockWidth = 4 * tileSize;
                int blockHeight = 4 * tileSize;

                int startX = (containerWidth - blockWidth) / 2;
                int startY = (containerHeight - blockHeight) / 2;

                foreach (Position p in nextBlock.GetRelativeTiles())
                {
                    g.FillRectangle(new SolidBrush(tileColors[nextBlock.Id]),
                                            startX + p.Column * tileSize,
                                            startY + p.Row * tileSize,
                                            tileSize, tileSize);
                    g.DrawRectangle(Pens.Black,
                                            startX + p.Column * tileSize,
                                            startY + p.Row * tileSize,
                                            tileSize, tileSize);
                }
            }
        }

        private void pauseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            gameTimer.Stop();
        }

        private void resumeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!gameState.GameOver)
            {
                gameTimer.Start();
            }    
        }

        private void RestartGame()
        {
            MusicManager.Play();
            gameTimer.Stop();
            gameState.ResetGame(22,10);
            SetTimerInterval();
            gameTimer.Start();
            UpdateUI();
        }
        private void settingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            gameTimer.Stop();
            SettingFrm settingForm = new SettingFrm();
            DialogResult result = settingForm.ShowDialog();
            bool al = Properties.Settings.Default.AutoLevelEnabled;
            int sl = Properties.Settings.Default.StartingLevel;
            if (result == DialogResult.OK)
            {
                if( al != Properties.Settings.Default.AutoLevelEnabled || sl != Properties.Settings.Default.StartingLevel)
                {
                    RestartGame();
                }
                else
                {
                    if (!gameState.GameOver)
                        gameTimer.Start();
                }
            }
            else
            {
                if (!gameState.GameOver)
                    gameTimer.Start();
            }
        }
        private void ShowGameOver()
        {
            gameTimer.Stop();
            MusicManager.Stop();
            SoundManager.PlayGov();
            GameOverControl gameOverCtrl = new GameOverControl();
            gameOverCtrl.Dock = DockStyle.Fill;
            panel1.Controls.Add(gameOverCtrl);
            gameOverCtrl.BringToFront();

            string playerName = "Anonymous";
            if (gameState.Score > 0)
            {
                playerName = Microsoft.VisualBasic.Interaction.InputBox(
                    "Enter your name to save score:",
                    "Save High Score",
                    "Anonymous"
                );
                if (string.IsNullOrWhiteSpace(playerName))
                {
                    playerName = "Anonymous";
                }

                UpdateHighScores(gameState.Score, gameState.Level, gameState.TotalLinesCleared, playerName);
            }

            gameOverCtrl.NewGameClicked += (sender, e) =>
            {
                gameTimer.Stop();
                SoundManager.StopGov();
                MusicManager.Play();
                gameState.ResetGame(22,10);
                UpdateUI();
                gameTimer.Start();
                panel1.Controls.Remove(gameOverCtrl);
                gameOverCtrl.Dispose();
            };

            gameOverCtrl.HighestScoreClicked += (sender, e) =>
            {
                ShowScoreForm();
            };

            gameOverCtrl.ExitClicked += (sender, e) =>
            {
                Application.Exit();
            };

        }

        private void MyUC_CloseRequested(object sender, EventArgs e)
        {
            
            GameOverControl ucToClose = sender as GameOverControl;
            if (ucToClose != null)
            {
                panel1.Controls.Remove(ucToClose);

                ucToClose.Dispose();
            }
            RestartGame();
        }
        
        private void MyUC_ExitRequested(object sender, EventArgs e)
        {
            GameOverControl ucToClose = sender as GameOverControl;
            if (ucToClose != null)
            {
                Application.Exit();
            }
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
        private void SaveHighScores()
        {
            try
            {
                string json = JsonConvert.SerializeObject(highScores);
                File.WriteAllText(highScoresFile, json);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi save high scores: " + ex.Message);
            }
        }
        private void UpdateHighScores(int currentScore, int currentLevel, int currentLines, string playerName)
        {
            
            playerName = string.IsNullOrWhiteSpace(playerName) ? "Anonymous" : playerName;  // Default nếu empty

            if (currentScore > 0)
            {
                highScores.Add(new Score
                {
                    Points = currentScore,
                    Date = DateTime.Now,
                    PlayerName = playerName,
                    MaxLevel = currentLevel,
                    LinesCleared = currentLines
                });

                highScores = highScores.OrderByDescending(s => s.Points).ToList();

                SaveHighScores();
            }
        }
        private void ShowScoreForm()
        {
            ScoreFrm scoreFrm = new ScoreFrm(highScores);
            scoreFrm.ShowDialog();
            LoadHighScores();
        }
       
        private void tutorialToolStripMenuItem_Click(object sender, EventArgs e)
        {
            GuideFrm guideFrm = new GuideFrm();
            guideFrm.ShowDialog();
        }

        private void highestScoreToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowScoreForm();
        }
        private void OnLevelUp(object sender, EventArgs e)
        {
            SetTimerInterval();
            SoundManager.PlayLvUp();
            //MessageBox.Show($"Level Up! Current Level: {gameState.Level}");
        }
        private void SetTimerInterval()
        {
            gameTimer.Interval = Math.Max(50, 200 - (gameState.Level * 10));
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void otherToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
    }
}
