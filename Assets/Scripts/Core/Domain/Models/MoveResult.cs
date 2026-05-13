public struct MoveResult
{
    public bool Success;
    public int Column;
    public int Row;
    public PlayerId Player;
    public bool IsWin;
    public bool IsDraw;
    public int WinningSquareSize;
    public int WinningSquareCol;
    public int WinningSquareRow;

    public static MoveResult Fail(int column, PlayerId player) => new MoveResult
    {
        Success = false,
        Column = column,
        Player = player
    };
}
