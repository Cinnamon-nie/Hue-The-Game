using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class ButtonHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    [Header("Hover Effect")]
    public float hoverBaseScale = 1.06f;          
    public float pulseAmplitude = 0.025f;    
    public float pulseSpeed = 3.8f;          
    public Vector2 hoverOffset = new Vector2(0f, 4f);
    public Color hoverTint = new Color(0.92f, 0.92f, 0.92f, 1f);

    [Header("Click & Transition")]
    public float pressScale = 0.94f;
    public Vector2 pressOffset = new Vector2(0f, -3f);
    public float transitionSpeed = 18f;

    [Header("Audio")]
    public bool playHoverSound = true;
    public ButtonSoundType clickSoundType = ButtonSoundType.DefaultClick;

    private RectTransform rectTransform;
    private Image buttonImage;
    private Button button;

    private Vector2 originalPos;
    private Vector3 originalScale;
    private Color originalColor;

    private bool isHovered = false;
    private bool isPressed = false;
    private float hoverTimer = 0f;

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        buttonImage = GetComponent<Image>();
        button = GetComponent<Button>();

        originalPos = rectTransform.anchoredPosition;
        originalScale = rectTransform.localScale;
        if (buttonImage != null) originalColor = buttonImage.color;
    }

    void OnDisable()
    {
        isHovered = false;
        isPressed = false;
        hoverTimer = 0f;

        if (rectTransform != null)
        {
            rectTransform.anchoredPosition = originalPos;
            rectTransform.localScale = originalScale;
        }
        if (buttonImage != null && (button == null || button.interactable))
        {
            buttonImage.color = originalColor;
        }
    }

    void Update()
    {
        if (rectTransform == null) return;

        if (button != null && !button.interactable)
        {
            isHovered = false;
            isPressed = false;
            rectTransform.localScale = Vector3.Lerp(rectTransform.localScale, originalScale, Time.unscaledDeltaTime * transitionSpeed);
            rectTransform.anchoredPosition = Vector2.Lerp(rectTransform.anchoredPosition, originalPos, Time.unscaledDeltaTime * transitionSpeed);
            return;
        }

        Vector3 targetScale = originalScale;
        Vector2 targetPos = originalPos;
        Color targetColor = originalColor;

        if (isPressed)
        {
            targetScale = originalScale * pressScale;
            targetPos = originalPos + pressOffset;
            targetColor = hoverTint;
        }
        else if (isHovered)
        {
            hoverTimer += Time.unscaledDeltaTime * pulseSpeed;
            float pulse = Mathf.Sin(hoverTimer) * pulseAmplitude;

            targetScale = originalScale * (hoverBaseScale + pulse);
            targetPos = originalPos + hoverOffset;
            targetColor = hoverTint;
        }

        rectTransform.localScale = Vector3.Lerp(rectTransform.localScale, targetScale, Time.unscaledDeltaTime * transitionSpeed);
        rectTransform.anchoredPosition = Vector2.Lerp(rectTransform.anchoredPosition, targetPos, Time.unscaledDeltaTime * transitionSpeed);

        if (buttonImage != null)
        {
            buttonImage.color = Color.Lerp(buttonImage.color, targetColor, Time.unscaledDeltaTime * transitionSpeed);
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (button != null && !button.interactable) return;
        isHovered = true;
        hoverTimer = 0f;

        if (playHoverSound && AudioManager.Instance != null)
        {
            AudioManager.Instance.playButtonHover();
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isHovered = false;
        isPressed = false;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (button != null && !button.interactable) return;
        isPressed = true;

        PlayClickSound();
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        isPressed = false;
    }

    private void PlayClickSound()
    {
        if (AudioManager.Instance == null) return;

        switch (clickSoundType)
        {
            case ButtonSoundType.DefaultClick:
                AudioManager.Instance.playButtonClick();
                break;
            case ButtonSoundType.SwitchPage:
                AudioManager.Instance.playSwitchPages();
                break;
            case ButtonSoundType.LevelClick:
                AudioManager.Instance.playLevelClick();
                break;
            case ButtonSoundType.None:
                break;
        }
    }
}