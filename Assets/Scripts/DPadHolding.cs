using UnityEngine;
using UnityEngine.EventSystems;

public class DPadHolding : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    public enum Direction { Up, Down, Left, Right }
    public Direction buttonDirection;

    private PlayerControl player;

    private void Start()
    {
        player = FindFirstObjectByType<PlayerControl>();
    }

    private Vector2 GetDirectionVector()
    {
        return buttonDirection switch
        {
            Direction.Up => Vector2.up,
            Direction.Down => Vector2.down,
            Direction.Left => Vector2.left,
            Direction.Right => Vector2.right,
            _ => Vector2.zero
        };
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (player == null) player = FindFirstObjectByType<PlayerControl>();
        if (player != null)
        {
            player.StartHoldMove(GetDirectionVector());
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (player != null)
        {
            player.StopHoldMove(GetDirectionVector());
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (player != null)
        {
            player.StopHoldMove(GetDirectionVector());
        }
    }

    private void OnDisable()
    {
        if (player != null)
        {
            player.StopHoldMove(GetDirectionVector());
        }
    }
}