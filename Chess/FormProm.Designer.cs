namespace Chess
{
    partial class FormProm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormProm));
            this.pdKnight = new ChessBoardGUI.PieceDisplay();
            this.lHeader = new System.Windows.Forms.Label();
            this.lKnight = new System.Windows.Forms.Label();
            this.lBishop = new System.Windows.Forms.Label();
            this.pdBishop = new ChessBoardGUI.PieceDisplay();
            this.lRook = new System.Windows.Forms.Label();
            this.pdRook = new ChessBoardGUI.PieceDisplay();
            this.lQueen = new System.Windows.Forms.Label();
            this.pdQueen = new ChessBoardGUI.PieceDisplay();
            this.SuspendLayout();
            // 
            // pdKnight
            // 
            resources.ApplyResources(this.pdKnight, "pdKnight");
            this.pdKnight.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pdKnight.Name = "pdKnight";
            this.pdKnight.Piece = null;
            this.pdKnight.Click += new System.EventHandler(this.pdKnight_Click);
            // 
            // lHeader
            // 
            resources.ApplyResources(this.lHeader, "lHeader");
            this.lHeader.Name = "lHeader";
            // 
            // lKnight
            // 
            resources.ApplyResources(this.lKnight, "lKnight");
            this.lKnight.Name = "lKnight";
            // 
            // lBishop
            // 
            resources.ApplyResources(this.lBishop, "lBishop");
            this.lBishop.Name = "lBishop";
            // 
            // pdBishop
            // 
            resources.ApplyResources(this.pdBishop, "pdBishop");
            this.pdBishop.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pdBishop.Name = "pdBishop";
            this.pdBishop.Piece = null;
            this.pdBishop.Click += new System.EventHandler(this.pdBishop_Click);
            // 
            // lRook
            // 
            resources.ApplyResources(this.lRook, "lRook");
            this.lRook.Name = "lRook";
            // 
            // pdRook
            // 
            resources.ApplyResources(this.pdRook, "pdRook");
            this.pdRook.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pdRook.Name = "pdRook";
            this.pdRook.Piece = null;
            this.pdRook.Click += new System.EventHandler(this.pdRook_Click);
            // 
            // lQueen
            // 
            resources.ApplyResources(this.lQueen, "lQueen");
            this.lQueen.Name = "lQueen";
            // 
            // pdQueen
            // 
            resources.ApplyResources(this.pdQueen, "pdQueen");
            this.pdQueen.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pdQueen.Name = "pdQueen";
            this.pdQueen.Piece = null;
            this.pdQueen.Click += new System.EventHandler(this.pdQueen_Click);
            // 
            // FormProm
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.lQueen);
            this.Controls.Add(this.pdQueen);
            this.Controls.Add(this.lRook);
            this.Controls.Add(this.pdRook);
            this.Controls.Add(this.lBishop);
            this.Controls.Add(this.pdBishop);
            this.Controls.Add(this.lKnight);
            this.Controls.Add(this.lHeader);
            this.Controls.Add(this.pdKnight);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormProm";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private ChessBoardGUI.PieceDisplay pdKnight;
        private System.Windows.Forms.Label lHeader;
        private System.Windows.Forms.Label lKnight;
        private System.Windows.Forms.Label lBishop;
        private ChessBoardGUI.PieceDisplay pdBishop;
        private System.Windows.Forms.Label lRook;
        private ChessBoardGUI.PieceDisplay pdRook;
        private System.Windows.Forms.Label lQueen;
        private ChessBoardGUI.PieceDisplay pdQueen;
    }
}