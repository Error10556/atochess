using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ChessCore;

namespace ChessBoardGUI
{
    public class ChessBoard : Control
    {
        public ChessBoard()
        {
            ResizeRedraw = true;
            DoubleBuffered = true;
            Highlighting = new CellHighlightMap(this);
        }

        bool allowPainting = true;
        public bool AllowPainting
        {
            get => allowPainting;
            set
            {
                if (allowPainting == value)
                    return;
                allowPainting = value;
                if (value)
                    Invalidate();
            }
        }

        Color dark = Color.LightBlue;
        public Color Dark
        {
            get => dark;
            set
            {
                if (dark == value)
                    return;
                dark = value;
                Invalidate();
            }
        }

        SolidBrush lightbr = new SolidBrush(Color.White);
        public Color Light
        {
            get => lightbr.Color;
            set
            {
                if (lightbr.Color == value)
                    return;
                lightbr.Color = value;
                Invalidate();
            }
        }

        Pen selpen = new Pen(Color.Red, 3), legalmovepen = new Pen(Color.Black, 3);
        SolidBrush highlightbr = new SolidBrush(Color.Yellow), highdarkbr = new SolidBrush(Color.Orange);

        void InvalidateSquare(AtoCoords coords)
        {
            SizeF cellsize = new SizeF(Width / 8f, Height / 8f);
            Invalidate(new Rectangle((int)Math.Floor(cellsize.Width * coords.x), (int)Math.Floor(cellsize.Height * coords.y),
                (int)Math.Ceiling(cellsize.Width) + 1, (int)Math.Ceiling(cellsize.Height) + 1));
        }

        public Color SelectionColor
        {
            get => selpen.Color;
            set
            {
                if (selpen.Color == value)
                    return;
                selpen.Color = value;
                if (selCell.IsOnBoard)
                    InvalidateSquare(selCell);
            }
        }

        public Color LegalMoveColor
        {
            get => legalmovepen.Color;
            set
            {
                if (legalmovepen.Color == value)
                    return;
                legalmovepen.Color = value;
                if (hitmap != 0)
                    Invalidate();
            }
        }

        public Color HighlightLightColor
        {
            get => highlightbr.Color;
            set
            {
                if (highlightbr.Color == value)
                    return;
                highlightbr.Color = value;
                if (!Highlighting.IsClear)
                    Invalidate();
            }
        }

        public Color HighlightDarkColor
        {
            get => highdarkbr.Color;
            set
            {
                if (highdarkbr.Color == value)
                    return;
                highdarkbr.Color = value;
                if (!Highlighting.IsClear)
                    Invalidate();
            }
        }

        ChessPieceSet pieceset = ChessPieceSet.Empty;
        public ChessPieceSet Pieces
        {
            get => pieceset;
            set
            {
                value = value ?? ChessPieceSet.Empty;
                if (pieceset == value)
                    return;
                pieceset = value;
                Invalidate();
            }
        }

        AtoBoardState boardState = new AtoBoardState();
        public AtoBoardState BoardState
        {
            get => boardState;
            set
            {
                if (boardState == value)
                    return;
                boardState = value;
                Invalidate();
            }
        }

        AtoCoords selCell = new AtoCoords(-1, -1);
        public AtoCoords SelectedCell
        {
            get => selCell;
            set
            {
                if (!value.IsOnBoard)
                    value = new AtoCoords(-1, -1);
                if (selCell == value)
                    return;
                selCell = value;
                UpdateHitmap();
                Invalidate();
            }
        }

        ulong hitmap = 0;
        void UpdateHitmap()
        {
            if (!HasSelectedCell)
            {
                hitmap = 0;
                return;
            }
            List<AtoMoveTo> tos = new List<AtoMoveTo>();
            boardState.GetAllMovesOf(SelectedCell, tos);
            hitmap = 0;
            foreach (AtoMoveTo move in tos)
                hitmap |= 1UL << (move.Coords.y * 8 + move.Coords.x);
        }

        public bool HasSelectedCell
        {
            get => selCell.IsOnBoard;
            set
            {
                if (value == selCell.IsOnBoard)
                    return;
                if (value)
                    SelectedCell = new AtoCoords();
                else
                    SelectedCell = new AtoCoords(-1, -1);
            }
        }

        bool flipped;
        public bool FlipBoard
        {
            get => flipped;
            set
            {
                if (flipped == value)
                    return;
                flipped = value;
                Invalidate();
            }
        }

        bool invertColor;
        public bool InvertColor
        {
            get => invertColor;
            set
            {
                if (invertColor == value)
                    return;
                invertColor = value;
                Invalidate();
            }
        }
        public class CellHighlightMap
        {
            internal CellHighlightMap(ChessBoard owner)
            {
                this.owner = owner;
            }

            ulong map = 0;

            ChessBoard owner;

            public bool IsClear => map == 0;

            public bool this[AtoCoords coords]
            {
                get
                {
                    if (!coords.IsOnBoard)
                        return false;
                    return (map & (1UL << (coords.y * 8 + coords.x))) != 0;
                }
                set
                {
                    if (!coords.IsOnBoard)
                        return;
                    int index = coords.y * 8 + coords.x;
                    map &= ~(1UL << index);
                    map |= (value ? 1UL : 0UL) << index;
                }
            }

            public bool this[int x, int y]
            {
                get => this[new AtoCoords(x, y)];
                set => this[new AtoCoords(x, y)] = value;
            }

            public void Clear()
            {
                map = 0;
            }

            public void SetAll(bool value)
            {
                map = value ? ~(0UL) : 0;
            }
        }

        public CellHighlightMap Highlighting { get; }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (!allowPainting)
                return;
            Graphics canvas = e.Graphics;
            canvas.Clear(Dark);
            RectangleF rcell = new RectangleF();
            rcell.Width = Width / 8f;
            rcell.Height = Height / 8f;
            for (int row = 0; row < 8; row++, rcell.Y = rcell.Bottom)
            {
                rcell.X = 0;
                for (int col = 0; col < 8; col++, rcell.X = rcell.Right)
                {
                    if (!rcell.IntersectsWith(e.ClipRectangle))
                        continue;
                    bool islight = ((row + col) & 1) == 0;
                    if (islight)
                        canvas.FillRectangle(lightbr, rcell);
                    AtoCoords c = new AtoCoords(col, row);
                    if (flipped)
                        c = c.Flip();
                    if (Highlighting[c])
                    {
                        RectangleF inner = rcell;
                        inner.Inflate(-5, -5);
                        canvas.FillRectangle(islight ? highlightbr : highdarkbr, inner);
                    }
                    if (!boardState.IsCellEmpty(c))
                    {
                        Piece p = boardState.GetPiece(c);
                        if (invertColor)
                            p = p.OppositeColor;
                        Pieces[p]?.Draw(canvas, rcell);
                    }
                    if (selCell == c)
                    {
                        RectangleF frame = rcell;
                        frame.Inflate(-1, -1);
                        canvas.DrawRectangle(selpen, frame.X, frame.Y, frame.Width, frame.Height);
                    }
                    if (((1UL << (c.y * 8 + c.x)) & hitmap) != 0)
                    {
                        PointF center = new PointF(rcell.X + rcell.Width / 2, rcell.Y + rcell.Height / 2);
                        PointF[] pts = new PointF[3]
                        {
                            new PointF(rcell.X + 4, rcell.Y + 16),
                            new PointF(rcell.X + 4, rcell.Y + 4),
                            new PointF(rcell.X + 16, rcell.Y + 4),
                        };
                        canvas.DrawLines(legalmovepen, pts);
                        for (int i = 0; i < 3; i++)
                            pts[i].X = 2 * center.X - pts[i].X;
                        canvas.DrawLines(legalmovepen, pts);
                        for (int i = 0; i < 3; i++)
                            pts[i].Y = 2 * center.Y - pts[i].Y;
                        canvas.DrawLines(legalmovepen, pts);
                        for (int i = 0; i < 3; i++)
                            pts[i].X = 2 * center.X - pts[i].X;
                        canvas.DrawLines(legalmovepen, pts);
                    }
                }
            }
        }

        AtoCoords GetCellFromPoint(Point pt)
        {
            AtoCoords res = new AtoCoords(pt.X * 8 / Width, pt.Y * 8 / Height);
            return res.IsOnBoard ? (flipped ? res.Flip() : res) : new AtoCoords(-1, -1);
        }

        PromotionSelectorFactory promFactory = new DefaultPromotionSelectorFactory();
        public PromotionSelectorFactory PromotionSelectorFactory
        {
            get => promFactory;
            set
            {
                if (value == null)
                    value = new DefaultPromotionSelectorFactory();
                promFactory = value;
            }
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button != MouseButtons.Left)
                return;
            AtoCoords cell = GetCellFromPoint(e.Location);
            if (cell.IsOnBoard && (hitmap & (1UL << (cell.y * 8 + cell.x))) != 0)
            {
                AtoMoveTo to = new AtoMoveTo();
                to.Coords = cell;
                if (cell.y == 0 && boardState.GetPiece(selCell) == Piece.WhitePawn)
                {
                    using (var psel = PromotionSelectorFactory.CreateForm(pieceset, !invertColor))
                    {
                        psel.ShowDialog();
                        to.Promotion = psel.Chosen.Value;
                        if (invertColor)
                            to.Promotion = new Piece(to.Promotion).OppositeColor.Value;
                    }
                }
                AtoCoords from = selCell;
                SelectedCell = new AtoCoords(-1, -1);
                MovePerformed?.Invoke(this, new ChessMoveEventArgs(from, to));
                return;
            }
            if (boardState.IsCellEmpty(cell) || !boardState.GetPiece(cell).IsWhite || selCell == cell)
                cell = new AtoCoords(-1, -1);
            SelectedCell = cell;
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            AtoCoords coords = GetCellFromPoint(e.Location);
            Cursor = boardState.GetPiece(coords).IsWhite ? Cursors.Hand : Cursors.Default;
        }

        protected override void Dispose(bool disposing)
        {
            if (!disposing)
            {
                highdarkbr.Dispose();
                highlightbr.Dispose();
                lightbr.Dispose();
                legalmovepen.Dispose();
                selpen.Dispose();
            }
            base.Dispose(disposing);
        }

        public event EventHandler<ChessMoveEventArgs> MovePerformed;
    }

    public class ChessBoardContainer : Panel
    {
        public ChessBoard Board { get; private set; }

        public ChessBoardContainer()
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Runtime)
                Board = new ChessBoard()
                {
                    Parent = this,
                };
        }

        protected override void OnLayout(LayoutEventArgs levent)
        {
            base.OnLayout(levent);
            if (Board != null)
            {
                int size = Math.Min(Width, Height) - 10;
                Board.Bounds = new Rectangle((Width - size) / 2, (Height - size) / 2, size, size);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (!disposing)
            {
                Board?.Dispose();
                Board = null;
            }
            base.Dispose(disposing);
        }
    }

    public abstract class PromotionSelectorFactory
    {
        public abstract IPromotionSelector CreateForm(ChessPieceSet set, bool isWhite);
    }

    public class DefaultPromotionSelectorFactory : PromotionSelectorFactory
    {
        public override IPromotionSelector CreateForm(ChessPieceSet set, bool isWhite) =>
            new DefaultPromotionSelector(set, isWhite);
    }

    public interface IPromotionSelector : IDisposable
    {
        DialogResult ShowDialog();
        Piece Chosen { get; }
    }

    public class DefaultPromotionSelector : Form, IPromotionSelector
    {
        const int cellSize = 100;

        ChessPieceSet pset;
        int piecetop, labeltop, textheight;

        class PieceLabeled
        {
            PieceDisplay display;

            public Piece Piece { get; }

            public PieceLabeled(DefaultPromotionSelector owner, int left, Piece piece, string caption)
            {
                display = new PieceDisplay()
                {
                    Bounds = new Rectangle(left, owner.piecetop, cellSize, cellSize),
                    Piece = owner.pset[piece],
                    Parent = owner,
                    Cursor = Cursors.Hand,
                };
                display.Click += (s, e) => Click?.Invoke(this, EventArgs.Empty);
                new Label()
                {
                    Bounds = new Rectangle(left, owner.labeltop, cellSize, owner.textheight),
                    Text = caption,
                    Parent = owner,
                    Name = $"l{caption}",
                };
                Piece = piece;
            }

            public event EventHandler Click;
        }

        Piece chosen;
        public Piece Chosen => chosen;

        public DefaultPromotionSelector(ChessPieceSet pieceSet, bool isWhite)
        {
            SuspendLayout();
            pset = pieceSet ?? ChessPieceSet.Empty;
            Text = "Promotion";
            Font = new Font("MS Sans Serif", 14);
            Label header = new Label()
            {
                AutoSize = true,
                Text = "Promote the pawn to a...",
                Dock = DockStyle.Top,
                Parent = this,
                Name = "lHeader",
            };
            textheight = header.Height;
            piecetop = textheight + 8;
            labeltop = piecetop + cellSize + 3;
            int left = 10;
            var knightd = new PieceLabeled(this, left, isWhite ? Piece.WhiteKnight : Piece.BlackKnight, "Knight");
            left += cellSize + 8;
            var bishopd = new PieceLabeled(this, left, isWhite ? Piece.WhiteBishop : Piece.BlackBishop, "Bishop");
            left += cellSize + 8;
            var rookd = new PieceLabeled(this, left, isWhite ? Piece.WhiteMovedRook : Piece.BlackMovedRook, "Rook");
            left += cellSize + 8;
            var queend = new PieceLabeled(this, left, isWhite ? Piece.WhiteQueen : Piece.BlackQueen, "Queen");
            FormBorderStyle = FormBorderStyle.FixedSingle;
            ClientSize = new Size(left + cellSize + 10, labeltop + textheight + 10);
            ResumeLayout();
            MaximizeBox = false;
            MinimizeBox = false;
            knightd.Click += PromotionClick;
            bishopd.Click += PromotionClick;
            rookd.Click += PromotionClick;
            queend.Click += PromotionClick;
        }

        private void PromotionClick(object sender, EventArgs e)
        {
            chosen = ((PieceLabeled)sender).Piece;
            DialogResult = DialogResult.OK;
        }
    }

    public class PieceDisplay : Control
    {
        public PieceDisplay()
        {
            ResizeRedraw = true;
            DoubleBuffered = true;
        }

        ChessPieceImage img = null;
        public ChessPieceImage Piece
        {
            get => img;
            set
            {
                if (img == value)
                    return;
                img = value;
                Invalidate();
            }
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics canvas = e.Graphics;
            canvas.Clear(BackColor);
            img?.Draw(canvas, ClientRectangle);
        }
    }

    public class ChessMoveEventArgs : EventArgs
    {
        public AtoCoords From { get; }
        public AtoMoveTo To { get; }

        public ChessMoveEventArgs(AtoCoords from, AtoMoveTo to)
        {
            From = from;
            To = to;
        }
    }

    public class ChessPieceImage : IDisposable
    {
        public ChessPieceImage() { }

        public ChessPieceImage(Stream stream)
        {
            byte[] buf = new byte[8];
            stream.Read(buf, 0, 8);
            long len = BitConverter.ToInt64(buf, 0);
            using (MemoryStream ms = new MemoryStream())
            {
                ms.SetLength(len);
                stream.Read(ms.GetBuffer(), 0, (int)len);
                Picture = new Bitmap(ms);
            }
            stream.Read(buf, 0, 8);
            RectangleF pos = new RectangleF();
            pos.X = BitConverter.ToSingle(buf, 0);
            pos.Y = BitConverter.ToSingle(buf, 4);
            stream.Read(buf, 0, 8);
            pos.Width = BitConverter.ToSingle(buf, 0);
            pos.Height = BitConverter.ToSingle(buf, 4);
            Position = pos;
        }

        public Bitmap Picture { get; set; }
        public RectangleF Position { get; set; }

        public void Draw(Graphics graphics, RectangleF where)
        {
            if (Picture == null)
                return;
            RectangleF pos = new RectangleF(where.X + where.Width * Position.X,
                where.Y + where.Height * Position.Y,
                where.Width * Position.Width, where.Height * Position.Height);
            graphics.DrawImage(Picture, pos);
        }

        public void SaveToStream(Stream stream)
        {
            using (MemoryStream ms = new MemoryStream())
            {
                Picture.Save(ms, ImageFormat.Png);
                ms.Seek(0, SeekOrigin.Begin);
                stream.Write(BitConverter.GetBytes(ms.Length), 0, 8);
                ms.WriteTo(stream);
            }
            stream.Write(BitConverter.GetBytes(Position.X), 0, 4);
            stream.Write(BitConverter.GetBytes(Position.Y), 0, 4);
            stream.Write(BitConverter.GetBytes(Position.Width), 0, 4);
            stream.Write(BitConverter.GetBytes(Position.Height), 0, 4);
        }

        public void Dispose()
        {
            Picture?.Dispose();
        }
    }

    public class ChessPieceSet
    {
        List<ChessPieceImage> imagelist = new List<ChessPieceImage>();
        Dictionary<ChessPieceImage, int> listindices = new Dictionary<ChessPieceImage, int>();
        int[] imagelinks = new int[16];

        public static readonly ChessPieceSet Empty = new ChessPieceSet();

        public ChessPieceSet()
        {
            for (int i = 0; i < 16; i++)
                imagelinks[i] = -1;
        }

        public ChessPieceSet(Stream stream)
        {
            byte[] buf = new byte[64];
            stream.Read(buf, 0, 4);
            int imagecount = BitConverter.ToInt32(buf, 0);
            for (int i = 0; i < imagecount; i++)
            {
                ChessPieceImage img = new ChessPieceImage(stream);
                listindices[img] = i;
                imagelist.Add(img);
            }
            stream.Read(buf, 0, 64);
            for (int i = 0; i < 16; i++)
            {
                int cur = BitConverter.ToInt32(buf, i << 2);
                if (cur < 0 || cur >= imagecount)
                    cur = -1;
                imagelinks[i] = cur;
            }
        }

        public void RegisterImage(ChessPieceImage image)
        {
            if (listindices.ContainsKey(image))
                return;
            listindices[image] = imagelist.Count;
            imagelist.Add(image);
        }

        public ChessPieceImage this[Piece piece]
        {
            get
            {
                int index = imagelinks[(int)piece.Value];
                if (index == -1)
                    return null;
                return imagelist[index];
            }
            set
            {
                if (value != null)
                {
                    RegisterImage(value);
                    imagelinks[(int)piece.Value] = listindices[value];
                }
                else
                    imagelinks[(int)piece.Value] = -1;
            }
        }

        public int ImageCount => imagelist.Count;

        public IReadOnlyList<ChessPieceImage> Images { get => imagelist; }

        public void DiscardImage(ChessPieceImage image)
        {
            if (!listindices.ContainsKey(image))
                return;
            int index = listindices[image];
            listindices.Remove(image);
            for (int i = 0; i < 16; i++)
                if (imagelinks[i] == index)
                    imagelinks[i] = -1;
            int back = imagelist.Count - 1;
            if (index != back)
                Move(back, index);
            imagelist.RemoveAt(back);
        }

        void Move(int from, int to)
        {
            listindices[imagelist[to] = imagelist[from]] = to;
            for (int i = 0; i < 16; i++)
                if (imagelinks[i] == from)
                    imagelinks[i] = to;
        }

        public void Clear()
        {
            imagelist.Clear();
            for (int i = 0; i < 16; i++)
                imagelinks[i] = -1;
            listindices.Clear();
        }

        public bool ContainsImage(ChessPieceImage image) => listindices.ContainsKey(image);

        public void DiscardUnused(bool disposeDiscarded = true)
        {
            bool[] used = new bool[imagelist.Count];
            for (int i = 0; i < 16; i++)
                if (imagelinks[i] != -1)
                    used[imagelinks[i]] = true;
            int j = 0;
            for (int i = 0; i < imagelist.Count; i++)
            {
                if (used[i])
                {
                    if (i != j)
                        Move(i, j);
                    j++;
                }
                else
                {
                    listindices.Remove(imagelist[i]);
                    if (disposeDiscarded)
                        imagelist[i].Dispose();
                }
            }
            imagelist.RemoveRange(j, ImageCount - j);
        }

        public void DisposeAll()
        {
            foreach (var item in imagelist)
                item.Dispose();
        }

        public void SaveToStream(Stream stream)
        {
            stream.Write(BitConverter.GetBytes(ImageCount), 0, 4);
            foreach (var item in imagelist)
                item.SaveToStream(stream);
            foreach (int i in imagelinks)
                stream.Write(BitConverter.GetBytes(i), 0, 4);
        }
    }
}
