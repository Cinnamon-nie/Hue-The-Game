using System.Collections;
using UnityEngine;

public class PlayerControl : MonoBehaviour
{
    [Header("Level Settings")]
    public float gridSize = 1.0f;
    public ColorWheelLevel currentWheelLevel = ColorWheelLevel.Level1_RYB;
    public int startingSteps = 10;

    [Header("Player Settings")]
    public GameColor currentColor = GameColor.Colorless;
    public float moveDuration = 0.24f;
    public float holdInitialDelay = 0.26f;

    [Header("Move Sprites")]
    public Sprite spriteNormal;
    public Sprite moveUp;
    public Sprite moveDown;
    public Sprite moveLeft;
    public Sprite moveRight;

    [Header("Paint Shield")]
    public SpriteRenderer shieldRenderer;
    public Sprite IdleSprayedNormalHigh;
    public Sprite IdleSprayedNormalLow;
    public Sprite moveUpSprayed;
    public Sprite moveDownSprayed;
    public Sprite moveLeftSprayed;
    public Sprite moveRightSprayed;

    [Header("Blocked Feedback Sprites")]
    public Sprite cantMixTextSprite;
    public Sprite lockColorTextSprite;
    public Sprite doorColorTextSprite;
    public Sprite goalColorTextSprite;
    public Sprite colorlessTextSprite;

    [Header("Bump & Popup Text Tuning")]
    private Vector3 bumpOriginPos;
    public float bumpDistance = 0.16f;
    public float bumpDuration = 0.14f;
    public float warningTextHeight = 0.72f;
    public float warningTextDuration = 1.25f;

    [Header("Falling Animation")]
    public float fallDuration = 0.65f;
    public float bounceHeight = 0.35f;
    public float bounceDuration = 0.28f;

    [Header("Color Mixing Animation")]
    public float mixBounceDuration = 0.28f;
    public float mixBounceHeight = 0.45f;

    [Header("Win Animation")]
    public float winFloatHeight = 1.5f;
    public float winFloatDuration = 0.65f;

    [Header("Portal Animation")]
    public float portalWarpDuration = 0.22f;

    private int remainingSteps;
    private bool isGameOver = false;
    private bool isPaused = false;
    private bool isIntroPlaying = false;
    private bool hasPaintShield = false;

    private SpriteRenderer spriteRenderer;
    private bool isMoving = false;

    private Animator animator;
    private BackgroundColorChanger bgColorChanger;
    private ColorWheelUI colorWheelUI;
    private BoostersLogic boostersLogic;
    private HUDController hudController;
    private TilePreviewer tilePreviewer;

    private Coroutine bumpCoroutine;
    private Coroutine warningTextCoroutine;
    private GameObject warningTextObj;
    private SpriteRenderer warningTextRenderer;

    private Vector2 heldDirection = Vector2.zero;
    private float holdTimer = 0f;

    public bool IsInputLocked => isMoving || isGameOver || isPaused || isIntroPlaying || (colorWheelUI != null && colorWheelUI.colorWheelPopup != null && colorWheelUI.colorWheelPopup.activeSelf);

    private void Awake()
    {
        LoadingScreenScript.hasLoaded = true;
        spriteRenderer = GetComponent<SpriteRenderer>();
        boostersLogic = GetComponent<BoostersLogic>();
        tilePreviewer = GetComponent<TilePreviewer>();
        setupWarningTextObject();
    }

    void Start()
    {
        animator = GetComponent<Animator>();

        bgColorChanger = FindFirstObjectByType<BackgroundColorChanger>();
        colorWheelUI = FindFirstObjectByType<ColorWheelUI>();
        hudController = FindFirstObjectByType<HUDController>();

        if (bgColorChanger != null)
        {
            bgColorChanger.setBackgroundColor(currentColor);
        }

        UpdateColorVisual();

        remainingSteps = startingSteps;
        refreshStepUI();

        StartCoroutine(FallAnim());
    }

    private void Update()
    {
        if (heldDirection != Vector2.zero)
        {
            holdTimer += Time.deltaTime;
            if (holdTimer >= holdInitialDelay && !IsInputLocked && remainingSteps > 0)
            {
                TryMove(heldDirection);
            }
        }
    }

    private void LateUpdate() //for paint shield sprite switching 
    {
        if (shieldRenderer == null) return;

        shieldRenderer.gameObject.SetActive(hasPaintShield);
        if (!hasPaintShield || spriteRenderer == null) return;

        Sprite cur = spriteRenderer.sprite;
        if (cur == moveUp && moveUpSprayed != null) shieldRenderer.sprite = moveUpSprayed;
        else if (cur == moveDown && moveDownSprayed != null) shieldRenderer.sprite = moveDownSprayed;
        else if (cur == moveLeft && moveLeftSprayed != null) shieldRenderer.sprite = moveLeftSprayed;
        else if (cur == moveRight && moveRightSprayed != null) shieldRenderer.sprite = moveRightSprayed;
        else if (cur == spriteNormal && IdleSprayedNormalHigh != null) shieldRenderer.sprite = IdleSprayedNormalHigh;
        else if (IdleSprayedNormalLow != null) shieldRenderer.sprite = IdleSprayedNormalLow;
    }

    public void StartHoldMove(Vector2 direction)
    {
        heldDirection = direction;
        holdTimer = 0f;
        TryMove(direction);
    }

    public void StopHoldMove(Vector2 direction)
    {
        if (heldDirection == direction)
        {
            heldDirection = Vector2.zero;
            holdTimer = 0f;
        }
    }

    private void refreshTilePreviews()
    {
        if (tilePreviewer == null) return;
        if (isGameOver || isIntroPlaying)
        {
            tilePreviewer.clearPreviews();
            return;
        }
        tilePreviewer.updatePreviews(transform.position, gridSize, currentColor, currentWheelLevel, hasPaintShield);
    }

    private void clearTilePreviews()
    {
        if (tilePreviewer != null) tilePreviewer.clearPreviews();
    }

    private void setupWarningTextObject()
    {
        warningTextObj = new GameObject("BlockedReasonPopup");
        warningTextRenderer = warningTextObj.AddComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            warningTextRenderer.sortingLayerID = spriteRenderer.sortingLayerID;
            warningTextRenderer.sortingOrder = spriteRenderer.sortingOrder + 20;
        }
        else
        {
            warningTextRenderer.sortingOrder = 50;
        }
        warningTextObj.SetActive(false);
    }

    public void SetPaused(bool paused)
    {
        isPaused = paused;
        if (paused)
        {
            heldDirection = Vector2.zero;
            holdTimer = 0f;
        }
    }

    private bool hasColorMixing(Collider2D hit, TileController tile) //check if the tile has color mixing mechanisms
    {
        if (tile.IsConsumed) return false;
        return hit.CompareTag("ColoredPlatform") || tile.tileType == TileType.ColoredPlatform
            || hit.CompareTag("Mirror") || tile.tileType == TileType.Mirror
            || hit.CompareTag("LayeredPlatform") || tile.tileType == TileType.LayeredPlatform
            || hit.CompareTag("PaintBrush") || tile.tileType == TileType.PaintBrush;
    }

    private bool CanStepOnColoredTile(GameColor tileColor) //edge cases
    {
        if (hasPaintShield) return true;
        if (currentColor == GameColor.Colorless || currentColor == tileColor) return true;

        GameColor mixedResult = ColorLogic.Mix(currentColor, tileColor, currentWheelLevel);
        return mixedResult != currentColor;
    }

    public void refreshStepUI()
    {
        if (hudController != null)
        {
            hudController.UpdateStepText(remainingSteps);
        }
    }

    public bool canUseBooster()
    {
        return !IsInputLocked;
    }

    public void applyUndoState(Vector3 prevPos, GameColor prevColor, bool prevShield) //undo booster
    {
        clearTilePreviews();
        if (warningTextObj != null) warningTextObj.SetActive(false);

        transform.position = prevPos;
        currentColor = prevColor;
        hasPaintShield = prevShield;
        UpdateColorVisual();

        if (bgColorChanger != null) bgColorChanger.setBackgroundColor(currentColor);

        remainingSteps++;
        refreshStepUI();
        refreshTilePreviews();
    }

    public void addSteps(int amount) //steps booster
    {
        remainingSteps += amount;
        refreshStepUI();
    }

    private IEnumerator FallAnim()
    {
        isMoving = true;
        isIntroPlaying = true;
        clearTilePreviews();
        if (animator != null) animator.enabled = false;

        if (moveDown != null && spriteRenderer != null) spriteRenderer.sprite = moveDown;

        Vector3 startPos = transform.position;
        float cameraTopY = Camera.main.transform.position.y + Camera.main.orthographicSize + 2f;
        Vector3 fallPos = new Vector3(startPos.x, cameraTopY, startPos.z);

        transform.position = fallPos;
        transform.localScale = Vector3.one;

        yield return new WaitForSeconds(0.45f);

        if (AudioManager.Instance != null) AudioManager.Instance.playPlayerFall();

        float elapsed = 0f;
        while (elapsed < fallDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / fallDuration);
            float easeInT = t * t;

            transform.position = Vector3.Lerp(fallPos, startPos, easeInT);

            float stretch = Mathf.Lerp(1f, 1.15f, easeInT);
            transform.localScale = new Vector3(1f / Mathf.Sqrt(stretch), stretch, 1f);

            yield return null;
        }

        transform.position = startPos;
        if (spriteNormal != null && spriteRenderer != null) spriteRenderer.sprite = spriteNormal;

        if (AudioManager.Instance != null) AudioManager.Instance.playPlayerMove();

        elapsed = 0f;
        while (elapsed < bounceDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / bounceDuration);

            float arc = Mathf.Sin(t * Mathf.PI);
            transform.position = startPos + new Vector3(0f, arc * bounceHeight, 0f);

            float squash = Mathf.Lerp(0.18f, 0f, Mathf.Clamp01(t * 2.5f));
            transform.localScale = new Vector3(1f + squash, 1f - squash, 1f);

            yield return null;
        }

        transform.position = startPos;
        transform.localScale = Vector3.one;

        isMoving = false;

        if (animator != null)
        {
            animator.enabled = true;
            animator.Play("player-idle", 0, 0f);
        }

        int levelNum = hudController != null ? hudController.GetCurrentLevelNum() : -1;
        bool shouldShowWheelIntro = (levelNum == 1 || levelNum == 2 || levelNum == 11);

        if (shouldShowWheelIntro && colorWheelUI != null)
        {
            yield return new WaitForSeconds(1f);
            colorWheelUI.playIntroPopup();
            yield return new WaitForSeconds(colorWheelUI.openDuration + colorWheelUI.introDisplayDuration + colorWheelUI.closeDuration);
        }

        isIntroPlaying = false;
        refreshTilePreviews();
    }

    private void playBlockedSFX()
    {
        heldDirection = Vector2.zero;
        holdTimer = 0f;
        if (AudioManager.Instance != null) AudioManager.Instance.playMoveBlocked();
    }

    private void triggerBlockedFeedback(Vector2 direction, Sprite reasonSprite, bool shouldBump)
    {
        playBlockedSFX();

        if (shouldBump)
        {
            if (bumpCoroutine != null) StopCoroutine(bumpCoroutine);
            bumpCoroutine = StartCoroutine(BumpAnim(direction));
        }

        if (reasonSprite != null)
        {
            if (warningTextCoroutine != null) StopCoroutine(warningTextCoroutine);
            warningTextCoroutine = StartCoroutine(ShowWarningTextAnim(reasonSprite));
        }
    }

    private IEnumerator BumpAnim(Vector2 direction)
    {
        if (bumpCoroutine == null)
        {
            bumpOriginPos = transform.position;
        }

        Vector3 bumpTarget = bumpOriginPos + (Vector3)(direction.normalized * bumpDistance);

        float elapsed = 0f;
        while (elapsed < bumpDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / bumpDuration);
            float curve = Mathf.Sin(t * Mathf.PI);

            transform.position = Vector3.Lerp(bumpOriginPos, bumpTarget, curve);

            float squash = curve * 0.14f;
            if (Mathf.Abs(direction.x) > 0.1f)
                transform.localScale = new Vector3(1f - squash, 1f + squash * 0.7f, 1f);
            else
                transform.localScale = new Vector3(1f + squash * 0.7f, 1f - squash, 1f);

            yield return null;
        }

        transform.position = bumpOriginPos;
        transform.localScale = Vector3.one;
        bumpCoroutine = null;
    }

    private IEnumerator ShowWarningTextAnim(Sprite textSprite)
    {
        if (warningTextObj == null || warningTextRenderer == null) yield break;

        warningTextRenderer.sprite = textSprite;
        warningTextObj.SetActive(true);

        float elapsed = 0f;
        while (elapsed < warningTextDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / warningTextDuration);

            float rise = Mathf.SmoothStep(0f, 0.28f, Mathf.Clamp01(t * 2.5f));
            warningTextObj.transform.position = transform.position + new Vector3(0f, warningTextHeight + rise, 0f);

            float alpha = t < 0.7f ? 1f : Mathf.Lerp(1f, 0f, (t - 0.7f) / 0.3f);
            warningTextRenderer.color = new Color(1f, 1f, 1f, alpha);

            yield return null;
        }

        warningTextObj.SetActive(false);
        warningTextCoroutine = null;
    }

    private void TryMove(Vector2 direction) //logic for tiles that need to be checked before attempting to move in
    {
        if (IsInputLocked) return;
        if (remainingSteps <= 0) return;

        Vector2 targetPos = (Vector2)transform.position + direction * gridSize;
        Collider2D hit = Physics2D.OverlapPoint(targetPos);

        if (hit == null)
        {
            playBlockedSFX();
            return;
        }

        TileController tile = hit.GetComponent<TileController>();
        if (tile == null)
        {
            playBlockedSFX();
            return;
        }

        BoostersLogic.moveRecord record = new BoostersLogic.moveRecord
        {
            prevPos = transform.position,
            prevColor = currentColor,
            prevHasPaintShield = hasPaintShield,
            affectedTile = tile,
            tileWasConsumed = false,
            prevTileColor = tile.tileColor
        };

        if (hit.CompareTag("Lock") || tile.tileType == TileType.Lock)
        {
            if (!tile.IsConsumed)
            {
                if (currentColor == tile.tileColor)
                {
                    tile.Consume();
                    record.tileWasConsumed = true;
                    if (AudioManager.Instance != null) AudioManager.Instance.playLockUnlock();
                }
                else
                {
                    triggerBlockedFeedback(direction, lockColorTextSprite, true);
                    return;
                }
            }
        }

        if (hit.CompareTag("Goal") || tile.tileType == TileType.Goal)
        {
            if (currentColor == tile.tileColor)
            {
                isGameOver = true;
                heldDirection = Vector2.zero;
                clearTilePreviews();

                remainingSteps = Mathf.Max(0, remainingSteps - 1);
                refreshStepUI();

                if (boostersLogic != null) boostersLogic.rewardWinPrism(remainingSteps);

                unlockNextLevel();
                if (hudController != null) hudController.HideGameplayControls();

                if (AudioManager.Instance != null) AudioManager.Instance.playPlayerMove();

                updateDirectionSprite(direction);
                StartCoroutine(winAnim(targetPos));
                return;
            }
            else
            {
                triggerBlockedFeedback(direction, goalColorTextSprite, false);
                return;
            }
        }

        if (hit.CompareTag("Portal") || tile.tileType == TileType.Portal)
        {
            if (currentColor != tile.tileColor)
            {
                triggerBlockedFeedback(direction, doorColorTextSprite, false);
                return;
            }
        }

        if (hit.CompareTag("ColoredDoor") || tile.tileType == TileType.ColoredDoor)
        {
            if (currentColor != tile.tileColor)
            {
                triggerBlockedFeedback(direction, doorColorTextSprite, true);
                return;
            }
        }

        if (!tile.IsConsumed)
        {
            if (hit.CompareTag("ColoredPlatform") || tile.tileType == TileType.ColoredPlatform)
            {
                if (!CanStepOnColoredTile(tile.tileColor))
                {
                    triggerBlockedFeedback(direction, cantMixTextSprite, false);
                    return;
                }
            }
            else if (hit.CompareTag("LayeredPlatform") || tile.tileType == TileType.LayeredPlatform)
            {
                if (!CanStepOnColoredTile(tile.getTopLayerColor()))
                {
                    triggerBlockedFeedback(direction, cantMixTextSprite, false);
                    return;
                }
            }
            else if (hit.CompareTag("Mirror") || tile.tileType == TileType.Mirror)
            {
                if (currentColor == GameColor.Colorless && !hasPaintShield)
                {
                    triggerBlockedFeedback(direction, colorlessTextSprite, false);
                    return;
                }
            }
        }

        clearTilePreviews();

        if (boostersLogic != null) boostersLogic.recordMoves(record);
        remainingSteps--;
        refreshStepUI();

        if (AudioManager.Instance != null) AudioManager.Instance.playPlayerMove();

        updateDirectionSprite(direction);
        StartCoroutine(Move(targetPos, hit, tile));
    }

    void updateDirectionSprite(Vector2 direction)
    {
        if (animator != null) animator.enabled = false;
        if (spriteRenderer == null) return;

        if (direction == Vector2.up && moveUp != null) spriteRenderer.sprite = moveUp;
        else if (direction == Vector2.down && moveDown != null) spriteRenderer.sprite = moveDown;
        else if (direction == Vector2.left && moveLeft != null) spriteRenderer.sprite = moveLeft;
        else if (direction == Vector2.right && moveRight != null) spriteRenderer.sprite = moveRight;
    }

    private IEnumerator Move(Vector3 targetPos, Collider2D hit, TileController tile)
    {
        isMoving = true;

        Vector3 startPos = transform.position;
        Vector3 moveDir = (targetPos - startPos).normalized;
        bool isHorizontal = Mathf.Abs(moveDir.x) > 0.1f;

        float elapsed = 0f;
        while (elapsed < moveDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / moveDuration);

            float easedT = 1f - Mathf.Pow(1f - t, 3f);
            transform.position = Vector3.Lerp(startPos, targetPos, easedT);

            float stretch = Mathf.Sin(t * Mathf.PI) * 0.12f;
            if (isHorizontal)
            {
                transform.localScale = new Vector3(1f + stretch, 1f - stretch * 0.7f, 1f);
            }
            else
            {
                transform.localScale = new Vector3(1f - stretch * 0.7f, 1f + stretch, 1f);
            }

            yield return null;
        }

        transform.position = targetPos;
        transform.localScale = Vector3.one;

        if (spriteNormal != null && spriteRenderer != null) spriteRenderer.sprite = spriteNormal;

        Color oldColor = spriteRenderer.color;

        if (handleTileInteraction(hit, tile, out bool consumedNow))
        {
            if (consumedNow && boostersLogic != null) boostersLogic.markLastTileConsumed();

            Color newColor = ColorLogic.GetColorValue(currentColor);
            yield return StartCoroutine(MixColorAnim(oldColor, newColor));
        }
        else if (consumedNow && boostersLogic != null)
        {
            boostersLogic.markLastTileConsumed();
        }

        if (hit.CompareTag("Portal") || tile.tileType == TileType.Portal)
        {
            TileController targetPortal = tile.getLinkedPortal(tile);
            if (targetPortal != null)
            {
                heldDirection = Vector2.zero;
                yield return StartCoroutine(teleportAnim(targetPortal.transform.position));
            }
        }

        isMoving = false;

        if (animator != null)
        {
            animator.enabled = true;
            animator.Play("player-idle", 0, 0f);
        }

        if (remainingSteps <= 0 && !isGameOver)
        {
            isGameOver = true;
            heldDirection = Vector2.zero;
            if (hudController != null) hudController.HideGameplayControls();

            yield return new WaitForSeconds(1f);
            triggerLose();
        }
        else if (!isGameOver)
        {
            refreshTilePreviews();
        }
    }

    private void triggerLose()
    {
        isGameOver = true;
        clearTilePreviews();
        if (hudController != null)
        {
            hudController.ShowLosePanel();
        }
    }

    private bool handleTileInteraction(Collider2D hit, TileController tile, out bool consumedNow) //logic for tiles that active their mechanics after moving into
    {
        bool colorChanged = false;
        consumedNow = false;

        if ((hit.CompareTag("PaintShield") || tile.tileType == TileType.PaintShield) && !tile.IsConsumed)
        {
            hasPaintShield = true;
            tile.Consume();
            consumedNow = true;
            if (AudioManager.Instance != null) AudioManager.Instance.playGetPaintShield();
            return false;
        }

        if (hasColorMixing(hit, tile))
        {
            if ((hit.CompareTag("PaintBrush") || tile.tileType == TileType.PaintBrush) && tile.tileColor == GameColor.Colorless && currentColor == GameColor.Colorless)
            {
                return false;
            }

            if (hasPaintShield)
            {
                hasPaintShield = false;
                if (AudioManager.Instance != null) AudioManager.Instance.playLosePaintShield();
                return false;
            }

            GameColor previousColor = currentColor;

            if (hit.CompareTag("ColoredPlatform") || tile.tileType == TileType.ColoredPlatform)
            {
                currentColor = ColorLogic.Mix(currentColor, tile.tileColor, currentWheelLevel);
                tile.Consume();
                consumedNow = true;
                if (AudioManager.Instance != null) AudioManager.Instance.playMixColor();
            }
            else if (hit.CompareTag("Mirror") || tile.tileType == TileType.Mirror)
            {
                currentColor = ColorLogic.getOppositeColor(currentColor, currentWheelLevel);
                tile.Consume();
                consumedNow = true;
                if (AudioManager.Instance != null) AudioManager.Instance.playMixColor();
            }
            else if (hit.CompareTag("LayeredPlatform") || tile.tileType == TileType.LayeredPlatform)
            {
                currentColor = ColorLogic.Mix(currentColor, tile.getTopLayerColor(), currentWheelLevel);
                tile.consumeTopLayer();
                consumedNow = true;
                if (AudioManager.Instance != null) AudioManager.Instance.playMixColor();
            }
            else if (hit.CompareTag("PaintBrush") || tile.tileType == TileType.PaintBrush)
            {
                if (tile.tileColor == GameColor.Colorless)
                {
                    tile.absorbColor(currentColor);
                    currentColor = GameColor.Colorless;
                    consumedNow = true;
                    if (AudioManager.Instance != null) AudioManager.Instance.playPaintBrush();
                }
                else
                {
                    currentColor = ColorLogic.Mix(currentColor, tile.tileColor, currentWheelLevel);
                    tile.Consume();
                    consumedNow = true;
                    if (AudioManager.Instance != null) AudioManager.Instance.playMixColor();
                }
            }

            if (currentColor != previousColor)
            {
                colorChanged = true;
            }
            else
            {
                UpdateColorVisual();
            }
        }

        return colorChanged;
    }

    public void UpdateColorVisual()
    {
        if (spriteRenderer != null)
        {
            spriteRenderer.color = ColorLogic.GetColorValue(currentColor);
        }
    }

    private IEnumerator MixColorAnim(Color oldColor, Color newColor)
    {
        Vector3 basePos = transform.position;
        float elapsed = 0f;
        bool colorSwapped = false;

        while (elapsed < mixBounceDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / mixBounceDuration);

            float arc = Mathf.Sin(t * Mathf.PI);
            transform.position = basePos + new Vector3(0f, arc * mixBounceHeight, 0f);

            float squash = Mathf.Sin(t * Mathf.PI) * 0.16f;
            transform.localScale = new Vector3(1f + squash, 1f - squash * 0.6f, 1f);

            if (t < 0.35f)
            {
                spriteRenderer.color = oldColor;
            }
            else if (t < 0.55f)
            {
                spriteRenderer.color = Color.white;
            }
            else
            {
                spriteRenderer.color = newColor;
                if (!colorSwapped)
                {
                    colorSwapped = true;
                    if (bgColorChanger != null) bgColorChanger.setBackgroundColor(currentColor);
                }
            }

            yield return null;
        }

        transform.position = basePos;
        transform.localScale = Vector3.one;
        spriteRenderer.color = newColor;
        if (!colorSwapped && bgColorChanger != null) bgColorChanger.setBackgroundColor(currentColor);
    }

    private void unlockNextLevel()
    {
        int currentLevelNum = hudController != null ? hudController.GetCurrentLevelNum() : -1;
        if (currentLevelNum > 0)
        {
            int nextLevel = currentLevelNum + 1;
            int unlockedLevel = PlayerPrefs.GetInt("UnlockedLevel", 1);

            if (nextLevel > unlockedLevel)
            {
                PlayerPrefs.SetInt("UnlockedLevel", nextLevel);
                PlayerPrefs.Save();
            }
        }
    }

    private IEnumerator winAnim(Vector3 goalPos)
    {
        isMoving = true;

        Vector3 enterStartPos = transform.position;
        Vector3 moveDir = (goalPos - enterStartPos).normalized;
        bool isHorizontal = Mathf.Abs(moveDir.x) > 0.1f;

        float elapsed = 0f;
        while (elapsed < moveDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / moveDuration);
            float easedT = 1f - Mathf.Pow(1f - t, 3f);

            transform.position = Vector3.Lerp(enterStartPos, goalPos, easedT);

            float stretch = Mathf.Sin(t * Mathf.PI) * 0.12f;
            transform.localScale = isHorizontal
                ? new Vector3(1f + stretch, 1f - stretch * 0.7f, 1f)
                : new Vector3(1f - stretch * 0.7f, 1f + stretch, 1f);

            yield return null;
        }

        transform.position = goalPos;
        transform.localScale = Vector3.one;

        if (spriteNormal != null && spriteRenderer != null) spriteRenderer.sprite = spriteNormal;
        if (animator != null)
        {
            animator.enabled = true;
            animator.Play("player-idle", 0, 0f);
        }

        float popDuration = 0.2f;
        elapsed = 0f;
        while (elapsed < popDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / popDuration);
            float pop = Mathf.Sin(t * Mathf.PI) * 0.2f;
            transform.localScale = new Vector3(1f + pop, 1f + pop, 1f);
            yield return null;
        }
        transform.localScale = Vector3.one;

        if (AudioManager.Instance != null) AudioManager.Instance.playPlayerFloatBeforeWin();

        Vector3 floatStartPos = transform.position;
        Vector3 floatEndPos = floatStartPos + new Vector3(0f, winFloatHeight, 0f);

        elapsed = 0f;
        while (elapsed < winFloatDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / winFloatDuration);

            float moveT = Mathf.SmoothStep(0f, 1f, t);
            float scaleT = 1f - (t * t);

            transform.position = Vector3.Lerp(floatStartPos, floatEndPos, moveT);
            transform.localScale = new Vector3(scaleT, scaleT, 1f);

            yield return null;
        }

        transform.localScale = Vector3.zero;
        if (animator != null) animator.enabled = false;

        yield return new WaitForSeconds(1f);

        if (hudController != null)
        {
            hudController.ShowWinPanel();
        }
    }

    private IEnumerator teleportAnim(Vector3 desPos)
    {
        if (animator != null) animator.enabled = false;
        if (spriteNormal != null && spriteRenderer != null) spriteRenderer.sprite = spriteNormal;

        if (AudioManager.Instance != null) AudioManager.Instance.playPortalTeleport();

        float halfDuration = portalWarpDuration * 0.5f;

        float elapsed = 0f;
        while (elapsed < halfDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / halfDuration);
            float easeIn = t * t;

            float scale = 1f - easeIn;
            transform.localScale = new Vector3(scale, scale, 1f);
            transform.localRotation = Quaternion.Euler(0f, 0f, Mathf.Lerp(0f, 180f, easeIn));

            yield return null;
        }

        transform.position = desPos;

        elapsed = 0f;
        while (elapsed < halfDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / halfDuration);
            float c1 = 1.4f;
            float c3 = c1 + 1f;
            float easeOutBack = 1f + c3 * Mathf.Pow(t - 1f, 3f) + c1 * Mathf.Pow(t - 1f, 2f);

            transform.localScale = new Vector3(easeOutBack, easeOutBack, 1f);
            transform.localRotation = Quaternion.Euler(0f, 0f, Mathf.Lerp(-180f, 0f, t));

            yield return null;
        }

        transform.localScale = Vector3.one;
        transform.localRotation = Quaternion.identity;
    }
}