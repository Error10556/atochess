using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Chess.Properties;
using ChessBoardGUI;
using ChessCore;
using Microsoft.Win32;

namespace Chess
{
    public partial class FormMain : Form
    {
        Settings settings = new Settings();

        const string defaultSetName = "<default>";

        ChessPieceSet defaultset;
        ChessBoard board;

        ChessPieceSet curPieceSet;

        Game game;

        public FormMain()
        {
            using (MemoryStream ms = new MemoryStream(Resources.pixel))
                defaultset = new ChessPieceSet(ms);
            InitializeComponent();
            board = chessBoardContainer.Board;
            board.Enabled = false;
            PlaceSettings();
            InitPieceSet();
            hsvLight.Value = settings.Light;
            hsvDark.Value = settings.Dark;
            hsvHighdark.Value = settings.HighDark;
            hsvHighlight.Value = settings.HighLight;
            hsvSelection.Value = settings.Selection;
            hsvLegalMoveColor.Value = settings.LegalMovesColor;
            board.Pieces = curPieceSet;
            board.BoardState = AtoBoardState.NewGame;
            board.PromotionSelectorFactory = new LocalizedPromotionSelectorFactory();
        }

        void ShowGameEnd(object sender, GameEnd end)
        {
            Invoke(new Action(() =>
            {
                using (var f = new FormGameEnd(end))
                    f.ShowDialog();
            }));
        }

        void InitPieceSet()
        {
            string filename = settings.PieceSetFilename;
            if (File.Exists(filename))
                try
                {
                    using (FileStream fs = new FileStream(filename, FileMode.Open, FileAccess.Read))
                        curPieceSet = new ChessPieceSet(fs);
                    buttonChangePieceSet.Text = Path.GetFileNameWithoutExtension(filename);
                    return;
                }
                catch
                { }
            curPieceSet = defaultset;
            buttonChangePieceSet.Text = defaultSetName;
        }

        bool settingsExpanded = false;
        void PlaceSettings()
        {
            if (settingsExpanded)
            {
                chessBoardContainer.Width = panelColors.Left - 16;
                panelButtons.Left = panelColors.Left;
                buttonToggleSettings.Text = ">>>";
            }
            else
            {
                panelButtons.Left = panelGameData.Left = ClientSize.Width - panelButtons.Width - 10;
                chessBoardContainer.Width = panelButtons.Left - 16;
                buttonToggleSettings.Text = "<<<";
            }
            panelColors.Visible = buttonChangePieceSet.Visible = lPieceSet.Visible = settingsExpanded;
            panelGameData.Visible = !settingsExpanded;
        }

        private void buttonChangePieceSet_Click(object sender, EventArgs e)
        {
            using (FormNewPieceSet f = new FormNewPieceSet())
            {
                if (f.ShowDialog() == DialogResult.Cancel)
                    return;
                if (curPieceSet != defaultset)
                    curPieceSet?.DisposeAll();
                if (f.ChosenDefault)
                {
                    curPieceSet = defaultset;
                    buttonChangePieceSet.Text = defaultSetName;
                    settings.PieceSetFilename = string.Empty;
                }
                else
                {
                    curPieceSet = f.Result;
                    buttonChangePieceSet.Text = f.SetName;
                    settings.PieceSetFilename = f.SetFilename;
                }
                board.Pieces = curPieceSet;
            }
        }

        private void buttonToggleSettings_Click(object sender, EventArgs e)
        {
            settingsExpanded = !settingsExpanded;
            PlaceSettings();
        }

        private void hsvLight_ValueChanged(object sender, EventArgs e)
        {
            board.Light = hsvLight.Value;
        }

        private void hsvHighlight_ValueChanged(object sender, EventArgs e)
        {
            board.HighlightLightColor = hsvHighlight.Value;
        }

        private void hsvDark_ValueChanged(object sender, EventArgs e)
        {
            board.Dark = hsvDark.Value;
        }

        private void hsvHighdark_ValueChanged(object sender, EventArgs e)
        {
            board.HighlightDarkColor = hsvHighdark.Value;
        }

        private void hsvSelection_ValueChanged(object sender, EventArgs e)
        {
            board.SelectionColor = hsvSelection.Value;
        }

        private void hsvLegalMoveColor_ValueChanged(object sender, EventArgs e)
        {
            board.LegalMoveColor = hsvLegalMoveColor.Value;
        }

        private void FormMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            settings.Light = board.Light;
            settings.Dark = board.Dark;
            settings.HighLight = board.HighlightLightColor;
            settings.HighDark = board.HighlightDarkColor;
            settings.Selection = board.SelectionColor;
            settings.LegalMovesColor = board.LegalMoveColor;
            game?.Dispose();
        }

        private void buttonFlip_Click(object sender, EventArgs e)
        {
            if (game != null)
                game.FlipBoard = !game.FlipBoard;
        }

        private void buttonNewGameWhite_Click(object sender, EventArgs e) => NewGame(true);

        private void buttonNewGameBlack_Click(object sender, EventArgs e) => NewGame(false);

        void NewGame(bool white)
        {
            game?.Dispose();
            game = new Game(board, white, AtoBoardState.NewGame)
            {
                MinStates = boxMinStates.Value,
                MaxStates = boxMaxStates.Value,
            };
            game.GameEnded += ShowGameEnd;
        }

        private void dataUpdater_Tick(object sender, EventArgs e)
        {
            if (game == null)
                return;
            curStates.Text = game.CurrentStates.ToString();
            depth.Text = game.Lookahead.ToString();
            if (checkShowEval.Checked)
                eval.Text = game.Eval.ToString();
        }

        private void checkShowEval_CheckedChanged(object sender, EventArgs e)
        {
            if (checkShowEval.Checked)
            {
                eval.ResetText();
                eval.Visible = true;
            }
            else
                eval.Visible = false;
        }

        private void boxMinStates_ValueChanged(object sender, EventArgs e)
        {
            if (game != null)
                game.MinStates = boxMinStates.Value;
        }

        private void boxMaxStates_ValueChanged(object sender, EventArgs e)
        {
            if (game != null)
                game.MaxStates = boxMaxStates.Value;
        }
    }

    public class LocalizedPromotionSelectorFactory : PromotionSelectorFactory
    {
        DefaultPromotionSelectorFactory fact = new DefaultPromotionSelectorFactory();

        public override IPromotionSelector CreateForm(ChessPieceSet set, bool isWhite)
            => new FormProm(set, isWhite);
    }

    public class IntTextBox : TextBox
    {
        protected override void OnCreateControl()
        {
            base.OnCreateControl();
            UpdateText();
        }

        void UpdateText() => Text = Value.ToString();

        int value = 0;
        public int Value
        {
            get => value;
            set
            {
                if (value == this.value)
                    return;
                this.value = value;
                UpdateText();
                ValueChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        void UpdateValue()
        {
            if (int.TryParse(Text, out int res))
                Value = res;
            else
                UpdateText();
        }

        protected override void OnLostFocus(EventArgs e)
        {
            base.OnLostFocus(e);
            UpdateValue();
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.KeyCode == Keys.Return)
            {
                UpdateValue();
                e.Handled = true;
            }
        }

        public event EventHandler ValueChanged;
    }

    class Game : IDisposable
    {
        ChessBoard board;
        Bot bot;

        public int MinStates
        {
            get => bot.Minimum;
            set => bot.Minimum = value;
        }

        public int MaxStates
        {
            get => bot.Maximum;
            set => bot.Maximum = value;
        }

        public int CurrentStates => bot.CalculatedStatesCount;

        bool playerMoves, whitePlayer;

        public bool PlayerMoves => playerMoves;

        bool flipBoard = false;
        public bool FlipBoard
        {
            get => flipBoard;
            set
            {
                if (value == flipBoard)
                    return;
                flipBoard = value;
                board.Parent.Invoke(new Action(() => board.FlipBoard = !board.FlipBoard));
            }
        }

        void UpdateBoard(AtoBoardState prevState, AtoCoords from, AtoMoveTo to)
        {
            board.Parent.Invoke(new Action(() =>
            {
                board.AllowPainting = false;
                board.FlipBoard = !playerMoves != flipBoard;
                board.InvertColor = playerMoves != whitePlayer;
                var hl = board.Highlighting;
                hl.Clear();
                if (from.IsOnBoard)
                {
                    board.BoardState = prevState.ForcePerformMove(from, to).Flip();
                    hl[from.Flip()] = true;
                    hl[to.Coords.Flip()] = true;
                }
                else
                    board.BoardState = prevState;
                board.AllowPainting = true;
                board.Enabled = playerMoves;
            }));
        }

        public Game(ChessBoard board, bool whitePlayer, AtoBoardState initialState)
        {
            this.board = board;
            playerMoves = this.whitePlayer = whitePlayer;
            bot = new Bot(initialState);
            UpdateBoard(initialState, new AtoCoords(-1, -1), new AtoMoveTo());
            board.MovePerformed += Board_MovePerformed;
            gameProc = Task.Run(GameProc);
        }

        ChessMoveEventArgs lastMove;

        private void Board_MovePerformed(object sender, ChessMoveEventArgs e)
        {
            lastMove = e;
            Resume();
        }

        void BotMove()
        {
            lock (bot)
            {
                bot.ShouldStopAfterMinimum = true;
                bot.Start();
            }
            bot.Wait();
            if (Disposed)
                return;
            lock (bot)
            {
                var move = bot.SuggestMoves(1)[0];
                playerMoves = true;
                UpdateBoard(bot.BoardState, move.Key, move.Value);
                bot.Advance(move.Key, move.Value);
                if (bot.GameState != GameState.Ongoing)
                    GameEnded?.Invoke(this, bot.GameState == GameState.Stalemate ? GameEnd.Stalemate :
                        whitePlayer ? GameEnd.Black : GameEnd.White);
            }
        }

        void PlayerMove()
        {
            lock (bot)
            {
                bot.ShouldStopAfterMinimum = false;
                bot.Start();
            }
            procWait.Wait();
            if (Disposed)
                return;
            playerMoves = false;
            lock (bot)
            {
                UpdateBoard(bot.BoardState, lastMove.From, lastMove.To);
                bot.Terminate();
                bot.Advance(lastMove.From, lastMove.To);
                if (bot.GameState != GameState.Ongoing)
                    GameEnded?.Invoke(this, bot.GameState == GameState.Stalemate ? GameEnd.Stalemate :
                        whitePlayer ? GameEnd.White : GameEnd.Black);
            }
        }

        public bool Disposed { get; private set; } = false;

        Task gameProc;
        SemaphoreSlim procWait = new SemaphoreSlim(0);

        void Resume() => procWait.Release();

        void GameProc()
        {
            if (!playerMoves)
                BotMove();
            while (!Disposed && bot.GameState == GameState.Ongoing)
            {
                PlayerMove();
                if (Disposed || bot.GameState != GameState.Ongoing)
                    break;
                BotMove();
            }
        }

        public int Eval => bot.Eval * ((bot.MovesInGame & 1) * 2 - 1);

        public int Lookahead => bot.Lookahead;

        public event EventHandler<GameEnd> GameEnded;

        public void Dispose()
        {
            if (Disposed)
                return;
            Disposed = true;
            board.MovePerformed -= Board_MovePerformed;
            board.Enabled = false;
            lock (bot)
            {
                bot.Terminate();
                bot.Dispose();
            }
            Resume();
            gameProc.Wait();
            gameProc.Dispose();
        }
    }

    public enum GameEnd
    {
        Stalemate, White, Black
    }

    class Bot : IDisposable
    {
        public int Maximum { get; set; } = 1000000;
        public int Minimum { get; set; } = 400000;

        public int CalculatedStatesCount => tree.CalculatedStatesCount;


        DecisionTree tree;

        public int MovesInGame => tree.BoardStatesPlayed;

        public AtoBoardState BoardState
        {
            get
            {
                lock (sync)
                    return tree.CurrentState.BoardState;
            }
        }

        public Bot(AtoBoardState initial)
        {
            tree = new DecisionTree(initial)
            {
                AutoUpdateEval = false,
            };
        }

        public bool Processing { get; private set; } = false;

        bool terminate = false;
        public bool ShouldStopAfterMinimum { get; set; } = false;
        void Calculate()
        {
            const int delta = 64;
            Processing = true;
            int states = CalculatedStatesCount;
            while (!terminate && (states < Minimum || !ShouldStopAfterMinimum) && states < Maximum)
            {
                int expected = states + delta;
                lock (sync)
                {
                    tree.SearchCap = expected;
                    evalupdated = false;
                }
                if ((states = CalculatedStatesCount) < expected)
                    break;
            }
            lock (sync)
                UpdateEval();
            Processing = false;
        }

        Task calculation;
        object sync = new object();

        public void Wait()
        {
            calculation?.Wait();
        }

        public void Terminate()
        {
            terminate = true;
            Wait();
        }

        public void Start()
        {
            if (Processing)
                return;
            calculation?.Dispose();
            lock (sync)
            {
                terminate = false;
                calculation = new Task(Calculate);
                calculation.Start();
            }
        }

        public void Advance(AtoCoords from, AtoMoveTo to)
        {
            bool isProcessing = Processing;
            Terminate();
            tree.SearchCap = 0;
            if (!tree.Advance(from, to))
                throw new ArgumentException();
            if (isProcessing)
                Start();
        }

        public List<KeyValuePair<AtoCoords, AtoMoveTo>> SuggestMoves(int maxcount)
        {
            var result = new List<KeyValuePair<AtoCoords, AtoMoveTo>>();
            lock (sync)
                tree.CurrentState.GetBestMoves(maxcount, result);
            return result;
        }

        public GameState GameState
        {
            get
            {
                lock (sync)
                    return tree.CurrentState.IsGameOver;
            }
        }

        bool evalupdated = false;

        void UpdateEval()
        {
            if (evalupdated)
                return;
            evalupdated = true;
            tree.UpdateEval();
        }

        public int Eval
        {
            get
            {
                lock (sync)
                {
                    UpdateEval();
                    return tree.CurrentState.Eval;
                }
            }
        }

        public int Lookahead
        {
            get
            {
                lock (sync)
                    return tree.Lookahead;
            }
        }

        public void Dispose()
        {
            Terminate();
            calculation?.Dispose();
            tree.Dispose();
        }
    }

    class Settings : IDisposable
    {
        RegistryKey reg;

        public Settings()
        {
            reg = Registry.CurrentUser.CreateSubKey($"Software\\{Application.CompanyName}\\{Application.ProductName}", true);
            pieceSetFilename = (string)reg.GetValue(nameof(PieceSetFilename)) ?? string.Empty;
            light = LoadColor(nameof(Light), Color.White);
            dark = LoadColor(nameof(Dark), Color.LightBlue);
            highdark = LoadColor(nameof(HighDark), Color.Orange);
            highlight = LoadColor(nameof(HighLight), Color.Yellow);
            selcell = LoadColor(nameof(Selection), Color.Red);
            legalmoves = LoadColor(nameof(LegalMovesColor), Color.Black);
        }

        string pieceSetFilename;
        public string PieceSetFilename
        {
            get => pieceSetFilename;
            set
            {
                if (value == null)
                    value = string.Empty;
                if (value == pieceSetFilename)
                    return;
                pieceSetFilename = value;
                reg.SetValue(nameof(PieceSetFilename), value);
            }
        }

        Color LoadColor(string name, Color defaultvalue)
        {
            object val = reg.GetValue(name);
            if (val == null)
                return defaultvalue;
            unchecked
            {
                return Color.FromArgb((int)val | (int)0xFF000000);
            }
        }

        void SaveColor(string name, Color value)
        {
            reg.SetValue(name, (int)((uint)value.ToArgb() & 0xFFFFFFU | 0xFF000000));
        }

        Color dark;
        public Color Dark
        {
            get => dark;
            set
            {
                if (dark == value)
                    return;
                dark = value;
                SaveColor(nameof(Dark), value);
            }
        }

        Color light;
        public Color Light
        {
            get => light;
            set
            {
                if (value == light)
                    return;
                light = value;
                SaveColor(nameof(Light), value);
            }
        }

        Color highlight;
        public Color HighLight
        {
            get => highlight;
            set
            {
                if (value == highlight)
                    return;
                highlight = value;
                SaveColor(nameof(HighLight), value);
            }
        }

        Color highdark;
        public Color HighDark
        {
            get => highdark;
            set
            {
                if (value == highdark)
                    return;
                highdark = value;
                SaveColor(nameof(HighDark), value);
            }
        }

        Color selcell;
        public Color Selection
        {
            get => selcell;
            set
            {
                if (value == selcell)
                    return;
                selcell = value;
                SaveColor(nameof(Selection), value);
            }
        }

        Color legalmoves;
        public Color LegalMovesColor
        {
            get => legalmoves;
            set
            {
                if (legalmoves == value)
                    return;
                legalmoves = value;
                SaveColor(nameof(LegalMovesColor), value);
            }
        }

        public void Dispose()
        {
            reg.Dispose();
        }
    }

    public class HSVSliders : GroupBox
    {
        public TrackBar HueSlider { get; }
        public TrackBar SaturationSlider { get; }
        public TrackBar BrightnessSlider { get; }

        Label lHue, lSat, lBr;

        public HSVSliders()
        {
            SuspendLayout();
            HueSlider = new TrackBar()
            {
                Parent = this,
                Maximum = 1529,
                Value = 0,
                SmallChange = 64,
            };
            SaturationSlider = new TrackBar()
            {
                Parent = this,
                Maximum = 255,
                Value = 0,
                SmallChange = 10,
            };
            BrightnessSlider = new TrackBar()
            {
                Parent = this,
                Maximum = 255,
                Value = 255,
                SmallChange = 10,
            };
            lHue = new Label()
            {
                Parent = this,
                Text = "H:",
                AutoSize = true,
            };
            lSat = new Label()
            {
                Parent = this,
                Text = "S:",
                AutoSize = true,
            };
            lBr = new Label()
            {
                Parent = this,
                Text = "B:",
                AutoSize = true,
            };
            HueSlider.ValueChanged += Slider_ValueChanged;
            SaturationSlider.ValueChanged += Slider_ValueChanged;
            BrightnessSlider.ValueChanged += Slider_ValueChanged;
            ResumeLayout();
        }

        private void Slider_ValueChanged(object sender, EventArgs e)
        {
            UpdateRGB();
        }

        int Place(TrackBar slider, Label label, int top)
        {
            int left = 8 + label.Width + 3;
            slider.SetBounds(left, top, Width - 8 - left, 0);
            label.Location = new Point(8, (slider.Height - label.Height) / 2 + top);
            return slider.Bottom;
        }

        protected override void OnLayout(LayoutEventArgs levent)
        {
            base.OnLayout(levent);
            Place(BrightnessSlider, lBr, Place(SaturationSlider, lSat, Place(HueSlider, lHue, 30) + 3) + 3);
        }

        bool updatesallowed = true;

        int r = 255, g = 255, b = 255;
        public Color Value
        {
            get => Color.FromArgb(r, g, b);
            set
            {
                r = value.R;
                g = value.G;
                b = value.B;
                updatesallowed = false;
                int max = Math.Max(r, Math.Max(g, b));
                int min = Math.Min(r, Math.Min(g, b));
                BrightnessSlider.Value = max;
                SaturationSlider.Value = max != 0 ? (max - min) * 255 / max : 0;
                int br = r - min;
                int bg = g - min;
                int bb = b - min;
                max -= min;
                if (max > 0)
                {
                    br = br * 255 / max;
                    bg = bg * 255 / max;
                    bb = bb * 255 / max;
                    int shift = 0;
                    while (bb != 0)
                    {
                        shift++;
                        int buf = br;
                        br = bg;
                        bg = bb;
                        bb = buf;
                    }
                    HueSlider.Value = 255 - br + bg + shift * 510;
                }
                else
                    HueSlider.Value = 0;
                updatesallowed = true;
                ValueChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        static int ApplySB(int c, int sat, int br) => (255 - ((255 - c) * sat / 255)) * br / 255;

        void UpdateRGB()
        {
            if (!updatesallowed)
                return;
            int pr = r, pg = g, pb = b;
            int h = HueSlider.Value, s = SaturationSlider.Value, v = BrightnessSlider.Value;
            int shift = h / 510;
            h %= 510;
            g = Math.Min(255, h);
            h -= g;
            r = 255 - h;
            b = 0;
            for (; shift > 0; shift--)
            {
                int buf = r;
                r = b;
                b = g;
                g = buf;
            }
            r = ApplySB(r, s, v); g = ApplySB(g, s, v); b = ApplySB(b, s, v);
            if (pr != r || pg != g || pb != b)
                ValueChanged?.Invoke(this, EventArgs.Empty);
        }

        protected override void Dispose(bool disposing)
        {
            if (!disposing)
            {
                HueSlider.Dispose();
                SaturationSlider.Dispose();
                BrightnessSlider.Dispose();
                lHue.Dispose();
                lSat.Dispose();
                lBr.Dispose();
            }
            base.Dispose(disposing);
        }

        public event EventHandler ValueChanged;
    }
}
