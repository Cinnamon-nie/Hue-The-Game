using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelLoading : MonoBehaviour
{
    public static LevelLoading Instance;

    [Header("UI")]
    public RectTransform blackCurtain;
    public RectTransform loadingSpinner; 

    [Header("Animation Settings")]
    public float slideDuration = 0.6f;  
    public float holdDuration = 1.8f;   
    public float spinnerSpeed = -240f; 

    private RectTransform canvasRect;
    private bool isLoading = false;

    void Awake()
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

        canvasRect = GetComponent<RectTransform>();

        if (blackCurtain != null) blackCurtain.gameObject.SetActive(false);
    }

    void Update()
    {
        if (isLoading && loadingSpinner != null && loadingSpinner.gameObject.activeInHierarchy)
        {
            loadingSpinner.Rotate(0f, 0f, spinnerSpeed * Time.unscaledDeltaTime);
        }
    }

    public void loadScene(string sceneName)
    {
        if (isLoading) return;
        StartCoroutine(loadSceneAnim(sceneName));
    }

    private IEnumerator loadSceneAnim(string sceneName)
    {
        isLoading = true;

        float screenHeight = canvasRect != null ? canvasRect.rect.height : 1080f;
        Vector2 topPos = new Vector2(0f, screenHeight);
        Vector2 centerPos = Vector2.zero;
        Vector2 bottomPos = new Vector2(0f, -screenHeight);

        blackCurtain.anchoredPosition = topPos;
        blackCurtain.gameObject.SetActive(true);

        yield return StartCoroutine(slideCurtain(topPos, centerPos, slideDuration));

        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName);
        operation.allowSceneActivation = false;

        float elapsed = 0f;
        while (elapsed < holdDuration || operation.progress < 0.9f)
        {
            elapsed += Time.unscaledDeltaTime;
            yield return null;
        }

        operation.allowSceneActivation = true;
        while (!operation.isDone)
        {
            yield return null;
        }

        yield return StartCoroutine(slideCurtain(centerPos, bottomPos, slideDuration));

        blackCurtain.gameObject.SetActive(false);
        isLoading = false;
    }

    private IEnumerator slideCurtain(Vector2 startPos, Vector2 endPos, float duration)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            float smoothT = Mathf.SmoothStep(0f, 1f, t);
            blackCurtain.anchoredPosition = Vector2.Lerp(startPos, endPos, smoothT);
            yield return null;
        }
        blackCurtain.anchoredPosition = endPos;
    }
}