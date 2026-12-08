using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class Hybrid25DUpgradeTool
{
    private const string AnimFolder = "Assets/Animations";
    private const string ControllerPath = "Assets/Animations/DeadwoodCharacter.controller";

    [MenuItem("Game/2.5D Upgrade/1. Upgrade Low Poly Guns Materials to URP")]
    public static void UpgradeGunMaterialsToURP()
    {
        Shader urpShader = Shader.Find("Universal Render Pipeline/Simple Lit");
        if (urpShader == null) urpShader = Shader.Find("Universal Render Pipeline/Lit");
        if (urpShader == null) urpShader = Shader.Find("Universal Render Pipeline/Unlit");

        if (urpShader == null)
        {
            EditorUtility.DisplayDialog("URP Shader Not Found", "Could not find a URP shader in this project.", "OK");
            return;
        }

        string[] guids = AssetDatabase.FindAssets("t:Material", new string[] { "Assets/Low Poly Guns" });
        int upgraded = 0;

        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null || mat.shader == null) continue;

            if (mat.shader.name == "Standard" || mat.shader.name.Contains("Hidden/InternalErrorShader"))
            {
                Texture mainTex = mat.HasProperty("_MainTex") ? mat.GetTexture("_MainTex") : null;
                Texture bumpTex = mat.HasProperty("_BumpMap") ? mat.GetTexture("_BumpMap") : null;
                Color baseCol = mat.HasProperty("_Color") ? mat.GetColor("_Color") : Color.white;

                mat.shader = urpShader;
                if (mainTex != null && mat.HasProperty("_BaseMap")) mat.SetTexture("_BaseMap", mainTex);
                if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", baseCol);
                if (bumpTex != null && mat.HasProperty("_BumpMap")) mat.SetTexture("_BumpMap", bumpTex);

                EditorUtility.SetDirty(mat);
                upgraded++;
            }
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log($"Hybrid25DUpgradeTool: Upgraded {upgraded} Low Poly Guns material(s) to {urpShader.name}.");
    }

    [MenuItem("Game/2.5D Upgrade/2. Create 3D Character Animator Controller Template")]
    public static void CreateAnimatorControllerTemplate()
    {
        if (!AssetDatabase.IsValidFolder(AnimFolder))
        {
            AssetDatabase.CreateFolder("Assets", "Animations");
        }

        if (File.Exists(ControllerPath))
        {
            Debug.Log($"Hybrid25DUpgradeTool: {ControllerPath} already exists (skipping overwrite).");
            Selection.activeObject = AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath);
            return;
        }

        AnimatorController controller = AnimatorController.CreateAnimatorControllerAtPath(ControllerPath);

        controller.AddParameter("Speed", AnimatorControllerParameterType.Float);
        controller.AddParameter("IsMoving", AnimatorControllerParameterType.Bool);
        controller.AddParameter("IsRunning", AnimatorControllerParameterType.Bool);
        controller.AddParameter("IsGrounded", AnimatorControllerParameterType.Bool);
        controller.AddParameter("IsReloading", AnimatorControllerParameterType.Bool);
        controller.AddParameter("IsDead", AnimatorControllerParameterType.Bool);
        controller.AddParameter("Enraged", AnimatorControllerParameterType.Bool);
        controller.AddParameter("State", AnimatorControllerParameterType.Int);
        controller.AddParameter("Jump", AnimatorControllerParameterType.Trigger);
        controller.AddParameter("Shoot", AnimatorControllerParameterType.Trigger);
        controller.AddParameter("Attack", AnimatorControllerParameterType.Trigger);
        controller.AddParameter("Reload", AnimatorControllerParameterType.Trigger);
        controller.AddParameter("Hit", AnimatorControllerParameterType.Trigger);
        controller.AddParameter("Death", AnimatorControllerParameterType.Trigger);

        AnimatorStateMachine sm = controller.layers[0].stateMachine;
        AnimatorState idle = sm.AddState("Idle");
        AnimatorState walk = sm.AddState("Walk");
        AnimatorState run = sm.AddState("Run");
        AnimatorState jump = sm.AddState("Jump");
        AnimatorState shoot = sm.AddState("Shoot");
        AnimatorState reload = sm.AddState("Reload");
        AnimatorState hit = sm.AddState("Hit");
        AnimatorState death = sm.AddState("Death");
        sm.defaultState = idle;

        // Locomotion transitions
        var tIdleWalk = idle.AddTransition(walk);
        tIdleWalk.AddCondition(AnimatorConditionMode.If, 0, "IsMoving");
        tIdleWalk.hasExitTime = false;
        tIdleWalk.duration = 0.12f;

        var tWalkIdle = walk.AddTransition(idle);
        tWalkIdle.AddCondition(AnimatorConditionMode.IfNot, 0, "IsMoving");
        tWalkIdle.hasExitTime = false;
        tWalkIdle.duration = 0.15f;

        var tWalkRun = walk.AddTransition(run);
        tWalkRun.AddCondition(AnimatorConditionMode.If, 0, "IsRunning");
        tWalkRun.hasExitTime = false;
        tWalkRun.duration = 0.12f;

        var tRunWalk = run.AddTransition(walk);
        tRunWalk.AddCondition(AnimatorConditionMode.IfNot, 0, "IsRunning");
        tRunWalk.hasExitTime = false;
        tRunWalk.duration = 0.12f;

        var tRunIdle = run.AddTransition(idle);
        tRunIdle.AddCondition(AnimatorConditionMode.IfNot, 0, "IsMoving");
        tRunIdle.hasExitTime = false;
        tRunIdle.duration = 0.15f;

        // AnyState action transitions
        var tJump = sm.AddAnyStateTransition(jump);
        tJump.AddCondition(AnimatorConditionMode.If, 0, "Jump");
        tJump.hasExitTime = false;
        tJump.duration = 0.08f;

        var tJumpBack = jump.AddTransition(idle);
        tJumpBack.AddCondition(AnimatorConditionMode.If, 0, "IsGrounded");
        tJumpBack.hasExitTime = true;
        tJumpBack.exitTime = 0.85f;
        tJumpBack.duration = 0.1f;

        var tShoot = sm.AddAnyStateTransition(shoot);
        tShoot.AddCondition(AnimatorConditionMode.If, 0, "Shoot");
        tShoot.hasExitTime = false;
        tShoot.duration = 0.05f;
        var tShootBack = shoot.AddTransition(idle);
        tShootBack.hasExitTime = true;
        tShootBack.exitTime = 0.9f;
        tShootBack.duration = 0.08f;

        var tReload = sm.AddAnyStateTransition(reload);
        tReload.AddCondition(AnimatorConditionMode.If, 0, "Reload");
        tReload.hasExitTime = false;
        tReload.duration = 0.08f;
        var tReloadBack = reload.AddTransition(idle);
        tReloadBack.hasExitTime = true;
        tReloadBack.exitTime = 0.92f;
        tReloadBack.duration = 0.1f;

        var tHit = sm.AddAnyStateTransition(hit);
        tHit.AddCondition(AnimatorConditionMode.If, 0, "Hit");
        tHit.hasExitTime = false;
        tHit.duration = 0.05f;
        var tHitBack = hit.AddTransition(idle);
        tHitBack.hasExitTime = true;
        tHitBack.exitTime = 0.85f;
        tHitBack.duration = 0.1f;

        var tDeath = sm.AddAnyStateTransition(death);
        tDeath.AddCondition(AnimatorConditionMode.If, 0, "Death");
        tDeath.hasExitTime = false;
        tDeath.canTransitionToSelf = false;
        tDeath.duration = 0.1f;

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Selection.activeObject = controller;
        Debug.Log($"Hybrid25DUpgradeTool: Created Animator Controller template at {ControllerPath}. Assign your imported 3D animation clips to each state.");
    }

    [MenuItem("Game/2.5D Upgrade/3. Configure Active Scene Camera & Notification UI")]
    public static void ConfigureActiveSceneNonDestructive()
    {
        Camera cam = Camera.main;
        if (cam != null)
        {
            Undo.RecordObject(cam, "Configure 2.5D Camera Depth");
            cam.nearClipPlane = -15f;
            cam.farClipPlane = 50f;
            EditorUtility.SetDirty(cam);
        }

        GameHUD hud = Object.FindAnyObjectByType<GameHUD>();
        if (hud != null && hud.notificationText == null)
        {
            Canvas canvas = Object.FindAnyObjectByType<Canvas>();
            if (canvas != null)
            {
                GameObject toastObj = new GameObject("NotificationToast");
                toastObj.transform.SetParent(canvas.transform, false);
                RectTransform rt = toastObj.AddComponent<RectTransform>();
                rt.anchorMin = new Vector2(0.5f, 0.82f);
                rt.anchorMax = new Vector2(0.5f, 0.82f);
                rt.pivot = new Vector2(0.5f, 0.5f);
                rt.sizeDelta = new Vector2(680f, 52f);

                TextMeshProUGUI tmp = toastObj.AddComponent<TextMeshProUGUI>();
                tmp.fontSize = 24f;
                tmp.alignment = TextAlignmentOptions.Center;
                tmp.color = new Color(1f, 0.88f, 0.55f, 1f);
                tmp.fontStyle = FontStyles.Bold;
                tmp.raycastTarget = false;
                tmp.text = string.Empty;

                Undo.RecordObject(hud, "Wire Notification Toast");
                hud.notificationText = tmp;
                EditorUtility.SetDirty(hud);
            }
        }

        Debug.Log($"Hybrid25DUpgradeTool: Configured active scene '{SceneManager.GetActiveScene().name}' non-destructively for 2.5D depth & HUD notifications.");
    }
}
