using UnityEngine;

/// <summary>
/// Left / right movement (arrow keys, A/D, or the on-screen arrow buttons) plus the
/// BUWELO running start.
///
/// Buwelo: back away from the middle, turn, and run toward the garter. Holding one direction
/// accelerates from walking speed to sprint speed; Momentum (0-1) grows with both the speed
/// reached and the distance run in one direction, and is reset by stopping, turning around,
/// or jumping. PlayerJump turns Momentum into a limited amount of extra jump height.
///
/// The player stays between the holders (clamped X), so walking never costs a life.
/// In the air there is no steering: the run is converted into a small forward drift.
/// Movement is blocked while GameManager.InputEnabled is false.
/// </summary>
public class PlayerMovement : MonoBehaviour
{
    [Tooltip("Walking speed (world units / s) when starting to move.")]
    public float moveSpeed = 3f;

    [Tooltip("Top running speed reached by holding one direction.")]
    public float sprintSpeed = 5.2f;

    [Tooltip("How fast the run accelerates from moveSpeed to sprintSpeed (units / s^2).")]
    public float acceleration = 7f;

    [Tooltip("Run distance in one direction needed for full momentum.")]
    public float fullRunDistance = 1.0f;

    [Tooltip("Forward drift kept in the air, as a fraction of the run speed (capped by maxAirSpeed).")]
    public float airCarry = 0.25f;
    public float maxAirSpeed = 1.2f;

    [Tooltip("The player can walk between -limitX and +limitX (between the holders).")]
    public float limitX = 1.45f;

    private Rigidbody2D rb;
    private PlayerJump jump;
    private float mobileInput = 0f;
    private float currentSpeed;
    private float runDirection;
    private float runDistance;
    private float runStartX;
    private float airVelocity;
    private bool wasGrounded = true;

    /// <summary>Requested direction this frame: -1, 0 or +1.</summary>
    public float Input01 { get; private set; }

    /// <summary>+1 facing right, -1 facing left.</summary>
    public float Facing { get; private set; }

    /// <summary>Current horizontal ground speed (world units / s).</summary>
    public float Speed { get { return currentSpeed; } }

    /// <summary>Distance run so far in the current direction (world units).</summary>
    public float RunDistance { get { return runDistance; } }

    /// <summary>0 = standing / walking, 1 = full running start (Buwelo ready).</summary>
    public float Momentum
    {
        get
        {
            if (runDirection == 0f || currentSpeed <= moveSpeed + 0.01f)
                return 0f;
            float speed01 = Mathf.Clamp01((currentSpeed - moveSpeed) / Mathf.Max(0.01f, sprintSpeed - moveSpeed));
            float dist01 = Mathf.Clamp01(runDistance / Mathf.Max(0.01f, fullRunDistance));
            return speed01 * dist01;
        }
    }

    /// <summary>
    /// True when the run-up started on one side and heads toward / across the middle of the
    /// garter (a run that started at the middle and goes outward does not count).
    /// </summary>
    public bool RunningTowardGarter
    {
        get { return runDirection != 0f && runStartX * runDirection < -0.05f; }
    }

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        jump = GetComponent<PlayerJump>();
        Facing = 1f;
        currentSpeed = 0f;
    }

    void Update()
    {
        float finalInput = Input.GetAxisRaw("Horizontal");

        if (Mathf.Abs(mobileInput) > 0.01f)
            finalInput = mobileInput;

        if (GameManager.Instance != null && !GameManager.Instance.InputEnabled)
            finalInput = 0f;

        Input01 = Mathf.Abs(finalInput) > 0.01f ? Mathf.Sign(finalInput) : 0f;
        bool grounded = jump == null || jump.IsGrounded;

        // CARTWHEEL / SIRKO move the body themselves; walking input waits until they finish.
        if (jump != null && jump.IsPerformingSkill)
        {
            wasGrounded = false;
            return;
        }

        if (!grounded)
        {
            // Airborne: keep the drift chosen at takeoff (no steering mid-air).
            if (wasGrounded)
                airVelocity = Mathf.Clamp(runDirection * currentSpeed * airCarry, -maxAirSpeed, maxAirSpeed);
            wasGrounded = false;
            ApplyVelocity(airVelocity);
            return;
        }

        if (!wasGrounded)
        {
            // Landed: the run-up is spent.
            ResetMomentum();
            wasGrounded = true;
        }

        if (Input01 != 0f)
        {
            Facing = Input01;

            if (Input01 != runDirection)
            {
                // Started moving or turned around: a new run-up begins at walking speed.
                runDirection = Input01;
                runDistance = 0f;
                runStartX = rb.position.x;
                currentSpeed = moveSpeed;
            }
            else
            {
                currentSpeed = Mathf.MoveTowards(currentSpeed, sprintSpeed, acceleration * Time.deltaTime);
            }
        }
        else
        {
            runDirection = 0f;
            runDistance = 0f;
            currentSpeed = 0f;
        }

        float vx = Input01 * currentSpeed;
        Vector2 p = rb.position;

        // Stop at the edges instead of pushing into them; a blocked run builds nothing.
        if ((p.x <= -limitX && vx < 0f) || (p.x >= limitX && vx > 0f))
        {
            vx = 0f;
            currentSpeed = Input01 != 0f ? moveSpeed : 0f;
            runDistance = 0f;
            runStartX = p.x;
        }
        else
        {
            runDistance += Mathf.Abs(vx) * Time.deltaTime;
        }

        ApplyVelocity(vx);
    }

    void ApplyVelocity(float vx)
    {
        Vector2 p = rb.position;
        if ((p.x <= -limitX && vx < 0f) || (p.x >= limitX && vx > 0f))
            vx = 0f;

        rb.linearVelocity = new Vector2(vx, rb.linearVelocity.y);

        if (Mathf.Abs(p.x) > limitX)
            rb.position = new Vector2(Mathf.Clamp(p.x, -limitX, limitX), p.y);
    }

    /// <summary>Called by PlayerJump at takeoff (momentum is used once) and on respawn.</summary>
    public void ResetMomentum()
    {
        runDistance = 0f;
        if (rb != null) runStartX = rb.position.x;
        if (Input01 == 0f)
        {
            runDirection = 0f;
            currentSpeed = 0f;
        }
        else
        {
            currentSpeed = moveSpeed;
        }
    }

    public void SetMobileMove(float direction)
    {
        mobileInput = direction;
    }

    public void StopMobileMove()
    {
        mobileInput = 0f;
    }

    public void ResetFacing()
    {
        Facing = 1f;
        mobileInput = 0f;
    }
}
