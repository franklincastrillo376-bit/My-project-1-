using System.Collections.Generic;
using UnityEngine;

public class EncounterManager : MonoBehaviour
{
    public List<MinionHealth> preBossMinions = new List<MinionHealth>();
    public DialogueTrigger preBossDialogueTrigger;
    public BossFormController bossForm;
    public BossHealth bossHealth;
    public string bossName = "Prof. June";

    [Header("Progress Bar Tracking")]
    public Transform playerTransform;
    public float startX = -8f;
    public float bossTriggerX = 44f;

    private int totalPreMinions;
    private bool unlockedBossTrigger;

    public string CurrentObjectiveText { get; private set; } = "Defeat the Infected";
    public float ProgressToBoss { get; private set; }
    public bool IsInBossFight => bossForm != null && bossForm.IsBossFighting;

    void Start()
    {
        totalPreMinions = preBossMinions.Count;

        if (playerTransform == null)
        {
            GameObject playerObj = GameObject.FindWithTag("Player");
            if (playerObj != null) playerTransform = playerObj.transform;
        }

        if (preBossDialogueTrigger != null && totalPreMinions > 0)
        {
            preBossDialogueTrigger.enabled = false;
            Collider2D col = preBossDialogueTrigger.GetComponent<Collider2D>();
            if (col != null) col.enabled = false;
        }

        UpdateObjective();
    }

    void Update()
    {
        UpdateObjective();
    }

    private void UpdateObjective()
    {
        int alive = 0;
        for (int i = 0; i < preBossMinions.Count; i++)
        {
            if (preBossMinions[i] != null && preBossMinions[i].health > 0)
            {
                alive++;
            }
        }

        int cleared = totalPreMinions - alive;
        float distProgress = 0f;
        if (playerTransform != null && Mathf.Abs(bossTriggerX - startX) > 0.1f)
        {
            distProgress = Mathf.Clamp01(Mathf.InverseLerp(startX, bossTriggerX, playerTransform.position.x));
        }

        float minionProgress = totalPreMinions > 0 ? (float)cleared / totalPreMinions : 1f;
        ProgressToBoss = Mathf.Clamp01(distProgress * 0.65f + minionProgress * 0.35f);

        if (!unlockedBossTrigger)
        {
            if (alive > 0)
            {
                CurrentObjectiveText = $"Clear the Path ({cleared} / {totalPreMinions} Infected)";
                return;
            }

            unlockedBossTrigger = true;
            if (preBossDialogueTrigger != null)
            {
                preBossDialogueTrigger.enabled = true;
                Collider2D col = preBossDialogueTrigger.GetComponent<Collider2D>();
                if (col != null) col.enabled = true;
            }
        }

        if (bossHealth != null && bossHealth.CurrentHealth <= 0)
        {
            CurrentObjectiveText = $"{bossName} Defeated!";
            ProgressToBoss = 1f;
        }
        else if (bossForm != null && bossForm.IsBossFighting)
        {
            CurrentObjectiveText = $"Defeat {bossName}";
            ProgressToBoss = 1f;
        }
        else
        {
            CurrentObjectiveText = $"Advance to {bossName}";
        }
    }
}
