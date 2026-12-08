using System.Collections;
using UnityEngine;

public class CursedSigil2D : MonoBehaviour
{
    public float chargeTime = 1.15f;
    public float radius = 1.45f;
    public int damage = 1;

    private SpriteRenderer sigilSr;
    private static Sprite cachedSigilSprite;
    private static Sprite cachedPillarSprite;

    public static void Spawn(Vector3 floorPosition, float sigilRadius = 1.45f, int dmg = 1)
    {
        EnsureSprites();

        GameObject go = new GameObject("CursedSigil");
        go.transform.position = floorPosition;
        go.transform.localScale = new Vector3(sigilRadius * 2f, sigilRadius * 0.75f, 1f);

        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = cachedSigilSprite;
        sr.color = new Color(0.85f, 0.2f, 0.95f, 0.45f);
        sr.sortingOrder = 1;

        CursedSigil2D sigil = go.AddComponent<CursedSigil2D>();
        sigil.radius = sigilRadius;
        sigil.damage = dmg;
        sigil.sigilSr = sr;
    }

    void Start()
    {
        StartCoroutine(RunSigil());
    }

    private IEnumerator RunSigil()
    {
        float t = 0f;
        Vector3 baseScale = transform.localScale;

        while (t < chargeTime)
        {
            t += Time.deltaTime;
            float p = Mathf.Clamp01(t / chargeTime);
            float pulse = 0.5f + 0.5f * Mathf.Sin(Time.time * Mathf.Lerp(10f, 28f, p));
            transform.localScale = baseScale * (0.92f + pulse * 0.12f);
            if (sigilSr != null)
            {
                sigilSr.color = Color.Lerp(
                    new Color(0.75f, 0.15f, 0.95f, 0.45f),
                    new Color(1f, 0.72f, 0.2f, 0.95f),
                    p * 0.65f + pulse * 0.35f
                );
            }
            yield return null;
        }

        // Erupt demonic pillar
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, radius);
        foreach (Collider2D hit in hits)
        {
            PlayerHealth player = hit.GetComponentInParent<PlayerHealth>();
            if (player != null)
            {
                player.TakeDamage(damage);
                break;
            }
        }

        SpawnPillarFX(transform.position);
        CameraFollow2D.TriggerShake(0.14f, 0.16f);
        Destroy(gameObject);
    }

    private void SpawnPillarFX(Vector3 pos)
    {
        GameObject pillar = new GameObject("DemonicPillar");
        pillar.transform.position = pos + new Vector3(0f, 1.5f, 0f);
        pillar.transform.localScale = new Vector3(radius * 1.3f, 4.2f, 1f);

        SpriteRenderer psr = pillar.AddComponent<SpriteRenderer>();
        psr.sprite = cachedPillarSprite;
        psr.color = new Color(0.95f, 0.25f, 0.95f, 0.95f);
        psr.sortingOrder = 7;

        GameObject runner = new GameObject("PillarRunner");
        runner.AddComponent<DemonicPillarRunner>().Play(pillar, psr);
    }

    private static void EnsureSprites()
    {
        if (cachedSigilSprite == null)
        {
            Texture2D tex = new Texture2D(64, 64, TextureFormat.RGBA32, false);
            for (int y = 0; y < 64; y++)
            {
                for (int x = 0; x < 64; x++)
                {
                    float dx = (x - 31.5f) / 31.5f;
                    float dy = (y - 31.5f) / 31.5f;
                    float dist = Mathf.Sqrt(dx * dx + dy * dy);
                    float outer = Mathf.Clamp01(1f - Mathf.Abs(dist - 0.88f) * 8f);
                    float inner = Mathf.Clamp01(1f - Mathf.Abs(dist - 0.5f) * 9f);
                    float fill = dist <= 0.88f ? 0.28f : 0f;
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, Mathf.Max(outer, Mathf.Max(inner, fill))));
                }
            }
            tex.Apply();
            cachedSigilSprite = Sprite.Create(tex, new Rect(0, 0, 64, 64), new Vector2(0.5f, 0.5f), 64f);
        }

        if (cachedPillarSprite == null)
        {
            Texture2D tex = new Texture2D(16, 32, TextureFormat.RGBA32, false);
            for (int y = 0; y < 32; y++)
            {
                for (int x = 0; x < 16; x++)
                {
                    float dx = Mathf.Abs(x - 7.5f) / 7.5f;
                    float dy = y / 31f;
                    float edge = Mathf.Clamp01(1f - dx * dx);
                    float fadeTop = Mathf.Clamp01(1f - dy * 0.7f);
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, edge * fadeTop));
                }
            }
            tex.Apply();
            cachedPillarSprite = Sprite.Create(tex, new Rect(0, 0, 16, 32), new Vector2(0.5f, 0.5f), 32f);
        }
    }
}

public class DemonicPillarRunner : MonoBehaviour
{
    public void Play(GameObject pillar, SpriteRenderer psr)
    {
        StartCoroutine(Run(pillar, psr));
    }

    private IEnumerator Run(GameObject pillar, SpriteRenderer psr)
    {
        float t = 0f;
        float duration = 0.38f;
        Vector3 startScale = pillar.transform.localScale;
        while (t < duration && pillar != null)
        {
            t += Time.deltaTime;
            float p = Mathf.Clamp01(t / duration);
            pillar.transform.localScale = new Vector3(
                startScale.x * (1f - p * 0.45f),
                startScale.y * Mathf.Sin(Mathf.Clamp01(p * 1.2f) * Mathf.PI * 0.5f + 0.3f),
                1f
            );
            Color c = Color.Lerp(new Color(1f, 0.75f, 0.25f, 0.95f), new Color(0.55f, 0.1f, 0.85f, 0f), p);
            psr.color = c;
            yield return null;
        }
        if (pillar != null) Destroy(pillar);
        Destroy(gameObject);
    }
}
