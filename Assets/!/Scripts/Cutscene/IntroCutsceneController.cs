using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;

/// <summary>
/// Plays the intro cinematic when the Intro scene starts and loads the
/// gameplay scene when the Timeline ends or the player skips it.
/// </summary>
[RequireComponent(typeof(PlayableDirector))]
public class IntroCutsceneController : MonoBehaviour
{
    [Header("Scene Flow")]
    [SerializeField] private string nextSceneName = "Level";

    [Header("UI")]
    [Tooltip("Full-screen black image with a CanvasGroup, used ONLY for the skip fade. " +
             "Do not animate this one in the Timeline.")]
    [SerializeField] private CanvasGroup skipFadeGroup;
    [Tooltip("Small 'Press SPACE to skip' text.")]
    [SerializeField] private GameObject skipHint;
    [SerializeField] private float showSkipHintAfter = 2f;

    [Header("Skip")]
    [SerializeField] private float skipFadeDuration = 0.75f;

    private PlayableDirector director;
    private bool isLeaving;

    private void Awake()
    {
        director = GetComponent<PlayableDirector>();
        director.playOnAwake = false;
        director.extrapolationMode = DirectorWrapMode.None;
    }

    private void OnEnable()
    {
        director.stopped += OnDirectorStopped;
    }

    private void OnDisable()
    {
        director.stopped -= OnDirectorStopped;
    }

    private void Start()
    {
        Time.timeScale = 1f;
        AudioListener.volume = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        if (skipHint != null)
            skipHint.SetActive(false);

        if (skipFadeGroup != null)
            skipFadeGroup.alpha = 0f;

        director.time = 0;
        director.Play();

        StartCoroutine(ShowSkipHintDelayed());
    }

    private void Update()
    {
        if (isLeaving)
            return;

        Keyboard keyboard = Keyboard.current;
        if (keyboard == null)
            return;

        if (keyboard.spaceKey.wasPressedThisFrame ||
            keyboard.escapeKey.wasPressedThisFrame ||
            keyboard.enterKey.wasPressedThisFrame)
        {
            SkipCutscene();
        }
    }

    /// <summary>Fades out and loads the gameplay scene.</summary>
    public void SkipCutscene()
    {
        if (isLeaving)
            return;

        isLeaving = true;
        StartCoroutine(FadeOutAndLoad());
    }

    /// <summary>
    /// Called by a Signal at the very end of the Timeline
    /// (the Timeline already faded to black at that point).
    /// </summary>
    public void OnCutsceneFinished()
    {
        if (isLeaving)
            return;

        isLeaving = true;
        LoadNextScene();
    }

    private void OnDirectorStopped(PlayableDirector stoppedDirector)
    {
        // Fallback in case no end Signal was placed on the Timeline.
        OnCutsceneFinished();
    }

    private IEnumerator ShowSkipHintDelayed()
    {
        yield return new WaitForSeconds(showSkipHintAfter);

        if (!isLeaving && skipHint != null)
            skipHint.SetActive(true);
    }

    private IEnumerator FadeOutAndLoad()
    {
        if (skipHint != null)
            skipHint.SetActive(false);

        float startAlpha = skipFadeGroup != null ? skipFadeGroup.alpha : 0f;
        float elapsed = 0f;

        while (elapsed < skipFadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / skipFadeDuration);

            if (skipFadeGroup != null)
                skipFadeGroup.alpha = Mathf.Lerp(startAlpha, 1f, t);

            AudioListener.volume = 1f - t;
            yield return null;
        }

        director.Pause();
        LoadNextScene();
    }

    private void LoadNextScene()
    {
        AudioListener.volume = 1f;
        SceneManager.LoadScene(nextSceneName);
    }
}
