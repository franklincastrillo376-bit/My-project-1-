using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Collider2D))]
public class Interactable : MonoBehaviour
{
    [Tooltip("Glow/outline na laging nakikita habang available ang object")]
    public GameObject highlightObject;
    [Tooltip("'Press E' prompt, lumalabas lang kapag malapit ang player")]
    public GameObject promptObject;
    public bool oneShot = true;
    public UnityEvent onInteract = new UnityEvent();

    public bool Locked { get; set; }

    private bool playerInRange;
    private bool used;
    private Vector3 highlightBaseScale = Vector3.one;

    void Reset()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }

    void Start()
    {
        if (highlightObject != null) highlightBaseScale = highlightObject.transform.localScale;
        RefreshVisuals();
    }

    void Update()
    {
        RefreshVisuals();

        if (Locked || used || !playerInRange) return;
        if (Time.timeScale == 0f) return;
        if (Time.realtimeSinceStartup - DialogueManager.LastDialogueEndTime < 0.2f) return;

        if (GameInput.InteractPressed())
        {
            if (oneShot) used = true;
            onInteract.Invoke();
        }
    }

    private void RefreshVisuals()
    {
        bool available = !Locked && !used;

        if (highlightObject != null)
        {
            highlightObject.SetActive(available);
            if (available)
            {
                float pulse = 1f + 0.08f * Mathf.Sin(Time.unscaledTime * 4f);
                highlightObject.transform.localScale = highlightBaseScale * pulse;
            }
        }

        if (promptObject != null)
        {
            promptObject.SetActive(available && playerInRange);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponentInParent<PlayerMovement>() != null) playerInRange = true;
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.GetComponentInParent<PlayerMovement>() != null) playerInRange = false;
    }
}