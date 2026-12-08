using System.Collections;
using UnityEngine;

public class BossFormController : MonoBehaviour
{
    [Header("Sprites (Human/Normal First -> Ghoul Form)")]
    public Sprite initialSprite;
    public Sprite ghoulSprite;
    public float transformDuration = 0.85f;

    private SpriteRenderer spriteRenderer;
    private BossMovement bossMovement;
    private BossHealth bossHealth;
    private BossAbility2D bossAbility;
    private CharacterAnimation2D anim;
    private Collider2D bossCollider;
    private bool hasTransformed;

    public bool IsBossFighting => hasTransformed && gameObject.activeInHierarchy;

    void Awake()
    {
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        bossMovement = GetComponent<BossMovement>();
        bossHealth = GetComponent<BossHealth>();
        bossAbility = GetComponent<BossAbility2D>();
        anim = GetComponentInChildren<CharacterAnimation2D>();
        bossCollider = GetComponent<Collider2D>();

        SetInitialDormantState();
    }

    public void SetInitialDormantState()
    {
        hasTransformed = false;
        if (spriteRenderer != null && initialSprite != null)
        {
            spriteRenderer.sprite = initialSprite;
        }
        if (bossMovement != null) bossMovement.enabled = false;
        if (bossHealth != null) bossHealth.enabled = false;
        if (bossAbility != null) bossAbility.enabled = false;
        if (bossCollider != null) bossCollider.enabled = false;
    }

    public void BeginTransformAndFight()
    {
        if (hasTransformed) return;
        hasTransformed = true;

        if (!gameObject.activeSelf)
        {
            gameObject.SetActive(true);
        }

        StartCoroutine(TransformSequence());
    }

    private IEnumerator TransformSequence()
    {
        if (anim != null)
        {
            anim.TriggerTransform();
            anim.SetDemonicAura(true);
        }

        HorrorAudio2D.PlayBossTransform();
        HorrorLightFlicker2D.TriggerNightmare(1.0f);
        CameraFollow2D.TriggerShake(0.2f, 0.4f);

        yield return new WaitForSeconds(transformDuration * 0.5f);

        if (spriteRenderer != null && ghoulSprite != null)
        {
            spriteRenderer.sprite = ghoulSprite;
        }

        yield return new WaitForSeconds(transformDuration * 0.5f);

        if (bossCollider != null) bossCollider.enabled = true;
        if (bossHealth != null) bossHealth.enabled = true;
        if (bossMovement != null) bossMovement.enabled = true;
        if (bossAbility != null) bossAbility.enabled = true;
    }
}
