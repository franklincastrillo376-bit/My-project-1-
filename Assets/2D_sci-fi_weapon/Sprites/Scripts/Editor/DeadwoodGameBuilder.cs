using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem.UI;
#endif

public static class DeadwoodGameBuilder
{
    private const string LobbyScenePath = "Assets/Chapter_Lobby.unity";
    private const string ClassroomScenePath = "Assets/Chapter3_Classroom.unity";

    private const string TsareenaSpritePath = "Assets/Sprites/Characters/tsareena.png";
    private const string TsareenaPortraitPath = "Assets/Sprites/Characters/tsareena_portrait.png";
    private const string JunePortraitPath = "Assets/Sprites/Characters/june_portrait.png";
    private const string MaddyPortraitPath = "Assets/Sprites/Characters/maddy_portrait.png";
    private const string MaddyGhoulPortraitPath = "Assets/Sprites/Characters/maddy_ghoul_portrait.png";

    private const string JuneSpritePath = "Assets/Sprites/Characters/prof_june.png";
    private const string MaddySpritePath = "Assets/Sprites/Characters/maddy.png";
    private const string MaddyGhoulSpritePath = "Assets/Sprites/Characters/maddy_ghoul.png";
    private const string ZombieTeacherPath = "Assets/Sprites/Characters/zombie_teacher.png";
    private const string ZombieGirlPath = "Assets/Sprites/Characters/zombie_girl.png";
    private const string ZombieBoyPath = "Assets/Sprites/Characters/zombie_boy.png";
    private const string LobbyBgPath = "Assets/Sprites/lobby_bg.jpg";
    private const string ClassroomBgPath = "Assets/Sprites/classroom_bg.jpg";

    private const string SchoolChairPath = "Assets/Sprites/school_chair.png";
    private const string SchoolDeskPath = "Assets/Sprites/school_desk.png";
    private const string SchoolLockerPath = "Assets/Sprites/school_locker.png";

    private const string PistolSpritePath = "Assets/2D_sci-fi_weapon/Sprites/blue/gun_blue.png";
    private const string PistolBulletPath = "Assets/2D_sci-fi_weapon/Sprites/blue/laser_blue.png";
    private const string BlasterSpritePath = "Assets/2D_sci-fi_weapon/Sprites/orange/blaster_orange.png";
    private const string BlasterBulletPath = "Assets/2D_sci-fi_weapon/Sprites/orange/ammo_orange.png";
    private const string RifleSpritePath = "Assets/2D_sci-fi_weapon/Sprites/purple/machine_gun_purple.png";
    private const string RifleBulletPath = "Assets/2D_sci-fi_weapon/Sprites/purple/laser_purple.png";
    private const string LauncherSpritePath = "Assets/2D_sci-fi_weapon/Sprites/red/rocket _launcher_red.png";
    private const string LauncherBulletPath = "Assets/2D_sci-fi_weapon/Sprites/red/missile_red.png";
    private const string FlameSpritePath = "Assets/2D_sci-fi_weapon/Sprites/green/flamethrower_green.png";
    private const string FlameBulletPath = "Assets/2D_sci-fi_weapon/Sprites/green/laser_green.png";
    private const string SniperSpritePath = "Assets/2D_sci-fi_weapon/Sprites/blue/blaster_blue.png";
    private const string SniperBulletPath = "Assets/2D_sci-fi_weapon/Sprites/purple/ammo_purple.png";

    private const string MedkitSpritePath = "Assets/Sprites/HealthPotion.png";
    private const string BombSpritePath = "Assets/2D_sci-fi_weapon/Sprites/red/grenade_red.png";

    private const string BulletPrefabPath = "Assets/Prefabs/Bullet.prefab";
    private const string ZombieTeacherPrefabPath = "Assets/Prefabs/ZombieTeacher.prefab";
    private const string ZombieGirlPrefabPath = "Assets/Prefabs/ZombieGirl.prefab";
    private const string ZombieBoyPrefabPath = "Assets/Prefabs/ZombieBoy.prefab";

    [MenuItem("Game/Build Deadwood Institute (Chapters 2 & 3)")]
    public static void BuildAll()
    {
        if (EditorApplication.isPlaying || EditorApplication.isPlayingOrWillChangePlaymode)
        {
            EditorUtility.DisplayDialog(
                "Exit Play Mode First",
                "Please stop Play Mode before running 'Game > Build Deadwood Institute (Chapters 2 & 3)'.",
                "OK"
            );
            return;
        }

        EnsureTags();
        ImportSprites();
        DialogueAssetCreator.CreateDialogueAssets();

        DialogueData ch2Pre = AssetDatabase.LoadAssetAtPath<DialogueData>("Assets/Dialogue/Ch2_June_Pre.asset");
        DialogueData ch2Post = AssetDatabase.LoadAssetAtPath<DialogueData>("Assets/Dialogue/Ch2_June_Post.asset");
        DialogueData ch3Pre = AssetDatabase.LoadAssetAtPath<DialogueData>("Assets/Dialogue/Ch3_Maddy_Pre.asset");
        DialogueData ch3Post = AssetDatabase.LoadAssetAtPath<DialogueData>("Assets/Dialogue/Ch3_Maddy_Post.asset");

        Sprite tsareenaSprite = AssetDatabase.LoadAssetAtPath<Sprite>(TsareenaSpritePath);
        Sprite tsareenaPortrait = AssetDatabase.LoadAssetAtPath<Sprite>(TsareenaPortraitPath);
        Sprite junePortrait = AssetDatabase.LoadAssetAtPath<Sprite>(JunePortraitPath);
        Sprite maddyPortrait = AssetDatabase.LoadAssetAtPath<Sprite>(MaddyPortraitPath);
        Sprite maddyGhoulPortrait = AssetDatabase.LoadAssetAtPath<Sprite>(MaddyGhoulPortraitPath);

        Sprite juneSprite = AssetDatabase.LoadAssetAtPath<Sprite>(JuneSpritePath);
        Sprite maddySprite = AssetDatabase.LoadAssetAtPath<Sprite>(MaddySpritePath);
        Sprite maddyGhoulSprite = AssetDatabase.LoadAssetAtPath<Sprite>(MaddyGhoulSpritePath);
        Sprite zTeacherSprite = AssetDatabase.LoadAssetAtPath<Sprite>(ZombieTeacherPath);
        Sprite zGirlSprite = AssetDatabase.LoadAssetAtPath<Sprite>(ZombieGirlPath);
        Sprite zBoySprite = AssetDatabase.LoadAssetAtPath<Sprite>(ZombieBoyPath);
        Sprite lobbyBgSprite = AssetDatabase.LoadAssetAtPath<Sprite>(LobbyBgPath);
        Sprite classroomBgSprite = AssetDatabase.LoadAssetAtPath<Sprite>(ClassroomBgPath);
        Sprite medkitSprite = AssetDatabase.LoadAssetAtPath<Sprite>(MedkitSpritePath);
        if (medkitSprite == null)
        {
            Debug.LogError($"Medkit sprite not found at '{MedkitSpritePath}'. Asset type there: {AssetDatabase.GetMainAssetTypeAtPath(MedkitSpritePath)}");
        }
        Sprite bombSprite = AssetDatabase.LoadAssetAtPath<Sprite>(BombSpritePath);

        Sprite chairSprite = AssetDatabase.LoadAssetAtPath<Sprite>(SchoolChairPath);
        Sprite deskSprite = AssetDatabase.LoadAssetAtPath<Sprite>(SchoolDeskPath);
        Sprite lockerSprite = AssetDatabase.LoadAssetAtPath<Sprite>(SchoolLockerPath);

        WeaponDefinition[] weaponLoadout = CreateWeaponLoadout();
        GameObject bulletPrefab = CreateOrUpdateBulletPrefab(weaponLoadout[0].bulletSprite);

        GameObject zTeacherPrefab = CreateOrUpdateMinionPrefab(
            "ZombieTeacher",
            ZombieTeacherPrefabPath,
            zTeacherSprite,
            MinionPower.AcidSpitter,
            hp: 3,
            spd: 1.85f,
            dmg: 1,
            kbResist: 1f,
            visualScale: 0.381f,
            visualOffsetY: -0.06f,
            colliderHeight: 3.1f
        );

        GameObject zGirlPrefab = CreateOrUpdateMinionPrefab(
            "ZombieGirl",
            ZombieGirlPrefabPath,
            zGirlSprite,
            MinionPower.DashSprinter,
            hp: 3,
            spd: 2.3f,
            dmg: 1,
            kbResist: 0.9f,
            visualScale: 0.436f,
            visualOffsetY: -0.02f,
            colliderHeight: 2.8f
        );

        GameObject zBoyPrefab = CreateOrUpdateMinionPrefab(
            "ZombieBoy",
            ZombieBoyPrefabPath,
            zBoySprite,
            MinionPower.ArmoredTank,
            hp: 6,
            spd: 1.55f,
            dmg: 1,
            kbResist: 2.6f,
            visualScale: 0.369f,
            visualOffsetY: -0.02f,
            colliderHeight: 2.9f
        );

        GameObject[] minionVariants = new GameObject[] { zTeacherPrefab, zGirlPrefab, zBoyPrefab };

        // Chapter 2: Long 4-zone Looping School Hallway -> Prof. June
        BuildChapterScene(
            scenePath: LobbyScenePath,
            isChapter3: false,
            sideViewGroundMode: true,
            loopBackground: true,
            spawnObstacles: true,
            bgSprite: lobbyBgSprite,
            bgRotationZ: 0f,
            bgScale: 2.2f,
            arenaHalfSize: new Vector2(12.5f, 5.5f),
            playerStartX: -8f,
            preTriggerX: 84f,
            bossSpawnX: 90f,
            tsareenaSprite: tsareenaSprite,
            tsareenaPortrait: tsareenaPortrait != null ? tsareenaPortrait : tsareenaSprite,
            junePortrait: junePortrait != null ? junePortrait : juneSprite,
            maddyPortrait: maddyPortrait != null ? maddyPortrait : maddySprite,
            maddyGhoulPortrait: maddyGhoulPortrait != null ? maddyGhoulPortrait : maddyGhoulSprite,
            weaponLoadout: weaponLoadout,
            bulletPrefab: bulletPrefab,
            minionVariants: minionVariants,
            medkitSprite: medkitSprite,
            schoolProps: new Sprite[] { chairSprite, deskSprite, lockerSprite },
            bombSprite: bombSprite,
            bossName: "Prof. June",
            bossInitialSprite: juneSprite,
            bossGhoulSprite: juneSprite,
            bossScale: 0.43f,
            bossSpeed: 1.5f,
            bossStopDistance: 3f,
            bossSpawnEvery: 6f,
            bossPower: BossPowerType.JuneShadowDetention,
            preDialogue: ch2Pre,
            postDialogue: ch2Post,
            nextSceneName: "Chapter3_Classroom"
        );

        // Chapter 3: Dark Classroom (Ground-only, No Obstacles, Flickering Lights) -> Maddy -> Maddy Ghoul
        BuildChapterScene(
            scenePath: ClassroomScenePath,
            isChapter3: true,
            sideViewGroundMode: true,
            loopBackground: false,
            spawnObstacles: false,
            bgSprite: classroomBgSprite,
            bgRotationZ: 0f,
            bgScale: 2.4f,
            arenaHalfSize: new Vector2(12.0f, 6.2f),
            playerStartX: -10.5f,
            preTriggerX: 7.2f,
            bossSpawnX: 10.2f,
            tsareenaSprite: tsareenaSprite,
            tsareenaPortrait: tsareenaPortrait != null ? tsareenaPortrait : tsareenaSprite,
            junePortrait: junePortrait != null ? junePortrait : juneSprite,
            maddyPortrait: maddyPortrait != null ? maddyPortrait : maddySprite,
            maddyGhoulPortrait: maddyGhoulPortrait != null ? maddyGhoulPortrait : maddyGhoulSprite,
            weaponLoadout: weaponLoadout,
            bulletPrefab: bulletPrefab,
            minionVariants: minionVariants,
            medkitSprite: medkitSprite,
            schoolProps: new Sprite[] { chairSprite, deskSprite, lockerSprite },
            bombSprite: bombSprite,
            bossName: "Maddy",
            bossInitialSprite: maddySprite,
            bossGhoulSprite: maddyGhoulSprite,
            bossScale: 0.34f,
            bossSpeed: 1f,
            bossStopDistance: 6f,
            bossSpawnEvery: 4f,
            bossPower: BossPowerType.MaddyGhoulBarrage,
            preDialogue: ch3Pre,
            postDialogue: ch3Post,
            nextSceneName: string.Empty
        );

        EnsureBuildSettings();
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        EditorSceneManager.OpenScene(LobbyScenePath, OpenSceneMode.Single);

        EditorUtility.DisplayDialog(
            "Deadwood Institute Complete!",
            "Chapters 2 & 3 are rebuilt!\n\nNew Features:\n• Tsareena HP = 10 (1 dmg/hit + 1.2s i-frames)\n• Spacebar Jump over School Chairs, Desks & Lockers\n• Enemies only attack when visible on screen\n• Long 10-minion corridor + Boss Progress Bar\n• Character Portraits in Dialogue\n• Demonic Boss Auras + Big Ticking Bombs & Explosions\n• Classroom Lights turning On & Off\n\nPress Play in Chapter_Lobby!",
            "Play Now"
        );
    }

    private static WeaponDefinition[] CreateWeaponLoadout()
    {
        return new WeaponDefinition[]
        {
            new WeaponDefinition
            {
                weaponName = "Service Pistol",
                powerDescription = "Balanced Rapid Bolt",
                powerType = WeaponPowerType.Standard,
                weaponSprite = AssetDatabase.LoadAssetAtPath<Sprite>(PistolSpritePath),
                bulletSprite = AssetDatabase.LoadAssetAtPath<Sprite>(PistolBulletPath),
                bulletColor = new Color(0.55f, 0.95f, 1f, 1f),
                damage = 1,
                fireRate = 0.20f,
                bulletSpeed = 15f,
                clipSize = 12,
                reloadTime = 0.75f,
                pierceCount = 0,
                splashRadius = 0f
            },
            new WeaponDefinition
            {
                weaponName = "Scatter Blaster",
                powerDescription = "3-Way Spread Power",
                powerType = WeaponPowerType.SpreadShot,
                weaponSprite = AssetDatabase.LoadAssetAtPath<Sprite>(BlasterSpritePath),
                bulletSprite = AssetDatabase.LoadAssetAtPath<Sprite>(BlasterBulletPath),
                bulletColor = new Color(1f, 0.65f, 0.25f, 1f),
                damage = 1,
                fireRate = 0.38f,
                bulletSpeed = 13.5f,
                clipSize = 8,
                reloadTime = 0.9f,
                pierceCount = 0,
                splashRadius = 0f
            },
            new WeaponDefinition
            {
                weaponName = "Shock Rifle",
                powerDescription = "Piercing Line Beam",
                powerType = WeaponPowerType.PiercingBeam,
                weaponSprite = AssetDatabase.LoadAssetAtPath<Sprite>(RifleSpritePath),
                bulletSprite = AssetDatabase.LoadAssetAtPath<Sprite>(RifleBulletPath),
                bulletColor = new Color(0.85f, 0.45f, 1f, 1f),
                damage = 2,
                fireRate = 0.32f,
                bulletSpeed = 20f,
                clipSize = 10,
                reloadTime = 0.95f,
                pierceCount = 3,
                splashRadius = 0f
            },
            new WeaponDefinition
            {
                weaponName = "Blast Launcher",
                powerDescription = "Explosive AoE Shockwave",
                powerType = WeaponPowerType.ExplosiveBlast,
                weaponSprite = AssetDatabase.LoadAssetAtPath<Sprite>(LauncherSpritePath),
                bulletSprite = AssetDatabase.LoadAssetAtPath<Sprite>(LauncherBulletPath),
                bulletColor = new Color(1f, 0.32f, 0.32f, 1f),
                damage = 4,
                fireRate = 0.65f,
                bulletSpeed = 11f,
                clipSize = 4,
                reloadTime = 1.15f,
                pierceCount = 0,
                splashRadius = 2.4f
            },
            new WeaponDefinition
            {
                weaponName = "Plasma Burner",
                powerDescription = "Twin Rapid Fire Stream",
                powerType = WeaponPowerType.FlameStream,
                weaponSprite = AssetDatabase.LoadAssetAtPath<Sprite>(FlameSpritePath),
                bulletSprite = AssetDatabase.LoadAssetAtPath<Sprite>(FlameBulletPath),
                bulletColor = new Color(0.45f, 1f, 0.4f, 1f),
                damage = 1,
                fireRate = 0.09f,
                bulletSpeed = 13f,
                clipSize = 24,
                reloadTime = 1.0f,
                pierceCount = 0,
                splashRadius = 0f
            },
            new WeaponDefinition
            {
                weaponName = "Rail Sniper",
                powerDescription = "Heavy Piercing Railgun (5 DMG)",
                powerType = WeaponPowerType.RailSniper,
                weaponSprite = AssetDatabase.LoadAssetAtPath<Sprite>(SniperSpritePath),
                bulletSprite = AssetDatabase.LoadAssetAtPath<Sprite>(SniperBulletPath),
                bulletColor = new Color(0.65f, 0.85f, 1f, 1f),
                damage = 5,
                fireRate = 0.55f,
                bulletSpeed = 25f,
                clipSize = 5,
                reloadTime = 1.1f,
                pierceCount = 5,
                splashRadius = 0f
            }
        };
    }

    private static void EnsureTags()
    {
        Object[] tagAssets = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset");
        if (tagAssets == null || tagAssets.Length == 0) return;

        SerializedObject tagManager = new SerializedObject(tagAssets[0]);
        SerializedProperty tagsProp = tagManager.FindProperty("tags");
        if (tagsProp == null) return;

        bool hasBullet = false;
        for (int i = 0; i < tagsProp.arraySize; i++)
        {
            if (tagsProp.GetArrayElementAtIndex(i).stringValue == "Bullet")
            {
                hasBullet = true;
                break;
            }
        }

        if (!hasBullet)
        {
            int idx = tagsProp.arraySize;
            tagsProp.InsertArrayElementAtIndex(idx);
            tagsProp.GetArrayElementAtIndex(idx).stringValue = "Bullet";
            tagManager.ApplyModifiedProperties();
        }
    }

    private static void ImportSprites()
    {
        AssetDatabase.Refresh();
        string[] paths = new string[]
        {
            TsareenaSpritePath,
            TsareenaPortraitPath,
            JunePortraitPath,
            MaddyPortraitPath,
            MaddyGhoulPortraitPath,
            JuneSpritePath,
            MaddySpritePath,
            MaddyGhoulSpritePath,
            ZombieTeacherPath,
            ZombieGirlPath,
            ZombieBoyPath,
            LobbyBgPath,
            ClassroomBgPath,
            SchoolChairPath,
            SchoolDeskPath,
            SchoolLockerPath,
            PistolSpritePath,
            PistolBulletPath,
            BlasterSpritePath,
            BlasterBulletPath,
            RifleSpritePath,
            RifleBulletPath,
            LauncherSpritePath,
            LauncherBulletPath,
            FlameSpritePath,
            FlameBulletPath,
            SniperSpritePath,
            SniperBulletPath,
            MedkitSpritePath,
            BombSpritePath
        };

        foreach (string path in paths)
        {
            TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null) continue;

            bool changed = false;
            if (importer.textureType != TextureImporterType.Sprite)
            {
                importer.textureType = TextureImporterType.Sprite;
                changed = true;
            }
            if (importer.spriteImportMode != SpriteImportMode.Single)
            {
                importer.spriteImportMode = SpriteImportMode.Single;
                changed = true;
            }

            if (changed)
            {
                importer.SaveAndReimport();
            }
        }
    }

    private static GameObject CreateOrUpdateBulletPrefab(Sprite bulletSprite)
    {
        EnsureFolder("Assets", "Prefabs");

        GameObject go = new GameObject("Bullet");
        go.tag = "Bullet";

        Rigidbody2D rb = go.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0f;

        CircleCollider2D col = go.AddComponent<CircleCollider2D>();
        col.isTrigger = true;
        col.radius = 0.25f;

        Bullet bullet = go.AddComponent<Bullet>();
        bullet.speed = 14f;
        bullet.damage = 1;

        GameObject visual = new GameObject("Visual");
        visual.transform.SetParent(go.transform, false);
        visual.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
        visual.transform.localScale = new Vector3(0.24f, 0.24f, 1f);

        SpriteRenderer sr = visual.AddComponent<SpriteRenderer>();
        sr.sprite = bulletSprite != null ? bulletSprite : CreateFallbackSprite();
        sr.color = new Color(0.75f, 1f, 1f, 1f);
        sr.sortingOrder = 5;

        TrailRenderer trail = go.AddComponent<TrailRenderer>();
        trail.time = 0.14f;
        trail.startWidth = 0.18f;
        trail.endWidth = 0f;
        trail.sortingOrder = 4;
        Material trailMat = AssetDatabase.GetBuiltinExtraResource<Material>("Sprites-Default.mat");
        if (trailMat == null) trailMat = AssetDatabase.GetBuiltinExtraResource<Material>("Default-Line.mat");
        if (trailMat != null) trail.sharedMaterial = trailMat;
        trail.startColor = new Color(0.45f, 0.95f, 1f, 0.9f);
        trail.endColor = new Color(0.45f, 0.95f, 1f, 0f);

        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(go, BulletPrefabPath);
        Object.DestroyImmediate(go);
        return prefab;
    }

    private static GameObject CreateOrUpdateMinionPrefab(
        string name,
        string prefabPath,
        Sprite sprite,
        MinionPower power,
        int hp,
        float spd,
        int dmg,
        float kbResist,
        float visualScale,
        float visualOffsetY,
        float colliderHeight)
    {
        EnsureFolder("Assets", "Prefabs");

        GameObject root = new GameObject(name);

        Rigidbody2D rb = root.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;

        CapsuleCollider2D col = root.AddComponent<CapsuleCollider2D>();
        col.isTrigger = false;
        col.size = new Vector2(0.85f, colliderHeight);

        MinionAI ai = root.AddComponent<MinionAI>();
        ai.power = power;
        ai.speed = spd;
        ai.damage = dmg;
        ai.damageInterval = 1.5f;
        ai.knockbackResistance = kbResist;
        ai.onlyActInCameraFrame = true;
        ai.rotationOffset = -90f;

        MinionHealth health = root.AddComponent<MinionHealth>();
        health.health = hp;

        GameObject visual = new GameObject("Visual");
        visual.transform.SetParent(root.transform, false);
        visual.transform.localPosition = new Vector3(0f, visualOffsetY, 0f);
        visual.transform.localScale = new Vector3(visualScale, visualScale, 1f);

        SpriteRenderer sr = visual.AddComponent<SpriteRenderer>();
        sr.sprite = sprite != null ? sprite : CreateFallbackSprite();
        sr.sortingOrder = 2;

        CharacterAnimation2D anim = visual.AddComponent<CharacterAnimation2D>();
        anim.keepUpright = true;
        anim.flipXWithVelocity = true;
        anim.walkCycleSpeed = 7.5f;
        anim.walkBobHeight = 0.045f;
        anim.walkTiltAngle = 2.4f;

        GroundShadow2D shadow = root.AddComponent<GroundShadow2D>();
        shadow.shadowSize = new Vector2(1.05f, 0.3f);
        shadow.groundOffsetY = -colliderHeight * 0.52f;

        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
        Object.DestroyImmediate(root);
        return prefab;
    }

    private static void BuildChapterScene(
        string scenePath,
        bool isChapter3,
        bool sideViewGroundMode,
        bool loopBackground,
        bool spawnObstacles,
        Sprite bgSprite,
        float bgRotationZ,
        float bgScale,
        Vector2 arenaHalfSize,
        float playerStartX,
        float preTriggerX,
        float bossSpawnX,
        Sprite tsareenaSprite,
        Sprite tsareenaPortrait,
        Sprite junePortrait,
        Sprite maddyPortrait,
        Sprite maddyGhoulPortrait,
        WeaponDefinition[] weaponLoadout,
        GameObject bulletPrefab,
        GameObject[] minionVariants,
        Sprite medkitSprite,
        Sprite[] schoolProps,
        Sprite bombSprite,
        string bossName,
        Sprite bossInitialSprite,
        Sprite bossGhoulSprite,
        float bossScale,
        float bossSpeed,
        float bossStopDistance,
        float bossSpawnEvery,
        BossPowerType bossPower,
        DialogueData preDialogue,
        DialogueData postDialogue,
        string nextSceneName)
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        // Camera
        GameObject camObj = new GameObject("Main Camera");
        camObj.tag = "MainCamera";
        camObj.transform.position = new Vector3(playerStartX + 4f, 0f, -10f);
        Camera cam = camObj.AddComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = 5.5f;
        cam.backgroundColor = new Color(0.04f, 0.05f, 0.08f, 1f);
        camObj.AddComponent<AudioListener>();
        CameraFollow2D camFollow = camObj.AddComponent<CameraFollow2D>();
        camFollow.smoothSpeed = 8f;
        camFollow.clampToBounds = true;
        camFollow.clampX = !loopBackground;
        camFollow.clampY = true;
        camFollow.minBounds = -arenaHalfSize;
        camFollow.maxBounds = arenaHalfSize;

        // Global Horror Light (Classroom turns On and Off!)
        GameObject lightObj = new GameObject("HorrorGlobalLight");
        Light2D globalLight = lightObj.AddComponent<Light2D>();
        globalLight.lightType = Light2D.LightType.Global;
        globalLight.intensity = isChapter3 ? 1.2f : 0.95f;
        HorrorLightFlicker2D flicker = lightObj.AddComponent<HorrorLightFlicker2D>();
        flicker.minIntensity = isChapter3 ? 0.9f : 0.75f;
        flicker.maxIntensity = isChapter3 ? 1.45f : 1.05f;
        flicker.flickerSpeed = 12f;
        flicker.blackoutChance = 0.04f;
        flicker.classroomFlickerOnOff = isChapter3;
        flicker.outageInterval = 3.2f;
        flicker.outageDuration = 0.9f;

        if (isChapter3)
        {
            // Overhead classroom fluorescent ceiling flicker light
            GameObject ceilLightObj = new GameObject("ClassroomCeilingLight");
            ceilLightObj.transform.position = new Vector3(-1.2f, 4.2f, 0f);
            Light2D ceilLight = ceilLightObj.AddComponent<Light2D>();
            ceilLight.lightType = Light2D.LightType.Point;
            ceilLight.pointLightOuterRadius = 12f;
            ceilLight.pointLightInnerRadius = 3f;
            ceilLight.intensity = 1.4f;
            ceilLight.color = new Color(0.85f, 0.94f, 1f, 1f);
            HorrorLightFlicker2D ceilFlicker = ceilLightObj.AddComponent<HorrorLightFlicker2D>();
            ceilFlicker.minIntensity = 0.9f;
            ceilFlicker.maxIntensity = 1.55f;
            ceilFlicker.classroomFlickerOnOff = true;
            ceilFlicker.outageInterval = 2.4f;
            ceilFlicker.outageDuration = 0.7f;
        }

        // Background
        GameObject bgObj = new GameObject("Background");
        bgObj.transform.rotation = Quaternion.Euler(0f, 0f, bgRotationZ);
        bgObj.transform.localScale = new Vector3(bgScale, bgScale, 1f);
        SpriteRenderer bgSr = bgObj.AddComponent<SpriteRenderer>();
        bgSr.sprite = bgSprite;
        bgSr.sortingOrder = -10;
        if (loopBackground)
        {
            ScrollingBackground2D scroller = bgObj.AddComponent<ScrollingBackground2D>();
            scroller.mirrorAlternateTiles = true;
            scroller.autoScrollSpeed = 0f;
        }

        CreateWalls(arenaHalfSize, includeLeftRightWalls: !loopBackground);

        // Floor alignment coordinates (feet on dark floor in both Lobby and Classroom!)
        float feetY = isChapter3 ? -5.0f : -4.65f;
        float playerY = feetY + 1.60f;
        float bossY = isChapter3 ? (feetY + 1.70f) : (feetY + 2.15f);
        float floorMinY = isChapter3 ? -3.65f : -3.30f;
        float floorMaxY = isChapter3 ? -2.95f : -2.65f;

        // Player (Tsareena) + Personal Point Light + WeaponBag
        GameObject playerObj = CreatePlayer(
            cam,
            tsareenaSprite,
            weaponLoadout,
            bulletPrefab,
            sideViewGroundMode,
            floorMinY,
            floorMaxY,
            new Vector3(playerStartX, playerY, 0f)
        );
        camFollow.target = playerObj.transform;
        PlayerHealth playerHealth = playerObj.GetComponent<PlayerHealth>();
        PlayerMovement playerMovement = playerObj.GetComponent<PlayerMovement>();
        WeaponBag weaponBag = playerObj.GetComponent<WeaponBag>();

        // Multi-zone Long Progression Pre-Boss Minions
        List<MinionHealth> preMinions = SpawnPreBossMinions(minionVariants, isChapter3, floorMinY, floorMaxY, feetY);

        // School Chair / Desk / Locker Obstacles (Chapter 2) + Health Kits
        SpawnObstaclesAndPickups(schoolProps, medkitSprite, isChapter3, spawnObstacles, feetY);

        // Boss (visible first, transforms to Ghoul + Demonic Aura when dialogue ends)
        GameObject bossObj = CreateBoss(
            bossName,
            bossInitialSprite,
            bossGhoulSprite,
            bombSprite,
            bossScale,
            bossSpeed,
            bossStopDistance,
            bossSpawnEvery,
            bossPower,
            minionVariants,
            sideViewGroundMode,
            floorMinY,
            floorMaxY,
            new Vector3(bossSpawnX, bossY, 0f)
        );
        BossHealth bossHealth = bossObj.GetComponent<BossHealth>();
        BossMovement bossMovement = bossObj.GetComponent<BossMovement>();
        BossFormController bossForm = bossObj.GetComponent<BossFormController>();

        if (isChapter3)
        {
            if (bossHealth.onLowHealth == null) bossHealth.onLowHealth = new UnityEvent();
            UnityEventTools.AddFloatPersistentListener(bossHealth.onLowHealth, bossMovement.SpeedUp, 1.5f);
        }

        // Pre-Dialogue Trigger (unlocked after clearing the hallway/classroom infected)
        GameObject preTriggerObj = new GameObject("PreDialogueTrigger");
        preTriggerObj.transform.position = new Vector3(preTriggerX, playerY, 0f);
        BoxCollider2D preCol = preTriggerObj.AddComponent<BoxCollider2D>();
        preCol.isTrigger = true;
        preCol.size = new Vector2(2.6f, arenaHalfSize.y * 2f);
        DialogueTrigger preTrigger = preTriggerObj.AddComponent<DialogueTrigger>();
        preTrigger.dialogue = preDialogue;
        if (preTrigger.onDialogueFinished == null) preTrigger.onDialogueFinished = new UnityEvent();
        UnityEventTools.AddVoidPersistentListener(preTrigger.onDialogueFinished, bossForm.BeginTransformAndFight);

        // Encounter Manager
        GameObject encounterObj = new GameObject("EncounterManager");
        EncounterManager encounterManager = encounterObj.AddComponent<EncounterManager>();
        encounterManager.preBossMinions = preMinions;
        encounterManager.preBossDialogueTrigger = preTrigger;
        encounterManager.bossForm = bossForm;
        encounterManager.bossHealth = bossHealth;
        encounterManager.bossName = bossName;
        encounterManager.playerTransform = playerObj.transform;
        encounterManager.startX = playerStartX;
        encounterManager.bossTriggerX = preTriggerX;

        // UI Canvas + Portraits + Bag UI + Progress Bar + Victory Panel
        CreateUIAndManagers(
            isChapter3,
            tsareenaPortrait,
            junePortrait,
            maddyPortrait,
            maddyGhoulPortrait,
            medkitSprite,
            playerHealth,
            playerMovement,
            weaponBag,
            encounterManager,
            bossHealth,
            bossForm,
            bossName,
            out DialogueManager dialogueManager,
            out ChapterLoader chapterLoader,
            out GameObject victoryPanel
        );

        preTrigger.manager = dialogueManager;

        // Post-Fight Dialogue Trigger
        GameObject postTriggerObj = new GameObject("PostDialogueTrigger");
        DialogueTrigger postTrigger = postTriggerObj.AddComponent<DialogueTrigger>();
        postTrigger.dialogue = postDialogue;
        postTrigger.manager = dialogueManager;

        if (bossHealth.onDefeated == null) bossHealth.onDefeated = new UnityEvent();
        UnityEventTools.AddVoidPersistentListener(bossHealth.onDefeated, postTrigger.Play);

        if (postTrigger.onDialogueFinished == null) postTrigger.onDialogueFinished = new UnityEvent();
        if (!string.IsNullOrEmpty(nextSceneName))
        {
            UnityEventTools.AddStringPersistentListener(postTrigger.onDialogueFinished, chapterLoader.Load, nextSceneName);
        }
        else if (victoryPanel != null)
        {
            UnityEventTools.AddBoolPersistentListener(postTrigger.onDialogueFinished, victoryPanel.SetActive, true);
        }

        EditorSceneManager.SaveScene(scene, scenePath);
    }

    private static List<MinionHealth> SpawnPreBossMinions(GameObject[] variants, bool isChapter3, float minFloorY, float maxFloorY, float feetY)
    {
        List<MinionHealth> list = new List<MinionHealth>();

        // Floor-aligned heights matching each sprite's exact feet offset
        float[] variantY = new float[]
        {
            feetY + 1.79f, // 0: ZombieTeacher
            feetY + 1.57f, // 1: ZombieGirl
            feetY + 1.58f  // 2: ZombieBoy
        };

        float[] xPositions = isChapter3
            ? new float[] { -6.0f, -3.5f, -1.0f, 1.5f, 3.5f, 5.2f, 6.5f, 7.8f }
            : new float[] { 5.0f, 10.0f, 21.0f, 26.0f, 31.0f, 44.0f, 49.0f, 61.0f, 67.0f, 73.0f };

        int[] variantOrder = isChapter3
            ? new int[] { 2, 1, 0, 1, 2, 0, 1, 2 }
            : new int[] { 2, 1, 0, 1, 2, 0, 1, 2, 1, 0 };

        for (int i = 0; i < xPositions.Length; i++)
        {
            int vIdx = variantOrder[i] % variants.Length;
            if (variants[vIdx] == null) continue;

            GameObject minion = PrefabUtility.InstantiatePrefab(variants[vIdx]) as GameObject;
            if (minion == null) continue;

            minion.transform.position = new Vector3(xPositions[i], variantY[vIdx], 0f);
            MinionAI ai = minion.GetComponent<MinionAI>();
            if (ai != null)
            {
                ai.clampYToFloorBand = true;
                ai.minFloorY = minFloorY;
                ai.maxFloorY = maxFloorY;
            }

            MinionHealth mh = minion.GetComponent<MinionHealth>();
            if (mh != null) list.Add(mh);
        }

        return list;
    }

    private static void SpawnObstaclesAndPickups(Sprite[] schoolProps, Sprite medkitSprite, bool isChapter3, bool spawnObstacles, float feetY)
    {
        GameObject propsRoot = new GameObject("ObstaclesAndPickups");

        if (spawnObstacles)
        {
            float[] xPositions = new float[] { 0.5f, 14.5f, 19.0f, 36.0f, 41.0f, 55.0f, 59.0f, 77.5f };

            for (int i = 0; i < xPositions.Length; i++)
            {
                int propType = i % 3; // 0 = Chair, 1 = Desk, 2 = Locker
                string propName = propType == 0 ? "SchoolChair" : (propType == 1 ? "SchoolDesk" : "SchoolLocker");
                GameObject obs = new GameObject($"{propName}_{i + 1}");
                obs.transform.SetParent(propsRoot.transform, false);

                float scale = propType == 0 ? 0.68f : (propType == 1 ? 0.72f : 0.85f);
                float halfH = propType == 0 ? 0.75f : (propType == 1 ? 0.70f : 1.45f);
                obs.transform.position = new Vector3(xPositions[i], feetY + halfH, 0f);
                obs.transform.localScale = new Vector3(scale, scale, 1f);

                SpriteRenderer sr = obs.AddComponent<SpriteRenderer>();
                Sprite propSprite = (schoolProps != null && schoolProps.Length > propType) ? schoolProps[propType] : null;
                sr.sprite = propSprite != null ? propSprite : CreateFallbackSprite();
                sr.sortingOrder = 1;

                BoxCollider2D col = obs.AddComponent<BoxCollider2D>();
                col.size = propType == 0
                    ? new Vector2(1.4f, 1.8f)
                    : (propType == 1 ? new Vector2(2.4f, 1.6f) : new Vector2(1.6f, 3.0f));

                Obstacle2D o = obs.AddComponent<Obstacle2D>();
                o.destructible = true;
                o.health = propType == 2 ? 6 : 3;
                o.dropHealthKitOnBreak = (i % 2 == 1);
                o.healthKitSprite = medkitSprite;
            }
        }

        // Health Kits placed along the floor
        float[] pickupX = isChapter3
            ? new float[] { -4.5f, 3.0f }
            : new float[] { 17.0f, 39.0f, 64.0f };

        for (int i = 0; i < pickupX.Length; i++)
        {
            GameObject kit = HealthKitPickup.Spawn(new Vector3(pickupX[i], feetY + 0.5f, 0f), medkitSprite);
            kit.transform.SetParent(propsRoot.transform, true);
        }
    }

    private static void CreateWalls(Vector2 halfSize, bool includeLeftRightWalls)
    {
        GameObject wallsRoot = new GameObject("Walls");
        float thickness = 1f;

        CreateWall(wallsRoot.transform, "WallTop", new Vector2(0f, halfSize.y + thickness * 0.5f), new Vector2(halfSize.x * 2f + 2f, thickness));
        CreateWall(wallsRoot.transform, "WallBottom", new Vector2(0f, -halfSize.y - thickness * 0.5f), new Vector2(halfSize.x * 2f + 2f, thickness));

        if (includeLeftRightWalls)
        {
            CreateWall(wallsRoot.transform, "WallLeft", new Vector2(-halfSize.x - thickness * 0.5f, 0f), new Vector2(thickness, halfSize.y * 2f + 2f));
            CreateWall(wallsRoot.transform, "WallRight", new Vector2(halfSize.x + thickness * 0.5f, 0f), new Vector2(thickness, halfSize.y * 2f + 2f));
        }
    }

    private static void CreateWall(Transform parent, string name, Vector2 pos, Vector2 size)
    {
        GameObject wall = new GameObject(name);
        wall.transform.SetParent(parent, false);
        wall.transform.position = pos;
        BoxCollider2D col = wall.AddComponent<BoxCollider2D>();
        col.size = size;
    }

    private static GameObject CreatePlayer(
        Camera cam,
        Sprite tsareenaSprite,
        WeaponDefinition[] weaponLoadout,
        GameObject bulletPrefab,
        bool sideViewGroundMode,
        float minFloorY,
        float maxFloorY,
        Vector3 spawnPos)
    {
        GameObject player = new GameObject("Tsareena");
        player.tag = "Player";
        player.transform.position = spawnPos;

        Rigidbody2D rb = player.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        if (sideViewGroundMode)
        {
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        }

        CapsuleCollider2D col = player.AddComponent<CapsuleCollider2D>();
        col.size = new Vector2(0.85f, 2.8f);

        PlayerMovement movement = player.AddComponent<PlayerMovement>();
        movement.speed = 5.5f;
        movement.cam = cam;
        movement.rotationOffset = -90f;
        movement.lockYToGround = false;
        movement.clampYToFloorBand = sideViewGroundMode;
        movement.minFloorY = minFloorY;
        movement.maxFloorY = maxFloorY;
        movement.sideViewFacing = sideViewGroundMode;
        movement.aimWithMovement = !sideViewGroundMode;
        movement.jumpHeight = 2.4f;
        movement.jumpDuration = 0.52f;

        PlayerHealth health = player.AddComponent<PlayerHealth>();
        health.health = 10;
        health.maxHealth = 10;
        health.invulnerabilityDuration = 1.2f;

        // Subtle personal flashlight halo so Tsareena is visible when classroom lights turn OFF
        GameObject haloLightObj = new GameObject("PlayerFlashlight");
        haloLightObj.transform.SetParent(player.transform, false);
        Light2D pointLight = haloLightObj.AddComponent<Light2D>();
        pointLight.lightType = Light2D.LightType.Point;
        pointLight.pointLightOuterRadius = 7.5f;
        pointLight.pointLightInnerRadius = 2.2f;
        pointLight.intensity = 0.85f;
        pointLight.color = new Color(0.9f, 0.95f, 1f, 1f);

        // Visual child (3.20 units tall)
        GameObject visual = new GameObject("Visual");
        visual.transform.SetParent(player.transform, false);
        visual.transform.localScale = new Vector3(0.218f, 0.218f, 1f);

        SpriteRenderer sr = visual.AddComponent<SpriteRenderer>();
        sr.sprite = tsareenaSprite != null ? tsareenaSprite : CreateFallbackSprite();
        sr.sortingOrder = 3;

        CharacterAnimation2D anim = visual.AddComponent<CharacterAnimation2D>();
        anim.keepUpright = true;
        anim.flipXWithParentAim = !sideViewGroundMode;
        anim.spriteFacesLeftByDefault = true;

        GameObject firePoint = new GameObject("FirePoint");
        firePoint.transform.SetParent(player.transform, false);

        GameObject gunObj = new GameObject("WeaponSprite");
        gunObj.transform.SetParent(player.transform, false);
        gunObj.transform.localScale = new Vector3(0.14f, 0.14f, 1f);

        if (sideViewGroundMode)
        {
            gunObj.transform.localPosition = new Vector3(0.42f, 0.02f, 0f);
            gunObj.transform.localRotation = Quaternion.identity;
            firePoint.transform.localPosition = new Vector3(0.80f, 0.05f, 0f);
            firePoint.transform.localRotation = Quaternion.Euler(0f, 0f, -90f);
        }
        else
        {
            gunObj.transform.localPosition = new Vector3(0.24f, 0.60f, 0f);
            gunObj.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
            firePoint.transform.localPosition = new Vector3(0f, 1.05f, 0f);
            firePoint.transform.localRotation = Quaternion.identity;
        }

        SpriteRenderer gunSr = gunObj.AddComponent<SpriteRenderer>();
        gunSr.sprite = weaponLoadout != null && weaponLoadout.Length > 0 ? weaponLoadout[0].weaponSprite : null;
        gunSr.sortingOrder = 4;

        movement.weaponVisual = gunObj.transform;
        movement.firePoint = firePoint.transform;

        PlayerShoot shoot = player.AddComponent<PlayerShoot>();
        shoot.bulletPrefab = bulletPrefab;
        shoot.firePoint = firePoint.transform;
        shoot.fireRate = 0.2f;
        shoot.weaponVisual = gunObj.transform;

        WeaponBag bag = player.AddComponent<WeaponBag>();
        bag.weapons = weaponLoadout;
        bag.currentWeaponIndex = 0;
        bag.healthKits = 2;
        bag.healAmountPerKit = 4;

        GroundShadow2D shadow = player.AddComponent<GroundShadow2D>();
        shadow.shadowSize = new Vector2(1.15f, 0.32f);
        shadow.groundOffsetY = -1.58f;

        return player;
    }

    private static GameObject CreateBoss(
        string bossName,
        Sprite initialSprite,
        Sprite ghoulSprite,
        Sprite bombSprite,
        float visualScale,
        float speed,
        float stopDistance,
        float spawnEvery,
        BossPowerType bossPower,
        GameObject[] minionVariants,
        bool sideViewGroundMode,
        float minFloorY,
        float maxFloorY,
        Vector3 spawnPos)
    {
        GameObject boss = new GameObject(bossName);
        boss.transform.position = spawnPos;

        Rigidbody2D rb = boss.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;

        CapsuleCollider2D col = boss.AddComponent<CapsuleCollider2D>();
        col.size = new Vector2(1.7f, 3.8f);

        BossMovement movement = boss.AddComponent<BossMovement>();
        movement.speed = speed;
        movement.stopDistance = stopDistance;
        movement.minionPrefab = minionVariants.Length > 0 ? minionVariants[0] : null;
        if (minionVariants.Length > 1)
        {
            movement.extraMinionPrefabs = new GameObject[minionVariants.Length - 1];
            for (int i = 1; i < minionVariants.Length; i++)
            {
                movement.extraMinionPrefabs[i - 1] = minionVariants[i];
            }
        }
        movement.spawnEvery = spawnEvery;
        movement.clampYToFloorBand = sideViewGroundMode;
        movement.minFloorY = minFloorY;
        movement.maxFloorY = maxFloorY;
        movement.minionsStayOnGround = sideViewGroundMode;
        movement.minionGroundY = -3.05f;

        BossHealth health = boss.AddComponent<BossHealth>();
        health.maxHealth = 100;

        BossAbility2D ability = boss.AddComponent<BossAbility2D>();
        ability.powerType = bossPower;
        ability.bombSprite = bombSprite;
        ability.onlyAttackInCameraFrame = true;

        GameObject visual = new GameObject("Visual");
        visual.transform.SetParent(boss.transform, false);
        visual.transform.localScale = new Vector3(visualScale, visualScale, 1f);

        SpriteRenderer sr = visual.AddComponent<SpriteRenderer>();
        sr.sprite = initialSprite != null ? initialSprite : CreateFallbackSprite();
        sr.sortingOrder = 2;

        CharacterAnimation2D anim = visual.AddComponent<CharacterAnimation2D>();
        anim.keepUpright = true;
        anim.flipXWithVelocity = true;
        anim.walkCycleSpeed = 6.5f;
        anim.walkBobHeight = 0.04f;
        anim.walkTiltAngle = 2f;
        if (bossPower == BossPowerType.MaddyGhoulBarrage)
        {
            anim.demonicColor = new Color(0.82f, 0.22f, 0.95f, 1f);
            anim.demonicHoverHeight = 0.18f;
        }

        BossFormController formController = boss.AddComponent<BossFormController>();
        formController.initialSprite = initialSprite;
        formController.ghoulSprite = ghoulSprite;
        formController.SetInitialDormantState();

        GroundShadow2D shadow = boss.AddComponent<GroundShadow2D>();
        shadow.shadowSize = bossPower == BossPowerType.JuneShadowDetention ? new Vector2(1.85f, 0.45f) : new Vector2(1.35f, 0.36f);
        shadow.groundOffsetY = bossPower == BossPowerType.JuneShadowDetention ? -2.10f : -1.68f;

        return boss;
    }

    private static void CreateUIAndManagers(
        bool isChapter3,
        Sprite tsareenaPortrait,
        Sprite junePortrait,
        Sprite maddyPortrait,
        Sprite maddyGhoulPortrait,
        Sprite medkitSprite,
        PlayerHealth playerHealth,
        PlayerMovement playerMovement,
        WeaponBag weaponBag,
        EncounterManager encounterManager,
        BossHealth bossHealth,
        BossFormController bossForm,
        string bossDisplayName,
        out DialogueManager dialogueManager,
        out ChapterLoader chapterLoader,
        out GameObject victoryPanel)
    {
        GameObject esObj = new GameObject("EventSystem");
        esObj.AddComponent<EventSystem>();
#if ENABLE_INPUT_SYSTEM
        esObj.AddComponent<InputSystemUIInputModule>();
#else
        esObj.AddComponent<StandaloneInputModule>();
#endif

        GameObject canvasObj = new GameObject("Canvas");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        canvasObj.AddComponent<GraphicRaycaster>();

        // Fullscreen Horror Vignette & Damage/Heal Screen Flash (non-blocking raycasts)
        GameObject vignetteObj = new GameObject("VignetteOverlay");
        vignetteObj.transform.SetParent(canvasObj.transform, false);
        RectTransform vigRt = vignetteObj.AddComponent<RectTransform>();
        StretchFull(vigRt);
        Image vigImg = vignetteObj.AddComponent<Image>();
        vigImg.raycastTarget = false;

        GameObject flashObj = new GameObject("ScreenFlashOverlay");
        flashObj.transform.SetParent(canvasObj.transform, false);
        RectTransform flRt = flashObj.AddComponent<RectTransform>();
        StretchFull(flRt);
        Image flashImg = flashObj.AddComponent<Image>();
        flashImg.color = new Color(0f, 0f, 0f, 0f);
        flashImg.raycastTarget = false;

        // Top-Left: Cropped Portrait + HP + Stamina + Objective
        GameObject statusPanel = CreatePanel(canvasObj.transform, "PlayerStatusPanel", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(20f, -20f), new Vector2(410f, 130f), new Color(0.06f, 0.06f, 0.09f, 0.78f));

        GameObject portraitObj = new GameObject("Portrait");
        portraitObj.transform.SetParent(statusPanel.transform, false);
        RectTransform pRt = portraitObj.AddComponent<RectTransform>();
        pRt.anchorMin = new Vector2(0f, 0.1f);
        pRt.anchorMax = new Vector2(0f, 0.9f);
        pRt.pivot = new Vector2(0f, 0.5f);
        pRt.anchoredPosition = new Vector2(12f, 0f);
        pRt.sizeDelta = new Vector2(96f, 0f);
        Image pImg = portraitObj.AddComponent<Image>();
        pImg.sprite = tsareenaPortrait;
        pImg.preserveAspect = true;

        TMP_Text playerHpText = CreateTMPText(statusPanel.transform, "PlayerHPText", "HP 10 / 10", 22, TextAlignmentOptions.Left, Color.white);
        SetRectOffsets(playerHpText.rectTransform, new Vector2(0f, 0.65f), new Vector2(1f, 1f), new Vector2(120f, 0f), new Vector2(-14f, -8f));
        Slider playerSlider = CreateSlider(statusPanel.transform, "PlayerHPSlider", new Vector2(120f, 56f), new Vector2(-14f, 76f), new Color(0.85f, 0.18f, 0.22f, 1f));

        TMP_Text stText = CreateTMPText(statusPanel.transform, "StaminaText", "ST 100 / 100", 18, TextAlignmentOptions.Left, new Color(0.85f, 0.9f, 1f, 1f));
        SetRectOffsets(stText.rectTransform, new Vector2(0f, 0.28f), new Vector2(1f, 0.56f), new Vector2(120f, 0f), new Vector2(-14f, -6f));
        Slider stSlider = CreateSlider(statusPanel.transform, "StaminaSlider", new Vector2(120f, 14f), new Vector2(-14f, 30f), new Color(0.8f, 0.85f, 0.95f, 1f));

        GameObject objPanel = CreatePanel(canvasObj.transform, "ObjectivePanel", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(20f, -162f), new Vector2(410f, 74f), new Color(0.06f, 0.06f, 0.09f, 0.78f));
        TMP_Text objHeader = CreateTMPText(objPanel.transform, "ObjectiveHeader", "MAIN OBJECTIVE", 18, TextAlignmentOptions.Left, new Color(0.95f, 0.3f, 0.3f, 1f));
        objHeader.fontStyle = FontStyles.Bold;
        SetRectOffsets(objHeader.rectTransform, new Vector2(0f, 0.5f), new Vector2(1f, 1f), new Vector2(14f, 0f), new Vector2(-14f, -6f));
        TMP_Text objText = CreateTMPText(objPanel.transform, "ObjectiveText", "Clear the Path", 21, TextAlignmentOptions.Left, Color.white);
        SetRectOffsets(objText.rectTransform, new Vector2(0f, 0f), new Vector2(1f, 0.55f), new Vector2(14f, 6f), new Vector2(-14f, 0f));

        // Top-Center: Progress To Boss Bar
        GameObject progressRoot = CreatePanel(canvasObj.transform, "ProgressToBossPanel", new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -20f), new Vector2(560f, 68f), new Color(0.05f, 0.05f, 0.08f, 0.78f));
        progressRoot.GetComponent<RectTransform>().pivot = new Vector2(0.5f, 1f);
        TMP_Text progressText = CreateTMPText(progressRoot.transform, "ProgressText", $"DISTANCE TO {bossDisplayName.ToUpper()}: 0%", 20, TextAlignmentOptions.Center, new Color(1f, 0.88f, 0.65f, 1f));
        SetRectOffsets(progressText.rectTransform, new Vector2(0f, 0.48f), new Vector2(1f, 1f), new Vector2(16f, 0f), new Vector2(-16f, -6f));
        Slider progressSlider = CreateSlider(progressRoot.transform, "ProgressSlider", new Vector2(20f, 12f), new Vector2(-20f, 28f), new Color(0.95f, 0.65f, 0.2f, 1f));

        // Top-Center: Boss HP Bar
        GameObject bossHpRoot = CreatePanel(canvasObj.transform, "BossHPPanel", new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -20f), new Vector2(640f, 82f), new Color(0.05f, 0.05f, 0.08f, 0.82f));
        bossHpRoot.GetComponent<RectTransform>().pivot = new Vector2(0.5f, 1f);
        TMP_Text bossNameText = CreateTMPText(bossHpRoot.transform, "BossNameText", bossDisplayName, 26, TextAlignmentOptions.Center, new Color(1f, 0.85f, 0.85f, 1f));
        SetRectOffsets(bossNameText.rectTransform, new Vector2(0f, 0.45f), new Vector2(1f, 1f), new Vector2(16f, 0f), new Vector2(-16f, -6f));
        Slider bossSlider = CreateSlider(bossHpRoot.transform, "BossHPSlider", new Vector2(20f, 12f), new Vector2(-20f, 32f), new Color(0.85f, 0.16f, 0.16f, 1f));
        bossHpRoot.SetActive(false);

        // Top-Right: Bag Button + Medkit Button
        GameObject bagBtnObj = CreatePanel(canvasObj.transform, "BagButton", new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-180f, -20f), new Vector2(145f, 76f), new Color(0.08f, 0.08f, 0.12f, 0.85f));
        Button bagBtn = bagBtnObj.AddComponent<Button>();
        TMP_Text bagBtnLabel = CreateTMPText(bagBtnObj.transform, "Label", "BAG [B]", 22, TextAlignmentOptions.Center, new Color(1f, 0.85f, 0.45f, 1f));
        bagBtnLabel.fontStyle = FontStyles.Bold;
        StretchFull(bagBtnLabel.rectTransform);

        GameObject medBtnObj = CreatePanel(canvasObj.transform, "MedkitButton", new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-20f, -20f), new Vector2(145f, 76f), new Color(0.08f, 0.12f, 0.09f, 0.85f));
        Button medBtn = medBtnObj.AddComponent<Button>();
        GameObject medIconObj = new GameObject("Icon");
        medIconObj.transform.SetParent(medBtnObj.transform, false);
        RectTransform miRt = medIconObj.AddComponent<RectTransform>();
        miRt.anchorMin = new Vector2(0.08f, 0.15f);
        miRt.anchorMax = new Vector2(0.45f, 0.85f);
        miRt.offsetMin = Vector2.zero;
        miRt.offsetMax = Vector2.zero;
        Image medImg = medIconObj.AddComponent<Image>();
        medImg.sprite = medkitSprite;
        medImg.preserveAspect = true;
        TMP_Text medCountText = CreateTMPText(medBtnObj.transform, "Count", "2", 26, TextAlignmentOptions.Center, new Color(0.45f, 1f, 0.55f, 1f));
        medCountText.fontStyle = FontStyles.Bold;
        SetRectOffsets(medCountText.rectTransform, new Vector2(0.42f, 0.25f), new Vector2(1f, 0.95f), Vector2.zero, Vector2.zero);
        TMP_Text medHint = CreateTMPText(medBtnObj.transform, "Hint", "[H] HEAL", 15, TextAlignmentOptions.Center, Color.white);
        SetRectOffsets(medHint.rectTransform, new Vector2(0.4f, 0f), new Vector2(1f, 0.35f), Vector2.zero, Vector2.zero);

        // Bottom-Left: Equipped Weapon & Ammo
        GameObject weaponHud = CreatePanel(canvasObj.transform, "WeaponHUDPanel", new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(20f, 20f), new Vector2(390f, 96f), new Color(0.06f, 0.06f, 0.09f, 0.82f));
        GameObject wIconObj = new GameObject("WeaponIcon");
        wIconObj.transform.SetParent(weaponHud.transform, false);
        RectTransform wiRt = wIconObj.AddComponent<RectTransform>();
        wiRt.anchorMin = new Vector2(0f, 0.1f);
        wiRt.anchorMax = new Vector2(0f, 0.9f);
        wiRt.pivot = new Vector2(0f, 0.5f);
        wiRt.anchoredPosition = new Vector2(12f, 0f);
        wiRt.sizeDelta = new Vector2(92f, 0f);
        Image equippedWeaponIcon = wIconObj.AddComponent<Image>();
        equippedWeaponIcon.preserveAspect = true;

        TMP_Text equippedNameText = CreateTMPText(weaponHud.transform, "WeaponName", "Service Pistol", 21, TextAlignmentOptions.Left, new Color(1f, 0.9f, 0.65f, 1f));
        SetRectOffsets(equippedNameText.rectTransform, new Vector2(0f, 0.42f), new Vector2(1f, 1f), new Vector2(118f, 0f), new Vector2(-12f, -6f));
        TMP_Text ammoText = CreateTMPText(weaponHud.transform, "AmmoText", "12 / 12   [R]", 22, TextAlignmentOptions.Left, Color.white);
        SetRectOffsets(ammoText.rectTransform, new Vector2(0f, 0f), new Vector2(1f, 0.44f), new Vector2(118f, 6f), new Vector2(-12f, 0f));

        // Bottom-Right: Control Prompts
        GameObject controlsPanel = CreatePanel(canvasObj.transform, "ControlsHintPanel", new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-20f, 20f), new Vector2(430f, 78f), new Color(0.06f, 0.06f, 0.09f, 0.72f));
        TMP_Text controlsText = CreateTMPText(controlsPanel.transform, "ControlsText", "[F] Shoot   [Space] Jump   [Shift] Dash\n[B] Bag   [1-6] Weapons   [R] Reload   [H] Heal", 18, TextAlignmentOptions.Center, new Color(0.88f, 0.88f, 0.92f, 1f));
        StretchFull(controlsText.rectTransform);

        // Center Weapon Bag Popup Panel (2x3 Grid for 6 Unique Weapons!)
        GameObject bagPanel = CreatePanel(canvasObj.transform, "WeaponBagPanel", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(880f, 640f), new Color(0.05f, 0.05f, 0.08f, 0.95f));
        bagPanel.GetComponent<RectTransform>().pivot = new Vector2(0.5f, 0.5f);
        TMP_Text bagHeader = CreateTMPText(bagPanel.transform, "BagHeader", "WEAPON BAG — CHOOSE YOUR POWER [1-6 or Click]", 26, TextAlignmentOptions.Center, new Color(1f, 0.85f, 0.45f, 1f));
        bagHeader.fontStyle = FontStyles.Bold;
        SetRectOffsets(bagHeader.rectTransform, new Vector2(0f, 0.89f), new Vector2(1f, 1f), new Vector2(20f, 0f), new Vector2(-20f, -10f));

        Button[] slotButtons = new Button[6];
        Image[] slotIcons = new Image[6];
        TMP_Text[] slotTitles = new TMP_Text[6];
        TMP_Text[] slotDescs = new TMP_Text[6];
        Image[] slotHighlights = new Image[6];

        for (int i = 0; i < 6; i++)
        {
            int colIdx = i % 2;
            int rowIdx = i / 2; // 0, 1, 2
            float xMin = colIdx == 0 ? 0.04f : 0.52f;
            float xMax = colIdx == 0 ? 0.48f : 0.96f;
            float yMax = 0.86f - rowIdx * 0.27f;
            float yMin = yMax - 0.24f;

            GameObject slot = new GameObject($"WeaponSlot_{i + 1}");
            slot.transform.SetParent(bagPanel.transform, false);
            RectTransform sRt = slot.AddComponent<RectTransform>();
            sRt.anchorMin = new Vector2(xMin, yMin);
            sRt.anchorMax = new Vector2(xMax, yMax);
            sRt.offsetMin = Vector2.zero;
            sRt.offsetMax = Vector2.zero;

            Image bg = slot.AddComponent<Image>();
            bg.color = new Color(0.12f, 0.12f, 0.16f, 0.92f);
            Outline slotOutline = slot.AddComponent<Outline>();
            slotOutline.effectColor = new Color(0.45f, 0.15f, 0.18f, 0.8f);
            slotOutline.effectDistance = new Vector2(1.5f, -1.5f);
            slotHighlights[i] = bg;
            slotButtons[i] = slot.AddComponent<Button>();

            GameObject iconObj = new GameObject("Icon");
            iconObj.transform.SetParent(slot.transform, false);
            RectTransform iRt = iconObj.AddComponent<RectTransform>();
            iRt.anchorMin = new Vector2(0.05f, 0.14f);
            iRt.anchorMax = new Vector2(0.36f, 0.86f);
            iRt.offsetMin = Vector2.zero;
            iRt.offsetMax = Vector2.zero;
            slotIcons[i] = iconObj.AddComponent<Image>();

            slotTitles[i] = CreateTMPText(slot.transform, "Title", $"[{i + 1}] Weapon", 21, TextAlignmentOptions.Left, Color.white);
            slotTitles[i].fontStyle = FontStyles.Bold;
            SetRectOffsets(slotTitles[i].rectTransform, new Vector2(0.39f, 0.52f), new Vector2(0.96f, 0.92f), Vector2.zero, Vector2.zero);

            slotDescs[i] = CreateTMPText(slot.transform, "Desc", "Power", 17, TextAlignmentOptions.TopLeft, new Color(0.85f, 0.9f, 1f, 1f));
            SetRectOffsets(slotDescs[i].rectTransform, new Vector2(0.39f, 0.08f), new Vector2(0.96f, 0.52f), Vector2.zero, Vector2.zero);
        }

        bagPanel.SetActive(false);

        // Chapter Intro Title Banner
        GameObject bannerObj = CreatePanel(canvasObj.transform, "ChapterIntroBanner", new Vector2(0.5f, 0.65f), new Vector2(0.5f, 0.65f), Vector2.zero, new Vector2(780f, 120f), new Color(0.03f, 0.03f, 0.05f, 0.86f));
        bannerObj.GetComponent<RectTransform>().pivot = new Vector2(0.5f, 0.5f);
        CanvasGroup bannerGroup = bannerObj.AddComponent<CanvasGroup>();
        bannerGroup.blocksRaycasts = false;
        TMP_Text bannerText = CreateTMPText(bannerObj.transform, "BannerTitle", isChapter3 ? "CHAPTER 3 — THE CLASSROOM" : "CHAPTER 2 — SCHOOL LOBBY", 38, TextAlignmentOptions.Center, new Color(1f, 0.85f, 0.45f, 1f));
        bannerText.fontStyle = FontStyles.Bold;
        StretchFull(bannerText.rectTransform);

        // Dialogue Panel with Speaker Portrait!
        GameObject dialoguePanel = new GameObject("DialoguePanel");
        dialoguePanel.transform.SetParent(canvasObj.transform, false);
        RectTransform dpRt = dialoguePanel.AddComponent<RectTransform>();
        dpRt.anchorMin = new Vector2(0.08f, 0.04f);
        dpRt.anchorMax = new Vector2(0.92f, 0.32f);
        dpRt.offsetMin = Vector2.zero;
        dpRt.offsetMax = Vector2.zero;
        Image dpImg = dialoguePanel.AddComponent<Image>();
        dpImg.color = new Color(0.05f, 0.05f, 0.08f, 0.93f);

        GameObject dlgPortraitObj = new GameObject("DialoguePortrait");
        dlgPortraitObj.transform.SetParent(dialoguePanel.transform, false);
        RectTransform dlpRt = dlgPortraitObj.AddComponent<RectTransform>();
        dlpRt.anchorMin = new Vector2(0.02f, 0.1f);
        dlpRt.anchorMax = new Vector2(0.16f, 0.9f);
        dlpRt.offsetMin = Vector2.zero;
        dlpRt.offsetMax = Vector2.zero;
        Image dlgPortrait = dlgPortraitObj.AddComponent<Image>();
        dlgPortrait.preserveAspect = true;

        TMP_Text speakerText = CreateTMPText(dialoguePanel.transform, "SpeakerText", "SPEAKER", 30, TextAlignmentOptions.Left, new Color(1f, 0.82f, 0.4f, 1f));
        speakerText.fontStyle = FontStyles.Bold;
        SetRectOffsets(speakerText.rectTransform, new Vector2(0.18f, 0.70f), new Vector2(0.98f, 1f), Vector2.zero, new Vector2(0f, -12f));

        TMP_Text bodyText = CreateTMPText(dialoguePanel.transform, "BodyText", "...", 28, TextAlignmentOptions.TopLeft, Color.white);
        SetRectOffsets(bodyText.rectTransform, new Vector2(0.18f, 0.18f), new Vector2(0.98f, 0.70f), Vector2.zero, Vector2.zero);

        TMP_Text hintText = CreateTMPText(dialoguePanel.transform, "ContinueHint", "[Press SPACE]", 20, TextAlignmentOptions.Right, new Color(0.75f, 0.75f, 0.8f, 0.9f));
        SetRectOffsets(hintText.rectTransform, new Vector2(0.18f, 0f), new Vector2(0.98f, 0.18f), Vector2.zero, Vector2.zero);

        dialoguePanel.SetActive(false);

        // Chapter 3 Victory / Completion Screen
        victoryPanel = null;
        GameObject gmObj = new GameObject("GameManager");
        chapterLoader = gmObj.AddComponent<ChapterLoader>();

        if (isChapter3)
        {
            victoryPanel = CreatePanel(canvasObj.transform, "VictoryPanel", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(720f, 360f), new Color(0.04f, 0.04f, 0.07f, 0.94f));
            victoryPanel.GetComponent<RectTransform>().pivot = new Vector2(0.5f, 0.5f);

            TMP_Text vTitle = CreateTMPText(victoryPanel.transform, "Title", "CHAPTER 3 COMPLETE", 42, TextAlignmentOptions.Center, new Color(1f, 0.82f, 0.4f, 1f));
            vTitle.fontStyle = FontStyles.Bold;
            SetRectOffsets(vTitle.rectTransform, new Vector2(0f, 0.62f), new Vector2(1f, 0.92f), new Vector2(20f, 0f), new Vector2(-20f, 0f));

            TMP_Text vSub = CreateTMPText(victoryPanel.transform, "Sub", "Deadwood Institute — Chapters 2 & 3 Cleared!", 26, TextAlignmentOptions.Center, Color.white);
            SetRectOffsets(vSub.rectTransform, new Vector2(0f, 0.36f), new Vector2(1f, 0.62f), new Vector2(20f, 0f), new Vector2(-20f, 0f));

            GameObject replayBtnObj = CreatePanel(victoryPanel.transform, "ReplayButton", new Vector2(0.5f, 0.18f), new Vector2(0.5f, 0.18f), Vector2.zero, new Vector2(280f, 64f), new Color(0.7f, 0.18f, 0.22f, 1f));
            replayBtnObj.GetComponent<RectTransform>().pivot = new Vector2(0.5f, 0.5f);
            Button replayBtn = replayBtnObj.AddComponent<Button>();
            TMP_Text replayLbl = CreateTMPText(replayBtnObj.transform, "Label", "REPLAY CHAPTER 2", 24, TextAlignmentOptions.Center, Color.white);
            replayLbl.fontStyle = FontStyles.Bold;
            StretchFull(replayLbl.rectTransform);
            UnityEventTools.AddStringPersistentListener(replayBtn.onClick, chapterLoader.Load, "Chapter_Lobby");

            victoryPanel.SetActive(false);
        }

        // GameManager wiring
        dialogueManager = gmObj.AddComponent<DialogueManager>();
        dialogueManager.panel = dialoguePanel;
        dialogueManager.speakerText = speakerText;
        dialogueManager.bodyText = bodyText;
        dialogueManager.portraitImage = dlgPortrait;
        dialogueManager.tsareenaPortrait = tsareenaPortrait;
        dialogueManager.junePortrait = junePortrait;
        dialogueManager.maddyPortrait = maddyPortrait;
        dialogueManager.maddyGhoulPortrait = maddyGhoulPortrait;

        WeaponBagUI bagUI = gmObj.AddComponent<WeaponBagUI>();
        bagUI.weaponBag = weaponBag;
        bagUI.bagPanel = bagPanel;
        bagUI.dialoguePanel = dialoguePanel;
        bagUI.slotButtons = slotButtons;
        bagUI.slotIcons = slotIcons;
        bagUI.slotTitles = slotTitles;
        bagUI.slotDescriptions = slotDescs;
        bagUI.slotHighlights = slotHighlights;

        GameHUD hud = gmObj.AddComponent<GameHUD>();
        hud.playerHealth = playerHealth;
        hud.playerMovement = playerMovement;
        hud.playerHealthText = playerHpText;
        hud.playerHealthSlider = playerSlider;
        hud.staminaText = stText;
        hud.staminaSlider = stSlider;
        hud.objectiveText = objText;
        hud.encounterManager = encounterManager;
        hud.progressBarRoot = progressRoot;
        hud.progressSlider = progressSlider;
        hud.progressText = progressText;
        hud.weaponBag = weaponBag;
        hud.weaponBagUI = bagUI;
        hud.equippedWeaponIcon = equippedWeaponIcon;
        hud.equippedWeaponNameText = equippedNameText;
        hud.ammoText = ammoText;
        hud.medkitCountText = medCountText;
        hud.bagButton = bagBtn;
        hud.medkitButton = medBtn;
        hud.bossHealth = bossHealth;
        hud.bossForm = bossForm;
        hud.bossBarRoot = bossHpRoot;
        hud.bossNameText = bossNameText;
        hud.bossHealthSlider = bossSlider;
        hud.bossDisplayName = bossDisplayName;

        gmObj.AddComponent<HorrorAudio2D>();
        HorrorAtmosphere2D atmo = gmObj.AddComponent<HorrorAtmosphere2D>();
        atmo.vignetteOverlay = vigImg;
        atmo.screenFlashOverlay = flashImg;
        atmo.chapterBannerGroup = bannerGroup;
        atmo.chapterBannerTitle = bannerText;
        atmo.playerHealth = playerHealth;
        atmo.chapterTitle = isChapter3 ? "CHAPTER 3 — THE CLASSROOM" : "CHAPTER 2 — SCHOOL LOBBY";
    }

    private static GameObject CreatePanel(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPos, Vector2 sizeDelta, Color color)
    {
        GameObject panel = new GameObject(name);
        panel.transform.SetParent(parent, false);
        RectTransform rt = panel.AddComponent<RectTransform>();
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.pivot = anchorMin;
        rt.anchoredPosition = anchoredPos;
        rt.sizeDelta = sizeDelta;
        Image img = panel.AddComponent<Image>();
        img.color = color;
        Outline outline = panel.AddComponent<Outline>();
        outline.effectColor = new Color(0.55f, 0.14f, 0.16f, 0.65f);
        outline.effectDistance = new Vector2(1.5f, -1.5f);
        return panel;
    }

    private static void SetRectOffsets(RectTransform rt, Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax)
    {
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.offsetMin = offsetMin;
        rt.offsetMax = offsetMax;
    }

    private static void StretchFull(RectTransform rt)
    {
        SetRectOffsets(rt, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
    }

    private static TMP_Text CreateTMPText(Transform parent, string name, string text, float fontSize, TextAlignmentOptions align, Color color)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        TextMeshProUGUI tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.text = text;
        tmp.fontSize = fontSize;
        tmp.alignment = align;
        tmp.color = color;
        tmp.textWrappingMode = TextWrappingModes.Normal;
        return tmp;
    }

    private static Slider CreateSlider(Transform parent, string name, Vector2 offsetMin, Vector2 offsetMax, Color fillColor)
    {
        GameObject sliderObj = new GameObject(name);
        sliderObj.transform.SetParent(parent, false);
        RectTransform rt = sliderObj.AddComponent<RectTransform>();
        rt.anchorMin = new Vector2(0f, 0f);
        rt.anchorMax = new Vector2(1f, 0f);
        rt.pivot = new Vector2(0.5f, 0f);
        rt.offsetMin = offsetMin;
        rt.offsetMax = offsetMax;

        Image bgImg = sliderObj.AddComponent<Image>();
        bgImg.color = new Color(0.15f, 0.15f, 0.18f, 1f);

        GameObject fillArea = new GameObject("Fill Area");
        fillArea.transform.SetParent(sliderObj.transform, false);
        RectTransform faRt = fillArea.AddComponent<RectTransform>();
        faRt.anchorMin = Vector2.zero;
        faRt.anchorMax = Vector2.one;
        faRt.offsetMin = Vector2.zero;
        faRt.offsetMax = Vector2.zero;

        GameObject fill = new GameObject("Fill");
        fill.transform.SetParent(fillArea.transform, false);
        RectTransform fRt = fill.AddComponent<RectTransform>();
        fRt.anchorMin = Vector2.zero;
        fRt.anchorMax = Vector2.one;
        fRt.offsetMin = Vector2.zero;
        fRt.offsetMax = Vector2.zero;
        Image fillImg = fill.AddComponent<Image>();
        fillImg.color = fillColor;

        Slider slider = sliderObj.AddComponent<Slider>();
        slider.interactable = false;
        slider.transition = Selectable.Transition.None;
        slider.fillRect = fRt;
        slider.targetGraphic = fillImg;
        return slider;
    }

    private static void EnsureBuildSettings()
    {
        List<EditorBuildSettingsScene> scenes = new List<EditorBuildSettingsScene>
        {
            new EditorBuildSettingsScene(LobbyScenePath, true),
            new EditorBuildSettingsScene(ClassroomScenePath, true)
        };
        EditorBuildSettings.scenes = scenes.ToArray();
    }

    private static void EnsureFolder(string parent, string folderName)
    {
        string path = $"{parent}/{folderName}";
        if (!AssetDatabase.IsValidFolder(path))
        {
            AssetDatabase.CreateFolder(parent, folderName);
        }
    }

    private static Sprite CreateFallbackSprite()
    {
        Texture2D tex = Texture2D.whiteTexture;
        return Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f));
    }
}
