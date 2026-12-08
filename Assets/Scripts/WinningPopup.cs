using System.Collections;
using UnityEngine;

public class WinningPopup : MonoBehaviour
{
    [Header("Popup Animation")]
    public float popupDuration = 0.5f;  
    public float overshoot = 1.7f;

    private RectTransform rt;
    private Vector3 targetScale;

    void Awake()
    {
        rt = GetComponent<RectTransform>();
        targetScale = rt != null ? rt.localScale : transform.localScale;
    }

    void OnEnable()
    {
        StopAllCoroutines();
        StartCoroutine(scaleAnim());
    }

    private IEnumerator scaleAnim()
    {
        setScale(Vector3.zero);

        float elapsed = 0f;
        while (elapsed < popupDuration)
        {
            elapsed += Mathf.Min(Time.unscaledDeltaTime, 0.05f);
            float t = Mathf.Clamp01(elapsed / popupDuration);

            float c1 = overshoot;
            float c3 = c1 + 1f;
            float easedT = 1f + c3 * Mathf.Pow(t - 1f, 3f) + c1 * Mathf.Pow(t - 1f, 2f);

            setScale(targetScale * easedT);
            yield return null;
        }

        setScale(targetScale);
    }

    private void setScale(Vector3 scale)
    {
        if (rt != null) rt.localScale = scale;
        else transform.localScale = scale;
    }
}
