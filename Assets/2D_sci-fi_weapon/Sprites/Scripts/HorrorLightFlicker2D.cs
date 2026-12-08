using UnityEngine;
using UnityEngine.Rendering.Universal;

public class HorrorLightFlicker2D : MonoBehaviour
{
    public float minIntensity = 0.35f;
    public float maxIntensity = 1.15f;
    public float flickerSpeed = 14f;
    [Range(0f, 1f)]
    public float blackoutChance = 0.08f;

    [Header("Classroom Power Outage (On / Off Stutter)")]
    public bool classroomFlickerOnOff = false;
    public float outageInterval = 4.2f;
    public float outageDuration = 0.75f;

    private static HorrorLightFlicker2D instance;
    private Light2D light2D;
    private SpriteRenderer spriteRenderer;
    private float noiseSeed;
    private float baseAlpha = 1f;
    private Color baseLightColor = Color.white;
    private float nightmareTimer;
    private float outageCycleTimer;
    private float currentOutageTimer;

    void Awake()
    {
        instance = this;
        light2D = GetComponent<Light2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (light2D != null) baseLightColor = light2D.color;
        if (spriteRenderer != null) baseAlpha = spriteRenderer.color.a;
        noiseSeed = Random.Range(0f, 100f);
        outageCycleTimer = outageInterval * 0.5f;
    }

    void OnDestroy()
    {
        if (instance == this) instance = null;
    }

    public static void TriggerNightmare(float duration = 1.5f)
    {
        if (instance == null) return;
        instance.nightmareTimer = Mathf.Max(instance.nightmareTimer, duration);
    }

    void Update()
    {
        if (nightmareTimer > 0f)
        {
            nightmareTimer = Mathf.Max(0f, nightmareTimer - Time.deltaTime);
            float pulse = Mathf.Sin(Time.time * 28f) > 0f ? 0.3f : 0.7f;
            if (light2D != null)
            {
                light2D.color = new Color(1f, 0.32f, 0.32f, 1f);
                light2D.intensity = pulse;
            }
            return;
        }

        if (classroomFlickerOnOff)
        {
            if (currentOutageTimer > 0f)
            {
                currentOutageTimer -= Time.unscaledDeltaTime;
                // Realistic fluorescent bulb stutter on/off
                float stutter = Mathf.Sin(Time.unscaledTime * 36f);
                float intensityOut = stutter > 0.65f ? 0.85f : 0.14f;
                if (light2D != null)
                {
                    light2D.color = new Color(0.8f, 0.88f, 1f, 1f);
                    light2D.intensity = intensityOut;
                }
                return;
            }

            outageCycleTimer -= Time.unscaledDeltaTime;
            if (outageCycleTimer <= 0f)
            {
                outageCycleTimer = Random.Range(outageInterval * 0.75f, outageInterval * 1.3f);
                currentOutageTimer = Random.Range(outageDuration * 0.7f, outageDuration * 1.3f);
            }
        }

        float n = Mathf.PerlinNoise(noiseSeed, Time.unscaledTime * flickerSpeed);
        float intensity = Mathf.Lerp(minIntensity, maxIntensity, n);

        if (blackoutChance > 0f && Random.value < blackoutChance * Time.unscaledDeltaTime * 10f)
        {
            intensity = minIntensity * 0.25f;
        }

        if (light2D != null)
        {
            light2D.color = baseLightColor;
            light2D.intensity = intensity;
        }
        else if (spriteRenderer != null)
        {
            Color c = spriteRenderer.color;
            c.a = Mathf.Clamp01(baseAlpha * intensity);
            spriteRenderer.color = c;
        }
    }
}
