using System;
using UnityEngine;

/// <summary>
/// Jumping. Jump() (JUMP button / Space) only works on the ground and while
/// GameManager.InputEnabled. Raises Jumped when the attempt starts and Landed when the
/// player is on the ground again; GarterDetector judges each attempt between the two.
///
/// NORMAL and SCISSOR use the ordinary vertical jump (impulse + gravity).
/// CARTWHEEL and SIRKO do NOT: the attempt is handed to AcrobaticTechnique, which moves the
/// player along the technique's own path (no vertical impulse is applied here).
/// </summary>
public class PlayerJump : MonoBehaviour
{
    public float jumpForce = 11f;

    [Tooltip("Extra jump height (world units) from a full BUWELO running start.")]
    public float buweloMaxBonus = 0.35f;

    /// <summary>Measured: an impulse jump reaches this share of the ideal v^2/2g.</summary>
    public const float RealJumpLoss = 0.964f;

    public event Action Jumped;
    public event Action Landed;

    private Rigidbody2D rb;
    private PlayerMovement movement;
    private JumpTechniques techniques;
    private AcrobaticTechnique acrobatics;
    private bool isGrounded;

    private Collider2D body;
    private float takeoffFeet, apexFeet;

    public bool IsGrounded { get { return isGrounded; } }

    /// <summary>Measured height gained by the feet in the current / last jump (world units).</summary>
    public float LastJumpHeight { get { return apexFeet - takeoffFeet; } }

    /// <summary>Highest feet position (world y) reached in the current / last jump.</summary>
    public float LastApexFeet { get { return apexFeet; } }

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        body = GetComponent<Collider2D>();
        movement = GetComponent<PlayerMovement>();
        techniques = GetComponent<JumpTechniques>();
        acrobatics = GetComponent<AcrobaticTechnique>();
    }

    /// <summary>True while a CARTWHEEL / SIRKO move is in progress.</summary>
    public bool IsPerformingSkill { get { return acrobatics != null && acrobatics.Active; } }

    /// <summary>Whether the last attempt used the ordinary vertical jump impulse (false for CARTWHEEL / SIRKO).</summary>
    public bool LastUsedJumpImpulse { get; private set; }

    /// <summary>Momentum (0-1) used by the current / last jump.</summary>
    public float LastMomentum { get; private set; }

    /// <summary>Planned extra height of the current / last jump (Buwelo + technique), world units.</summary>
    public float LastBonusHeight { get; private set; }

    /// <summary>Planned time in the air of the current / last jump (s), for animation sync.</summary>
    public float LastAirTime { get; private set; }

    /// <summary>Time.time at the last takeoff.</summary>
    public float LastTakeoffTime { get; private set; }

    void FixedUpdate()
    {
        if (!isGrounded && body != null)
            apexFeet = Mathf.Max(apexFeet, body.bounds.min.y);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow))
        {
            Jump();
        }
    }

    /// <summary>JUMP button / Space: jumps with the armed technique (NORMAL unless 1-4 was pressed).</summary>
    public void Jump()
    {
        TryJump();
    }

    /// <summary>
    /// Skill buttons (SCISSOR / CARTWHEEL / SIRKO): performs that technique right away.
    /// A locked technique does nothing; if the jump cannot happen now (in the air, card open,
    /// garter raising) the selection goes back to NORMAL so it never leaks into a later JUMP.
    /// </summary>
    public bool JumpWith(JumpTechniques.Technique technique)
    {
        if (techniques != null)
        {
            if (!techniques.IsUnlocked(technique))
                return false;
            techniques.Select(technique);
        }

        bool jumped = TryJump();
        if (!jumped && techniques != null)
            techniques.Select(JumpTechniques.Technique.Normal);
        return jumped;
    }

    bool TryJump()
    {
        if (!isGrounded || rb == null)
            return false;

        // Locked out during result cards, pause, garter raising and after the run ends.
        if (GameManager.Instance != null && !GameManager.Instance.InputEnabled)
            return false;

        // Buwelo: a running start toward the garter adds a limited amount of height.
        float momentum = movement != null && movement.RunningTowardGarter ? movement.Momentum : 0f;
        float bonus = momentum * buweloMaxBonus;

        // Technique: proper execution adds a little, a fumbled acrobatic move costs height.
        if (techniques != null)
            bonus += techniques.ResolveBonus(momentum);

        // Same physics, higher launch speed: v^2 = v0^2 + 2 g h (never below 80% of the base jump).
        float g = Mathf.Abs(Physics2D.gravity.y) * rb.gravityScale;
        float v = Mathf.Sqrt(Mathf.Max(jumpForce * jumpForce * 0.64f, jumpForce * jumpForce + 2f * g * bonus * 1.02f));

        LastMomentum = momentum;
        LastBonusHeight = bonus;
        LastTakeoffTime = Time.time;
        isGrounded = false;
        if (body != null)
            takeoffFeet = apexFeet = body.bounds.min.y;

        if (acrobatics == null)
            acrobatics = GetComponent<AcrobaticTechnique>();
        JumpTechniques.Technique technique = techniques != null ? techniques.LastTechnique : JumpTechniques.Technique.Normal;
        bool acrobatic = acrobatics != null &&
                         (technique == JumpTechniques.Technique.Cartwheel || technique == JumpTechniques.Technique.Sirko);

        if (acrobatic)
        {
            // Own movement, no vertical impulse. Same height budget as the jump would have had
            // (rise = v^2 / 2g), so the rounds stay exactly as fair as before.
            // The real jump reaches 96.4 % of v^2/2g (physics stepping; measured in Play mode:
            // Normal 2.92 vs 3.03), so the move gets exactly the height the jump would really reach.
            float rise = RealJumpLoss * v * v / (2f * Mathf.Max(0.01f, g));
            float direction = movement != null && movement.Input01 != 0f ? movement.Input01
                            : (movement != null ? movement.Facing : 1f);
            float limit = movement != null ? movement.limitX : 1.45f;
            Transform art = transform.Find("PlayerArt");
            float artScale = art != null ? Mathf.Abs(art.localScale.x) : 0.2695f;

            LastUsedJumpImpulse = false;
            acrobatics.Begin(technique, rise, direction, momentum, limit, artScale, ForceLand);
            LastAirTime = acrobatics.Duration;

            AudioManager.PlayJump();
            Debug.Log("[PlayerJump] " + techniques.Label(technique) + " started (no jump impulse): rise " +
                      rise.ToString("0.00") + ", momentum " + momentum.ToString("0.00") +
                      (techniques.LastFumbled ? " (fumbled - not enough run-up)" : ""));
            if (Jumped != null)
                Jumped();
            return true;
        }

        LastUsedJumpImpulse = true;
        LastAirTime = 2f * v / Mathf.Max(0.01f, g);
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, v);

        AudioManager.PlayJump();
        Debug.Log("[PlayerJump] Jumped: v " + v.ToString("0.00") + " (base " + jumpForce + "), momentum " +
                  momentum.ToString("0.00") + ", bonus height " + bonus.ToString("0.00") +
                  (techniques != null ? ", technique " + techniques.Label(techniques.LastTechnique) +
                   (techniques.LastFumbled ? " (fumbled - not enough run-up)" : "") : ""));

        if (Jumped != null)
            Jumped();
        return true;
    }

    /// <summary>Respawn: stand still on the ground without reporting a landing.</summary>
    public void ResetState()
    {
        if (acrobatics != null)
            acrobatics.Cancel();
        if (rb != null)
            rb.linearVelocity = Vector2.zero;
    }

    /// <summary>
    /// End of a CARTWHEEL / SIRKO: AcrobaticTechnique has put the feet back on the ground, so the
    /// landing is reported now (the Kinematic move produces no ground contact of its own).
    /// </summary>
    void ForceLand()
    {
        if (isGrounded)
            return;
        isGrounded = true;
        if (Landed != null)
            Landed();
    }

    void OnCollisionEnter2D(Collision2D collision) { CheckGround(collision); }

    void OnCollisionStay2D(Collision2D collision) { CheckGround(collision); }

    /// <summary>Standing = touching the Ground from above (contact normal pointing up).</summary>
    void CheckGround(Collision2D collision)
    {
        if (isGrounded || IsPerformingSkill || !collision.gameObject.CompareTag("Ground"))
            return;

        if (rb != null && rb.linearVelocity.y > 0.5f)
            return; // still on the way up

        for (int i = 0; i < collision.contactCount; i++)
        {
            if (collision.GetContact(i).normal.y > 0.5f)
            {
                isGrounded = true;
                if (Landed != null)
                    Landed();
                return;
            }
        }
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground") && !IsPerformingSkill)
            isGrounded = false;
    }
}
