using System;
using System.Timers;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public enum GameState
{
    MainMenu,
    Gameplay,
    Pause,
    GameOver
}

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Scene Build Indices (File > Build Profiles > Scene List)")]
    [SerializeField] private int mainMenuSceneIndex = 0;
    [SerializeField] private int firstLevelSceneIndex = 1;
    [SerializeField] private int levelCount = 7;

    public GameState State {  get; private set; } = GameState.MainMenu;

    public int CurrentLevel { get; private set; } = -1;
    public int LevelCount => levelCount;
    public bool HasNextLevel =>
    CurrentLevel >= 0 &&
    CurrentLevel + 1 < levelCount &&
    firstLevelSceneIndex + CurrentLevel + 1 < SceneManager.sceneCountInBuildSettings;

    public event Action<GameState> OnStateChanged;

    private HealthSystem playerHealth;

    private void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void Start()
    {
        if (Instance != this) return;

        InitializeForScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void OnDestroy()
    {
        if (Instance != this) return;

        SceneManager.sceneLoaded -= OnSceneLoaded;
        UnbindPlayer();
        Instance = null;
    }

    private void Update()
    {
        if (State == GameState.Gameplay)
            SaveSystem.AddPlayTime(Time.deltaTime);
        var kb = Keyboard.current;
        if (kb == null) return;

        if (kb.escapeKey.wasPressedThisFrame || kb.pKey.wasPressedThisFrame)
            TogglePause();
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        InitializeForScene(scene.buildIndex);
    }

    private void InitializeForScene(int buildIndex)
    {
        Time.timeScale = 1f;
        BindPlayer();

        if(buildIndex == mainMenuSceneIndex)
        {
            CurrentLevel = -1;
            SetState(GameState.MainMenu);
        }
        else
        {
            CurrentLevel = buildIndex - firstLevelSceneIndex;
            SetState(GameState.Gameplay);
        }
    }

    private void BindPlayer()
    {
        UnbindPlayer();

        playerHealth = FindAnyObjectByType<HealthSystem>();
        if (playerHealth != null)
            playerHealth.OnDied += HandlePlayerDied;
    }

    private void UnbindPlayer()
    {
        if (playerHealth != null)
            playerHealth.OnDied -= HandlePlayerDied;
        playerHealth = null;
    }

    private void HandlePlayerDied()
    {
        SetState(GameState.GameOver);
    }

    private void SetState(GameState newState)
    {
        State = newState;

        Time.timeScale = (newState == GameState.Pause || newState == GameState.GameOver) ? 0f : 1f;

        OnStateChanged?.Invoke(newState);
    }

    public void PauseGame()
    {
        if(State == GameState.Gameplay)
            SetState(GameState.Pause);
    }

    public void ResumeGame()
    {
        if (State == GameState.Pause)
            SetState(GameState.Gameplay);
    }

    public void TogglePause()
    {
        if (SettingsUI.Current != null && SettingsUI.Current.IsOpen)
        {
            SettingsUI.Current.Close();
            return;
        }

        if (LevelStats.Instance != null && LevelStats.Instance.IsCompleted) return;
        if (State == GameState.Gameplay) SetState(GameState.Pause);
        else if (State == GameState.Pause) SetState(GameState.Gameplay);
    }

    public void StartLevel(int level)
    {
        if(level < 0 || level >= levelCount)
        {
            return;
        }

        LoadScene(firstLevelSceneIndex + level);
    }

    public void RestartLevel()
    {
        LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public bool NextLevel()
    {
        if(CurrentLevel < 0 || CurrentLevel + 1 >= levelCount)
            return false;

        StartLevel(CurrentLevel + 1); 
        return true;
    }

    public void LoadMainMenu()
    {
        LoadScene(mainMenuSceneIndex);
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void LoadScene(int buildIndex)
    {
        if (buildIndex < 0 || buildIndex >= SceneManager.sceneCountInBuildSettings)
        {
            return;
        }

        Time.timeScale = 1f;
        SceneManager.LoadScene(buildIndex);
    }
}
