# How the Game Works

All three versions use the same rules. Only the language and the screen differ.

## The board

The board is a list of nine squares, counted from 0. Players see 1 to 9 in the Python version.

```
0 | 1 | 2
3 | 4 | 5
6 | 7 | 8
```

Each square is empty or holds X (Gold Star) or O (Cocoa Pod).

## Finding a winner

There are only eight winning lines: three rows, three columns and two diagonals.
After every move, the game checks whether one line has the same mark in all three squares.
If the board is full and no line matches, the game is a draw.

## Refusing bad moves

A move is refused if the square is taken, is not on the board, or the game is already won.

## The computer player

- **Random (all versions):** picks any empty square.
- **Unbeatable (Python only):** uses Minimax. It plays out every possible game in memory,
  assumes its opponent always makes the best move, and picks the square with the best result.
  The best a person can get against it is a draw.

## Where to find it in the code

| Part | Python | Web | Unity |
| --- | --- | --- | --- |
| Rules | `board.py` | `script.js` | `Board.cs` |
| Turns and screen | `main.py` | `script.js`, `style.css` | `TicTacToeGame.cs` |
| Computer player | `ai.py` | `computerMove` in `script.js` | `ComputerMove` in `TicTacToeGame.cs` |
