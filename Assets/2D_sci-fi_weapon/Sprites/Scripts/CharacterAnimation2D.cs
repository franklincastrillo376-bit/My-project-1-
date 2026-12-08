using System.Collections;
using UnityEngine;

public class CharacterAnimation2D : MonoBehaviour
{
    [Header("Smooth Idle & Walk Animation (2D Sprite Fallback)")]
    public float breathSpeed = 2.0f;
    public float breathAmount = 0.025f;
    public float walkCycleSpeed = 7.5f;
    public float walkBobHeight = 0.045f;
    public float walkTiltAngle = 2.4f;
    public float walkSquash = 0.03f;

    [Header("Upright Sprite Options (for 2D Child Visuals)")]
    public bool keepUpright = false;
    public bool flipXWithVelocity = false;
    public bool flipXWithParentAim = false;
    public bool spriteFacesLeftByDefault = false;

    [Header("3D Hybrid Character Integration (Optional)")]
    [Tooltip("Assign your 3D character root Transform if using a 3D FBX model instead of a 2D sprite.")]
    public Transform model3DRoot;
    public Animator externalAnimator;
    public float model3DRightYaw = 90f;
    public float model3DLeftYaw = -90f;
    public float model3DTurnSpeed = 14f;
    public float runSpeedThreshold = 6.5f;

    [Header("Action, Heal & Hit Feedback")]
    public float attackPunchScale = 0.09f;
    public float hitFlashDuration = 0.12f;
    public float hitShakeAmount = 0.045f;
    public Color hitFlashColor = new Color(1f, 0.35f, 0.35f, 1f);
    public Color healGlowColor = new Color(0.45f, 1f, 0.55f, 1f);

    [Header("Demonic & Enraged Boss Animation")]
    public bool demonicAura = false;
    public Color demonicColor = new Color(0.95f, 0.4f, 0.65f, 1f);
    public float demonicHoverHeight = 0.12f;
    public Color enragedTint = new Color(1f, 0.35f, 0.35f, 1f);
    public float enragedPulseSpeed = 5f;

    private SpriteRenderer spriteRenderer;
    private Renderer[] meshRenderers3D;
    private Animator animator;
    private Rigidbody2D parentRb;
    private PlayerMovement playerMovement;
    private bool hasOwnRigidbody;

    private Vector3 baseLocalPos;
    private Vector3 baseLocalScale;
    private Color baseColor = Color.white;

    private float manualSpeed = -1f;
    private float smoothedSpeed;
    private float walkPhase;
    private float attackPunch;
    private float jumpSquash;
    private float jumpOffset;
    private float hitTimer;
    private float healTimer;
    private float transformTimer;
    private float wispTimer;
    private bool enraged;
    private bool isGrounded = true;
    private bool isReloading;
    private bool isDead;
    private bool isRunning;
    private int aiStateValue;
    private int currentFacingSign = 1;

    private bool paramsCached;
    private bool hasParamSpeed;
    private bool hasParamIsMoving;
    private bool hasParamIsWalking;
    private bool hasParamIsRunning;
    private bool hasParamIsGrounded;
    private bool hasParamIsReloading;
    private bool hasParamIsDead;
    private bool hasParamAttack;
    private bool hasParamShoot;
    private bool hasParamJump;
    private bool hasParamReload;
    private bool hasParamHit;
    private bool hasParamDeath;
    private bool hasParamEnraged;
    private bool hasParamState;

    private static readonly int SpeedHash = Animator.StringToHash("Speed");
    private static readonly int IsMovingHash = Animator.StringToHash("IsMoving");
    private static readonly int IsWalkingHash = Animator.StringToHash("isWalking");
    private static readonly int IsRunningHash = Animator.StringToHash("IsRunning");
    private static readonly int IsGroundedHash = Animator.StringToHash("IsGrounded");
    private static readonly int IsReloadingHash = Animator.StringToHash("IsReloading");
    private static readonly int IsDeadHash = Animator.StringToHash("IsDead");
    private static readonly int AttackHash = Animator.StringToHash("Attack");
    private static readonly int ShootHash = Animator.StringToHash("Shoot");
    private static readonly int JumpHash = Animator.StringToHash("Jump");
    private static readonly int ReloadHash = Animator.StringToHash("Reload");
    private static readonly int HitHash = Animator.StringToHash("Hit");
    private static readonly int DeathHash = Animator.StringToHash("Death");
    private static readonly int EnragedHash = Animator.StringToHash("Enraged");
    private static readonly int StateHash = Animator.StringToHash("State");
    private static Sprite cachedWispSprite;

    public bool HasDeathAnimation => animator != null && (hasParamDeath || hasParamIsDead);

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = externalAnimator != null ? externalAnimator : GetComponentInChildren<Animator>();
        if (model3DRoot != null)
        {
            meshRenderers3D = model3DRoot.GetComponentsInChildren<Renderer>(true);
        }

        hasOwnRigidbody = GetComponent<Rigidbody2D>() != null;
        parentRb = GetComponentInParent<Rigidbody2D>();
        playerMovement = GetComponentInParent<PlayerMovement>();

        baseLocalPos = transform.localPosition;
        baseLocalScale = transform.localScale;
        if (spriteRenderer != null)
        {
            baseColor = spriteRenderer.color;
        }

        CacheAnimatorParameters();
    }

    void Start()
    {
        if (!paramsCached)
        {
            CacheAnimatorParameters();
        }
    }

    public void SetMoveSpeed(float speed)
    {
        manualSpeed = speed;
    }

    public void SetRunning(bool running)
    {
        isRunning = running;
    }

    public void SetGrounded(bool grounded)
    {
        isGrounded = grounded;
    }

    public void SetReloading(bool reloading)
    {
        isReloading = reloading;
    }

    public void SetAIState(int state)
    {
        aiStateValue = state;
    }

    public void SetJumpOffset(float offset)
    {
        jumpOffset = offset;
        isGrounded = offset <= 0.05f;
    }

    public void TriggerJump()
    {
        jumpSquash = 1f;
        isGrounded = false;
        if (animator != null && hasParamJump)
        {
            animator.SetTrigger(JumpHash);
        }
    }

    public void TriggerAttack()
    {
        attackPunch = 1f;
        if (animator != null)
        {
            if (hasParamShoot) animator.SetTrigger(ShootHash);
            if (hasParamAttack) animator.SetTrigger(AttackHash);
        }
    }

    public void TriggerReload()
    {
        isReloading = true;
        if (animator != null && hasParamReload)
        {
            animator.SetTrigger(ReloadHash);
        }
    }

    public void TriggerHit()
    {
        hitTimer = hitFlashDuration;
        if (animator != null && hasParamHit)
        {
            animator.SetTrigger(HitHash);
        }
    }

    public void TriggerDeath()
    {
        isDead = true;
        if (animator != null)
        {
            if (hasParamIsDead) animator.SetBool(IsDeadHash, true);
            if (hasParamDeath) animator.SetTrigger(DeathHash);
        }
    }

    public void TriggerHeal()
    {
        healTimer = 0.55f;
    }

    public void TriggerTransform()
    {
        transformTimer = 0.85f;
        SpawnDemonicBurst();
    }

    public void SetDemonicAura(bool active)
    {
        demonicAura = active;
    }

    public void SetEnraged(bool value)
    {
        enraged = value;
        if (animator != null && hasParamEnraged)
        {
            animator.SetBool(EnragedHash, value);
        }
    }

    void LateUpdate()
    {
        if (Time.timeScale == 0f) return;

        float dt = Time.deltaTime;
        Vector2 vel = parentRb != null ? parentRb.linearVelocity : Vector2.zero;
        float rawSpeed = manualSpeed >= 0f ? manualSpeed : vel.magnitude;
        smoothedSpeed = Mathf.Lerp(smoothedSpeed, rawSpeed, 1f - Mathf.Exp(-10f * dt));
        bool isMoving = rawSpeed > 0.08f && !isDead;
        bool runningNow = isMoving && (isRunning || smoothedSpeed >= runSpeedThreshold);

        Update3DFacingAndAnimator(vel, smoothedSpeed, isMoving, runningNow, dt);

        if (model3DRoot != null && spriteRenderer == null)
        {
            // For pure 3D character models driven by Animator, only lift for jump & emit demonic wisps
            if (!hasOwnRigidbody)
            {
                transform.localPosition = baseLocalPos + new Vector3(0f, jumpOffset, 0f);
            }
            Update3DDemonicEffects(dt);
            return;
        }

        float breath = Mathf.Sin(Time.time * breathSpeed) * breathAmount;

        float moveBlend = Mathf.Clamp01(smoothedSpeed / 2.5f);
        if (isMoving && jumpOffset <= 0.05f)
        {
            walkPhase += dt * walkCycleSpeed * Mathf.Clamp(smoothedSpeed * 0.25f, 0.7f, 1.35f);
        }

        float bob = Mathf.Abs(Mathf.Sin(walkPhase)) * walkBobHeight * moveBlend;
        float tilt = Mathf.Sin(walkPhase) * walkTiltAngle * moveBlend;
        float moveSquash = Mathf.Cos(walkPhase * 2f) * walkSquash * moveBlend;

        float demonicHover = demonicAura ? (0.5f + 0.5f * Mathf.Sin(Time.time * 2.4f)) * demonicHoverHeight : 0f;

        attackPunch = Mathf.MoveTowards(attackPunch, 0f, dt * 6f);
        float punch = attackPunch * attackPunchScale;

        jumpSquash = Mathf.MoveTowards(jumpSquash, 0f, dt * 5f);
        float jStretch = jumpSquash * 0.1f;

        float healLift = 0f;
        float healScale = 0f;
        if (healTimer > 0f)
        {
            healTimer = Mathf.Max(0f, healTimer - dt);
            float hp = 1f - (healTimer / 0.55f);
            float bell = Mathf.Sin(hp * Mathf.PI);
            healLift = bell * 0.14f;
            healScale = bell * 0.08f;
        }

        float transformPulse = 0f;
        if (transformTimer > 0f)
        {
            transformTimer = Mathf.Max(0f, transformTimer - dt);
            float tp = 1f - (transformTimer / 0.85f);
            transformPulse = Mathf.Sin(tp * Mathf.PI * 2f) * 0.14f;
        }

        float scaleX = baseLocalScale.x * (1f - breath * 0.4f - moveSquash + punch - jStretch * 0.6f + healScale + transformPulse);
        float scaleY = baseLocalScale.y * (1f + breath + moveSquash - punch * 0.4f + jStretch + healScale + transformPulse);
        transform.localScale = new Vector3(scaleX, scaleY, baseLocalScale.z);

        Vector2 shake = Vector2.zero;
        if (hitTimer > 0f)
        {
            hitTimer = Mathf.Max(0f, hitTimer - dt);
            shake = new Vector2(
                Mathf.Sin(Time.time * 80f),
                Mathf.Cos(Time.time * 95f)
            ) * hitShakeAmount;
        }

        if (!hasOwnRigidbody)
        {
            transform.localPosition = baseLocalPos + new Vector3(shake.x, bob + jumpOffset + demonicHover + healLift + shake.y, 0f);

            if (keepUpright && transform.parent != null)
            {
                transform.rotation = Quaternion.Euler(0f, 0f, tilt);
            }
            else
            {
                transform.localRotation = Quaternion.Euler(0f, 0f, tilt);
            }
        }

        Update3DDemonicEffects(dt);

        if (spriteRenderer != null)
        {
            UpdateFacingFlip(vel);

            if (hitTimer > 0f)
            {
                Color target = hitFlashColor;
                target.a = baseColor.a;
                spriteRenderer.color = target;
            }
            else if (healTimer > 0f)
            {
                float blend = Mathf.Sin((1f - healTimer / 0.55f) * Mathf.PI);
                Color glow = Color.Lerp(baseColor, healGlowColor, blend * 0.7f);
                glow.a = baseColor.a;
                spriteRenderer.color = glow;
            }
            else if (transformTimer > 0f)
            {
                float tp = 0.5f + 0.5f * Mathf.Sin(Time.time * 24f);
                Color ghoulGlow = Color.Lerp(baseColor, new Color(0.85f, 0.15f, 0.95f, baseColor.a), tp * 0.8f);
                spriteRenderer.color = ghoulGlow;
            }
            else if (enraged)
            {
                float t = 0.5f + 0.5f * Mathf.Sin(Time.time * enragedPulseSpeed);
                Color pulse = Color.Lerp(baseColor, enragedTint, t * 0.7f);
                pulse.a = baseColor.a;
                spriteRenderer.color = pulse;
            }
            else if (demonicAura)
            {
                float t = 0.5f + 0.5f * Mathf.Sin(Time.time * 3.2f);
                Color pulse = Color.Lerp(baseColor, demonicColor, t * 0.28f);
                pulse.a = baseColor.a;
                spriteRenderer.color = pulse;
            }
            else
            {
                spriteRenderer.color = baseColor;
            }
        }
    }

    private void Update3DFacingAndAnimator(Vector2 vel, float speed, bool isMoving, bool runningNow, float dt)
    {
        if (animator != null)
        {
            if (!paramsCached) CacheAnimatorParameters();
            if (hasParamSpeed) animator.SetFloat(SpeedHash, speed);
            if (hasParamIsMoving) animator.SetBool(IsMovingHash, isMoving);
            if (hasParamIsWalking) animator.SetBool(IsWalkingHash, isMoving);
            if (hasParamIsRunning) animator.SetBool(IsRunningHash, runningNow);
            if (hasParamIsGrounded) animator.SetBool(IsGroundedHash, isGrounded);
            if (hasParamIsReloading) animator.SetBool(IsReloadingHash, isReloading);
            if (hasParamIsDead) animator.SetBool(IsDeadHash, isDead);
            if (hasParamState) animator.SetInteger(StateHash, aiStateValue);
        }

        if (model3DRoot == null) return;

        if (playerMovement != null && playerMovement.sideViewFacing)
        {
            currentFacingSign = playerMovement.FacingSign >= 0 ? 1 : -1;
        }
        else if (Mathf.Abs(vel.x) > 0.08f)
        {
            currentFacingSign = vel.x >= 0f ? 1 : -1;
        }

        float targetYaw = currentFacingSign >= 0 ? model3DRightYaw : model3DLeftYaw;
        Quaternion targetRot = Quaternion.Euler(0f, targetYaw, 0f);
        model3DRoot.localRotation = Quaternion.Slerp(model3DRoot.localRotation, targetRot, 1f - Mathf.Exp(-model3DTurnSpeed * dt));

        if (meshRenderers3D != null && hitTimer > 0f)
        {
            hitTimer = Mathf.Max(0f, hitTimer - dt);
        }
    }

    private void Update3DDemonicEffects(float dt)
    {
        if (!demonicAura) return;
        wispTimer -= dt;
        if (wispTimer <= 0f)
        {
            wispTimer = enraged ? 0.12f : 0.22f;
            SpawnDemonicWisp();
        }
    }

    private void SpawnDemonicWisp()
    {
        EnsureWispSprite();
        GameObject wisp = new GameObject("DemonicWisp");
        wisp.transform.position = transform.position + new Vector3(Random.Range(-0.9f, 0.9f), Random.Range(-1.4f, 1.0f), 0f);
        wisp.transform.localScale = Vector3.one * Random.Range(0.28f, 0.55f);

        SpriteRenderer sr = wisp.AddComponent<SpriteRenderer>();
        sr.sprite = cachedWispSprite;
        sr.color = enraged
            ? new Color(1f, 0.18f, 0.25f, 0.65f)
            : new Color(0.55f, 0.12f, 0.75f, 0.55f);
        sr.sortingOrder = 1;

        StartCoroutine(AnimateWisp(wisp, sr, Random.Range(0.45f, 0.75f)));
    }

    private void SpawnDemonicBurst()
    {
        EnsureWispSprite();
        for (int i = 0; i < 14; i++)
        {
            GameObject wisp = new GameObject("TransformWisp");
            wisp.transform.position = transform.position;
            wisp.transform.localScale = Vector3.one * Random.Range(0.45f, 0.85f);

            SpriteRenderer sr = wisp.AddComponent<SpriteRenderer>();
            sr.sprite = cachedWispSprite;
            sr.color = i % 2 == 0
                ? new Color(0.9f, 0.15f, 0.25f, 0.85f)
                : new Color(0.45f, 0.1f, 0.65f, 0.85f);
            sr.sortingOrder = 6;

            Vector2 dir = Quaternion.Euler(0f, 0f, i * (360f / 14f)) * Vector2.right;
            StartCoroutine(AnimateBurstWisp(wisp, sr, dir * Random.Range(1.5f, 2.8f), 0.65f));
        }
    }

    private IEnumerator AnimateWisp(GameObject obj, SpriteRenderer sr, float duration)
    {
        float t = 0f;
        Vector3 start = obj.transform.position;
        Vector3 startScale = obj.transform.localScale;
        while (t < duration && obj != null)
        {
            t += Time.deltaTime;
            float p = Mathf.Clamp01(t / duration);
            obj.transform.position = start + new Vector3(Mathf.Sin(t * 6f) * 0.15f, p * 1.4f, 0f);
            obj.transform.localScale = Vector3.Lerp(startScale, startScale * 0.2f, p);
            Color c = sr.color;
            c.a = (1f - p) * 0.6f;
            sr.color = c;
            yield return null;
        }
        if (obj != null) Destroy(obj);
    }

    private IEnumerator AnimateBurstWisp(GameObject obj, SpriteRenderer sr, Vector2 velocity, float duration)
    {
        float t = 0f;
        Vector3 start = obj.transform.position;
        while (t < duration && obj != null)
        {
            t += Time.deltaTime;
            float p = Mathf.Clamp01(t / duration);
            float ease = 1f - (1f - p) * (1f - p);
            obj.transform.position = start + (Vector3)(velocity * ease);
            Color c = sr.color;
            c.a = (1f - p) * 0.85f;
            sr.color = c;
            yield return null;
        }
        if (obj != null) Destroy(obj);
    }

    private static void EnsureWispSprite()
    {
        if (cachedWispSprite != null) return;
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
        cachedWispSprite = Sprite.Create(tex, new Rect(0, 0, 16, 16), new Vector2(0.5f, 0.5f), 16f);
    }

    private void UpdateFacingFlip(Vector2 vel)
    {
        if (playerMovement != null && playerMovement.sideViewFacing)
        {
            bool facingLeft = playerMovement.FacingSign < 0;
            spriteRenderer.flipX = spriteFacesLeftByDefault ? !facingLeft : facingLeft;
            return;
        }

        if (flipXWithParentAim && transform.parent != null)
        {
            float aimX = transform.parent.up.x;
            if (Mathf.Abs(aimX) > 0.05f)
            {
                bool facingLeft = aimX < 0f;
                spriteRenderer.flipX = spriteFacesLeftByDefault ? !facingLeft : facingLeft;
                return;
            }
        }

        if (flipXWithVelocity && Mathf.Abs(vel.x) > 0.05f)
        {
            bool movingLeft = vel.x < 0f;
            spriteRenderer.flipX = spriteFacesLeftByDefault ? !movingLeft : movingLeft;
        }
    }

    private void CacheAnimatorParameters()
    {
        if (animator == null)
        {
            animator = externalAnimator != null ? externalAnimator : GetComponentInChildren<Animator>();
        }
        if (animator == null || !animator.isInitialized) return;

        hasParamSpeed = false;
        hasParamIsMoving = false;
        hasParamIsWalking = false;
        hasParamIsRunning = false;
        hasParamIsGrounded = false;
        hasParamIsReloading = false;
        hasParamIsDead = false;
        hasParamAttack = false;
        hasParamShoot = false;
        hasParamJump = false;
        hasParamReload = false;
        hasParamHit = false;
        hasParamDeath = false;
        hasParamEnraged = false;
        hasParamState = false;

        foreach (AnimatorControllerParameter param in animator.parameters)
        {
            if (param.nameHash == SpeedHash) hasParamSpeed = true;
            else if (param.nameHash == IsMovingHash) hasParamIsMoving = true;
            else if (param.nameHash == IsWalkingHash) hasParamIsWalking = true;
            else if (param.nameHash == IsRunningHash) hasParamIsRunning = true;
            else if (param.nameHash == IsGroundedHash) hasParamIsGrounded = true;
            else if (param.nameHash == IsReloadingHash) hasParamIsReloading = true;
            else if (param.nameHash == IsDeadHash) hasParamIsDead = true;
            else if (param.nameHash == AttackHash) hasParamAttack = true;
            else if (param.nameHash == ShootHash) hasParamShoot = true;
            else if (param.nameHash == JumpHash) hasParamJump = true;
            else if (param.nameHash == ReloadHash) hasParamReload = true;
            else if (param.nameHash == HitHash) hasParamHit = true;
            else if (param.nameHash == DeathHash) hasParamDeath = true;
            else if (param.nameHash == EnragedHash) hasParamEnraged = true;
            else if (param.nameHash == StateHash) hasParamState = true;
        }

        paramsCached = animator.parameterCount > 0;
    }
}
