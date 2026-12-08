using System.Collections;
using UnityEngine;

public enum BossPowerType
{
    JuneShadowDetention,
    MaddyGhoulBarrage
}

public class BossAbility2D : MonoBehaviour
{
    public BossPowerType powerType = BossPowerType.JuneShadowDetention;
    public Sprite bombSprite;
    public float attackInterval = 3.4f;
    public float projectileSpeed = 7.0f;
    public int projectileDamage = 1;
    public bool onlyAttackInCameraFrame = true;

    private Transform player;
    private Camera mainCam;
    private BossHealth bossHealth;
    private Rigidbody2D rb;
    private CharacterAnimation2D anim;
    private float timer;
    private int attackCount;
    private int lastPowerIndex = -1;
    private bool isExecutingSkill;

    void Awake()
    {
        bossHealth = GetComponent<BossHealth>();
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponentInChildren<CharacterAnimation2D>();
    }

    void OnEnable()
    {
        timer = 0.9f;
        attackCount = 0;
        isExecutingSkill = false;
        mainCam = Camera.main;
        GameObject playerObj = GameObject.FindWithTag("Player");
        if (playerObj != null) player = playerObj.transform;
    }

    private bool IsInCameraFrame()
    {
        if (!onlyAttackInCameraFrame) return true;
        if (mainCam == null) mainCam = Camera.main;
        if (mainCam == null) return true;

        Vector3 vp = mainCam.WorldToViewportPoint(transform.position);
        return vp.z > 0f && vp.x >= -0.05f && vp.x <= 1.05f && vp.y >= -0.08f && vp.y <= 1.08f;
    }

    void Update()
    {
        if (Time.timeScale == 0f || isExecutingSkill) return;
        if (player == null)
        {
            GameObject playerObj = GameObject.FindWithTag("Player");
            if (playerObj != null) player = playerObj.transform;
            return;
        }

        if (!IsInCameraFrame()) return;

        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            bool lowHp = bossHealth != null && bossHealth.CurrentHealth <= Mathf.CeilToInt(bossHealth.maxHealth * 0.5f);
            timer = lowHp ? Mathf.Max(2.2f, attackInterval * 0.72f) : attackInterval;

            if (powerType == BossPowerType.JuneShadowDetention)
            {
                TriggerJuneSkill(lowHp);
            }
            else
            {
                TriggerMaddyDemonicSkill(lowHp);
            }
        }
    }

    private void TriggerJuneSkill(bool enraged)
    {
        int choice = attackCount == 0 ? 0 : PickNextChoice(4);
        attackCount++;

        if (choice == 0)
        {
            GameHUD.ShowNotification("PROF. JUNE: DETENTION BOMBS!", 1.6f);
            int bombCount = enraged ? 2 : 1;
            for (int i = 0; i < bombCount; i++)
            {
                Vector3 offset = i == 0
                    ? Vector3.zero
                    : new Vector3(Random.Range(-2.5f, 2.5f), Random.Range(-0.4f, 0.4f), 0f);
                HorrorBomb2D.Spawn(transform.position + new Vector3(0f, 0.5f, 0f), player.position + offset, bombSprite, 2.3f, projectileDamage);
            }
        }
        else if (choice == 1)
        {
            GameHUD.ShowNotification("PROF. JUNE: HALLWAY SHADOW CHARGE!", 1.6f);
            StartCoroutine(JuneShadowCharge(enraged));
        }
        else if (choice == 2)
        {
            GameHUD.ShowNotification("PROF. JUNE: BIO-CONTAMINATION POOLS!", 1.6f);
            float floorY = transform.position.y - 1.55f;
            HazardZone2D.SpawnAcidPool(new Vector3(player.position.x, floorY, 0f), 2.6f, 3.8f, projectileDamage);
            HazardZone2D.SpawnAcidPool(new Vector3(player.position.x + (Random.value > 0.5f ? 3.2f : -3.2f), floorY, 0f), 2.2f, 3.8f, projectileDamage);
        }
        else
        {
            GameHUD.ShowNotification("PROF. JUNE: NIGHTMARE BLACKOUT!", 1.6f);
            HorrorLightFlicker2D.TriggerNightmare(1.6f);
            Vector2 baseDir = ((Vector2)player.position - (Vector2)transform.position).normalized;
            float[] angles = new float[] { -20f, 0f, 20f };
            foreach (float a in angles)
            {
                Vector2 dir = Quaternion.Euler(0f, 0f, a) * baseDir;
                EnemyProjectile.Spawn(transform.position, dir, projectileSpeed * 1.15f, projectileDamage, new Color(0.88f, 0.16f, 0.35f, 1f), 0.55f);
            }
        }

        if (anim != null) anim.TriggerAttack();
        CameraFollow2D.TriggerShake(0.09f, 0.1f);
    }

    private IEnumerator JuneShadowCharge(bool enraged)
    {
        isExecutingSkill = true;
        if (rb != null) rb.linearVelocity = Vector2.zero;

        yield return new WaitForSeconds(0.35f);

        if (player != null && rb != null)
        {
            float dirX = Mathf.Sign(player.position.x - transform.position.x);
            if (dirX == 0f) dirX = -1f;
            float chargeSpeed = enraged ? 12.5f : 10f;
            float t = 0f;
            while (t < 0.55f)
            {
                t += Time.deltaTime;
                rb.linearVelocity = new Vector2(dirX * chargeSpeed, 0f);
                yield return null;
            }
            rb.linearVelocity = Vector2.zero;
        }

        isExecutingSkill = false;
    }

    private void TriggerMaddyDemonicSkill(bool enraged)
    {
        int choice = attackCount == 0 ? 0 : PickNextChoice(4);
        attackCount++;

        if (choice == 0)
        {
            GameHUD.ShowNotification("MADDY: CURSED SEATING PILLARS!", 1.6f);
            int sigils = enraged ? 3 : 2;
            for (int i = 0; i < sigils; i++)
            {
                float offsetX = i == 0 ? 0f : (i % 2 == 1 ? 2.6f : -2.6f);
                Vector3 targetFloorPos = new Vector3(player.position.x + offsetX, -3.55f, 0f);
                CursedSigil2D.Spawn(targetFloorPos, 1.35f, projectileDamage);
            }
        }
        else if (choice == 1)
        {
            GameHUD.ShowNotification("MADDY: PHANTOM TELEPORT VOLLEY!", 1.6f);
            StartCoroutine(PhantomTeleportAndVolley(enraged));
        }
        else if (choice == 2)
        {
            GameHUD.ShowNotification("MADDY: FLOOR SHOCKWAVE — JUMP!", 1.6f);
            Vector2 dir = new Vector2(Mathf.Sign(player.position.x - transform.position.x), 0f);
            if (dir.x == 0f) dir.x = -1f;
            Vector3 floorPos = new Vector3(transform.position.x + dir.x * 1.1f, -3.5f, 0f);
            HazardZone2D.SpawnGroundWave(floorPos, dir, enraged ? 10.5f : 8.5f, new Color(0.95f, 0.25f, 0.95f, 0.95f), projectileDamage, 1.6f);
        }
        else
        {
            GameHUD.ShowNotification("MADDY: DEMONIC RULEBOOK & SOUL DRAIN!", 1.6f);
            int count = enraged ? 10 : 8;
            for (int i = 0; i < count; i++)
            {
                float angle = (360f / count) * i;
                Vector2 dir = Quaternion.Euler(0f, 0f, angle) * Vector2.right;
                EnemyProjectile.Spawn(transform.position, dir, projectileSpeed * 0.85f, projectileDamage, new Color(1f, 0.72f, 0.22f, 1f), 0.52f);
            }
            if (bossHealth != null) bossHealth.HealBoss(5);
        }

        if (anim != null) anim.TriggerAttack();
        CameraFollow2D.TriggerShake(0.09f, 0.1f);
    }

    private IEnumerator PhantomTeleportAndVolley(bool enraged)
    {
        isExecutingSkill = true;
        if (anim != null) anim.TriggerTransform();
        yield return new WaitForSeconds(0.25f);

        if (player != null)
        {
            float side = transform.position.x >= player.position.x ? -1f : 1f;
            float targetX = Mathf.Clamp(player.position.x + side * 6.0f, -9.5f, 9.5f);
            transform.position = new Vector3(targetX, transform.position.y, 0f);

            for (int i = 0; i < 3; i++)
            {
                if (player == null) break;
                Vector2 dir = ((Vector2)player.position - (Vector2)transform.position).normalized;
                EnemyProjectile.Spawn(transform.position + new Vector3(0f, 0.5f, 0f), dir, projectileSpeed * (enraged ? 1.3f : 1.1f), projectileDamage, new Color(1f, 0.35f, 0.85f, 1f), 0.48f);
                yield return new WaitForSeconds(0.16f);
            }
        }
        isExecutingSkill = false;
    }

    private int PickNextChoice(int maxChoices)
    {
        int choice = Random.Range(0, maxChoices);
        if (choice == lastPowerIndex)
        {
            choice = (choice + 1) % maxChoices;
        }
        lastPowerIndex = choice;
        return choice;
    }
}
