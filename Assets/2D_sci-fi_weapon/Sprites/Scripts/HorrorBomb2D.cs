using System.Collections;
using UnityEngine;

public class HorrorBomb2D : MonoBehaviour
{
    public float travelTime = 0.55f;
    public float fuseTime = 1.2f;
    public float blastRadius = 2.3f;
    public int damage = 1;

    private Vector3 startPos;
    private Vector3 targetPos;
    private SpriteRenderer bombSr;
    private SpriteRenderer glowSr;
    private SpriteRenderer sparkSr;
    private SpriteRenderer ringSr;
    private GameObject ringObj;

    private static Sprite cachedCircleSprite;
    private static Sprite cachedRingSprite;

    public static void Spawn(Vector3 origin, Vector3 target, Sprite bombSprite, float radius = 2.3f, int dmg = 1)
    {
        EnsureSprites();

        GameObject go = new GameObject("HorrorBomb");
        go.transform.position = origin;
        go.transform.localScale = new Vector3(0.62f, 0.62f, 1f);

        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = bombSprite != null ? bombSprite : cachedCircleSprite;
        sr.sortingOrder = 7;

        GameObject glow = new GameObject("BombGlow");
        glow.transform.SetParent(go.transform, false);
        glow.transform.localScale = Vector3.one * 2.4f;
        SpriteRenderer gsr = glow.AddComponent<SpriteRenderer>();
        gsr.sprite = cachedCircleSprite;
        gsr.color = new Color(1f, 0.3f, 0.1f, 0.55f);
        gsr.sortingOrder = 6;

        GameObject spark = new GameObject("FuseSpark");
        spark.transform.SetParent(go.transform, false);
        spark.transform.localPosition = new Vector3(0f, 0.9f, 0f);
        spark.transform.localScale = Vector3.one * 0.7f;
        SpriteRenderer ssr = spark.AddComponent<SpriteRenderer>();
        ssr.sprite = cachedCircleSprite;
        ssr.color = new Color(1f, 0.95f, 0.4f, 1f);
        ssr.sortingOrder = 8;

        HorrorBomb2D bomb = go.AddComponent<HorrorBomb2D>();
        bomb.startPos = origin;
        bomb.targetPos = target;
        bomb.blastRadius = radius;
        bomb.damage = dmg;
        bomb.bombSr = sr;
        bomb.glowSr = gsr;
        bomb.sparkSr = ssr;
    }

    void Start()
    {
        ringObj = new GameObject("DangerRing");
        ringObj.transform.position = targetPos;
        ringObj.transform.localScale = Vector3.one * (blastRadius * 2f);
        ringSr = ringObj.AddComponent<SpriteRenderer>();
        ringSr.sprite = cachedRingSprite;
        ringSr.color = new Color(1f, 0.15f, 0.15f, 0.45f);
        ringSr.sortingOrder = 2;

        StartCoroutine(RunBombSequence());
    }

    private IEnumerator RunBombSequence()
    {
        float t = 0f;
        while (t < travelTime)
        {
            t += Time.deltaTime;
            float p = Mathf.Clamp01(t / travelTime);
            Vector3 pos = Vector3.Lerp(startPos, targetPos, p);
            pos.y += Mathf.Sin(p * Mathf.PI) * 2.2f;
            transform.position = pos;
            transform.Rotate(0f, 0f, 240f * Time.deltaTime);
            yield return null;
        }

        transform.position = targetPos;
        transform.rotation = Quaternion.identity;

        float fuse = 0f;
        while (fuse < fuseTime)
        {
            fuse += Time.deltaTime;
            float p = Mathf.Clamp01(fuse / fuseTime);
            float blinkSpeed = Mathf.Lerp(10f, 30f, p);
            float pulse = 0.5f + 0.5f * Mathf.Sin(Time.time * blinkSpeed);

            if (bombSr != null)
            {
                bombSr.color = Color.Lerp(Color.white, new Color(1f, 0.25f, 0.2f, 1f), pulse);
            }

            if (glowSr != null)
            {
                glowSr.color = new Color(1f, 0.35f, 0.1f, Mathf.Lerp(0.35f, 0.85f, pulse));
            }

            if (sparkSr != null)
            {
                float s = 0.5f + pulse * 0.7f;
                sparkSr.transform.localScale = new Vector3(s, s, 1f);
            }

            float scaleBoost = 0.62f + pulse * 0.14f;
            transform.localScale = new Vector3(scaleBoost, scaleBoost, 1f);

            if (ringSr != null)
            {
                ringSr.color = new Color(1f, 0.15f, 0.15f, Mathf.Lerp(0.32f, 0.75f, pulse));
            }
            yield return null;
        }

        Explode();
    }

    private void Explode()
    {
        if (ringObj != null) Destroy(ringObj);

        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, blastRadius);
        foreach (Collider2D hit in hits)
        {
            PlayerHealth player = hit.GetComponentInParent<PlayerHealth>();
            if (player != null)
            {
                player.TakeDamage(damage);
                continue;
            }

            Obstacle2D obs = hit.GetComponentInParent<Obstacle2D>();
            if (obs != null)
            {
                obs.TakeDamage(2);
            }
        }

        SpawnExplosionAnimation(transform.position, blastRadius);
        HorrorAudio2D.PlayExplosion();
        CameraFollow2D.TriggerShake(0.24f, 0.26f);
        Destroy(gameObject);
    }

    public static void SpawnExplosionAnimation(Vector3 center, float radius)
    {
        EnsureSprites();

        GameObject fxRoot = new GameObject("ExplosionFX");
        fxRoot.transform.position = center;
        fxRoot.AddComponent<ExplosionAnimator>().Play(center, radius, cachedCircleSprite, cachedRingSprite);
    }

    private static void EnsureSprites()
    {
        if (cachedCircleSprite == null)
        {
            Texture2D tex = new Texture2D(32, 32, TextureFormat.RGBA32, false);
            for (int y = 0; y < 32; y++)
            {
                for (int x = 0; x < 32; x++)
                {
                    float dx = (x - 15.5f) / 15.5f;
                    float dy = (y - 15.5f) / 15.5f;
                    float dist = Mathf.Sqrt(dx * dx + dy * dy);
                    float alpha = dist <= 1f ? Mathf.Clamp01(1f - dist * dist) : 0f;
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
                }
            }
            tex.Apply();
            cachedCircleSprite = Sprite.Create(tex, new Rect(0, 0, 32, 32), new Vector2(0.5f, 0.5f), 32f);
        }

        if (cachedRingSprite == null)
        {
            Texture2D tex = new Texture2D(64, 64, TextureFormat.RGBA32, false);
            for (int y = 0; y < 64; y++)
            {
                for (int x = 0; x < 64; x++)
                {
                    float dx = (x - 31.5f) / 31.5f;
                    float dy = (y - 31.5f) / 31.5f;
                    float dist = Mathf.Sqrt(dx * dx + dy * dy);
                    float ring = Mathf.Clamp01(1f - Mathf.Abs(dist - 0.88f) * 8f);
                    float fill = dist <= 0.88f ? 0.28f : 0f;
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, Mathf.Max(ring, fill)));
                }
            }
            tex.Apply();
            cachedRingSprite = Sprite.Create(tex, new Rect(0, 0, 64, 64), new Vector2(0.5f, 0.5f), 64f);
        }
    }
}

public class ExplosionAnimator : MonoBehaviour
{
    public void Play(Vector3 center, float radius, Sprite circleSprite, Sprite ringSprite)
    {
        StartCoroutine(AnimateExplosion(center, radius, circleSprite, ringSprite));
    }

    private IEnumerator AnimateExplosion(Vector3 center, float radius, Sprite circleSprite, Sprite ringSprite)
    {
        GameObject ring = new GameObject("BlastRing");
        ring.transform.position = center;
        SpriteRenderer ringSr = ring.AddComponent<SpriteRenderer>();
        ringSr.sprite = ringSprite;
        ringSr.color = new Color(1f, 0.55f, 0.15f, 0.95f);
        ringSr.sortingOrder = 9;

        GameObject core = new GameObject("BlastCore");
        core.transform.position = center;
        SpriteRenderer coreSr = core.AddComponent<SpriteRenderer>();
        coreSr.sprite = circleSprite;
        coreSr.color = new Color(1f, 0.96f, 0.6f, 1f);
        coreSr.sortingOrder = 10;

        int puffCount = 12;
        GameObject[] puffs = new GameObject[puffCount];
        SpriteRenderer[] puffSrs = new SpriteRenderer[puffCount];
        Vector2[] puffDirs = new Vector2[puffCount];

        for (int i = 0; i < puffCount; i++)
        {
            float angle = (360f / puffCount) * i + Random.Range(-12f, 12f);
            puffDirs[i] = Quaternion.Euler(0f, 0f, angle) * Vector2.right;

            GameObject puff = new GameObject("SmokePuff");
            puff.transform.position = center;
            puff.transform.localScale = Vector3.one * Random.Range(0.65f, 1.05f);
            SpriteRenderer psr = puff.AddComponent<SpriteRenderer>();
            psr.sprite = circleSprite;
            psr.color = i % 2 == 0
                ? new Color(1f, 0.48f, 0.12f, 0.95f)
                : new Color(0.28f, 0.12f, 0.12f, 0.9f);
            psr.sortingOrder = 8;

            puffs[i] = puff;
            puffSrs[i] = psr;
        }

        float duration = 0.55f;
        float t = 0f;
        while (t < duration)
        {
            t += Time.deltaTime;
            float p = Mathf.Clamp01(t / duration);
            float easeOut = 1f - (1f - p) * (1f - p);

            if (ring != null)
            {
                ring.transform.localScale = Vector3.one * Mathf.Lerp(0.5f, radius * 2.8f, easeOut);
                Color rc = ringSr.color;
                rc.a = (1f - p) * 0.95f;
                ringSr.color = rc;
            }

            if (core != null)
            {
                core.transform.localScale = Vector3.one * Mathf.Lerp(0.8f, radius * 2.1f, easeOut);
                Color cc = Color.Lerp(new Color(1f, 0.95f, 0.6f, 1f), new Color(1f, 0.22f, 0.08f, 0f), p);
                coreSr.color = cc;
            }

            for (int i = 0; i < puffCount; i++)
            {
                if (puffs[i] == null) continue;
                puffs[i].transform.position = center + (Vector3)(puffDirs[i] * (radius * 1.25f * easeOut));
                Color pc = puffSrs[i].color;
                pc.a = (1f - p) * 0.9f;
                puffSrs[i].color = pc;
            }

            yield return null;
        }

        if (ring != null) Destroy(ring);
        if (core != null) Destroy(core);
        for (int i = 0; i < puffCount; i++)
        {
            if (puffs[i] != null) Destroy(puffs[i]);
        }
        Destroy(gameObject);
    }
}
