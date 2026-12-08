using System.Collections;
using UnityEngine;

public class Obstacle2D : MonoBehaviour
{
    public bool destructible = true;
    public int health = 4;
    public bool dropHealthKitOnBreak = true;
    public Sprite healthKitSprite;

    private SpriteRenderer spriteRenderer;
    private Color baseColor = Color.white;
    private Coroutine flashRoutine;

    void Awake()
    {
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            baseColor = spriteRenderer.color;
        }
    }

    public void TakeDamage(int amount)
    {
        if (!destructible || amount <= 0 || health <= 0) return;

        health -= amount;
        if (health <= 0)
        {
            if (dropHealthKitOnBreak)
            {
                HealthKitPickup.Spawn(transform.position, healthKitSprite);
            }
            Destroy(gameObject);
            return;
        }

        if (spriteRenderer != null && gameObject.activeInHierarchy)
        {
            if (flashRoutine != null) StopCoroutine(flashRoutine);
            flashRoutine = StartCoroutine(FlashHit());
        }
    }

    private IEnumerator FlashHit()
    {
        spriteRenderer.color = new Color(1f, 0.7f, 0.4f, baseColor.a);
        yield return new WaitForSeconds(0.08f);
        if (spriteRenderer != null) spriteRenderer.color = baseColor;
        flashRoutine = null;
    }
}
