using UnityEngine;
using UnityEngine.UI;

public class PauseMenuUI : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button restartButton;
    [SerializeField] private Button saveButton;
    [SerializeField] private Button mainMenuButton;
    [SerializeField] private Button settingsButton;
    [SerializeField] private SettingsUI settingsUI;

    private void Awake()
    {
        if (resumeButton != null) resumeButton.onClick.AddListener(OnResume);
        if (restartButton != null) restartButton.onClick.AddListener(OnRestart);
        if (saveButton != null) saveButton.onClick.AddListener(OnSave);
        if (mainMenuButton != null) mainMenuButton.onClick.AddListener(OnMainMenu);
        if (settingsButton != null) settingsButton.onClick.AddListener(OnSettings);

        if (panel != null) panel.SetActive(false);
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
        if (panel != null) panel.SetActive(state == GameState.Pause);
    }

    private void OnResume()
    {
        if (GameManager.Instance != null) GameManager.Instance.ResumeGame();
    }

    private void OnRestart()
    {
        if (GameManager.Instance != null) GameManager.Instance.RestartLevel();
    }

    private void OnSave()
    {
        SaveSystem.SaveCurrent();
    }

    private void OnMainMenu()
    {
        if (GameManager.Instance != null) GameManager.Instance.LoadMainMenu();
    }

    private void OnSettings()
    {
        if (settingsUI != null) settingsUI.Open();
    }
}