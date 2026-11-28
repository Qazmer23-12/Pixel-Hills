using UnityEngine;
using UnityEngine.UI;

public class EndGameUI : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private Button mainMenuButton;
    [SerializeField] private AudioClip endingMusic;      // optional jingle

    private void Awake()
    {
        if (mainMenuButton != null) mainMenuButton.onClick.AddListener(OnMainMenu);
        if (panel != null) panel.SetActive(false);
    }

    public void Show()
    {
        if (panel != null) panel.SetActive(true);
        Time.timeScale = 0f;

        if (AudioManager.Instance != null && endingMusic != null)
            AudioManager.Instance.PlayMusic(endingMusic);
    }

    private void OnMainMenu()
    {
        if (GameManager.Instance != null) GameManager.Instance.LoadMainMenu();
    }
}