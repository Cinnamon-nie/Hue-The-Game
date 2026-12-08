using System.Collections.Generic;
using UnityEngine;

public class TilePreviewer : MonoBehaviour
{
    [Header("Preview Sprites")]
    public Sprite playerGhostSprite;
    public Sprite invalidMixCrossSprite;

    [Header("Visual Tuning")]
    public float ghostHoverHeight = 0.55f;
    [Range(0.2f, 1f)] public float ghostAlpha = 0.9f;
    public float bobSpeed = 4.5f;
    public float bobAmplitude = 0.06f;

    private SpriteRenderer playerSpriteRenderer;
    private readonly List<GameObject> activeGhosts = new List<GameObject>();
    private readonly List<Vector3> ghostBasePositions = new List<Vector3>();

    private void Awake()
    {
        playerSpriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        if (activeGhosts.Count > 0)
        {
            float bob = Mathf.Sin(Time.time * bobSpeed) * bobAmplitude;
            for (int i = 0; i < activeGhosts.Count; i++)
            {
                if (activeGhosts[i] != null)
                {
                    activeGhosts[i].transform.position = ghostBasePositions[i] + new Vector3(0f, bob, 0f);
                }
            }
        }
    }

    public void clearPreviews()
    {
        for (int i = 0; i < activeGhosts.Count; i++)
        {
            if (activeGhosts[i] != null) Destroy(activeGhosts[i]);
        }
        activeGhosts.Clear();
        ghostBasePositions.Clear();
    }

    public void updatePreviews(Vector2 origin, float gridSize, GameColor currentColor, ColorWheelLevel wheelLevel, bool hasPaintShield)
    {
        clearPreviews();

        Vector2[] dirs = { Vector2.up, Vector2.down, Vector2.left, Vector2.right };

        foreach (Vector2 dir in dirs)
        {
            for (int step = 1; step <= 2; step++)
            {
                Vector2 checkPos = origin + dir * (gridSize * step);
                Collider2D hit = Physics2D.OverlapPoint(checkPos);

                if (hit == null) break;

                TileController tile = hit.GetComponent<TileController>();
                if (tile == null) break;

                if ((hit.CompareTag("Lock") || tile.tileType == TileType.Lock) && !tile.IsConsumed && currentColor != tile.tileColor)
                    break;

                if ((hit.CompareTag("ColoredDoor") || tile.tileType == TileType.ColoredDoor) && currentColor != tile.tileColor)
                    break;

                if (tile.IsConsumed) continue;

                if (isPreviewableMixingTile(hit, tile))
                {
                    spawnPreviewForTile(hit, tile, currentColor, wheelLevel, hasPaintShield);
                }
            }
        }
    }

    private bool isPreviewableMixingTile(Collider2D hit, TileController tile)
    {
        if (hit.CompareTag("ColoredPlatform") || tile.tileType == TileType.ColoredPlatform) return true;
        if (hit.CompareTag("LayeredPlatform") || tile.tileType == TileType.LayeredPlatform) return true;
        if (hit.CompareTag("Mirror") || tile.tileType == TileType.Mirror) return true;

        if ((hit.CompareTag("PaintBrush") || tile.tileType == TileType.PaintBrush) && tile.tileColor != GameColor.Colorless)
            return true;

        return false;
    }

    private void spawnPreviewForTile(Collider2D hit, TileController tile, GameColor currentColor, ColorWheelLevel wheelLevel, bool hasPaintShield)
    {
        bool canInteract = true;
        GameColor resultColor = currentColor;

        if (hasPaintShield)
        {
            canInteract = true;
            resultColor = currentColor;
        }
        else if (hit.CompareTag("Mirror") || tile.tileType == TileType.Mirror)
        {
            if (currentColor == GameColor.Colorless)
            {
                canInteract = false;
            }
            else
            {
                resultColor = ColorLogic.getOppositeColor(currentColor, wheelLevel);
            }
        }
        else
        {
            GameColor targetTileColor = (hit.CompareTag("LayeredPlatform") || tile.tileType == TileType.LayeredPlatform)
                ? tile.getTopLayerColor()
                : tile.tileColor;

            if (!canMixWithTile(currentColor, targetTileColor, wheelLevel))
            {
                canInteract = false;
            }
            else
            {
                resultColor = ColorLogic.Mix(currentColor, targetTileColor, wheelLevel);
            }
        }

        Sprite chosenSprite = canInteract ? playerGhostSprite : invalidMixCrossSprite;
        if (chosenSprite == null) return;

        GameObject previewObj = new GameObject("TilePreviewGhost");
        Vector3 basePos = tile.transform.position + new Vector3(0f, ghostHoverHeight, 0f);
        previewObj.transform.position = basePos;

        SpriteRenderer sr = previewObj.AddComponent<SpriteRenderer>();
        sr.sprite = chosenSprite;
        if (playerSpriteRenderer != null)
        {
            sr.sortingLayerID = playerSpriteRenderer.sortingLayerID;
            sr.sortingOrder = playerSpriteRenderer.sortingOrder + 10;
        }
        else
        {
            sr.sortingOrder = 30;
        }

        if (canInteract)
        {
            Color c = ColorLogic.GetColorValue(resultColor);
            c.a = ghostAlpha;
            sr.color = c;
        }
        else
        {
            sr.color = Color.white;
        }

        activeGhosts.Add(previewObj);
        ghostBasePositions.Add(basePos);
    }

    private bool canMixWithTile(GameColor currentColor, GameColor tileColor, ColorWheelLevel wheelLevel)
    {
        if (currentColor == GameColor.Colorless || currentColor == tileColor) return true;
        GameColor mixedResult = ColorLogic.Mix(currentColor, tileColor, wheelLevel);
        return mixedResult != currentColor;
    }

    private void OnDestroy()
    {
        clearPreviews();
    }
}
