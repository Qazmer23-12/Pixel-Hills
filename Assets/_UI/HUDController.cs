using UnityEngine;
using TMPro;
using UnityEngine.UI;
using Unity.VisualScripting;

public class HUDController : MonoBehaviour
{
    [Header("Hearts")]
    [SerializeField] private Image[] hearts;
    [SerializeField] private Sprite fullHeartSprite;
    [SerializeField] private Sprite emptyHeartSprite;
    [SerializeField] private Sprite halfHeartSprite;
    

    [SerializeField] private Color emptyTint = new Color(0.25f, 0.25f, 0.25f, 1f);
    [SerializeField] private Color halfTint = new Color(0.6f, 0.6f, 0.6f, 1f);

    [Header("Texts")]
    [SerializeField] private TMP_Text coinsText;
    [SerializeField] private TMP_Text timerText;

    private HealthSystem playerHealth;
    private LevelStats stats;
    private int lastShowCentiseconds = -1;

    private void Start()
    {
        playerHealth = FindAnyObjectByType<HealthSystem>();
        if(playerHealth != null)
        {
            playerHealth.OnHealthChanged += UpdateHearts;
            UpdateHearts(playerHealth.CurrentHealth, playerHealth.MaxHealth);
        }

        stats = LevelStats.Instance;
        if(stats != null)
        {
            stats.OnCoinsChanged += UpdateCoins;
            UpdateCoins(stats.CoinsCollected);
        }

        UpdateTimer(0f);
    }

    private void OnDestroy()
    {
        if (playerHealth != null) playerHealth.OnHealthChanged -= UpdateHearts;
        if (stats != null) stats.OnCoinsChanged -= UpdateCoins;
    }

    private void Update()
    {
        if(stats != null)
            UpdateTimer(stats.ElapsedTime);
    }

    private void UpdateHearts(int current, int max)
    {
        int heartCount = Mathf.CeilToInt(max / (float)HealthSystem.HalfHeartsPerHeart);

        for (int i = 0; i < hearts.Length; i++)
        {
            if (hearts[i] == null) continue;

            hearts[i].gameObject.SetActive(i < heartCount);

            int value = current - i * HealthSystem.HalfHeartsPerHeart;

            if (value >= 2)
                SetHeart(hearts[i], fullHeartSprite, Color.white);
            else if (value == 1)
                SetHeart(hearts[i], halfHeartSprite, halfHeartSprite != null ? Color.white : halfTint);
            else
                SetHeart(hearts[i], emptyHeartSprite, emptyHeartSprite != null ? Color.white : emptyTint);
        }
    }

    private void SetHeart(Image image, Sprite sprite, Color color)
    {
        Sprite s = sprite != null ? sprite : fullHeartSprite;
        if (s != null) image.sprite = s;
        image.color = color;
    }

    private void UpdateCoins(int total)
    {
        if (coinsText != null)
            coinsText.text = total.ToString();
    }

    private void UpdateTimer(float seconds)
    {
        if (timerText == null) return;

        int centi = (int)(seconds * 100f);
        if (centi == lastShowCentiseconds) return;
        lastShowCentiseconds = centi;

        int minutes = centi / 6000;
        int secs = (centi / 100) % 60;
        int cs = centi % 100;
        timerText.text = $"{minutes:00}:{secs:00}.{cs:00}";
    }
}
