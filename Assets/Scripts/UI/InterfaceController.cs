using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InterfaceController : MonoBehaviour
{
    [SerializeField] private Button startGameButton;
    [SerializeField] private Button levelSelectedButton;
    [SerializeField] private Button settingsButton;
    [SerializeField] private Button exitButton;
    [SerializeField] private Button shopButton;
    [SerializeField] private Button leaderBoardButton;
    [SerializeField] private Button pauseButton;
    
    [SerializeField] private GameObject selectLevelGO;
    [SerializeField] private GameObject menuGO;
    [SerializeField] private GameObject settingsGO;
    [SerializeField] private GameObject shopGO;
    [SerializeField] private LeaderBoardScreen leaderBoardScreen;
    [SerializeField] private PauseMenu pauseMenuScreen;
    [SerializeField] private FinishLevelMenu finishLevelMenu;

    [SerializeField] private TMP_Text scoreText;

    public Action OnMenuDisable;
    
    private GameManager gameManager;
    
    
    void Start()
    {
        startGameButton.onClick.AddListener(StartGame);
        levelSelectedButton.onClick.AddListener(ActivateSelectLevelScreen);
        settingsButton.onClick.AddListener(ActivateSettingsScreen);
        exitButton.onClick.AddListener(ExitGame);
        shopButton.onClick.AddListener(ActivateShopScreen);
        leaderBoardButton.onClick.AddListener(ActivateLeaderboardScreen);
        pauseButton.onClick.AddListener(ActivatePauseMenu);
        
        //FinishLevelMenu
        finishLevelMenu.OnMenuButtonTouched += ActivateMenuScreen;
        finishLevelMenu.OnNextLevelButtonTouched += gameManager.LoadNextLevel;
        
        //pauseMenu Button
        pauseMenuScreen.ContinueButtonPressed += StartGame;
        pauseMenuScreen.SettingsButtonPressed += ActivateSettingsScreen;
        pauseMenuScreen.MenuButtonPressed += ActivateMenuScreen;
        
        leaderBoardScreen.SetMenu(menuGO);
        
    }

    private void OnDestroy()
    {
        startGameButton.onClick.RemoveListener(StartGame);
        levelSelectedButton.onClick.RemoveListener(ActivateSelectLevelScreen);
        settingsButton.onClick.RemoveListener(ActivateSettingsScreen);
        exitButton.onClick.RemoveListener(ExitGame);
        shopButton.onClick.RemoveListener(ActivateShopScreen);
        leaderBoardButton.onClick.RemoveListener(ActivateLeaderboardScreen);
        pauseButton.onClick.RemoveListener(ActivatePauseMenu);
        
        //pauseMenu Button
        pauseMenuScreen.ContinueButtonPressed -= StartGame;
        pauseMenuScreen.SettingsButtonPressed -= ActivateSettingsScreen;
        pauseMenuScreen.MenuButtonPressed -= ActivateMenuScreen;
        
        //Finish level menu
        finishLevelMenu.OnMenuButtonTouched -= ActivateMenuScreen;
        finishLevelMenu.OnNextLevelButtonTouched -= gameManager.LoadNextLevel;
        
    }
    
    private void OnEnable()
    {
        menuGO.SetActive(true);
    }

    private void OnDisable()
    {
        OnMenuDisable?.Invoke();
    }
    
    private void ActivateMenuScreen()
    {
        gameManager.Reloadlevel();
    }
    
    public void ActivateFinishLevelScreen()
    {
        finishLevelMenu.gameObject.SetActive(true);
        menuGO.SetActive(false);
        pauseMenuScreen.gameObject.SetActive(false);
    }

    private void ActivatePauseMenu()
    {
        gameManager.TogglePauseGame();
        pauseMenuScreen.gameObject.SetActive(gameManager.IsGamePaused());
    }

    private void ActivateLeaderboardScreen()
    {
        leaderBoardScreen.Show();
    }

    private void StartGame()
    {
        gameManager.TogglePauseGame();
        this.menuGO.SetActive(false);
        this.pauseMenuScreen.gameObject.SetActive(false);
    }

    private void ActivateSelectLevelScreen()
    {
        selectLevelGO.SetActive(true);
        menuGO.SetActive(false);
    }

    private void ActivateSettingsScreen()
    {
        settingsGO.SetActive(true);
        menuGO.SetActive(false);
        pauseMenuScreen.gameObject.SetActive(false);
    }
    
    private void ActivateShopScreen()
    {
        shopGO.SetActive(true);
        menuGO.SetActive(false);
    }
    
    private void ExitGame()
    {
        Application.Quit();
    }
    
    public void UpdateScoreView(int newScore)
    {
        scoreText.text = newScore.ToString();
    }

    public void SetGameManager(GameManager gameManager)
    {
        this.gameManager = gameManager;
    }
}
