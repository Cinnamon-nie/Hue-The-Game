using UnityEngine;

public class CameraBackgroundFit : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;
    private Camera cam;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        cam = Camera.main;
    }

    void LateUpdate()
    {
        if (cam == null || spriteRenderer == null || spriteRenderer.sprite == null) return;

        transform.position = new Vector3(cam.transform.position.x, cam.transform.position.y, transform.position.z);

        float camHeight = cam.orthographicSize * 2f;
        float camWidth = camHeight * cam.aspect;

        float spriteWidth = spriteRenderer.sprite.bounds.size.x;
        float spriteHeight = spriteRenderer.sprite.bounds.size.y;

        float scaleX = camWidth / spriteWidth;
        float scaleY = camHeight / spriteHeight;
        float finalScale = Mathf.Max(scaleX, scaleY);

        transform.localScale = new Vector3(finalScale, finalScale, 1f);
    }
}
