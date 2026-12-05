using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// Bottom-left movement joystick (landscape HUD). Touch anywhere in its zone and drag left or
/// right: the knob follows the finger along a horizontal track and the player walks / runs in that
/// direction (PlayerMovement.SetMobileMove). Releasing, cancelling or disabling it stops the player.
/// Movement in the game is horizontal only, so the vertical drag is ignored.
/// Runs on the zone object (transparent Image = touch area) with children Track and Track/Knob.
/// </summary>
[DisallowMultipleComponent]
public class VirtualJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    public PlayerMovement playerMovement;
    public RectTransform track;
    public RectTransform knob;

    [Tooltip("Knob travel each side of the centre, in canvas units.")]
    public float radius = 120f;
    [Range(0f, 0.9f)]
    [Tooltip("Share of the travel that counts as 'not moving'.")]
    public float deadZone = 0.22f;

    /// <summary>-1 .. 1, current horizontal deflection (0 when released).</summary>
    public float Value { get; private set; }

    private int pointerId = int.MinValue;
    private float sentDirection;

    public void OnPointerDown(PointerEventData eventData)
    {
        if (pointerId != int.MinValue)
            return; // one finger at a time; a second finger may press JUMP
        pointerId = eventData.pointerId;
        UpdateKnob(eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (eventData.pointerId == pointerId)
            UpdateKnob(eventData);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (eventData.pointerId == pointerId)
            Release();
    }

    private void OnDisable()
    {
        Release();
    }

    private void UpdateKnob(PointerEventData eventData)
    {
        if (track == null)
            return;

        Vector2 local;
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(track, eventData.position,
                                                                     eventData.pressEventCamera, out local))
            return;

        float x = Mathf.Clamp(local.x, -radius, radius);
        Value = radius > 0.01f ? x / radius : 0f;
        if (knob != null)
            knob.anchoredPosition = new Vector2(x, 0f);

        float direction = Mathf.Abs(Value) < deadZone ? 0f : Mathf.Sign(Value);
        Send(direction);
    }

    private void Release()
    {
        pointerId = int.MinValue;
        Value = 0f;
        if (knob != null)
            knob.anchoredPosition = Vector2.zero;
        Send(0f);
    }

    private void Send(float direction)
    {
        if (direction == sentDirection)
            return;
        sentDirection = direction;

        if (playerMovement == null)
            playerMovement = FindFirstObjectByType<PlayerMovement>();
        if (playerMovement == null)
            return;

        if (direction == 0f)
            playerMovement.StopMobileMove();
        else
            playerMovement.SetMobileMove(direction);
    }
}
