using UnityEditor;
using UnityEngine;

public static class DialogueAssetCreator
{
    private const string DialogueFolder = "Assets/Dialogue";

    [MenuItem("Game/Create Chapter 2 and 3 Dialogue Assets")]
    public static void CreateDialogueAssets()
    {
        EnsureDialogueFolder();

        int createdCount = 0;
        int skippedCount = 0;

        CreateOrSkip(
            "Ch2_June_Pre",
            new DialogueLine[]
            {
                Line("", "[The lobby lights flicker. June stands under the dead chandelier, smiling, and slowly steps forward.]"),
                Line("JUNE", "Tsareena. Always such a late arrival. Come closer, dear. We don't want to be rude."),
                Line("TSAREENA", "Stay back. I don't remember you, but I don't like the way you're looking at me."),
                Line("JUNE", "You never did. That's why you were always so much fun to correct."),
                Line("TSAREENA", "What did you do to me?"),
                Line("JUNE", "Nothing you didn't owe me. Grades aren't free, you know. Neither is silence. Everyone in this building learned that eventually."),
                Line("TSAREENA", "[gripping her weapon] Every word you say makes me want to be sick."),
                Line("JUNE", "And yet you're still listening. Class is in session, dear.")
            },
            ref createdCount,
            ref skippedCount
        );

        CreateOrSkip(
            "Ch2_June_Post",
            new DialogueLine[]
            {
                Line("JUNE", "[on her knees, smile cracking] You think you were the only victim in this school? You were just the only one who made it... loud.")
            },
            ref createdCount,
            ref skippedCount
        );

        CreateOrSkip(
            "Ch3_Maddy_Pre",
            new DialogueLine[]
            {
                Line("", "[Maddy's ghoul rises behind the teacher's desk, arms crossed, tapping a clipboard.]"),
                Line("MADDY", "You're late. And you're sitting in the wrong seat. That's my seating chart."),
                Line("TSAREENA", "This was my desk. These were my things."),
                Line("MADDY", "Everything in this room was supposed to follow my rules. Everyone listened to me. Except you."),
                Line("TSAREENA", "Who are you?"),
                Line("MADDY", "Your class representative. The one you humiliated when I asked for one tiny favor. One! And you said no, like you were better than me."),
                Line("TSAREENA", "Whatever I said, it can't be worth what you've become."),
                Line("MADDY", "It was worth everything to me. You can't just say no to me, Tsareena!")
            },
            ref createdCount,
            ref skippedCount
        );

        CreateOrSkip(
            "Ch3_Maddy_Post",
            new DialogueLine[]
            {
                // TODO: my script ends here, I will finish the line myself
                Line("MADDY", "[gasping, crumbling] All I wanted was to be listened to... and you... you stopped everyone from")
            },
            ref createdCount,
            ref skippedCount
        );

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log($"DialogueAssetCreator: Created {createdCount} asset(s), skipped {skippedCount} existing asset(s) in {DialogueFolder}.");
    }

    private static void EnsureDialogueFolder()
    {
        if (!AssetDatabase.IsValidFolder(DialogueFolder))
        {
            AssetDatabase.CreateFolder("Assets", "Dialogue");
        }
    }

    private static void CreateOrSkip(string assetName, DialogueLine[] lines, ref int createdCount, ref int skippedCount)
    {
        string assetPath = $"{DialogueFolder}/{assetName}.asset";
        DialogueData existing = AssetDatabase.LoadAssetAtPath<DialogueData>(assetPath);
        if (existing != null)
        {
            skippedCount++;
            return;
        }

        DialogueData asset = ScriptableObject.CreateInstance<DialogueData>();
        asset.lines = lines;
        AssetDatabase.CreateAsset(asset, assetPath);
        createdCount++;
    }

    private static DialogueLine Line(string speaker, string text)
    {
        return new DialogueLine
        {
            speaker = speaker,
            text = text
        };
    }
}
