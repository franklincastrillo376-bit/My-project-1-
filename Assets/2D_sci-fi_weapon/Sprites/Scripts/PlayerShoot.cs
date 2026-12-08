using System.Collections;
using UnityEngine;

public class PlayerShoot : MonoBehaviour
{
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float fireRate = 0.2f;

    [Header("Shooting Animation & Muzzle Flash")]
    public Transform weaponVisual;
    public float recoilDistance = 0.14f;
    public float recoilReturnSpeed = 12f;

    private float nextFireTime;
    private CharacterAnimation2D anim;
    private WeaponBag weaponBag;
    private Vector3 weaponRestPos;
    private float currentRecoil;
    private static Sprite cachedFlashSprite;

    void Awake()
    {
        anim = GetComponentInChildren<CharacterAnimation2D>();
        weaponBag = GetComponent<WeaponBag>();
        if (weaponVisual != null)
        {
            weaponRestPos = weaponVisual.localPosition;
        }
    }

    void Update()
    {
        if (weaponVisual != null && currentRecoil > 0f)
        {
            currentRecoil = Mathf.MoveTowards(currentRecoil, 0f, Time.deltaTime * recoilReturnSpeed);
            Vector3 backDir = firePoint != null ? -transform.InverseTransformDirection(firePoint.up) : Vector3.left;
            float sign = Mathf.Sign(weaponVisual.localPosition.x == 0f ? 1f : weaponVisual.localPosition.x);
            Vector3 pos = weaponVisual.localPosition;
            pos.x = sign * Mathf.Abs(weaponRestPos.x) + backDir.x * currentRecoil;
            weaponVisual.localPosition = pos;
        }

        if (Time.timeScale == 0f) return;

        if (GameInput.Fire() && Time.time >= nextFireTime)
        {
            if (bulletPrefab == null)
            {
                nextFireTime = Time.time + fireRate;
                Debug.LogWarning("PlayerShoot: bulletPrefab is not assigned.", this);
                return;
            }

            if (firePoint == null)
            {
                nextFireTime = Time.time + fireRate;
                Debug.LogWarning("PlayerShoot: firePoint is not assigned.", this);
                return;
            }

            if (weaponBag != null && !weaponBag.TryConsumeAmmo())
            {
                return;
            }

            WeaponDefinition weapon = weaponBag != null ? weaponBag.CurrentWeapon : null;
            float activeFireRate = weapon != null ? weapon.fireRate : fireRate;
            nextFireTime = Time.time + activeFireRate;

            Color flashColor = weapon != null ? weapon.bulletColor : new Color(1f, 0.95f, 0.55f, 1f);

            if (weapon != null && weapon.powerType == WeaponPowerType.SpreadShot)
            {
                float[] angles = new float[] { -12f, 0f, 12f };
                foreach (float angle in angles)
                {
                    SpawnConfiguredBullet(firePoint.rotation * Quaternion.Euler(0f, 0f, angle), weapon);
                }
            }
            else if (weapon != null && weapon.powerType == WeaponPowerType.FlameStream)
            {
                float jitterA = Random.Range(-7f, -1f);
                float jitterB = Random.Range(1f, 7f);
                SpawnConfiguredBullet(firePoint.rotation * Quaternion.Euler(0f, 0f, jitterA), weapon);
                SpawnConfiguredBullet(firePoint.rotation * Quaternion.Euler(0f, 0f, jitterB), weapon);
            }
            else
            {
                SpawnConfiguredBullet(firePoint.rotation, weapon);
            }

            SpawnMuzzleFlash(firePoint.position, firePoint.rotation, flashColor);
            Vector2 ejectDir = -firePoint.up + Vector3.up * 0.4f;
            FloatingPopup2D.SpawnShellCasing(firePoint.position - firePoint.up * 0.3f, ejectDir);
            bool isHeavy = weapon != null && (weapon.splashRadius > 0f || weapon.powerType == WeaponPowerType.RailSniper);
            if (weapon != null)
            {
                HorrorAudio2D.PlayShoot(weapon.powerType);
            }
            else
            {
                HorrorAudio2D.PlayShoot(false);
            }
            CameraFollow2D.TriggerShake(isHeavy ? 0.11f : 0.05f, 0.06f);
            currentRecoil = recoilDistance;

            if (anim != null)
            {
                anim.TriggerAttack();
            }
        }
    }

    private void SpawnConfiguredBullet(Quaternion rotation, WeaponDefinition weapon)
    {
        GameObject bulletObj = Instantiate(bulletPrefab, firePoint.position, rotation);
        Bullet bullet = bulletObj.GetComponent<Bullet>();
        if (bullet != null && weapon != null)
        {
            bullet.Configure(
                weapon.bulletSprite,
                weapon.bulletColor,
                weapon.damage,
                weapon.bulletSpeed,
                weapon.pierceCount,
                weapon.splashRadius
            );
        }
    }

    private void SpawnMuzzleFlash(Vector3 position, Quaternion rotation, Color tint)
    {
        if (cachedFlashSprite == null)
        {
            Texture2D tex = new Texture2D(16, 16, TextureFormat.RGBA32, false);
            for (int y = 0; y < 16; y++)
            {
                for (int x = 0; x < 16; x++)
                {
                    float dx = (x - 7.5f) / 7.5f;
                    float dy = (y - 7.5f) / 7.5f;
                    float dist = Mathf.Sqrt(dx * dx + dy * dy);
                    float alpha = Mathf.Clamp01(1f - dist);
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, alpha * alpha));
                }
            }
            tex.Apply();
            cachedFlashSprite = Sprite.Create(tex, new Rect(0, 0, 16, 16), new Vector2(0.5f, 0.5f), 16f);
        }

        GameObject flash = new GameObject("MuzzleFlash");
        flash.transform.position = position;
        flash.transform.rotation = rotation;
        flash.transform.localScale = new Vector3(0.55f, 0.75f, 1f);

        SpriteRenderer sr = flash.AddComponent<SpriteRenderer>();
        sr.sprite = cachedFlashSprite;
        sr.sortingOrder = 6;
        sr.color = Color.Lerp(tint, Color.white, 0.4f);

        StartCoroutine(AnimateAndDestroyFlash(flash, sr));
    }

    private IEnumerator AnimateAndDestroyFlash(GameObject flash, SpriteRenderer sr)
    {
        float duration = 0.07f;
        float elapsed = 0f;
        Vector3 startScale = flash.transform.localScale;
        while (elapsed < duration && flash != null)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            flash.transform.localScale = Vector3.Lerp(startScale, startScale * 1.4f, t);
            Color c = sr.color;
            c.a = 1f - t;
            sr.color = c;
            yield return null;
        }
        if (flash != null) Destroy(flash);
    }
}
