using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;
    public Camera cam;
    public float rotationOffset = -90f;

    [Header("Ground / Side-View Options")]
    public bool lockYToGround = false;
    public bool clampYToFloorBand = false;
    public float minFloorY = -3.45f;
    public float maxFloorY = -2.25f;
    public bool sideViewFacing = false;
    public bool aimWithMovement = false;
    public Transform weaponVisual;
    public Transform firePoint;

    [Header("Jump (Space)")]
    public float jumpHeight = 2.4f;
    public float jumpDuration = 0.52f;

    [Header("Stamina, Footsteps & Dash (Shift)")]
    public float dashMultiplier = 1.65f;
    public float maxStamina = 100f;
    public float staminaDrainPerSec = 35f;
    public float staminaRegenPerSec = 24f;
    public float walkStepInterval = 0.36f;
    public float runStepInterval = 0.23f;

    private Rigidbody2D rb;
    private Collider2D playerCollider;
    private Vector2 move;
    private CharacterAnimation2D anim;
    private Animator childAnimator;
    private SpriteRenderer childSprite;
    private bool childAnimParamsChecked;
    private bool hasChildIsWalking;
    private bool hasChildIsMoving;
    private bool hasChildSpeed;
    private bool warnedMissingCamera;
    private float groundY;
    private int facingSign = 1;
    private Vector3 weaponBaseLocalPos;
    private Vector3 firePointBaseLocalPos;
    private float currentStamina = 100f;
    private bool isDashing;
    private float footstepTimer;

    private bool isJumping;
    private float jumpTimer;
    private float currentJumpOffset;
    private bool ignoringObstacles;
    private float slowMultiplier = 1f;
    private float slowTimer;

    public int FacingSign => facingSign;
    public float CurrentStamina => currentStamina;
    public bool IsJumping => isJumping;
    public float JumpOffset => currentJumpOffset;

    void Awake()
    {
        if (cam == null) cam = Camera.main;
        anim = GetComponentInChildren<CharacterAnimation2D>();
        childAnimator = GetComponentInChildren<Animator>();
        SpriteRenderer[] childRenderers = GetComponentsInChildren<SpriteRenderer>(true);
        for (int i = 0; i < childRenderers.Length; i++)
        {
            if (weaponVisual != null && childRenderers[i].transform == weaponVisual) continue;
            childSprite = childRenderers[i];
            break;
        }
        playerCollider = GetComponent<Collider2D>();
        currentStamina = maxStamina;
        if (weaponVisual != null) weaponBaseLocalPos = weaponVisual.localPosition;
        if (firePoint != null) firePointBaseLocalPos = firePoint.localPosition;
    }

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        groundY = transform.position.y;
    }

    public void ApplySlow(float multiplier, float duration)
    {
        slowMultiplier = Mathf.Min(slowMultiplier, Mathf.Clamp(multiplier, 0.35f, 1f));
        slowTimer = Mathf.Max(slowTimer, duration);
    }

    void Update()
    {
        if (Time.timeScale == 0f)
        {
            move = Vector2.zero;
            isDashing = false;
            return;
        }

        Vector2 rawMove = GameInput.Move();
        if (lockYToGround)
        {
            rawMove.y = 0f;
        }

        move = rawMove.normalized;

        if (slowTimer > 0f)
        {
            slowTimer -= Time.deltaTime;
            if (slowTimer <= 0f) slowMultiplier = 1f;
        }

        if (!isJumping && (Time.realtimeSinceStartup - DialogueManager.LastDialogueEndTime) > 0.15f && GameInput.JumpPressed())
        {
            isJumping = true;
            jumpTimer = 0f;
            if (anim != null) anim.TriggerJump();
        }

        UpdateJump();

        bool wantsDash = GameInput.DashHeld() && move.sqrMagnitude > 0.05f;
        if (wantsDash && currentStamina > 1f)
        {
            isDashing = true;
            currentStamina = Mathf.Max(0f, currentStamina - staminaDrainPerSec * Time.deltaTime);
        }
        else
        {
            isDashing = false;
            currentStamina = Mathf.Min(maxStamina, currentStamina + staminaRegenPerSec * Time.deltaTime);
        }

        if (sideViewFacing && Mathf.Abs(move.x) > 0.05f)
        {
            SetFacing(move.x > 0f ? 1 : -1);
        }

        if (anim != null)
        {
            float activeSpeed = speed * slowMultiplier * (isDashing ? dashMultiplier : 1f);
            anim.SetMoveSpeed(move.magnitude * activeSpeed);
            anim.SetRunning(isDashing);
            anim.SetJumpOffset(currentJumpOffset);
        }
        else if (childAnimator != null)
        {
            if (!childAnimParamsChecked && childAnimator.isInitialized)
            {
                childAnimParamsChecked = true;
                foreach (AnimatorControllerParameter p in childAnimator.parameters)
                {
                    if (p.name == "isWalking") hasChildIsWalking = true;
                    else if (p.name == "IsMoving") hasChildIsMoving = true;
                    else if (p.name == "Speed") hasChildSpeed = true;
                }
            }

            float activeSpeed = speed * slowMultiplier * (isDashing ? dashMultiplier : 1f);
            float moveSpeed = move.magnitude * activeSpeed;
            bool isMovingNow = move.sqrMagnitude > 0.01f;
            if (hasChildIsWalking) childAnimator.SetBool("isWalking", isMovingNow);
            if (hasChildIsMoving) childAnimator.SetBool("IsMoving", isMovingNow);
            if (hasChildSpeed) childAnimator.SetFloat("Speed", moveSpeed);

            if (childSprite != null && sideViewFacing)
            {
                childSprite.flipX = facingSign < 0;
            }
        }

        if (!isJumping && move.sqrMagnitude > 0.05f)
        {
            footstepTimer -= Time.deltaTime;
            if (footstepTimer <= 0f)
            {
                footstepTimer = isDashing ? runStepInterval : walkStepInterval;
                HorrorAudio2D.PlayFootstep(isDashing);
            }
        }
        else
        {
            footstepTimer = 0.08f;
        }
    }

    private void UpdateJump()
    {
        if (!isJumping)
        {
            currentJumpOffset = 0f;
            SetObstacleCollisionIgnored(false);
            return;
        }

        jumpTimer += Time.deltaTime;
        float p = Mathf.Clamp01(jumpTimer / Mathf.Max(0.15f, jumpDuration));
        currentJumpOffset = Mathf.Sin(p * Mathf.PI) * jumpHeight;

        // Allow jumping cleanly over chairs/desks/crates while mid-air
        SetObstacleCollisionIgnored(currentJumpOffset > 0.5f);

        if (weaponVisual != null)
        {
            Vector3 wp = weaponVisual.localPosition;
            wp.y = weaponBaseLocalPos.y + currentJumpOffset;
            weaponVisual.localPosition = wp;
        }

        if (firePoint != null)
        {
            Vector3 fp = firePoint.localPosition;
            fp.y = firePointBaseLocalPos.y + currentJumpOffset;
            firePoint.localPosition = fp;
        }

        if (p >= 1f)
        {
            isJumping = false;
            currentJumpOffset = 0f;
            SetObstacleCollisionIgnored(false);

            if (weaponVisual != null)
            {
                Vector3 wp = weaponVisual.localPosition;
                wp.y = weaponBaseLocalPos.y;
                weaponVisual.localPosition = wp;
            }
            if (firePoint != null)
            {
                Vector3 fp = firePoint.localPosition;
                fp.y = firePointBaseLocalPos.y;
                firePoint.localPosition = fp;
            }
        }
    }

    private void SetObstacleCollisionIgnored(bool ignore)
    {
        if (ignoringObstacles == ignore || playerCollider == null) return;
        ignoringObstacles = ignore;

        Obstacle2D[] obstacles = Object.FindObjectsByType<Obstacle2D>();
        for (int i = 0; i < obstacles.Length; i++)
        {
            if (obstacles[i] == null) continue;
            Collider2D obsCol = obstacles[i].GetComponent<Collider2D>();
            if (obsCol != null)
            {
                Physics2D.IgnoreCollision(playerCollider, obsCol, ignore);
            }
        }
    }

    void FixedUpdate()
    {
        if (rb == null) return;

        if (Time.timeScale == 0f)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        float activeSpeed = speed * slowMultiplier * (isDashing ? dashMultiplier : 1f);
        rb.linearVelocity = move * activeSpeed;

        if (lockYToGround)
        {
            Vector2 pos = rb.position;
            pos.y = groundY;
            rb.position = pos;
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
        }
        else if (clampYToFloorBand)
        {
            Vector2 pos = rb.position;
            pos.y = Mathf.Clamp(pos.y, minFloorY, maxFloorY);
            rb.position = pos;
        }

        if (sideViewFacing)
        {
            rb.rotation = 0f;
            return;
        }

        if (aimWithMovement)
        {
            if (move.sqrMagnitude > 0.001f)
            {
                rb.rotation = Mathf.Atan2(move.y, move.x) * Mathf.Rad2Deg + rotationOffset;
            }
            return;
        }

        if (cam == null) cam = Camera.main;
        if (cam == null)
        {
            if (!warnedMissingCamera)
            {
                Debug.LogWarning("PlayerMovement: Camera is not assigned and no MainCamera was found.", this);
                warnedMissingCamera = true;
            }
            return;
        }

        Vector2 mouseScreen = GameInput.MouseScreenPos();
        float depth = Mathf.Abs(cam.transform.position.z - transform.position.z);
        Vector2 mouseWorld = cam.ScreenToWorldPoint(new Vector3(mouseScreen.x, mouseScreen.y, depth));
        Vector2 dir = mouseWorld - rb.position;

        if (dir.sqrMagnitude > 0.0001f)
        {
            rb.rotation = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg + rotationOffset;
        }
    }

    private void SetFacing(int sign)
    {
        if (facingSign == sign) return;
        facingSign = sign;

        if (firePoint != null)
        {
            firePoint.localPosition = new Vector3(Mathf.Abs(firePointBaseLocalPos.x) * facingSign, firePointBaseLocalPos.y + currentJumpOffset, firePointBaseLocalPos.z);
            firePoint.localRotation = Quaternion.Euler(0f, 0f, facingSign > 0 ? -90f : 90f);
        }

        if (weaponVisual != null)
        {
            weaponVisual.localPosition = new Vector3(Mathf.Abs(weaponBaseLocalPos.x) * facingSign, weaponBaseLocalPos.y + currentJumpOffset, weaponBaseLocalPos.z);
            weaponVisual.localRotation = Quaternion.identity;
            SpriteRenderer gunSr = weaponVisual.GetComponent<SpriteRenderer>();
            if (gunSr != null)
            {
                gunSr.flipX = facingSign < 0;
            }
        }
    }
}
