import os
import sys

from ai import best_move, random_move
from board import Board

NAMES = {"X": "Gold Star", "O": "Cocoa Pod"}

# The codes around each picture set its colour: gold for X, brown for O.
PICTURES = {"X": "\033[38;2;242;183;5m★\033[0m", "O": "\033[38;2;200;100;43m●\033[0m"}


def show(board):
    """Print the board. Empty squares show their number (1-9)."""
    squares = [PICTURES.get(c, str(i + 1)) for i, c in enumerate(board.cells)]
    print()
    for row in range(0, 9, 3):
        print(" " + " | ".join(squares[row:row + 3]))
        if row < 6:
            print("---+---+---")
    print()


def ask_choice(question, choices):
    """Keep asking until the player types one of the choices."""
    while True:
        answer = input(question).strip().lower()
        if answer in choices:
            return answer
        print("Please type one of:", ", ".join(choices))


def human_move(board, player):
    """Keep asking until the player makes a valid move."""
    while True:
        answer = ask_choice(f"{NAMES[player]} {PICTURES[player]}, choose a square (1-9): ", list("123456789"))
        if board.make_move(int(answer) - 1, player):
            return
        print("That square is taken. Try another.")


def computer_move(board, player, unbeatable):
    """Let the computer choose a square."""
    position = best_move(board, player) if unbeatable else random_move(board)
    board.make_move(position, player)
    print(f"Computer ({NAMES[player]}) chose square {position + 1}.")


def play_game(board, mode):
    """Play one full game. X (Gold Star) always goes first."""
    board.reset()
    player = "X"
    show(board)
    while True:
        if mode != "1" and player == "O":
            computer_move(board, player, unbeatable=(mode == "3"))
        else:
            human_move(board, player)
        show(board)

        if board.winner():
            print(f"{NAMES[player]} wins!")
            return
        if board.is_draw():
            print("It's a draw!")
            return
        player = "O" if player == "X" else "X"


def main():
    os.system("")  # turns on colours in older Windows terminals
    sys.stdout.reconfigure(encoding="utf-8")
    print("GOLD COAST TIC-TAC-TOE")
    print(f"Gold stars {PICTURES['X']} vs cocoa pods {PICTURES['O']}")
    board = Board()
    while True:
        print("1 = two players, 2 = easy computer, 3 = unbeatable computer")
        mode = ask_choice("Choose a mode: ", ["1", "2", "3"])
        play_game(board, mode)
        if ask_choice("Play again? (y/n): ", ["y", "n"]) == "n":
            print("Thanks for playing!")
            return


if __name__ == "__main__":
    main()