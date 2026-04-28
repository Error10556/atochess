#pragma once

#ifdef ATOCHESSENGINE_EXPORTS
#define CHESSAPI(returntype) extern "C" returntype __declspec(dllexport) __stdcall
#else
#define CHESSAPI(returntype) extern "C" returntype __declspec(dllimport) __stdcall
#endif

namespace ato_engine
{

	enum class Piece : unsigned char
	{
		BlackPawn, BlackRook, BlackMovedRook, BlackKnight, BlackBishop, BlackQueen, BlackKing, BlackMovedKing,
		WhitePawn, WhiteRook, WhiteMovedRook, WhiteKnight, WhiteBishop, WhiteQueen, WhiteKing, WhiteMovedKing,
	};

	struct coords
	{
		short x, y;
	};

	struct BoardState
	{
		unsigned int cells[8];  // 16 pieces <=> 4 bits/cell; 4 * 8 cells = 32 bits/row
		unsigned long long empty_map;  // 0 - empty, 1 - occupied
		signed char enpassantx;  // from 1 to 8; 0 is none
	};

	struct move_to_info
	{
		coords to;
		Piece promote_pawn_to;
	};

	typedef void* decision_tree;
	typedef void* decision_tree_node;

	enum class gamestate
	{
		ongoing, stalemate, checkmate
	};

	CHESSAPI(BoardState) new_game();
	CHESSAPI(bool) is_cell_empty(BoardState state, coords pt);
	CHESSAPI(Piece) get_piece(BoardState state, coords pt);
	CHESSAPI(void) set_cell(BoardState* state, coords pt, bool occupied, Piece piece);
	CHESSAPI(int) greedy_estimate(BoardState state);
	CHESSAPI(BoardState) flip_board(BoardState state);
	CHESSAPI(bool) is_move_legal(BoardState state, coords from, move_to_info to);
	CHESSAPI(int) get_all_moves_of(BoardState state, coords pt, move_to_info* result);
	CHESSAPI(int) get_all_white_moves(BoardState state, coords* from, move_to_info* to);
	CHESSAPI(bool) is_white_king_checked(BoardState state);
	CHESSAPI(BoardState) force_perform_move(BoardState state, coords from, move_to_info to);
	CHESSAPI(BoardState) force_perform_move_check_taken(BoardState state, coords from, move_to_info to, bool* taken);

	CHESSAPI(decision_tree) create_decision_tree(BoardState initial, int searchcap);
	CHESSAPI(int) get_search_cap(decision_tree);
	CHESSAPI(void) change_search_cap(decision_tree, int newcap);
	CHESSAPI(bool) advance_decision_tree(decision_tree, coords movefrom, move_to_info moveto);
	CHESSAPI(decision_tree_node) get_move_from_index(decision_tree, int index);
	CHESSAPI(int) get_game_state_count(decision_tree);
	CHESSAPI(int) get_calculated_states_count(decision_tree tree);
	CHESSAPI(int) get_lookahead(decision_tree);
	CHESSAPI(bool) auto_update_eval(decision_tree);
	CHESSAPI(void) update_eval(decision_tree);
	CHESSAPI(void) set_auto_update_eval(decision_tree, bool);
	CHESSAPI(decision_tree_node) get_current_state(decision_tree);
	CHESSAPI(BoardState) get_board(decision_tree_node);
	CHESSAPI(int) get_move_count(decision_tree_node);
	CHESSAPI(int) get_sorted_best_moves(decision_tree_node, int maxcount, coords* from, move_to_info* to);
	CHESSAPI(int) get_eval(decision_tree_node);
	CHESSAPI(decision_tree_node) get_next_game_state(decision_tree_node node);
	CHESSAPI(gamestate) get_game_state(decision_tree_node node);
	CHESSAPI(void) destroy_decision_tree(decision_tree);

}