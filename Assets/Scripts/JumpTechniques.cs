using System;
using UnityEngine;

/// <summary>
/// Advanced jumping techniques (Freestyle): NORMAL, SCISSOR, CARTWHEEL, SIRKO.
///
/// - Which ones are available depends on how high the band is compared with the hero's
///   real drawn height (GameManager calls UpdateUnlocks every round).
/// - The selected technique changes the real jump: each adds a little height when done
///   properly, the acrobatic ones need a running start (Buwelo momentum) or they are
///   "fumbled" and the jump comes out lower. Nothing here decides success: the
///   GarterDetector still checks the real collider against the real band.
/// - Landscape HUD: four separate buttons (JUMP, SCISSOR, CARTWHEEL, SIRKO). A skill button calls
///   PlayerJump.JumpWith(technique), which selects it and jumps at once. A selection is used by ONE
///   jump and then goes back to NORMAL, so the plain JUMP button is always a normal jump.
/// - Keys 1-4 arm a technique for the next jump (keyboard testing).
/// </summary>
[DisallowMultipleComponent]
public class JumpTechniques : MonoBehaviour
{
    public enum Technique { Normal = 0, Scissor = 1, Cartwheel = 2, Sirko = 3 }

    [Serializable]
    public struct Spec
    {
        public string label;
        [Tooltip("Band height above the ground, as a fraction of the hero's drawn height, that unlocks it.")]
        public float unlockAtHeightFraction;
        [Tooltip("Buwelo momentum (0-1) needed to perform it properly.")]
        public float momentumNeeded;
        [Tooltip("Extra jump height (world units) when performed properly.")]
        public float bonusHeight;
        [Tooltip("Height change (world units, negative) when performed without enough momentum.")]
        public float fumblePenalty;
    }

    // Tuned against the measured jumps (feet rise 2.55 / 2.92 / 3.24) and the round heights:
    // waist ~0.55, chest ~0.62, shoulders ~0.68 of the hero's 3.98-unit drawn height.
    public Spec[] specs =
    {
        new Spec { label = "NORMAL",    unlockAtHeightFraction = 0f,    momentumNeeded = 0f,   bonusHeight = 0f,    fumblePenalty = 0f },
        new Spec { label = "SCISSOR",   unlockAtHeightFraction = 0.55f, momentumNeeded = 0f,   bonusHeight = 0.10f, fumblePenalty = 0f },
        new Spec { label = "CARTWHEEL", unlockAtHeightFraction = 0.62f, momentumNeeded = 0.4f, bonusHeight = 0.20f, fumblePenalty = -0.15f },
        new Spec { label = "SIRKO",     unlockAtHeightFraction = 0.68f, momentumNeeded = 0.8f, bonusHeight = 0.30f, fumblePenalty = -0.25f },
    };

    public Technique Selected { get; private set; }
    public int UnlockedCount { get; private set; } = 1;

    /// <summary>Raised when the selection or the unlocked set changes (HUD refresh).</summary>
    public event Action Changed;

    /// <summary>Technique and outcome of the current / last jump.</summary>
    public Technique LastTechnique { get; private set; }
    public bool LastFumbled { get; private set; }

    public bool IsUnlocked(Technique t) { return (int)t < UnlockedCount; }

    /// <summary>Unlocks by real band height (above the ground) relative to the hero's height.</summary>
    public int UpdateUnlocks(float bandHeightAboveGround, float heroHeight)
    {
        float fraction = heroHeight > 0.01f ? bandHeightAboveGround / heroHeight : 0f;
        int count = 1;
        for (int i = 1; i < specs.Length; i++)
            if (fraction >= specs[i].unlockAtHeightFraction)
                count = i + 1;

        int before = UnlockedCount;
        UnlockedCount = count;
        if (!IsUnlocked(Selected))
            Selected = Technique.Normal;

        if (Changed != null)
            Changed();
        return count - before;
    }

    public void Select(Technique t)
    {
        if (!IsUnlocked(t))
            return;
        Selected = t;
        Debug.Log("[JumpTechniques] Selected " + specs[(int)t].label);
        if (Changed != null)
            Changed();
    }

    public void Select(int index) { Select((Technique)Mathf.Clamp(index, 0, specs.Length - 1)); }

    /// <summary>Extra jump height for the selected technique at this momentum; records the outcome.</summary>
    public float ResolveBonus(float momentum)
    {
        Spec spec = specs[(int)Selected];
        LastTechnique = Selected;
        LastFumbled = momentum + 0.0001f < spec.momentumNeeded;

        // One jump per selection: the next one is NORMAL unless a skill is chosen again.
        if (Selected != Technique.Normal)
        {
            Selected = Technique.Normal;
            if (Changed != null)
                Changed();
        }
        return LastFumbled ? spec.fumblePenalty : spec.bonusHeight;
    }

    public string Label(Technique t) { return specs[(int)t].label; }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1)) Select(Technique.Normal);
        if (Input.GetKeyDown(KeyCode.Alpha2)) Select(Technique.Scissor);
        if (Input.GetKeyDown(KeyCode.Alpha3)) Select(Technique.Cartwheel);
        if (Input.GetKeyDown(KeyCode.Alpha4)) Select(Technique.Sirko);
    }
}
