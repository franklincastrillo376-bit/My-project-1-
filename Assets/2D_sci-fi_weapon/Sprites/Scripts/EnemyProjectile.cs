using UnityEngine;

public class EnemyProjectile : MonoBehaviour
{
    public float speed = 7f;
    public int damage = 1;
    public float lifetime = 4f;

    private Vector2 moveDirection = Vector2.left;
    private static Sprite cachedOrbSprite;

    public static void Spawn(Vector3 origin, Vector2 direction, float spd, int dmg, Color color, float scale = 0.45f)
    {
        if (cachedOrbSprite == null)
        {
            Texture2D tex = new Texture2D(16, 16, TextureFormat.RGBA32, false);
            for (int y = 0; y < 16; y++)
            {
                for (int x = 0; x < 16; x++)
                {
                    float dx = (x - 7.5f) / 7.5f;
                    float dy = (y - 7.5f) / 7.5f;
                    float dist = Mathf.Sqrt(dx * dx + dy * dy);
                    float alpha = dist <= 1f ? Mathf.Clamp01(1f - dist * dist) : 0f;
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
                }
            }
            tex.Apply();
            cachedOrbSprite = Sprite.Create(tex, new Rect(0, 0, 16, 16), new Vector2(0.5f, 0.5f), 16f);
        }

        GameObject go = new GameObject("EnemyProjectile");
        go.transform.position = origin;
        go.transform.localScale = Vector3.one * scale;

        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = cachedOrbSprite;
        sr.color = color;
        sr.sortingOrder = 5;

        CircleCollider2D col = go.AddComponent<CircleCollider2D>();
        col.isTrigger = true;
        col.radius = 0.4f;

        Rigidbody2D rb = go.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0f;

        EnemyProjectile proj = go.AddComponent<EnemyProjectile>();
        proj.speed = spd;
        proj.damage = dmg;
        proj.moveDirection = direction.sqrMagnitude > 0.0001f ? direction.normalized : Vector2.left;
    }

    void Start()
    {
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = moveDirection * speed;
        }
        Destroy(gameObject, lifetime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Bullet")) return;
        if (other.GetComponentInParent<BossHealth>() != null || other.GetComponentInParent<MinionHealth>() != null) return;

        PlayerHealth player = other.GetComponentInParent<PlayerHealth>();
        if (player != null)
        {
            player.TakeDamage(damage);
            Destroy(gameObject);
            return;
        }

        Obstacle2D obstacle = other.GetComponentInParent<Obstacle2D>();
        if (obstacle != null)
        {
            obstacle.TakeDamage(damage);
            Destroy(gameObject);
            return;
        }

        if (!other.isTrigger)
        {
            Destroy(gameObject);
        }
    }
}
