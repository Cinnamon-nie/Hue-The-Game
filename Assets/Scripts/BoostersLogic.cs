using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BoostersLogic : MonoBehaviour
{
    [Header("Booster Settings")]
    public int stepsBoosterBonus = 10;

    [Header("Reward Settings")]
    public int baseWinPrism = 20;
    public int bonusPrism = 10;

    public struct moveRecord
    {
        public Vector3 prevPos;
        public GameColor prevColor;
        public bool prevHasPaintShield;
        public TileController affectedTile;
        public bool tileWasConsumed;
        public GameColor prevTileColor;
    }

    private Stack<moveRecord> moveHistory = new Stack<moveRecord>();

    private PlayerControl playerControl;
    private BackgroundColorChanger backgroundColorChanger;

    private TextMeshProUGUI undoNumText;
    private TextMeshProUGUI stepsBoosterNumText;
    private Button undoBtn;
    private Button stepsBoosterBtn;

    private void Awake()
    {
        playerControl = GetComponent<PlayerControl>();
    }

    private void Start()
    {
        EconomyManager.initDefaultIfNeeded();
        backgroundColorChanger = FindFirstObjectByType<BackgroundColorChanger>();

        bindBoosterUI();
        refreshBoosterUI();
    }

    private void bindBoosterUI()
    {
        GameObject HUD = GameObject.Find("HUD Canvas");
        if(HUD == null) return;

        Transform undoTr = HUD.transform.Find("BoosterUndoBtn");
        if(undoTr != null)
        {
            undoBtn = undoTr.GetComponent<Button>();
            if(undoBtn != null)
            {
                undoBtn.onClick.RemoveAllListeners();
                undoBtn.onClick.AddListener(useUndoBooster);
            }

            Transform undoNumTr = undoTr.Find("UndoNumText");
            if(undoNumTr != null) undoNumText = undoNumTr.GetComponent<TextMeshProUGUI>();
        }

        Transform stepsTr = HUD.transform.Find("BoosterStepsBtn");
        if(stepsTr != null)
        {
            stepsBoosterBtn = stepsTr.GetComponent<Button>();
            if(stepsBoosterBtn != null)
            {
                stepsBoosterBtn.onClick.RemoveAllListeners();
                stepsBoosterBtn.onClick.AddListener(useStepsBooster);
            }

            Transform stepsNumTr = stepsTr.Find("StepsNumText");
            if(stepsNumTr != null) stepsBoosterNumText = stepsNumTr.GetComponent<TextMeshProUGUI>();
        }
    }

    public void refreshBoosterUI()
    {
        if(undoNumText != null) undoNumText.text = EconomyManager.getUndoCount().ToString();
        if(stepsBoosterNumText != null) stepsBoosterNumText.text = EconomyManager.getStepsBoosterCount().ToString();
    }

    public void recordMoves(moveRecord record)
    {
        moveHistory.Push(record);
    }

    public void markLastTileConsumed()
    {
        if(moveHistory.Count == 0) return;
        moveRecord top = moveHistory.Pop();
        top.tileWasConsumed = true;
        moveHistory.Push(top);
    }

    public void useUndoBooster()
    {
        if(playerControl == null || !playerControl.canUseBooster()) return;
        if(moveHistory.Count == 0)
        {
            Debug.Log("you haven't moved.");
            return;
        }
        if (!EconomyManager.useUndo())
        {
            Debug.Log("no Undo Booster remaining");
            return;
        }

        if (AudioManager.Instance != null) AudioManager.Instance.playUndoBooster();

        moveRecord lastMove = moveHistory.Pop();

        if(lastMove.affectedTile != null && lastMove.tileWasConsumed)
        {
            if (lastMove.affectedTile.tileType == TileType.LayeredPlatform || lastMove.affectedTile.initLayers.Count > 0)
            {
                lastMove.affectedTile.restoreTopLayer();
            }
            else if (lastMove.affectedTile.tileType == TileType.PaintBrush || lastMove.affectedTile.brushHandle != null)
            {
                lastMove.affectedTile.restoreBrush(lastMove.prevTileColor);
            }
            else
            {
                lastMove.affectedTile.Restore();
            }
        }

        playerControl.applyUndoState(lastMove.prevPos, lastMove.prevColor, lastMove.prevHasPaintShield);

        if(backgroundColorChanger != null)
        {
            backgroundColorChanger.setBackgroundColor(lastMove.prevColor);
        }

        refreshBoosterUI();
    }

    public void useStepsBooster()
    {
        if(playerControl == null || !playerControl.canUseBooster()) return;
        if (!EconomyManager.useStepsBooster())
        {
            Debug.Log("no Step Booster remaining");
            return;
        }

        if (AudioManager.Instance != null) AudioManager.Instance.playStepsBooster();

        playerControl.addSteps(stepsBoosterBonus);
        refreshBoosterUI();
    }

    public int rewardWinPrism(int remainingSteps)
    {
        int earnedPrism = baseWinPrism + (remainingSteps > 5 ? bonusPrism : 0);
        EconomyManager.addPrism(earnedPrism);
        Debug.Log($"Earned {earnedPrism} prism! Total: {EconomyManager.getPrism()}");
        return earnedPrism;
    }
}