using UnityEngine;

/// <summary>
/// Keeps its RectTransform inside Screen.safeArea (notches, punch-hole cameras, gesture bars).
/// HUD and menu controls are parented under the "SafeArea" object this creates; full-screen
/// art and dimming scrims stay on the canvas root so they still reach the screen edges.
/// </summary>
[RequireComponent(typeof(RectTransform))]
public class SafeAreaFitter : MonoBehaviour
{
    private RectTransform rect;
    private Rect lastSafeArea;
    private Vector2Int lastScreen;

    /// <summary>Returns the canvas's SafeArea container, creating it once.</summary>
    public static RectTransform Ensure(Canvas canvas)
    {
        Transform existing = canvas.transform.Find("SafeArea");
        if (existing != null)
            return (RectTransform)existing;

        RectTransform rt = UITheme.CreateUI("SafeArea", canvas.transform);
        UITheme.Stretch(rt);
        rt.gameObject.AddComponent<SafeAreaFitter>();
        return rt;
    }

    private void Awake()
    {
        rect = GetComponent<RectTransform>();
        Apply();
    }

    private void Update()
    {
        if (Screen.safeArea != lastSafeArea ||
            Screen.width != lastScreen.x || Screen.height != lastScreen.y)
        {
            Apply();
        }
    }

    private void Apply()
    {
        lastSafeArea = Screen.safeArea;
        lastScreen = new Vector2Int(Screen.width, Screen.height);

        if (Screen.width <= 0 || Screen.height <= 0)
            return;

        Vector2 min = lastSafeArea.position;
        Vector2 max = lastSafeArea.position + lastSafeArea.size;
        min.x /= Screen.width;
        min.y /= Screen.height;
        max.x /= Screen.width;
        max.y /= Screen.height;

        rect.anchorMin = min;
        rect.anchorMax = max;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }
}
