using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIGame : MonoBehaviour
{
    private IAudioService _audio;
    private ISceneService _sceneService;

    public Button homeButton;
    public Button pauseButton;
    public Button settingButton;
    public Button resumeButton;
    public Button resumeSettingButton;
    public Button replayButton;
    public Button replayGameOverButton;

    [Header("UI Texts")]
    [SerializeField] private TextMeshProUGUI currentPlayerText;
    [SerializeField] private TextMeshProUGUI gameOverResultText;

    [Header("Player Labels")]
    [SerializeField] private string player1Name = "Player 1";
    [SerializeField] private string player2Name = "Player 2";
    [SerializeField] private Color player1Color = new Color(1f, 0.3f, 0.3f);
    [SerializeField] private Color player2Color = new Color(0.3f, 0.6f, 1f);

    [Header("UI Panel")]
    public GameObject pausePanel;
    public GameObject setttingPanel;
    public GameObject gameOverPanel;

    public event Action OnPauseRequested;
    public event Action OnResumeRequested;

    public void Initialize(IAudioService audio, ISceneService sceneService)
    {
        _audio = audio;
        _sceneService = sceneService;

        homeButton.onClick.AddListener(OnHomeGame);
        pauseButton.onClick.AddListener(OnPauseGame);
        settingButton.onClick.AddListener(OnSettingGame);
        resumeButton.onClick.AddListener(OnResumeGame);
        resumeSettingButton.onClick.AddListener(OnResumeGame);
        replayButton.onClick.AddListener(OnReplayGame);
        replayGameOverButton.onClick.AddListener(OnReplayGame);

        pausePanel.SetActive(false);
        setttingPanel.SetActive(false);
        gameOverPanel.SetActive(false);
    }

    private void OnHomeGame()
    {
        _audio.PlayClickSFX();
        _sceneService.LoadStartScene();
    }

    private void OnPauseGame()
    {
        _audio.PlayClickSFX();
        pausePanel.SetActive(true);
        OnPauseRequested?.Invoke();
    }

    private void OnSettingGame()
    {
        _audio.PlayClickSFX();
        setttingPanel.SetActive(true);
        OnPauseRequested?.Invoke();
    }

    private void OnResumeGame()
    {
        _audio.PlayClickSFX();
        pausePanel.SetActive(false);
        setttingPanel.SetActive(false);
        OnResumeRequested?.Invoke();
    }

    private void OnReplayGame()
    {
        _audio.PlayClickSFX();
        _audio.PlayGameBGM();
        _sceneService.ReloadCurrentScene();
    }

    public void SetCurrentPlayer(PlayerId player)
    {
        if (currentPlayerText == null) return;
        currentPlayerText.text = GetPlayerName(player) + "'s turn";
        currentPlayerText.color = GetPlayerColor(player);
    }

    public void ShowWinner(PlayerId winner)
    {
        if (gameOverResultText != null)
        {
            gameOverResultText.text = GetPlayerName(winner) + " wins!";
            gameOverResultText.color = GetPlayerColor(winner);
        }
    }

    public void ShowDraw()
    {
        if (gameOverResultText != null)
        {
            gameOverResultText.text = "Draw!";
            gameOverResultText.color = Color.white;
        }
    }

    public void ShowGameOver()
    {
        _audio.PlayGameOverBGM();
        gameOverPanel.SetActive(true);
        OnPauseRequested?.Invoke();
    }

    private string GetPlayerName(PlayerId player) =>
        player == PlayerId.Player1 ? player1Name :
        player == PlayerId.Player2 ? player2Name : "-";

    private Color GetPlayerColor(PlayerId player) =>
        player == PlayerId.Player1 ? player1Color :
        player == PlayerId.Player2 ? player2Color : Color.white;
}
