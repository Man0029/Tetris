using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tetris
{
    public class Score
    {
        public int Points { get; set; }
        public DateTime Date { get; set; }
        public string PlayerName { get; set; }
        public int MaxLevel { get; set; }
        public int LinesCleared { get; set; }
    }
}
