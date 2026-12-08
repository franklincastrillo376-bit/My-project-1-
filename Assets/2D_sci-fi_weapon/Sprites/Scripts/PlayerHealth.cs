using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
    public int health = 10;
    public int maxHealth = 10;
    public float invulnerabilityDuration = 1.2f;

    private CharacterAnimation2D anim;
    private SpriteRenderer spriteRenderer;
    private Color originalColor = Color.white;
    private Coroutine flashRoutine;
    private float invulnTimer;
    private static Sprite cachedParticleSprite;
    private static Sprite cachedRingSprite;

    void Awake()
    {
        maxHealth = Mathf.Max(maxHealth, health);
        anim = GetComponentInChildren<CharacterAnimation2D>();
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            originalColor = spriteRenderer.color;
        }
    }

    void Update()
    {
        if (invulnTimer > 0f && Time.timeScale > 0f)
        {
            invulnTimer = Mathf.Max(0f, invulnTimer - Time.deltaTime);
            if (spriteRenderer != null)
            {
                Color c = spriteRenderer.color;
                c.a = invulnTimer > 0f ? (Mathf.Sin(Time.time * 22f) > 0f ? 0.45f : 1f) : originalColor.a;
                spriteRenderer.color = c;
            }
        }
    }

    public void TakeDamage(int amount)
    {
        if (amount <= 0 || health <= 0 || invulnTimer > 0f) return;

        health -= amount;
        invulnTimer = invulnerabilityDuration;
        HorrorAudio2D.PlayPlayerHurt();
        HorrorAtmosphere2D.FlashDamage();
        FloatingPopup2D.ShowText(transform.position + Vector3.up * 1.0f, $"-{amount}", new Color(1f, 0.25f, 0.25f, 1f), 1.0f);
        CameraFollow2D.TriggerShake(0.12f, 0.12f);

        if (health <= 0)
        {
            health = 0;
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            return;
        }

        if (anim != null)
        {
            anim.TriggerHit();
        }
        else if (spriteRenderer != null && gameObject.activeInHierarchy)
        {
            if (flashRoutine != null) StopCoroutine(flashRoutine);
            flashRoutine = StartCoroutine(FlashColor(new Color(1f, 0.35f, 0.35f, originalColor.a), 0.12f));
        }
    }

    public void Heal(int amount)
    {
        if (amount <= 0 || health <= 0) return;

        health = Mathf.Min(maxHealth, health + amount);
        HorrorAudio2D.PlayHeal();
        HorrorAtmosphere2D.FlashHeal();
        FloatingPopup2D.ShowText(transform.position + Vector3.up * 1.0f, $"+{amount} HP", new Color(0.35f, 1f, 0.55f, 1f), 1.1f);

        if (anim != null)
        {
            anim.TriggerHeal();
        }
        else if (spriteRenderer != null && gameObject.activeInHierarchy)
        {
            if (flashRoutine != null) StopCoroutine(flashRoutine);
            flashRoutine = StartCoroutine(FlashColor(new Color(0.45f, 1f, 0.55f, originalColor.a), 0.25f));
        }

        SpawnHealParticles();
    }

    private IEnumerator FlashColor(Color flashColor, float duration)
    {
        spriteRenderer.color = flashColor;
        yield return new WaitForSeconds(duration);
        if (spriteRenderer != null) spriteRenderer.color = originalColor;
        flashRoutine = null;
    }

    private void SpawnHealParticles()
    {
        if (cachedParticleSprite == null)
        {
            Texture2D tex = new Texture2D(16, 16, TextureFormat.RGBA32, false);
            for (int y = 0; y < 16; y++)
            {
                for (int x = 0; x < 16; x++)
                {
                    bool inVertical = x >= 6 && x <= 9 && y >= 2 && y <= 13;
                    bool inHorizontal = y >= 6 && y <= 9 && x >= 2 && x <= 13;
                    tex.SetPixel(x, y, (inVertical || inHorizontal) ? Color.white : Color.clear);
                }
            }
            tex.Apply();
            cachedParticleSprite = Sprite.Create(tex, new Rect(0, 0, 16, 16), new Vector2(0.5f, 0.5f), 16f);
        }

        if (cachedRingSprite == null)
        {
            Texture2D rtex = new Texture2D(32, 32, TextureFormat.RGBA32, false);
            for (int y = 0; y < 32; y++)
            {
                for (int x = 0; x < 32; x++)
                {
                    float dx = (x - 15.5f) / 15.5f;
                    float dy = (y - 15.5f) / 15.5f;
                    float dist = Mathf.Sqrt(dx * dx + dy * dy);
                    float a = Mathf.Clamp01(1f - Mathf.Abs(dist - 0.85f) * 7f);
                    rtex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
                }
            }
            rtex.Apply();
            cachedRingSprite = Sprite.Create(rtex, new Rect(0, 0, 32, 32), new Vector2(0.5f, 0.5f), 32f);
        }

        GameObject ring = new GameObject("HealRing");
        ring.transform.position = transform.position;
        SpriteRenderer ringSr = ring.AddComponent<SpriteRenderer>();
        ringSr.sprite = cachedRingSprite;
        ringSr.color = new Color(0.35f, 1f, 0.55f, 0.85f);
        ringSr.sortingOrder = 6;
        StartCoroutine(AnimateHealRing(ring, ringSr));

        for (int i = 0; i < 8; i++)
        {
            GameObject p = new GameObject("HealSpark");
            Vector2 offset = new Vector2(Random.Range(-0.75f, 0.75f), Random.Range(-0.9f, 0.5f));
            p.transform.position = transform.position + new Vector3(offset.x, offset.y, 0f);
            p.transform.localScale = Vector3.one * Random.Range(0.28f, 0.45f);

            SpriteRenderer sr = p.AddComponent<SpriteRenderer>();
            sr.sprite = cachedParticleSprite;
            sr.color = new Color(0.35f, 1f, 0.55f, 0.95f);
            sr.sortingOrder = 7;

            StartCoroutine(AnimateHealSpark(p, sr, Random.Range(0.6f, 0.95f)));
        }
    }

    private IEnumerator AnimateHealRing(GameObject ring, SpriteRenderer sr)
    {
        float t = 0f;
        float duration = 0.5f;
        while (t < duration && ring != null)
        {
            t += Time.deltaTime;
            float p = Mathf.Clamp01(t / duration);
            float ease = 1f - (1f - p) * (1f - p);
            ring.transform.localScale = Vector3.one * Mathf.Lerp(0.8f, 3.2f, ease);
            Color c = sr.color;
            c.a = (1f - p) * 0.85f;
            sr.color = c;
            yield return null;
        }
        if (ring != null) Destroy(ring);
    }

    private IEnumerator AnimateHealSpark(GameObject obj, SpriteRenderer sr, float duration)
    {
        float t = 0f;
        Vector3 start = obj.transform.position;
        Vector3 startScale = obj.transform.localScale;
        while (t < duration && obj != null)
        {
            t += Time.deltaTime;
            float p = Mathf.Clamp01(t / duration);
            float ease = 1f - (1f - p) * (1f - p);
            obj.transform.position = start + new Vector3(0f, ease * 1.6f, 0f);
            obj.transform.localScale = Vector3.Lerp(startScale, startScale * 0.4f, p);
            Color c = sr.color;
            c.a = 1f - p;
            sr.color = c;
            yield return null;
        }
        if (obj != null) Destroy(obj);
    }
}
