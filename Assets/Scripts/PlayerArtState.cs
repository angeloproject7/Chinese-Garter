using UnityEngine;

/// <summary>
/// Drives the hero's Animator (Resources/Animations/Boy.controller) from what the player is
/// really doing. It is visual only: it reads the Rigidbody2D, PlayerJump and PlayerMovement
/// and never writes physics or game state.
///
/// Rig (built by GameManager.BuildPlayerRig, saved in the scene):
///   Player (Rigidbody2D, 1x1 BoxCollider2D)  - physics never rotates
///     PlayerArt   - feet on the collider bottom, size, and facing (scale X sign)
///       Spin      - whole-body rotation for CARTWHEEL / SIRKO, driven here from the real
///                   takeoff time and planned air time, so the turn ends exactly at landing
///         Pose    - Animator: bob / squash / lean / shake / tuck / leg swaps around the feet
///           Sprite - SpriteRenderer, pose sprite (Boy_Idle / Boy_Jump / Boy_Sad / Boy_Celebrate)
///
/// Animator parameters: Speed (float, |vx|), RunSpeed (float, run-cycle playback rate),
/// Grounded (bool), VSpeed (float), Technique (int 0-3), Hurt (bool), Win (bool).
/// States: Idle, Run, Jump, Scissor, Cartwheel, Sirko, Land, Hurt, Win.
/// If no controller is available the sprites are swapped directly instead.
/// </summary>
public class PlayerArtState : MonoBehaviour
{
    public enum Pose { Idle, Jump, Celebrate, Sad }

    public const string ControllerPath = "Animations/Boy";

    static readonly int SpeedId = Animator.StringToHash("Speed");
    static readonly int GroundedId = Animator.StringToHash("Grounded");
    static readonly int VSpeedId = Animator.StringToHash("VSpeed");
    static readonly int HurtId = Animator.StringToHash("Hurt");
    static readonly int WinId = Animator.StringToHash("Win");
    static readonly int TechniqueId = Animator.StringToHash("Technique");
    static readonly int RunSpeedId = Animator.StringToHash("RunSpeed");
    static readonly int SkillSpeedId = Animator.StringToHash("SkillSpeed");

    [Tooltip("Horizontal speed above which the run cycle plays.")]
    public float runThreshold = 0.1f;

    private Rigidbody2D body;
    private PlayerJump jump;
    private PlayerMovement movement;
    private JumpTechniques techniques;
    private AcrobaticTechnique acrobatics;
    private Transform spin;
    private int airTechnique;
    private float seenTakeoff = -1f;
    private Transform facingRoot;
    private Animator animator;
    private SpriteRenderer art;
    private float baseScaleX = 1f;

    private bool win;
    private float hurtUntil = -1f; // < 0 none, 0 = until ClearPose, else unscaled time
    private bool hurtForever;

    private Sprite idle, jumpSprite, celebrate, sad;

    /// <summary>Hooks the driver to the player rig (called by GameManager at runtime).</summary>
    public void Init(Transform playerRoot, Transform artRoot, Animator anim, SpriteRenderer spriteRenderer)
    {
        body = playerRoot.GetComponent<Rigidbody2D>();
        jump = playerRoot.GetComponent<PlayerJump>();
        movement = playerRoot.GetComponent<PlayerMovement>();
        techniques = playerRoot.GetComponent<JumpTechniques>();
        acrobatics = playerRoot.GetComponent<AcrobaticTechnique>();
        spin = artRoot.Find("Spin");
        facingRoot = artRoot;
        animator = anim;
        art = spriteRenderer;
        baseScaleX = Mathf.Abs(artRoot.localScale.x);

        idle = Resources.Load<Sprite>("UI/Icons/Boy_Idle");
        jumpSprite = Resources.Load<Sprite>("UI/Icons/Boy_Jump");
        celebrate = Resources.Load<Sprite>("UI/Icons/Boy_Celebrate");
        sad = Resources.Load<Sprite>("UI/Icons/Boy_Sad");

        if (animator != null && animator.runtimeAnimatorController == null)
            animator.runtimeAnimatorController = Resources.Load<RuntimeAnimatorController>(ControllerPath);

        if (animator == null || animator.runtimeAnimatorController == null)
            Debug.LogWarning("[PlayerArtState] No Boy animator controller - using sprite swaps");
    }

    /// <summary>Celebrate = Win until ClearPose. Sad = hurt reaction (duration 0 = until ClearPose).</summary>
    public void Hold(Pose pose, float duration = 0f)
    {
        if (pose == Pose.Celebrate)
        {
            win = true;
            hurtUntil = -1f;
            hurtForever = false;
        }
        else if (pose == Pose.Sad)
        {
            win = false;
            hurtForever = duration <= 0f;
            hurtUntil = hurtForever ? 0f : Time.unscaledTime + duration;
        }
    }

    public void ClearPose()
    {
        win = false;
        hurtUntil = -1f;
        hurtForever = false;
    }

    public bool IsHurt
    {
        get { return hurtForever || (hurtUntil > 0f && Time.unscaledTime < hurtUntil); }
    }

    private void LateUpdate()
    {
        if (body == null)
            return;

        Vector2 v = body.linearVelocity;
        bool grounded = jump != null ? jump.IsGrounded : Mathf.Abs(v.y) < 0.6f;
        bool hurt = IsHurt;
        if (!hurt && hurtUntil > 0f)
            hurtUntil = -1f;

        // Facing follows the requested direction (keeps the last one when stopping).
        if (facingRoot != null && movement != null && !hurt && !win)
        {
            Vector3 s = facingRoot.localScale;
            s.x = baseScaleX * (movement.Facing < 0f ? -1f : 1f);
            facingRoot.localScale = s;
        }

        // Technique of the attempt in progress. CARTWHEEL / SIRKO are always drawn as themselves
        // (they run their own movement even when fumbled - a fumble only costs height).
        if (grounded)
            airTechnique = 0;
        else if (jump != null && techniques != null && jump.LastTakeoffTime != seenTakeoff)
        {
            seenTakeoff = jump.LastTakeoffTime;
            airTechnique = (int)techniques.LastTechnique;
        }

        UpdateSpin(grounded);

        if (animator != null && animator.runtimeAnimatorController != null)
        {
            animator.SetFloat(SpeedId, grounded ? Mathf.Abs(v.x) : 0f);
            animator.SetFloat(RunSpeedId, Mathf.Clamp(Mathf.Abs(v.x) / 3f, 0.8f, 1.8f));
            animator.SetInteger(TechniqueId, airTechnique);
            // Skill clips are 1 s long; play them over the real duration of the move.
            animator.SetFloat(SkillSpeedId, acrobatics != null && acrobatics.Active ? 1f / Mathf.Max(0.2f, acrobatics.Duration) : 1f);
            animator.SetBool(GroundedId, grounded);
            animator.SetFloat(VSpeedId, v.y);
            animator.SetBool(HurtId, hurt);
            animator.SetBool(WinId, win);
            return;
        }

        // Fallback without an Animator: plain sprite swaps.
        if (art == null)
            return;

        Sprite target = idle;
        if (win) target = celebrate;
        else if (hurt) target = sad;
        else if (!grounded) target = jumpSprite;

        if (target != null && art.sprite != target)
            art.sprite = target;
    }

    /// <summary>
    /// Whole-body pose for CARTWHEEL (star wheeling over its hands, turned about the feet = the
    /// collider point) and SIRKO (tucked somersault about the body centre). The angle, scale and
    /// pivot come from AcrobaticTechnique, the same numbers that move the Rigidbody2D, so the drawn
    /// body and the collider stay together. The Rigidbody2D and collider are never rotated.
    /// </summary>
    private void UpdateSpin(bool grounded)
    {
        if (spin == null)
            return;

        float angle = 0f, scale = 1f, pivot = 0f;
        if (acrobatics != null && acrobatics.Active)
        {
            // PlayerArt is mirrored (negative X scale) when facing left; a mirrored parent
            // reverses the sense of a local rotation, so convert the world angle.
            float mirror = facingRoot != null && facingRoot.localScale.x < 0f ? -1f : 1f;
            angle = acrobatics.VisualAngle * mirror;
            scale = acrobatics.VisualScale;
            pivot = acrobatics.VisualPivot * scale;
        }

        Quaternion r = Quaternion.Euler(0f, 0f, angle);
        Vector3 c = new Vector3(0f, pivot, 0f);
        spin.localRotation = r;
        spin.localScale = new Vector3(scale, scale, 1f);
        spin.localPosition = c - r * c;
    }
}
