using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public enum GameState
{
    MainMenu,
    Starting,
    Gameplay,
    Paused,
    GameOver,
    Victory
}


public class GameManager : MonoBehaviour
{

    public static GameManager Instance { get; private set; }
    public GameState CurrentState { get; private set; }

    // to notify other systems when the state changes
    public static event Action<GameState> OnStateChanged;
    [SerializeField] private bool isMainMenu;

    [SerializeField] private UIManager _uIManager;


    private void OnEnable()
    {
        _uIManager.RetryLevel += RestartLevel;

        EnemyBrain.MonsterAttackTrigger += HandleGameOver;
        GameInputController.OnPauseInput += HandlePause;

        TimerSystem.TimerExpired += HandleVictory;

    }

    private void OnDisable()
    {
        _uIManager.RetryLevel -= RestartLevel;


        EnemyBrain.MonsterAttackTrigger -= HandleGameOver;
        GameInputController.OnPauseInput -= HandlePause;

        TimerSystem.TimerExpired -= HandleVictory;



    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        //DontDestroyOnLoad(gameObject);

    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (isMainMenu)
        {
            UpdateState(GameState.MainMenu);
        }
        else
        {
            UpdateState(GameState.Gameplay);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void UpdateState(GameState newState)
    {
        CurrentState = newState;

        switch (CurrentState)
        {
            case (GameState.MainMenu):
                HandleInitialize();
                break;
            case (GameState.Starting):
                ResumePlayerInput();
                break;
            case (GameState.Gameplay):
                ResumePlayerInput();
                Time.timeScale = 1f;
                break;
            case (GameState.Paused):
                PausePlayerInput();

                Time.timeScale = 0f;
                break;
            case (GameState.GameOver):
                Time.timeScale = 0f;
                break;
            case (GameState.Victory):
                Time.timeScale = 0f;
                break;
        }
        // broadcast the change to listening scripts
        OnStateChanged?.Invoke(newState);
    }


    private void HandleInitialize()
    {
        Time.timeScale = 1f;
    }

    private void HandleVictory()
    {
        UpdateState(GameState.Victory);
        PausePlayerInput();
    }

    private void HandleGameOver()
    {
        UpdateState(GameState.GameOver);
        PausePlayerInput();
    }

    private void HandlePause()
    {
        if (CurrentState == GameState.Paused)
            UpdateState(GameState.Gameplay);
        else if (CurrentState == GameState.Gameplay)
            UpdateState(GameState.Paused);

    }

    private void PausePlayerInput()
    {
        GameEvents.SetGameplayEnabled(false); // Gameplay paused
    }

    private void ResumePlayerInput()
    {
        GameEvents.SetGameplayEnabled(true); // Gameplay continue
    }

    /// <summary>
    /// Description:
    /// Loads a level according to the name provided
    /// Input:
    /// string levelToLoadName
    /// Returns:
    /// void (no return)
    /// </summary>
    /// <param name="levelToLoadName">The name of the level to load</param>
    public void LoadLevelByName(string levelToLoadName)
    {
        Time.timeScale = 1;

        UpdateState(GameState.Gameplay);

        SceneManager.LoadScene(levelToLoadName);
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;

        UpdateState(GameState.Gameplay);

        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void ResumeLevel()
    {
        Time.timeScale = 1f;

        UpdateState(GameState.Gameplay);
    }

    public void OnApplicationQuit()
    {
        Application.Quit();
    }
}
