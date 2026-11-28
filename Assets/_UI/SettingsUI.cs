using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class SettingsUI : MonoBehaviour
{
    [SerializeField] private GameObject panel;

    [Header("Sound")]
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Toggle musicMuteToggle;     
    [SerializeField] private Slider sfxSlider;
    [SerializeField] private Toggle sfxMuteToggle;       

    [Header("Graphics")]
    [SerializeField] private TMP_Dropdown resolutionDropdown;
    [SerializeField] private Toggle fullscreenToggle;

    [Header("Language (comes with the localization stage)")]
    [SerializeField] private TMP_Dropdown languageDropdown;

    [Header("Buttons")]
    [SerializeField] private Button backButton;

    private readonly List<Vector2Int> resolutions = new List<Vector2Int>();
    public static SettingsUI Current { get; private set; }
    public bool IsOpen => panel != null && panel.activeSelf;

    private void Awake()
    {
        Current = this;
        BuildResolutionList();

        if (musicSlider != null) musicSlider.onValueChanged.AddListener(OnMusicVolume);
        if (musicMuteToggle != null) musicMuteToggle.onValueChanged.AddListener(OnMusicMute);
        if (sfxSlider != null) sfxSlider.onValueChanged.AddListener(OnSfxVolume);
        if (sfxMuteToggle != null) sfxMuteToggle.onValueChanged.AddListener(OnSfxMute);
        if (resolutionDropdown != null) resolutionDropdown.onValueChanged.AddListener(OnResolutionChanged);
        if (fullscreenToggle != null) fullscreenToggle.onValueChanged.AddListener(OnFullscreenChanged);
        if (backButton != null) backButton.onClick.AddListener(Close);

        if (languageDropdown != null)
        {
            languageDropdown.ClearOptions();
            languageDropdown.AddOptions(new List<string> { "Українська", "English", "Polski" });
            languageDropdown.onValueChanged.AddListener(OnLanguageChanged);
        }

        if (panel != null) panel.SetActive(false);
    }

    private void Update()
    {
        if (panel != null && panel.activeSelf &&
            (GameManager.Instance == null || GameManager.Instance.State == GameState.MainMenu) &&
            Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            Close();
        }
    }

    public void Open()
    {
        SyncFromCurrentState();
        if (panel != null) panel.SetActive(true);
    }

    public void Close()
    {
        PlayerPrefs.Save();
        if (panel != null) panel.SetActive(false);
    }

    private void SyncFromCurrentState()
    {
        AudioManager audio = AudioManager.Instance;
        if (audio != null)
        {
            if (musicSlider != null) musicSlider.SetValueWithoutNotify(audio.MusicVolume);
            if (musicMuteToggle != null) musicMuteToggle.SetIsOnWithoutNotify(audio.MusicMuted);
            if (sfxSlider != null) sfxSlider.SetValueWithoutNotify(audio.SfxVolume);
            if (sfxMuteToggle != null) sfxMuteToggle.SetIsOnWithoutNotify(audio.SfxMuted);
        }

        if (fullscreenToggle != null)
            fullscreenToggle.SetIsOnWithoutNotify(Screen.fullScreenMode != FullScreenMode.Windowed);

        if (resolutionDropdown != null)
            resolutionDropdown.SetValueWithoutNotify(FindCurrentResolutionIndex());

        if (languageDropdown != null && LocalizationManager.Instance != null)
            languageDropdown.SetValueWithoutNotify((int)LocalizationManager.Instance.CurrentLanguage);
    }

    private void OnMusicVolume(float value)
    {
        if (AudioManager.Instance != null) AudioManager.Instance.SetMusicVolume(value);
    }

    private void OnMusicMute(bool muted)
    {
        if (AudioManager.Instance != null) AudioManager.Instance.SetMusicMuted(muted);
    }

    private void OnSfxVolume(float value)
    {
        if (AudioManager.Instance != null) AudioManager.Instance.SetSfxVolume(value);
    }

    private void OnSfxMute(bool muted)
    {
        if (AudioManager.Instance != null) AudioManager.Instance.SetSfxMuted(muted);
    }

    private void BuildResolutionList()
    {
        resolutions.Clear();

        foreach (Resolution r in Screen.resolutions)
        {
            var size = new Vector2Int(r.width, r.height);
            if (!resolutions.Contains(size)) resolutions.Add(size);
        }

        var current = new Vector2Int(Screen.width, Screen.height);
        if (!resolutions.Contains(current)) resolutions.Add(current);

        resolutions.Sort((a, b) => a.x != b.x ? a.x.CompareTo(b.x) : a.y.CompareTo(b.y));

        if (resolutionDropdown == null) return;

        var options = new List<string>();
        foreach (Vector2Int size in resolutions)
            options.Add($"{size.x} x {size.y}");

        resolutionDropdown.ClearOptions();
        resolutionDropdown.AddOptions(options);
    }

    private int FindCurrentResolutionIndex()
    {
        int index = resolutions.IndexOf(new Vector2Int(Screen.width, Screen.height));
        return Mathf.Max(index, 0);
    }

    private void OnResolutionChanged(int index)
    {
        if (index < 0 || index >= resolutions.Count) return;

        Vector2Int size = resolutions[index];
        Screen.SetResolution(size.x, size.y, Screen.fullScreenMode);
    }

    private void OnFullscreenChanged(bool fullscreen)
    {
        Screen.fullScreenMode = fullscreen ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed;
    }

    private void OnLanguageChanged(int index)
    {
        if (LocalizationManager.Instance != null)
            LocalizationManager.Instance.SetLanguage((Language)index);
    }

    private void OnDestroy()
    {
        if (Current == this) Current = null;
    }
}