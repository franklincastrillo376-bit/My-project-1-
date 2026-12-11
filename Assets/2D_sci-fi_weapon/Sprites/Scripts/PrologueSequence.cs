using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class PrologueSequence : MonoBehaviour
{
    [Header("References")]
    public ScreenFader fader;
    public StoryImagePanel imagePanel;
    public DialogueManager dialogueManager;
    public PlayerMovement player;
    [Tooltip("I-drag dito ang PlayerShoot at WeaponBag para naka-off sa bedroom")]
    public MonoBehaviour[] disabledInPrologue;
    public Interactable doorInteractable;

    [Header("Art")]
    public Sprite sleepingArt;
    public Sprite[] flashbackArts;      // 3-4 school images
    public Sprite wakingArt;
    public Sprite boxOutsideArt;
    public Sprite boxContentsArt;
    public Sprite fileArt;              // may game title

    [Header("Dialogue")]
    public DialogueData afterFlashbackDialogue;
    public DialogueData boxOutsideDialogue;
    public DialogueData boxContentsDialogue;
    public DialogueData fileDialogue;

    [Header("Timing")]
    public float sleepHold = 3f;
    public float flashHold = 0.45f;
    public float wakingHold = 2f;

    [Header("Audio (optional, may placeholder kung walang clip)")]
    public AudioSource sfxSource;
    public AudioClip nightmareClip;
    public AudioClip flashClip;

    [Header("Title Zoom")]
    [Tooltip("Nasaan ang game title sa fileArt (0-1). Halimbawa (0.5, 0.65)")]
    public Vector2 titleZoomPivot = new Vector2(0.5f, 0.65f);
    public float titleZoomScale = 3f;
    public float titleZoomDuration = 2.5f;

    [Header("Next")]
    public string nextScene = "Chapter_1";

    private bool doorTriggered;

    // I-hook sa UnityEvent ng door Interactable
    public void OnDoorInteracted()
    {
        doorTriggered = true;
    }

    IEnumerator Start()
    {
        Time.timeScale = 1f;

        foreach (MonoBehaviour b in disabledInPrologue)
            if (b != null) b.enabled = false;

        SetPlayerActive(false);
        if (doorInteractable != null) doorInteractable.Locked = true;

        // 1. Tulog (nakaitim muna, tapos fade in)
        fader.SetBlack();
        imagePanel.SetSprite(sleepingArt);
        yield return new WaitForSecondsRealtime(0.5f);
        PlayNightmareSfx();
        yield return fader.FadeIn(2f);
        yield return new WaitForSecondsRealtime(sleepHold);

        // 2. Flashback images
        foreach (Sprite s in flashbackArts)
        {
            PlayFlashSfx();
            yield return imagePanel.Flash(s, flashHold);
        }

        // 3. Dialogue sa huli ng mga images
        yield return PlayDialogue(afterFlashbackDialogue);

        // 4. Gising
        yield return imagePanel.Show(wakingArt, 0.6f, false);
        yield return new WaitForSecondsRealtime(wakingHold);
        yield return fader.FadeOut(0.6f);
        imagePanel.HideInstant();
        yield return fader.FadeIn(1f);

        // 5. Bedroom: pwede nang gumalaw, hanggang ma-interact ang pinto
        SetPlayerActive(true);
        if (doorInteractable != null) doorInteractable.Locked = false;
        while (!doorTriggered) yield return null;

        SetPlayerActive(false);
        HorrorAudio2D.PlayDoor();

        // 6. Box sa labas ng pinto, laman ng box, file
        yield return imagePanel.Show(boxOutsideArt, 0.5f);
        yield return PlayDialogue(boxOutsideDialogue);

        yield return imagePanel.Show(boxContentsArt, 0.5f);
        yield return PlayDialogue(boxContentsDialogue);

        yield return imagePanel.Show(fileArt, 0.5f);
        yield return PlayDialogue(fileDialogue);

        // 7. Zoom sa title habang nagfa-fade out
        StartCoroutine(imagePanel.ZoomIn(titleZoomPivot, titleZoomScale, titleZoomDuration));
        yield return fader.FadeOut(titleZoomDuration);
        yield return new WaitForSecondsRealtime(0.4f);

        Time.timeScale = 1f;
        SceneManager.LoadScene(nextScene);
    }

    private IEnumerator PlayDialogue(DialogueData data)
    {
        if (data == null || dialogueManager == null) yield break;

        bool done = false;
        UnityEvent whenDone = new UnityEvent();
        whenDone.AddListener(() => done = true);

        dialogueManager.StartDialogue(data, whenDone);
        while (!done) yield return null; // yield null tuloy kahit timeScale = 0
    }

    private void SetPlayerActive(bool active)
    {
        if (player == null) return;
        player.enabled = active;

        if (!active)
        {
            Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
            if (rb != null) rb.linearVelocity = Vector2.zero;
        }
    }

    // Placeholder sounds hangga't wala pang clips
    private void PlayNightmareSfx()
    {
        if (sfxSource != null && nightmareClip != null) sfxSource.PlayOneShot(nightmareClip);
        else HorrorAudio2D.PlayBossTransform();
    }

    private void PlayFlashSfx()
    {
        if (sfxSource != null && flashClip != null) sfxSource.PlayOneShot(flashClip);
        else HorrorAudio2D.PlayEnemyAttack();
    }
}