import random

from board import Board


def show(board):
    """Print the board. Empty squares show their number (1-9)."""
    squares = [c if c != " " else str(i + 1) for i, c in enumerate(board.cells)]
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
        answer = ask_choice(f"Player {player}, choose a square (1-9): ", list("123456789"))
        if board.make_move(int(answer) - 1, player):
            return
        print("That square is taken. Try another.")


def computer_move(board, player):
    """Pick any empty square at random."""
    position = random.choice(board.available_moves())
    board.make_move(position, player)
    print(f"Computer ({player}) chose square {position + 1}.")


def play_game(board, against_computer):
    """Play one full game. X always goes first."""
    board.reset()
    player = "X"
    show(board)
    while True:
        if against_computer and player == "O":
            computer_move(board, player)
        else:
            human_move(board, player)
        show(board)

        if board.winner():
            print(f"{player} wins!")
            return
        if board.is_draw():
            print("It's a draw!")
            return
        player = "O" if player == "X" else "X"


def main():
    print("THEMED TIC-TAC-TOE")
    board = Board()
    while True:
        mode = ask_choice("1 = two players, 2 = against the computer: ", ["1", "2"])
        play_game(board, against_computer=(mode == "2"))
        if ask_choice("Play again? (y/n): ", ["y", "n"]) == "n":
            print("Thanks for playing!")
            return


if __name__ == "__main__":
    main()