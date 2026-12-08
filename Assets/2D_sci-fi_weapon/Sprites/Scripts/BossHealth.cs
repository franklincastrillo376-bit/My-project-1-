using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class BossHealth : MonoBehaviour
{
    public int maxHealth = 100;
    public UnityEvent onLowHealth = new UnityEvent();
    public UnityEvent onDefeated = new UnityEvent();

    private int currentHealth;
    private bool phase2Triggered;
    private bool lowHealthTriggered;
    private bool defeated;
    private CharacterAnimation2D anim;
    private SpriteRenderer spriteRenderer;
    private Color originalColor = Color.white;
    private Coroutine flashRoutine;

    public int CurrentHealth => currentHealth;
    public int CurrentPhase => lowHealthTriggered ? 3 : (phase2Triggered ? 2 : 1);

    void Awake()
    {
        currentHealth = maxHealth;
        anim = GetComponentInChildren<CharacterAnimation2D>();
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            originalColor = spriteRenderer.color;
        }
    }

    public void HealBoss(int amount)
    {
        if (defeated || amount <= 0 || currentHealth <= 0) return;
        currentHealth = Mathf.Min(maxHealth, currentHealth + amount);
        FloatingPopup2D.ShowText(transform.position + Vector3.up * 1.2f, $"+{amount} HP", new Color(0.85f, 0.25f, 1f, 1f), 1.0f);
    }

    public void TakeDamage(int amount)
    {
        if (defeated || amount <= 0) return;

        currentHealth = Mathf.Max(0, currentHealth - amount);
        HorrorAudio2D.PlayEnemyHit();
        FloatingPopup2D.ShowText(transform.position + Vector3.up * 1.1f, $"-{amount}", new Color(1f, 0.45f, 0.4f, 1f), 1.1f);

        if (!phase2Triggered && currentHealth > 0 && currentHealth <= Mathf.CeilToInt(maxHealth * 0.5f))
        {
            phase2Triggered = true;
            CameraFollow2D.TriggerShake(0.16f, 0.2f);
            GameHUD.ShowNotification($"{gameObject.name.ToUpper()} ENTERS PHASE 2!");
        }

        if (!lowHealthTriggered && currentHealth > 0 && currentHealth <= Mathf.CeilToInt(maxHealth * 0.2f))
        {
            lowHealthTriggered = true;
            if (anim != null) anim.SetEnraged(true);
            HorrorAudio2D.PlayBossTransform();
            GameHUD.ShowNotification($"{gameObject.name.ToUpper()} IS ENRAGED!");
            onLowHealth?.Invoke();
        }

        if (currentHealth <= 0)
        {
            defeated = true;
            if (anim != null) anim.TriggerDeath();
            onDefeated?.Invoke();
            gameObject.SetActive(false);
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
