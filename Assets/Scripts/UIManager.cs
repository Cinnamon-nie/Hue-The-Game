using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    [Header("Panels")]
    public GameObject mainMenuPanel;
    public GameObject settingsPopup;
    public GameObject levelSelectionPanel;
    public GameObject resetDataPanel;
    public ShopManager shopManager;

    [Header("Audio Settings UI")]
    public Slider masterSlider;
    public Slider musicSlider;
    public Slider sfxSlider;

    [Header("Level Selection Pages")]
    public GameObject page1;
    public GameObject page2;
    public Button nextBtn;
    public Button backBtn;

    [Header("Level Buttons Container")]
    public Transform page1ButtonsContainer;
    public Transform page2ButtonsContainer;

    private int currentPage = 1;

    void Start()
    {
        BindMenuAudioSliders();

        if (shopManager != null && shopManager.gameObject.activeSelf)
        {
            if (mainMenuPanel != null) mainMenuPanel.SetActive(false);
            if (settingsPopup != null) settingsPopup.SetActive(false);
            if (levelSelectionPanel != null) levelSelectionPanel.SetActive(false);
            return;
        }

        showMainMenu();
    }

    private void BindMenuAudioSliders()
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

    public void showMainMenu()
    {
        if(mainMenuPanel != null) mainMenuPanel.SetActive(true);
        if(settingsPopup != null) settingsPopup.SetActive(false);
        if(levelSelectionPanel != null) levelSelectionPanel.SetActive(false);
    }

    public void openLevelSelect()
    {
        if(mainMenuPanel != null) mainMenuPanel.SetActive(false);
        if(settingsPopup != null) settingsPopup.SetActive(false);
        if(levelSelectionPanel != null) levelSelectionPanel.SetActive(true);
        openPage1();
        updateLevelButtonsStatus();
    }

    public void openSettings()
    {
        if(settingsPopup != null)
        {
            settingsPopup.SetActive(true);
            BindMenuAudioSliders();
            if (AudioManager.Instance != null) AudioManager.Instance.playOpenPopup();
        }
    }

    public void closeSettings()
    {
        if(settingsPopup != null)
        {
            settingsPopup.SetActive(false);
            if (AudioManager.Instance != null) AudioManager.Instance.playClosePopup();
        }
    }

    public void openDataReset()
    {
        if(resetDataPanel != null)
        {
            resetDataPanel.SetActive(true);
            if (AudioManager.Instance != null) AudioManager.Instance.playOpenPopup();
        }
    }

    public void closeDataReset()
    {
        if(resetDataPanel != null)
        {
            resetDataPanel.SetActive(false);
            if (AudioManager.Instance != null) AudioManager.Instance.playClosePopup();
        }
    }

    public void ResetData()
    {
        PlayerPrefs.SetInt("UnlockedLevel", 1);
        EconomyManager.resetData();
        PlayerPrefs.Save();

        updateLevelButtonsStatus();
        Debug.Log("Data reset complete");
        closeDataReset();
    }

    public void openPage1()
    {
        currentPage = 1;
        if(page1 != null) page1.SetActive(true);
        if(page2 != null) page2.SetActive(false);
        if(nextBtn != null) nextBtn.gameObject.SetActive(true);
    }

    public void openPage2()
    {
        currentPage = 2;
        if(page1 != null) page1.SetActive(false);
        if(page2 != null) page2.SetActive(true);
        if(nextBtn != null) nextBtn.gameObject.SetActive(false);
    }

    public void onLevelSelectionBack()
    {
        if(currentPage == 2)
        {
            openPage1();
        } else showMainMenu();
    }

    public void onLevelSelectionNext()
    {
        if(currentPage == 1) openPage2();
    }

    public void updateLevelButtonsStatus()
    {
        int unlockedLevel = PlayerPrefs.GetInt("UnlockedLevel", 1);

        if(page1ButtonsContainer != null)
        {
            setupButtonsInContainer(page1ButtonsContainer, unlockedLevel);
        }

        if(page2ButtonsContainer != null)
        {
            setupButtonsInContainer(page2ButtonsContainer, unlockedLevel);
        }
    }

    private void setupButtonsInContainer(Transform container, int unlockedLevel)
    {
        Button[] btns = container.GetComponentsInChildren<Button>(true);

        foreach(Button btn in btns)
        {
            if(btn == nextBtn || btn == backBtn) continue;

            int levelIndex = getLevelNum(btn.gameObject.name);
            if(levelIndex <= 0) continue;

            if(levelIndex <= unlockedLevel)
            {
                btn.interactable = true;
                btn.image.color = Color.white;
                btn.onClick.RemoveAllListeners();

                int lvlToLoad = levelIndex;
                btn.onClick.AddListener(() => loadLevel(lvlToLoad));
            }
            else
            {
                btn.interactable = false;
                btn.image.color = new Color(0.3f, 0.3f, 0.3f, 1f);
            }
        }
    }

    private int getLevelNum(string gameObjName)
    {
        string digits = System.Text.RegularExpressions.Regex.Match(gameObjName, @"\d+").Value;
        if(int.TryParse(digits, out int result))
        {
            return result;
        }
        return -1;
    }

    public void loadLevel(int levelNum)
    {
        Debug.Log("Opening level " + levelNum);
        string sceneName = "Level " + levelNum;

        if(LevelLoading.Instance != null)
        {
            LevelLoading.Instance.loadScene(sceneName);
        }
        else
        {
            SceneManager.LoadScene(sceneName);
        }
    }
}