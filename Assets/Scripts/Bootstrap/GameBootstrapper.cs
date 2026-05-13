using UnityEngine;
using System.Collections.Generic;

public class GameBootstrapper : MonoBehaviour
{
    [SerializeField] private AudioService audioServiceMono;
    [SerializeField] private SceneService sceneServiceMono;
    [SerializeField] private GameController gameController;
    [SerializeField] private UIGame uiGame;
    [SerializeField] private UISetting uiSetting;
    [SerializeField] private BoardController boardController;

    private void Awake()
    {
        // Infrastructure
        IAudioService audio = audioServiceMono;
        ISceneService sceneService = sceneServiceMono;

        // Core
        GameService gameService = new GameService();

        // Board
        if (boardController != null) boardController.Initialize();
        IBoardService boardService = boardController != null ? boardController.BoardService : null;

        // State machine
        var states = new Dictionary<GameStateType, IGameState>
        {
            { GameStateType.Playing, new PlayingState(gameService) },
            { GameStateType.GameOver, new GameOverState() }
        };

        GameStateMachine stateMachine = new GameStateMachine(states);
        gameService.SetStateMachine(stateMachine);

        // Inject
        gameController.Initialize(gameService, audio, boardService);
        uiGame.Initialize(audio, sceneService);
        uiSetting.Initialize(audio);

        if (boardService != null)
        {
            uiGame.SetCurrentPlayer(boardService.CurrentPlayer);
            boardService.OnTurnChanged += uiGame.SetCurrentPlayer;
        }

        // Pause/Resume
        uiGame.OnPauseRequested += () => Time.timeScale = 0f;
        uiGame.OnResumeRequested += () => Time.timeScale = 1f;

        // Start game
        stateMachine.ChangeState(GameStateType.Playing);
    }
}
