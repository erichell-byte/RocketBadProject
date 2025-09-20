using DefaultNamespace;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [SerializeField] private GameObject menu;
    [SerializeField] public GameData savedData;
    [SerializeField] private InterfaceController interfaceController;
    [SerializeField] private SettingsScreen settings;
    [SerializeField] private SoundManager soundManager;
    [SerializeField] private RocketController rocketController;
    [SerializeField] private HitPointView hitPointView;

    [SerializeField] private Camera orthographicCamera;
    [SerializeField] private Camera perspectiveCamera;
    
    [SerializeField] private Transform skinRoot;

    [SerializeField] private BadThingsDetectorComponent _rocketBadThingsDetectorComponent;

    public static GameManager instance;

    private bool isGamePaused = false;
    private bool isCameraPerspective;
    private float hitPoint = 100f;

    private void Awake()
    {
        if (instance == null)
            instance = this;

        GetSavedData();
        Initialize();
        
        interfaceController.SetGameManager(this);
    }

    private void Initialize()
    {
        settings.OnCameraChanged += ChangeActiveCamera;
        settings.OnSoundSwitch += SwitchSound;
        _rocketBadThingsDetectorComponent.OnCollect += IncreaseScore;
        rocketController.OnRocketStartLaunch += OnStartLaunch;
        rocketController.OnRocketStopLaunch += OnStopLaunch;
        interfaceController.OnMenuDisable += OnMenuDisable;
        _rocketBadThingsDetectorComponent.OnEnemyTouched += UpdateHitPoint;
        _rocketBadThingsDetectorComponent.OnBadWallTouched += Reloadlevel;
        _rocketBadThingsDetectorComponent.OnFinishTouched += FinishLevelHandler;
        
        orthographicCamera.gameObject.SetActive(!isCameraPerspective);
        perspectiveCamera.gameObject.SetActive(isCameraPerspective);
        
        isGamePaused = true;
    }
    
    private void OnDestroy()
    {
        settings.OnCameraChanged -= ChangeActiveCamera;
        settings.OnSoundSwitch -= SwitchSound;
        _rocketBadThingsDetectorComponent.OnCollect -= IncreaseScore;
        rocketController.OnRocketStartLaunch -= OnStartLaunch;
        rocketController.OnRocketStopLaunch -= OnStopLaunch;
        _rocketBadThingsDetectorComponent.OnEnemyTouched -= UpdateHitPoint;
        _rocketBadThingsDetectorComponent.OnBadWallTouched -= Reloadlevel;
        _rocketBadThingsDetectorComponent.OnFinishTouched -= FinishLevelHandler;
    }
    
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            TogglePauseGame();
            menu.SetActive(isGamePaused);
        }
    }

    public void TogglePauseGame()
    {
        isGamePaused = !isGamePaused;
        Time.timeScale = isGamePaused ? 0 : 1;
    }

    public bool IsGamePaused()
    {
        return isGamePaused;
    }
    
    private void FinishLevelHandler()
    {
        interfaceController.ActivateFinishLevelScreen();
        TogglePauseGame();
    }
    
    private void OnMenuDisable()
    {
        TogglePauseGame();
    }

    private void OnStopLaunch()
    {
        if (isGamePaused) return;
        soundManager.StopMusic();
    }

    private void OnStartLaunch()
    {
        if (isGamePaused) return;
        soundManager.PlayRocketLaunch();
    }
    
    private void UpdateHitPoint()
    {
        hitPoint -= 25f;
        hitPointView.UpdateProgress(hitPoint);
        if (hitPoint <= 0)
            Reloadlevel();

    }
    public void Reloadlevel()
    {
        int currentLevelIndex = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(currentLevelIndex); 
    }

    private void UpdateScoreView()
    {
        interfaceController.UpdateScoreView(savedData.score);
    }

    public bool TryBuySkin(int indexToBuy)
    {
        if (indexToBuy <= savedData.skins.Count && indexToBuy != savedData.currentSkinIndex)
        {
            foreach (var skinData in savedData.skins)
            {
                if (skinData.index == indexToBuy)
                {
                    if (skinData.isMy)
                    {
                        savedData.currentSkinIndex = indexToBuy;
                        ActivateSkin(indexToBuy);
                        return true;
                    }
                    if (TryToDecreaseScore(skinData.cost))
                    {
                        savedData.currentSkinIndex = indexToBuy;
                        skinData.isMy = true;
                        ActivateSkin(indexToBuy);
                        return true;
                    }
                }
            }
        }
        return false;
    }

    private void ActivateSkin(int index)
    {
        foreach (Transform skin in skinRoot)
        {
            skin.gameObject.SetActive(false);
        }

        skinRoot.GetChild(index).gameObject.SetActive(true);
    }

    public bool TryToDecreaseScore(int cost)
    {
        if (cost <= savedData.score)
        {
            savedData.score -= cost;
            UpdateScoreView();
            return true;
        }

        return false;
    }

    private void IncreaseScore()
    {
        savedData.score++;
        UpdateScoreView();
    }
    
    private void ChangeActiveCamera()
    {
        isCameraPerspective = !isCameraPerspective;
        
        orthographicCamera.gameObject.SetActive(!isCameraPerspective);
        perspectiveCamera.gameObject.SetActive(isCameraPerspective);
        
        savedData.gameOrientationIsPerspective = isCameraPerspective;
    }

    
    private void SwitchSound()
    {
        soundManager.SwitchSoundMode();
        savedData.soundIsOff = soundManager.IsSoundOff();
    }
    
    private void GetSavedData()
    {
        soundManager.SetSoundVolume(savedData.soundIsOff);
        isCameraPerspective = savedData.gameOrientationIsPerspective;
        UpdateScoreView();
        ActivateSkin(savedData.currentSkinIndex);
    }
    
    public void LoadNextLevel()
    {
        int currentLevelIndex = SceneManager.GetActiveScene().buildIndex;
        if (currentLevelIndex + 1 == SceneManager.sceneCountInBuildSettings)
        {
            currentLevelIndex = -1;
        }
        SceneManager.LoadScene(currentLevelIndex + 1); 
    }
}
