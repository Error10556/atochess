using System;
using System.Windows.Forms;
using System.Drawing;

namespace ImageTrimming
{
    public class ImageTrimmer : Control
    {
        public ImageTrimmer()
        {
            ResizeRedraw = true;
            DoubleBuffered = true;
        }

        Image img;
        public Image Image
        {
            get => img;
            set
            {
                if (img == value)
                    return;
                img = value;
                prevzoomedsize = Size.Empty;
                Cursor = Cursors.Default;
                trimming = Rectangle.Empty;
                if (img != null)
                {
                    trimming = new Rectangle(Point.Empty, img.Size);
                    TrimmingChanged?.Invoke(this, EventArgs.Empty);
                }
                Invalidate();
            }
        }

        Bitmap resizedbuf = new Bitmap(500, 500);
        Size prevzoomedsize = Size.Empty;

        Pen trimPen = new Pen(Color.Red);
        public Color TrimRectColor
        {
            get => trimPen.Color;
            set
            {
                if (trimPen.Color == value)
                    return;
                trimPen.Color = value;
                Invalidate();
            }
        }

        Rectangle GetZoom()
        {
            Rectangle result = new Rectangle();
            float ratio = (float)img.Width / img.Height;
            Rectangle client = PaddedClientRect;
            float clientr = (float)client.Width / client.Height;
            if (ratio > clientr)
            {
                result.Width = client.Width;
                result.Height = (int)(result.Width / ratio);
            }
            else
            {
                result.Height = client.Height;
                result.Width = (int)(result.Height * ratio);
            }
            result.X = (client.Width - result.Width) / 2 + client.X;
            result.Y = (client.Height - result.Height) / 2 + client.X;
            return result;
        }

        Rectangle trimming = Rectangle.Empty;
        public Rectangle Trimming
        {
            get => trimming;
            set
            {
                if (value.Width <= 0 || value.Height <= 0)
                    value = Rectangle.Empty;
                if (value == trimming)
                    return;
                trimming = value;
                Invalidate();
                TrimmingChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        int imagePadding = 3;
        public int ImagePadding
        {
            get => imagePadding;
            set
            {
                if (value < 0)
                    value = 0;
                if (value == imagePadding)
                    return;
                imagePadding = value;
                Invalidate();
            }
        }

        public Rectangle PaddedClientRect => new Rectangle(imagePadding, imagePadding,
            Width - 2 * imagePadding, Height - 2 * imagePadding);

        const int bufresizestep = 300;

        void UpdateZoomedImage(Size size)
        {
            if (prevzoomedsize == size)
                return;
            Size newsize = resizedbuf.Size;
            while (size.Width > newsize.Width)
                newsize.Width += bufresizestep;
            while (size.Height > newsize.Height)
                newsize.Height += bufresizestep;
            if (newsize != resizedbuf.Size)
            {
                resizedbuf.Dispose();
                resizedbuf = new Bitmap(newsize.Width, newsize.Height);
            }
            using (Graphics canvas = Graphics.FromImage(resizedbuf))
            {
                Rectangle r = new Rectangle(Point.Empty, size);
                using (Region reg = new Region(r))
                {
                    canvas.Clip = reg;
                    canvas.Clear(BackColor);
                    canvas.DrawImage(img, r);
                }
            }
        }

        enum DragType
        {
            //TopLeft, Top, TopRight, Right, BottomRight, Bottom, BottomLeft, Left, Whole
            Left = 1, Top = 2, Right = 4, Bottom = 8,
            TopLeft = 3, TopRight = 6, BottomLeft = 9, BottomRight = 12,
            Whole = 0,
        }

        DragType dtype;
        bool dragging = false;
        Point prevLocation;

        Rectangle ImageToClient(Rectangle r)
        {
            Rectangle imgrect = GetZoom();
            return new Rectangle(imgrect.X + r.X * imgrect.Width / img.Width,
                imgrect.Y + r.Y * imgrect.Height / img.Height,
                r.Width * imgrect.Width / img.Width,
                r.Height * imgrect.Height / img.Height);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics canvas = e.Graphics;
            canvas.Clear(BackColor);
            Rectangle r = PaddedClientRect;
            if (r.Width <= 0 || r.Height <= 0 || img == null)
                return;
            var zoomed = GetZoom();
            UpdateZoomedImage(zoomed.Size);
            canvas.DrawImage(resizedbuf, zoomed, new Rectangle(Point.Empty, zoomed.Size), GraphicsUnit.Pixel);
            Rectangle clienttrim = ImageToClient(trimming);
            clienttrim.X--; clienttrim.Y--; clienttrim.Width++; clienttrim.Height++;
            canvas.DrawRectangle(trimPen, clienttrim);
        }

        static int ManhattanDist(Point a, Point b) => Math.Abs(a.X - b.X) + Math.Abs(a.Y - b.Y);

        const int MinDist = 5;

        DragType DecideDragType(Point pt)
        {
            Rectangle trimclient = ImageToClient(trimming);
            DragType res = DragType.Whole;
            int mindist = MinDist + 1;
            int dist = ManhattanDist(pt, trimclient.Location);
            if (dist < mindist)
            {
                mindist = dist;
                res = DragType.TopLeft;
            }
            dist = ManhattanDist(pt, new Point(trimclient.Right, trimclient.Y));
            if (dist < mindist)
            {
                mindist = dist;
                res = DragType.TopRight;
            }
            dist = ManhattanDist(pt, new Point(trimclient.Right, trimclient.Bottom));
            if (dist < mindist)
            {
                mindist = dist;
                res = DragType.BottomRight;
            }
            dist = ManhattanDist(pt, new Point(trimclient.X, trimclient.Bottom));
            if (dist < mindist)
            {
                mindist = dist;
                res = DragType.BottomLeft;
            }
            if (res != DragType.Whole)
                return res;
            if (pt.X >= trimclient.X && pt.X <= trimclient.Right)
            {
                dist = Math.Abs(pt.Y - trimclient.Y);
                if (dist < mindist)
                {
                    mindist = dist;
                    res = DragType.Top;
                }
                dist = Math.Abs(pt.Y - trimclient.Bottom);
                if (dist < mindist)
                {
                    mindist = dist;
                    res = DragType.Bottom;
                }
            }
            if (pt.Y >= trimclient.Y && pt.Y <= trimclient.Bottom)
            {
                dist = Math.Abs(pt.X - trimclient.X);
                if (dist < mindist)
                {
                    mindist = dist;
                    res = DragType.Left;
                }
                dist = Math.Abs(pt.X - trimclient.Right);
                if (dist < mindist)
                {
                    mindist = dist;
                    res = DragType.Right;
                }
            }
            return res;
        }

        static int Clamp(int min, int max, int val) => Math.Max(min, Math.Min(max, val));

        void PerformTrimmingDrag(Point newLocation)
        {
            Rectangle res = trimming;
            int bufr = res.Right, bufb = res.Bottom;
            Point imgl = ClientToImg(newLocation);
            if (dtype == DragType.Whole)
            {
                Point previmgl = ClientToImg(prevLocation);
                res.X = Clamp(0, img.Width - trimming.Width, res.X + imgl.X - previmgl.X);
                res.Y = Clamp(0, img.Height - trimming.Height, res.Y + imgl.Y - previmgl.Y);
                prevLocation = newLocation;
            }
            else
            {
                if (dtype.HasFlag(DragType.Left))
                {
                    res.X = Clamp(0, bufr - 1, imgl.X);
                    res.Width = bufr - res.X;
                }
                if (dtype.HasFlag(DragType.Top))
                {
                    res.Y = Clamp(0, bufb - 1, imgl.Y);
                    res.Height = bufb - res.Y;
                }
                if (dtype.HasFlag(DragType.Right))
                    res.Width = Clamp(res.X + 1, img.Width, imgl.X) - res.X;
                if (dtype.HasFlag(DragType.Bottom))
                    res.Height = Clamp(res.Y + 1, img.Height, imgl.Y) - res.Y;
            }
            Trimming = res;
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (dragging)
            {
                PerformTrimmingDrag(e.Location);
                return;
            }
            if (!CanDrag)
            {
                Cursor = Cursors.Default;
                return;
            }
            switch (DecideDragType(e.Location))
            {
                case DragType.Left:
                case DragType.Right:
                    Cursor = Cursors.SizeWE;
                    break;
                case DragType.Top:
                case DragType.Bottom:
                    Cursor = Cursors.SizeNS;
                    break;
                case DragType.TopLeft:
                case DragType.BottomRight:
                    Cursor = Cursors.SizeNWSE;
                    break;
                case DragType.TopRight:
                case DragType.BottomLeft:
                    Cursor = Cursors.SizeNESW;
                    break;
                default:
                    Cursor = Cursors.SizeAll;
                    break;
            }
        }

        Point ClientToImg(Point pt)
        {
            Rectangle r = GetZoom();
            pt.X = (pt.X - r.X) * img.Width / r.Width;
            pt.Y = (pt.Y - r.Y) * img.Height / r.Height;
            return pt;
        }

        bool CanDrag => img != null && Height > 2 * imagePadding && Width > 2 * imagePadding;

        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (!CanDrag || dragging || e.Button != MouseButtons.Left)
                return;
            dragging = true;
            prevLocation = e.Location;
            dtype = DecideDragType(prevLocation);
            PerformTrimmingDrag(prevLocation);
            base.OnMouseDown(e);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            dragging = false;
            base.OnMouseUp(e);
        }

        protected override void Dispose(bool disposing)
        {
            resizedbuf?.Dispose();
            resizedbuf = null;
            base.Dispose(disposing);
        }

        public event EventHandler TrimmingChanged;
    }
}
