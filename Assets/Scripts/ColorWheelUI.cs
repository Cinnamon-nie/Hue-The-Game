using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class ColorWheelUI : MonoBehaviour
{
    [Header("UI")]
    public GameObject colorWheelPopup;
    public Button openWheelButton;
    public Button closeWheelButton;

    [Header("Wheel Containers")]
    public GameObject wheel1Cont;
    public GameObject wheel2Cont;
    public GameObject wheel3Cont;

    [Header("Player Current Color Indicator")]
    public Sprite playerIndicateSprite;
    public Vector2 indicatorSize = new Vector2(56f, 56f);

    [Header("Settings")]
    public int currentWheelLevel = 1;
    public GameColor goalColor = GameColor.Colorless;
    public float introDisplayDuration = 2f;

    [Header("Popup Animation")]
    public float openDuration = 0.25f;
    public float closeDuration = 0.18f;
    public float overshoot = 1.6f;

    private RectTransform popupRect;
    private CanvasGroup popupCanvasGroup;
    private Vector3 originalScale = Vector3.one;
    private Coroutine activeAnimCoroutine;

    private PlayerControl playerControl;
    private RectTransform playerIndicatorRect;
    private Image playerIndicatorImage;
    private Vector2 indicatorBaseAnchoredPos;
    private Vector3 indicatorBaseScale = Vector3.one;

    void Awake()
    {
        if (colorWheelPopup != null)
        {
            popupRect = colorWheelPopup.GetComponent<RectTransform>();
            originalScale = popupRect != null ? popupRect.localScale : colorWheelPopup.transform.localScale;

            popupCanvasGroup = colorWheelPopup.GetComponent<CanvasGroup>();
            if (popupCanvasGroup == null)
            {
                popupCanvasGroup = colorWheelPopup.AddComponent<CanvasGroup>();
            }
        }
    }

    void Start()
    {
        detectLevelSettings();
        createPlayerIndicator();

        if (openWheelButton != null) openWheelButton.onClick.AddListener(openColorPopup);
        if (closeWheelButton != null) closeWheelButton.onClick.AddListener(closeColorPopup);

        if (colorWheelPopup != null) colorWheelPopup.SetActive(false);
    }

    void Update()
    {
        if (colorWheelPopup != null && colorWheelPopup.activeSelf && playerIndicatorRect != null)
        {
            float bob = Mathf.Sin(Time.unscaledTime * 5.5f) * 6f;
            float squash = Mathf.Sin(Time.unscaledTime * 5.5f) * 0.05f;
            playerIndicatorRect.anchoredPosition = indicatorBaseAnchoredPos + new Vector2(0f, bob);
            playerIndicatorRect.localScale = new Vector3(
                indicatorBaseScale.x * (1f - squash),
                indicatorBaseScale.y * (1f + squash),
                1f
            );
        }
    }

    private void createPlayerIndicator()
    {
        if (playerIndicateSprite == null) return;

        GameObject indicatorObj = new GameObject("PlayerColorIndicator", typeof(RectTransform), typeof(Image));
        playerIndicatorRect = indicatorObj.GetComponent<RectTransform>();

        playerIndicatorImage = indicatorObj.GetComponent<Image>();
        playerIndicatorImage.sprite = playerIndicateSprite;
        playerIndicatorImage.preserveAspect = true;
        playerIndicatorImage.raycastTarget = false;
    }

    private void detectLevelSettings()
    {
        playerControl = FindFirstObjectByType<PlayerControl>();
        if (playerControl != null)
        {
            currentWheelLevel = playerControl.currentWheelLevel switch
            {
                ColorWheelLevel.Level1_RYB => 1,
                ColorWheelLevel.Level2_6Colors => 2,
                ColorWheelLevel.Level3_12Colors => 3,
                _ => 1
            };
        }

        TileController[] allTiles = FindObjectsByType<TileController>(FindObjectsSortMode.None);
        foreach (var tile in allTiles)
        {
            if (tile.tileType == TileType.Goal)
            {
                goalColor = tile.tileColor;
                break;
            }
        }
    }

    public void playIntroPopup()
    {
        if (colorWheelPopup == null || activeAnimCoroutine != null) return;
        activeAnimCoroutine = StartCoroutine(introPopup());
    }

    private IEnumerator introPopup()
    {
        if (AudioManager.Instance != null) AudioManager.Instance.playOpenPopup();
        openWheelwithCursor();
        yield return StartCoroutine(animatePopup(true));

        yield return new WaitForSeconds(introDisplayDuration);

        if (AudioManager.Instance != null) AudioManager.Instance.playClosePopup();
        yield return StartCoroutine(animatePopup(false));
        colorWheelPopup.SetActive(false);
        activeAnimCoroutine = null;
    }

    public void openColorPopup()
    {
        if (colorWheelPopup == null) return;

        if (activeAnimCoroutine != null)
        {
            StopCoroutine(activeAnimCoroutine);
            activeAnimCoroutine = null;
        }

        if (openWheelButton != null) openWheelButton.gameObject.SetActive(false);
        if (closeWheelButton != null) closeWheelButton.gameObject.SetActive(true);

        if (AudioManager.Instance != null) AudioManager.Instance.playOpenPopup();

        openWheelwithCursor();
        activeAnimCoroutine = StartCoroutine(openRoutine());
    }

    private IEnumerator openRoutine()
    {
        yield return StartCoroutine(animatePopup(true));
        activeAnimCoroutine = null;
    }

    public void closeColorPopup()
    {
        if (colorWheelPopup == null) return;

        if (activeAnimCoroutine != null)
        {
            StopCoroutine(activeAnimCoroutine);
            activeAnimCoroutine = null;
        }

        if (closeWheelButton != null) closeWheelButton.gameObject.SetActive(false);
        if (openWheelButton != null) openWheelButton.gameObject.SetActive(true);

        if (AudioManager.Instance != null) AudioManager.Instance.playClosePopup();

        activeAnimCoroutine = StartCoroutine(closeRoutine());
    }

    private IEnumerator closeRoutine()
    {
        yield return StartCoroutine(animatePopup(false));
        colorWheelPopup.SetActive(false);
        activeAnimCoroutine = null;
    }

    private IEnumerator animatePopup(bool opening)
    {
        float duration = opening ? openDuration : closeDuration;
        float elapsed = 0f;

        Vector3 startScale = opening ? originalScale * 0.4f : getPopupScale();
        Vector3 endScale = opening ? originalScale : originalScale * 0.4f;
        float startAlpha = opening ? 0f : popupCanvasGroup.alpha;
        float endAlpha = opening ? 1f : 0f;

        if (opening)
        {
            setPopupScale(startScale);
            popupCanvasGroup.alpha = 0f;
        }

        while (elapsed < duration)
        {
            elapsed += Mathf.Min(Time.unscaledDeltaTime, 0.05f);
            float t = Mathf.Clamp01(elapsed / duration);

            float easedT;
            if (opening)
            {
                float c1 = overshoot;
                float c3 = c1 + 1f;
                easedT = 1f + c3 * Mathf.Pow(t - 1f, 3f) + c1 * Mathf.Pow(t - 1f, 2f);
            }
            else
            {
                easedT = t * t;
            }

            setPopupScale(Vector3.LerpUnclamped(startScale, endScale, easedT));
            popupCanvasGroup.alpha = Mathf.Lerp(startAlpha, endAlpha, t);

            yield return null;
        }

        setPopupScale(endScale);
        popupCanvasGroup.alpha = endAlpha;
    }

    private Vector3 getPopupScale()
    {
        return popupRect != null ? popupRect.localScale : colorWheelPopup.transform.localScale;
    }

    private void setPopupScale(Vector3 scale)
    {
        if (popupRect != null) popupRect.localScale = scale;
        else colorWheelPopup.transform.localScale = scale;
    }

    private void openWheelwithCursor()
    {
        colorWheelPopup.SetActive(true);

        if (wheel1Cont != null) wheel1Cont.SetActive(currentWheelLevel == 1);
        if (wheel2Cont != null) wheel2Cont.SetActive(currentWheelLevel == 2);
        if (wheel3Cont != null) wheel3Cont.SetActive(currentWheelLevel == 3);

        GameObject activeWheel = currentWheelLevel switch
        {
            1 => wheel1Cont,
            2 => wheel2Cont,
            3 => wheel3Cont,
            _ => wheel1Cont
        };

        updateCursor(activeWheel);
        updatePlayerColorIndicator(activeWheel);
    }

    private void updateCursor(GameObject activeWheel)
    {
        if (activeWheel == null) return;

        string cursorName = $"Cursor{currentWheelLevel}_{goalColor}";

        foreach (Transform child in activeWheel.transform)
        {
            if (!child.name.StartsWith("Cursor")) continue;

            bool isTarget = (child.name == cursorName);
            child.gameObject.SetActive(isTarget);
        }
    }

    private void updatePlayerColorIndicator(GameObject activeWheel)
    {
        if (playerIndicatorRect == null || activeWheel == null) return;
        if (playerControl == null) playerControl = FindFirstObjectByType<PlayerControl>();
        if (playerControl == null) return;

        playerIndicatorRect.SetParent(activeWheel.transform, false);
        playerIndicatorRect.SetAsLastSibling();

        GameColor pColor = playerControl.currentColor;
        playerIndicatorImage.color = ColorLogic.GetColorValue(pColor);

        string targetMarkerName = (pColor == GameColor.Colorless)
            ? $"Cursor{currentWheelLevel}_Player_Colorless"
            : $"Cursor{currentWheelLevel}_{pColor}";

        Transform marker = findChildTrimmed(activeWheel.transform, targetMarkerName);
        if (marker != null && marker is RectTransform markerRect)
        {
            indicatorBaseAnchoredPos = markerRect.anchoredPosition;
            playerIndicatorRect.sizeDelta = markerRect.sizeDelta;
            indicatorBaseScale = markerRect.localScale;

            if (pColor != GameColor.Colorless && pColor == goalColor)
            {
                indicatorBaseAnchoredPos *= 1.18f;
            }
        }
        else
        {
            indicatorBaseAnchoredPos = Vector2.zero;
            playerIndicatorRect.sizeDelta = indicatorSize;
            indicatorBaseScale = Vector3.one;
        }

        playerIndicatorRect.anchoredPosition = indicatorBaseAnchoredPos;
        playerIndicatorRect.localScale = indicatorBaseScale;
    }

    private Transform findChildTrimmed(Transform parent, string targetName)
    {
        foreach (Transform child in parent)
        {
            if (child.name.Trim() == targetName) return child;
        }
        return null;
    }
}