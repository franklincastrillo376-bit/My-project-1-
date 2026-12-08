using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class WeaponBagUI : MonoBehaviour
{
    public WeaponBag weaponBag;
    public GameObject bagPanel;
    public GameObject dialoguePanel;
    public Button[] slotButtons = new Button[0];
    public Image[] slotIcons = new Image[0];
    public TMP_Text[] slotTitles = new TMP_Text[0];
    public TMP_Text[] slotDescriptions = new TMP_Text[0];
    public Image[] slotHighlights = new Image[0];

    private bool isOpen;

    void Awake()
    {
        if (bagPanel != null) bagPanel.SetActive(false);

        for (int i = 0; i < slotButtons.Length; i++)
        {
            if (slotButtons[i] == null) continue;
            int index = i;
            slotButtons[i].onClick.AddListener(() => SelectWeapon(index));
        }
    }

    void OnEnable()
    {
        if (weaponBag != null)
        {
            weaponBag.OnInventoryChanged += RefreshUI;
        }
    }

    void OnDisable()
    {
        if (weaponBag != null)
        {
            weaponBag.OnInventoryChanged -= RefreshUI;
        }
    }

    void Start()
    {
        RefreshUI();
    }

    void Update()
    {
        if (dialoguePanel != null && dialoguePanel.activeSelf) return;

        if (GameInput.ToggleBagPressed())
        {
            ToggleBag();
        }
    }

    public void ToggleBag()
    {
        if (dialoguePanel != null && dialoguePanel.activeSelf) return;

        isOpen = !isOpen;
        if (bagPanel != null) bagPanel.SetActive(isOpen);
        Time.timeScale = isOpen ? 0f : 1f;

        if (isOpen)
        {
            RefreshUI();
        }
    }

    public void SelectWeapon(int index)
    {
        if (weaponBag != null)
        {
            weaponBag.EquipWeapon(index);
        }

        if (isOpen)
        {
            isOpen = false;
            if (bagPanel != null) bagPanel.SetActive(false);
            Time.timeScale = 1f;
        }
    }

    public void RefreshUI()
    {
        if (weaponBag == null || weaponBag.weapons == null) return;

        for (int i = 0; i < slotButtons.Length; i++)
        {
            bool hasWeapon = i < weaponBag.weapons.Length && weaponBag.weapons[i] != null;
            if (slotButtons[i] != null) slotButtons[i].gameObject.SetActive(hasWeapon);
            if (!hasWeapon) continue;

            WeaponDefinition w = weaponBag.weapons[i];
            if (i < slotIcons.Length && slotIcons[i] != null && w.weaponSprite != null)
            {
                slotIcons[i].sprite = w.weaponSprite;
                slotIcons[i].preserveAspect = true;
            }
            if (i < slotTitles.Length && slotTitles[i] != null)
            {
                slotTitles[i].text = $"[{i + 1}] {w.weaponName}";
            }
            if (i < slotDescriptions.Length && slotDescriptions[i] != null)
            {
                slotDescriptions[i].text = w.powerDescription;
            }
            if (i < slotHighlights.Length && slotHighlights[i] != null)
            {
                bool equipped = i == weaponBag.currentWeaponIndex;
                slotHighlights[i].color = equipped
                    ? new Color(0.7f, 0.18f, 0.18f, 0.9f)
                    : new Color(0.12f, 0.12f, 0.16f, 0.92f);
            }
        }
    }
}
