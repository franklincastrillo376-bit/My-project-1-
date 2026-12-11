using UnityEngine;

public class HealthKitPickup : MonoBehaviour
{
    public int kitsGranted = 1;
    public float bobHeight = 0.08f;
    public float bobSpeed = 2.4f;

    private Vector3 basePos;
    private SpriteRenderer sr;

    public static GameObject Spawn(Vector3 position, Sprite sprite)
    {
        if (sprite == null)
        {
            Debug.LogError("HealthKitPickup.Spawn: sprite is null. Check MedkitSpritePath in DeadwoodGameBuilder and that HealthPotion is set to Single.");
            return null;
        }

        GameObject go = new GameObject("HealthKitPickup");
        go.transform.position = position;
        go.transform.localScale = new Vector3(0.14f, 0.14f, 1f);

        SpriteRenderer renderer = go.AddComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        renderer.sortingOrder = 3;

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
}