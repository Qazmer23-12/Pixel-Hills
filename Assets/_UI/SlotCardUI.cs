using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SlotCardUI : MonoBehaviour
{
    [Header("Slot")]
    [SerializeField] private int slotIndex;               // 0, 1 or 2 (shown as 1-3)

    [Header("Texts")]
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text infoText;

    [Header("Buttons")]
    [SerializeField] private Button newGameButton;
    [SerializeField] private Button continueButton;
    [SerializeField] private Button overwriteButton;
    [SerializeField] private Button deleteButton;

    [Header("Confirmation")]
    [SerializeField] private float confirmSeconds = 3f;

    private Button armedButton;
    private string armedOriginalLabel;
    private float armedUntil;

    private void Awake()
    {
        if (newGameButton != null) newGameButton.onClick.AddListener(OnNewGame);
        if (continueButton != null) continueButton.onClick.AddListener(OnContinue);
        if (overwriteButton != null) overwriteButton.onClick.AddListener(() => Confirm(overwriteButton, OnNewGame));
        if (deleteButton != null) deleteButton.onClick.AddListener(() => Confirm(deleteButton, OnDelete));
    }

    private void OnEnable()
    {
        if (LocalizationManager.Instance != null)
            LocalizationManager.Instance.OnLanguageChanged += Refresh;

        Refresh();
    }

    private void OnDisable()
    {
        if (LocalizationManager.Instance != null)
            LocalizationManager.Instance.OnLanguageChanged -= Refresh;

        Disarm();
    }

    private void Update()
    {
        if (armedButton != null && Time.unscaledTime > armedUntil)
            Disarm();
    }

    public void Refresh()
    {
        SaveData data = SaveSystem.Load(slotIndex);
        bool occupied = data != null;

        if (titleText != null) titleText.text = LocalizationManager.T("slots.slot", slotIndex + 1);
        if (infoText != null) infoText.text = occupied ? BuildInfo(data) : LocalizationManager.T("slots.empty");

        SetVisible(newGameButton, !occupied);
        SetVisible(continueButton, occupied);
        SetVisible(overwriteButton, occupied);
        SetVisible(deleteButton, occupied);
    }

    private void OnNewGame()
    {
        SaveSystem.CreateNew(slotIndex);
        SaveSystem.SelectSlot(slotIndex);
        StartLevel(0);
    }

    private void OnContinue()
    {
        if (!SaveSystem.SelectSlot(slotIndex))
        {
            Refresh();   
            return;
        }

        StartLevel(SaveSystem.Current.highestUnlockedLevel);
    }

    private void OnDelete()
    {
        SaveSystem.Delete(slotIndex);
        Refresh();
    }

    private void StartLevel(int level)
    {
        if (GameManager.Instance != null)
            GameManager.Instance.StartLevel(level);
    }

    private void Confirm(Button button, Action action)
    {
        if (armedButton == button)
        {
            Disarm();
            action();
            return;
        }

        Disarm();   
        Arm(button);
    }

    private void Arm(Button button)
    {
        armedButton = button;

        TMP_Text label = button.GetComponentInChildren<TMP_Text>();
        armedOriginalLabel = label != null ? label.text : null;
        if (label != null) label.text = LocalizationManager.T("slots.confirm");

        armedUntil = Time.unscaledTime + confirmSeconds;
    }

    private void Disarm()
    {
        if (armedButton == null) return;

        TMP_Text label = armedButton.GetComponentInChildren<TMP_Text>();
        if (label != null && armedOriginalLabel != null)
            label.text = armedOriginalLabel;

        armedButton = null;
        armedOriginalLabel = null;
    }

    private static string BuildInfo(SaveData data)
    {
        return LocalizationManager.T("slots.levels", data.highestUnlockedLevel + 1, SaveData.LevelCount) + "\n" +
               LocalizationManager.T("slots.stars", data.TotalStars(), SaveData.LevelCount * 3) + "\n" +
               LocalizationManager.T("slots.playTime", FormatPlayTime(data.totalPlayTime)) + "\n" +
               LocalizationManager.T("slots.saved", data.savedAt);
    }

    private static string FormatPlayTime(float seconds)
    {
        int total = (int)seconds;
        return $"{total / 3600:00}:{(total / 60) % 60:00}:{total % 60:00}";
    }

    private static void SetVisible(Button button, bool visible)
    {
        if (button != null) button.gameObject.SetActive(visible);
    }
}