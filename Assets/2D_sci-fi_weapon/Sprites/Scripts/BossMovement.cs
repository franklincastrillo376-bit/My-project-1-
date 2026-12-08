/*
 * BOSS VALUES:
 * June (Chapter 2 - School Lobby):
 *   speed = 1.5, stopDistance = 3, spawnEvery = 6
 *
 * Maddy (Chapter 3 - Classroom):
 *   speed = 1, stopDistance = 6, spawnEvery = 4
 *   Maddy's onLowHealth should call BossMovement.SpeedUp(1.5) (the near-death sequence).
 */
using UnityEngine;

public class BossMovement : MonoBehaviour
{
    public float speed = 1.5f;
    public float stopDistance = 3f;
    public GameObject minionPrefab;
    public float spawnEvery = 6f;

    [Header("Additional Minion Variants & Ground Options")]
    public GameObject[] extraMinionPrefabs = new GameObject[0];
    public bool lockYToGround = false;
    public bool clampYToFloorBand = false;
    public float minFloorY = -3.4f;
    public float maxFloorY = -2.0f;
    public bool minionsStayOnGround = false;
    public float minionGroundY = -3.35f;

    private Rigidbody2D rb;
    private Transform player;
    private float spawnTimer;
    private CharacterAnimation2D anim;
    private bool warnedMissingMinion;
    private float groundY;
    private int spawnCycleIndex;

    void Awake()
    {
        anim = GetComponentInChildren<CharacterAnimation2D>();
    }

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        groundY = transform.position.y;
        CachePlayer();
        spawnTimer = spawnEvery;
    }

    void OnEnable()
    {
        CachePlayer();
        spawnTimer = spawnEvery;
    }

    void Update()
    {
        if (Time.timeScale == 0f || player == null) return;
        if (spawnEvery <= 0f) return;

        spawnTimer -= Time.deltaTime;
        if (spawnTimer <= 0f)
        {
            spawnTimer = spawnEvery;
            GameObject prefabToSpawn = PickMinionPrefab();
            if (prefabToSpawn != null)
            {
                Vector3 spawnPos = transform.position;
                if (minionsStayOnGround)
                {
                    spawnPos.y = minionGroundY;
                }

                GameObject minionObj = Instantiate(prefabToSpawn, spawnPos, Quaternion.identity);
                if (minionsStayOnGround)
                {
                    MinionAI minionAI = minionObj.GetComponent<MinionAI>();
                    if (minionAI != null)
                    {
                        minionAI.clampYToFloorBand = true;
                        minionAI.minFloorY = minFloorY;
                        minionAI.maxFloorY = maxFloorY;
                    }
                }

                if (anim != null) anim.TriggerAttack();
            }
            else if (!warnedMissingMinion)
            {
                Debug.LogWarning("BossMovement: minionPrefab is not assigned.", this);
                warnedMissingMinion = true;
            }
        }
    }

    private GameObject PickMinionPrefab()
    {
        if (extraMinionPrefabs == null || extraMinionPrefabs.Length == 0)
        {
            return minionPrefab;
        }

        int total = extraMinionPrefabs.Length + (minionPrefab != null ? 1 : 0);
        if (total == 0) return null;

        int pick = spawnCycleIndex % total;
        spawnCycleIndex++;

        if (minionPrefab != null)
        {
            if (pick == 0) return minionPrefab;
            return extraMinionPrefabs[pick - 1];
        }

        return extraMinionPrefabs[pick];
    }

    void FixedUpdate()
    {
        if (rb == null) return;

        if (Time.timeScale == 0f || player == null)
        {
            rb.linearVelocity = Vector2.zero;
            if (anim != null) anim.SetMoveSpeed(0f);
            return;
        }

        if (lockYToGround)
        {
            float dx = player.position.x - rb.position.x;
            float distX = Mathf.Abs(dx);
            Vector2 pos = rb.position;
            pos.y = groundY;
            rb.position = pos;

            if (distX > stopDistance && distX > 0.001f)
            {
                rb.linearVelocity = new Vector2(Mathf.Sign(dx) * speed, 0f);
                if (anim != null) anim.SetMoveSpeed(speed);
            }
            else
            {
                rb.linearVelocity = Vector2.zero;
                if (anim != null) anim.SetMoveSpeed(0f);
            }
            return;
        }

        if (clampYToFloorBand)
        {
            Vector2 pos = rb.position;
            pos.y = Mathf.Clamp(pos.y, minFloorY, maxFloorY);
            rb.position = pos;
        }

        Vector2 toPlayer = (Vector2)player.position - rb.position;
        float distance = toPlayer.magnitude;

        if (distance > stopDistance && distance > 0.0001f)
        {
            Vector2 vel = (toPlayer / distance) * speed;
            if (clampYToFloorBand && ((rb.position.y <= minFloorY && vel.y < 0f) || (rb.position.y >= maxFloorY && vel.y > 0f)))
            {
                vel.y = 0f;
            }
            rb.linearVelocity = vel;
            if (anim != null) anim.SetMoveSpeed(speed);
        }
        else
        {
            rb.linearVelocity = Vector2.zero;
            if (anim != null) anim.SetMoveSpeed(0f);
        }
    }

    public void SpeedUp(float multiplier)
    {
        if (multiplier <= 0f) return;

        speed *= multiplier;
        if (spawnEvery > 0f)
        {
            spawnEvery = Mathf.Max(0.5f, spawnEvery / multiplier);
            spawnTimer = Mathf.Min(spawnTimer, spawnEvery);
        }

        if (anim != null)
        {
            anim.SetEnraged(true);
        }
    }

    private void CachePlayer()
    {
        if (player != null) return;
        GameObject playerObj = GameObject.FindWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
        }
    }
}
