using ChessBoardGUI;
using ChessCore;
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

namespace Chess
{
    public partial class FormNewPieceSet : Form
    {
        public FormNewPieceSet()
        {
            InitializeComponent();
        }

        private void buttonOK_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }

        public ChessPieceSet Result { get; private set; } = null;
        public string SetName { get; private set; }
        public string SetFilename { get; private set; }
        public bool ChosenDefault { get; private set; } = false;

        private void buttonBrowse_Click(object sender, EventArgs e)
        {
            if (openSetDialog.ShowDialog() == DialogResult.Cancel)
                return;
            ChessPieceSet newresult;
            try
            {
                using (FileStream fs = new FileStream(openSetDialog.FileName, FileMode.Open, FileAccess.Read))
                    newresult = new ChessPieceSet(fs);
            }
            catch (Exception exc)
            {
                MessageBox.Show(exc.Message, exc.GetType().Name, MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            Result?.DisposeAll();
            Result = newresult;
            SetFilename = openSetDialog.FileName;
            labelSetName.Text = SetName = Path.GetFileNameWithoutExtension(SetFilename);
            int pieceindex = Math.Abs(SetName.GetHashCode()) % 16;
            pieceDisplay.Piece = newresult[new Piece((Piece.PieceType)pieceindex)];
            buttonOK.Enabled = true;
        }

        private void FormNewPieceSet_FormClosed(object sender, FormClosedEventArgs e)
        {
            pieceDisplay.Piece = null;
            if (DialogResult == DialogResult.Cancel)
                Result?.DisposeAll();
        }

        private void buttonSelectDefault_Click(object sender, EventArgs e)
        {
            ChosenDefault = true;
            if (Result != null)
            {
                pieceDisplay.Piece = null;
                Result.DisposeAll();
                Result = null;
            }
            DialogResult = DialogResult.OK;
        }
    }
}
