using System.Collections;
using UnityEngine;

public class MinionHealth : MonoBehaviour
{
    public int health = 3;

    private CharacterAnimation2D anim;
    private MinionAI minionAI;
    private SpriteRenderer spriteRenderer;
    private Color originalColor = Color.white;
    private Coroutine flashRoutine;
    private bool isDying;

    void Awake()
    {
        anim = GetComponentInChildren<CharacterAnimation2D>();
        minionAI = GetComponent<MinionAI>();
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            originalColor = spriteRenderer.color;
        }
    }

    public void TakeDamage(int amount)
    {
        if (isDying || amount <= 0 || health <= 0) return;

        health -= amount;
        HorrorAudio2D.PlayEnemyHit();
        FloatingPopup2D.ShowText(transform.position + Vector3.up * 0.6f, $"-{amount}", new Color(1f, 0.85f, 0.35f, 1f), 0.9f);

        if (health <= 0)
        {
            health = 0;
            isDying = true;
            FloatingPopup2D.SpawnHitSparks(transform.position, new Color(0.75f, 0.15f, 0.2f, 1f), 10);

            if (anim != null && anim.HasDeathAnimation && minionAI != null)
            {
                minionAI.EnterDeathState();
                Destroy(gameObject, 0.85f);
            }
            else
            {
                Destroy(gameObject);
            }
            return;
        }

        if (anim != null)
        {
            anim.TriggerHit();
        }
        else if (spriteRenderer != null && gameObject.activeInHierarchy)
        {
            if (flashRoutine != null) StopCoroutine(flashRoutine);
            flashRoutine = StartCoroutine(FlashHit());
        }
    }

    private IEnumerator FlashHit()
    {
        spriteRenderer.color = new Color(1f, 0.35f, 0.35f, originalColor.a);
        yield return new WaitForSeconds(0.1f);
        if (spriteRenderer != null) spriteRenderer.color = originalColor;
        flashRoutine = null;
    }
}
