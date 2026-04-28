namespace PieceSetConstructor
{
    partial class FormAddImage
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
            this.labelCurrentAction = new System.Windows.Forms.Label();
            this.imageTrimmer = new ImageTrimming.ImageTrimmer();
            this.buttonBack = new System.Windows.Forms.Button();
            this.buttonDone = new System.Windows.Forms.Button();
            this.buttonAutoTrim = new System.Windows.Forms.Button();
            this.labelPreview = new System.Windows.Forms.Label();
            this.piecePreview = new PieceSetConstructor.PiecePreviewDynBG();
            this.textBoxName = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // labelCurrentAction
            // 
            this.labelCurrentAction.AutoSize = true;
            this.labelCurrentAction.Location = new System.Drawing.Point(12, 64);
            this.labelCurrentAction.Name = "labelCurrentAction";
            this.labelCurrentAction.Size = new System.Drawing.Size(165, 24);
            this.labelCurrentAction.TabIndex = 0;
            this.labelCurrentAction.Text = "labelCurrentAction";
            // 
            // imageTrimmer
            // 
            this.imageTrimmer.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.imageTrimmer.BackColor = System.Drawing.Color.DarkGray;
            this.imageTrimmer.Image = null;
            this.imageTrimmer.ImagePadding = 3;
            this.imageTrimmer.Location = new System.Drawing.Point(12, 91);
            this.imageTrimmer.Name = "imageTrimmer";
            this.imageTrimmer.Size = new System.Drawing.Size(433, 319);
            this.imageTrimmer.TabIndex = 1;
            this.imageTrimmer.Text = "imageTrimmer1";
            this.imageTrimmer.Trimming = new System.Drawing.Rectangle(0, 0, 0, 0);
            this.imageTrimmer.TrimRectColor = System.Drawing.Color.Red;
            this.imageTrimmer.TrimmingChanged += new System.EventHandler(this.imageTrimmer_TrimmingChanged);
            // 
            // buttonBack
            // 
            this.buttonBack.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.buttonBack.Location = new System.Drawing.Point(12, 416);
            this.buttonBack.Name = "buttonBack";
            this.buttonBack.Size = new System.Drawing.Size(111, 45);
            this.buttonBack.TabIndex = 2;
            this.buttonBack.Text = "<<Back";
            this.buttonBack.UseVisualStyleBackColor = true;
            this.buttonBack.Click += new System.EventHandler(this.buttonBack_Click);
            // 
            // buttonDone
            // 
            this.buttonDone.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonDone.Location = new System.Drawing.Point(497, 416);
            this.buttonDone.Name = "buttonDone";
            this.buttonDone.Size = new System.Drawing.Size(111, 45);
            this.buttonDone.TabIndex = 3;
            this.buttonDone.Text = "Done>>";
            this.buttonDone.UseVisualStyleBackColor = true;
            this.buttonDone.Click += new System.EventHandler(this.buttonDone_Click);
            // 
            // buttonAutoTrim
            // 
            this.buttonAutoTrim.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.buttonAutoTrim.Location = new System.Drawing.Point(145, 416);
            this.buttonAutoTrim.Name = "buttonAutoTrim";
            this.buttonAutoTrim.Size = new System.Drawing.Size(111, 45);
            this.buttonAutoTrim.TabIndex = 4;
            this.buttonAutoTrim.Text = "Auto";
            this.buttonAutoTrim.UseVisualStyleBackColor = true;
            this.buttonAutoTrim.Click += new System.EventHandler(this.buttonAutoTrim_Click);
            // 
            // labelPreview
            // 
            this.labelPreview.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.labelPreview.AutoSize = true;
            this.labelPreview.Location = new System.Drawing.Point(451, 64);
            this.labelPreview.Name = "labelPreview";
            this.labelPreview.Size = new System.Drawing.Size(82, 24);
            this.labelPreview.TabIndex = 7;
            this.labelPreview.Text = "Preview:";
            // 
            // piecePreview
            // 
            this.piecePreview.Location = new System.Drawing.Point(455, 91);
            this.piecePreview.Name = "piecePreview";
            this.piecePreview.Size = new System.Drawing.Size(153, 201);
            this.piecePreview.TabIndex = 8;
            this.piecePreview.Text = "piecePreviewDynBG1";
            // 
            // textBoxName
            // 
            this.textBoxName.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.textBoxName.Location = new System.Drawing.Point(12, 12);
            this.textBoxName.Name = "textBoxName";
            this.textBoxName.Size = new System.Drawing.Size(596, 29);
            this.textBoxName.TabIndex = 9;
            this.textBoxName.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // FormAddImage
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(620, 473);
            this.Controls.Add(this.textBoxName);
            this.Controls.Add(this.piecePreview);
            this.Controls.Add(this.labelPreview);
            this.Controls.Add(this.buttonAutoTrim);
            this.Controls.Add(this.buttonDone);
            this.Controls.Add(this.buttonBack);
            this.Controls.Add(this.imageTrimmer);
            this.Controls.Add(this.labelCurrentAction);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.MinimumSize = new System.Drawing.Size(636, 512);
            this.Name = "FormAddImage";
            this.Text = "Add image";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.FormAddImage_FormClosed);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label labelCurrentAction;
        private ImageTrimming.ImageTrimmer imageTrimmer;
        private System.Windows.Forms.Button buttonBack;
        private System.Windows.Forms.Button buttonDone;
        private System.Windows.Forms.Button buttonAutoTrim;
        private System.Windows.Forms.Label labelPreview;
        private PiecePreviewDynBG piecePreview;
        private System.Windows.Forms.TextBox textBoxName;
    }
}