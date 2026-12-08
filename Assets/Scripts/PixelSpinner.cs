using UnityEngine;

public class PixelSpinner : MonoBehaviour
{
    [Header("Spin Settings")]
    public float rotateSpeed = 90f;
    public bool useUnscaledTime = false;

    private float currentAngle = 0f;

    void OnEnable()
    {
        currentAngle = transform.localEulerAngles.z;
    }

    void Update()
    {
        float dt = useUnscaledTime ? Time.unscaledDeltaTime : Time.deltaTime;
        currentAngle = Mathf.Repeat(currentAngle + rotateSpeed * dt, 360f);

        transform.localRotation = Quaternion.Euler(0f, 0f, currentAngle);
    }
}