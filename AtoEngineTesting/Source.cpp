#include <iostream>
#include <string>
#include <Windows.h>
#include "api.h"
#include <vector>
using namespace std;
using namespace ato_engine;

char pieces[] = { 'p', 'r', 'R', 'N', 'B', 'Q', 'k', 'K' };

bool playblack;

coords flip_coords(coords a)
{
	return { (short)(7 - a.x), (short)(7 - a.y) };
}

unsigned long long flipmap(unsigned long long m)
{
	unsigned long long res = 0;
	for (int i = 64; i; --i)
	{
		res = (res << 1) + (m & 1);
		m >>= 1;
	}
	return res;
}

void print_board(BoardState state, unsigned long long highlight = 0)
{
	coords c{};
	string xaxis = (playblack ? "  h g f e d c b a\n" : "  a b c d e f g h\n");
	cout << xaxis;
	HANDLE hout = GetStdHandle(STD_OUTPUT_HANDLE);
	for (; c.y < 8; c.y++)
	{
		c.x = 0;
		char digit = playblack ? c.y + '1' : '8' - c.y;
		cout << digit << ' ';
		for (; c.x < 8; c.x++)
		{
			int color = (highlight & 1) << 4;
			if (is_cell_empty(state, c))
			{
				color += 7;
				SetConsoleTextAttribute(hout, color);
				cout << '.';
			}
			else
			{
				Piece p = get_piece(state, c);
				if (playblack)
					p = (Piece)((int)p ^ 8);
				if (p < Piece::WhitePawn)
					color += 4;
				else
					color += 7;
				SetConsoleTextAttribute(hout, color);
				cout << pieces[(int)p & 7];
			}
			SetConsoleTextAttribute(hout, 7);
			cout << ' ';
			highlight >>= 1;
		}
		cout << digit << '\n';
	}
	cout << xaxis;
}

istream& operator >>(istream& s, coords& c)
{
	string str; s >> str;
	c.x = str[0] - 'a';
	c.y = '8' - str[1];
	if (playblack)
		c = flip_coords(c);
	return s;
}

ostream& operator <<(ostream& s, coords c)
{
	if (playblack)
		c = flip_coords(c);
	s << (char)('a' + c.x) << (char)('8' - c.y);
	return s;
}

const int scap = 4000;

decision_tree dt;

bool check_game_state()
{
	gamestate curgamestate = get_game_state(get_current_state(dt));
	if (curgamestate == gamestate::checkmate)
	{
		cout << "Checkmate!\n";
		return false;
	}
	if (curgamestate == gamestate::stalemate)
	{
		cout << "Stalemate.\n";
		return false;
	}
	return true;
}

bool compmove()
{
	if (!check_game_state())
		return false;
	cout << "evaluating...\n";
	coords movefrom; move_to_info moveto;
	change_search_cap(dt, scap);
	get_sorted_best_moves(get_current_state(dt), 1, &movefrom, &moveto);
	change_search_cap(dt, 0);
	advance_decision_tree(dt, movefrom, moveto);
	decision_tree_node curstate = get_current_state(dt);
	BoardState g = get_board(curstate);
	print_board(g, (1ULL << ((7 - movefrom.y) * 8 + 7 - movefrom.x)) |
		(1ULL << ((7 - moveto.to.y) * 8 + 7 - moveto.to.x)));
	return check_game_state();
}

void play()
{
	{
		string flipprompt;
		cout << "Play as black? (Y/N)";
		cin >> flipprompt;
		playblack = toupper(flipprompt[0]) == 'Y';
	}
	BoardState init = new_game();

	dt = create_decision_tree(init, 0);
	print_board(playblack ? flip_board(init) : init);
	bool game = true;
	if (playblack)
		game = compmove();
	while (game)
	{
		string cmd; cin >> cmd;
		for (char& ch : cmd)
			ch = tolower(ch);
		if (cmd == "move")
		{
			coords from; move_to_info to;
			cin >> from >> to.to;
			BoardState g = get_board(get_current_state(dt));
			if (!is_cell_empty(g, from) && get_piece(g, from) == Piece::WhitePawn && to.to.y == 0)
			{
				cout << "promotion (R, N, B, Q): ";
				string prom; cin >> prom;
				switch (toupper(prom[0]))
				{
				case 'R':
					to.promote_pawn_to = Piece::WhiteMovedRook;
					break;
				case 'N':
					to.promote_pawn_to = Piece::WhiteKnight;
					break;
				case 'B':
					to.promote_pawn_to = Piece::WhiteBishop;
					break;
				default:
					to.promote_pawn_to = Piece::WhiteQueen;
					break;
				}
			}
			if (!advance_decision_tree(dt, from, to))
			{
				cout << "Invalid move.\n";
				continue;
			}
			print_board(flip_board(get_board(get_current_state(dt))));
			game = check_game_state();
			if (game)
				game = compmove();
		}
		if (cmd == "legal")
		{
			coords c; cin >> c;
			move_to_info moves[64];
			BoardState g = get_board(get_current_state(dt));
			int count = get_all_moves_of(g, c, moves);
			unsigned long long highlight = 0;
			for (int i = 0; i < count; i++)
				highlight |= 1ULL << ((moves[i].to.y << 3) + moves[i].to.x);
			print_board(g, highlight);
			continue;
		}
		if (cmd == "helpme")
		{
			int count; cin >> count;
			vector<coords> from(count); vector<move_to_info> to(count);
			cout << "please wait...\n";
			decision_tree_node curstate = get_current_state(dt);
			change_search_cap(dt, scap);
			count = get_sorted_best_moves(curstate, count, from.data(), to.data());
			change_search_cap(dt, 0);
			cout << "eval: " << get_eval(curstate) << '\n';
			for (int i = 0; i < count; i++)
			{
				cout << i + 1 << ") " << from[i] << " -> " << to[i].to;
				if (to[i].promote_pawn_to != (Piece)0)
					cout << " (promote to " << pieces[(int)to[i].promote_pawn_to & 7] << ')';
				cout << endl;
			}
		}
	}
	string buf; getline(cin, buf); getline(cin, buf);
}

bool operator !=(const coords& a, const coords& b)
{
	return a.x != b.x || a.y != b.y;
}

int main()
{
	BoardState state{};
	const coords kingc = { 4, 7 };
	set_cell(&state, kingc, true, Piece::WhiteKing);
	set_cell(&state, { 7, 7 }, true, Piece::WhiteRook);
	set_cell(&state, { 4, 2 }, true, Piece::BlackMovedRook);
	vector<coords> from(1000);
	vector<move_to_info> to(1000);
	int count = get_all_white_moves(state, from.data(), to.data());
	from.resize(count); to.resize(count);
	unsigned long long hl = 0;
	for (int i = 0; i < count; i++)
	{
		if (kingc != from[i])
			continue;
		hl |= 1ULL << (to[i].to.x + (to[i].to.y * 8));
	}
	print_board(state, hl);
}