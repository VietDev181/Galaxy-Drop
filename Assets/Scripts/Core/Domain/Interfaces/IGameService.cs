using System;

public interface IGameService
{
    GameStateMachine StateMachine { get; }

    event Action OnGameOver;

    void GameOver();
}
