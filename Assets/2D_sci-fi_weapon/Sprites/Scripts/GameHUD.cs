using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameHUD : MonoBehaviour
{
    [Header("Player HUD")]
    public PlayerHealth playerHealth;
    public PlayerMovement playerMovement;
    public TMP_Text playerHealthText;
    public Slider playerHealthSlider;
    public TMP_Text staminaText;
    public Slider staminaSlider;
    public TMP_Text objectiveText;
    public EncounterManager encounterManager;

    [Header("Progress To Boss Bar")]
    public GameObject progressBarRoot;
    public Slider progressSlider;
    public TMP_Text progressText;

    [Header("Weapon & Bag HUD")]
    public WeaponBag weaponBag;
    public WeaponBagUI weaponBagUI;
    public Image equippedWeaponIcon;
    public TMP_Text equippedWeaponNameText;
    public TMP_Text ammoText;
    public TMP_Text medkitCountText;
    public Button bagButton;
    public Button medkitButton;

    [Header("Boss HUD")]
    public BossHealth bossHealth;
    public BossFormController bossForm;
    public GameObject bossBarRoot;
    public TMP_Text bossNameText;
    public Slider bossHealthSlider;
    public string bossDisplayName = "Prof. June";

    [Header("Notifications & Smooth Bars")]
    public TMP_Text notificationText;
    public float barLerpSpeed = 10f;

    private static GameHUD instance;
    private int maxPlayerHealth = 10;
    private float displayedPlayerHp;
    private float displayedBossHp;
    private float notificationTimer;

    void Awake()
    {
        instance = this;
        if (bagButton != null && weaponBagUI != null)
        {
            bagButton.onClick.AddListener(weaponBagUI.ToggleBag);
        }
        if (medkitButton != null && weaponBag != null)
        {
            medkitButton.onClick.AddListener(() => weaponBag.TryUseHealthKit());
        }
        if (notificationText != null)
        {
            notificationText.text = string.Empty;
        }
    }

    void OnDestroy()
    {
        if (instance == this) instance = null;
    }

    public static void ShowNotification(string message, float duration = 2.0f)
    {
        if (instance == null || instance.notificationText == null) return;
        instance.notificationText.text = message;
        instance.notificationTimer = duration;
        Color c = instance.notificationText.color;
        c.a = 1f;
        instance.notificationText.color = c;
    }

    void Start()
    {
        if (playerHealth == null)
        {
            GameObject playerObj = GameObject.FindWithTag("Player");
            if (playerObj != null)
            {
                playerHealth = playerObj.GetComponent<PlayerHealth>();
                if (playerMovement == null) playerMovement = playerObj.GetComponent<PlayerMovement>();
                if (weaponBag == null) weaponBag = playerObj.GetComponent<WeaponBag>();
            }
        }

        if (playerHealth != null)
        {
            maxPlayerHealth = Mathf.Max(1, playerHealth.maxHealth);
            displayedPlayerHp = playerHealth.health;
            if (playerHealthSlider != null)
            {
                playerHealthSlider.maxValue = maxPlayerHealth;
                playerHealthSlider.value = displayedPlayerHp;
            }
        }

        if (bossHealth != null)
        {
            displayedBossHp = bossHealth.maxHealth;
        }

        if (bossNameText != null && !string.IsNullOrEmpty(bossDisplayName))
        {
            bossNameText.text = bossDisplayName;
        }
    }

    void Update()
    {
        float dt = Time.unscaledDeltaTime;

        if (playerHealth != null)
        {
            displayedPlayerHp = Mathf.Lerp(displayedPlayerHp, playerHealth.health, 1f - Mathf.Exp(-barLerpSpeed * dt));

            if (playerHealthText != null)
            {
                playerHealthText.text = $"HP {playerHealth.health} / {maxPlayerHealth}";
            }

            if (playerHealthSlider != null)
            {
                playerHealthSlider.maxValue = maxPlayerHealth;
                playerHealthSlider.value = displayedPlayerHp;
            }
        }

        if (playerMovement != null)
        {
            int st = Mathf.RoundToInt(playerMovement.CurrentStamina);
            if (staminaText != null) staminaText.text = $"ST {st} / {Mathf.RoundToInt(playerMovement.maxStamina)}";
            if (staminaSlider != null)
            {
                staminaSlider.maxValue = playerMovement.maxStamina;
                staminaSlider.value = playerMovement.CurrentStamina;
            }
        }

        if (objectiveText != null && encounterManager != null)
        {
            objectiveText.text = encounterManager.CurrentObjectiveText;
        }

        if (weaponBag != null)
        {
            WeaponDefinition w = weaponBag.CurrentWeapon;
            if (w != null)
            {
                if (equippedWeaponNameText != null) equippedWeaponNameText.text = $"{w.weaponName}\n<size=75%>{w.powerDescription}</size>";
                if (equippedWeaponIcon != null && w.weaponSprite != null)
                {
                    equippedWeaponIcon.sprite = w.weaponSprite;
                    equippedWeaponIcon.preserveAspect = true;
                }
                if (ammoText != null)
                {
                    ammoText.text = weaponBag.IsReloading
                        ? $"RELOADING... {Mathf.RoundToInt(weaponBag.ReloadProgress * 100f)}%"
                        : $"{weaponBag.CurrentAmmo} / {w.clipSize}   [R]";
                }
            }

            if (medkitCountText != null)
            {
                medkitCountText.text = $"{weaponBag.healthKits}";
            }
        }

        bool fighting = bossForm != null ? bossForm.IsBossFighting : (bossHealth != null && bossHealth.enabled);
        bool bossActive = bossHealth != null && fighting && bossHealth.gameObject.activeInHierarchy && bossHealth.CurrentHealth > 0;

        if (bossBarRoot != null && bossBarRoot.activeSelf != bossActive)
        {
            bossBarRoot.SetActive(bossActive);
        }

        if (bossActive && bossHealthSlider != null)
        {
            displayedBossHp = Mathf.Lerp(displayedBossHp, bossHealth.CurrentHealth, 1f - Mathf.Exp(-barLerpSpeed * dt));
            bossHealthSlider.maxValue = Mathf.Max(1, bossHealth.maxHealth);
            bossHealthSlider.value = displayedBossHp;
        }

        if (progressBarRoot != null && encounterManager != null)
        {
            bool showProgress = !bossActive && (bossHealth == null || bossHealth.CurrentHealth > 0);
            if (progressBarRoot.activeSelf != showProgress)
            {
                progressBarRoot.SetActive(showProgress);
            }

            if (showProgress)
            {
                float pct = Mathf.Clamp01(encounterManager.ProgressToBoss);
                if (progressSlider != null)
                {
                    progressSlider.maxValue = 1f;
                    progressSlider.value = pct;
                }
                if (progressText != null)
                {
                    progressText.text = $"DISTANCE TO {bossDisplayName.ToUpper()}: {Mathf.RoundToInt(pct * 100f)}%";
                }
            }
        }

        if (notificationText != null && notificationTimer > 0f)
        {
            notificationTimer = Mathf.Max(0f, notificationTimer - dt);
            Color c = notificationText.color;
            c.a = Mathf.Clamp01(notificationTimer * 1.5f);
            notificationText.color = c;
            if (notificationTimer <= 0f)
            {
                notificationText.text = string.Empty;
            }
        }
    }
}
