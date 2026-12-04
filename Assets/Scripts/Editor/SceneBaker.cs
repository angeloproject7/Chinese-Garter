using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Tools > Chinese Garter > Bake Scenes
///
/// Makes the saved scenes match what Play mode shows. Earlier, the themed UI was only built at
/// runtime, so the editor still showed the original plain UI and chibi art. This:
///   1. creates the hero's animation clips + Animator controller (Resources/Animations),
///   2. opens MainMenu.unity and Game.unity, runs MainMenu.ApplyTheme / GameManager.ApplyTheme
///      in Edit mode (the same idempotent builders Play mode runs) and saves both scenes.
/// TMP outline materials are created on demand by UITheme.FontPreset (Resources/UI/FontMaterials).
/// Safe to run again at any time; nothing is duplicated.
/// </summary>
public static class SceneBaker
{
    const string AnimFolder = "Assets/Resources/Animations";
    const string ClipFolder = "Assets/Resources/Animations/Boy";
    const string ControllerPath = "Assets/Resources/Animations/Boy.controller";

    [MenuItem("Tools/Chinese Garter/Bake Scenes")]
    public static void BakeMenu()
    {
        Debug.Log(BakeAll());
    }

    [MenuItem("Tools/Chinese Garter/Rebuild Boy Animations")]
    public static void RebuildAnimationsMenu()
    {
        BuildBoyAnimations();
    }

    /// <summary>Returns a short report (also used when driven from the MCP bridge).</summary>
    public static string BakeAll() { return BakeAll(true); }

    /// <param name="askToSave">false = discard unsaved changes in the open scene (automation).</param>
    public static string BakeAll(bool askToSave)
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
            return "[SceneBaker] Leave Play mode first.";

        string previous = SceneManager.GetActiveScene().path;
        if (askToSave && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            return "[SceneBaker] Cancelled.";

        BuildBoyAnimations();

        var report = new System.Text.StringBuilder();
        report.AppendLine(BakeScene("Assets/Scenes/MainMenu.unity", scene =>
        {
            MainMenu menu = Object.FindFirstObjectByType<MainMenu>(FindObjectsInactive.Include);
            if (menu == null) return "MainMenu component not found";
            menu.ApplyTheme();
            return "MainMenu themed";
        }));

        report.AppendLine(BakeScene("Assets/Scenes/Game.unity", scene =>
        {
            GameManager gm = Object.FindFirstObjectByType<GameManager>(FindObjectsInactive.Include);
            if (gm == null) return "GameManager component not found";
            gm.ApplyTheme();
            return "Game themed";
        }));

        AssetDatabase.SaveAssets();

        if (!string.IsNullOrEmpty(previous) && previous != SceneManager.GetActiveScene().path)
            EditorSceneManager.OpenScene(previous, OpenSceneMode.Single);

        return "[SceneBaker] Done\n" + report;
    }

    static string BakeScene(string path, System.Func<Scene, string> apply)
    {
        Scene scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
        string result = apply(scene);
        EditorSceneManager.MarkSceneDirty(scene);
        bool saved = EditorSceneManager.SaveScene(scene);
        return path + ": " + result + (saved ? " - saved" : " - NOT saved");
    }

    // ------------------------------------------------------------------
    // Boy animation clips + controller
    // ------------------------------------------------------------------

    // Pose-local units: PlayerArt is scaled by GameManager.PlayerArtScale (~0.27), so 1 world
    // unit = ~3.7 local units. All motion pivots around the feet (Pose origin).
    struct Key
    {
        public float t, y, rot, sx, sy;
        public Key(float t, float y, float rot, float sx, float sy) { this.t = t; this.y = y; this.rot = rot; this.sx = sx; this.sy = sy; }
    }

    public static void BuildBoyAnimations()
    {
        EnsureFolder("Assets/Resources", "Animations");
        EnsureFolder(AnimFolder, "Boy");

        Sprite idle = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/UI/Icons/Boy_Idle.png");
        Sprite jump = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/UI/Icons/Boy_Jump.png");
        Sprite sad = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/UI/Icons/Boy_Sad.png");
        Sprite win = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/UI/Icons/Boy_Celebrate.png");

        // Idle: slow breathing.
        AnimationClip idleClip = MakeClip("Boy_Idle", true, new[] { idle }, new[] { 0f },
            new Key(0f, 0f, 0f, 1f, 1f), new Key(0.8f, 0f, 0f, 0.99f, 1.025f), new Key(1.6f, 0f, 0f, 1f, 1f));

        // Run: there is no run artwork for the illustrated boy, so the cycle is a quick
        // step bob with a forward lean (facing comes from PlayerArt's X scale).
        AnimationClip runClip = MakeClip("Boy_Run", true, new[] { idle }, new[] { 0f },
            new Key(0f, 0f, -6f, 1f, 1f), new Key(0.09f, 0.32f, -3f, 0.98f, 1.03f),
            new Key(0.18f, 0f, -6f, 1.02f, 0.97f), new Key(0.27f, 0.32f, -3f, 0.98f, 1.03f),
            new Key(0.36f, 0f, -6f, 1f, 1f));

        // Jump: jump pose, slightly stretched, held while airborne.
        AnimationClip jumpClip = MakeClip("Boy_Jump", true, new[] { jump }, new[] { 0f },
            new Key(0f, 0f, 0f, 0.95f, 1.06f), new Key(0.3f, 0f, 0f, 0.97f, 1.04f), new Key(0.6f, 0f, 0f, 0.95f, 1.06f));

        // Land: short squash on touchdown.
        AnimationClip landClip = MakeClip("Boy_Land", false, new[] { idle }, new[] { 0f },
            new Key(0f, 0f, 0f, 1.12f, 0.86f), new Key(0.1f, 0f, 0f, 0.97f, 1.03f), new Key(0.2f, 0f, 0f, 1f, 1f));

        // Hurt: sad pose with a shake.
        AnimationClip hurtClip = MakeClip("Boy_Hurt", false, new[] { sad }, new[] { 0f },
            new Key(0f, 0f, 0f, 1.06f, 0.94f), new Key(0.08f, 0f, 9f, 1f, 1f), new Key(0.18f, 0f, -8f, 1f, 1f),
            new Key(0.28f, 0f, 6f, 1f, 1f), new Key(0.38f, 0f, -3f, 1f, 1f), new Key(0.5f, 0f, 0f, 1f, 1f));

        // Win: celebrate pose, little hops.
        AnimationClip winClip = MakeClip("Boy_Win", true, new[] { win }, new[] { 0f },
            new Key(0f, 0f, 0f, 1.03f, 0.95f), new Key(0.15f, 0.5f, 0f, 0.98f, 1.03f),
            new Key(0.3f, 0.6f, 0f, 1f, 1f), new Key(0.45f, 0.2f, 0f, 1f, 1f), new Key(0.6f, 0f, 0f, 1.03f, 0.95f));

        // SCISSOR: legs swap back and forth in the air. There is no separate-leg artwork, so the
        // swap is the jump pose mirrored every half cycle (left/right legs trade places).
        AnimationClip scissorClip = MakeClip("Boy_Scissor", true, new[] { jump }, new[] { 0f },
            new Key(0f, 0f, 6f, 1f, 1.04f), new Key(0.13f, 0f, 6f, 1f, 1.04f), new Key(0.16f, 0f, -6f, -1f, 1.04f),
            new Key(0.29f, 0f, -6f, -1f, 1.04f), new Key(0.32f, 0f, 6f, 1f, 1.04f));

        // CARTWHEEL (1 s, played over the real move via SkillSpeed): a forward lunge in the standing
        // pose, then the STAR pose (arms up, legs apart) that AcrobaticTechnique wheels over its hands
        // (Spin = rotation about the feet), then a small squash as the feet come down.
        // There is no separate-limb artwork: hand/foot contacts come from the wheel itself.
        AnimationClip cartwheelClip = MakeClip("Boy_Cartwheel", false, new[] { idle, win }, new[] { 0f, 0.07f },
            new Key(0f, 0f, -14f, 1.05f, 0.9f), new Key(0.06f, 0f, -18f, 1.02f, 0.95f), new Key(0.08f, 0f, 0f, 1f, 1f),
            new Key(0.5f, 0f, 0f, 1.03f, 0.99f), new Key(0.92f, 0f, 0f, 1f, 1f), new Key(1f, 0f, 0f, 1.06f, 0.92f));

        // SIRKO (1 s, via SkillSpeed): crouch (standing pose squashed), spring (stretch), tucked
        // jump pose for the somersault (rotation + tuck scale come from AcrobaticTechnique on Spin),
        // then open out with arms up (star pose) just before the feet land.
        AnimationClip sirkoClip = MakeClip("Boy_Sirko", false, new[] { idle, jump, win }, new[] { 0f, 0.15f, 0.88f },
            new Key(0f, 0f, 0f, 1f, 1f), new Key(0.12f, 0f, 0f, 1.12f, 0.78f), new Key(0.16f, 0f, 0f, 0.92f, 1.1f),
            new Key(0.24f, 0f, 0f, 1f, 1f), new Key(0.86f, 0f, 0f, 1f, 1f), new Key(0.93f, 0f, 0f, 0.97f, 1.05f),
            new Key(1f, 0f, 0f, 1f, 1f));

        BuildController(idleClip, runClip, jumpClip, landClip, hurtClip, winClip, scissorClip, cartwheelClip, sirkoClip);
        AssetDatabase.SaveAssets();
        Debug.Log("[SceneBaker] Boy animation clips and controller written to " + AnimFolder);
    }

    static AnimationClip MakeClip(string name, bool loop, Sprite[] sprites, float[] spriteTimes, params Key[] keys)
    {
        string path = ClipFolder + "/" + name + ".anim";
        AnimationClip clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
        bool created = clip == null;
        if (created)
            clip = new AnimationClip();
        clip.ClearCurves();
        clip.name = name;
        clip.frameRate = 60f;

        var posY = new AnimationCurve();
        var rotZ = new AnimationCurve();
        var sx = new AnimationCurve();
        var sy = new AnimationCurve();
        foreach (Key k in keys)
        {
            posY.AddKey(new Keyframe(k.t, k.y));
            rotZ.AddKey(new Keyframe(k.t, k.rot));
            sx.AddKey(new Keyframe(k.t, k.sx));
            sy.AddKey(new Keyframe(k.t, k.sy));
        }
        float end = keys[keys.Length - 1].t;
        for (int i = 0; i < posY.length; i++)
        {
            posY.SmoothTangents(i, 0f); rotZ.SmoothTangents(i, 0f); sx.SmoothTangents(i, 0f); sy.SmoothTangents(i, 0f);
        }

        SetCurve(clip, "m_LocalPosition.x", AnimationCurve.Constant(0f, end, 0f));
        SetCurve(clip, "m_LocalPosition.y", posY);
        SetCurve(clip, "m_LocalPosition.z", AnimationCurve.Constant(0f, end, 0f));
        SetCurve(clip, "localEulerAnglesRaw.x", AnimationCurve.Constant(0f, end, 0f));
        SetCurve(clip, "localEulerAnglesRaw.y", AnimationCurve.Constant(0f, end, 0f));
        SetCurve(clip, "localEulerAnglesRaw.z", rotZ);
        SetCurve(clip, "m_LocalScale.x", sx);
        SetCurve(clip, "m_LocalScale.y", sy);
        SetCurve(clip, "m_LocalScale.z", AnimationCurve.Constant(0f, end, 1f));

        var spriteKeys = new ObjectReferenceKeyframe[sprites.Length];
        for (int i = 0; i < sprites.Length; i++)
            spriteKeys[i] = new ObjectReferenceKeyframe { time = spriteTimes[i], value = sprites[i] };
        AnimationUtility.SetObjectReferenceCurve(clip,
            EditorCurveBinding.PPtrCurve("Sprite", typeof(SpriteRenderer), "m_Sprite"), spriteKeys);

        AnimationClipSettings settings = AnimationUtility.GetAnimationClipSettings(clip);
        settings.loopTime = loop;
        settings.stopTime = end;
        AnimationUtility.SetAnimationClipSettings(clip, settings);

        if (created)
            AssetDatabase.CreateAsset(clip, path);
        else
            EditorUtility.SetDirty(clip);
        return clip;
    }

    static void SetCurve(AnimationClip clip, string property, AnimationCurve curve)
    {
        AnimationUtility.SetEditorCurve(clip, EditorCurveBinding.FloatCurve("", typeof(Transform), property), curve);
    }

    static void BuildController(AnimationClip idle, AnimationClip run, AnimationClip jump,
                                AnimationClip land, AnimationClip hurt, AnimationClip win,
                                AnimationClip scissor, AnimationClip cartwheel, AnimationClip sirko)
    {
        // Rebuilt from scratch so the graph always matches this code.
        if (AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath) != null)
            AssetDatabase.DeleteAsset(ControllerPath);

        AnimatorController ac = AnimatorController.CreateAnimatorControllerAtPath(ControllerPath);
        ac.AddParameter("Speed", AnimatorControllerParameterType.Float);
        ac.AddParameter(new AnimatorControllerParameter { name = "Grounded", type = AnimatorControllerParameterType.Bool, defaultBool = true });
        ac.AddParameter("VSpeed", AnimatorControllerParameterType.Float);
        ac.AddParameter("Hurt", AnimatorControllerParameterType.Bool);
        ac.AddParameter("Win", AnimatorControllerParameterType.Bool);
        ac.AddParameter("Technique", AnimatorControllerParameterType.Int);
        ac.AddParameter(new AnimatorControllerParameter { name = "RunSpeed", type = AnimatorControllerParameterType.Float, defaultFloat = 1f });
        ac.AddParameter(new AnimatorControllerParameter { name = "SkillSpeed", type = AnimatorControllerParameterType.Float, defaultFloat = 1f });

        AnimatorStateMachine sm = ac.layers[0].stateMachine;
        AnimatorState sIdle = AddState(sm, "Idle", idle, new Vector3(300, 0));
        AnimatorState sRun = AddState(sm, "Run", run, new Vector3(550, 0));
        AnimatorState sJump = AddState(sm, "Jump", jump, new Vector3(300, 150));
        AnimatorState sLand = AddState(sm, "Land", land, new Vector3(550, 150));
        AnimatorState sHurt = AddState(sm, "Hurt", hurt, new Vector3(300, -150));
        AnimatorState sWin = AddState(sm, "Win", win, new Vector3(550, -150));
        AnimatorState sScissor = AddState(sm, "Scissor", scissor, new Vector3(50, 250));
        AnimatorState sCartwheel = AddState(sm, "Cartwheel", cartwheel, new Vector3(300, 300));
        AnimatorState sSirko = AddState(sm, "Sirko", sirko, new Vector3(550, 300));
        sm.defaultState = sIdle;

        // The run cycle plays faster as the Buwelo run-up speeds up.
        sRun.speedParameter = "RunSpeed";
        sRun.speedParameterActive = true;

        // CARTWHEEL / SIRKO clips are 1 s long and play over the real duration of the move.
        foreach (AnimatorState skill in new[] { sCartwheel, sSirko })
        {
            skill.speedParameter = "SkillSpeed";
            skill.speedParameterActive = true;
        }

        Link(sIdle, sRun, 0.06f, false, 0f).AddCondition(AnimatorConditionMode.Greater, 0.1f, "Speed");
        Link(sRun, sIdle, 0.08f, false, 0f).AddCondition(AnimatorConditionMode.Less, 0.1f, "Speed");

        // Leaving the ground always wins over running; the air state is picked by Technique
        // (0 Jump, 1 Scissor, 2 Cartwheel, 3 Sirko) and none of them can go back to Run.
        AnimatorState[] air = { sJump, sScissor, sCartwheel, sSirko };
        foreach (AnimatorState from in new[] { sIdle, sRun, sLand })
        {
            for (int i = 0; i < air.Length; i++)
            {
                AnimatorStateTransition t = Link(from, air[i], 0.04f, false, 0f);
                t.AddCondition(AnimatorConditionMode.IfNot, 0f, "Grounded");
                t.AddCondition(AnimatorConditionMode.Equals, i, "Technique");
            }
        }

        foreach (AnimatorState a in air)
            Link(a, sLand, 0.02f, false, 0f).AddCondition(AnimatorConditionMode.If, 0f, "Grounded");
        Link(sLand, sIdle, 0.05f, true, 1f);
        Link(sLand, sRun, 0.05f, true, 0.5f).AddCondition(AnimatorConditionMode.Greater, 0.1f, "Speed");

        AnimatorStateTransition toHurt = sm.AddAnyStateTransition(sHurt);
        Setup(toHurt, 0.03f, false, 0f);
        toHurt.canTransitionToSelf = false;
        toHurt.AddCondition(AnimatorConditionMode.If, 0f, "Hurt");
        Link(sHurt, sIdle, 0.1f, false, 0f).AddCondition(AnimatorConditionMode.IfNot, 0f, "Hurt");

        AnimatorStateTransition toWin = sm.AddAnyStateTransition(sWin);
        Setup(toWin, 0.05f, false, 0f);
        toWin.canTransitionToSelf = false;
        toWin.AddCondition(AnimatorConditionMode.If, 0f, "Win");
        Link(sWin, sIdle, 0.1f, false, 0f).AddCondition(AnimatorConditionMode.IfNot, 0f, "Win");

        EditorUtility.SetDirty(ac);
    }

    static AnimatorState AddState(AnimatorStateMachine sm, string name, AnimationClip clip, Vector3 pos)
    {
        AnimatorState s = sm.AddState(name, pos);
        s.motion = clip;
        s.writeDefaultValues = true;
        return s;
    }

    static AnimatorStateTransition Link(AnimatorState from, AnimatorState to, float duration, bool exitTime, float exit)
    {
        AnimatorStateTransition t = from.AddTransition(to);
        Setup(t, duration, exitTime, exit);
        return t;
    }

    static void Setup(AnimatorStateTransition t, float duration, bool exitTime, float exit)
    {
        t.hasExitTime = exitTime;
        t.exitTime = exit;
        t.hasFixedDuration = true;
        t.duration = duration;
        t.interruptionSource = TransitionInterruptionSource.None;
    }

    static void EnsureFolder(string parent, string child)
    {
        if (!AssetDatabase.IsValidFolder(parent + "/" + child))
            AssetDatabase.CreateFolder(parent, child);
    }
}
