using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Tilemaps;

public enum TileType
{
    ColorlessPlatform,    
    ColoredPlatform, 
    Lock,
    Mirror,        
    Goal,
    Start,
    Portal,
    PaintShield,
    LayeredPlatform,
    ColoredDoor,
    PaintBrush
}

public class TileController : MonoBehaviour
{
    [Header("Tile Settings")]
    public TileType tileType = TileType.ColorlessPlatform;
    public GameColor tileColor = GameColor.Colorless;

    [Header("Consumption Settings (For one-use mechanics)")]
    public Sprite replacedSprite;

    [Header("Layered Platform Settings")]
    public GameObject outline;
    public List<GameColor> initLayers = new List<GameColor>();
    public List<SpriteRenderer> layerRenderers = new List<SpriteRenderer>();

    [Header("Paint Brush Settings")]
    public SpriteRenderer brushHandle;

    private TileType initType;
    private GameColor initColor;
    private Sprite initSprite;
    private bool isConsumed = false;
    public bool IsConsumed => isConsumed;

    private List<GameColor> currentLayers = new List<GameColor>();
    private SpriteRenderer spriteRenderer;
    private Animator animator;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
    }

    private void Start()
    {
        initType = tileType;
        initColor = tileColor;
        if(spriteRenderer != null) initSprite = spriteRenderer.sprite;

        currentLayers = new List<GameColor>(initLayers);

        UpdateVisual();
    }

    public void Consume()
    {
        if (isConsumed) return;

        isConsumed = true;
        tileType = TileType.ColorlessPlatform;
        tileColor = GameColor.Colorless;

        if(animator != null)
        {
            animator.enabled = false;
        }

        if (replacedSprite != null && spriteRenderer != null)
        {
            spriteRenderer.sprite = replacedSprite;
        }

        UpdateVisual();
    }

    public void Restore()
    {
        if(!isConsumed) return;
        isConsumed = false;
        tileType = initType;
        tileColor = initColor;

        if(spriteRenderer != null && initSprite != null) spriteRenderer.sprite = initSprite;
        if(animator != null) animator.enabled = true;
        UpdateVisual();
    }

    public void UpdateVisual()
    {
        if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer == null) return;
        if(brushHandle != null) brushHandle.enabled = (tileType == TileType.PaintBrush && !isConsumed);

        if (tileType == TileType.LayeredPlatform)
        {
            spriteRenderer.color = Color.white;
            List<GameColor> layersToShow = Application.isPlaying ? currentLayers : initLayers;

            if (outline != null)
            {
                outline.SetActive(!isConsumed && layersToShow.Count > 0);
            }

            for (int i = 0; i < layerRenderers.Count; i++)
            {
                if (layerRenderers[i] == null) continue;

                if (i < layersToShow.Count && !isConsumed)
                {
                    layerRenderers[i].gameObject.SetActive(true);
                    layerRenderers[i].color = ColorLogic.GetColorValue(layersToShow[i]);
                }
                else
                {
                    layerRenderers[i].gameObject.SetActive(false);
                }
            }
        }
        else
        {
            if (outline != null) outline.SetActive(false);
            spriteRenderer.color = ColorLogic.GetColorValue(tileColor);
            foreach (var lr in layerRenderers)
            {
                if (lr != null) lr.gameObject.SetActive(false);
            }
        }
    }

    private void OnValidate()
        {
    #if UNITY_EDITOR
            UnityEditor.EditorApplication.delayCall += () =>
            {
                if (this != null) UpdateVisual();
            };
    #else
            UpdateVisual();
    #endif
        }

    public TileController getLinkedPortal(TileController portal) //for portal
    {
        TileController[] allTiles = FindObjectsByType<TileController>(FindObjectsSortMode.None);
        foreach(var t in allTiles)
        {
            if(t != portal && (t.CompareTag("Portal") || t.tileType == TileType.Portal) && t.tileColor == portal.tileColor)
            {
                return t;
            }
        }

        Debug.LogWarning($"no linked portal colored {portal.tileColor} found.");
        return null;
    }

    public GameColor getTopLayerColor() //for layered platform
    {
        if(currentLayers.Count == 0) return GameColor.Colorless;
        return currentLayers[currentLayers.Count - 1];
    }

    public void consumeTopLayer() //for layered platform
    {
        if (currentLayers.Count == 0) return;

        currentLayers.RemoveAt(currentLayers.Count - 1);

        if (currentLayers.Count == 0)
        {
            Consume();
        }
        else
        {
            UpdateVisual();
        }
    }

    public void restoreTopLayer() //for layered platform
    {
        if (isConsumed)
        {
            isConsumed = false;
            tileType = initType;
            tileColor = initColor;
            if (spriteRenderer != null && initSprite != null) spriteRenderer.sprite = initSprite;
            if (animator != null) animator.enabled = true;
        }

        if (currentLayers.Count < initLayers.Count)
        {
            currentLayers.Add(initLayers[currentLayers.Count]);
        }

        UpdateVisual();
    }

    public void absorbColor(GameColor absorbedColor) //for paint brush
    {
        tileColor = absorbedColor;
        UpdateVisual();
    }

    public void restoreBrush(GameColor savedColor) //for paint brush
    {
        if (isConsumed)
        {
            isConsumed = false;
            tileType = initType;
            if(spriteRenderer != null && initSprite != null) spriteRenderer.sprite = initSprite;
            if(animator != null) animator.enabled = true;
        }
        tileColor = savedColor;
        UpdateVisual();
    }
}