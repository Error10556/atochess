using ChessBoardGUI;
using ChessCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Chess
{
    public partial class FormProm : Form, IPromotionSelector
    {
        public FormProm(ChessPieceSet set, bool isWhite)
        {
            InitializeComponent();
            pdBishop.Piece = set[isWhite ? Piece.WhiteBishop : Piece.BlackBishop];
            pdKnight.Piece = set[isWhite ? Piece.WhiteKnight : Piece.BlackKnight];
            pdRook.Piece = set[isWhite ? Piece.WhiteMovedRook : Piece.BlackMovedRook];
            pdQueen.Piece = set[isWhite ? Piece.WhiteQueen : Piece.BlackQueen];
            this.isWhite = isWhite;
        }

        bool isWhite;

        Piece chosen;
        public Piece Chosen => chosen;

        private void pdKnight_Click(object sender, EventArgs e)
        {
            chosen = isWhite ? Piece.WhiteKnight : Piece.BlackKnight;
            DialogResult = DialogResult.OK;
        }

        private void pdBishop_Click(object sender, EventArgs e)
        {
            chosen = isWhite ? Piece.WhiteBishop : Piece.BlackBishop;
            DialogResult = DialogResult.OK;
        }

        private void pdRook_Click(object sender, EventArgs e)
        {
            chosen = isWhite ? Piece.WhiteMovedRook : Piece.BlackMovedRook;
            DialogResult = DialogResult.OK;
        }

        private void pdQueen_Click(object sender, EventArgs e)
        {
            chosen = isWhite ? Piece.WhiteQueen : Piece.BlackQueen;
            DialogResult = DialogResult.OK;
        }
    }
}
