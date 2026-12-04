using UnityEngine;

/// <summary>
/// Judges every jump against the real (swaying) garter, exactly once:
/// - a jump starts (PlayerJump.Jumped) -> an attempt is open;
/// - while airborne, if the player's FEET (collider bottom) rise above the band's top
///   edge as it is at that moment, the attempt counts as cleared;
/// - on landing (PlayerJump.Landed) the attempt is resolved: cleared -> LevelCleared(),
///   otherwise the player went into the band -> LoseLife("YOU HIT THE GARTER").
/// Walking never touches the garter (it is above head height), and there is no other
/// way to lose a life.
/// </summary>
public class GarterDetector : MonoBehaviour
{
    [Tooltip("Leeway when comparing the player's feet with the band top (world units).")]
    public float clearTolerance = 0.02f;

    public GarterController garter;
    public PlayerJump playerJump;

    private Collider2D playerCollider;
    private bool attemptOpen;
    private bool cleared;
    private bool overBand;
    private float bestMargin;

    /// <summary>True between a jump and its landing.</summary>
    public bool AttemptOpen { get { return attemptOpen; } }

    /// <summary>Feet height above the band top at the best moment of the current/last jump.</summary>
    public float BestMargin { get { return bestMargin; } }

    public bool ClearedThisJump { get { return cleared; } }

    private void Awake()
    {
        if (garter == null)
            garter = GetComponent<GarterController>();
    }

    private void OnEnable()
    {
        Bind();
    }

    private void OnDisable()
    {
        if (playerJump != null)
        {
            playerJump.Jumped -= OnJumped;
            playerJump.Landed -= OnLanded;
        }
    }

    public void Bind()
    {
        if (playerJump == null)
            playerJump = FindFirstObjectByType<PlayerJump>();

        if (playerJump == null)
            return;

        playerCollider = playerJump.GetComponent<Collider2D>();
        playerJump.Jumped -= OnJumped;
        playerJump.Landed -= OnLanded;
        playerJump.Jumped += OnJumped;
        playerJump.Landed += OnLanded;
    }

    private void OnJumped()
    {
        attemptOpen = true;
        cleared = false;
        overBand = false;
        bestMargin = float.NegativeInfinity;
        Track();
    }

    private void FixedUpdate() { Track(); }

    private void Update() { Track(); }

    private void Track()
    {
        if (!attemptOpen || playerCollider == null)
            return;

        // Only the part of the jump spent over the elastic counts (between the two fists).
        if (!IsOverBand())
            return;
        overBand = true;

        float margin = playerCollider.bounds.min.y - BandTop();
        if (margin > bestMargin)
            bestMargin = margin;

        if (!cleared && margin > -clearTolerance)
        {
            cleared = true;
            Debug.Log("[GarterDetector] Feet over the band (feet " + playerCollider.bounds.min.y.ToString("0.00") +
                      ", band top " + BandTop().ToString("0.00") + ")");
        }
    }

    private void OnLanded()
    {
        if (!attemptOpen)
            return;

        attemptOpen = false;

        if (GameManager.Instance == null)
            return;

        if (!overBand)
        {
            // Jumped beside the garter (past a fist): no verdict, just a hop.
            Debug.Log("[GarterDetector] Jump was not over the garter - no verdict");
            return;
        }

        if (cleared)
        {
            Debug.Log("[GarterDetector] CLEARED - best margin " + bestMargin.ToString("0.00"));
            GameManager.Instance.LevelCleared();
        }
        else
        {
            Debug.Log("[GarterDetector] HIT - feet stayed " + (-bestMargin).ToString("0.00") + " below the band top");
            if (garter != null)
                garter.Twang();
            GameManager.Instance.LoseLife(GameManager.ReasonHitGarter);
        }
    }

    /// <summary>True while the player's centre is between the fists (with a small margin).</summary>
    public bool IsOverBand()
    {
        if (playerCollider == null)
            return false;
        Collider2D band = GetComponent<Collider2D>();
        if (band == null)
            return true;
        Bounds b = band.bounds;
        float x = playerCollider.bounds.center.x;
        return x >= b.min.x + 0.1f && x <= b.max.x - 0.1f;
    }

    private float BandTop()
    {
        if (garter != null)
            return garter.BandTop;

        Collider2D band = GetComponent<Collider2D>();
        return band != null ? band.bounds.max.y : transform.position.y;
    }

    /// <summary>Cancels any open attempt (respawn, new round).</summary>
    public void ResetDetector()
    {
        attemptOpen = false;
        cleared = false;
    }
}
