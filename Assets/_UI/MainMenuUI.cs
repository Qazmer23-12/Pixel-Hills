using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class MainMenuUI : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private GameObject mainPanel;
    [SerializeField] private GameObject slotsPanel;

    [Header("Main Panel Buttons")]
    [SerializeField] private Button playButton;
    [SerializeField] private Button settingsButton;
    [SerializeField] private SettingsUI settingsUI;
    [SerializeField] private Button quitButton;

    [Header("Slots Panel Buttons")]
    [SerializeField] private Button backButton;

    private void Awake()
    {
        if (playButton != null) playButton.onClick.AddListener(ShowSlots);
        if (quitButton != null) quitButton.onClick.AddListener(OnQuit);
        if (backButton != null) backButton.onClick.AddListener(ShowMain);
        if (settingsButton != null) settingsButton.onClick.AddListener(OnSettings);
    }

    private void Start()
    {
        ShowMain();
    }

    private void Update()
    {
        if (slotsPanel != null && slotsPanel.activeSelf &&
            Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            ShowMain();
        }
    }

    private void ShowMain()
    {
        if (mainPanel != null) mainPanel.SetActive(true);
        if (slotsPanel != null) slotsPanel.SetActive(false);
    }

    private void ShowSlots()
    {
        if (mainPanel != null) mainPanel.SetActive(false);
        if (slotsPanel != null) slotsPanel.SetActive(true);
    }

    private void OnQuit()
    {
        if (GameManager.Instance != null) GameManager.Instance.QuitGame();
        else Application.Quit();
    }

    private void OnSettings()
    {
        if (settingsUI != null) settingsUI.Open();
    }
}