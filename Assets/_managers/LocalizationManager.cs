using System;
using System.Collections.Generic;
using UnityEngine;

public enum Language
{
    Ukrainian = 0,
    English = 1,
    Polish = 2
}

[Serializable]
public class LocalizationEntry
{
    public string key;
    public string uk;
    public string en;
    public string pl;
}

[Serializable]
public class LocalizationTable
{
    public LocalizationEntry[] entries;
}

public class LocalizationManager : MonoBehaviour
{
    public static LocalizationManager Instance { get; private set; }

    [SerializeField] private string resourcePath = "Localization/localization";   // without ".json"

    private const string LanguageKey = "language";

    public Language CurrentLanguage { get; private set; } = Language.English;

    /// <summary>Raised after the language changes; LocalizedText components refresh themselves.</summary>
    public event Action OnLanguageChanged;

    private readonly Dictionary<string, LocalizationEntry> entries = new Dictionary<string, LocalizationEntry>();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        LoadTable();
        CurrentLanguage = LoadSavedLanguage();
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    public void SetLanguage(Language language)
    {
        if (language == CurrentLanguage) return;

        CurrentLanguage = language;
        PlayerPrefs.SetInt(LanguageKey, (int)language);
        PlayerPrefs.Save();

        OnLanguageChanged?.Invoke();
    }

    public string Get(string key)
    {
        if (entries.TryGetValue(key, out LocalizationEntry entry))
        {
            string value = Pick(entry, CurrentLanguage);
            if (string.IsNullOrEmpty(value)) value = entry.en;
            if (!string.IsNullOrEmpty(value)) return value;
        }

        return key;   
    }

    public string Get(string key, params object[] args)
    {
        string text = Get(key);

        try
        {
            return string.Format(text, args);
        }
        catch (FormatException)
        {
            Debug.LogWarning($"LocalizationManager: bad format in key '{key}'.");
            return text;
        }
    }

    public static string T(string key, params object[] args)
    {
        if (Instance == null) return key;
        return args.Length > 0 ? Instance.Get(key, args) : Instance.Get(key);
    }

    private static string Pick(LocalizationEntry entry, Language language)
    {
        switch (language)
        {
            case Language.Ukrainian: return entry.uk;
            case Language.Polish: return entry.pl;
            default: return entry.en;
        }
    }

    private void LoadTable()
    {
        entries.Clear();

        TextAsset asset = Resources.Load<TextAsset>(resourcePath);
        if (asset == null)
        {
            Debug.LogError($"LocalizationManager: file Resources/{resourcePath}.json not found.", this);
            return;
        }

        LocalizationTable table = JsonUtility.FromJson<LocalizationTable>(asset.text);
        if (table == null || table.entries == null)
        {
            Debug.LogError("LocalizationManager: the JSON file is empty or broken.", this);
            return;
        }

        foreach (LocalizationEntry entry in table.entries)
        {
            if (!string.IsNullOrEmpty(entry.key))
                entries[entry.key] = entry;
        }
    }

    private static Language LoadSavedLanguage()
    {
        int saved = PlayerPrefs.GetInt(LanguageKey, -1);
        if (saved >= 0 && saved <= (int)Language.Polish)
            return (Language)saved;

        // First launch: follow the system language
        switch (Application.systemLanguage)
        {
            case SystemLanguage.Ukrainian: return Language.Ukrainian;
            case SystemLanguage.Polish: return Language.Polish;
            default: return Language.English;
        }
    }
}