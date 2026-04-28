using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Resources;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Chess
{
    public partial class FormGameEnd : Form
    {
        public FormGameEnd(GameEnd end)
        {
            InitializeComponent();
            switch (end)
            {
                case GameEnd.Stalemate:
                    lStalemate.Show();
                    break;
                case GameEnd.White:
                    lWhite.Show();
                    break;
                case GameEnd.Black:
                    lBlack.Show();
                    break;
            }
        }
    }
}
