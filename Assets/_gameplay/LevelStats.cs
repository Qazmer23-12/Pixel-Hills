using UnityEngine;
using System;

public class LevelStats : MonoBehaviour
{
    [Header("Star Rating")]
    [SerializeField, Range(0f, 1f)] private float coinsFractionForSecondStar = 0.6f;
    [SerializeField] private float parTimeSeconds = 60f;   
    public static LevelStats Instance {  get; private set; }

    public int CoinsCollected { get; private set; }
    public float ElapsedTime { get; private set; }
    public bool IsTimerRunning { get; private set; } = true;
    public int TotalCoins { get; private set; }
    public int Stars { get; private set; }
    public bool IsCompleted { get; private set; }

    public event Action<int, int, float> OnLevelCompleted;

    public event Action<int> OnCoinsChanged;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        TotalCoins = FindObjectsByType<Coin>().Length;
    }

    public void CompleteLevel()
    {
        if (IsCompleted) return;

        IsCompleted = true;
        StopTimer();
        Stars = CalculateStars();
        if (GameManager.Instance != null)
            SaveSystem.RecordLevelResult(GameManager.Instance.CurrentLevel, Stars, CoinsCollected, ElapsedTime);

        OnLevelCompleted?.Invoke(Stars, CoinsCollected, ElapsedTime);
    }

    private int CalculateStars()
    {
        int stars = 1;

        bool enoughCoins = TotalCoins == 0 ||
            CoinsCollected >= Mathf.CeilToInt(TotalCoins * coinsFractionForSecondStar);

        if (enoughCoins)
        {
            stars = 2;
            if (ElapsedTime <= parTimeSeconds) stars = 3;
        }

        return stars;
    }

    private void OnDestroy()
    {
        if(Instance == this) Instance = null;
    }

    private void Update()
    {
        if(IsTimerRunning)
            ElapsedTime += Time.deltaTime;
    }

    public void AddCoin(int amount = 1)
    {
        if (amount <= 0) return;
        CoinsCollected += amount;
        OnCoinsChanged?.Invoke(CoinsCollected);
    }

    public void StopTimer()
    {
        IsTimerRunning = false;
    }
}
