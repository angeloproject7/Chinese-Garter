using UnityEngine;

/// <summary>
/// Tuning for one difficulty tier (Easy / Normal / Hard).
/// One asset lives in Assets/Resources/Difficulty so the menu can pick it and
/// GameManager can read it after the scene load without scene references.
/// </summary>
[CreateAssetMenu(fileName = "Difficulty", menuName = "Chinese Garter/Difficulty Settings")]
public class DifficultySettings : ScriptableObject
{
    [Header("Identity")]
    public string label = "Normal";

    [Header("Garter progression (world Y)")]
    [Tooltip("Garter height on round 1.")]
    public float startHeight = 0.65f;

    [Tooltip("How much higher the garter gets after every cleared round.")]
    public float heightStep = 0.13f;

    [Tooltip("Safety cap so a round can never be raised out of jump range.")]
    public float maxHeight = 1.9f;

    [Header("Run rules")]
    [Tooltip("Rounds to clear before the victory screen.")]
    public int rounds = 5;

    [Tooltip("Hearts available for this difficulty.")]
    public int lives = 3;

    [Header("Swaying garter")]
    [Tooltip("How far the holders bounce the band UP from the round height on round 1 (world units).")]
    public float swayAmplitude = 0.4f;

    [Tooltip("Extra sway added every round.")]
    public float swayStep = 0.1f;

    [Tooltip("Largest sway allowed on any round.")]
    public float maxSway = 0.8f;

    [Tooltip("Seconds for one full low-high-low bounce of the band.")]
    public float swayPeriod = 2f;

    [Header("Player")]
    [Tooltip("Upward velocity applied by PlayerJump.Jump().")]
    public float jumpForce = 11f;

    [Tooltip("Rigidbody2D gravity multiplier - higher keeps a tall jump snappy.")]
    public float gravityScale = 2f;

    /// <summary>Garter height for a 1-based round number, clamped to maxHeight.</summary>
    public float HeightForRound(int round)
    {
        float height = startHeight + Mathf.Max(0, round - 1) * heightStep;
        return Mathf.Min(height, Mathf.Max(startHeight, maxHeight));
    }

    /// <summary>Sway amplitude (upward only) for a 1-based round number.</summary>
    public float SwayForRound(int round)
    {
        float sway = swayAmplitude + Mathf.Max(0, round - 1) * swayStep;
        return Mathf.Clamp(sway, 0f, Mathf.Max(0f, maxSway));
    }

    /// <summary>Detector tolerance: taller garters need a little more clearance.</summary>
    public float ClearTolerance(int round)
    {
        return Mathf.Lerp(0.05f, 0.35f, 1f - Mathf.Clamp01((round - 1) / (float)Mathf.Max(1, rounds)));
    }
}
