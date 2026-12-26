import sys
import unittest
from pathlib import Path

# Let this file find ai.py and board.py, which are one folder up.
sys.path.insert(0, str(Path(__file__).parent.parent))

from ai import best_move, random_move
from board import Board


class TestAI(unittest.TestCase):
    def setUp(self):
        self.board = Board()

    def test_random_move_picks_an_empty_square(self):
        self.board.cells = list("XOXXO OXO")
        self.assertEqual(random_move(self.board), 5)

    def test_takes_a_win(self):
        self.board.cells = list("OO XX   X")
        self.assertEqual(best_move(self.board, "O"), 2)

    def test_blocks_a_loss(self):
        self.board.cells = list("XX  O    ")
        self.assertEqual(best_move(self.board, "O"), 2)

    def test_leaves_the_board_as_it_was(self):
        self.board.make_move(0, "X")
        best_move(self.board, "O")
        self.assertEqual(self.board.cells, list("X        "))

    def test_never_loses(self):
        """Try every game a person could play against it."""
        answers = {}  # remembers the computer's replies, to save time

        def play():
            for position in self.board.available_moves():
                self.board.cells[position] = "X"
                self.assertNotEqual(self.board.winner(), "X")
                if not self.board.is_draw():
                    key = "".join(self.board.cells)
                    if key not in answers:
                        answers[key] = best_move(self.board, "O")
                    reply = answers[key]
                    self.board.cells[reply] = "O"
                    if not self.board.winner():
                        play()
                    self.board.cells[reply] = " "
                self.board.cells[position] = " "

        play()


if __name__ == "__main__":
    unittest.main()
