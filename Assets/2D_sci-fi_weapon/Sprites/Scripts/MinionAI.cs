using UnityEngine;

public enum MinionPower
{
    Normal,
    AcidSpitter,
    DashSprinter,
    ArmoredTank
}

public enum EnemyAIState
{
    Idle = 0,
    Patrol = 1,
    Chase = 2,
    Attack = 3,
    Stagger = 4,
    Dead = 5
}

public class MinionAI : MonoBehaviour
{
    public float speed = 2f;
    public int damage = 1;
    public float damageInterval = 1.5f;
    public float rotationOffset = -90f;

    [Header("AI Behavior States")]
    public EnemyAIState currentState = EnemyAIState.Idle;
    public float patrolDistance = 2.4f;
    public float patrolPauseDuration = 0.8f;
    public float detectRange = 13f;
    public float staggerDuration = 0.22f;

    [Header("Minion Specific Power")]
    public MinionPower power = MinionPower.Normal;
    public float abilityCooldown = 3.2f;
    public float knockbackResistance = 1f;
    public bool onlyActInCameraFrame = true;

    [Header("Ground / Side-View Options")]
    public bool lockYToGround = false;
    public bool clampYToFloorBand = false;
    public float minFloorY = -3.65f;
    public float maxFloorY = -2.45f;

    private Rigidbody2D rb;
    private Collider2D bodyCollider;
    private Transform player;
    private Camera mainCam;
    private float nextDamageTime;
    private CharacterAnimation2D anim;
    private Vector2 knockbackVelocity;
    private float knockbackTimer;
    private float staggerTimer;
    private float groundY;
    private float spawnX;
    private int patrolDir = 1;
    private float patrolPauseTimer;
    private float abilityTimer;
    private float dashBurstTimer;
    private float attackAnimTimer;
    private bool isDead;

    void Awake()
    {
        anim = GetComponentInChildren<CharacterAnimation2D>();
        bodyCollider = GetComponent<Collider2D>();
    }

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        mainCam = Camera.main;
        groundY = transform.position.y;
        spawnX = transform.position.x;
        abilityTimer = Random.Range(1.2f, abilityCooldown);
        GameObject playerObj = GameObject.FindWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
        }
    }

    public void ApplyKnockback(Vector2 direction, float force, float duration = 0.08f)
    {
        if (isDead || direction.sqrMagnitude <= 0.0001f || force <= 0f) return;
        if (lockYToGround) direction.y = 0f;
        if (direction.sqrMagnitude <= 0.0001f) return;

        float scaledForce = force / Mathf.Max(0.25f, knockbackResistance);
        knockbackVelocity = direction.normalized * scaledForce;
        knockbackTimer = duration;
        staggerTimer = staggerDuration;
        currentState = EnemyAIState.Stagger;
    }

    public void EnterDeathState()
    {
        if (isDead) return;
        isDead = true;
        currentState = EnemyAIState.Dead;
        if (rb != null) rb.linearVelocity = Vector2.zero;
        if (bodyCollider != null) bodyCollider.enabled = false;
        if (anim != null)
        {
            anim.SetAIState((int)currentState);
            anim.SetMoveSpeed(0f);
            anim.TriggerDeath();
        }
    }

    private bool IsInCameraFrame()
    {
        if (!onlyActInCameraFrame) return true;
        if (mainCam == null) mainCam = Camera.main;
        if (mainCam == null) return true;

        Vector3 vp = mainCam.WorldToViewportPoint(transform.position);
        return vp.z > 0f && vp.x >= -0.05f && vp.x <= 1.05f && vp.y >= -0.08f && vp.y <= 1.08f;
    }

    void Update()
    {
        if (isDead || Time.timeScale == 0f || player == null) return;

        if (attackAnimTimer > 0f)
        {
            attackAnimTimer -= Time.deltaTime;
        }

        if (staggerTimer > 0f)
        {
            staggerTimer -= Time.deltaTime;
            currentState = EnemyAIState.Stagger;
            if (anim != null) anim.SetAIState((int)currentState);
            return;
        }

        if (!IsInCameraFrame())
        {
            dashBurstTimer = 0f;
            currentState = EnemyAIState.Idle;
            if (anim != null) anim.SetAIState((int)currentState);
            return;
        }

        if (dashBurstTimer > 0f)
        {
            dashBurstTimer -= Time.deltaTime;
        }

        if (power == MinionPower.AcidSpitter || power == MinionPower.DashSprinter || power == MinionPower.ArmoredTank)
        {
            abilityTimer -= Time.deltaTime;
            if (abilityTimer <= 0f)
            {
                abilityTimer = abilityCooldown;
                TriggerPower();
            }
        }
    }

    private void TriggerPower()
    {
        if (player == null || isDead) return;

        currentState = EnemyAIState.Attack;
        attackAnimTimer = 0.35f;
        HorrorAudio2D.PlayEnemyAttack();

        if (power == MinionPower.AcidSpitter)
        {
            // Zombie Teacher: Lobs a toxic flask that splatters into a bubbling Acid Pool on the floor
            Vector3 targetFloor = new Vector3(player.position.x, transform.position.y - 1.15f, 0f);
            HazardZone2D.SpawnAcidLob(transform.position + Vector3.up * 0.4f, targetFloor, damage);
            if (anim != null) anim.TriggerAttack();
        }
        else if (power == MinionPower.DashSprinter)
        {
            // Zombie Girl: Banshee Shriek Wave + high-speed Claw Lunge
            HazardZone2D.SpawnShriekRing(transform.position, 2.5f, new Color(0.95f, 0.25f, 0.55f, 0.75f), 0);
            dashBurstTimer = 0.52f;
            if (anim != null) anim.TriggerAttack();
        }
        else if (power == MinionPower.ArmoredTank)
        {
            // Zombie Boy: Juggernaut Ground Slam sending a creeping floor shockwave
            Vector2 dir = new Vector2(Mathf.Sign(player.position.x - transform.position.x), 0f);
            if (dir.x == 0f) dir.x = -1f;
            Vector3 floorOrigin = new Vector3(transform.position.x + dir.x * 0.7f, transform.position.y - 0.9f, 0f);
            HazardZone2D.SpawnGroundWave(floorOrigin, dir, 7.5f, new Color(0.95f, 0.45f, 0.15f, 0.9f), damage, 1.35f);
            CameraFollow2D.TriggerShake(0.1f, 0.12f);
            if (anim != null) anim.TriggerAttack();
        }
    }

    void FixedUpdate()
    {
        if (rb == null) return;

        if (isDead || Time.timeScale == 0f)
        {
            rb.linearVelocity = Vector2.zero;
            if (anim != null) anim.SetMoveSpeed(0f);
            return;
        }

        if (lockYToGround)
        {
            Vector2 pos = rb.position;
            pos.y = groundY;
            rb.position = pos;
            rb.rotation = 0f;
        }
        else if (clampYToFloorBand)
        {
            Vector2 pos = rb.position;
            pos.y = Mathf.Clamp(pos.y, minFloorY, maxFloorY);
            rb.position = pos;
            rb.rotation = 0f;
        }

        if (knockbackTimer > 0f)
        {
            knockbackTimer -= Time.fixedDeltaTime;
            rb.linearVelocity = lockYToGround ? new Vector2(knockbackVelocity.x, 0f) : knockbackVelocity;
            return;
        }

        if (staggerTimer > 0f)
        {
            rb.linearVelocity = Vector2.zero;
            if (anim != null) anim.SetMoveSpeed(0f);
            return;
        }

        if (!IsInCameraFrame() || player == null)
        {
            rb.linearVelocity = Vector2.zero;
            currentState = EnemyAIState.Idle;
            if (anim != null)
            {
                anim.SetAIState((int)currentState);
                anim.SetMoveSpeed(0f);
            }
            return;
        }

        float distToPlayer = Vector2.Distance(rb.position, player.position);
        if (distToPlayer > detectRange)
        {
            RunPatrolMovement();
            return;
        }

        currentState = attackAnimTimer > 0f ? EnemyAIState.Attack : EnemyAIState.Chase;
        if (anim != null) anim.SetAIState((int)currentState);

        float currentSpeed = dashBurstTimer > 0f ? speed * 2.2f : speed;

        if (lockYToGround)
        {
            float dx = player.position.x - rb.position.x;
            if (Mathf.Abs(dx) > 0.05f)
            {
                rb.linearVelocity = new Vector2(Mathf.Sign(dx) * currentSpeed, 0f);
                if (anim != null) anim.SetMoveSpeed(currentSpeed);
            }
            else
            {
                rb.linearVelocity = Vector2.zero;
                if (anim != null) anim.SetMoveSpeed(0f);
            }
            return;
        }

        Vector2 dir = (Vector2)player.position - rb.position;
        if (power == MinionPower.AcidSpitter && dir.magnitude < 4.5f)
        {
            rb.linearVelocity = Vector2.zero;
            if (anim != null) anim.SetMoveSpeed(0f);
            return;
        }

        if (dir.sqrMagnitude > 0.0001f)
        {
            Vector2 normalizedDir = dir.normalized;
            rb.linearVelocity = normalizedDir * currentSpeed;
            if (!clampYToFloorBand)
            {
                rb.rotation = Mathf.Atan2(normalizedDir.y, normalizedDir.x) * Mathf.Rad2Deg + rotationOffset;
            }
            if (anim != null) anim.SetMoveSpeed(currentSpeed);
        }
        else
        {
            rb.linearVelocity = Vector2.zero;
            if (anim != null) anim.SetMoveSpeed(0f);
        }
    }

    private void RunPatrolMovement()
    {
        if (patrolPauseTimer > 0f)
        {
            patrolPauseTimer -= Time.fixedDeltaTime;
            rb.linearVelocity = Vector2.zero;
            currentState = EnemyAIState.Idle;
            if (anim != null)
            {
                anim.SetAIState((int)currentState);
                anim.SetMoveSpeed(0f);
            }
            return;
        }

        currentState = EnemyAIState.Patrol;
        float patrolSpeed = speed * 0.45f;
        rb.linearVelocity = new Vector2(patrolDir * patrolSpeed, 0f);

        if (rb.position.x >= spawnX + patrolDistance && patrolDir > 0)
        {
            patrolDir = -1;
            patrolPauseTimer = patrolPauseDuration;
        }
        else if (rb.position.x <= spawnX - patrolDistance && patrolDir < 0)
        {
            patrolDir = 1;
            patrolPauseTimer = patrolPauseDuration;
        }

        if (anim != null)
        {
            anim.SetAIState((int)currentState);
            anim.SetMoveSpeed(patrolSpeed);
        }
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        if (isDead || Time.timeScale == 0f || Time.time < nextDamageTime) return;
        if (!IsInCameraFrame()) return;

        PlayerHealth playerHealth = collision.collider.GetComponentInParent<PlayerHealth>();
        if (playerHealth != null)
        {
            nextDamageTime = Time.time + damageInterval;
            currentState = EnemyAIState.Attack;
            attackAnimTimer = 0.35f;
            HorrorAudio2D.PlayEnemyAttack();
            playerHealth.TakeDamage(damage);
            if (anim != null)
            {
                anim.SetAIState((int)currentState);
                anim.TriggerAttack();
            }
        }
    }
}
