using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tetris
{
    public class GameGrid
    {
        private readonly int[,] grid;
        public int Rows { get; private set; }
        public int Columns { get; private set; }

        public int this[int r, int c]
        {
            get
            {
                if (!IsInside(r, c))
                {
                    System.Diagnostics.Debug.WriteLine($"Debug: Invalid get [r={r}, c={c}] - Returning 0");
                    return 0;  // Trả về empty nếu ngoài biên
                }
                return grid[r, c];
            }
            set
            {
                if (!IsInside(r, c))
                {
                    System.Diagnostics.Debug.WriteLine($"Debug: Invalid set [r={r}, c={c}] - Skipping");
                    return;  // Bỏ qua set nếu ngoài biên
                }
                grid[r, c] = value;
            }
        }

        public GameGrid(int rows, int columns)
        {
            Rows = rows;
            Columns = columns;
            grid = new int[rows, columns];
        }

        public bool IsInside(int r, int c)
        {
            return r >= 0 && r < Rows && c >= 0 && c < Columns;
        }

        public bool IsEmpty(int r, int c)
        {
            return IsInside(r, c) && grid[r, c] == 0;
        }

        public bool IsRowFull(int r)
        {
            for (int c = 0; c < Columns; c++)
            {
                if (grid[r, c] == 0)
                    return false;
            }
            return true;
        }

        public bool IsRowEmpty(int r)
        {
            for (int c = 0; c < Columns; c++)
            {
                if (grid[r, c] != 0)
                    return false;
            }
            return true;
        }

        public void ClearRow(int r)
        {
            for (int c = 0; c < Columns; c++)
            {
                grid[r, c] = 0;
            }
        }

        public void Reset()
        {
            for (int r = 0; r < Rows; r++)
            {
                for (int c = 0; c < Columns; c++)
                {
                    this[r, c] = 0;
                }
            }
        }

        public void ShiftRowsDown(int r, int numRows)
        {
            for (int c = 0; c < Columns; c++)
            {
                grid[r + numRows, c] = grid[r, c];
                grid[r, c] = 0;
            }
        }

        public int ClearFullRows()
        {
            int clearedRows = 0;
            for (int r = Rows - 1; r >= 0; r--)
            {
                if (IsRowFull(r))
                {
                    ClearRow(r);
                    clearedRows++;
                }
                else if (clearedRows > 0)
                {
                    ShiftRowsDown(r, clearedRows);
                }
            }
            return clearedRows;
        }
    }
}