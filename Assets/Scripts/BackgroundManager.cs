using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BackgroundManager : MonoBehaviour
{
    [Header("Clouds")]
    public Sprite[] cloudSprites;
    public Color cloudColor = Color.white;
    public float minCloudScale = 2.5f;
    public float maxCloudScale = 3.5f;
    public float cellSize = 12f;
    [Range(0.1f, 1f)]
    public float spawnChance = 0.75f;
    public float minSpeed = 0.2f;
    public float maxSpeed = 0.4f;
    public int sortingOrder = -10;

    [Header("Stars")]
    public Sprite[] starFrames;
    public Color starColor = new Color(0.75f, 0.78f, 0.82f, 0.85f);
    public float starScale = 2.5f;
    public int starPoolSize = 40;
    public float minSpawnInterval = 0.3f;
    public float maxSpawnInterval = 1f;
    public float starFrameDelay = 0.16f;

    private float leftBound, rightBound, bottomBound, topBound;
    private List<CloudItem> activeClouds = new List<CloudItem>();

    private class CloudItem
    {
        public Transform transform;
        public float exactX;
        public float y;
        public float speed;
        public float halfWidth;
    }

    void Start()
    {
        CalculateSkyBounds();

        if (cloudSprites != null && cloudSprites.Length > 0) spawnClouds();

        if (starFrames != null && starFrames.Length > 0) StartCoroutine(spawnStarAnim());
    }

    private void CalculateSkyBounds()
    {
        TileController[] tiles = FindObjectsByType<TileController>(FindObjectsSortMode.None);
        Camera cam = Camera.main;
        CameraMovement camMove = cam != null ? cam.GetComponent<CameraMovement>() : null;

        float maxHalfHeight = (camMove != null) ? camMove.maxZoom : (cam != null ? cam.orthographicSize : 12f);
        float aspect = (cam != null) ? cam.aspect : 1.77f;
        float maxHalfWidth = maxHalfHeight * aspect;

        float totalMargin = (camMove != null) ? (camMove.boundsPadding + camMove.maxOverscroll) : 5.5f;

        float minX = 0f, maxX = 0f, minY = 0f, maxY = 0f;

        if (tiles.Length > 0)
        {
            minX = float.MaxValue; maxX = float.MinValue;
            minY = float.MaxValue; maxY = float.MinValue;

            foreach (var tile in tiles)
            {
                Vector3 pos = tile.transform.position;
                if (pos.x < minX) minX = pos.x;
                if (pos.x > maxX) maxX = pos.x;
                if (pos.y < minY) minY = pos.y;
                if (pos.y > maxY) maxY = pos.y;
            }
        }

        leftBound = minX - totalMargin - maxHalfWidth - 2f;
        rightBound = maxX + totalMargin + maxHalfWidth + 2f;
        bottomBound = minY - totalMargin - maxHalfHeight - 2f;
        topBound = maxY + totalMargin + maxHalfHeight + 2f;
    }

    private void spawnClouds()
    {
        for (float x = leftBound; x < rightBound; x += cellSize)
        {
            for (float y = bottomBound; y < topBound; y += cellSize)
            {
                if (Random.value > spawnChance) continue;

                float spawnX = x + Random.Range(0f, cellSize);
                float spawnY = y + Random.Range(0f, cellSize);
                CreateCloud(new Vector3(spawnX, spawnY, 0f));
            }
        }
    }

    private void CreateCloud(Vector3 position)
    {
        GameObject obj = new GameObject("Cloud");
        obj.transform.SetParent(transform);
        obj.transform.position = position;

        SpriteRenderer sr = obj.AddComponent<SpriteRenderer>();
        sr.sprite = cloudSprites[Random.Range(0, cloudSprites.Length)];
        sr.color = cloudColor;
        sr.sortingOrder = sortingOrder;

        float scale = Mathf.Round(Random.Range(minCloudScale, maxCloudScale) * 2f) / 2f;
        obj.transform.localScale = new Vector3(scale, scale, 1f);

        activeClouds.Add(new CloudItem
        {
            transform = obj.transform,
            exactX = position.x,
            y = position.y,
            speed = Random.Range(minSpeed, maxSpeed),
            halfWidth = sr.bounds.extents.x
        });
    }

    void Update()
    {
        for (int i = 0; i < activeClouds.Count; i++)
        {
            CloudItem cloud = activeClouds[i];
            cloud.exactX += cloud.speed * Time.deltaTime;

            if (cloud.exactX - cloud.halfWidth > rightBound)
            {
                cloud.exactX = leftBound - cloud.halfWidth;
            }

            cloud.transform.position = new Vector3(cloud.exactX, cloud.y, 0f);
        }
    }

    private IEnumerator spawnStarAnim()
    {
        List<SpriteRenderer> starPool = new List<SpriteRenderer>();
        for (int i = 0; i < starPoolSize; i++)
        {
            GameObject starObj = new GameObject("Star");
            starObj.transform.SetParent(transform);
            starObj.transform.localScale = new Vector3(starScale, starScale, 1f);
            SpriteRenderer sr = starObj.AddComponent<SpriteRenderer>();
            sr.color = starColor;
            sr.sortingOrder = sortingOrder - 1;
            starObj.SetActive(false);
            starPool.Add(sr);
        }

        while (true)
        {
            yield return new WaitForSeconds(Random.Range(minSpawnInterval, maxSpawnInterval));
            SpriteRenderer freeStar = starPool.Find(s => !s.gameObject.activeSelf);
            if (freeStar != null)
            {
                float randomX = Random.Range(leftBound, rightBound);
                float randomY = Random.Range(bottomBound, topBound);
                freeStar.transform.position = new Vector3(randomX, randomY, 0f);

                StartCoroutine(starAnimation(freeStar));
            }
        }
    }

    private IEnumerator starAnimation(SpriteRenderer starSR)
    {
        starSR.gameObject.SetActive(true);

        float totalDuration = starFrames.Length * starFrameDelay;
        float elapsed = 0f;
        Vector3 baseScale = new Vector3(starScale, starScale, 1f);

        while (elapsed < totalDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / totalDuration);

            int frameIndex = Mathf.Min(Mathf.FloorToInt(t * starFrames.Length), starFrames.Length - 1);
            starSR.sprite = starFrames[frameIndex];

            float curve = Mathf.Sin(t * Mathf.PI);

            Color c = starColor;
            c.a = starColor.a * curve;
            starSR.color = c;

            starSR.transform.localScale = baseScale * Mathf.Lerp(0.75f, 1.15f, curve);

            yield return null;
        }

        starSR.gameObject.SetActive(false);
    }
}
