using UnityEngine;

/// <summary>
/// One of the two NPC kids holding the elastic. Built from Holder_Body + Holder_Arm
/// (split from Generated_Images/Holder_Kid.png): the arm pivots at the shoulder so its
/// fist can be aimed at any band height. GarterController calls AimAt every frame and
/// ties the band's end to the returned fist position.
/// The right holder is the left one mirrored (negative root scale X).
/// </summary>
[DisallowMultipleComponent]
public class GarterHolder : MonoBehaviour
{
    [Tooltip("Shoulder pivot in body-sprite local units (pixels / 100, from the feet pivot).")]
    public Vector2 shoulderLocal = new Vector2(0.73f, 10.27f);

    [Tooltip("Shoulder-to-fist distance in arm-sprite local units.")]
    public float armLength = 3.764f;

    [Tooltip("Angle of the arm as drawn in the art (degrees above horizontal).")]
    public float drawnArmAngle = 33.2f;

    public Transform arm;

    /// <summary>+1 when the holder faces right (left-hand holder), -1 when mirrored.</summary>
    public float Facing { get { return Mathf.Sign(transform.lossyScale.x); } }

    public Vector3 ShoulderWorld { get { return transform.TransformPoint(shoulderLocal); } }

    public float ReachWorld { get { return armLength * Mathf.Abs(transform.lossyScale.y); } }

    /// <summary>
    /// Points the arm so the fist sits at the given world height; returns the fist position.
    /// Works while the holder bounces, leans or is mirrored (HolderAnimator moves the body),
    /// so the band end always stays in the fist.
    /// </summary>
    public Vector3 AimAt(float worldY)
    {
        Vector3 shoulder = ShoulderWorld;
        float reach = ReachWorld;
        float s = reach > 0.0001f ? Mathf.Clamp((worldY - shoulder.y) / reach, -1f, 1f) : 0f;
        float angle = Mathf.Asin(s);

        Vector3 fist = new Vector3(
            shoulder.x + Facing * reach * Mathf.Cos(angle),
            shoulder.y + reach * s,
            shoulder.z);

        if (arm != null)
        {
            // Direction to the fist expressed in the holder's own (possibly rotated/mirrored) space.
            Vector3 local = transform.InverseTransformVector(fist - shoulder);
            float localAngle = Mathf.Atan2(local.y, local.x) * Mathf.Rad2Deg;
            arm.localRotation = Quaternion.Euler(0f, 0f, localAngle - drawnArmAngle);
        }

        return fist;
    }

    /// <summary>Lowest and highest band heights this holder can reach.</summary>
    public Vector2 ReachRange()
    {
        float y = ShoulderWorld.y;
        return new Vector2(y - ReachWorld, y + ReachWorld);
    }
}
