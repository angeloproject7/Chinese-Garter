using UnityEngine;

/// <summary>
/// CARTWHEEL and SIRKO movement. These do NOT use the ordinary jump: PlayerJump hands the attempt
/// to Begin() instead of applying its vertical impulse, and this component moves the player along
/// the technique's own path until it is back on the ground.
///
/// The body is driven kinematically (Rigidbody2D set to Kinematic, MovePosition every physics step)
/// and the visual rig is posed from the SAME numbers, so the drawn body and the collider always agree:
///
///   CARTWHEEL - the boy's star pose (arms up, legs apart) wheels sideways over its hands like a
///               rolling star: lunge, hands down on the ground, feet up and over, feet down on the
///               far side. Some limb always touches the ground. The feet (the collider bottom) trace
///               the arc; at the top of the wheel the feet are as high as the technique allows.
///   SIRKO     - crouch, spring up, tuck into a ball and somersault forward (360 degrees), open out
///               and land. The collider bottom stays the lowest point of the tucked ball.
///
/// Success is NOT decided here: GarterDetector compares the real collider with the real band, as
/// for every other jump. The Rigidbody2D never rotates; only the visual Spin child does.
/// </summary>
[DisallowMultipleComponent]
public class AcrobaticTechnique : MonoBehaviour
{
    // Measured on the 1024x1536 pose art, in PlayerArt units (feet = 0): the star pose reaches
    // 15.0 from feet to fists, and its widest limb tips sit about 3.8 to the side of the body axis;
    // the tuck (jump) pose is centred at 7.5.
    const float StarLength = 15.0f;
    const float StarHalfSpread = 3.8f;
    const float TuckCentre = 7.5f;
    const float TuckScale = 0.8f;

    // The feet never swing closer to a holder (x = +-2.7) than this.
    const float FeetSwingLimit = 2.25f;

    static readonly Vector2[] StarTips =
    {
        new Vector2(-3.1f, -StarLength * 0.5f), new Vector2(3.1f, -StarLength * 0.5f),   // feet
        new Vector2(-StarHalfSpread, StarLength * 0.5f), new Vector2(StarHalfSpread, StarLength * 0.5f), // fists
    };

    // Highest the feet midpoint gets over a whole wheel (art units), found once.
    static float starPeak = -1f;

    [Header("Cartwheel")]
    public float cartwheelTime = 0.95f;      // without momentum; a full run-up makes it ~15 % faster
    public float cartwheelTravel = 1.5f;     // sideways distance (world units), + up to 0.5 with momentum

    [Header("Sirko")]
    public float sirkoCrouch = 0.14f;        // seconds of crouch before the spring
    public float sirkoAirTime = 0.82f;
    public float sirkoTravel = 0.8f;         // + up to 0.4 with momentum

    public bool Active { get; private set; }
    public JumpTechniques.Technique Kind { get; private set; }

    /// <summary>0..1 over the whole move (for the Animator: state speed = 1 / Duration).</summary>
    public float Progress { get; private set; }
    public float Duration { get; private set; }

    /// <summary>World-space rotation of the drawn body (degrees, + = counter-clockwise) and its scale.</summary>
    public float VisualAngle { get; private set; }
    public float VisualScale { get; private set; } = 1f;

    /// <summary>Visual rotation pivot above the feet, in PlayerArt units (0 = feet, 7.5 = body centre).</summary>
    public float VisualPivot { get; private set; }

    /// <summary>True while the hands are planted (cartwheel support phase), for debugging / tests.</summary>
    public bool HandsDown { get; private set; }

    Rigidbody2D rb;
    Collider2D col;
    PlayerJump jump;
    float startTime, groundY, startX, endX, dir, targetRise, artScale, halfHeight, starScale;
    RigidbodyType2D savedType;
    System.Action onFinished;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
        jump = GetComponent<PlayerJump>();
    }

    /// <summary>
    /// Starts the move from the ground. rise = how high the feet may get (world units, already
    /// including run-up and technique bonus / fumble), direction = +1 right / -1 left.
    /// </summary>
    public void Begin(JumpTechniques.Technique kind, float rise, float direction, float momentum,
                      float limitX, float playerArtScale, System.Action finished)
    {
        Kind = kind;
        Active = true;
        onFinished = finished;
        dir = direction >= 0f ? 1f : -1f;
        targetRise = Mathf.Max(0.5f, rise);
        artScale = playerArtScale;
        startTime = Time.time;
        Progress = 0f;
        VisualAngle = 0f;
        VisualScale = 1f;

        halfHeight = col != null ? col.bounds.extents.y : 0.5f;
        groundY = col != null ? col.bounds.min.y : rb.position.y - 0.5f;
        startX = rb.position.x;

        float travel;
        if (kind == JumpTechniques.Technique.Cartwheel)
        {
            Duration = cartwheelTime * (1f - 0.15f * momentum);
            travel = cartwheelTravel + 0.5f * momentum;
            VisualPivot = 0f; // rotate about the feet: the collider point itself
            // Size the star so the feet's highest point over the whole wheel equals the allowed rise.
            starScale = targetRise / StarPeak();
        }
        else
        {
            Duration = sirkoCrouch + sirkoAirTime * (1f - 0.1f * momentum);
            travel = sirkoTravel + 0.4f * momentum;
            VisualPivot = TuckCentre;
        }

        endX = Mathf.Clamp(startX + dir * travel, -limitX, limitX);

        savedType = rb.bodyType;
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;
        rb.bodyType = RigidbodyType2D.Kinematic;

        Debug.Log("[AcrobaticTechnique] " + kind + " started: rise " + targetRise.ToString("0.00") +
                  ", from x " + startX.ToString("0.00") + " to " + endX.ToString("0.00") +
                  ", " + Duration.ToString("0.00") + " s (no ordinary jump impulse)");
    }

    /// <summary>Stops immediately (respawn / restart) and gives the body back to physics.</summary>
    public void Cancel()
    {
        if (!Active)
            return;
        Active = false;
        rb.bodyType = savedType;
        rb.linearVelocity = Vector2.zero;
        VisualAngle = 0f;
        VisualScale = 1f;
        HandsDown = false;
    }

    void FixedUpdate()
    {
        if (!Active)
            return;

        float p = Mathf.Clamp01((Time.time - startTime) / Mathf.Max(0.05f, Duration));
        Progress = p;

        Vector2 feet = Kind == JumpTechniques.Technique.Cartwheel ? CartwheelFeet(p) : SirkoFeet(p);
        rb.MovePosition(new Vector2(feet.x, feet.y + halfHeight));

        if (p >= 1f)
            Finish(feet.x);
    }

    // ------------------------------------------------------------------
    // CARTWHEEL: rolling star. theta goes 0 -> 360 (clockwise when moving right).
    // ------------------------------------------------------------------
    Vector2 CartwheelFeet(float p)
    {
        // Short lunge (lean in), then a steady wheel, then step out.
        float wheel = Mathf.Clamp01((p - 0.06f) / 0.88f);
        float eased = Mathf.Lerp(wheel, Mathf.SmoothStep(0f, 1f, wheel), 0.35f);
        float theta = 360f * eased;

        // Scale the star so its inverted feet reach exactly the allowed rise.
        float s = starScale;                         // world units per art unit, for this move
        VisualScale = s / artScale;
        VisualAngle = -dir * theta;

        // Star tips around the body centre (art units): feet at (+-3.1, -7.5), fists at (+-3.8, +7.5).
        float half = StarLength * 0.5f;
        float rad = VisualAngle * Mathf.Deg2Rad;
        float cos = Mathf.Cos(rad), sin = Mathf.Sin(rad);
        float footLowest, handLowest;
        float lowest = LowestTip(sin, cos, out footLowest, out handLowest);
        HandsDown = handLowest < footLowest;

        // Centre sits so the lowest limb tip touches the ground; it travels from start to end.
        float cx = Mathf.Lerp(startX, endX, eased);
        float cy = groundY - lowest * s;

        // Feet midpoint = centre + rotated (0, -half).
        Vector2 feet = new Vector2(cx + half * sin * s, cy - half * cos * s);
        feet.y = Mathf.Max(groundY, feet.y);
        feet.x = Mathf.Clamp(feet.x, -FeetSwingLimit, FeetSwingLimit);
        return feet;
    }

    /// <summary>Lowest star tip (art units, relative to the body centre) after rotation.</summary>
    static float LowestTip(float sin, float cos, out float footLowest, out float handLowest)
    {
        float lowest = 0f;
        footLowest = handLowest = float.MaxValue;
        for (int i = 0; i < StarTips.Length; i++)
        {
            float y = StarTips[i].x * sin + StarTips[i].y * cos;
            lowest = Mathf.Min(lowest, y);
            if (i < 2) footLowest = Mathf.Min(footLowest, y);
            else handLowest = Mathf.Min(handLowest, y);
        }
        return lowest;
    }

    /// <summary>Highest feet height above the ground over a full wheel, in art units.</summary>
    static float StarPeak()
    {
        if (starPeak > 0f)
            return starPeak;
        float half = StarLength * 0.5f, peak = 0f, f, h;
        for (int a = 0; a <= 360; a++)
        {
            float rad = a * Mathf.Deg2Rad;
            float sin = Mathf.Sin(rad), cos = Mathf.Cos(rad);
            peak = Mathf.Max(peak, -LowestTip(sin, cos, out f, out h) - half * cos);
        }
        starPeak = peak;
        return peak;
    }

    // ------------------------------------------------------------------
    // SIRKO: crouch, spring, tucked forward somersault, open out, land.
    // ------------------------------------------------------------------
    Vector2 SirkoFeet(float p)
    {
        float crouch = sirkoCrouch / Duration;
        if (p < crouch)
        {
            VisualAngle = 0f;
            VisualScale = 1f;
            return new Vector2(startX, groundY);
        }

        float q = Mathf.Clamp01((p - crouch) / (1f - crouch));

        // Tuck in quickly after the spring, open out before landing.
        float tuck = Mathf.Clamp01(q / 0.15f) * Mathf.Clamp01((1f - q) / 0.15f);
        VisualScale = Mathf.Lerp(1f, TuckScale, tuck);
        VisualAngle = -dir * 360f * Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((q - 0.06f) / 0.8f));

        // Lowest body point follows a parabola peaking at the allowed rise. Rotating about the body
        // centre, the lowest point is about TuckCentre * scale below the centre at any angle, and the
        // collider bottom is kept there - so the drawn ball and the collider clear (or hit) together.
        float h = targetRise * 4f * q * (1f - q);
        float x = Mathf.Lerp(startX, endX, q);
        return new Vector2(x, groundY + h);
    }

    void Finish(float x)
    {
        Active = false;
        HandsDown = false;
        VisualAngle = 0f;
        VisualScale = 1f;
        rb.bodyType = savedType;
        rb.linearVelocity = Vector2.zero;
        rb.position = new Vector2(x, groundY + halfHeight);

        Debug.Log("[AcrobaticTechnique] " + Kind + " finished at x " + x.ToString("0.00"));
        if (onFinished != null)
            onFinished();
    }
}
