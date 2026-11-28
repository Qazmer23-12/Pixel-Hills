using UnityEngine;
using UnityEngine.UI;
using static AudioManager;

public class UIClickSounds : MonoBehaviour
{
    private void Start()
    {
        foreach (Button button in GetComponentsInChildren<Button>(true))
            button.onClick.AddListener(PlayClick);
    }

    private static void PlayClick()
    {
        AudioManager.PlayEffect(Sfx.Click);
    }
}