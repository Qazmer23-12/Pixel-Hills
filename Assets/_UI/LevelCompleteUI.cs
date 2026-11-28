using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static AudioManager;

public class LevelCompleteUI : MonoBehaviour
{
    [SerializeField] private GameObject panel;

    [Header("Stars")]
    [SerializeField] private Image[] stars;              
    [SerializeField] private Sprite filledStarSprite;         
    [SerializeField] private Sprite emptyStarSprite;          
    [SerializeField] private Color earnedTint = new Color(1f, 0.85f, 0.2f, 1f);
    [SerializeField] private Color missedTint = new Color(0.25f, 0.25f, 0.25f, 1f);

    [Header("Results")]
    [SerializeField] private TMP_Text coinsText;
    [SerializeField] private TMP_Text timeText;

    [Header("Buttons")]
    [SerializeField] private Button nextLevelButton;
    [SerializeField] private Button restartButton;
    [SerializeField] private Button mainMenuButton;
    [SerializeField] private EndGameUI endGameUI;

    private LevelStats stats;

    private void Awake()
    {
        if (nextLevelButton != null) nextLevelButton.onClick.AddListener(OnNextLevel);
        if (restartButton != null) restartButton.onClick.AddListener(OnRestart);
        if (mainMenuButton != null) mainMenuButton.onClick.AddListener(OnMainMenu);

        if (panel != null) panel.SetActive(false);
    }

    private void Start()
    {
        stats = LevelStats.Instance;
        if (stats != null)
            stats.OnLevelCompleted += Show;
    }

    private void OnDestroy()
    {
        if (stats != null)
            stats.OnLevelCompleted -= Show;
    }

    private void Show(int starCount, int coins, float time)
    {
        if (panel != null) panel.SetActive(true);

        // Freeze the level behind the screen (GameManager.LoadScene resets the time scale)
        Time.timeScale = 0f;
        AudioManager.PlayEffect(Sfx.Finish);

        for (int i = 0; i < stars.Length; i++)
        {
            if (stars[i] == null) continue;

            bool earned = i < starCount;

            Sprite sprite = earned ? filledStarSprite : (emptyStarSprite != null ? emptyStarSprite : filledStarSprite);
            if (sprite != null) stars[i].sprite = sprite;

            if (earned)
                stars[i].color = filledStarSprite != null ? Color.white : earnedTint;
            else
                stars[i].color = emptyStarSprite != null ? Color.white : missedTint;
        }

        if (coinsText != null)
            coinsText.text = $"{coins} / {stats.TotalCoins}";

        if (timeText != null)
            timeText.text = FormatTime(time);

        if (nextLevelButton != null)
            if (nextLevelButton != null) nextLevelButton.interactable = true;
    }

    private static string FormatTime(float seconds)
    {
        int centi = (int)(seconds * 100f);
        return $"{centi / 6000:00}:{(centi / 100) % 60:00}.{centi % 100:00}";
    }

    private void OnNextLevel()
    {
        if (GameManager.Instance != null && GameManager.Instance.HasNextLevel)
        {
            GameManager.Instance.NextLevel();
        }
        else if (endGameUI != null)
        {
            if (panel != null) panel.SetActive(false);
            endGameUI.Show();
        }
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
