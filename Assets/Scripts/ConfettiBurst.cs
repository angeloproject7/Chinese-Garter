using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Short, non-interactive confetti shower drawn in UI space for the ROUND CLEARED / YOU WIN
/// screens. Uses unscaled time so it also plays while gameplay is frozen.
/// </summary>
public class ConfettiBurst : MonoBehaviour
{
    public int pieces = 46;
    public float duration = 2.2f;

    private struct Piece
    {
        public RectTransform rt;
        public Vector2 velocity;
        public float spin;
    }

    private readonly List<Piece> live = new List<Piece>();
    private float timeLeft;

    private static readonly Color32[] Colors =
    {
        UITheme.Yellow, UITheme.Red, UITheme.Orange, UITheme.Green, UITheme.SkyDeep, UITheme.Pink
    };

    /// <summary>Creates (once) a full-screen confetti layer on the canvas.</summary>
    public static ConfettiBurst Ensure(Transform canvas)
    {
        Transform existing = canvas.Find("Confetti");
        if (existing != null)
            return existing.GetComponent<ConfettiBurst>();

        RectTransform rt = UITheme.CreateUI("Confetti", canvas);
        UITheme.Stretch(rt);
        return rt.gameObject.AddComponent<ConfettiBurst>();
    }

    public void Play()
    {
        Clear();
        transform.SetAsLastSibling();

        RectTransform area = (RectTransform)transform;
        float w = Mathf.Max(1920f, area.rect.width);
        float h = Mathf.Max(1080f, area.rect.height);

        for (int i = 0; i < pieces; i++)
        {
            RectTransform rt = UITheme.CreateUI("Bit", transform);
            Image img = rt.gameObject.AddComponent<Image>();
            img.color = Colors[i % Colors.Length];
            img.raycastTarget = false;

            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 1f);
            rt.sizeDelta = new Vector2(Random.Range(16f, 26f), Random.Range(26f, 42f));
            rt.anchoredPosition = new Vector2(Random.Range(-w * 0.48f, w * 0.48f), Random.Range(20f, 260f));
            rt.localRotation = Quaternion.Euler(0f, 0f, Random.Range(0f, 360f));

            live.Add(new Piece
            {
                rt = rt,
                velocity = new Vector2(Random.Range(-140f, 140f), -Random.Range(h * 0.32f, h * 0.55f)),
                spin = Random.Range(-420f, 420f)
            });
        }

        timeLeft = duration;
    }

    private void Update()
    {
        if (live.Count == 0)
            return;

        float dt = Time.unscaledDeltaTime;
        timeLeft -= dt;

        for (int i = 0; i < live.Count; i++)
        {
            Piece p = live[i];
            if (p.rt == null)
                continue;

            p.rt.anchoredPosition += p.velocity * dt;
            p.rt.Rotate(0f, 0f, p.spin * dt);
            p.velocity.x = Mathf.Sin(Time.unscaledTime * 3f + i) * 120f;
            live[i] = p;
        }

        if (timeLeft <= 0f)
            Clear();
    }

    public void Clear()
    {
        foreach (Piece p in live)
        {
            if (p.rt != null)
                Destroy(p.rt.gameObject);
        }
        live.Clear();
    }

    private void OnDisable()
    {
        Clear();
    }
}
