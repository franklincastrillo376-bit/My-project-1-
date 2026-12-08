using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 12f;
    public int damage = 1;
    public int pierceRemaining = 0;
    public float splashRadius = 0f;

    private Rigidbody2D rb;
    private bool hasStopped;
    private readonly HashSet<GameObject> hitTargets = new HashSet<GameObject>();
    private Color bulletTint = new Color(0.75f, 1f, 1f, 1f);

    public void Configure(Sprite sprite, Color color, int dmg, float spd, int pierce, float splash)
    {
        damage = dmg;
        speed = spd;
        pierceRemaining = pierce;
        splashRadius = splash;
        bulletTint = color;

        SpriteRenderer sr = GetComponentInChildren<SpriteRenderer>();
        if (sr != null)
        {
            if (sprite != null) sr.sprite = sprite;
            sr.color = color;
        }

        TrailRenderer trail = GetComponent<TrailRenderer>();
        if (trail != null)
        {
            trail.startColor = new Color(color.r, color.g, color.b, 0.9f);
            trail.endColor = new Color(color.r, color.g, color.b, 0f);
        }

        if (rb != null)
        {
            rb.linearVelocity = transform.up * speed;
        }
    }

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = transform.up * speed;
        }
        Destroy(gameObject, 3f);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (hasStopped) return;
        if (other.CompareTag("Player") || other.CompareTag("Bullet")) return;

        BossHealth boss = other.GetComponentInParent<BossHealth>();
        MinionHealth minion = other.GetComponentInParent<MinionHealth>();
        Obstacle2D obstacle = other.GetComponentInParent<Obstacle2D>();

        // Let bullets pass through non-target trigger zones (DialogueTrigger, pickups, etc.)
        if (other.isTrigger && boss == null && minion == null && obstacle == null) return;

        GameObject targetGo = other.transform.root.gameObject;
        if (boss != null) targetGo = boss.gameObject;
        else if (minion != null) targetGo = minion.gameObject;
        else if (obstacle != null) targetGo = obstacle.gameObject;

        if (!hitTargets.Add(targetGo)) return;

        if (splashRadius > 0f)
        {
            ApplySplashDamage();
            hasStopped = true;
            Destroy(gameObject);
            return;
        }

        if (boss != null)
        {
            boss.TakeDamage(damage);
            FloatingPopup2D.SpawnHitSparks(transform.position, bulletTint, 5);
        }
        else if (minion != null)
        {
            minion.TakeDamage(damage);
            FloatingPopup2D.SpawnHitSparks(transform.position, bulletTint, 5);
            MinionAI minionAI = minion.GetComponent<MinionAI>();
            if (minionAI != null)
            {
                minionAI.ApplyKnockback(transform.up, 3.5f);
            }
        }
        else if (obstacle != null)
        {
            obstacle.TakeDamage(damage);
            FloatingPopup2D.SpawnHitSparks(transform.position, new Color(1f, 0.8f, 0.45f, 1f), 5);
        }

        if ((minion != null || boss != null) && pierceRemaining > 0)
        {
            pierceRemaining--;
            return;
        }

        hasStopped = true;
        Destroy(gameObject);
    }

    private void ApplySplashDamage()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, splashRadius);
        HashSet<GameObject> splashed = new HashSet<GameObject>();

        foreach (Collider2D hit in hits)
        {
            if (hit.CompareTag("Player") || hit.CompareTag("Bullet")) continue;

            BossHealth boss = hit.GetComponentInParent<BossHealth>();
            if (boss != null && splashed.Add(boss.gameObject))
            {
                boss.TakeDamage(damage);
                continue;
            }

            MinionHealth minion = hit.GetComponentInParent<MinionHealth>();
            if (minion != null && splashed.Add(minion.gameObject))
            {
                minion.TakeDamage(damage);
                MinionAI ai = minion.GetComponent<MinionAI>();
                if (ai != null)
                {
                    Vector2 pushDir = ((Vector2)minion.transform.position - (Vector2)transform.position);
                    if (pushDir.sqrMagnitude < 0.01f) pushDir = transform.up;
                    ai.ApplyKnockback(pushDir, 6f, 0.14f);
                }
                continue;
            }

            Obstacle2D obs = hit.GetComponentInParent<Obstacle2D>();
            if (obs != null && splashed.Add(obs.gameObject))
            {
                obs.TakeDamage(damage);
            }
        }

        HorrorBomb2D.SpawnExplosionAnimation(transform.position, splashRadius);
        HorrorAudio2D.PlayExplosion();
        CameraFollow2D.TriggerShake(0.16f, 0.14f);
    }
}
