using UnityEngine;

/// <summary>
/// Reactions of one garter holder: Holding (idle), Cheering, Celebrating, Concerned, Raising.
///
/// The holder art (Holder_Body) has one fixed happy face and its free arm is painted into the
/// body, so reactions are body animation: breathing, bounces, hops, leans, a small recoil.
/// Only the holder's root moves; GarterController re-aims the holding Arm at the band every
/// frame (GarterHolder.AimAt), so the fist stays on the band end whatever the body does.
/// During a jump attempt GameManager puts both holders in Holding so the scene stays calm.
/// Visual only: never touches the band height, colliders or game state.
/// </summary>
[DisallowMultipleComponent]
public class HolderAnimator : MonoBehaviour
{
    public enum Mood { Holding, Cheering, Celebrating, Concerned, Raising }

    [Tooltip("Phase offset so the two kids do not move in perfect lockstep.")]
    public float phase = 0f;

    public Mood Current { get; private set; }

    private Vector3 basePosition;
    private Vector3 baseScale;
    private bool captured;
    private float moodTime;
    private float timedUntil = -1f;
    private Mood afterTimed = Mood.Holding;
    private float weight; // blends motion in/out so mood changes never pop

    private void Start()
    {
        Capture();
    }

    /// <summary>Remembers the placed pose (GameManager positions the holder before Start).</summary>
    public void Capture()
    {
        basePosition = transform.position;
        baseScale = transform.localScale;
        captured = true;
    }

    public void SetMood(Mood mood)
    {
        timedUntil = -1f;
        if (mood == Current)
            return;
        Current = mood;
        moodTime = 0f;
    }

    /// <summary>Plays a mood for a while, then returns to another one.</summary>
    public void PlayFor(Mood mood, float seconds, Mood then)
    {
        SetMood(mood);
        timedUntil = Time.unscaledTime + seconds;
        afterTimed = then;
    }

    private void LateUpdate()
    {
        if (!captured)
            return;

        float dt = Time.unscaledDeltaTime; // keeps reacting under the paused result cards
        moodTime += dt;

        if (timedUntil > 0f && Time.unscaledTime >= timedUntil)
            SetMood(afterTimed);

        weight = Mathf.MoveTowards(weight, 1f, dt * 4f);
        float t = Time.unscaledTime + phase;
        float face = Mathf.Sign(baseScale.x); // +1 left holder (faces right), -1 mirrored

        float y = 0f, lean = 0f, sx = 1f, sy = 1f;

        switch (Current)
        {
            case Mood.Holding:
                // Breathing.
                sy = 1f + 0.012f * Mathf.Sin(t * 2.4f);
                sx = 1f - 0.006f * Mathf.Sin(t * 2.4f);
                break;

            case Mood.Cheering:
                // Light, quick encouraging bounces with a little sway toward the player.
                y = 0.06f * Mathf.Abs(Mathf.Sin(t * 7f));
                lean = -face * 3f * Mathf.Sin(t * 3.5f);
                sy = 1f + 0.02f * Mathf.Sin(t * 14f);
                break;

            case Mood.Celebrating:
                // Excited hops, leaning in toward the player.
                y = 0.16f * Mathf.Abs(Mathf.Sin(t * 8f));
                lean = -face * (4f + 3f * Mathf.Sin(t * 8f));
                sy = 1f + 0.03f * Mathf.Sin(t * 16f);
                sx = 1f - 0.015f * Mathf.Sin(t * 16f);
                break;

            case Mood.Concerned:
                // Small surprised recoil, then a gentle encouraging nod-sway.
                float recoil = Mathf.Exp(-moodTime * 4f);
                lean = face * 6f * recoil + face * 1.5f * Mathf.Sin(moodTime * 5f) * (1f - recoil);
                y = -0.04f * recoil;
                sy = 1f - 0.03f * recoil;
                break;

            case Mood.Raising:
                // Stretch up on the toes while lifting the band.
                y = 0.05f * Mathf.Clamp01(moodTime * 3f);
                sy = 1f + 0.025f * Mathf.Clamp01(moodTime * 3f);
                lean = face * 2f * Mathf.Sin(moodTime * 6f) * Mathf.Exp(-moodTime * 2f);
                break;
        }

        transform.position = basePosition + new Vector3(0f, y * weight, 0f);
        transform.localRotation = Quaternion.Euler(0f, 0f, lean * weight);
        transform.localScale = new Vector3(baseScale.x * Mathf.Lerp(1f, sx, weight),
                                           baseScale.y * Mathf.Lerp(1f, sy, weight), baseScale.z);
    }
}
