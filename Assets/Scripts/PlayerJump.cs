using System;
using UnityEngine;

/// <summary>
/// Jumping. Jump() (JUMP button / Space) only works on the ground and while
/// GameManager.InputEnabled. Raises Jumped when the jump starts and Landed when the
/// player touches the ground again; GarterDetector judges each jump between the two.
/// </summary>
public class PlayerJump : MonoBehaviour
{
    public float jumpForce = 11f;

    [Tooltip("Extra jump height (world units) from a full BUWELO running start.")]
    public float buweloMaxBonus = 0.35f;

    public event Action Jumped;
    public event Action Landed;

    private Rigidbody2D rb;
    private PlayerMovement movement;
    private JumpTechniques techniques;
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
    }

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

    public void Jump()
    {
        if (!isGrounded || rb == null)
            return;

        // Locked out during result cards, pause, garter raising and after the run ends.
        if (GameManager.Instance != null && !GameManager.Instance.InputEnabled)
            return;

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
        LastAirTime = 2f * v / Mathf.Max(0.01f, g);
        LastTakeoffTime = Time.time;

        rb.linearVelocity = new Vector2(rb.linearVelocity.x, v);
        isGrounded = false;
        if (body != null)
            takeoffFeet = apexFeet = body.bounds.min.y;

        AudioManager.PlayJump();
        Debug.Log("[PlayerJump] Jumped: v " + v.ToString("0.00") + " (base " + jumpForce + "), momentum " +
                  momentum.ToString("0.00") + ", bonus height " + bonus.ToString("0.00") +
                  (techniques != null ? ", technique " + techniques.Label(techniques.LastTechnique) +
                   (techniques.LastFumbled ? " (fumbled - not enough run-up)" : "") : ""));

        if (Jumped != null)
            Jumped();
    }

    /// <summary>Respawn: stand still on the ground without reporting a landing.</summary>
    public void ResetState()
    {
        if (rb != null)
            rb.linearVelocity = Vector2.zero;
    }

    void OnCollisionEnter2D(Collision2D collision) { CheckGround(collision); }

    void OnCollisionStay2D(Collision2D collision) { CheckGround(collision); }

    /// <summary>Standing = touching the Ground from above (contact normal pointing up).</summary>
    void CheckGround(Collision2D collision)
    {
        if (isGrounded || !collision.gameObject.CompareTag("Ground"))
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
        if (collision.gameObject.CompareTag("Ground"))
            isGrounded = false;
    }
}
