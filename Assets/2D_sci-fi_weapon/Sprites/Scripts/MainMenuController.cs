using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    public string firstScene = "Prologue";
    public float fadeTime = 1f;

    private bool loading;

    public void OnPlay()
    {
        if (loading) return;
        loading = true;
        StartCoroutine(PlayRoutine());
    }

    public void OnExit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private IEnumerator PlayRoutine()
    {
        if (ScreenFader.Instance != null)
            yield return ScreenFader.Instance.FadeOut(fadeTime);

        Time.timeScale = 1f;
        SceneManager.LoadScene(firstScene);
    }
}