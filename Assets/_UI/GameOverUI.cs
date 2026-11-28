using UnityEngine;
using UnityEngine.UI;

public class GameOverUI : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private Button restartButton;
    [SerializeField] private Button mainMenuButton;

    private void Awake()
    {
        if (restartButton != null) restartButton.onClick.AddListener(OnRestart);
        if (mainMenuButton != null) mainMenuButton.onClick.AddListener(OnMainMenu);

        if(panel != null) panel.SetActive(false);
    }

    private void Start()
    {
        if (GameManager.Instance == null) return;

        GameManager.Instance.OnStateChanged += OnStateChanged;
        OnStateChanged(GameManager.Instance.State);
    }

    private void OnDestroy()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.OnStateChanged -= OnStateChanged;
    }

    private void OnStateChanged(GameState state)
    {
        if (panel != null) panel.SetActive(state == GameState.GameOver);
    }

    private void OnRestart()
    {
        if (GameManager.Instance != null) GameManager.Instance.RestartLevel();
    }

    private void OnMainMenu()
    {
        if (GameManager.Instance != null) GameManager.Instance.LoadMainMenu();
    }
}
