using UnityEngine;
using UnityEngine.UI;

public class BackgroundScroller : MonoBehaviour
{
    public float speedX = -0.1f; 
    public float speedY = 0.1f;  

    private RawImage rawImage;

    void Awake()
    {
        rawImage = GetComponent<RawImage>();
    }

    void Update()
    {
        Rect uv = rawImage.uvRect;
        uv.x += speedX * Time.deltaTime;
        uv.y += speedY * Time.deltaTime;
        rawImage.uvRect = uv;
    }
}