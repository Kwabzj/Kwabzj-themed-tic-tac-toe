WINNING_LINES = [
    (0, 1, 2), (3, 4, 5), (6, 7, 8),  # rows
    (0, 3, 6), (1, 4, 7), (2, 5, 8),  # columns
    (0, 4, 8), (2, 4, 6),             # diagonals
]


class Board:
    def __init__(self):
        self.reset()

    def reset(self):
        """Empty the board for a new game."""
        self.cells = [" "] * 9

    def available_moves(self):
        """List the positions that are still empty."""
        return [i for i in range(9) if self.cells[i] == " "]

    def make_move(self, position, player):
        """Place a mark. Return False if the move is not allowed."""
        if self.winner() or position not in self.available_moves():
            return False
        self.cells[position] = player
        return True

    def winner(self):
        """Return "X" or "O" if someone has won, otherwise None."""
        for a, b, c in WINNING_LINES:
            if self.cells[a] != " " and self.cells[a] == self.cells[b] == self.cells[c]:
                return self.cells[a]
        return None

    def is_draw(self):
        """A draw is a full board with no winner."""
        return not self.available_moves() and self.winner() is None