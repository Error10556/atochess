namespace PieceSetConstructor
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.imagesListBox = new System.Windows.Forms.ListBox();
            this.label1 = new System.Windows.Forms.Label();
            this.buttonAddImages = new System.Windows.Forms.Button();
            this.buttonDeleteImage = new System.Windows.Forms.Button();
            this.openImageDialog = new System.Windows.Forms.OpenFileDialog();
            this.label2 = new System.Windows.Forms.Label();
            this.comboBoxPieces = new System.Windows.Forms.ComboBox();
            this.buttonResetPieceImage = new System.Windows.Forms.Button();
            this.buttonSetPieceImage = new System.Windows.Forms.Button();
            this.buttonExport = new System.Windows.Forms.Button();
            this.buttonRemoveUnused = new System.Windows.Forms.Button();
            this.saveFileDialog = new System.Windows.Forms.SaveFileDialog();
            this.piecePreviewRight = new PieceSetConstructor.PiecePreviewDynBG();
            this.piecePreview = new PieceSetConstructor.PiecePreviewDynBG();
            this.chessBoardContainer = new ChessBoardGUI.ChessBoardContainer();
            this.SuspendLayout();
            // 
            // imagesListBox
            // 
            this.imagesListBox.FormattingEnabled = true;
            this.imagesListBox.ItemHeight = 20;
            this.imagesListBox.Location = new System.Drawing.Point(12, 32);
            this.imagesListBox.Name = "imagesListBox";
            this.imagesListBox.Size = new System.Drawing.Size(258, 224);
            this.imagesListBox.TabIndex = 0;
            this.imagesListBox.SelectedIndexChanged += new System.EventHandler(this.imagesListBox_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(90, 20);
            this.label1.TabIndex = 1;
            this.label1.Text = "Resources:";
            // 
            // buttonAddImages
            // 
            this.buttonAddImages.Location = new System.Drawing.Point(12, 262);
            this.buttonAddImages.Name = "buttonAddImages";
            this.buttonAddImages.Size = new System.Drawing.Size(44, 44);
            this.buttonAddImages.TabIndex = 2;
            this.buttonAddImages.Text = "+";
            this.buttonAddImages.UseVisualStyleBackColor = true;
            this.buttonAddImages.Click += new System.EventHandler(this.buttonAddImages_Click);
            // 
            // buttonDeleteImage
            // 
            this.buttonDeleteImage.Location = new System.Drawing.Point(62, 262);
            this.buttonDeleteImage.Name = "buttonDeleteImage";
            this.buttonDeleteImage.Size = new System.Drawing.Size(44, 44);
            this.buttonDeleteImage.TabIndex = 3;
            this.buttonDeleteImage.Text = "-";
            this.buttonDeleteImage.UseVisualStyleBackColor = true;
            this.buttonDeleteImage.Click += new System.EventHandler(this.buttonDeleteImage_Click);
            // 
            // openImageDialog
            // 
            this.openImageDialog.FileName = "openFileDialog1";
            this.openImageDialog.Filter = "Images|*.png;*.jpg;*.jpeg;*.bmp";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(476, 9);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(60, 20);
            this.label2.TabIndex = 5;
            this.label2.Text = "Pieces:";
            // 
            // comboBoxPieces
            // 
            this.comboBoxPieces.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxPieces.FormattingEnabled = true;
            this.comboBoxPieces.Location = new System.Drawing.Point(480, 214);
            this.comboBoxPieces.Name = "comboBoxPieces";
            this.comboBoxPieces.Size = new System.Drawing.Size(210, 28);
            this.comboBoxPieces.TabIndex = 6;
            this.comboBoxPieces.SelectedIndexChanged += new System.EventHandler(this.comboBoxPieces_SelectedIndexChanged);
            // 
            // buttonResetPieceImage
            // 
            this.buttonResetPieceImage.Location = new System.Drawing.Point(480, 66);
            this.buttonResetPieceImage.Name = "buttonResetPieceImage";
            this.buttonResetPieceImage.Size = new System.Drawing.Size(76, 27);
            this.buttonResetPieceImage.TabIndex = 8;
            this.buttonResetPieceImage.Text = "Reset";
            this.buttonResetPieceImage.UseVisualStyleBackColor = true;
            this.buttonResetPieceImage.Click += new System.EventHandler(this.buttonResetPieceImage_Click);
            // 
            // buttonSetPieceImage
            // 
            this.buttonSetPieceImage.Location = new System.Drawing.Point(480, 99);
            this.buttonSetPieceImage.Name = "buttonSetPieceImage";
            this.buttonSetPieceImage.Size = new System.Drawing.Size(76, 27);
            this.buttonSetPieceImage.TabIndex = 9;
            this.buttonSetPieceImage.Text = "Set";
            this.buttonSetPieceImage.UseVisualStyleBackColor = true;
            this.buttonSetPieceImage.Click += new System.EventHandler(this.buttonSetPieceImage_Click);
            // 
            // buttonExport
            // 
            this.buttonExport.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.buttonExport.Location = new System.Drawing.Point(12, 493);
            this.buttonExport.Name = "buttonExport";
            this.buttonExport.Size = new System.Drawing.Size(90, 54);
            this.buttonExport.TabIndex = 11;
            this.buttonExport.Text = "Export";
            this.buttonExport.UseVisualStyleBackColor = true;
            this.buttonExport.Click += new System.EventHandler(this.buttonExport_Click);
            // 
            // buttonRemoveUnused
            // 
            this.buttonRemoveUnused.Location = new System.Drawing.Point(12, 312);
            this.buttonRemoveUnused.Name = "buttonRemoveUnused";
            this.buttonRemoveUnused.Size = new System.Drawing.Size(156, 44);
            this.buttonRemoveUnused.TabIndex = 12;
            this.buttonRemoveUnused.Text = "Remove unused";
            this.buttonRemoveUnused.UseVisualStyleBackColor = true;
            this.buttonRemoveUnused.Click += new System.EventHandler(this.buttonRemoveUnused_Click);
            // 
            // saveFileDialog
            // 
            this.saveFileDialog.Filter = "Chess piece sets|*.cps";
            this.saveFileDialog.RestoreDirectory = true;
            // 
            // piecePreviewRight
            // 
            this.piecePreviewRight.Location = new System.Drawing.Point(562, 32);
            this.piecePreviewRight.Name = "piecePreviewRight";
            this.piecePreviewRight.Size = new System.Drawing.Size(128, 176);
            this.piecePreviewRight.TabIndex = 7;
            this.piecePreviewRight.Text = "piecePreviewDynBG1";
            // 
            // piecePreview
            // 
            this.piecePreview.Location = new System.Drawing.Point(276, 32);
            this.piecePreview.Name = "piecePreview";
            this.piecePreview.Size = new System.Drawing.Size(128, 176);
            this.piecePreview.TabIndex = 4;
            // 
            // chessBoardContainer
            // 
            this.chessBoardContainer.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.chessBoardContainer.Location = new System.Drawing.Point(276, 262);
            this.chessBoardContainer.Name = "chessBoardContainer";
            this.chessBoardContainer.Size = new System.Drawing.Size(414, 285);
            this.chessBoardContainer.TabIndex = 13;
            // 
            // Form1
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(702, 559);
            this.Controls.Add(this.chessBoardContainer);
            this.Controls.Add(this.buttonRemoveUnused);
            this.Controls.Add(this.buttonExport);
            this.Controls.Add(this.buttonSetPieceImage);
            this.Controls.Add(this.buttonResetPieceImage);
            this.Controls.Add(this.piecePreviewRight);
            this.Controls.Add(this.comboBoxPieces);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.piecePreview);
            this.Controls.Add(this.buttonDeleteImage);
            this.Controls.Add(this.buttonAddImages);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.imagesListBox);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.MinimumSize = new System.Drawing.Size(718, 598);
            this.Name = "Form1";
            this.Text = "Chess set constructor";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListBox imagesListBox;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button buttonAddImages;
        private System.Windows.Forms.Button buttonDeleteImage;
        private System.Windows.Forms.OpenFileDialog openImageDialog;
        private PiecePreviewDynBG piecePreview;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox comboBoxPieces;
        private PiecePreviewDynBG piecePreviewRight;
        private System.Windows.Forms.Button buttonResetPieceImage;
        private System.Windows.Forms.Button buttonSetPieceImage;
        private System.Windows.Forms.Button buttonExport;
        private System.Windows.Forms.Button buttonRemoveUnused;
        private System.Windows.Forms.SaveFileDialog saveFileDialog;
        private ChessBoardGUI.ChessBoardContainer chessBoardContainer;
    }
}

