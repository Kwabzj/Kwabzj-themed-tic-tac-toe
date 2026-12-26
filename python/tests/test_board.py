import sys
import unittest
from pathlib import Path

# Let this file find board.py, which is one folder up.
sys.path.insert(0, str(Path(__file__).parent.parent))

from board import Board, WINNING_LINES


class TestBoard(unittest.TestCase):
    def setUp(self):
        """Start every test with a new, empty board."""
        self.board = Board()

    def test_new_board_is_empty(self):
        self.assertEqual(len(self.board.available_moves()), 9)
        self.assertIsNone(self.board.winner())
        self.assertFalse(self.board.is_draw())

    def test_valid_move(self):
        self.assertTrue(self.board.make_move(4, "X"))
        self.assertEqual(self.board.cells[4], "X")

    def test_taken_square_is_refused(self):
        self.board.make_move(0, "X")
        self.assertFalse(self.board.make_move(0, "O"))
        self.assertEqual(self.board.cells[0], "X")

    def test_square_off_the_board_is_refused(self):
        self.assertFalse(self.board.make_move(9, "X"))
        self.assertFalse(self.board.make_move(-1, "X"))

    def test_every_winning_line(self):
        for player in ("X", "O"):
            for line in WINNING_LINES:
                self.board.reset()
                for position in line:
                    self.board.make_move(position, player)
                self.assertEqual(self.board.winner(), player)

    def test_no_moves_after_a_win(self):
        for position in (0, 1, 2):
            self.board.make_move(position, "X")
        self.assertFalse(self.board.make_move(5, "O"))

    def test_draw(self):
        self.board.cells = list("XOXXOOOXX")
        self.assertTrue(self.board.is_draw())

    def test_full_board_with_winner_is_not_a_draw(self):
        self.board.cells = list("XXXOOXOXO")
        self.assertFalse(self.board.is_draw())

    def test_reset(self):
        self.board.make_move(0, "X")
        self.board.reset()
        self.assertEqual(len(self.board.available_moves()), 9)


if __name__ == "__main__":
    unittest.main()