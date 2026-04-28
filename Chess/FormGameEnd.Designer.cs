namespace Chess
{
    partial class FormGameEnd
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormGameEnd));
            this.lBlack = new System.Windows.Forms.Label();
            this.lWhite = new System.Windows.Forms.Label();
            this.lStalemate = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lBlack
            // 
            resources.ApplyResources(this.lBlack, "lBlack");
            this.lBlack.Name = "lBlack";
            // 
            // lWhite
            // 
            resources.ApplyResources(this.lWhite, "lWhite");
            this.lWhite.Name = "lWhite";
            // 
            // lStalemate
            // 
            resources.ApplyResources(this.lStalemate, "lStalemate");
            this.lStalemate.Name = "lStalemate";
            // 
            // FormGameEnd
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.lBlack);
            this.Controls.Add(this.lWhite);
            this.Controls.Add(this.lStalemate);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormGameEnd";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lBlack;
        private System.Windows.Forms.Label lWhite;
        private System.Windows.Forms.Label lStalemate;
    }
}