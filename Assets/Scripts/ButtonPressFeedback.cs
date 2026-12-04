using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Squashes a button slightly while it is held so touches feel physical.
/// Added automatically to every button styled through UITheme.StyleButton.
/// Purely visual: it never consumes or changes the button's click events.
/// </summary>
[DisallowMultipleComponent]
public class ButtonPressFeedback : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    public float pressedScale = 0.93f;

    private Vector3 restScale = Vector3.one;
    private bool pressed;
    private Selectable selectable;

    private void Awake()
    {
        selectable = GetComponent<Selectable>();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (selectable != null && !selectable.IsInteractable())
            return;

        // Read the rest scale now: other scripts may legitimately rescale the button
        // (e.g. the selected difficulty is drawn slightly larger).
        if (!pressed)
            restScale = transform.localScale;

        pressed = true;
        transform.localScale = restScale * pressedScale;
    }

    public void OnPointerUp(PointerEventData eventData) { Release(); }

    public void OnPointerExit(PointerEventData eventData) { Release(); }

    private void OnDisable() { Release(); }

    private void Release()
    {
        if (!pressed)
            return;

        pressed = false;
        transform.localScale = restScale;
    }
}
