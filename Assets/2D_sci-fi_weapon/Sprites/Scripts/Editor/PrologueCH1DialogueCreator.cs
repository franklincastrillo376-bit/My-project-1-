using UnityEditor;
using UnityEngine;

public static class PrologueCh1DialogueCreator
{
    private const string DialogueFolder = "Assets/Dialogue";

    [MenuItem("Game/Create Prologue and Chapter 1 Dialogue Assets")]
    public static void CreateDialogueAssets()
    {
        EnsureDialogueFolder();

        int created = 0;
        int skipped = 0;

        // ---------- PROLOGUE ----------
        CreateOrSkip("Prologue_AfterFlashback", new DialogueLine[]
        {
            Line("TSAREENA", "What is this? I feel like i've seen these places before.")
        }, ref created, ref skipped);

        CreateOrSkip("Prologue_BoxOutside", new DialogueLine[]
        {
            Line("TSAREENA", "A box, from who?"),
        }, ref created, ref skipped);

        CreateOrSkip("Prologue_BoxContents", new DialogueLine[]
        {
            Line("TSAREENA", "Oh, This is my old stuff."),
            Line("TSAREENA", "What is this? have i seen this before?"),
        }, ref created, ref skipped);

        CreateOrSkip("Prologue_File", new DialogueLine[]
        {
            Line("TSAREENA", "A file?."),
            Line("TSAREENA", "This seems familiar."),
            Line("TSAREENA", "its missing alot of details, i wonder what this file means."),
            Line("TSAREENA", "DeadWood Institute? huh, i'll check it out."),
        }, ref created, ref skipped);

        // ---------- CHAPTER 1 ----------
        CreateOrSkip("Ch1_Summer_Pre", new DialogueLine[]
        {
            Line("", "A ghoul appears infront of the school."),
            Line("SUMMER", "I tried to stop you, i really did."),
            Line("TSAREENA", "Who are you?."),
            Line("SUMMER", "You have cursed us all."),
            Line("SUMMER", "Do you remember the screams?"),
            Line("TSAREENA", "What? i dont remember anything."),
            Line("SUMMER", "I'll make you remember"),
        }, ref created, ref skipped);

        CreateOrSkip("Ch1_Summer_Post", new DialogueLine[]
        {
            Line("SUMMER", "The school calls your name. If you want answers, then go."),
        }, ref created, ref skipped);

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log($"PrologueCh1DialogueCreator: Created {created}, skipped {skipped} existing in {DialogueFolder}.");
    }

    private static void EnsureDialogueFolder()
    {
        if (!AssetDatabase.IsValidFolder(DialogueFolder))
            AssetDatabase.CreateFolder("Assets", "Dialogue");
    }

    private static void CreateOrSkip(string assetName, DialogueLine[] lines, ref int created, ref int skipped)
    {
        string path = $"{DialogueFolder}/{assetName}.asset";
        if (AssetDatabase.LoadAssetAtPath<DialogueData>(path) != null)
        {
            skipped++;
            return;
        }

        DialogueData asset = ScriptableObject.CreateInstance<DialogueData>();
        asset.lines = lines;
        AssetDatabase.CreateAsset(asset, path);
        created++;
    }

    private static DialogueLine Line(string speaker, string text)
    {
        return new DialogueLine { speaker = speaker, text = text };
    }
}