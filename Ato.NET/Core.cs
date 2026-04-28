using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Drawing;

namespace ChessCore
{
    static class Ato
    {
        public const string DllName = "AtoChessEngine.dll";
    }

    public struct Piece
    {
        public enum PieceType : byte
        {
            BlackPawn, BlackRook, BlackMovedRook, BlackKnight, BlackBishop, BlackQueen, BlackKing, BlackMovedKing,
            WhitePawn, WhiteRook, WhiteMovedRook, WhiteKnight, WhiteBishop, WhiteQueen, WhiteKing, WhiteMovedKing,
        }

        public bool IsWhite => ((byte)Value & 8) != 0;

        public PieceType Value;
        public Piece(PieceType pt) => Value = pt;

        public Piece OppositeColor => new Piece((PieceType)((int)Value ^ 8));

        public static Piece BlackPawn { get; } = new Piece(PieceType.BlackPawn);
        public static Piece BlackRook { get; } = new Piece(PieceType.BlackRook);
        public static Piece BlackMovedRook { get; } = new Piece(PieceType.BlackMovedRook);
        public static Piece BlackKnight { get; } = new Piece(PieceType.BlackKnight);
        public static Piece BlackBishop { get; } = new Piece(PieceType.BlackBishop);
        public static Piece BlackQueen { get; } = new Piece(PieceType.BlackQueen);
        public static Piece BlackKing { get; } = new Piece(PieceType.BlackKing);
        public static Piece BlackMovedKing { get; } = new Piece(PieceType.BlackMovedKing);
        public static Piece WhitePawn { get; } = new Piece(PieceType.WhitePawn);
        public static Piece WhiteRook { get; } = new Piece(PieceType.WhiteRook);
        public static Piece WhiteMovedRook { get; } = new Piece(PieceType.WhiteMovedRook);
        public static Piece WhiteKnight { get; } = new Piece(PieceType.WhiteKnight);
        public static Piece WhiteBishop { get; } = new Piece(PieceType.WhiteBishop);
        public static Piece WhiteQueen { get; } = new Piece(PieceType.WhiteQueen);
        public static Piece WhiteKing { get; } = new Piece(PieceType.WhiteKing);
        public static Piece WhiteMovedKing { get; } = new Piece(PieceType.WhiteMovedKing);

        public static bool operator ==(Piece a, Piece b) => a.Value == b.Value;
        public static bool operator !=(Piece a, Piece b) => a.Value != b.Value;
        public override bool Equals(object obj) => obj is Piece ? ((Piece)obj) == this : false;
        public override int GetHashCode()
        {
            return Value.GetHashCode();
        }
        public override string ToString() => Value.ToString();
    }

    [StructLayout(LayoutKind.Sequential, Pack = 2, Size = 4)]
    public struct AtoCoords
    {
        public short x, y;

        public AtoCoords(int x, int y)
        {
            this.x = (short)x; this.y = (short)y;
        }

        public static bool operator ==(AtoCoords a, AtoCoords b) => a.x == b.x && a.y == b.y;

        public static bool operator !=(AtoCoords a, AtoCoords b) => !(a == b);

        public override bool Equals(object obj)
        {
            if (obj is AtoCoords)
                return this == (AtoCoords)obj;
            return false;
        }

        public override int GetHashCode() => ((int)x << 16) + y;

        public bool IsOnBoard => x >= 0 && x < 8 && y >= 0 && y < 8;

        public override string ToString()
        {
            return $"{(char)('A' + x)}{(char)('8' - y)}";
        }

        public AtoCoords Flip()
        {
            return new AtoCoords(7 - x, 7 - y);
        }
    }

    [StructLayout(LayoutKind.Sequential, Pack = 8, Size = 48)]
    public struct AtoBoardState
    {
        long a, b, c, d, e;
        byte enp;

        public static bool operator ==(AtoBoardState a, AtoBoardState b)
        {
            return a.a == b.a && a.b == b.b && a.c == b.c && a.d == b.d && a.e == b.e && a.enp == b.enp;
        }

        public static bool operator !=(AtoBoardState a, AtoBoardState b)
        {
            return !(a == b);
        }

        public override bool Equals(object obj)
        {
            if (obj is AtoBoardState)
                return this == (AtoBoardState)obj;
            return false;
        }

        public override int GetHashCode()
        {
            long hsum = a ^ b ^ c ^ d ^ e ^ enp;
            return (int)hsum ^ (int)(hsum >> 32);
        }

        [DllImport(Ato.DllName)]
        private static extern AtoBoardState new_game();
        [DllImport(Ato.DllName)]
        [return: MarshalAs(UnmanagedType.I1)]
        private static extern bool is_cell_empty(AtoBoardState state, AtoCoords coords);
        [DllImport(Ato.DllName)]
        [return: MarshalAs(UnmanagedType.U1)]
        private static extern Piece.PieceType get_piece(AtoBoardState state, AtoCoords coords);
        [DllImport(Ato.DllName)]
        private static extern void set_cell(ref AtoBoardState state, AtoCoords coords, bool occupied,
            [MarshalAs(UnmanagedType.U1)] Piece.PieceType piece);
        [DllImport(Ato.DllName)]
        private static extern AtoBoardState flip_board(AtoBoardState state);
        [DllImport(Ato.DllName)]
        private static extern int greedy_estimate(AtoBoardState state);
        [DllImport(Ato.DllName)]
        [return: MarshalAs(UnmanagedType.I1)]
        private static extern bool is_move_legal(AtoBoardState state, AtoCoords from, AtoMoveTo to);
        [DllImport(Ato.DllName)]
        private static extern int get_all_moves_of(AtoBoardState state, AtoCoords pt, ref AtoMoveTo result);
        [DllImport(Ato.DllName)]
        private static extern int get_all_white_moves(AtoBoardState state, ref AtoCoords from, ref AtoMoveTo to);
        [DllImport(Ato.DllName)]
        [return: MarshalAs(UnmanagedType.I1)]
        private static extern bool is_white_king_checked(AtoBoardState state);
        [DllImport(Ato.DllName)]
        private static extern AtoBoardState force_perform_move(AtoBoardState state, AtoCoords from, AtoMoveTo to);
        [DllImport(Ato.DllName)]
        private static extern AtoBoardState force_perform_move_check_taken(AtoBoardState state, AtoCoords from, AtoMoveTo to, ref bool taken);

        static AtoBoardState()
        {
            NewGame = new_game();
        }

        public bool IsCellEmpty(AtoCoords coords)
        {
            return is_cell_empty(this, coords);
        }

        public Piece GetPiece(AtoCoords coords)
        {
            return new Piece(get_piece(this, coords));
        }

        public void SetEmpty(AtoCoords coords)
        {
            set_cell(ref this, coords, false, Piece.PieceType.BlackPawn);
        }

        public void SetPiece(AtoCoords coords, Piece piece)
        {
            set_cell(ref this, coords, true, piece.Value);
        }

        public AtoBoardState Flip()
        {
            return flip_board(this);
        }

        public int GreedyEstimate()
        {
            return greedy_estimate(this);
        }

        public bool IsMoveLegal(AtoCoords from, AtoMoveTo to) => is_move_legal(this, from, to);

        public unsafe int GetAllMovesOf(AtoCoords coords, ICollection<AtoMoveTo> dest)
        {
            AtoMoveTo* res = stackalloc AtoMoveTo[64];
            int count = get_all_moves_of(this, coords, ref res[0]);
            for (int i = 0; i < count; i++)
                dest.Add(res[i]);
            return count;
        }

        const int stackmaxmoves = 64 * 63 + 24;
        public unsafe int GetAllWhiteMoves<TCollection>(ICollection<KeyValuePair<AtoCoords, TCollection>> dest)
            where TCollection : class, ICollection<AtoMoveTo>, new()
        {
            AtoCoords* from = stackalloc AtoCoords[stackmaxmoves];
            AtoMoveTo* to = stackalloc AtoMoveTo[stackmaxmoves];
            int count = get_all_white_moves(this, ref from[0], ref to[0]);
            AtoCoords prevfrom = new AtoCoords(-1, -1);
            TCollection curdest = null;
            for (int i = 0; i < count; i++)
            {
                if (from[i] != prevfrom)
                {
                    curdest = new TCollection();
                    dest.Add(new KeyValuePair<AtoCoords, TCollection>(from[i], curdest));
                }
                curdest.Add(to[i]);
            }
            return count;
        }

        public unsafe int GetAllWhiteMoves(ICollection<AtoCoords> destfrom, ICollection<AtoMoveTo> destto)
        {
            AtoCoords* from = stackalloc AtoCoords[stackmaxmoves];
            AtoMoveTo* to = stackalloc AtoMoveTo[stackmaxmoves];
            int count = get_all_white_moves(this, ref from[0], ref to[0]);
            for (int i = 0; i < count; i++)
            {
                destfrom.Add(from[i]);
                destto.Add(to[i]);
            }
            return count;
        }

        public bool IsWhiteKingChecked => is_white_king_checked(this);

        public AtoBoardState ForcePerformMove(AtoCoords from, AtoMoveTo to) => force_perform_move(this, from, to);

        public AtoBoardState ForcePertormMove(AtoCoords from, AtoMoveTo to, ref bool taken) =>
            force_perform_move_check_taken(this, from, to, ref taken);

        public static AtoBoardState Empty { get; }
        public static AtoBoardState NewGame { get; }
    }

    public struct AtoMoveTo
    {
        public AtoCoords Coords;
        [MarshalAs(UnmanagedType.U1)]
        public Piece.PieceType Promotion;
    }

    public enum GameState
    {
        Ongoing, Stalemate, Checkmate
    }

    public class DecisionTree : IDisposable
    {
        private IntPtr ID;

        [DllImport(Ato.DllName)]
        private static extern IntPtr create_decision_tree(AtoBoardState initial, int searchCap);
        [DllImport(Ato.DllName)]
        private static extern int get_search_cap(IntPtr tree);
        [DllImport(Ato.DllName)]
        private static extern void change_search_cap(IntPtr tree, int newcap);
        [DllImport(Ato.DllName)]
        private static extern bool advance_decision_tree(IntPtr tree, AtoCoords movefrom, AtoMoveTo moveto);
        [DllImport(Ato.DllName)]
        private static extern IntPtr get_move_from_index(IntPtr tree, int index);
        [DllImport(Ato.DllName)]
        private static extern int get_game_state_count(IntPtr tree);
        [DllImport(Ato.DllName)]
        private static extern int get_calculated_states_count(IntPtr tree);
        [DllImport(Ato.DllName)]
        private static extern int get_lookahead(IntPtr tree);
        [DllImport(Ato.DllName)]
        [return: MarshalAs(UnmanagedType.I1)]
        private static extern bool auto_update_eval(IntPtr tree);
        [DllImport(Ato.DllName)]
        private static extern void set_auto_update_eval(IntPtr tree, [MarshalAs(UnmanagedType.I1)]bool value);
        [DllImport(Ato.DllName)]
        private static extern void update_eval(IntPtr tree);
        [DllImport(Ato.DllName)]
        private static extern IntPtr get_current_state(IntPtr tree);
        [DllImport(Ato.DllName)]
        private static extern void destroy_decision_tree(IntPtr tree);

        public class Node
        {
            private IntPtr ID;

            [DllImport(Ato.DllName)]
            private static extern AtoBoardState get_board(IntPtr node);
            [DllImport(Ato.DllName)]
            private static extern int get_sorted_best_moves(IntPtr node, int maxcount, ref AtoCoords from, ref AtoMoveTo to);
            [DllImport(Ato.DllName)]
            private static extern int get_eval(IntPtr node);
            [DllImport(Ato.DllName)]
            private static extern IntPtr get_next_game_state(IntPtr node);
            [DllImport(Ato.DllName)]
            private static extern GameState get_game_state(IntPtr node);
            [DllImport(Ato.DllName)]
            private static extern int get_move_count(IntPtr node);

            public DecisionTree Owner { get; }

            internal Node(IntPtr iD, DecisionTree owner)
            {
                ID = iD;
                Owner = owner;
            }

            public AtoBoardState BoardState => get_board(ID);

            public int Eval => get_eval(ID);

            public bool HasNextNode => get_next_game_state(ID) != IntPtr.Zero;

            public IntPtr NextNode => get_next_game_state(ID);

            public GameState IsGameOver => get_game_state(ID);

            public int MoveCount => get_move_count(ID);

            public unsafe int GetBestMoves(int maxcount, ICollection<KeyValuePair<AtoCoords, AtoMoveTo>> dest)
            {
                if (maxcount == 0)
                    return 0;
                AtoCoords* atoCoordsBuf = stackalloc AtoCoords[maxcount];
                AtoMoveTo* atoMoveToBuf = stackalloc AtoMoveTo[maxcount];
                int count = get_sorted_best_moves(ID, maxcount, ref atoCoordsBuf[0], ref atoMoveToBuf[0]);
                for (int i = 0; i < count; i++)
                    dest.Add(new KeyValuePair<AtoCoords, AtoMoveTo>(atoCoordsBuf[i], atoMoveToBuf[i]));
                return count;
            }
        }

        public DecisionTree(AtoBoardState initial, int searchCap = 0)
        {
            ID = create_decision_tree(initial, searchCap);
        }

        public int SearchCap
        {
            get => get_search_cap(ID);
            set => change_search_cap(ID, value);
        }

        public bool AutoUpdateEval
        {
            get => auto_update_eval(ID);
            set => set_auto_update_eval(ID, value);
        }

        public void UpdateEval() => update_eval(ID);

        public int BoardStatesPlayed => get_game_state_count(ID);

        public Node this[int index]
        {
            get
            {
                if (index < 0 || index >= BoardStatesPlayed)
                    throw new ArgumentOutOfRangeException(nameof(index));
                return new Node(get_move_from_index(ID, index), this);
            }
        }

        public Node CurrentState => new Node(get_current_state(ID), this);

        public int CalculatedStatesCount => get_calculated_states_count(ID);

        public bool Advance(AtoCoords moveFrom, AtoMoveTo moveTo) => advance_decision_tree(ID, moveFrom, moveTo);

        public int Lookahead => get_lookahead(ID);

        public bool Disposed { get; private set; } = false;

        public void Dispose()
        {
            if (Disposed)
                return;
            Disposed = true;
            destroy_decision_tree(ID);
        }

        ~DecisionTree()
        {
            if (!Disposed)
                Dispose();
        }
    }
}