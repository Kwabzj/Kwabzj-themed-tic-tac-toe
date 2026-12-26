using NUnit.Framework;

/// <summary>Automatic checks of the rules. Run them from Window > General > Test Runner.</summary>
public class BoardTests
{
    private Board board;

    [SetUp]
    public void StartWithEmptyBoard()
    {
        board = new Board();
    }

    private void Play(string moves)
    {
        for (int i = 0; i < moves.Length; i++)
            Assert.IsTrue(board.MakeMove(moves[i] - '0', i % 2 == 0 ? 'X' : 'O'));
    }

    [Test]
    public void NewBoardIsEmpty()
    {
        Assert.AreEqual(9, board.AvailableMoves().Count);
        Assert.IsNull(board.WinningLine());
        Assert.IsFalse(board.IsDraw());
    }

    [Test]
    public void TakenSquareIsRefused()
    {
        Play("0");
        Assert.IsFalse(board.MakeMove(0, 'O'));
        Assert.AreEqual('X', board[0]);
    }

    [Test]
    public void SquareOffTheBoardIsRefused()
    {
        Assert.IsFalse(board.MakeMove(9, 'X'));
        Assert.IsFalse(board.MakeMove(-1, 'X'));
    }

    [Test]
    public void EveryWinningLineIsFound()
    {
        foreach (char player in "XO")
            foreach (int[] line in Board.WinningLines)
            {
                board.Reset();
                foreach (int position in line) board.MakeMove(position, player);
                Assert.AreEqual(line, board.WinningLine());
            }
    }

    [Test]
    public void NoMovesAfterAWin()
    {
        Play("03142");
        Assert.IsFalse(board.MakeMove(8, 'O'));
    }

    [Test]
    public void FullBoardWithoutWinnerIsADraw()
    {
        Play("012435768");
        Assert.IsTrue(board.IsDraw());
    }

    [Test]
    public void ResetEmptiesTheBoard()
    {
        Play("012");
        board.Reset();
        Assert.AreEqual(9, board.AvailableMoves().Count);
    }
}
