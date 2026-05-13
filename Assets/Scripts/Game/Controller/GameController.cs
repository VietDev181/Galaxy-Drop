using UnityEngine;

public class GameController : MonoBehaviour
{
    [SerializeField] private UIGame uiGame;

    private IGameService gameService;
    private IAudioService audioService;
    private IBoardService boardService;

    public void Initialize(IGameService service, IAudioService audio, IBoardService board)
    {
        gameService = service;
        audioService = audio;
        boardService = board;

        gameService.OnGameOver += HandleGameOver;

        if (boardService != null)
        {
            boardService.OnPlayerWon += HandlePlayerWon;
            boardService.OnDraw += HandleDraw;
        }
    }

    private void Start()
    {
        audioService.PlayGameBGM();
    }

    private void Update()
    {
        if (gameService.StateMachine.CurrentStateType != GameStateType.Playing)
            return;
        gameService.StateMachine.Update();
    }

    private void HandlePlayerWon(PlayerId winner, MoveResult move)
    {
        uiGame.ShowWinner(winner);
        gameService.GameOver();
    }

    private void HandleDraw()
    {
        uiGame.ShowDraw();
        gameService.GameOver();
    }

    private void HandleGameOver()
    {
        uiGame.ShowGameOver();
    }

    private void OnDestroy()
    {
        if (gameService != null)
            gameService.OnGameOver -= HandleGameOver;
        if (boardService != null)
        {
            boardService.OnPlayerWon -= HandlePlayerWon;
            boardService.OnDraw -= HandleDraw;
        }
    }
}
