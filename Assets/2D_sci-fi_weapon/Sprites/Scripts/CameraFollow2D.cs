using UnityEngine;

public class CameraFollow2D : MonoBehaviour
{
    public Transform target;
    public float smoothSpeed = 8f;
    public Vector3 offset = new Vector3(0f, 0f, -10f);

    [Header("Optional Arena Bounds")]
    public bool clampToBounds = false;
    public bool clampX = true;
    public bool clampY = true;
    public Vector2 minBounds = new Vector2(-11f, -5.5f);
    public Vector2 maxBounds = new Vector2(11f, 5.5f);

    private static CameraFollow2D instance;
    private Camera cam;
    private float shakeDuration;
    private float shakeIntensity;

    void OnEnable()
    {
        instance = this;
        cam = GetComponent<Camera>();
    }

    void OnDisable()
    {
        if (instance == this) instance = null;
    }

    void Start()
    {
        if (cam == null) cam = GetComponent<Camera>();
        if (target == null)
        {
            GameObject playerObj = GameObject.FindWithTag("Player");
            if (playerObj != null) target = playerObj.transform;
        }
    }

    public static void TriggerShake(float intensity, float duration)
    {
        if (instance == null) return;
        instance.shakeIntensity = Mathf.Max(instance.shakeIntensity, intensity);
        instance.shakeDuration = Mathf.Max(instance.shakeDuration, duration);
    }

    void LateUpdate()
    {
        if (target == null)
        {
            GameObject playerObj = GameObject.FindWithTag("Player");
            if (playerObj != null) target = playerObj.transform;
        }

        Vector3 basePos = transform.position;
        if (target != null)
        {
            Vector3 desired = target.position + offset;
            basePos = Vector3.Lerp(transform.position, desired, 1f - Mathf.Exp(-smoothSpeed * Time.unscaledDeltaTime));
        }

        if (clampToBounds && cam != null && cam.orthographic)
        {
            float halfHeight = cam.orthographicSize;
            float halfWidth = halfHeight * cam.aspect;

            if (clampX)
            {
                float minX = minBounds.x + halfWidth;
                float maxX = maxBounds.x - halfWidth;
                basePos.x = minX <= maxX ? Mathf.Clamp(basePos.x, minX, maxX) : (minBounds.x + maxBounds.x) * 0.5f;
            }

            if (clampY)
            {
                float minY = minBounds.y + halfHeight;
                float maxY = maxBounds.y - halfHeight;
                basePos.y = minY <= maxY ? Mathf.Clamp(basePos.y, minY, maxY) : (minBounds.y + maxBounds.y) * 0.5f;
            }
        }

        if (shakeDuration > 0f && Time.timeScale > 0f)
        {
            shakeDuration = Mathf.Max(0f, shakeDuration - Time.deltaTime);
            Vector2 jitter = Random.insideUnitCircle * shakeIntensity;
            transform.position = basePos + new Vector3(jitter.x, jitter.y, 0f);
            if (shakeDuration <= 0f) shakeIntensity = 0f;
        }
        else
        {
            transform.position = basePos;
        }
    }
}
