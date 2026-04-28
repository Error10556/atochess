namespace Chess
{
    partial class FormMain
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain));
            this.buttonNewGameBlack = new System.Windows.Forms.Button();
            this.buttonNewGameWhite = new System.Windows.Forms.Button();
            this.buttonFlip = new System.Windows.Forms.Button();
            this.buttonToggleSettings = new System.Windows.Forms.Button();
            this.lPieceSet = new System.Windows.Forms.Label();
            this.buttonChangePieceSet = new System.Windows.Forms.Button();
            this.panelButtons = new System.Windows.Forms.Panel();
            this.chessBoardContainer = new ChessBoardGUI.ChessBoardContainer();
            this.panelColors = new System.Windows.Forms.Panel();
            this.hsvLight = new Chess.HSVSliders();
            this.hsvDark = new Chess.HSVSliders();
            this.hsvHighlight = new Chess.HSVSliders();
            this.hsvHighdark = new Chess.HSVSliders();
            this.hsvLegalMoveColor = new Chess.HSVSliders();
            this.hsvSelection = new Chess.HSVSliders();
            this.panelGameData = new System.Windows.Forms.Panel();
            this.labelPowered = new System.Windows.Forms.Label();
            this.depth = new System.Windows.Forms.Label();
            this.lDepth = new System.Windows.Forms.Label();
            this.eval = new System.Windows.Forms.Label();
            this.checkShowEval = new System.Windows.Forms.CheckBox();
            this.curStates = new System.Windows.Forms.Label();
            this.lCurStates = new System.Windows.Forms.Label();
            this.boxMaxStates = new Chess.IntTextBox();
            this.boxMinStates = new Chess.IntTextBox();
            this.lMaxStates = new System.Windows.Forms.Label();
            this.lMinStates = new System.Windows.Forms.Label();
            this.dataUpdater = new System.Windows.Forms.Timer(this.components);
            this.panelButtons.SuspendLayout();
            this.panelColors.SuspendLayout();
            this.panelGameData.SuspendLayout();
            this.SuspendLayout();
            // 
            // buttonNewGameBlack
            // 
            resources.ApplyResources(this.buttonNewGameBlack, "buttonNewGameBlack");
            this.buttonNewGameBlack.Name = "buttonNewGameBlack";
            this.buttonNewGameBlack.UseVisualStyleBackColor = true;
            this.buttonNewGameBlack.Click += new System.EventHandler(this.buttonNewGameBlack_Click);
            // 
            // buttonNewGameWhite
            // 
            resources.ApplyResources(this.buttonNewGameWhite, "buttonNewGameWhite");
            this.buttonNewGameWhite.Name = "buttonNewGameWhite";
            this.buttonNewGameWhite.UseVisualStyleBackColor = true;
            this.buttonNewGameWhite.Click += new System.EventHandler(this.buttonNewGameWhite_Click);
            // 
            // buttonFlip
            // 
            resources.ApplyResources(this.buttonFlip, "buttonFlip");
            this.buttonFlip.Name = "buttonFlip";
            this.buttonFlip.UseVisualStyleBackColor = true;
            this.buttonFlip.Click += new System.EventHandler(this.buttonFlip_Click);
            // 
            // buttonToggleSettings
            // 
            resources.ApplyResources(this.buttonToggleSettings, "buttonToggleSettings");
            this.buttonToggleSettings.Name = "buttonToggleSettings";
            this.buttonToggleSettings.UseVisualStyleBackColor = true;
            this.buttonToggleSettings.Click += new System.EventHandler(this.buttonToggleSettings_Click);
            // 
            // lPieceSet
            // 
            resources.ApplyResources(this.lPieceSet, "lPieceSet");
            this.lPieceSet.Name = "lPieceSet";
            // 
            // buttonChangePieceSet
            // 
            resources.ApplyResources(this.buttonChangePieceSet, "buttonChangePieceSet");
            this.buttonChangePieceSet.Name = "buttonChangePieceSet";
            this.buttonChangePieceSet.UseVisualStyleBackColor = true;
            this.buttonChangePieceSet.Click += new System.EventHandler(this.buttonChangePieceSet_Click);
            // 
            // panelButtons
            // 
            resources.ApplyResources(this.panelButtons, "panelButtons");
            this.panelButtons.Controls.Add(this.buttonNewGameWhite);
            this.panelButtons.Controls.Add(this.buttonNewGameBlack);
            this.panelButtons.Controls.Add(this.buttonFlip);
            this.panelButtons.Controls.Add(this.buttonToggleSettings);
            this.panelButtons.Name = "panelButtons";
            // 
            // chessBoardContainer
            // 
            resources.ApplyResources(this.chessBoardContainer, "chessBoardContainer");
            this.chessBoardContainer.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.chessBoardContainer.Name = "chessBoardContainer";
            // 
            // panelColors
            // 
            resources.ApplyResources(this.panelColors, "panelColors");
            this.panelColors.Controls.Add(this.hsvLight);
            this.panelColors.Controls.Add(this.hsvDark);
            this.panelColors.Controls.Add(this.hsvHighlight);
            this.panelColors.Controls.Add(this.hsvHighdark);
            this.panelColors.Controls.Add(this.hsvLegalMoveColor);
            this.panelColors.Controls.Add(this.hsvSelection);
            this.panelColors.Name = "panelColors";
            // 
            // hsvLight
            // 
            resources.ApplyResources(this.hsvLight, "hsvLight");
            this.hsvLight.Name = "hsvLight";
            this.hsvLight.TabStop = false;
            this.hsvLight.Value = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.hsvLight.ValueChanged += new System.EventHandler(this.hsvLight_ValueChanged);
            // 
            // hsvDark
            // 
            resources.ApplyResources(this.hsvDark, "hsvDark");
            this.hsvDark.Name = "hsvDark";
            this.hsvDark.TabStop = false;
            this.hsvDark.Value = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.hsvDark.ValueChanged += new System.EventHandler(this.hsvDark_ValueChanged);
            // 
            // hsvHighlight
            // 
            resources.ApplyResources(this.hsvHighlight, "hsvHighlight");
            this.hsvHighlight.Name = "hsvHighlight";
            this.hsvHighlight.TabStop = false;
            this.hsvHighlight.Value = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.hsvHighlight.ValueChanged += new System.EventHandler(this.hsvHighlight_ValueChanged);
            // 
            // hsvHighdark
            // 
            resources.ApplyResources(this.hsvHighdark, "hsvHighdark");
            this.hsvHighdark.Name = "hsvHighdark";
            this.hsvHighdark.TabStop = false;
            this.hsvHighdark.Value = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.hsvHighdark.ValueChanged += new System.EventHandler(this.hsvHighdark_ValueChanged);
            // 
            // hsvLegalMoveColor
            // 
            resources.ApplyResources(this.hsvLegalMoveColor, "hsvLegalMoveColor");
            this.hsvLegalMoveColor.Name = "hsvLegalMoveColor";
            this.hsvLegalMoveColor.TabStop = false;
            this.hsvLegalMoveColor.Value = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.hsvLegalMoveColor.ValueChanged += new System.EventHandler(this.hsvLegalMoveColor_ValueChanged);
            // 
            // hsvSelection
            // 
            resources.ApplyResources(this.hsvSelection, "hsvSelection");
            this.hsvSelection.Name = "hsvSelection";
            this.hsvSelection.TabStop = false;
            this.hsvSelection.Value = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.hsvSelection.ValueChanged += new System.EventHandler(this.hsvSelection_ValueChanged);
            // 
            // panelGameData
            // 
            resources.ApplyResources(this.panelGameData, "panelGameData");
            this.panelGameData.Controls.Add(this.labelPowered);
            this.panelGameData.Controls.Add(this.depth);
            this.panelGameData.Controls.Add(this.lDepth);
            this.panelGameData.Controls.Add(this.eval);
            this.panelGameData.Controls.Add(this.checkShowEval);
            this.panelGameData.Controls.Add(this.curStates);
            this.panelGameData.Controls.Add(this.lCurStates);
            this.panelGameData.Controls.Add(this.boxMaxStates);
            this.panelGameData.Controls.Add(this.boxMinStates);
            this.panelGameData.Controls.Add(this.lMaxStates);
            this.panelGameData.Controls.Add(this.lMinStates);
            this.panelGameData.Name = "panelGameData";
            // 
            // labelPowered
            // 
            resources.ApplyResources(this.labelPowered, "labelPowered");
            this.labelPowered.Name = "labelPowered";
            // 
            // depth
            // 
            resources.ApplyResources(this.depth, "depth");
            this.depth.Name = "depth";
            // 
            // lDepth
            // 
            resources.ApplyResources(this.lDepth, "lDepth");
            this.lDepth.Name = "lDepth";
            // 
            // eval
            // 
            resources.ApplyResources(this.eval, "eval");
            this.eval.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.eval.Name = "eval";
            // 
            // checkShowEval
            // 
            resources.ApplyResources(this.checkShowEval, "checkShowEval");
            this.checkShowEval.Name = "checkShowEval";
            this.checkShowEval.UseVisualStyleBackColor = true;
            this.checkShowEval.CheckedChanged += new System.EventHandler(this.checkShowEval_CheckedChanged);
            // 
            // curStates
            // 
            resources.ApplyResources(this.curStates, "curStates");
            this.curStates.Name = "curStates";
            // 
            // lCurStates
            // 
            resources.ApplyResources(this.lCurStates, "lCurStates");
            this.lCurStates.Name = "lCurStates";
            // 
            // boxMaxStates
            // 
            resources.ApplyResources(this.boxMaxStates, "boxMaxStates");
            this.boxMaxStates.Name = "boxMaxStates";
            this.boxMaxStates.Value = 1000000;
            this.boxMaxStates.ValueChanged += new System.EventHandler(this.boxMaxStates_ValueChanged);
            // 
            // boxMinStates
            // 
            resources.ApplyResources(this.boxMinStates, "boxMinStates");
            this.boxMinStates.Name = "boxMinStates";
            this.boxMinStates.Value = 400000;
            this.boxMinStates.ValueChanged += new System.EventHandler(this.boxMinStates_ValueChanged);
            // 
            // lMaxStates
            // 
            resources.ApplyResources(this.lMaxStates, "lMaxStates");
            this.lMaxStates.Name = "lMaxStates";
            // 
            // lMinStates
            // 
            resources.ApplyResources(this.lMinStates, "lMinStates");
            this.lMinStates.Name = "lMinStates";
            // 
            // dataUpdater
            // 
            this.dataUpdater.Enabled = true;
            this.dataUpdater.Interval = 500;
            this.dataUpdater.Tick += new System.EventHandler(this.dataUpdater_Tick);
            // 
            // FormMain
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            resources.ApplyResources(this, "$this");
            this.Controls.Add(this.panelGameData);
            this.Controls.Add(this.panelColors);
            this.Controls.Add(this.panelButtons);
            this.Controls.Add(this.buttonChangePieceSet);
            this.Controls.Add(this.lPieceSet);
            this.Controls.Add(this.chessBoardContainer);
            this.Name = "FormMain";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FormMain_FormClosing);
            this.panelButtons.ResumeLayout(false);
            this.panelColors.ResumeLayout(false);
            this.panelGameData.ResumeLayout(false);
            this.panelGameData.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private ChessBoardGUI.ChessBoardContainer chessBoardContainer;
        private System.Windows.Forms.Button buttonNewGameBlack;
        private HSVSliders hsvLight;
        private HSVSliders hsvDark;
        private HSVSliders hsvHighdark;
        private HSVSliders hsvHighlight;
        private System.Windows.Forms.Button buttonNewGameWhite;
        private System.Windows.Forms.Button buttonFlip;
        private HSVSliders hsvLegalMoveColor;
        private HSVSliders hsvSelection;
        private System.Windows.Forms.Button buttonToggleSettings;
        private System.Windows.Forms.Label lPieceSet;
        private System.Windows.Forms.Button buttonChangePieceSet;
        private System.Windows.Forms.Panel panelButtons;
        private System.Windows.Forms.Panel panelColors;
        private System.Windows.Forms.Panel panelGameData;
        private System.Windows.Forms.Label lMaxStates;
        private System.Windows.Forms.Label lMinStates;
        private IntTextBox boxMinStates;
        private IntTextBox boxMaxStates;
        private System.Windows.Forms.Label curStates;
        private System.Windows.Forms.Label lCurStates;
        private System.Windows.Forms.CheckBox checkShowEval;
        private System.Windows.Forms.Label eval;
        private System.Windows.Forms.Timer dataUpdater;
        private System.Windows.Forms.Label depth;
        private System.Windows.Forms.Label lDepth;
        private System.Windows.Forms.Label labelPowered;
    }
}

