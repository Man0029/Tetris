using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Tetris
{
    public enum ClearType
    {
        None = 0,
        Single = 1,
        Double = 2,
        Triple = 3,
        Tetris = 4
    }
    public class GameState
    {
        public int Score { get; private set; } = 0;
        public int Level { get; private set; } = Properties.Settings.Default.StartingLevel;
        public int TotalLinesCleared { get; private set; } = 0;

        private const int SinglePoints = 100;
        private const int DoublePoints = 300;
        private const int TriplePoints = 500;
        private const int TetrisPoints = 800;
        private const int LinesPerLevel = 10;

        public event EventHandler LevelUpEvent;

        private bool autoLevelEnabled;
        private Block currentBlock;
        public Block CurrentBlock
        {
            get => currentBlock;
            private set
            {
                currentBlock = value;
                currentBlock.Reset();
            }
        }
        public GameGrid GameGrid { get; set; }
        public BlockQueue BlockQueue { get; }
        public bool GameOver { get; private set; }
        public GameState(int rows, int columns)
        {
            autoLevelEnabled = Properties.Settings.Default.AutoLevelEnabled;
            Level = Properties.Settings.Default.StartingLevel;
            GameGrid = new GameGrid(rows, columns);
            BlockQueue = new BlockQueue();
            CurrentBlock = BlockQueue.GetAndUpdate();
        }
        public void ResetGame(int rows, int columns)
        {
            Score = 0;
            Level = Properties.Settings.Default.StartingLevel;
            TotalLinesCleared = 0;
            GameGrid = new GameGrid(rows, columns);
            GameGrid.Reset();
            BlockQueue.Reset();
            CurrentBlock = BlockQueue.GetAndUpdate();
            GameOver = false;
        }

        private bool BlockFits()
        {
            foreach (Position p in CurrentBlock.TilesPositions())
            {
                if (p.Row < 0 || p.Row >= GameGrid.Rows || p.Column < 0 || p.Column >= GameGrid.Columns || !GameGrid.IsEmpty(p.Row, p.Column))
                {
                    return false;
                }
            }
            return true;
        }
        public void RotateBlockCW()
        {
            CurrentBlock.RotateCW();
            if (!BlockFits())
            {
                CurrentBlock.RotateCCW();
            }
        }
        public void RotateBlockCCW()
        {
            CurrentBlock.RotateCCW();
            if (!BlockFits())
            {
                CurrentBlock.RotateCW();
            }
        }
        public void MoveBlockLeft()
        {
            CurrentBlock.Move(0, -1);
            if (!BlockFits())
            {
                CurrentBlock.Move(0, 1);
            }
        }
        public void MoveBlockRight()
        {
            CurrentBlock.Move(0, 1);
            if (!BlockFits())
            {
                CurrentBlock.Move(0, -1);
            }
        }
        private bool IsGameOver()
        {
            return !(GameGrid.IsRowEmpty(0) && GameGrid.IsRowEmpty(1));
        }
        private void PlaceBlock()
        {
            foreach (Position p in CurrentBlock.TilesPositions())
            {
                if (p.Row < 0 || p.Row >= GameGrid.Rows || p.Column < 0 || p.Column >= GameGrid.Columns)
                {
                    System.Diagnostics.Debug.WriteLine($"Debug: Invalid place at [r={p.Row}, c={p.Column}] - Skipping");
                    continue;
                }
                GameGrid[p.Row, p.Column] = CurrentBlock.Id;
            }

            int rowsCleared = GameGrid.ClearFullRows();
            if (rowsCleared > 0)
            {
                if (autoLevelEnabled)
                {
                    int newLevel = (TotalLinesCleared / LinesPerLevel) + 1;
                    if (newLevel > Level)
                    {
                        Level = newLevel;
                        LevelUpEvent?.Invoke(this, EventArgs.Empty);
                    }
                }
                TotalLinesCleared += rowsCleared;
                ClearType clearType = (ClearType)rowsCleared;
                int basePoints;
                switch (clearType)
                {
                    case ClearType.Single:
                        basePoints = SinglePoints;
                        break;
                    case ClearType.Double:
                        basePoints = DoublePoints;
                        break;
                    case ClearType.Triple:
                        basePoints = TriplePoints;
                        break;
                    case ClearType.Tetris:
                        basePoints = TetrisPoints;
                        break;
                    default:
                        basePoints = 0;
                        break;
                }
                Score += basePoints * Level;
                if (clearType == ClearType.Tetris)
                    SoundManager.PlayTetris();
                else
                    SoundManager.PlayClear();      
            }
            if (IsGameOver())
            {
                GameOver = true;
            }
            else
            {
                CurrentBlock = BlockQueue.GetAndUpdate();
            }
        }
        
        public void MoveBlockDown()
        {
            CurrentBlock.Move(1, 0);
            if (!BlockFits())
            {
                CurrentBlock.Move(-1, 0);
                PlaceBlock();
            }
        }

        public void HardDrop()
        {
            int dropDistance = 0;
            while (true)
            {
                CurrentBlock.Move(1, 0);
                if (!BlockFits())
                {
                    CurrentBlock.Move(-1, 0);
                    break;
                }
                dropDistance++;
            }
            if (dropDistance > 0)
            {
                PlaceBlock();  // Chỉ place sau khi drop hết
            }
        }
    }
}
