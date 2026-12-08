using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class HUDController : MonoBehaviour
{
    [Header("Audio Settings UI")]
    public Slider masterSlider;
    public Slider musicSlider;
    public Slider sfxSlider;

    [Header("Booster Unlock Settings")]
    public int undoUnlockLevel = 8;
    public int stepUnlockLevel = 17;
    private GameObject undoBoosterGroup;
    private GameObject stepBoosterGroup;

    private const string UNDO_UNLOCKED_KEY = "Booster_Undo_Unlocked";
    private const string STEP_UNLOCKED_KEY = "Booster_Step_Unlocked";
    private TextMeshProUGUI levelText;
    private TextMeshProUGUI stepNumText;
    private GameObject dPad;
    private GameObject colorButton;

    private GameObject winPanel;
    private GameObject losePanel;
    private GameObject settingsPopup;

    private PlayerControl player;

    //auto find and bind so i dont have to do the same for 50 levels lol
    private void Awake()
    {
        levelText = FindComponentByPath<TextMeshProUGUI>("LevelText");
        stepNumText = FindComponentByPath<TextMeshProUGUI>("StepsCounter/StepNumText");
        dPad = FindObjectByPath("DPad");
        colorButton = FindObjectByPath("ColorButton");

        winPanel = FindObjectByPath("WinPanel");
        losePanel = FindObjectByPath("LosePanel");
        settingsPopup = FindObjectByPath("InLevel_SettingsPopup");
        undoBoosterGroup = FindObjectByPath("BoosterUndoBtn");
        stepBoosterGroup = FindObjectByPath("BoosterStepsBtn");

        BindButtonByPath("WinPanel/WinningBoard/nextLevelBtn", LoadNextLevel);
        BindButtonByPath("WinPanel/WinningBoard/homeButton", GoToHome);
        BindButtonByPath("WinPanel/WinningBoard/restartButton", RestartLevel);
        BindButtonByPath("WinPanel/WinningBoard/toLevelButton", GoToHome);

        BindButtonByPath("LosePanel/LosingBoard/restartBtn", RestartLevel);
        BindButtonByPath("LosePanel/LosingBoard/homeButton", GoToHome);
        BindButtonByPath("LosePanel/LosingBoard/shopBtn", GoToShop);
        BindButtonByPath("LosePanel/LosingBoard/toLevelButton", GoToHome);

        BindButtonByPath("SettingsBtn", OpenSettings);
        BindButtonByPath("InLevel_SettingsPopup/InLevel_SettingsPanel/CloseSettingsBtn", CloseSettings);
        BindButtonByPath("InLevel_SettingsPopup/InLevel_SettingsPanel/InLevelSettings_HomeBtn", GoToHome);
        BindButtonByPath("InLevel_SettingsPopup/InLevel_SettingsPanel/InLevelSettings_RestartBtn", RestartLevel);
    }

    private void Start()
    {
        if (levelText != null)
        {
            levelText.text = SceneManager.GetActiveScene().name.ToUpper();
        }

        if (winPanel != null) winPanel.SetActive(false);
        if (losePanel != null) losePanel.SetActive(false);
        if (settingsPopup != null) settingsPopup.SetActive(false);

        BindInLevelAudioSliders();

        UpdateBoosterVisibility();

        player = FindFirstObjectByType<PlayerControl>();
    }

    private void BindInLevelAudioSliders()
    {
        if (AudioManager.Instance == null) return;

        if (masterSlider != null)
        {
            masterSlider.onValueChanged.RemoveAllListeners();
            masterSlider.value = AudioManager.Instance.getMasterVol();
            masterSlider.onValueChanged.AddListener(AudioManager.Instance.setMasterVol);
        }

        if (musicSlider != null)
        {
            musicSlider.onValueChanged.RemoveAllListeners();
            musicSlider.value = AudioManager.Instance.getMusicVol();
            musicSlider.onValueChanged.AddListener(AudioManager.Instance.setMusicVol);
        }

        if (sfxSlider != null)
        {
            sfxSlider.onValueChanged.RemoveAllListeners();
            sfxSlider.value = AudioManager.Instance.getSFXVol();
            sfxSlider.onValueChanged.AddListener(AudioManager.Instance.setSFXVol);
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) && settingsPopup != null)
        {
            if (settingsPopup.activeSelf) CloseSettings();
            else OpenSettings();
        }
    }

    private GameObject FindObjectByPath(string path)
    {
        Transform tr = transform.Find(path);
        return tr != null ? tr.gameObject : null;
    }

    private T FindComponentByPath<T>(string path) where T : Component
    {
        Transform tr = transform.Find(path);
        return tr != null ? tr.GetComponent<T>() : null;
    }

    private void BindButtonByPath(string path, UnityEngine.Events.UnityAction action)
    {
        Button btn = FindComponentByPath<Button>(path);
        if (btn != null)
        {
            btn.onClick.RemoveAllListeners();
            btn.onClick.AddListener(action);
        }
        else
        {
            Debug.LogWarning($"[HUDController] button not found: {path}");
        }
    }

    public void UpdateStepText(int remainingSteps)
    {
        if (stepNumText != null)
        {
            stepNumText.text = remainingSteps.ToString();
        }
    }

    public void HideGameplayControls()
    {
        if (dPad != null) dPad.SetActive(false);
        if (colorButton != null) colorButton.SetActive(false);
    }

    public void ShowWinPanel()
    {
        HideGameplayControls();
        if (winPanel != null) winPanel.SetActive(true);
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.stopBGM();
            AudioManager.Instance.playWin();
        }
    }

    public void ShowLosePanel()
    {
        HideGameplayControls();
        if (losePanel != null) losePanel.SetActive(true);
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.stopBGM();
            AudioManager.Instance.playLose();
        }
    }

    public void OpenSettings()
    {
        if (settingsPopup == null) return;
        settingsPopup.SetActive(true);
        BindInLevelAudioSliders();
        if (player != null) player.SetPaused(true);
        if (AudioManager.Instance != null) AudioManager.Instance.playOpenPopup();
    }

    public void CloseSettings()
    {
        if (settingsPopup == null) return;
        settingsPopup.SetActive(false);
        if (player != null) player.SetPaused(false);
        if (AudioManager.Instance != null) AudioManager.Instance.playClosePopup();
    }

    public void RestartLevel()
    {
        LoadSceneWithTransition(SceneManager.GetActiveScene().name);
    }

    public void GoToHome()
    {
        LoadSceneWithTransition("MenuScene");
    }

    public void GoToShop()
    {
        PlayerPrefs.SetInt("OpenShopOnMenuLoad", 1);
        PlayerPrefs.Save();
        LoadSceneWithTransition("MenuScene");
    }

    public void LoadNextLevel()
    {
        int currentLevel = GetCurrentLevelNum();
        if (currentLevel > 0)
        {
            LoadSceneWithTransition("Level " + (currentLevel + 1));
        }
    }

    public int GetCurrentLevelNum()
    {
        string sceneName = SceneManager.GetActiveScene().name;
        string digits = Regex.Match(sceneName, @"\d+").Value;
        if (int.TryParse(digits, out int result))
        {
            return result;
        }
        return -1;
    }

    private void LoadSceneWithTransition(string sceneName)
    {
        if (LevelLoading.Instance != null)
        {
            LevelLoading.Instance.loadScene(sceneName);
        }
        else
        {
            SceneManager.LoadScene(sceneName);
        }
    }

    private void UpdateBoosterVisibility()
    {
        int currentLevel = GetCurrentLevelNum();
        if (currentLevel <= 0) return;

        bool wasUndoUnlocked = PlayerPrefs.GetInt(UNDO_UNLOCKED_KEY, 0) == 1;
        bool wasStepUnlocked = PlayerPrefs.GetInt(STEP_UNLOCKED_KEY, 0) == 1;

        bool isUndoUnlocked = wasUndoUnlocked || currentLevel >= undoUnlockLevel;
        bool isStepUnlocked = wasStepUnlocked || currentLevel >= stepUnlockLevel;

        bool grantedAnyBooster = false;

        if (isUndoUnlocked && !wasUndoUnlocked)
        {
            PlayerPrefs.SetInt(UNDO_UNLOCKED_KEY, 1);
            EconomyManager.addUndo(1);
            grantedAnyBooster = true;
        }

        if (isStepUnlocked && !wasStepUnlocked)
        {
            PlayerPrefs.SetInt(STEP_UNLOCKED_KEY, 1);
            EconomyManager.addStepsBooster(1);
            grantedAnyBooster = true;
        }

        if (grantedAnyBooster)
        {
            PlayerPrefs.Save();
            BoostersLogic boosterLogic = FindFirstObjectByType<BoostersLogic>();
            if (boosterLogic != null)
            {
                boosterLogic.refreshBoosterUI();
            }
        }

        if (undoBoosterGroup != null) undoBoosterGroup.SetActive(isUndoUnlocked);
        if (stepBoosterGroup != null) stepBoosterGroup.SetActive(isStepUnlocked);
    }
}