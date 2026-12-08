using System;
using UnityEngine;

public class WeaponBag : MonoBehaviour
{
    public WeaponDefinition[] weapons = new WeaponDefinition[0];
    public int currentWeaponIndex = 0;
    public int healthKits = 2;
    public int healAmountPerKit = 2;

    public event Action OnInventoryChanged;

    private PlayerShoot playerShoot;
    private PlayerHealth playerHealth;
    private CharacterAnimation2D anim;
    private SpriteRenderer weaponSpriteRenderer;
    private Transform weapon3DSocket;
    private GameObject activeWeapon3DInstance;

    private int[] ammoInClip;
    private bool isReloading;
    private float reloadTimer;

    public WeaponDefinition CurrentWeapon =>
        weapons != null && currentWeaponIndex >= 0 && currentWeaponIndex < weapons.Length
            ? weapons[currentWeaponIndex]
            : null;

    public int CurrentAmmo =>
        ammoInClip != null && currentWeaponIndex >= 0 && currentWeaponIndex < ammoInClip.Length
            ? ammoInClip[currentWeaponIndex]
            : 0;

    public bool IsReloading => isReloading;
    public float ReloadProgress =>
        CurrentWeapon != null && CurrentWeapon.reloadTime > 0f
            ? Mathf.Clamp01(1f - (reloadTimer / CurrentWeapon.reloadTime))
            : 1f;

    void Awake()
    {
        playerShoot = GetComponent<PlayerShoot>();
        playerHealth = GetComponent<PlayerHealth>();
        anim = GetComponentInChildren<CharacterAnimation2D>();
        if (playerShoot != null && playerShoot.weaponVisual != null)
        {
            weaponSpriteRenderer = playerShoot.weaponVisual.GetComponent<SpriteRenderer>();
            weapon3DSocket = playerShoot.weaponVisual;
        }
        InitializeAmmo();
    }

    void Start()
    {
        ApplyCurrentWeapon();
    }

    void Update()
    {
        if (Time.timeScale == 0f) return;

        int slot = GameInput.WeaponSlotPressed();
        if (slot >= 0 && weapons != null && slot < weapons.Length)
        {
            EquipWeapon(slot);
        }

        if (GameInput.UseHealthKitPressed())
        {
            TryUseHealthKit();
        }

        if (GameInput.ReloadPressed())
        {
            StartReload();
        }

        if (isReloading)
        {
            reloadTimer -= Time.deltaTime;
            if (reloadTimer <= 0f)
            {
                FinishReload();
            }
        }
    }

    public void InitializeAmmo()
    {
        if (weapons == null) return;
        if (ammoInClip == null || ammoInClip.Length != weapons.Length)
        {
            ammoInClip = new int[weapons.Length];
            for (int i = 0; i < weapons.Length; i++)
            {
                ammoInClip[i] = weapons[i] != null ? Mathf.Max(1, weapons[i].clipSize) : 10;
            }
        }
    }

    public void EquipWeapon(int index)
    {
        if (weapons == null || index < 0 || index >= weapons.Length) return;
        isReloading = false;
        currentWeaponIndex = index;
        ApplyCurrentWeapon();
        OnInventoryChanged?.Invoke();
    }

    public bool TryConsumeAmmo()
    {
        InitializeAmmo();
        if (isReloading) return false;
        if (CurrentWeapon == null) return true;

        if (ammoInClip[currentWeaponIndex] <= 0)
        {
            StartReload();
            return false;
        }

        ammoInClip[currentWeaponIndex]--;
        OnInventoryChanged?.Invoke();

        if (ammoInClip[currentWeaponIndex] <= 0)
        {
            StartReload();
        }

        return true;
    }

    public void StartReload()
    {
        InitializeAmmo();
        if (isReloading || CurrentWeapon == null) return;
        if (ammoInClip[currentWeaponIndex] >= CurrentWeapon.clipSize) return;

        isReloading = true;
        reloadTimer = Mathf.Max(0.2f, CurrentWeapon.reloadTime);
        HorrorAudio2D.PlayReload();
        if (anim != null) anim.TriggerReload();
        GameHUD.ShowNotification($"RELOADING {CurrentWeapon.weaponName.ToUpper()}...");
        OnInventoryChanged?.Invoke();
    }

    private void FinishReload()
    {
        isReloading = false;
        if (anim != null) anim.SetReloading(false);
        if (CurrentWeapon != null && ammoInClip != null && currentWeaponIndex < ammoInClip.Length)
        {
            ammoInClip[currentWeaponIndex] = Mathf.Max(1, CurrentWeapon.clipSize);
        }
        OnInventoryChanged?.Invoke();
    }

    public void AddHealthKit(int count = 1)
    {
        if (count <= 0) return;
        healthKits += count;
        HorrorAudio2D.PlayHeal();
        GameHUD.ShowNotification($"+{count} HEALTH KIT [H]");
        OnInventoryChanged?.Invoke();
    }

    public bool TryUseHealthKit()
    {
        if (healthKits <= 0 || playerHealth == null) return false;
        if (playerHealth.health >= playerHealth.maxHealth) return false;

        healthKits--;
        playerHealth.Heal(healAmountPerKit);
        OnInventoryChanged?.Invoke();
        return true;
    }

    private void ApplyCurrentWeapon()
    {
        WeaponDefinition w = CurrentWeapon;
        if (w == null) return;

        if (playerShoot != null)
        {
            playerShoot.fireRate = w.fireRate;
            if (weaponSpriteRenderer == null && playerShoot.weaponVisual != null)
            {
                weaponSpriteRenderer = playerShoot.weaponVisual.GetComponent<SpriteRenderer>();
            }
        }

        if (weaponSpriteRenderer != null && w.weaponSprite != null)
        {
            weaponSpriteRenderer.sprite = w.weaponSprite;
        }

        if (activeWeapon3DInstance != null)
        {
            Destroy(activeWeapon3DInstance);
            activeWeapon3DInstance = null;
        }

        if (w.weaponModel3DPrefab != null && weapon3DSocket != null)
        {
            activeWeapon3DInstance = Instantiate(w.weaponModel3DPrefab, weapon3DSocket, false);
            if (weaponSpriteRenderer != null) weaponSpriteRenderer.enabled = false;
        }
        else if (weaponSpriteRenderer != null)
        {
            weaponSpriteRenderer.enabled = true;
        }

        GameHUD.ShowNotification($"EQUIPPED: {w.weaponName.ToUpper()}");
    }
}
