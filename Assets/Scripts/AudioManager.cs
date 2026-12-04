using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Persistent audio hub. Bootstraps itself before the first scene loads, so both
/// MainMenu and Game get sound (and the music keeps playing across the switch)
/// without touching either scene.
/// </summary>
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Range(0f, 1f)] public float sfxVolume = 0.85f;
    [Range(0f, 1f)] public float musicVolume = 0.25f;

    // Player-chosen volumes survive restarts (Settings screen / Pause card).
    private const string MusicPrefKey = "cg.musicVolume";
    private const string SfxPrefKey = "cg.sfxVolume";

    // Cached delegate so StyleButton can add/remove the same listener safely.
    public static readonly UnityAction PlayButtonAction = PlayButton;

    private AudioSource sfxSource;
    private AudioSource musicSource;

    private AudioClip buttonClip;
    private AudioClip jumpClip;
    private AudioClip successClip;
    private AudioClip failClip;
    private AudioClip musicClip;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Bootstrap()
    {
        if (Instance != null)
            return;

        GameObject host = new GameObject("AudioManager");
        DontDestroyOnLoad(host);
        host.AddComponent<AudioManager>();

        Debug.Log("[AudioManager] Bootstrapped before scene load");
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.Log("[AudioManager] Duplicate instance destroyed");
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        musicVolume = PlayerPrefs.GetFloat(MusicPrefKey, musicVolume);
        sfxVolume = PlayerPrefs.GetFloat(SfxPrefKey, sfxVolume);

        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.playOnAwake = false;
        sfxSource.loop = false;
        sfxSource.volume = sfxVolume;

        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.playOnAwake = false;
        musicSource.loop = true;
        musicSource.volume = musicVolume;

        buttonClip = Resources.Load<AudioClip>("Audio/SFX_Button");
        jumpClip = Resources.Load<AudioClip>("Audio/SFX_Jump");
        successClip = Resources.Load<AudioClip>("Audio/SFX_Success");
        failClip = Resources.Load<AudioClip>("Audio/SFX_Fail");
        musicClip = Resources.Load<AudioClip>("Audio/BGM_Playground");

        LogMissing("SFX_Button", buttonClip);
        LogMissing("SFX_Jump", jumpClip);
        LogMissing("SFX_Success", successClip);
        LogMissing("SFX_Fail", failClip);
        LogMissing("BGM_Playground", musicClip);

        if (musicClip != null)
        {
            musicSource.clip = musicClip;
            musicSource.Play();
            Debug.Log("[AudioManager] Music started (" + musicClip.length.ToString("0.0") + "s loop)");
        }
    }

    private void LogMissing(string name, AudioClip clip)
    {
        if (clip == null)
            Debug.LogWarning("[AudioManager] Missing clip Assets/Resources/Audio/" + name);
    }

    // ---------- Public playback helpers ----------
    public static void PlayButton() { Play(Instance != null ? Instance.buttonClip : null, "button"); }
    public static void PlayJump() { Play(Instance != null ? Instance.jumpClip : null, "jump"); }
    public static void PlaySuccess() { Play(Instance != null ? Instance.successClip : null, "success"); }
    public static void PlayFail() { Play(Instance != null ? Instance.failClip : null, "fail"); }

    private static void Play(AudioClip clip, string label)
    {
        if (Instance == null || clip == null)
            return;

        // The source already carries sfxVolume; passing it again here used to square it.
        Instance.sfxSource.PlayOneShot(clip);
        Debug.Log("[AudioManager] Played " + label);
    }

    // ---------- Volume settings ----------
    // Without an instance (Edit-mode scene baking) report the saved / default value.
    public static float MusicVolume { get { return Instance != null ? Instance.musicVolume : PlayerPrefs.GetFloat(MusicPrefKey, 0.25f); } }
    public static float SfxVolume { get { return Instance != null ? Instance.sfxVolume : PlayerPrefs.GetFloat(SfxPrefKey, 0.85f); } }

    public static void SetMusicVolume(float value)
    {
        if (Instance == null) return;
        Instance.musicVolume = Mathf.Clamp01(value);
        Instance.musicSource.volume = Instance.musicVolume;
        PlayerPrefs.SetFloat(MusicPrefKey, Instance.musicVolume);
        PlayerPrefs.Save();
        Debug.Log("[AudioManager] Music volume " + Instance.musicVolume.ToString("0.00"));
    }

    public static void SetSfxVolume(float value)
    {
        if (Instance == null) return;
        Instance.sfxVolume = Mathf.Clamp01(value);
        Instance.sfxSource.volume = Instance.sfxVolume;
        PlayerPrefs.SetFloat(SfxPrefKey, Instance.sfxVolume);
        PlayerPrefs.Save();
        Debug.Log("[AudioManager] SFX volume " + Instance.sfxVolume.ToString("0.00"));
    }

    /// <summary>Keeps music running (used after a scene reload).</summary>
    public void EnsureMusic()
    {
        if (musicSource != null && musicSource.clip != null && !musicSource.isPlaying)
            musicSource.Play();
    }
}
