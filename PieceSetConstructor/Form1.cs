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
using ChessBoardGUI;
using ChessCore;

namespace PieceSetConstructor
{
    public partial class Form1 : Form
    {
        List<ChessPieceImageItem> resources = new List<ChessPieceImageItem>();

        ChessPieceSet Result = ChessPieceSet.Empty;

        ChessBoard board;

        void InitResult(string filearg)
        {
            if (string.IsNullOrEmpty(filearg))
                return;
            try
            {
                using (FileStream fs = new FileStream(filearg, FileMode.Open, FileAccess.Read))
                    Result = new ChessPieceSet(fs);
            }
            catch (Exception exc)
            {
                MessageBox.Show(exc.Message, exc.GetType().Name, MessageBoxButtons.OK, MessageBoxIcon.Error);
                Result = ChessPieceSet.Empty;
                return;
            }
            int index = 0;
            foreach (var img in Result.Images)
                imagesListBox.Items.Add(new ChessPieceImageItem(img, $"Img{index++}"));
            UpdateRightPreview();
        }

        public Form1(string arg)
        {
            InitializeComponent();
            SuspendLayout();
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < 16; i++)
            {
                Piece.PieceType pt = (Piece.PieceType)i;
                sb.Clear();
                string repr = pt.ToString();
                sb.Append(repr);
                for (int j = repr.Length - 1; j > 0; j--)
                    if (char.IsUpper(repr[j]))
                        sb.Insert(j, ' ');
                comboBoxPieces.Items.Add(sb.ToString());
            }
            comboBoxPieces.SelectedIndex = 0;
            InitResult(arg);
            board = chessBoardContainer.Board;
            board.Pieces = Result;
            board.BoardState = AtoBoardState.NewGame;
            board.Enabled = false;
            ResumeLayout();
        }

        void AddResource(ChessPieceImageItem res)
        {
            resources.Add(res);
            imagesListBox.Items.Add(res);
        }

        private void buttonAddImages_Click(object sender, EventArgs e)
        {
            if (openImageDialog.ShowDialog() == DialogResult.Cancel)
                return;
            try
            {
                using (Bitmap img = new Bitmap(openImageDialog.FileName))
                {
                    if (!FormAddImage.Perform(img, Path.GetFileNameWithoutExtension(openImageDialog.FileName),
                        out ChessPieceImageItem result))
                        return;
                    AddResource(result);
                }
            }
            catch { }
        }

        void RemoveResource(int index)
        {
            if (index < 0 || index >= resources.Count)
                return;
            ChessPieceImageItem cur = resources[index];
            Result.DiscardImage(cur.Image);
            imagesListBox.Items.RemoveAt(index);
            UpdateRightPreview();
            cur.Image.Dispose();
            board.Invalidate();
        }

        private void buttonDeleteImage_Click(object sender, EventArgs e)
        {
            RemoveResource(imagesListBox.SelectedIndex);
        }

        private void imagesListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            piecePreview.Display.Piece = (imagesListBox.SelectedItem as ChessPieceImageItem)?.Image;
        }

        Piece SelectedPiece => new Piece((Piece.PieceType)comboBoxPieces.SelectedIndex);

        void UpdateRightPreview()
        {
            piecePreviewRight.Display.Piece = Result[SelectedPiece];
        }

        private void buttonResetPieceImage_Click(object sender, EventArgs e)
        {
            Result[SelectedPiece] = null;
            UpdateRightPreview();
            board.Invalidate();
        }

        private void buttonSetPieceImage_Click(object sender, EventArgs e)
        {
            Result[SelectedPiece] = (imagesListBox.SelectedItem as ChessPieceImageItem)?.Image;
            UpdateRightPreview();
            board.Invalidate();
        }

        private void comboBoxPieces_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateRightPreview();
        }

        private void buttonRemoveUnused_Click(object sender, EventArgs e)
        {
            Result.DiscardUnused();
            for (int i = imagesListBox.Items.Count - 1; i >= 0; i--)
                if (!Result.ContainsImage((imagesListBox.Items[i] as ChessPieceImageItem).Image))
                    imagesListBox.Items.RemoveAt(i);
        }

        private void buttonExport_Click(object sender, EventArgs e)
        {
            if (saveFileDialog.ShowDialog() == DialogResult.Cancel)
                return;
            using (FileStream fs = new FileStream(saveFileDialog.FileName, FileMode.Create, FileAccess.Write))
                Result.SaveToStream(fs);
        }
    }

    public class ChessPieceImageItem
    {
        public ChessPieceImage Image { get; }
        public string Name { get; }
        public override string ToString() => Name;

        public ChessPieceImageItem(ChessPieceImage image, string name)
        {
            Image = image;
            Name = name;
        }
    }
}
