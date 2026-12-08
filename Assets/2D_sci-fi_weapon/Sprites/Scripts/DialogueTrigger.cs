using UnityEngine;
using UnityEngine.Events;

public class DialogueTrigger : MonoBehaviour
{
    public DialogueData dialogue;
    public DialogueManager manager;
    public UnityEvent onDialogueFinished = new UnityEvent();

    private bool hasPlayed;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Play();
        }
    }

    public void Play()
    {
        if (hasPlayed) return;
        hasPlayed = true;

        if (manager == null)
        {
            Debug.LogWarning("DialogueTrigger: manager is not assigned.", this);
            onDialogueFinished?.Invoke();
            return;
        }

        if (dialogue == null)
        {
            Debug.LogWarning("DialogueTrigger: dialogue is not assigned.", this);
            onDialogueFinished?.Invoke();
            return;
        }

        manager.StartDialogue(dialogue, onDialogueFinished);
    }
}
