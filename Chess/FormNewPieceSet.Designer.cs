namespace Chess
{
    partial class FormNewPieceSet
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormNewPieceSet));
            this.buttonSelectDefault = new System.Windows.Forms.Button();
            this.buttonBrowse = new System.Windows.Forms.Button();
            this.buttonCancel = new System.Windows.Forms.Button();
            this.buttonOK = new System.Windows.Forms.Button();
            this.labelSetName = new System.Windows.Forms.Label();
            this.openSetDialog = new System.Windows.Forms.OpenFileDialog();
            this.pieceDisplay = new ChessBoardGUI.PieceDisplay();
            this.SuspendLayout();
            // 
            // buttonSelectDefault
            // 
            resources.ApplyResources(this.buttonSelectDefault, "buttonSelectDefault");
            this.buttonSelectDefault.Name = "buttonSelectDefault";
            this.buttonSelectDefault.UseVisualStyleBackColor = true;
            this.buttonSelectDefault.Click += new System.EventHandler(this.buttonSelectDefault_Click);
            // 
            // buttonBrowse
            // 
            resources.ApplyResources(this.buttonBrowse, "buttonBrowse");
            this.buttonBrowse.Name = "buttonBrowse";
            this.buttonBrowse.UseVisualStyleBackColor = true;
            this.buttonBrowse.Click += new System.EventHandler(this.buttonBrowse_Click);
            // 
            // buttonCancel
            // 
            resources.ApplyResources(this.buttonCancel, "buttonCancel");
            this.buttonCancel.Name = "buttonCancel";
            this.buttonCancel.UseVisualStyleBackColor = true;
            this.buttonCancel.Click += new System.EventHandler(this.buttonCancel_Click);
            // 
            // buttonOK
            // 
            resources.ApplyResources(this.buttonOK, "buttonOK");
            this.buttonOK.Name = "buttonOK";
            this.buttonOK.UseVisualStyleBackColor = true;
            this.buttonOK.Click += new System.EventHandler(this.buttonOK_Click);
            // 
            // labelSetName
            // 
            resources.ApplyResources(this.labelSetName, "labelSetName");
            this.labelSetName.Name = "labelSetName";
            // 
            // openSetDialog
            // 
            resources.ApplyResources(this.openSetDialog, "openSetDialog");
            // 
            // pieceDisplay
            // 
            resources.ApplyResources(this.pieceDisplay, "pieceDisplay");
            this.pieceDisplay.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.pieceDisplay.Name = "pieceDisplay";
            this.pieceDisplay.Piece = null;
            // 
            // FormNewPieceSet
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.labelSetName);
            this.Controls.Add(this.buttonOK);
            this.Controls.Add(this.pieceDisplay);
            this.Controls.Add(this.buttonCancel);
            this.Controls.Add(this.buttonBrowse);
            this.Controls.Add(this.buttonSelectDefault);
            this.Name = "FormNewPieceSet";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.FormNewPieceSet_FormClosed);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button buttonSelectDefault;
        private System.Windows.Forms.Button buttonBrowse;
        private System.Windows.Forms.Button buttonCancel;
        private ChessBoardGUI.PieceDisplay pieceDisplay;
        private System.Windows.Forms.Button buttonOK;
        private System.Windows.Forms.Label labelSetName;
        private System.Windows.Forms.OpenFileDialog openSetDialog;
    }
}