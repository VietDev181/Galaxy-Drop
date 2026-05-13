public class BoardModel
{
    public int Columns { get; }
    public int Rows { get; }

    private readonly PlayerId[,] cells;

    public BoardModel(int columns, int rows)
    {
        Columns = columns;
        Rows = rows;
        cells = new PlayerId[columns, rows];
    }

    public PlayerId Get(int col, int row) => cells[col, row];

    public void Set(int col, int row, PlayerId player) => cells[col, row] = player;

    public bool InBounds(int col, int row) =>
        col >= 0 && col < Columns && row >= 0 && row < Rows;

    public bool IsColumnFull(int col) => cells[col, Rows - 1] != PlayerId.None;

    // Lowest empty row in a column (row 0 = bottom). Returns -1 if full or invalid.
    public int GetDropRow(int col)
    {
        if (col < 0 || col >= Columns) return -1;
        for (int r = 0; r < Rows; r++)
        {
            if (cells[col, r] == PlayerId.None) return r;
        }
        return -1;
    }

    public bool IsFull()
    {
        for (int c = 0; c < Columns; c++)
            if (!IsColumnFull(c)) return false;
        return true;
    }

    public void Reset()
    {
        for (int c = 0; c < Columns; c++)
            for (int r = 0; r < Rows; r++)
                cells[c, r] = PlayerId.None;
    }
}
