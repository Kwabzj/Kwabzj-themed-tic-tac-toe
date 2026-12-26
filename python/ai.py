import random


def random_move(board):
    """Easy computer: pick any empty square."""
    return random.choice(board.available_moves())


def best_move(board, player):
    """Unbeatable computer: try every possible game and pick the best square."""
    scores = {}
    for position in board.available_moves():
        board.cells[position] = player
        scores[position] = minimax(board, player, other(player))
        board.cells[position] = " "  # take the move back
    return max(scores, key=scores.get)


def minimax(board, computer, player):
    """Score a board for the computer. Above 0 is a win, below 0 a loss, 0 a draw."""
    empty = board.available_moves()
    winner = board.winner()
    if winner:
        # Counting empty squares makes quick wins better and quick losses worse.
        return 1 + len(empty) if winner == computer else -1 - len(empty)
    if not empty:
        return 0

    scores = []
    for position in empty:
        board.cells[position] = player
        scores.append(minimax(board, computer, other(player)))
        board.cells[position] = " "  # take the move back

    # The computer picks its best score. Its opponent picks the worst one for it.
    return max(scores) if player == computer else min(scores)


def other(player):
    return "O" if player == "X" else "X"
