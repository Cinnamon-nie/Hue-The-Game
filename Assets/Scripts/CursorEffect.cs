using UnityEngine;

public class CursorEffect : MonoBehaviour
{
    public float effectScale = 1.15f; 
    public float pulseSpeed = 3.8f;
    private Vector3 baseScale;
    private float timer;

    void Awake()
    {
        baseScale = transform.localScale;
    }

    void OnEnable()
    {
        timer = 0f;
        transform.localScale = baseScale;
    }

    void Update()
    {
        timer += Time.unscaledDeltaTime * pulseSpeed;

        float t = (Mathf.Sin(timer - Mathf.PI * 0.5f) + 1f) * 0.5f;
        float currentScale = Mathf.Lerp(1f, effectScale, t);

        transform.localScale = baseScale * currentScale;
    }
}
