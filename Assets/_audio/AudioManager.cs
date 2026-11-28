using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [SerializeField] private AudioMixer mixer;

    [Header("Sound effects")]
    [SerializeField] private AudioClip jumpClip;
    [SerializeField] private AudioClip coinClip;
    [SerializeField] private AudioClip hurtClip;
    [SerializeField] private AudioClip deathClip;
    [SerializeField] private AudioClip finishClip;
    [SerializeField] private AudioClip clickClip;
    [SerializeField] private AudioClip crumbleClip;
    [SerializeField] private AudioClip trapClip;

    private const string MusicParam = "MusicVolume";
    private const string SfxParam = "SFXVolume";

    private const string MusicVolumeKey = "audio.musicVolume";
    private const string SfxVolumeKey = "audio.sfxVolume";
    private const string MusicMutedKey = "audio.musicMuted";
    private const string SfxMutedKey = "audio.sfxMuted";

    private const float MutedDb = -80f;

    public float MusicVolume { get; private set; } = 1f;   // 0-1
    public float SfxVolume { get; private set; } = 1f;     // 0-1
    public bool MusicMuted { get; private set; }
    public bool SfxMuted { get; private set; }

    private AudioSource musicSource;
    private AudioSource sfxSource;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        musicSource = CreateSource("MusicSource", "Music", true);
        sfxSource = CreateSource("SfxSource", "SFX", false);

        LoadSettings();
    }

    private void Start()
    {
        if (Instance != this) return;

        ApplyMusic();
        ApplySfx();
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    public void PlayMusic(AudioClip clip)
    {
        if (clip == null) return;
        if (musicSource.clip == clip && musicSource.isPlaying) return;

        musicSource.clip = clip;
        musicSource.Play();
    }

    public void StopMusic()
    {
        musicSource.Stop();
    }

    public void PlaySfx(AudioClip clip, float volume = 1f)
    {
        if (clip != null)
            sfxSource.PlayOneShot(clip, volume);
    }

    public static void PlayEffect(Sfx sfx)
    {
        if (Instance != null) Instance.PlaySfx(Instance.GetClip(sfx));
    }

    private AudioClip GetClip(Sfx sfx)
    {
        switch (sfx)
        {
            case Sfx.Jump: return jumpClip;
            case Sfx.Coin: return coinClip;
            case Sfx.Hurt: return hurtClip;
            case Sfx.Death: return deathClip;
            case Sfx.Finish: return finishClip;
            case Sfx.Click: return clickClip;
            case Sfx.Crumble: return crumbleClip;
            case Sfx.Trap: return trapClip;
            default: return null;
        }
    }

    public void SetMusicVolume(float value)
    {
        MusicVolume = Mathf.Clamp01(value);
        PlayerPrefs.SetFloat(MusicVolumeKey, MusicVolume);
        ApplyMusic();
    }

    public void SetSfxVolume(float value)
    {
        SfxVolume = Mathf.Clamp01(value);
        PlayerPrefs.SetFloat(SfxVolumeKey, SfxVolume);
        ApplySfx();
    }

    public void SetMusicMuted(bool muted)
    {
        MusicMuted = muted;
        PlayerPrefs.SetInt(MusicMutedKey, muted ? 1 : 0);
        ApplyMusic();
    }

    public void SetSfxMuted(bool muted)
    {
        SfxMuted = muted;
        PlayerPrefs.SetInt(SfxMutedKey, muted ? 1 : 0);
        ApplySfx();
    }

    private void ApplyMusic()
    {
        if (mixer != null)
            mixer.SetFloat(MusicParam, MusicMuted ? MutedDb : ToDecibels(MusicVolume));
    }

    private void ApplySfx()
    {
        if (mixer != null)
            mixer.SetFloat(SfxParam, SfxMuted ? MutedDb : ToDecibels(SfxVolume));
    }

    private static float ToDecibels(float linear)
    {
        return linear <= 0.0001f ? MutedDb : Mathf.Log10(linear) * 20f;
    }

    private void LoadSettings()
    {
        MusicVolume = PlayerPrefs.GetFloat(MusicVolumeKey, 1f);
        SfxVolume = PlayerPrefs.GetFloat(SfxVolumeKey, 1f);
        MusicMuted = PlayerPrefs.GetInt(MusicMutedKey, 0) == 1;
        SfxMuted = PlayerPrefs.GetInt(SfxMutedKey, 0) == 1;
    }

    private AudioSource CreateSource(string objectName, string groupName, bool loop)
    {
        var go = new GameObject(objectName);
        go.transform.SetParent(transform);

        var source = go.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.loop = loop;

        if (mixer != null)
        {
            AudioMixerGroup[] groups = mixer.FindMatchingGroups(groupName);
            if (groups.Length > 0)
                source.outputAudioMixerGroup = groups[0];
        }
        else
        {
            Debug.LogWarning("AudioManager: assign the AudioMixer in the Inspector.", this);
        }

        return source;
    }

    public enum Sfx { Jump, Coin, Hurt, Death, Finish, Click, Crumble, Trap }
}