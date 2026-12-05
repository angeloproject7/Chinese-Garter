using UnityEngine;

/// <summary>
/// The game is landscape only. Player Settings already allow only Landscape Left / Right
/// (default orientation: Auto Rotation limited to the two landscape sides); this runs before the
/// first scene loads and applies the same rule at runtime, so no code path or device setting can
/// put the game in portrait.
/// </summary>
public static class OrientationLock
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Apply()
    {
        Screen.autorotateToPortrait = false;
        Screen.autorotateToPortraitUpsideDown = false;
        Screen.autorotateToLandscapeLeft = true;
        Screen.autorotateToLandscapeRight = true;
        Screen.orientation = ScreenOrientation.AutoRotation;
    }
}
