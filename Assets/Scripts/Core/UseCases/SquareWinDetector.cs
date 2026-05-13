using System;

// Checks whether the player who just placed a ball at (lastCol, lastRow)
// has completed the border of any axis-aligned square on the board.
// Square sizes from minSize up to min(board.Columns, board.Rows) are tried.
// For size==2 the "border" is all 4 cells; for larger sizes only the perimeter.
public static class SquareWinDetector
{
    public static bool TryFindWinningSquare(
        BoardModel board,
        int lastCol,
        int lastRow,
        PlayerId player,
        int minSize,
        out int squareCol,
        out int squareRow,
        out int squareSize)
    {
        squareCol = 0;
        squareRow = 0;
        squareSize = 0;

        if (player == PlayerId.None) return false;
        if (!board.InBounds(lastCol, lastRow)) return false;

        int maxSize = Math.Min(board.Columns, board.Rows);

        for (int size = minSize; size <= maxSize; size++)
        {
            int span = size - 1;
            int cStart = Math.Max(0, lastCol - span);
            int cEnd = Math.Min(board.Columns - size, lastCol);
            int rStart = Math.Max(0, lastRow - span);
            int rEnd = Math.Min(board.Rows - size, lastRow);

            for (int c = cStart; c <= cEnd; c++)
            {
                for (int r = rStart; r <= rEnd; r++)
                {
                    if (!IsOnBorder(lastCol, lastRow, c, r, size)) continue;
                    if (HasBorderFilled(board, c, r, size, player))
                    {
                        squareCol = c;
                        squareRow = r;
                        squareSize = size;
                        return true;
                    }
                }
            }
        }
        return false;
    }

    private static bool IsOnBorder(int col, int row, int startC, int startR, int size)
    {
        int endC = startC + size - 1;
        int endR = startR + size - 1;
        return col == startC || col == endC || row == startR || row == endR;
    }

    private static bool HasBorderFilled(BoardModel board, int startC, int startR, int size, PlayerId player)
    {
        int endC = startC + size - 1;
        int endR = startR + size - 1;

        for (int c = startC; c <= endC; c++)
        {
            if (board.Get(c, startR) != player) return false;
            if (board.Get(c, endR) != player) return false;
        }
        for (int r = startR + 1; r <= endR - 1; r++)
        {
            if (board.Get(startC, r) != player) return false;
            if (board.Get(endC, r) != player) return false;
        }
        return true;
    }
}
