public class DropBallUseCase
{
    private readonly BoardModel board;
    private readonly int minSquareSize;

    public DropBallUseCase(BoardModel board, int minSquareSize)
    {
        this.board = board;
        this.minSquareSize = minSquareSize < 2 ? 2 : minSquareSize;
    }

    public MoveResult Drop(int column, PlayerId player)
    {
        if (player == PlayerId.None) return MoveResult.Fail(column, player);

        int row = board.GetDropRow(column);
        if (row < 0) return MoveResult.Fail(column, player);

        board.Set(column, row, player);

        bool isWin = SquareWinDetector.TryFindWinningSquare(
            board, column, row, player, minSquareSize,
            out int sqCol, out int sqRow, out int sqSize);

        return new MoveResult
        {
            Success = true,
            Column = column,
            Row = row,
            Player = player,
            IsWin = isWin,
            IsDraw = !isWin && board.IsFull(),
            WinningSquareCol = sqCol,
            WinningSquareRow = sqRow,
            WinningSquareSize = sqSize
        };
    }
}
