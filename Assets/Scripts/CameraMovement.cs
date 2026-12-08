using UnityEngine;
using UnityEngine.EventSystems;

public class CameraMovement : MonoBehaviour
{
    public float zoomSpeed = 2f;
    public float minZoom = 3.5f;
    public float maxZoom = 12f;

    public float boundsPadding = 3f;
    public float maxOverscroll = 2.5f;
    public float snapBackSpeed = 12f;

    private Camera cam;
    private Vector3 dragOrigin;
    private Vector3 rawTargetPos;
    private bool isDragging = false;

    private Vector2 minBounds;
    private Vector2 maxBounds;

    private PlayerControl player;

    void Awake()
    {
        cam = GetComponent<Camera>();
    }

    void Start()
    {
        player = FindFirstObjectByType<PlayerControl>();

        CalculateLevelBounds();
        rawTargetPos = transform.position;
    }

    public void CalculateLevelBounds()
    {
        TileController[] tiles = FindObjectsByType<TileController>(FindObjectsSortMode.None);
        if (tiles.Length == 0)
        {
            minBounds = new Vector2(-10f, -10f);
            maxBounds = new Vector2(10f, 10f);
            return;
        }

        float minX = float.MaxValue, maxX = float.MinValue;
        float minY = float.MaxValue, maxY = float.MinValue;

        foreach (var tile in tiles)
        {
            Vector3 pos = tile.transform.position;
            if (pos.x < minX) minX = pos.x;
            if (pos.x > maxX) maxX = pos.x;
            if (pos.y < minY) minY = pos.y;
            if (pos.y > maxY) maxY = pos.y;
        }

        minBounds = new Vector2(minX - boundsPadding, minY - boundsPadding);
        maxBounds = new Vector2(maxX + boundsPadding, maxY + boundsPadding);
    }

    void Update()
    {
        if (player != null && player.IsInputLocked)
        {
            isDragging = false;
            return;
        }

        handleZoom();
        handlePan();
    }

    private void handleZoom()
    {
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (Mathf.Abs(scroll) > 0.001f)
        {
            cam.orthographicSize -= scroll * zoomSpeed * cam.orthographicSize;
            cam.orthographicSize = Mathf.Clamp(cam.orthographicSize, minZoom, maxZoom);
            if (!isDragging)
            {
                rawTargetPos.x = Mathf.Clamp(rawTargetPos.x, minBounds.x, maxBounds.x);
                rawTargetPos.y = Mathf.Clamp(rawTargetPos.y, minBounds.y, maxBounds.y);
            }
        }
    }

    private void handlePan()
    {
        if (Input.GetMouseButtonDown(0))
        {
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()) return;

            dragOrigin = cam.ScreenToWorldPoint(Input.mousePosition);
            rawTargetPos = transform.position;
            isDragging = true;
        }

        if (Input.GetMouseButton(0) && isDragging)
        {
            Vector3 difference = dragOrigin - cam.ScreenToWorldPoint(Input.mousePosition);
            rawTargetPos += difference;

            float elasticX = elasticRes(rawTargetPos.x, minBounds.x, maxBounds.x);
            float elasticY = elasticRes(rawTargetPos.y, minBounds.y, maxBounds.y);

            transform.position = new Vector3(elasticX, elasticY, transform.position.z);

            dragOrigin = cam.ScreenToWorldPoint(Input.mousePosition);
        }
        else
        {
            if (Input.GetMouseButtonUp(0))
            {
                isDragging = false;
            }

            float clampedX = Mathf.Clamp(transform.position.x, minBounds.x, maxBounds.x);
            float clampedY = Mathf.Clamp(transform.position.y, minBounds.y, maxBounds.y);
            Vector3 snappedPos = new Vector3(clampedX, clampedY, transform.position.z);

            if (Vector3.Distance(transform.position, snappedPos) > 0.001f)
            {
                transform.position = Vector3.Lerp(transform.position, snappedPos, snapBackSpeed * Time.deltaTime);
                rawTargetPos = transform.position;
            }
            else
            {
                transform.position = snappedPos;
            }
        }
    }

    private float elasticRes(float value, float min, float max)
    {
        if (value < min)
        {
            float overscroll = min - value;
            float resisted = (overscroll * maxOverscroll) / (overscroll + maxOverscroll);
            return min - resisted;
        }
        else if (value > max)
        {
            float overscroll = value - max;
            float resisted = (overscroll * maxOverscroll) / (overscroll + maxOverscroll);
            return max + resisted;
        }

        return value;
    }
}