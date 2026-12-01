using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class UIManager : MonoBehaviour
{
    //public static UIManager Instance { get; private set; }

    public event Action RetryLevel;

    [Header("Menu UI Pages")]
    [Tooltip("The pages (Panels) managed by the UI Manager")]
    public List<UIPage> menuPages;

    [Header("Gameplay UI Pages")]
    [Tooltip("HUD and other persistent UI elements during gameplay")]
    public List<UIPage> gameplayPages;

    [Header("State Tracking")]
    [Tooltip("The index of the active page in the UI")]
    public int currentMenuPage = -1;
    [Tooltip("The page (by index) switched to when the UI Manager starts up")]
    public int defaultPage = 0;
    [Tooltip("Add a lastPageIndex to remember what page was open before pausing")]
    public int pauseMenuPageIndex = 1;
    public int lastMenuPageIndex = -1;
    public int victoryMenuPageIndex = 0;
    public int gameOverMenuPageIndex = 0;


    [Header("Pause Settings")]
    [Tooltip("The index of the pause page in the pages list")]
    public int pausePageIndex = 1;

    [Tooltip("Whether or not to allow pausing")]
    public bool allowPause = true;

    public bool isPaused = false;

    //[SerializeField] private InputManager inputManager;
    [SerializeField] private EventSystem eventSystem;

    private void Start()
    {
        SetUpInputManager();
        SetUpEventSystem();
        //InitilizeFirstPage();
    }

    private void Update()
    {
        //CheckPauseInput();
    }

    private void OnEnable()
    {
        GameManager.OnStateChanged += HandleGameStateChanged;

    }

    private void OnDisable()
    {
        GameManager.OnStateChanged -= HandleGameStateChanged;
    }

    //private void Awake()
    //{
    //    if (Instance != null && Instance != this)
    //    {
    //        Destroy(gameObject);
    //        return;
    //    }

    //    Instance = this;
    //    DontDestroyOnLoad(gameObject);
    //}

    private void HandleGameStateChanged(GameState state)
    {
        switch (state)
        {

            case GameState.Paused:
                GoToMenuPage(pauseMenuPageIndex);
                break;

            case GameState.Gameplay:
                SetActiveAllMenuPages(false); // Keep gameplay UI untouched
                break;

            case GameState.GameOver:
                GoToMenuPage(gameOverMenuPageIndex);
                break;

            case GameState.Victory:
                GoToMenuPage(victoryMenuPageIndex);
                break;
        }
    }


    private void SetUpEventSystem()
    {
        //eventSystem = Object.FindObjectsByType<EventSystem>(FindObjectsSortMode.None).FirstOrDefault();
        if (eventSystem == null)
        {
            Debug.LogWarning("No EventSystem found. Add one via UI -> EventSystem.");
        }
    }

    private void SetUpInputManager()
    {
        //if (inputManager == null)
        //{
        //    inputManager = InputManager.instance;
        //}

        //if (inputManager == null)
        //{
        //    Debug.LogWarning("InputManager not found. Pausing will not work.");
        //}
    }

    private void InitilizeFirstPage()
    {
        GoToMenuPage(defaultPage);
    }

    public void GoToPageByName(string pageName)
    {
        UIPage page = menuPages.Find(item => item.name == pageName);
        int pageIndex = menuPages.IndexOf(page);
        GoToMenuPage(pageIndex);
    }

    public void SetActiveAllPages(bool activated)
    {
        foreach (UIPage page in menuPages)
        {
            if (page != null)
                page.gameObject.SetActive(activated);
        }
    }

    // ------------------ MENU UI ------------------
    public void GoToMenuPage(int pageIndex)
    {
        if (pageIndex < menuPages.Count && menuPages[pageIndex] != null)
        {
            SetActiveAllMenuPages(false);
            menuPages[pageIndex].gameObject.SetActive(true);
            menuPages[pageIndex].SetSelectedUIToDefault();
            lastMenuPageIndex = currentMenuPage;
            currentMenuPage = pageIndex;
        }
    }

    public void SetActiveAllMenuPages(bool activated)
    {
        foreach (UIPage page in menuPages)
        {
            if (page != null)
                page.gameObject.SetActive(activated);
        }
    }

    // ------------------ GAMEPLAY UI ------------------
    public void SetActiveAllGameplayPages(bool activated)
    {
        foreach (UIPage page in gameplayPages)
        {
            if (page != null)
                page.gameObject.SetActive(activated);
        }
    }

    public void RestartLevel()
    {
        //GameManager.instance.RestartLevel();
        RetryLevel?.Invoke();
    }

}
