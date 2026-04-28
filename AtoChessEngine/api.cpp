#include "pch.h"
#include "api.h"
#include <map>
#include <set>
#include <vector>
#include <algorithm>
#include <time.h>
using namespace std;

namespace ato_engine
{
	bool operator ==(const coords& a, const coords& b)
	{
		return a.x == b.x && a.y == b.y;
	}

	bool operator==(const BoardState& a, const BoardState& b)
	{
		return a.cells == b.cells && a.empty_map == b.empty_map && a.enpassantx == b.enpassantx;
	}

	BoardState __stdcall new_game()
	{
		BoardState result;
		result.cells[0] = 0x13465431;
		result.cells[6] = 0x88888888;
		result.cells[7] = 0x9BCEDCB9;
		memset(result.cells + 1, 0, 5 * sizeof(int));
		result.empty_map = 0xFFFF00000000FFFF;
		return result;
	}

	bool __stdcall validate_coords(const coords c)
	{
		return c.x >= 0 && c.x < 8 && c.y >= 0 && c.y < 8;
	}

	inline int cellindex(coords pt)
	{
		return (pt.y << 3) + pt.x;
	}

	inline unsigned long long mapbit(coords c)
	{
		return 1ULL << cellindex(c);
	}

	inline bool _is_cell_empty(const BoardState& state, coords pt)
	{
		if (!validate_coords(pt))
			return true;
		return !(state.empty_map & mapbit(pt));
	}

	bool __stdcall is_cell_empty(BoardState state, coords pt)
	{
		return _is_cell_empty(state, pt);
	}

	inline coords flip_coords(coords c)
	{
		return { (short)(7 - c.x), (short)(7 - c.y) };
	}

	inline Piece _get_piece(const BoardState& state, coords pt)
	{
		if (!validate_coords(pt))
			return (Piece)0;
		return (Piece)((state.cells[pt.y] >> (pt.x << 2)) & 0xF);
	}

	Piece __stdcall get_piece(BoardState state, coords pt)
	{
		return _get_piece(state, pt);
	}

	void __stdcall set_cell(BoardState* state, coords pt, bool occupied, Piece piece)
	{
		if (!validate_coords(pt))
			return;
		if (!occupied)
			piece = (Piece)0;
		unsigned int& row = state->cells[pt.y];
		row &= ~((unsigned int)0xF << (pt.x << 2));
		row |= (unsigned int)piece << (pt.x << 2);
		int cindex = cellindex(pt);
		state->empty_map &= ~(1ULL << cindex);
		state->empty_map |= (unsigned long long)occupied << cindex;
	}

	const int piece_values[] = { -100, -500, -500, -300, -300, -900, -200000, -200000,
		100, 500, 500, 300, 300, 900, 200000, 200000, };

	int _greedy_estimate(const BoardState& state)
	{
		int res = 0;
		coords c;
		for (c.y = 0; c.y < 8; c.y++)
		{
			unsigned int row = state.cells[c.y];
			for (c.x = 0; c.x < 8; c.x++)
			{
				bool occ = (state.empty_map >> cellindex(c)) & 1;
				if (!occ)
					continue;
				int piece = (row >> (c.x << 2)) & 0xF;
				res += piece_values[piece];
				if (piece & 0x8)
					res += 5 * (7 - c.y);
				else
					res -= 5 * c.y;
			}
		}
		return res;
	}

	int __stdcall greedy_estimate(BoardState state)
	{
		return _greedy_estimate(state);
	}

	BoardState __stdcall flip_board(BoardState state)
	{
		BoardState res;
		res.empty_map = 0;
		for (int i = 0; i < 64; i++)
		{
			res.empty_map = (res.empty_map << 1) + (state.empty_map & 1);
			state.empty_map >>= 1;
		}
		for (int i = 0; i < 8; i++)
		{
			unsigned int& dest = res.cells[i], src = state.cells[7 - i];
			dest = 0;
			for (int j = 0; j < 8; j++)
			{
				dest = (dest << 4) + ((res.empty_map & (1ULL << ((i << 3) + 7 - j))) ? ((src & 0xF) ^ 8) : 0);
				src >>= 4;
			}
		}
		res.enpassantx = state.enpassantx ? 9 - state.enpassantx : 0;
		return res;
	}

	bool _is_white_king_checked(const BoardState& state);

	const int pawn_promotion_bitset = (1 << (int)Piece::WhiteMovedRook) |
		(1 << (int)Piece::WhiteKnight) | (1 << (int)Piece::WhiteBishop) | (1 << (int)Piece::WhiteQueen);

	void normalize_promotion(Piece& promote_to)
	{
		if (promote_to == Piece::WhiteRook)
			promote_to = Piece::WhiteMovedRook;
		else if (!((1 << (int)promote_to) & pawn_promotion_bitset))
			promote_to = Piece::WhiteQueen;
	}

	BoardState perform_move(const BoardState& curstate, coords from, move_to_info to_info, bool& taken)
	{
		taken = is_cell_empty(curstate, to_info.to);
		BoardState moved = curstate;
		moved.enpassantx = 0;
		coords& to = to_info.to;
	start_over:
		Piece p = _get_piece(curstate, from);
		if (p == Piece::WhiteKing)
			p = Piece::WhiteMovedKing;
		else if (p == Piece::WhiteRook)
			p = Piece::WhiteMovedRook;
		else if (p == Piece::WhitePawn)
		{
			if (to_info.to.y == 0)
			{
				p = to_info.promote_pawn_to;
				normalize_promotion(p);
			}
			else if (to_info.to.y + 2 == from.y)
				moved.enpassantx = from.x + 1;
			else if (abs(from.x - to_info.to.x) == 1 && to_info.to == coords{ (short)(curstate.enpassantx - 1), 2 })
			{
				set_cell(&moved, { (short)(curstate.enpassantx - 1), 3 }, false, (Piece)0);
				taken = true;
			}
		}
		set_cell(&moved, from, false, (Piece)0);
		set_cell(&moved, to, true, p);
		if (p == Piece::WhiteMovedKing && abs(from.x - to.x) == 2 && from.y == to.y)  // castling
		{
			int d = (to.x - from.x) / 2;
			from.x += d * 3;
			to.x = from.x - 2 * d;
			if (_is_cell_empty(moved, from))
				from.x += d;
			if (_get_piece(moved, from) == Piece::WhiteRook)
				goto start_over;
		}
		return moved;
	}
	BoardState perform_move(const BoardState& curstate, coords from, coords to)
	{
		bool dum;
		return perform_move(curstate, from, { to, (Piece)0 }, dum);
	}
	BoardState perform_move(const BoardState& curstate, coords from, coords to, bool& taken)
	{
		return perform_move(curstate, from, { to, (Piece)0 }, taken);
	}
	BoardState perform_move(const BoardState& curstate, coords from, move_to_info to)
	{
		bool dum;
		return perform_move(curstate, from, to, dum);
	}

	enum class piececolor
	{
		black, white, empty
	};

	inline piececolor get_piececolor(const BoardState& state, coords pt)
	{
		if (_is_cell_empty(state, pt))
			return piececolor::empty;
		return (piececolor)((unsigned char)_get_piece(state, pt) >> 3);
	}

	class piecepattern
	{
	public:
		static piecepattern* patterns[];
		virtual bool nochecks_is_move_legal(const BoardState& state, coords from, coords to);
		virtual bool nochecks_is_move_legal(const BoardState& state, coords from, move_to_info to);
		virtual vector<move_to_info> nochecks_get_all_moves(const BoardState& state, coords from) = 0;
		virtual vector<coords> nochecks_get_all_attacks(const BoardState& state, coords from)
		{
			vector<move_to_info> moves = nochecks_get_all_moves(state, from);
			vector<coords> res(moves.size());
			for (int i = moves.size() - 1; i >= 0; i--)
				res[i] = moves[i].to;
			return res;
		}
		bool is_move_legal(const BoardState& state, coords from, move_to_info to)
		{
			if (!nochecks_is_move_legal(state, from, to))
				return false;
			return !_is_white_king_checked(perform_move(state, from, to));
		}
	private:
#define TEMPLATE_filter_dicsovery(type) void filter_king_discovering_moves(const BoardState& state,\
vector<type>& allto, coords from)\
{\
	int i = 0;\
	for (int j = 0; j < allto.size(); ++j)\
	{\
		type to = allto[j];\
		if (!_is_white_king_checked(perform_move(state, from, to)))\
			allto[i++] = to;\
	}\
	allto.resize(i);\
}
		TEMPLATE_filter_dicsovery(coords)
			TEMPLATE_filter_dicsovery(move_to_info)
#undef TEMPLATE_filter_discovery
	public:
		vector<move_to_info> get_all_moves(const BoardState& state, coords from)
		{
			vector<move_to_info> result = nochecks_get_all_moves(state, from);
			filter_king_discovering_moves(state, result, from);
			return result;
		}
		vector<coords> get_all_attacks(const BoardState& state, coords from)
		{
			vector<coords> result = nochecks_get_all_attacks(state, from);
			filter_king_discovering_moves(state, result, from);
			return result;
		}
	};

	bool piecepattern::nochecks_is_move_legal(const BoardState& state, coords from, move_to_info to)
	{
		return nochecks_is_move_legal(state, from, to.to);
	}
	bool piecepattern::nochecks_is_move_legal(const BoardState& state, coords from, coords to)
	{
		move_to_info param = { to, Piece::WhiteQueen };
		return nochecks_is_move_legal(state, from, param);
	}

	bool _is_white_king_checked(const BoardState& state)
	{
		BoardState flipped = flip_board(state);
		vector<coords> kings;
		coords c; c.y = 0;
		for (; c.y < 8; c.y++)
		{
			c.x = 0;
			for (; c.x < 8; c.x++)
			{
				if (_is_cell_empty(flipped, c))
					continue;
				Piece p = _get_piece(flipped, c);
				if (p == Piece::BlackKing || p == Piece::BlackMovedKing)
					kings.push_back(c);
			}
		}
		c.y = 0;
		for (; c.y < 8; c.y++)
		{
			c.x = 0;
			for (; c.x < 8; c.x++)
			{
				if (_is_cell_empty(flipped, c))
					continue;
				Piece piece = _get_piece(flipped, c);
				if (!((unsigned char)piece & 8))
					continue;
				piecepattern* pattern = piecepattern::patterns[(unsigned char)piece - 8];
				for (coords to : kings)
					if (pattern->nochecks_is_move_legal(flipped, c, to))
						return true;
			}
		}
		return false;
	}

	class pawnpattern : public piecepattern
	{
	public:
		bool nochecks_is_move_legal(const BoardState& state, coords from, move_to_info toinfo) override
		{
			coords to = toinfo.to;
			if (to.x == from.x)
			{
				if (to.y == 0 && !((1 << (int)toinfo.promote_pawn_to) & pawn_promotion_bitset))
					return false;
				if (to.y == from.y - 1)
					return _is_cell_empty(state, to);
				if (to.y == from.y - 2 && from.y == 6)
				{
					coords mid = { to.x, to.y + 1 };
					return _is_cell_empty(state, to) && _is_cell_empty(state, mid);
				}
				return false;
			}
			if (abs(to.x - from.x) == 1)
				return to.y == from.y - 1 && (get_piececolor(state, to) == piececolor::black ||
					to == coords{ (short)(state.enpassantx - 1), 2 });
			return false;
		}
		vector<move_to_info> nochecks_get_all_moves(const BoardState& state, coords from) override
		{
			vector<move_to_info> result;
			if (!from.y)
				return result;
			coords nextcell = { from.x, from.y - 1 };
			bool stepempty = _is_cell_empty(state, nextcell);
			if (stepempty)
				result.push_back({ nextcell, (Piece)0 });
			bool ny2 = nextcell.y == 2;
			if (from.y == 6 && stepempty)
			{
				nextcell.y--;
				if (_is_cell_empty(state, nextcell))
					result.push_back({ nextcell, (Piece)0 });
				nextcell.y++;
			}
			if (from.x)
			{
				nextcell.x--;
				if (get_piececolor(state, nextcell) == piececolor::black || (ny2 && nextcell.x + 1 == state.enpassantx))
					result.push_back({ nextcell, (Piece)0 });
				nextcell.x++;
			}
			if (from.x < 7)
			{
				nextcell.x++;
				if (get_piececolor(state, nextcell) == piececolor::black || (ny2 && nextcell.x + 1 == state.enpassantx))
					result.push_back({ nextcell, (Piece)0 });
			}
			for (int i = result.size() - 1; i >= 0; i--)
			{
				move_to_info cur = result[i];
				if (cur.to.y == 0)
				{
					result[i].promote_pawn_to = Piece::WhiteMovedRook;
					cur.promote_pawn_to = Piece::WhiteKnight;
					result.push_back(cur);
					cur.promote_pawn_to = Piece::WhiteBishop;
					result.push_back(cur);
					cur.promote_pawn_to = Piece::WhiteQueen;
					result.push_back(cur);
				}
			}
			return result;
		}
		vector<coords> nochecks_get_all_attacks(const BoardState& state, coords from) override
		{
			vector<coords> result;
			if (!from.y)
				return result;
			from.y--;
			from.x--;
			if (from.x >= 0)
				result.push_back(from);
			from.x += 2;
			if (from.x < 8)
				result.push_back(from);
			return result;
		}
	};

	class rookpattern : public piecepattern
	{
	public:
		bool nochecks_is_move_legal(const BoardState& state, coords from, coords to) override
		{
			if ((to.x != from.x && to.y != from.y) || (!_is_cell_empty(state, to) && ((unsigned char)_get_piece(state, to) & 8)))
				return false;
			coords d = { to.x - from.x, to.y - from.y };
			int iters;
			{
				short& dim = (d.x ? d.x : d.y);
				dim /= (iters = abs(dim));
			}
			for (--iters; iters; --iters)
			{
				from.x += d.x; from.y += d.y;
				if (!_is_cell_empty(state, from))
					return false;
			}
			return true;
		}
		vector<move_to_info> nochecks_get_all_moves(const BoardState& state, coords from) override
		{
			vector<move_to_info> result;
			move_to_info curinfo = { from, (Piece)0 };
			coords& cur = curinfo.to; cur.x++;
			for (; cur.x < 8 && _is_cell_empty(state, cur); cur.x++)
				result.push_back(curinfo);
			if (cur.x < 8 && !((unsigned char)_get_piece(state, cur) & 8))
				result.push_back(curinfo);
			cur = from; cur.x--;
			for (; cur.x >= 0 && _is_cell_empty(state, cur); cur.x--)
				result.push_back(curinfo);
			if (cur.x >= 0 && !((unsigned char)_get_piece(state, cur) & 8))
				result.push_back(curinfo);
			cur = from; cur.y--;
			for (; cur.y >= 0 && _is_cell_empty(state, cur); cur.y--)
				result.push_back(curinfo);
			if (cur.y >= 0 && !((unsigned char)_get_piece(state, cur) & 8))
				result.push_back(curinfo);
			cur = from; cur.y++;
			for (; cur.y < 8 && _is_cell_empty(state, cur); cur.y++)
				result.push_back(curinfo);
			if (cur.y < 8 && !((unsigned char)_get_piece(state, cur) & 8))
				result.push_back(curinfo);
			return result;
		}
	};

	class knightpattern : public piecepattern
	{
	public:
		bool nochecks_is_move_legal(const BoardState& state, coords from, coords to) override
		{
			coords d = { abs(to.x - from.x), abs(to.y - from.y) };
			if (d.x < d.y)
				swap(d.x, d.y);
			return d.x == 2 && d.y == 1;
		}
		vector<move_to_info> nochecks_get_all_moves(const BoardState& state, coords from) override
		{
			vector<move_to_info> result;
			for (int a = -1; a <= 1; a += 2)
				for (int b = -1; b <= 1; b += 2)
				{
					move_to_info cur = { { from.x + 2 * a, from.y + 1 * b }, (Piece)0 };
					for (int i = 2; i; i--)
					{
						if (validate_coords(cur.to) && get_piececolor(state, cur.to) != piececolor::white)
							result.push_back(cur);
						cur.to.x += -2 * a + 1 * b;
						cur.to.y += -b + 2 * a;
					}
				}
			return result;
		}
	};

	class bishoppattern : public piecepattern
	{
	public:
		bool nochecks_is_move_legal(const BoardState& state, coords from, coords to) override
		{
			coords d = { to.x - from.x, to.y - from.y };
			if (abs(d.x) != abs(d.y) || get_piececolor(state, to) == piececolor::white)
				return false;
			int iters = abs(d.x);
			d.x /= iters; d.y /= iters;
			for (iters--; iters; iters--)
			{
				from.x += d.x; from.y += d.y;
				if (!_is_cell_empty(state, from))
					return false;
			}
			return true;
		}
		vector<move_to_info> nochecks_get_all_moves(const BoardState& state, coords from) override
		{
			vector<move_to_info> result;
			for (short dx = -1; dx <= 1; dx += 2)
				for (short dy = -1; dy <= 1; dy += 2)
				{
					coords cur = from;
					cur.x += dx; cur.y += dy;
					for (; validate_coords(cur); cur.x += dx, cur.y += dy)
					{
						piececolor c = get_piececolor(state, cur);
						if (c != piececolor::white)
							result.push_back({ cur, (Piece)0 });
						if (c != piececolor::empty)
							break;
					}
				}
			return result;
		}
	};

	class queenpattern : public piecepattern
	{
	public:
		bool nochecks_is_move_legal(const BoardState& state, coords from, coords to) override
		{
			return patterns[(int)Piece::BlackBishop]->nochecks_is_move_legal(state, from, to) ||
				patterns[(int)Piece::BlackRook]->nochecks_is_move_legal(state, from, to);
		}
		vector<move_to_info> nochecks_get_all_moves(const BoardState& state, coords from) override
		{
			vector<move_to_info> result = patterns[(int)Piece::BlackBishop]->nochecks_get_all_moves(state, from);
			vector<move_to_info> rookm = patterns[(int)Piece::BlackRook]->nochecks_get_all_moves(state, from);
			result.reserve(result.size() + rookm.size());
			result.insert(result.cend(), rookm.data(), rookm.data() + rookm.size());
			return result;
		}
	};

	class movedkingpattern : public piecepattern
	{
	public:
		bool nochecks_is_move_legal(const BoardState& state, coords from, coords to) override
		{
			return abs(to.x - from.x) <= 1 && abs(to.y - from.y) <= 1;
		}
		vector<move_to_info> nochecks_get_all_moves(const BoardState& state, coords from) override
		{
			vector<move_to_info> result;
			from.x--; from.y--;
			for (int i = 3; i; i--, from.y++)
			{
				for (int j = 3; j; j--, from.x++)
				{
					if ((j != 2 || i != 2) && validate_coords(from) && get_piececolor(state, from) != piececolor::white)
						result.push_back({ from, (Piece)0 });
				}
				from.x -= 3;
			}
			return result;
		}
	};

	unsigned long long nochecks_get_all_attacks_map(const BoardState& state)
	{
		unsigned long long res = 0;
		coords from; from.x = 0;
		for (; from.x < 8; from.x++)
		{
			from.y = 0;
			for (; from.y < 8; from.y++)
			{
				if (get_piececolor(state, from) != piececolor::white)
					continue;
				for (coords atk : piecepattern::patterns[(int)_get_piece(state, from) - 8]->nochecks_get_all_attacks(state, from))
					res |= mapbit(atk);
			}
		}
		return res;
	}

	class kingpattern : public piecepattern
	{
	public:
		bool nochecks_is_move_legal(const BoardState& state, coords from, coords to) override
		{
			if (patterns[(int)Piece::BlackMovedKing]->nochecks_is_move_legal(state, from, to))
				return true;
			if (from.y != to.y || abs(from.x - to.x) != 2)
				return false;
			short dir = (to.x - from.x) / 2;
			coords rookc = { from.x + dir, from.y };
			for (int i = 2; i; --i)
			{
				if (!_is_cell_empty(state, rookc))
					return false;
				rookc.x += dir;
			}
			if (_is_cell_empty(state, rookc))
				rookc.x += dir;
			if (!validate_coords(rookc) || _is_cell_empty(state, rookc) || _get_piece(state, rookc) != Piece::WhiteRook)
				return false;
			unsigned long long blackattacks = nochecks_get_all_attacks_map(flip_board(state));
			return (!(blackattacks & mapbit(flip_coords(from))) &&
				!(blackattacks & mapbit(flip_coords({ (short)(from.x + dir), from.y }))) &&
				!(blackattacks & mapbit(flip_coords(to))));
		}
		vector<move_to_info> nochecks_get_all_moves(const BoardState& state, coords from) override
		{
			vector<move_to_info> res = patterns[(int)Piece::BlackMovedKing]->nochecks_get_all_moves(state, from);
			vector<move_to_info> castling; castling.reserve(2);
			coords c = from;
			c.x++;
			for (; c.x < 8 && _is_cell_empty(state, c); c.x++);
			if (c.x < 8 && _get_piece(state, c) == Piece::WhiteRook && (c.x - from.x == 3 || c.x - from.x == 4))
				castling.push_back({ { (short)(from.x + 2), from.y }, (Piece)0 });
			c.x = from.x - 1;
			for (; c.x >= 0 && _is_cell_empty(state, c); c.x--);
			if (c.x >= 0 && _get_piece(state, c) == Piece::WhiteRook && (from.x - c.x == 3 || from.x - c.x == 4))
				castling.push_back({ { (short)(from.x - 2), from.y }, (Piece)0 });
			if (castling.size())
			{
				unsigned long long blackattacks = 0, buf = nochecks_get_all_attacks_map(flip_board(state));
				for (int i = 64; i; --i)
				{
					blackattacks = (blackattacks << 1) | (buf & 1);
					buf >>= 1;
				}
				for (int i = castling.size() - 1; i >= 0; --i)
				{
					move_to_info& cur = castling[i];
					short dir = (cur.to.x - from.x) / 2;
					c = from;
					bool ok = true;
					for (int j = 2; j; j--)
					{
						if (mapbit(c) & blackattacks)
						{
							ok = false;
							break;
						}
						c.x += dir;
					}
					if (!ok)
						castling.erase(castling.cbegin() + i);
				}
				res.insert(res.cend(), castling.cbegin(), castling.cend());
			}
			return res;
		}
		vector<coords> nochecks_get_all_attacks(const BoardState& state, coords from) override
		{
			return patterns[(int)Piece::BlackMovedKing]->nochecks_get_all_attacks(state, from);
		}
	};

	piecepattern* piecepattern::patterns[] = { new pawnpattern(), new rookpattern(), new rookpattern(), new knightpattern(),
		new bishoppattern(), new queenpattern(), new kingpattern(), new movedkingpattern() };

	bool __stdcall is_move_legal(BoardState state, coords from, move_to_info to)
	{
		if (!validate_coords(from) || !validate_coords(to.to) || get_piececolor(state, from) != piececolor::white)
			return false;
		return piecepattern::patterns[(int)_get_piece(state, from) - 8]->is_move_legal(state, from, to);
	}

	int __stdcall get_all_moves_of(BoardState state, coords pt, move_to_info* result)
	{
		if (get_piececolor(state, pt) != piececolor::white)
			return 0;
		vector<move_to_info> resv = piecepattern::patterns[(int)_get_piece(state, pt) - 8]->get_all_moves(state, pt);
		for (int i = resv.size() - 1; i >= 0; --i)
			result[i] = resv[i];
		return resv.size();
	}

	int _get_all_white_moves(const BoardState& state, vector<pair<coords, vector<move_to_info>>>& dest)
	{
		int res = 0;
		coords cfrom; cfrom.y = 0;
		for (; cfrom.y < 8; cfrom.y++)
		{
			cfrom.x = 0;
			for (; cfrom.x < 8; cfrom.x++)
			{
				if (get_piececolor(state, cfrom) != piececolor::white)
					continue;
				dest.emplace_back();
				pair<coords, vector<move_to_info>>& back = dest.back();
				back.first = cfrom;
				for (move_to_info cto : piecepattern::patterns[(int)_get_piece(state, cfrom) - 8]->get_all_moves(state, cfrom))
				{
					back.second.push_back(cto);
					res++;
				}
				if (back.second.empty())
					dest.pop_back();
			}
		}
		return res;
	}

	int __stdcall get_all_white_moves(BoardState state, coords* from, move_to_info* to)
	{
		vector<pair<coords, vector<move_to_info>>> res;
		_get_all_white_moves(state, res);
		int i = 0;
		for (auto& p : res)
		{
			coords cfrom = p.first;
			for (move_to_info& cto : p.second)
			{
				from[i] = cfrom;
				to[i] = cto;
				i++;
			}
		}
		return i;
	}

	bool __stdcall is_white_king_checked(BoardState state)
	{
		return _is_white_king_checked(state);
	}

	BoardState __stdcall force_perform_move(BoardState state, coords from, move_to_info to)
	{
		return perform_move(state, from, to);
	}

	BoardState __stdcall force_perform_move_check_taken(BoardState state, coords from, move_to_info to, bool* taken)
	{
		return perform_move(state, from, to, *taken);
	}

	bool operator<(const BoardState& a, const BoardState& b)
	{
		if (a.empty_map < b.empty_map)
			return true;
		if (a.empty_map > b.empty_map)
			return false;
		if (a.enpassantx < b.enpassantx)
			return true;
		if (a.enpassantx > b.enpassantx)
			return false;
		for (int i = 0; i < 8; i++)
		{
			if (a.cells[i] < b.cells[i])
				return true;
			if (a.cells[i] > b.cells[i])
				return false;
		}
		return false;
	}

	template <class T>
	class setqueue
	{
	private:
		struct node
		{
			int prev, next;
			T value;
			node()
			{
			}
			node(int prev, int next, T value) : prev(prev), next(next), value(value) {};
		};
		map<T, int> indices;
		vector<node> nodes;
		void remove_by_index(int index)
		{
			node& cur = nodes[index];
			indices.erase(cur.value);
			nodes[cur.prev].next = cur.next;
			nodes[cur.next].prev = cur.prev;
			if (index != nodes.size() - 1)
			{
				cur = nodes.back();
				nodes[cur.prev].next = index;
				nodes[cur.next].prev = index;
				indices[cur.value] = index;
			}
			nodes.pop_back();
		}
	public:
		setqueue()
		{
			nodes.resize(2);
			nodes[0].next = 1;
			nodes[1].prev = 0;
		}
		void push(T value)
		{
			indices[value] = nodes.size();
			int last = nodes[1].prev;
			nodes.emplace_back(last, 1, value);
			nodes[last].next = nodes[1].prev = nodes.size() - 1;
		}
		size_t size() const
		{
			return nodes.size();
		}
		T front() const
		{
			return nodes[nodes[0].next].value;
		}
		T pop()
		{
			node cur = nodes[nodes[0].next];
			remove_by_index(nodes[0].next);
			return cur.value;
		}
		T back() const
		{
			return nodes[nodes[1].prev].value;
		}
		void erase(T value)
		{
			if (indices.count(value))
				remove_by_index(indices[value]);
		}
		bool contains(T value) const
		{
			return indices.count(value);
		}
	};

	class DecisionTree
	{
	private:
		struct GameState
		{
		private:
			BoardState state;
			int greedy_eval = 0;
		public:
			const BoardState& get_state() const
			{
				return state;
			}
			void set_state(const BoardState& state)
			{
				this->state = state;
				greedy_eval = _greedy_estimate(state);
			}
			int greedy_estimate() const
			{
				return greedy_eval;
			}
			int moveindex = 0;
			bool operator<(const GameState& other) const
			{
				if (moveindex > other.moveindex)
					return true;
				if (moveindex < other.moveindex)
					return false;
				if (greedy_eval < other.greedy_eval)
					return true;
				if (greedy_eval > other.greedy_eval)
					return false;
				return state < other.state;
			}
			GameState advance(coords from, move_to_info to) const
			{
				GameState result;
				result.set_state(flip_board(perform_move(state, from, to)));
				result.moveindex = moveindex + 1;
				return result;
			}
		};
		class Node;
		void register_node(Node* node);
	public:
		struct NodePtr;
	private:
		set<NodePtr> uncalculated;
		map<GameState, pair<Node*, int>> nodelookup;
		int statecap;
		inline void decrease_refs(const GameState& state)
		{
			auto& p = nodelookup[state];
			p.second--;
			if (!p.second)
			{
				Node* node = p.first;
				nodelookup.erase(state);
				uncalculated.erase(NodePtr(*node));
				delete node;
			}
		}
		inline void increase_refs(const GameState& state)
		{
			nodelookup[state].second++;
		}
	public:
		void update_eval();
		class Node;
		struct NodePtr
		{
			Node* const ptr;
			NodePtr(Node& node) : ptr(&node) {}
			int value() const;
			bool operator<(const NodePtr& other) const;
		};
		class Node
		{
		public:
			int eval() const;
		private:
			int randint = rand();
			GameState state;
			DecisionTree* owner;
			gamestate is_finished;
			Node* frozenmove = nullptr;
			int movecount;
			int _eval;
			bool operator<(const Node& other) const
			{
				if (eval() < other.eval())
					return true;
				if (eval() > other.eval())
					return false;
				return randint < other.randint;
			}
			struct moveinfo
			{
			private:
				Node* owner;
				vector<int> movesprefsums;
				vector<pair<coords, vector<move_to_info>>> moves;
				int n;
				vector<int> bestperm;
			public:
				vector<Node*> children;
				bool get_or_create_unlisted_child(coords from, move_to_info to, Node*& res)  // returns if created
				{
					GameState nstate = owner->state.advance(from, to);
					if (owner->owner->nodelookup.count(nstate))
					{
						res = owner->owner->nodelookup[nstate].first;
						return false;
					}
					res = new Node(owner->owner, nstate);
					return true;
				}
				inline int get_movecount() const
				{
					return owner->movecount;
				}
				moveinfo(Node* owner) : owner(owner)
				{
					owner->movecount = _get_all_white_moves(owner->state.get_state(), moves);
					children.reserve(owner->movecount);
					n = moves.size();
					movesprefsums.resize(n + 1);
					for (int i = 1; i <= n; i++)
						movesprefsums[i] = movesprefsums[i - 1] + moves[i - 1].second.size();
					if (owner->movecount)
					{
						owner->owner->uncalculated.insert(NodePtr(*owner));
						owner->is_finished = gamestate::ongoing;
						owner->_eval = _greedy_estimate(owner->state.get_state());
					}
					else
					{
						if (_is_white_king_checked(owner->state.get_state()))
						{
							owner->is_finished = gamestate::checkmate;
							owner->_eval = -100 * piece_values[(int)Piece::WhiteKing];
						}
						else
						{
							owner->is_finished = gamestate::stalemate;
							owner->_eval = 0;
						}
					}
				}
				void find_move_indices(int index, int& fromi, int& toi) const
				{
					int l = 0, r = n;
					while (r - l > 1)
					{
						int avg = (l + r) >> 1;
						if (movesprefsums[avg] <= index)
							l = avg;
						else
							r = avg;
					}
					fromi = l;
					toi = index - movesprefsums[l];
				}
				pair<coords, move_to_info> find_move(int index) const
				{
					int fi, ti; find_move_indices(index, fi, ti);
					const pair<coords, vector<move_to_info>>& fromgroup = moves[fi];
					return { fromgroup.first, fromgroup.second[ti] };
				}
				int find_child_index(coords from, move_to_info to) const
				{
					int res = 0;
					for (auto& p : moves)
					{
						if (!(p.first == from))
						{
							res += p.second.size();
							continue;
						}
						bool isprom = _get_piece(owner->state.get_state(), from) == Piece::WhitePawn && to.to.y == 0;
						if (isprom)
							normalize_promotion(to.promote_pawn_to);
						res--;
						for (const move_to_info& _to : p.second)
						{
							res++;
							if (!(_to.to == to.to))
								continue;
							if (isprom && (to.promote_pawn_to != _to.promote_pawn_to))
								continue;
							return res;
						}
						return -1;
					}
					return -1;
				}
				void update_eval()
				{
					if (children.empty())
						return;
					int& _eval = owner->_eval;
					Node** local_ch = children.data();
					sort(bestperm.data(), bestperm.data() + owner->movecount,
						[local_ch](int a, int b) { return *local_ch[a] < *local_ch[b]; });
					_eval = -children[bestperm[0]]->eval();
					if (_eval)
						_eval -= abs(_eval) / _eval;
				}
				void calc_children()
				{
					if (children.size() == owner->movecount)
						return;
					int fromi, toi; find_move_indices(children.size(), fromi, toi);
					for (int i = owner->movecount; i; --i)
					{
						pair<coords, vector<move_to_info>>& p = moves[fromi];
						Node* newch;
						if (!get_or_create_unlisted_child(p.first, p.second[toi], newch))
							owner->owner->increase_refs(newch->state);
						children.push_back(newch);
						toi++;
						if (toi == p.second.size())
						{
							fromi++;
							toi = 0;
						}
					}
					bestperm.resize(owner->movecount);
					for (int i = 0; i < owner->movecount; i++)
						bestperm[i] = i;
					update_eval();
				}
				int eval() const
				{
					return owner->_eval;
				}
				int get_best_moves(int maxcount, vector<pair<coords, move_to_info>>& res) 
				{
					maxcount = min(maxcount, owner->movecount);
					res.resize(maxcount);
					if (bestperm.empty() && maxcount)
						calc_children();
					for (int i = 0; i < maxcount; i++)
						res[i] = find_move(bestperm[i]);
					return maxcount;
				}
			};
			moveinfo* _moveinfo;
		public:
			Node(DecisionTree* owner, const GameState& state) : state(state), owner(owner)
			{
				is_finished = gamestate::ongoing;
				owner->register_node(this);
				_moveinfo = new moveinfo(this);
			}
			const BoardState& board() const
			{
				return state.get_state();
			}
			Node* get_frozen() const
			{
				return frozenmove;
			}
			size_t get_movecount() const
			{
				return movecount;
			}
			void calc_children()
			{
				if (_moveinfo != nullptr)
					_moveinfo->calc_children();
			}
			void update_eval()
			{
				if (_moveinfo != nullptr)
					_moveinfo->update_eval();
			}
			bool freeze_move(coords from, move_to_info to)
			{
				if (_moveinfo == nullptr)
					return false;
				int index = _moveinfo->find_child_index(from, to);
				if (index == -1)
					return false;
				_moveinfo->get_or_create_unlisted_child(from, to, frozenmove);
				for (Node* ch : _moveinfo->children)
					if (ch != frozenmove)
						owner->decrease_refs(ch->state);
				delete _moveinfo; _moveinfo = 0;
				return true;
			}
			int get_best_moves(int maxcount, vector<pair<coords, move_to_info>>& res) const
			{
				if (_moveinfo == nullptr)
				{
					res.clear();
					return 0;
				}
				return _moveinfo->get_best_moves(maxcount, res);
			}
			const GameState& get_state() const
			{
				return state;
			}
			gamestate get_game_over() const
			{
				return is_finished;
			}
			~Node()
			{
				if (_moveinfo != nullptr)
				{
					for (Node* node : _moveinfo->children)
						owner->decrease_refs(node->state);
					delete _moveinfo;
				}
				else
					owner->decrease_refs(frozenmove->state);
			}
		};
		bool auto_update_eval = true;
	private:
		Node* root;
		vector<Node*> game;
		void calculate()
		{
			if (nodelookup.size() >= statecap || uncalculated.empty())
				return;
			do
			{
				auto ptriter = uncalculated.begin();
				NodePtr ptr = *ptriter;
				uncalculated.erase(ptriter);
				ptr.ptr->calc_children();
			} while (nodelookup.size() < statecap && uncalculated.size());
			if (auto_update_eval)
				update_eval();
		}
	public:
		DecisionTree(BoardState init, int searchcap)
		{
			statecap = searchcap;
			GameState state;
			state.set_state(init);
			root = new Node(this, state);
			game.push_back(root);
			calculate();
		}
		int get_childcap() const
		{
			return statecap;
		}
		int lookahead() const
		{
			if (nodelookup.empty())
				return 0;
			return nodelookup.begin()->first.moveindex - current_state()->get_state().moveindex;
		}
		void change_childcap(int newcap)
		{
			statecap = newcap;
			calculate();
		}
		Node* current_state() const
		{
			return game.back();
		}
		bool advance(coords from, move_to_info to)
		{
			Node* cur = current_state();
			if (!cur->freeze_move(from, to))
				return false;
			game.push_back(cur->get_frozen());
			calculate();
			return true;
		}
		Node* get_board_at_move(int index)
		{
			return game[index];
		}
		int game_state_count() const
		{
			return game.size();
		}
		int calculated_state_count() const
		{
			return nodelookup.size();
		}
		~DecisionTree()
		{
			decrease_refs(root->get_state());
		}
	};

	int DecisionTree::NodePtr::value() const
	{
		return -ptr->get_state().moveindex;
	}

	bool DecisionTree::NodePtr::operator<(const NodePtr& other) const
	{
		int thisval = value();
		int otherval = other.value();
		if (thisval > otherval)
			return true;
		if (thisval < otherval)
			return false;
		return ptr < other.ptr;
	}

	void DecisionTree::register_node(Node* node)
	{
		nodelookup[node->get_state()] = { node, 1 };
	}

	void DecisionTree::update_eval()
	{
		for (auto& p : nodelookup)
			p.second.first->update_eval();
	}

	int DecisionTree::Node::eval() const
	{
		return _eval;
	}

	decision_tree __stdcall create_decision_tree(BoardState initial, int searchcap)
	{
		return new DecisionTree(initial, searchcap);
	}

	int __stdcall get_search_cap(decision_tree tree)
	{
		return ((DecisionTree*)tree)->get_childcap();
	}

	void __stdcall change_search_cap(decision_tree tree, int newcap)
	{
		((DecisionTree*)tree)->change_childcap(newcap);
	}

	int __stdcall get_calculated_states_count(decision_tree tree)
	{
		return ((DecisionTree*)tree)->calculated_state_count();
	}

	bool __stdcall advance_decision_tree(decision_tree tree, coords movefrom, move_to_info moveto)
	{
		return ((DecisionTree*)tree)->advance(movefrom, moveto);
	}

	decision_tree_node __stdcall get_move_from_index(decision_tree tree, int index)
	{
		return ((DecisionTree*)tree)->get_board_at_move(index);
	}

	int __stdcall get_game_state_count(decision_tree tree)
	{
		return ((DecisionTree*)tree)->game_state_count();
	}

	int __stdcall get_lookahead(decision_tree tree)
	{
		return ((DecisionTree*)tree)->lookahead();
	}

	bool __stdcall auto_update_eval(decision_tree tree)
	{
		return ((DecisionTree*)tree)->auto_update_eval;
	}

	void __stdcall set_auto_update_eval(decision_tree tree, bool value)
	{
		((DecisionTree*)tree)->auto_update_eval = value;
	}

	void __stdcall update_eval(decision_tree tree)
	{
		((DecisionTree*)tree)->update_eval();
	}

	decision_tree_node __stdcall get_current_state(decision_tree tree)
	{
		return ((DecisionTree*)tree)->current_state();
	}

	BoardState __stdcall get_board(decision_tree_node node)
	{
		return ((DecisionTree::Node*)node)->board();
	}

	int __stdcall get_move_count(decision_tree_node node)
	{
		return ((DecisionTree::Node*)node)->get_movecount();
	}

	int __stdcall get_sorted_best_moves(decision_tree_node node, int maxcount, coords* from, move_to_info* to)
	{
		vector<pair<coords, move_to_info>> res;
		((DecisionTree::Node*)node)->get_best_moves(maxcount, res);
		for (int i = res.size() - 1; i >= 0; i--)
		{
			auto& cur = res[i];
			from[i] = cur.first;
			to[i] = cur.second;
		}
		return res.size();
	}

	int __stdcall get_eval(decision_tree_node node)
	{
		return ((DecisionTree::Node*)node)->eval();
	}

	decision_tree_node __stdcall get_next_game_state(decision_tree_node node)
	{
		return ((DecisionTree::Node*)node)->get_frozen();
	}

	gamestate __stdcall get_game_state(decision_tree_node node)
	{
		return ((DecisionTree::Node*)node)->get_game_over();
	}

	void __stdcall destroy_decision_tree(decision_tree tree)
	{
		delete (DecisionTree*)tree;
	}
}