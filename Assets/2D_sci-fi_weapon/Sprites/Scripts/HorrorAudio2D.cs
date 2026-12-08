using UnityEngine;

public class HorrorAudio2D : MonoBehaviour
{
    [Header("Optional Imported Audio Clips (Fallback to Procedural SFX if Empty)")]
    public AudioClip footstepWalkClip;
    public AudioClip footstepRunClip;
    public AudioClip pistolClip;
    public AudioClip shotgunClip;
    public AudioClip rifleClip;
    public AudioClip launcherClip;
    public AudioClip reloadClip;
    public AudioClip explosionClip;
    public AudioClip enemyHitClip;
    public AudioClip enemyAttackClip;
    public AudioClip playerHurtClip;
    public AudioClip healClip;
    public AudioClip bossTransformClip;
    public AudioClip doorClip;
    public AudioClip dialogueBlipClip;
    public AudioClip ambienceLoopClip;

    private static HorrorAudio2D instance;
    private AudioSource sfxSource;
    private AudioSource ambienceSource;

    private AudioClip procFootstepClip;
    private AudioClip procPistolClip;
    private AudioClip procHeavyShotClip;
    private AudioClip procReloadClip;
    private AudioClip procExplosionClip;
    private AudioClip procHitClip;
    private AudioClip procEnemyAttackClip;
    private AudioClip procHurtClip;
    private AudioClip procHealClip;
    private AudioClip procTransformClip;
    private AudioClip procDoorClip;
    private AudioClip procBlipClip;
    private AudioClip procAmbienceClip;

    void Awake()
    {
        instance = this;

        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.playOnAwake = false;
        sfxSource.spatialBlend = 0f;
        sfxSource.volume = 0.6f;

        ambienceSource = gameObject.AddComponent<AudioSource>();
        ambienceSource.loop = true;
        ambienceSource.spatialBlend = 0f;
        ambienceSource.volume = 0.18f;

        procFootstepClip = CreateNoiseBurst(0.055f, 140f, 65f, 0.18f);
        procPistolClip = CreateNoiseBurst(0.09f, 520f, 140f, 0.35f);
        procHeavyShotClip = CreateNoiseBurst(0.16f, 240f, 70f, 0.45f);
        procReloadClip = CreateToneChime(0.14f, 420f, 620f, 0.22f);
        procExplosionClip = CreateNoiseBurst(0.45f, 130f, 38f, 0.65f);
        procHitClip = CreateNoiseBurst(0.07f, 220f, 95f, 0.28f);
        procEnemyAttackClip = CreateNoiseBurst(0.14f, 310f, 110f, 0.32f);
        procHurtClip = CreateNoiseBurst(0.18f, 180f, 65f, 0.48f);
        procHealClip = CreateToneChime(0.32f, 523.25f, 783.99f, 0.3f);
        procTransformClip = CreateToneChime(0.65f, 190f, 82f, 0.45f);
        procDoorClip = CreateToneChime(0.45f, 130f, 95f, 0.3f);
        procBlipClip = CreateToneChime(0.04f, 640f, 680f, 0.14f);
        procAmbienceClip = CreateAmbienceLoop(2.5f);

        ambienceSource.clip = ambienceLoopClip != null ? ambienceLoopClip : procAmbienceClip;
        ambienceSource.Play();
    }

    void OnDestroy()
    {
        if (instance == this) instance = null;
    }

    public static void PlayFootstep(bool running = false)
    {
        if (instance == null || instance.sfxSource == null) return;
        AudioClip clip = running
            ? (instance.footstepRunClip != null ? instance.footstepRunClip : instance.procFootstepClip)
            : (instance.footstepWalkClip != null ? instance.footstepWalkClip : instance.procFootstepClip);
        instance.sfxSource.pitch = running ? Random.Range(1.05f, 1.18f) : Random.Range(0.88f, 1.04f);
        instance.sfxSource.PlayOneShot(clip, running ? 0.32f : 0.22f);
    }

    public static void PlayShoot(bool heavy = false)
    {
        PlayShoot(heavy ? WeaponPowerType.ExplosiveBlast : WeaponPowerType.Standard);
    }

    public static void PlayShoot(WeaponPowerType powerType)
    {
        if (instance == null || instance.sfxSource == null) return;

        AudioClip clip;
        float pitch = Random.Range(0.94f, 1.06f);
        float vol = 0.48f;

        switch (powerType)
        {
            case WeaponPowerType.SpreadShot:
                clip = instance.shotgunClip != null ? instance.shotgunClip : instance.procHeavyShotClip;
                vol = 0.54f;
                break;
            case WeaponPowerType.PiercingBeam:
            case WeaponPowerType.RailSniper:
                clip = instance.rifleClip != null ? instance.rifleClip : instance.procPistolClip;
                pitch = Random.Range(1.1f, 1.25f);
                vol = 0.5f;
                break;
            case WeaponPowerType.ExplosiveBlast:
                clip = instance.launcherClip != null ? instance.launcherClip : instance.procHeavyShotClip;
                pitch = Random.Range(0.75f, 0.88f);
                vol = 0.58f;
                break;
            default:
                clip = instance.pistolClip != null ? instance.pistolClip : instance.procPistolClip;
                break;
        }

        instance.sfxSource.pitch = pitch;
        instance.sfxSource.PlayOneShot(clip, vol);
    }

    public static void PlayReload()
    {
        if (instance == null || instance.sfxSource == null) return;
        instance.sfxSource.pitch = Random.Range(0.96f, 1.04f);
        instance.sfxSource.PlayOneShot(instance.reloadClip != null ? instance.reloadClip : instance.procReloadClip, 0.45f);
    }

    public static void PlayExplosion()
    {
        if (instance == null || instance.sfxSource == null) return;
        instance.sfxSource.pitch = Random.Range(0.9f, 1.05f);
        instance.sfxSource.PlayOneShot(instance.explosionClip != null ? instance.explosionClip : instance.procExplosionClip, 0.72f);
    }

    public static void PlayEnemyHit()
    {
        if (instance == null || instance.sfxSource == null) return;
        instance.sfxSource.pitch = Random.Range(0.92f, 1.1f);
        instance.sfxSource.PlayOneShot(instance.enemyHitClip != null ? instance.enemyHitClip : instance.procHitClip, 0.4f);
    }

    public static void PlayEnemyAttack()
    {
        if (instance == null || instance.sfxSource == null) return;
        instance.sfxSource.pitch = Random.Range(0.88f, 1.04f);
        instance.sfxSource.PlayOneShot(instance.enemyAttackClip != null ? instance.enemyAttackClip : instance.procEnemyAttackClip, 0.45f);
    }

    public static void PlayPlayerHurt()
    {
        if (instance == null || instance.sfxSource == null) return;
        instance.sfxSource.pitch = 1f;
        instance.sfxSource.PlayOneShot(instance.playerHurtClip != null ? instance.playerHurtClip : instance.procHurtClip, 0.65f);
    }

    public static void PlayHeal()
    {
        if (instance == null || instance.sfxSource == null) return;
        instance.sfxSource.pitch = 1f;
        instance.sfxSource.PlayOneShot(instance.healClip != null ? instance.healClip : instance.procHealClip, 0.55f);
    }

    public static void PlayBossTransform()
    {
        if (instance == null || instance.sfxSource == null) return;
        instance.sfxSource.pitch = 1f;
        instance.sfxSource.PlayOneShot(instance.bossTransformClip != null ? instance.bossTransformClip : instance.procTransformClip, 0.68f);
    }

    public static void PlayDoor()
    {
        if (instance == null || instance.sfxSource == null) return;
        instance.sfxSource.pitch = 1f;
        instance.sfxSource.PlayOneShot(instance.doorClip != null ? instance.doorClip : instance.procDoorClip, 0.5f);
    }

    public static void PlayDialogueBlip()
    {
        if (instance == null || instance.sfxSource == null) return;
        instance.sfxSource.pitch = Random.Range(0.95f, 1.05f);
        instance.sfxSource.PlayOneShot(instance.dialogueBlipClip != null ? instance.dialogueBlipClip : instance.procBlipClip, 0.35f);
    }

    private static AudioClip CreateNoiseBurst(float duration, float startFreq, float endFreq, float amp)
    {
        int sampleRate = 22050;
        int samples = Mathf.Max(64, Mathf.RoundToInt(duration * sampleRate));
        float[] data = new float[samples];
        System.Random rng = new System.Random(Mathf.RoundToInt(startFreq * 13f));

        float phase = 0f;
        for (int i = 0; i < samples; i++)
        {
            float t = (float)i / samples;
            float env = Mathf.Pow(1f - t, 1.9f);
            float freq = Mathf.Lerp(startFreq, endFreq, t);
            phase += freq / sampleRate;
            float tone = Mathf.Sin(phase * Mathf.PI * 2f);
            float noise = (float)(rng.NextDouble() * 2.0 - 1.0);
            data[i] = (tone * 0.55f + noise * 0.45f) * env * amp;
        }

        AudioClip clip = AudioClip.Create("SFX_Burst", samples, 1, sampleRate, false);
        clip.SetData(data, 0);
        return clip;
    }

    private static AudioClip CreateToneChime(float duration, float freqA, float freqB, float amp)
    {
        int sampleRate = 22050;
        int samples = Mathf.Max(64, Mathf.RoundToInt(duration * sampleRate));
        float[] data = new float[samples];
        float phase = 0f;

        for (int i = 0; i < samples; i++)
        {
            float t = (float)i / samples;
            float env = Mathf.Sin(t * Mathf.PI) * (1f - t * 0.4f);
            float freq = Mathf.Lerp(freqA, freqB, t);
            phase += freq / sampleRate;
            data[i] = Mathf.Sin(phase * Mathf.PI * 2f) * env * amp;
        }

        AudioClip clip = AudioClip.Create("SFX_Chime", samples, 1, sampleRate, false);
        clip.SetData(data, 0);
        return clip;
    }

    private static AudioClip CreateAmbienceLoop(float duration)
    {
        int sampleRate = 22050;
        int samples = Mathf.Max(256, Mathf.RoundToInt(duration * sampleRate));
        float[] data = new float[samples];
        System.Random rng = new System.Random(42);
        float filtered = 0f;

        for (int i = 0; i < samples; i++)
        {
            float t = (float)i / sampleRate;
            float drone = Mathf.Sin(t * 55f * Mathf.PI * 2f) * 0.08f + Mathf.Sin(t * 82.4f * Mathf.PI * 2f) * 0.05f;
            float white = (float)(rng.NextDouble() * 2.0 - 1.0);
            filtered = filtered * 0.96f + white * 0.04f;
            data[i] = (drone + filtered * 0.14f) * 0.5f;
        }

        AudioClip clip = AudioClip.Create("Ambience_Drone", samples, 1, sampleRate, false);
        clip.SetData(data, 0);
        return clip;
    }
}
