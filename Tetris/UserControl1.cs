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
    public partial class GameOverControl : UserControl
    {
        public GameOverControl()
        {
            InitializeComponent();
        }
        public event EventHandler NewGameClicked;
        public event EventHandler HighestScoreClicked;
        public event EventHandler ExitClicked;

        private void btnExit_Click(object sender, EventArgs e)
        {
            ExitClicked?.Invoke(this, EventArgs.Empty);
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            NewGameClicked?.Invoke(this, EventArgs.Empty);
        }

        private void btnHigh_Click(object sender, EventArgs e)
        {
            HighestScoreClicked?.Invoke(this, EventArgs.Empty);
        }
    }
}
