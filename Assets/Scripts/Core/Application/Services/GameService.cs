using System;

public class GameService : IGameService
{
    public GameStateMachine StateMachine { get; private set; }

    public event Action OnGameOver;

    public void SetStateMachine(GameStateMachine machine)
    {
        StateMachine = machine;
    }

    public void GameOver()
    {
        OnGameOver?.Invoke();
        StateMachine?.ChangeState(GameStateType.GameOver);
    }
}
