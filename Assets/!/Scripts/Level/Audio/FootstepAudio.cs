using UnityEngine;

/// <summary>
/// Plays a looping footstep sound while the object moves and fades it out when it stops.
/// The faster the object moves, the higher the pitch (= faster steps),
/// so walking, running and sprinting sound different with only one clip.
/// Works for the player (Rigidbody) and the hikers (NavMeshAgent),
/// because it only measures how fast the object moves over the ground.
/// </summary>
[RequireComponent(typeof(AudioSource))]
public class FootstepAudio : MonoBehaviour
{
    [Header("Clip")]
    [Tooltip("Looping footstep sound, e.g. RunningForest.")]
    [SerializeField] private AudioClip footstepLoop;

    [Header("Speed")]
    [Tooltip("Below this speed the object counts as standing still.")]
    [SerializeField] private float minMoveSpeed = 1f;
    [Tooltip("Speed at which the loop plays with Slow Pitch (walking).")]
    [SerializeField] private float slowSpeed = 10f;
    [Tooltip("Speed at which the loop plays with Fast Pitch (sprinting).")]
    [SerializeField] private float fastSpeed = 20f;

    [Header("Sound")]
    [SerializeField] private float volume = 0.8f;
    [SerializeField] private float slowPitch = 0.8f;
    [SerializeField] private float fastPitch = 1.2f;
    [Tooltip("How fast the sound fades in and out (seconds).")]
    [SerializeField] private float fadeDuration = 0.2f;

    [Header("Optional")]
    [Tooltip("Only for the player: no steps while jumping.")]
    [SerializeField] private PlayerLocomotion playerLocomotion;

    private AudioSource audioSource;
    private Vector3 lastPosition;
    private float smoothedSpeed;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.loop = true;
        audioSource.clip = footstepLoop;
        audioSource.volume = 0f;
    }

    private void Start()
    {
        lastPosition = transform.position;

        if (footstepLoop == null)
            return;

        // Start at a random point so several characters do not sound identical.
        audioSource.time = Random.Range(0f, footstepLoop.length * 0.9f);
        audioSource.Play();
    }

    private void Update()
    {
        float deltaTime = Time.deltaTime;

        // Game is paused (timeScale = 0).
        if (deltaTime <= 0f || footstepLoop == null)
            return;

        Vector3 movement = transform.position - lastPosition;
        movement.y = 0f;
        lastPosition = transform.position;

        float rawSpeed = movement.magnitude / deltaTime;

        // Physics objects do not move every frame, so smooth the speed.
        smoothedSpeed = Mathf.Lerp(smoothedSpeed, rawSpeed, 1f - Mathf.Exp(-10f * deltaTime));

        bool isInAir = playerLocomotion != null && !playerLocomotion.isGrounded;
        bool isMoving = smoothedSpeed >= minMoveSpeed && !isInAir;

        float targetVolume = isMoving ? volume : 0f;
        float fadeStep = fadeDuration > 0f ? volume * deltaTime / fadeDuration : 1f;
        audioSource.volume = Mathf.MoveTowards(audioSource.volume, targetVolume, fadeStep);

        if (isMoving)
        {
            float t = Mathf.InverseLerp(slowSpeed, fastSpeed, smoothedSpeed);
            audioSource.pitch = Mathf.Lerp(slowPitch, fastPitch, t);
        }
    }
}
