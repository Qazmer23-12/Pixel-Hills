using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LocalizedText : MonoBehaviour
{
    [SerializeField] private string key;

    private TMP_Text label;
    private bool subscribed;
    private Text legacyLabel;

    private void OnEnable()
    {
        TrySubscribe();
        Refresh();
    }

    private void Start()
    {
        TrySubscribe();
        Refresh();
    }

    private void OnDisable()
    {
        if (subscribed && LocalizationManager.Instance != null)
            LocalizationManager.Instance.OnLanguageChanged -= Refresh;

        subscribed = false;
    }

    public void SetKey(string newKey)
    {
        key = newKey;
        Refresh();
    }

    public void Refresh()
    {
        if (string.IsNullOrEmpty(key) || LocalizationManager.Instance == null) return;

        if (label == null && legacyLabel == null)
        {
            label = GetComponent<TMP_Text>();
            legacyLabel = GetComponent<Text>();
        }

        string value = LocalizationManager.Instance.Get(key);

        if (label != null) label.text = value;
        else if (legacyLabel != null) legacyLabel.text = value;
    }

    private void TrySubscribe()
    {
        if (subscribed || LocalizationManager.Instance == null) return;

        LocalizationManager.Instance.OnLanguageChanged += Refresh;
        subscribed = true;
    }
}