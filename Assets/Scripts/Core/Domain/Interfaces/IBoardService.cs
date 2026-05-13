using System;

public interface IBoardService
{
    BoardModel Board { get; }
    PlayerId CurrentPlayer { get; }
    bool IsGameOver { get; }
    bool IsBusy { get; }

    event Action<MoveResult> OnMoveMade;
    event Action<PlayerId> OnTurnChanged;
    event Action<PlayerId, MoveResult> OnPlayerWon;
    event Action OnDraw;

    MoveResult TryDrop(int column);
    void CompleteMove();
    void ResetBoard();
}
