# Gold Coast Tic-Tac-Toe

A themed Tic-Tac-Toe game for Gold Coast Studios: gold stars against cocoa pods.
The same game is made three times, in Python, for the web and in Unity.

**Play it online:** https://kwabzj.github.io/Kwabzj-themed-tic-tac-toe/web/

## Rules

- Players take turns on a 3 x 3 board. X (Gold Star) always goes first.
- Three in a row, column or diagonal wins. A full board with no winner is a draw.
- A taken square cannot be chosen, and no moves are allowed after a win.
- You can play with two people or against a computer that picks random squares.
- The Python version also has an unbeatable computer.

## Python version

Needs Python 3. There is nothing else to install. From the project folder:

```
python python\main.py
```

Run the tests:

```
python python\tests\test_board.py
python python\tests\test_ai.py
```

## Web version

Open the online link above, or open `web/index.html` in a browser.

## Unity version

To play on Windows, download the zip from the
[Releases page](https://github.com/Kwabzj/Kwabzj-themed-tic-tac-toe/releases),
extract all of it, and open `GoldCoastTicTacToe.exe`.

To open the project (made with Unity 6.7 LTS, 6000.7.1f1):

1. In Unity Hub, choose **Add > Add project from disk** and select `unity/TicTacToe`.
2. Open the project and press **Play**.

Run the tests from the **Test Runner** window (EditMode tests).
To make the Windows game, choose **Tic-Tac-Toe > Build for Windows** in the top menu.
It is saved in `unity/Build`.

## Where things are

| Folder | What it holds |
| --- | --- |
| `python/` | `board.py` (rules), `ai.py` (computer player), `main.py` (the game), `tests/` |
| `docs/` | How the rules and the computer player work |
| `web/` | `index.html` (page), `style.css` (look), `script.js` (rules and game) |
| `unity/TicTacToe/Assets/` | `Scripts/` (rules and game), `Editor/` (tests and build), `Resources/` (pictures) |
