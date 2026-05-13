using System;

public class BoardService : IBoardService
{
    public BoardModel Board { get; }
    public PlayerId CurrentPlayer { get; private set; } = PlayerId.Player1;
    public bool IsGameOver { get; private set; }
    public bool IsBusy => pendingResult.Success;

    public event Action<MoveResult> OnMoveMade;
    public event Action<PlayerId> OnTurnChanged;
    public event Action<PlayerId, MoveResult> OnPlayerWon;
    public event Action OnDraw;

    private readonly DropBallUseCase dropUseCase;
    private readonly PlayerId startingPlayer;
    private MoveResult pendingResult;

    public BoardService(int columns, int rows, int minSquareSize, PlayerId startingPlayer = PlayerId.Player1)
    {
        Board = new BoardModel(columns, rows);
        dropUseCase = new DropBallUseCase(Board, minSquareSize);
        this.startingPlayer = startingPlayer == PlayerId.None ? PlayerId.Player1 : startingPlayer;
        CurrentPlayer = this.startingPlayer;
    }

    public MoveResult TryDrop(int column)
    {
        if (IsGameOver || IsBusy) return MoveResult.Fail(column, CurrentPlayer);

        MoveResult result = dropUseCase.Drop(column, CurrentPlayer);
        if (!result.Success) return result;

        pendingResult = result;
        OnMoveMade?.Invoke(result);
        return result;
    }

    // Called by the view after the drop animation finishes so win / draw / turn
    // change events do not fire while the ball is still in flight.
    public void CompleteMove()
    {
        if (!pendingResult.Success) return;

        MoveResult result = pendingResult;
        pendingResult = default;

        if (result.IsWin)
        {
            IsGameOver = true;
            OnPlayerWon?.Invoke(result.Player, result);
            return;
        }

        if (result.IsDraw)
        {
            IsGameOver = true;
            OnDraw?.Invoke();
            return;
        }

        SwitchTurn();
        OnTurnChanged?.Invoke(CurrentPlayer);
    }

    public void ResetBoard()
    {
        Board.Reset();
        IsGameOver = false;
        pendingResult = default;
        CurrentPlayer = startingPlayer;
        OnTurnChanged?.Invoke(CurrentPlayer);
    }

    private void SwitchTurn()
    {
        CurrentPlayer = CurrentPlayer == PlayerId.Player1 ? PlayerId.Player2 : PlayerId.Player1;
    }
}
