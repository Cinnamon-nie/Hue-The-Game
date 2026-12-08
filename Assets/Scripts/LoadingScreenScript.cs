using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class LoadingScreenScript : MonoBehaviour
{   
    public static bool hasLoaded = false;

    [Header("UI")]
    public GameObject loadingScreen;
    public CanvasGroup logo;
    public Image whiteFlash;
    public GameObject mainMenu;
    public ShopManager shopManager;

    [Header("Settings")]
    public float initDelay = 1f;
    public float logoHold = 1f;
    public float afterFadeDelay = 1f;
    public float fadeInDuration = 0.6f;
    public float fadeOutDuration = 0.8f;
    public float flashDuration = 0.12f;

    void Awake()
    {
        bool openShop = PlayerPrefs.GetInt("OpenShopOnMenuLoad", 0) == 1;

        if (hasLoaded || openShop)
        {
            hasLoaded = true;

            if (loadingScreen != null) loadingScreen.SetActive(false);
            if (whiteFlash != null) whiteFlash.gameObject.SetActive(false);

            if (openShop)
            {
                PlayerPrefs.DeleteKey("OpenShopOnMenuLoad");
                PlayerPrefs.Save();
                if (shopManager != null) shopManager.openShop();
            }
            else if (mainMenu != null)
            {
                mainMenu.SetActive(true);
            }

            enabled = false;
            return;
        }
        
        hasLoaded = true;
    }

    void Start()
    {
        StartCoroutine(playIntro());
    }

    private IEnumerator playIntro()
    {
        if(whiteFlash != null) whiteFlash.gameObject.SetActive(true);
        if(loadingScreen != null) loadingScreen.SetActive(true);
        if(mainMenu != null) mainMenu.SetActive(false);
        if(logo != null) logo.alpha = 0f;
        setFlashAlpha(0f);

        yield return new WaitForSeconds(initDelay);

        yield return StartCoroutine(fadeLogo(0f, 1f, fadeInDuration));

        yield return new WaitForSeconds(logoHold);

        yield return StartCoroutine(fadeLogo(1f, 0f, fadeOutDuration));

        yield return new WaitForSeconds(afterFadeDelay);

        if (AudioManager.Instance != null) AudioManager.Instance.playWhiteFlash();

        setFlashAlpha(1f);
        yield return new WaitForSeconds(flashDuration);
        setFlashAlpha(0f);
        yield return new WaitForSeconds(flashDuration * 0.7f);

        setFlashAlpha(1f);
        if(loadingScreen != null) loadingScreen.SetActive(false);
        if(mainMenu != null) mainMenu.SetActive(true);
        yield return new WaitForSeconds(flashDuration);

        setFlashAlpha(0f);
        if(whiteFlash != null) whiteFlash.gameObject.SetActive(false);
    }

    private IEnumerator fadeLogo(float startAlpha, float endAlpha, float duration)
    {
        if (logo == null) yield break;

        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            logo.alpha = Mathf.SmoothStep(startAlpha, endAlpha, t);
            yield return null;
        }
        logo.alpha = endAlpha;
    }

    private void setFlashAlpha(float alpha)
    {
        if(whiteFlash == null) return;
        Color c = whiteFlash.color;
        c.a = alpha;
        whiteFlash.color = c;
    }
}