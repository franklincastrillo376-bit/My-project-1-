using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class DialogueManager : MonoBehaviour
{
    public GameObject panel;
    public TMP_Text speakerText;
    public TMP_Text bodyText;

    [Header("Character Portraits in Dialogue")]
    public Image portraitImage;
    public Sprite tsareenaPortrait;
    public Sprite junePortrait;
    public Sprite maddyPortrait;
    public Sprite maddyGhoulPortrait;

    [System.Serializable]
    public class SpeakerPortrait
    {
        public string speakerName;
        public Sprite portrait;
    }

    public SpeakerPortrait[] extraPortraits;

    [Tooltip("Optional unscaled typewriter speed (0 = show full line immediately).")]
    [SerializeField] private float charsPerSecond = 0f;

    public static float LastDialogueEndTime { get; private set; } = -10f;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        LastDialogueEndTime = -10f;
    }

    private DialogueData currentData;
    private UnityEvent onFinished;
    private int currentIndex;
    private bool isPlaying;
    private int startedFrame = -1;
    private float revealTimer;
    private int visibleChars;
    private string fullLineText = string.Empty;

    void Awake()
    {
        if (panel != null && !isPlaying)
        {
            panel.SetActive(false);
        }
    }

    public void StartDialogue(DialogueData data, UnityEvent whenDone)
    {
        if (data == null || data.lines == null || data.lines.Length == 0)
        {
            if (panel != null) panel.SetActive(false);
            Time.timeScale = 1f;
            whenDone?.Invoke();
            return;
        }

        currentData = data;
        onFinished = whenDone;
        currentIndex = 0;
        isPlaying = true;
        startedFrame = Time.frameCount;

        if (panel != null) panel.SetActive(true);
        Time.timeScale = 0f;

        ShowCurrentLine();
    }

    void Update()
    {
        if (!isPlaying) return;

        if (charsPerSecond > 0f && bodyText != null && visibleChars < fullLineText.Length)
        {
            revealTimer += Time.unscaledDeltaTime * charsPerSecond;
            int nextChars = Mathf.Min(fullLineText.Length, Mathf.FloorToInt(revealTimer));
            if (nextChars != visibleChars)
            {
                visibleChars = nextChars;
                bodyText.text = fullLineText.Substring(0, visibleChars);
            }
        }

        if (Time.frameCount == startedFrame) return;

        if (GameInput.ConfirmPressed())
        {
            HorrorAudio2D.PlayDialogueBlip();
            if (charsPerSecond > 0f && visibleChars < fullLineText.Length)
            {
                visibleChars = fullLineText.Length;
                if (bodyText != null) bodyText.text = fullLineText;
                return;
            }

            currentIndex++;
            if (currentIndex >= currentData.lines.Length)
            {
                EndDialogue();
            }
            else
            {
                ShowCurrentLine();
            }
        }
    }

    private void ShowCurrentLine()
    {
        DialogueLine line = currentData.lines[currentIndex];
        string speaker = line != null ? (line.speaker ?? string.Empty) : string.Empty;
        fullLineText = line != null ? (line.text ?? string.Empty) : string.Empty;

        if (speakerText != null)
        {
            speakerText.text = speaker;
        }

        UpdatePortrait(speaker);

        if (bodyText != null)
        {
            if (charsPerSecond > 0f)
            {
                revealTimer = 0f;
                visibleChars = 0;
                bodyText.text = string.Empty;
            }
            else
            {
                visibleChars = fullLineText.Length;
                bodyText.text = fullLineText;
            }
        }
    }

    private void UpdatePortrait(string speaker)
    {
        if (portraitImage == null) return;

        string upper = speaker.Trim().ToUpperInvariant();
        Sprite chosen = null;

        if (upper.Contains("TSAREENA")) chosen = tsareenaPortrait;
        else if (upper.Contains("JUNE")) chosen = junePortrait;
        else if (upper.Contains("MADDY"))
        {
            bool isPost = currentData != null && currentData.name.Contains("Post");
            chosen = isPost && maddyGhoulPortrait != null ? maddyGhoulPortrait : maddyPortrait;
        }
        if (chosen == null && extraPortraits != null)
        {
            foreach (SpeakerPortrait sp in extraPortraits)
            {
                if (!string.IsNullOrEmpty(sp.speakerName) &&
                    upper.Contains(sp.speakerName.ToUpperInvariant()))
                {
                    chosen = sp.portrait;
                    break;
                }
            }
        }
        if (chosen != null)
        {
            portraitImage.gameObject.SetActive(true);
            portraitImage.sprite = chosen;
            portraitImage.preserveAspect = true;
        }
        else
        {
            portraitImage.gameObject.SetActive(false);
        }
    }

    private void EndDialogue()
    {
        isPlaying = false;
        currentData = null;
        LastDialogueEndTime = Time.realtimeSinceStartup;

        if (panel != null) panel.SetActive(false);
        Time.timeScale = 1f;

        UnityEvent callback = onFinished;
        onFinished = null;
        callback?.Invoke();
    }
}
