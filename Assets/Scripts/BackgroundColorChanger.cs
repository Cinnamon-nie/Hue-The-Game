using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class BackgroundColorChanger : MonoBehaviour
{
    public float transitionSpeed = 4f;
    [Range(0.05f, 0.5f)]
    public float tintStrength = 0.2f;

    private SpriteRenderer sr;
    private Color targetColor = Color.white;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        targetColor = Color.white;
    }

    void Update()
    {
        if(sr == null) return;

        if(sr.color != targetColor)
        {
            sr.color = Color.Lerp(sr.color, targetColor, Time.deltaTime * transitionSpeed);
        }
    }

    public void setBackgroundColor(GameColor gameColor)
    {
        if(gameColor == GameColor.Colorless)
        {
            targetColor = Color.white;
            return;
        }

        Color rawColor = ColorLogic.GetColorValue(gameColor);

        Color.RGBToHSV(rawColor, out float h, out float s, out _);
        Color brightHue = Color.HSVToRGB(h,s,1f);

        targetColor = Color.Lerp(Color.white, brightHue, tintStrength);
        targetColor.a = 1f;
    }
}
