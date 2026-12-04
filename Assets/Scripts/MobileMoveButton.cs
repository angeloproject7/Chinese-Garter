using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>Hold-to-move arrow button. Releasing, sliding off or disabling it stops the player.</summary>
public class MobileMoveButton : MonoBehaviour,
    IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    public PlayerMovement playerMovement;
    public float direction;

    private bool held;

    public void OnPointerDown(PointerEventData eventData)
    {
        if (playerMovement == null)
            playerMovement = FindFirstObjectByType<PlayerMovement>();

        if (playerMovement != null)
        {
            held = true;
            playerMovement.SetMobileMove(direction);
        }
    }

    public void OnPointerUp(PointerEventData eventData) { Release(); }

    public void OnPointerExit(PointerEventData eventData) { Release(); }

    private void OnDisable() { Release(); }

    private void Release()
    {
        if (!held)
            return;

        held = false;
        if (playerMovement != null)
            playerMovement.StopMobileMove();
    }
}
