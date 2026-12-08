using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HorrorAtmosphere2D : MonoBehaviour
{
    public Image screenFlashOverlay;
    public Image vignetteOverlay;
    public CanvasGroup chapterBannerGroup;
    public TMP_Text chapterBannerTitle;
    public PlayerHealth playerHealth;
    public string chapterTitle = "CHAPTER 2 — SCHOOL LOBBY";

    [Header("Floating Dust / Ash Motes")]
    public int dustCount = 24;

    private static HorrorAtmosphere2D instance;
    private float flashTimer;
    private Color flashColor;
    private Transform camTransform;
    private Transform[] motes;
    private float[] moteSpeeds;
    private float[] moteSeeds;
    private static Sprite cachedMoteSprite;

    void Awake()
    {
        instance = this;
        if (vignetteOverlay != null && vignetteOverlay.sprite == null)
        {
            vignetteOverlay.sprite = CreateVignetteSprite();
        }
    }

    void OnDestroy()
    {
        if (instance == this) instance = null;
    }

    void Start()
    {
        Camera cam = Camera.main;
        if (cam != null) camTransform = cam.transform;

        SpawnDustMotes();

        if (chapterBannerGroup != null)
        {
            if (chapterBannerTitle != null) chapterBannerTitle.text = chapterTitle;
            StartCoroutine(ShowChapterBanner());
        }
    }

    public static void FlashDamage()
    {
        if (instance == null) return;
        instance.flashColor = new Color(0.85f, 0.08f, 0.1f, 0.42f);
        instance.flashTimer = 0.28f;
    }

    public static void FlashHeal()
    {
        if (instance == null) return;
        instance.flashColor = new Color(0.2f, 0.95f, 0.45f, 0.28f);
        instance.flashTimer = 0.35f;
    }

    void Update()
    {
        if (screenFlashOverlay != null)
        {
            if (flashTimer > 0f)
            {
                flashTimer = Mathf.Max(0f, flashTimer - Time.unscaledDeltaTime);
                float a = flashColor.a * (flashTimer / 0.3f);
                screenFlashOverlay.color = new Color(flashColor.r, flashColor.g, flashColor.b, a);
            }
            else if (playerHealth != null && playerHealth.health > 0 && playerHealth.health <= 3)
            {
                // Low-HP heartbeat crimson border pulse
                float pulse = 0.12f + 0.1f * Mathf.Sin(Time.unscaledTime * 5f);
                screenFlashOverlay.color = new Color(0.75f, 0.05f, 0.08f, pulse);
            }
            else
            {
                screenFlashOverlay.color = new Color(0f, 0f, 0f, 0f);
            }
        }

        UpdateDustMotes();
    }

    private void SpawnDustMotes()
    {
        EnsureMoteSprite();
        GameObject root = new GameObject("AtmosphericDust");
        motes = new Transform[dustCount];
        moteSpeeds = new float[dustCount];
        moteSeeds = new float[dustCount];

        Vector3 center = camTransform != null ? camTransform.position : Vector3.zero;
        for (int i = 0; i < dustCount; i++)
        {
            GameObject m = new GameObject("DustMote");
            m.transform.SetParent(root.transform, false);
            m.transform.position = new Vector3(center.x + Random.Range(-12f, 12f), Random.Range(-5.5f, 5.5f), 0f);
            float s = Random.Range(0.06f, 0.16f);
            m.transform.localScale = new Vector3(s, s, 1f);

            SpriteRenderer sr = m.AddComponent<SpriteRenderer>();
            sr.sprite = cachedMoteSprite;
            sr.color = new Color(0.85f, 0.88f, 0.95f, Random.Range(0.18f, 0.45f));
            sr.sortingOrder = 8;

            motes[i] = m.transform;
            moteSpeeds[i] = Random.Range(0.15f, 0.45f);
            moteSeeds[i] = Random.Range(0f, 100f);
        }
    }

    private void UpdateDustMotes()
    {
        if (motes == null) return;
        if (camTransform == null && Camera.main != null) camTransform = Camera.main.transform;
        float camX = camTransform != null ? camTransform.position.x : 0f;

        for (int i = 0; i < motes.Length; i++)
        {
            Transform m = motes[i];
            if (m == null) continue;

            float driftX = Mathf.Sin(Time.unscaledTime * 0.6f + moteSeeds[i]) * 0.25f * Time.unscaledDeltaTime;
            float driftY = moteSpeeds[i] * Time.unscaledDeltaTime;
            Vector3 pos = m.position + new Vector3(driftX, driftY, 0f);

            if (pos.y > 5.8f) pos.y = -5.5f;
            if (pos.x < camX - 13f) pos.x = camX + 12.5f;
            else if (pos.x > camX + 13f) pos.x = camX - 12.5f;

            m.position = pos;
        }
    }

    private IEnumerator ShowChapterBanner()
    {
        chapterBannerGroup.gameObject.SetActive(true);
        chapterBannerGroup.alpha = 0f;

        float t = 0f;
        while (t < 0.6f)
        {
            t += Time.unscaledDeltaTime;
            chapterBannerGroup.alpha = Mathf.Clamp01(t / 0.6f);
            yield return null;
        }

        yield return new WaitForSecondsRealtime(1.8f);

        t = 0f;
        while (t < 0.8f)
        {
            t += Time.unscaledDeltaTime;
            chapterBannerGroup.alpha = 1f - Mathf.Clamp01(t / 0.8f);
            yield return null;
        }

        chapterBannerGroup.gameObject.SetActive(false);
    }

    private static void EnsureMoteSprite()
    {
        if (cachedMoteSprite != null) return;
        Texture2D tex = new Texture2D(16, 16, TextureFormat.RGBA32, false);
        for (int y = 0; y < 16; y++)
        {
            for (int x = 0; x < 16; x++)
            {
                float dx = (x - 7.5f) / 7.5f;
                float dy = (y - 7.5f) / 7.5f;
                float d = Mathf.Sqrt(dx * dx + dy * dy);
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, d <= 1f ? 1f - d * d : 0f));
            }
        }
        tex.Apply();
        cachedMoteSprite = Sprite.Create(tex, new Rect(0, 0, 16, 16), new Vector2(0.5f, 0.5f), 16f);
    }

    private static Sprite CreateVignetteSprite()
    {
        Texture2D tex = new Texture2D(64, 64, TextureFormat.RGBA32, false);
        for (int y = 0; y < 64; y++)
        {
            for (int x = 0; x < 64; x++)
            {
                float dx = (x - 31.5f) / 31.5f;
                float dy = (y - 31.5f) / 31.5f;
                float d = Mathf.Clamp01(Mathf.Sqrt(dx * dx + dy * dy));
                float a = Mathf.Pow(d, 2.2f) * 0.62f;
                tex.SetPixel(x, y, new Color(0f, 0f, 0f, a));
            }
        }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, 64, 64), new Vector2(0.5f, 0.5f), 64f);
    }
}
