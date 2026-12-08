using UnityEngine;

public enum WeaponPowerType
{
    Standard,
    SpreadShot,
    PiercingBeam,
    ExplosiveBlast,
    FlameStream,
    RailSniper
}

[System.Serializable]
public class WeaponDefinition
{
    public string weaponName = "Service Pistol";
    public string powerDescription = "Balanced rapid rounds";
    public WeaponPowerType powerType = WeaponPowerType.Standard;
    public Sprite weaponSprite;
    [Tooltip("Optional 3D weapon FBX/Prefab from Assets/Low Poly Guns/Models/Guns/")]
    public GameObject weaponModel3DPrefab;
    public Sprite bulletSprite;
    public Color bulletColor = new Color(0.75f, 1f, 1f, 1f);
    public int damage = 1;
    public float fireRate = 0.22f;
    public float bulletSpeed = 15f;
    public int clipSize = 12;
    public float reloadTime = 0.85f;
    public int pierceCount = 0;
    public float splashRadius = 0f;
}
