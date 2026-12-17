using UnityEngine;

/// <summary>
/// Looping background sound of a scene (e.g. Forest Ambience).
/// Starts at a random point of the clip and fades in smoothly.
/// </summary>
[RequireComponent(typeof(AudioSource))]
public class AmbienceAudio : MonoBehaviour
{
    [SerializeField] private AudioClip ambienceLoop;
    [Range(0f, 1f)] [SerializeField] private float volume = 0.4f;
    [SerializeField] private float fadeInDuration = 2f;

    private AudioSource audioSource;
    private float fadeTimer;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.loop = true;
        audioSource.spatialBlend = 0f;
        audioSource.volume = 0f;
    }

    private void Start()
    {
        if (ambienceLoop == null)
            return;

        audioSource.clip = ambienceLoop;

        // Start at a random point so the ambience sounds different each time.
        audioSource.time = Random.Range(0f, ambienceLoop.length * 0.8f);
        audioSource.Play();
    }

    private void Update()
    {
        if (fadeTimer >= fadeInDuration)
            return;

        fadeTimer += Time.unscaledDeltaTime;
        float fade = fadeInDuration > 0f ? Mathf.Clamp01(fadeTimer / fadeInDuration) : 1f;
        audioSource.volume = volume * fade;
    }
}
