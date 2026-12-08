using System.Collections;
using UnityEngine;

public enum HazardType
{
    AcidPool,
    GroundWave,
    ShriekRing
}

public class HazardZone2D : MonoBehaviour
{
    public HazardType hazardType = HazardType.AcidPool;
    public int damage = 1;
    public float duration = 3.5f;
    public float moveSpeed = 0f;
    public Vector2 moveDir = Vector2.right;
    public float slowMultiplier = 0.6f;
    public float jumpClearanceHeight = 0.55f;

    private SpriteRenderer sr;
    private float tickTimer;
    private bool hasHitWave;
    private static Sprite cachedBlobSprite;
    private static Sprite cachedRingSprite;

    public static void SpawnAcidPool(Vector3 floorPos, float width = 2.2f, float poolDuration = 3.5f, int dmg = 1)
    {
        EnsureSprites();
        GameObject go = new GameObject("AcidPool");
        go.transform.position = floorPos;
        go.transform.localScale = new Vector3(width, 0.55f, 1f);

        SpriteRenderer r = go.AddComponent<SpriteRenderer>();
        r.sprite = cachedBlobSprite;
        r.color = new Color(0.35f, 0.95f, 0.25f, 0.72f);
        r.sortingOrder = 1;

        BoxCollider2D col = go.AddComponent<BoxCollider2D>();
        col.isTrigger = true;
        col.size = new Vector2(0.9f, 0.9f);

        HazardZone2D hz = go.AddComponent<HazardZone2D>();
        hz.hazardType = HazardType.AcidPool;
        hz.duration = poolDuration;
        hz.damage = dmg;
        hz.sr = r;
    }

    public static void SpawnAcidLob(Vector3 origin, Vector3 targetFloorPos, int dmg = 1)
    {
        EnsureSprites();
        GameObject lob = new GameObject("AcidLob");
        lob.transform.position = origin;
        lob.transform.localScale = new Vector3(0.45f, 0.45f, 1f);

        SpriteRenderer r = lob.AddComponent<SpriteRenderer>();
        r.sprite = cachedBlobSprite;
        r.color = new Color(0.45f, 1f, 0.3f, 0.95f);
        r.sortingOrder = 6;

        lob.AddComponent<AcidLobRunner>().Launch(origin, targetFloorPos, dmg);
    }

    public static void SpawnGroundWave(Vector3 floorPos, Vector2 dir, float speed, Color color, int dmg = 1, float width = 1.4f)
    {
        EnsureSprites();
        GameObject go = new GameObject("GroundShockwave");
        go.transform.position = floorPos;
        go.transform.localScale = new Vector3(width, 1.35f, 1f);

        SpriteRenderer r = go.AddComponent<SpriteRenderer>();
        r.sprite = cachedBlobSprite;
        r.color = color;
        r.sortingOrder = 6;

        BoxCollider2D col = go.AddComponent<BoxCollider2D>();
        col.isTrigger = true;
        col.size = new Vector2(0.75f, 0.85f);

        HazardZone2D hz = go.AddComponent<HazardZone2D>();
        hz.hazardType = HazardType.GroundWave;
        hz.moveSpeed = speed;
        hz.moveDir = dir.sqrMagnitude > 0.01f ? dir.normalized : Vector2.left;
        hz.duration = 2.6f;
        hz.damage = dmg;
        hz.sr = r;
    }

    public static void SpawnShriekRing(Vector3 origin, float maxRadius, Color color, int dmg = 0)
    {
        EnsureSprites();
        GameObject go = new GameObject("ShriekRing");
        go.transform.position = origin;
        SpriteRenderer r = go.AddComponent<SpriteRenderer>();
        r.sprite = cachedRingSprite;
        r.color = color;
        r.sortingOrder = 6;

        go.AddComponent<ShriekRingRunner>().Play(r, maxRadius, dmg);
    }

    void Update()
    {
        if (Time.timeScale == 0f) return;

        duration -= Time.deltaTime;
        if (duration <= 0f)
        {
            Destroy(gameObject);
            return;
        }

        if (hazardType == HazardType.GroundWave)
        {
            transform.position += (Vector3)(moveDir * moveSpeed * Time.deltaTime);
            if (sr != null)
            {
                Color c = sr.color;
                c.a = Mathf.Clamp01(duration * 1.4f) * 0.9f;
                sr.color = c;
            }
        }
        else if (hazardType == HazardType.AcidPool)
        {
            if (tickTimer > 0f) tickTimer -= Time.deltaTime;
            if (sr != null)
            {
                float bubble = 0.6f + 0.2f * Mathf.Sin(Time.time * 7f);
                Color c = sr.color;
                c.a = Mathf.Clamp01(duration) * bubble;
                sr.color = c;
            }
        }
    }

    void OnTriggerStay2D(Collider2D other)
    {
        if (Time.timeScale == 0f || !other.CompareTag("Player")) return;

        PlayerMovement pm = other.GetComponentInParent<PlayerMovement>();
        if (pm != null && pm.JumpOffset >= jumpClearanceHeight)
        {
            // Player jumped cleanly over the floor hazard!
            return;
        }

        if (hazardType == HazardType.AcidPool)
        {
            if (pm != null) pm.ApplySlow(slowMultiplier, 0.35f);
            if (tickTimer <= 0f)
            {
                tickTimer = 1.1f;
                PlayerHealth ph = other.GetComponentInParent<PlayerHealth>();
                if (ph != null) ph.TakeDamage(damage);
            }
        }
        else if (hazardType == HazardType.GroundWave && !hasHitWave)
        {
            hasHitWave = true;
            PlayerHealth ph = other.GetComponentInParent<PlayerHealth>();
            if (ph != null) ph.TakeDamage(damage);
            if (pm != null) pm.ApplySlow(0.7f, 0.5f);
            Destroy(gameObject);
        }
    }

    private static void EnsureSprites()
    {
        if (cachedBlobSprite == null)
        {
            Texture2D tex = new Texture2D(32, 32, TextureFormat.RGBA32, false);
            for (int y = 0; y < 32; y++)
            {
                for (int x = 0; x < 32; x++)
                {
                    float dx = (x - 15.5f) / 15.5f;
                    float dy = (y - 15.5f) / 15.5f;
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, d <= 1f ? Mathf.Clamp01(1f - d * d) : 0f));
                }
            }
            tex.Apply();
            cachedBlobSprite = Sprite.Create(tex, new Rect(0, 0, 32, 32), new Vector2(0.5f, 0.5f), 32f);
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
                    float ring = Mathf.Clamp01(1f - Mathf.Abs(dist - 0.85f) * 8f);
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, ring));
                }
            }
            tex.Apply();
            cachedRingSprite = Sprite.Create(tex, new Rect(0, 0, 64, 64), new Vector2(0.5f, 0.5f), 64f);
        }
    }
}

public class AcidLobRunner : MonoBehaviour
{
    public void Launch(Vector3 start, Vector3 end, int damage)
    {
        StartCoroutine(Fly(start, end, damage));
    }

    private IEnumerator Fly(Vector3 start, Vector3 end, int damage)
    {
        float t = 0f;
        float duration = 0.52f;
        while (t < duration)
        {
            t += Time.deltaTime;
            float p = Mathf.Clamp01(t / duration);
            Vector3 pos = Vector3.Lerp(start, end, p);
            pos.y += Mathf.Sin(p * Mathf.PI) * 1.9f;
            transform.position = pos;
            yield return null;
        }

        HorrorAudio2D.PlayEnemyHit();
        HazardZone2D.SpawnAcidPool(end, 2.3f, 3.6f, damage);
        Destroy(gameObject);
    }
}

public class ShriekRingRunner : MonoBehaviour
{
    public void Play(SpriteRenderer sr, float maxRadius, int damage)
    {
        StartCoroutine(Expand(sr, maxRadius, damage));
    }

    private IEnumerator Expand(SpriteRenderer sr, float maxRadius, int damage)
    {
        bool checkedHit = false;
        float t = 0f;
        float duration = 0.38f;
        Color baseCol = sr.color;

        while (t < duration)
        {
            t += Time.deltaTime;
            float p = Mathf.Clamp01(t / duration);
            float ease = 1f - (1f - p) * (1f - p);
            transform.localScale = Vector3.one * Mathf.Lerp(0.4f, maxRadius * 2f, ease);
            sr.color = new Color(baseCol.r, baseCol.g, baseCol.b, (1f - p) * baseCol.a);

            if (!checkedHit && p >= 0.4f)
            {
                checkedHit = true;
                Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, maxRadius * 0.85f);
                foreach (Collider2D hit in hits)
                {
                    if (!hit.CompareTag("Player")) continue;
                    PlayerMovement pm = hit.GetComponentInParent<PlayerMovement>();
                    if (pm != null && pm.JumpOffset < 0.5f)
                    {
                        pm.ApplySlow(0.65f, 0.7f);
                        if (damage > 0)
                        {
                            PlayerHealth ph = hit.GetComponentInParent<PlayerHealth>();
                            if (ph != null) ph.TakeDamage(damage);
                        }
                    }
                    break;
                }
            }

            yield return null;
        }

        Destroy(gameObject);
    }
}
