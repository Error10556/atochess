using ChessBoardGUI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PieceSetConstructor
{
    public partial class FormAddImage : Form
    {
        bool secondStage = false;
        Bitmap initial, trimmed, final;

        public ChessPieceImage Result { get; } = new ChessPieceImage();

        void UpdatePreview()
        {
            int width = Math.Max(trimmed.Width, trimmed.Height);
            RectangleF pos = new RectangleF();
            if (secondStage)
            {
                Result.Picture = final;
                pos.Width = (float)final.Width / width;
                pos.Height = (float)final.Height / width;
                float trimpad = (width - trimmed.Width) / 2f / width;
                pos.X = trimpad + (float)imageTrimmer.Trimming.X / width;
                trimpad = (width - trimmed.Height) / 2f / width;
                pos.Y = trimpad + (float)imageTrimmer.Trimming.Y / width;
            }
            else
            {
                Result.Picture = trimmed;
                pos.X = (width - trimmed.Width) / 2f / width;
                pos.Y = (width - trimmed.Height) / 2f / width;
                pos.Width = (float)trimmed.Width / width;
                pos.Height = (float)trimmed.Height / width;
            }
            Result.Position = pos;
            piecePreview.Display.Invalidate();
        }

        void Trim(Bitmap whole, ref Bitmap part)
        {
            Rectangle trimming = imageTrimmer.Trimming;
            bool needclear = false;
            if (part == null || trimming.Size != part.Size)
            {
                part?.Dispose();
                part = new Bitmap(trimming.Width, trimming.Height);
            }
            else
                needclear = true;
            using (Graphics g = Graphics.FromImage(part))
            {
                if (needclear)
                    g.Clear(Color.Transparent);
                g.DrawImage(whole, new Rectangle(Point.Empty, trimming.Size), trimming, GraphicsUnit.Pixel);
            }
            UpdatePreview();
        }

        private void imageTrimmer_TrimmingChanged(object sender, EventArgs e)
        {
            if (secondStage)
                Trim(trimmed, ref final);
            else
                Trim(initial, ref trimmed);
        }

        private void buttonBack_Click(object sender, EventArgs e)
        {
            if (secondStage)
            {
                secondStage = false;
                UpdateCurrentAction();
                imageTrimmer.Image = initial;
            }
            else
                DialogResult = DialogResult.Cancel;
        }

        private void buttonAutoTrim_Click(object sender, EventArgs e)
        {
            int x = 0, y = 0;
            int l = 0, t = 0, r = 0, b = 0;
            Size sz = trimmed.Size;
            for (; x < sz.Width; x++)
            {
                for (; y < sz.Height; y++)
                    if (trimmed.GetPixel(x, y).A >= 3)
                    {
                        l = x;
                        t = y;
                        r = x + 1;
                        b = y + 1;
                        break;
                    }
                if (r != 0)
                    break;
                y = 0;
            }
            for (; x < sz.Width; x++)
            {
                for (; y < sz.Height; y++)
                {
                    if (trimmed.GetPixel(x, y).A < 3)
                        continue;
                    r = x + 1;
                    t = Math.Min(t, y);
                    b = Math.Max(b, y + 1);
                }
                y = 0;
            }
            if (r == 0)
                imageTrimmer.Trimming = new Rectangle(Point.Empty, sz);
            else
                imageTrimmer.Trimming = new Rectangle(l, t, r - l, b - t);
        }

        private void buttonDone_Click(object sender, EventArgs e)
        {
            if (secondStage)
                DialogResult = DialogResult.OK;
            else
            {
                secondStage = true;
                UpdateCurrentAction();
                imageTrimmer.Image = trimmed;
            }
        }

        public FormAddImage(Bitmap init, string name)
        {
            InitializeComponent();
            textBoxName.Text = name;
            UpdateCurrentAction();
            imageTrimmer.Image = initial = init;
            piecePreview.Display.Piece = Result;
        }

        private void FormAddImage_FormClosed(object sender, FormClosedEventArgs e)
        {
            trimmed?.Dispose();
            if (DialogResult == DialogResult.Cancel)
                final?.Dispose();
        }

        public static bool Perform(Bitmap image, string name, out ChessPieceImageItem result)
        {
            using (FormAddImage f = new FormAddImage(image, name))
            {
                if (f.ShowDialog() == DialogResult.Cancel)
                {
                    result = null;
                    return false;
                }
                result = new ChessPieceImageItem(f.Result, f.textBoxName.Text);
                return true;
            }
        }

        void UpdateCurrentAction()
        {
            buttonAutoTrim.Visible = secondStage;
            labelCurrentAction.Text = secondStage ? "Trim out redundant padding" : "Select where the square would be";
        }
    }

    public class PiecePreviewDynBG : Control
    {
        public PieceDisplay Display { get; }
        public TrackBar Slider { get; }

        public PiecePreviewDynBG()
        {
            SuspendLayout();
            Slider = new TrackBar()
            {
                Orientation = Orientation.Horizontal,
                Maximum = 767,
                SmallChange = 30,
                Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom,
                Bounds = new Rectangle(0, Height - 45, Width, 45),
                Value = 256,
                Parent = this,
            };
            Display = new PieceDisplay()
            {
                Bounds = new Rectangle(0, 0, Width, Height - 48),
                Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top | AnchorStyles.Bottom,
                Parent = this,
            };
            Slider.Scroll += (s, e) => Slider_Scroll();
            Slider_Scroll();
            ResumeLayout();
        }

        static Color Hue(int hue)
        {
            int shift = hue / 256;
            hue %= 256;
            int g = Math.Min(hue, 128);
            int r = 128 - (hue - g);
            int b = 127;
            r += 127;
            g += 127;
            for (; shift > 0; shift--)
            {
                int buf = b;
                b = g;
                g = r;
                r = buf;
            }
            return Color.FromArgb(r, g, b);
        }

        private void Slider_Scroll()
        {
            Display.BackColor = Hue(Slider.Value);
        }
    }
}
