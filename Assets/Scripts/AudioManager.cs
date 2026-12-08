using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

public enum ButtonSoundType
{
    DefaultClick,
    SwitchPage,
    LevelClick,
    None
}

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Audio Mixer")]
    public AudioMixer mainMixer;
    public AudioMixerGroup musicGroup;
    public AudioMixerGroup sfxGroup;

    [Header("Background Music (BGM)")]
    public AudioClip menuBGM;
    public List<AudioClip> gameplayBGMList = new List<AudioClip>();

    [Header("UI & System SFX")]
    public AudioClip buttonClick;
    public AudioClip buttonHover;
    public AudioClip openPopup;
    public AudioClip closePopup;
    public AudioClip levelClick;
    public AudioClip switchPages;
    public AudioClip purchaseSuccess;
    public AudioClip whiteFlash;

    [Header("Gameplay & Player SFX")]
    public AudioClip playerFall;
    public AudioClip playerMove;
    public AudioClip moveBlocked;
    public AudioClip mixColor;
    public AudioClip paintBrush;
    public AudioClip getPaintShield;
    public AudioClip losePaintShield;
    public AudioClip lockUnlock;
    public AudioClip portalTeleport;
    public AudioClip undoBooster;
    public AudioClip stepsBooster;

    [Header("Win / Lose SFX")]
    public AudioClip playerFloatBeforeWin;
    public AudioClip win;
    public AudioClip lose;

    private AudioSource bgmSource;
    private AudioSource sfxSource;

    private bool isPlayingGameplayPlaylist = false;
    private int currentTrackIndex = -1;

    private const string MASTER_PREF = "MasterVolume";
    private const string MUSIC_PREF = "MusicVolume";
    private const string SFX_PREF = "SFXVolume";

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        bgmSource = gameObject.AddComponent<AudioSource>();
        bgmSource.outputAudioMixerGroup = musicGroup;
        bgmSource.playOnAwake = false;

        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.outputAudioMixerGroup = sfxGroup;
        sfxSource.playOnAwake = false;
    }

    private void Start()
    {
        applySavedVolumes();
        handleSceneMusic(SceneManager.GetActiveScene().name);
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void Update()
    {
        if (isPlayingGameplayPlaylist && gameplayBGMList.Count > 0 && !bgmSource.isPlaying && Application.isFocused)
        {
            playNextGameplayTrack();
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        handleSceneMusic(scene.name);
    }

    private void handleSceneMusic(string sceneName)
    {
        if (sceneName == "MenuScene")
        {
            isPlayingGameplayPlaylist = false;
            if (menuBGM != null && (bgmSource.clip != menuBGM || !bgmSource.isPlaying))
            {
                bgmSource.clip = menuBGM;
                bgmSource.loop = true;
                bgmSource.Play();
            }
        }
        else if (sceneName.StartsWith("Level"))
        {
            if (!isPlayingGameplayPlaylist)
            {
                isPlayingGameplayPlaylist = true;
                bgmSource.loop = false;
                playNextGameplayTrack();
            }
        }
    }

    private void playNextGameplayTrack()
    {
        if (gameplayBGMList == null || gameplayBGMList.Count == 0) return;

        int nextIndex = 0;
        if (gameplayBGMList.Count > 1)
        {
            do
            {
                nextIndex = Random.Range(0, gameplayBGMList.Count);
            } while (nextIndex == currentTrackIndex);
        }

        currentTrackIndex = nextIndex;
        AudioClip nextClip = gameplayBGMList[currentTrackIndex];
        if (nextClip != null)
        {
            bgmSource.clip = nextClip;
            bgmSource.loop = false;
            bgmSource.Play();
        }
    }

    public void applySavedVolumes()
    {
        setMasterVol(getMasterVol());
        setMusicVol(getMusicVol());
        setSFXVol(getSFXVol());
    }

    public float getMasterVol() => PlayerPrefs.GetFloat(MASTER_PREF, 1f);
    public float getMusicVol() => PlayerPrefs.GetFloat(MUSIC_PREF, 0.75f);
    public float getSFXVol() => PlayerPrefs.GetFloat(SFX_PREF, 1f);

    //volume control
    public void setMasterVol(float value)
    {
        value = Mathf.Clamp01(value);
        PlayerPrefs.SetFloat(MASTER_PREF, value);
        setMixerDecibel("MasterVolume", value);
    }

    public void setMusicVol(float value)
    {
        value = Mathf.Clamp01(value);
        PlayerPrefs.SetFloat(MUSIC_PREF, value);
        setMixerDecibel("MusicVolume", value);
    }

    public void setSFXVol(float value)
    {
        value = Mathf.Clamp01(value);
        PlayerPrefs.SetFloat(SFX_PREF, value);
        setMixerDecibel("SFXVolume", value);
    }

    private void setMixerDecibel(string exposedParam, float linearValue)
    {
        if (mainMixer == null) return;
        float dB = linearValue <= 0.0001f ? -80f : Mathf.Log10(linearValue) * 20f;
        mainMixer.SetFloat(exposedParam, dB);
    }

    public void stopBGM()
    {
        isPlayingGameplayPlaylist = false;
        if(bgmSource != null && bgmSource.isPlaying) bgmSource.Stop();
    }

    public void playSFX(AudioClip clip, float volumeScale = 1f)
    {
        if (clip != null && sfxSource != null)
        {
            sfxSource.PlayOneShot(clip, volumeScale);
        }
    }

    public void playButtonClick() => playSFX(buttonClick);
    public void playButtonHover() => playSFX(buttonHover, 0.5f);
    public void playOpenPopup() => playSFX(openPopup);
    public void playClosePopup() => playSFX(closePopup);
    public void playLevelClick() => playSFX(levelClick);
    public void playSwitchPages() => playSFX(switchPages);
    public void playPurchaseSuccess() => playSFX(purchaseSuccess);
    public void playWhiteFlash() => playSFX(whiteFlash);

    public void playPlayerFall() => playSFX(playerFall);
    public void playPlayerMove() => playSFX(playerMove);
    public void playMoveBlocked() => playSFX(moveBlocked);
    public void playMixColor() => playSFX(mixColor);
    public void playPaintBrush() => playSFX(paintBrush);
    public void playGetPaintShield() => playSFX(getPaintShield);
    public void playLosePaintShield() => playSFX(losePaintShield, 0.6f);
    public void playLockUnlock() => playSFX(lockUnlock);
    public void playPortalTeleport() => playSFX(portalTeleport, 0.6f);
    public void playUndoBooster() => playSFX(undoBooster);
    public void playStepsBooster() => playSFX(stepsBooster);

    public void playPlayerFloatBeforeWin() => playSFX(playerFloatBeforeWin);
    public void playWin() => playSFX(win);
    public void playLose() => playSFX(lose);
}
