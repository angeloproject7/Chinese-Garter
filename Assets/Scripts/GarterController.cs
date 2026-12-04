using UnityEngine;

/// <summary>
/// Owns the elastic garter: where it is, how it sways and how it is raised.
///
/// - Round height (centre of the band) comes from DifficultySettings.HeightForRound.
/// - The holders bounce the band UPWARD from that height (sway); sway size and speed also
///   come from DifficultySettings. A jump must be timed for when the band is low.
/// - On a new round the band is raised smoothly (IsRaising) and jumping is blocked meanwhile.
/// - The visible band, the BoxCollider2D on this object and both holders' fists are moved
///   together every frame, so the collision area is always the band the player sees.
/// ExecuteAlways keeps holders and band lined up in Edit mode too (no sway outside Play).
/// </summary>
[ExecuteAlways]
[DisallowMultipleComponent]
[DefaultExecutionOrder(100)] // after HolderAnimator moves the bodies, so the fists never lag
public class GarterController : MonoBehaviour
{
    public GarterHolder leftHolder;
    public GarterHolder rightHolder;
    public SpriteRenderer band;

    [Tooltip("Visible and collision thickness of the elastic (world units).")]
    public float thickness = 0.22f;

    [Tooltip("Seconds the holders take to raise the band for the next round.")]
    public float raiseDuration = 0.9f;

    [Tooltip("Round height shown in Edit mode / before the first round is set.")]
    public float baseHeight = 0.65f;

    private float swayAmplitude;
    private float swayPeriod = 2f;
    private float swayTime;

    private bool raising;
    private float raiseFrom, raiseTo, raiseT;
    private float ampFrom, ampTo;

    private float twangTime = -1f;
    private BoxCollider2D box;

    public bool IsRaising { get { return raising; } }

    /// <summary>Current centre height of the band, including sway and twang.</summary>
    public float CurrentHeight { get; private set; }

    /// <summary>Top edge of the band's collision area (what the player's feet must clear).</summary>
    public float BandTop { get { return CurrentHeight + thickness * 0.5f; } }

    public float SwayAmplitude { get { return swayAmplitude; } }

    /// <summary>Puts the band at a round's height; animate = holders raise it smoothly.</summary>
    public void SetRound(DifficultySettings settings, int round, bool animate)
    {
        float height = settings != null ? settings.HeightForRound(round) : baseHeight;
        float amp = settings != null ? settings.SwayForRound(round) : 0f;
        if (settings != null)
            swayPeriod = Mathf.Max(0.3f, settings.swayPeriod);

        if (animate && Application.isPlaying)
        {
            // Start from where the band is drawn right now (sway included), so it never pops.
            raising = true;
            raiseT = 0f;
            raiseFrom = CurrentHeight > 0.0001f || CurrentHeight < -0.0001f ? CurrentHeight : baseHeight;
            baseHeight = raiseFrom;
            raiseTo = height;
            ampFrom = swayAmplitude;
            ampTo = amp;
        }
        else
        {
            raising = false;
            baseHeight = height;
            swayAmplitude = amp;
        }

        swayTime = 0f; // every round starts with the band at its lowest point
        Apply();
    }

    /// <summary>Short elastic wobble when the player hits the band.</summary>
    public void Twang()
    {
        twangTime = 0f;
    }

    private void Update()
    {
        float dt = Application.isPlaying ? Time.deltaTime : 0f;

        if (raising)
        {
            raiseT += dt / Mathf.Max(0.05f, raiseDuration);
            float k = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(raiseT));
            baseHeight = Mathf.Lerp(raiseFrom, raiseTo, k);
            swayAmplitude = Mathf.Lerp(ampFrom, ampTo, k);
            if (raiseT >= 1f)
                raising = false;
        }
        else
        {
            swayTime += dt;
        }

        if (twangTime >= 0f)
        {
            twangTime += dt;
            if (twangTime > 0.8f)
                twangTime = -1f;
        }
    }

    private void LateUpdate()
    {
        Apply();
    }

    private void Apply()
    {
        // Sway goes from 0 (band at round height) up to +amplitude and back.
        float sway = raising ? 0f : swayAmplitude * 0.5f * (1f - Mathf.Cos(2f * Mathf.PI * swayTime / swayPeriod));
        float twang = twangTime >= 0f ? 0.18f * Mathf.Exp(-twangTime * 5f) * Mathf.Sin(twangTime * 40f) : 0f;
        float y = baseHeight + sway + twang;

        Vector3 left = leftHolder != null ? leftHolder.AimAt(y) : new Vector3(-1.5f, y, 0f);
        Vector3 right = rightHolder != null ? rightHolder.AimAt(y) : new Vector3(1.5f, y, 0f);

        // Fists may not reach exactly (clamped arm); the band follows the fists, not the request.
        y = (left.y + right.y) * 0.5f;
        CurrentHeight = y;

        float width = Mathf.Max(0.1f, Mathf.Abs(right.x - left.x));
        Vector3 mid = new Vector3((left.x + right.x) * 0.5f, y, transform.position.z);

        transform.position = mid;
        transform.rotation = Quaternion.identity;
        transform.localScale = Vector3.one;

        if (box == null)
            box = GetComponent<BoxCollider2D>();
        if (box != null)
        {
            box.offset = Vector2.zero;
            box.size = new Vector2(width, thickness);
        }

        if (band != null)
        {
            band.transform.position = new Vector3(mid.x, y, band.transform.position.z);
            band.drawMode = SpriteDrawMode.Sliced;
            band.size = new Vector2(width + 0.12f, thickness);
        }
    }
}
