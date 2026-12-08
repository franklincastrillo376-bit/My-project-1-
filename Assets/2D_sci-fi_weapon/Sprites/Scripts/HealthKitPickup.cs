using UnityEngine;

public class HealthKitPickup : MonoBehaviour
{
    public int kitsGranted = 1;
    public float bobHeight = 0.08f;
    public float bobSpeed = 2.4f;

    private Vector3 basePos;
    private SpriteRenderer sr;
    private static Sprite cachedHaloSprite;

    public static GameObject Spawn(Vector3 position, Sprite sprite)
    {
        GameObject go = new GameObject("HealthKitPickup");
        go.transform.position = position;
        go.transform.localScale = new Vector3(0.14f, 0.14f, 1f);

        SpriteRenderer renderer = go.AddComponent<SpriteRenderer>();
        renderer.sprite = sprite != null ? sprite : CreateCrossSprite();
        renderer.sortingOrder = 3;

        // Soft glowing green halo underneath so Health Kits look crisp on dark floors
        EnsureHaloSprite();
        GameObject halo = new GameObject("HealHalo");
        halo.transform.SetParent(go.transform, false);
        halo.transform.localScale = Vector3.one * 7.5f;
        SpriteRenderer haloSr = halo.AddComponent<SpriteRenderer>();
        haloSr.sprite = cachedHaloSprite;
        haloSr.color = new Color(0.25f, 1f, 0.45f, 0.32f);
        haloSr.sortingOrder = 2;

        CircleCollider2D col = go.AddComponent<CircleCollider2D>();
        col.isTrigger = true;
        col.radius = 3.2f;

        go.AddComponent<HealthKitPickup>();
        return go;
    }

    void Start()
    {
        basePos = transform.position;
        sr = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (Time.timeScale == 0f) return;

        float bob = Mathf.Sin(Time.time * bobSpeed) * bobHeight;
        transform.position = basePos + new Vector3(0f, bob, 0f);

        if (sr != null)
        {
            float glow = 0.88f + 0.12f * Mathf.Sin(Time.time * 4f);
            sr.color = new Color(glow, 1f, glow, 1f);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        WeaponBag bag = other.GetComponentInParent<WeaponBag>();
        if (bag != null)
        {
            bag.AddHealthKit(kitsGranted);
            Destroy(gameObject);
            return;
        }

        PlayerHealth health = other.GetComponentInParent<PlayerHealth>();
        if (health != null && health.health < health.maxHealth)
        {
            health.Heal(4);
            Destroy(gameObject);
        }
    }

    private static void EnsureHaloSprite()
    {
        if (cachedHaloSprite != null) return;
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
        cachedHaloSprite = Sprite.Create(tex, new Rect(0, 0, 32, 32), new Vector2(0.5f, 0.5f), 32f);
    }

    private static Sprite CreateCrossSprite()
    {
        Texture2D tex = new Texture2D(16, 16, TextureFormat.RGBA32, false);
        for (int y = 0; y < 16; y++)
        {
            for (int x = 0; x < 16; x++)
            {
                bool border = x == 0 || x == 15 || y == 0 || y == 15;
                bool cross = (x >= 6 && x <= 9 && y >= 3 && y <= 12) || (y >= 6 && y <= 9 && x >= 3 && x <= 12);
                if (border) tex.SetPixel(x, y, new Color(0.2f, 0.6f, 0.3f, 1f));
                else if (cross) tex.SetPixel(x, y, new Color(0.2f, 0.95f, 0.45f, 1f));
                else tex.SetPixel(x, y, Color.white);
            }
        }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, 16, 16), new Vector2(0.5f, 0.5f), 16f);
    }
}
