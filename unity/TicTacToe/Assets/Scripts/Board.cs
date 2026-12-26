using System.Collections.Generic;

/// <summary>The rules of the game. Matches python/board.py.</summary>
public class Board
{
    public const char Empty = ' ';

    public static readonly int[][] WinningLines =
    {
        new[] {0, 1, 2}, new[] {3, 4, 5}, new[] {6, 7, 8}, // rows
        new[] {0, 3, 6}, new[] {1, 4, 7}, new[] {2, 5, 8}, // columns
        new[] {0, 4, 8}, new[] {2, 4, 6},                  // diagonals
    };

    private readonly char[] cells = new char[9];

    public Board()
    {
        Reset();
    }

    public char this[int position] => cells[position];

    /// <summary>Empty the board for a new game.</summary>
    public void Reset()
    {
        for (int i = 0; i < cells.Length; i++) cells[i] = Empty;
    }

    /// <summary>List the positions that are still empty.</summary>
    public List<int> AvailableMoves()
    {
        var moves = new List<int>();
        for (int i = 0; i < cells.Length; i++)
            if (cells[i] == Empty) moves.Add(i);
        return moves;
    }

    /// <summary>Place a mark. Returns false if the move is not allowed.</summary>
    public bool MakeMove(int position, char player)
    {
        if (WinningLine() != null || !AvailableMoves().Contains(position)) return false;
        cells[position] = player;
        return true;
    }

    /// <summary>The three winning positions, or null if nobody has won.</summary>
    public int[] WinningLine()
    {
        foreach (int[] line in WinningLines)
        {
            char first = cells[line[0]];
            if (first != Empty && first == cells[line[1]] && first == cells[line[2]]) return line;
        }
        return null;
    }

    /// <summary>A draw is a full board with no winner.</summary>
    public bool IsDraw()
    {
        return AvailableMoves().Count == 0 && WinningLine() == null;
    }
}
