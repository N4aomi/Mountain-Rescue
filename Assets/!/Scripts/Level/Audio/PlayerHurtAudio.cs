using UnityEngine;

/// <summary>
/// Plays a hit sound when the player takes damage.
/// </summary>
[RequireComponent(typeof(AudioSource))]
public class PlayerHurtAudio : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerHealth playerHealth;

    [Header("Sound")]
    [Tooltip("Impact sound, e.g. Damage Hit.")]
    [SerializeField] private AudioClip hitClip;
    [SerializeField] private float volume = 1f;
    [Tooltip("Minimum time between two hit sounds.")]
    [SerializeField] private float cooldown = 0.3f;

    private AudioSource audioSource;
    private float nextAllowedTime;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();

        if (playerHealth == null)
            playerHealth = GetComponent<PlayerHealth>();
    }

    private void OnEnable()
    {
        if (playerHealth != null)
            playerHealth.Damaged += OnDamaged;
    }

    private void OnDisable()
    {
        if (playerHealth != null)
            playerHealth.Damaged -= OnDamaged;
    }

    private void OnDamaged(float amount)
    {
        // The game is paused on death (timeScale = 0), so use unscaled time.
        if (hitClip == null || Time.unscaledTime < nextAllowedTime)
            return;

        nextAllowedTime = Time.unscaledTime + cooldown;
        audioSource.PlayOneShot(hitClip, volume);
    }
}
