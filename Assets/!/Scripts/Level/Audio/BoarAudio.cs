using UnityEngine;

/// <summary>
/// Sounds of the wild boar: random grunts while patrolling,
/// a scream when it starts chasing the player and a sound for each attack.
/// Grunts are short parts (AudioSegments) of one long recording.
/// </summary>
[RequireComponent(typeof(AudioSource))]
public class BoarAudio : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private BoarAI boarAI;

    [Header("Sounds")]
    [SerializeField] private AudioSegment[] idleGrunts;
    [SerializeField] private AudioSegment[] chaseGrunts;
    [SerializeField] private AudioSegment chaseStartSound;
    [SerializeField] private AudioSegment[] attackSounds;

    [Header("Idle Grunts")]
    [SerializeField] private float idleMinInterval = 5f;
    [SerializeField] private float idleMaxInterval = 10f;
    [SerializeField] private float idleVolume = 0.7f;

    [Header("Chase Grunts")]
    [SerializeField] private float chaseMinInterval = 1.5f;
    [SerializeField] private float chaseMaxInterval = 3f;
    [SerializeField] private float chaseVolume = 1f;

    [Header("Attack")]
    [SerializeField] private float attackVolume = 1f;

    private SegmentVoice voice;
    private float gruntTimer;
    private bool wasChasing;

    private void Awake()
    {
        voice = new SegmentVoice(GetComponent<AudioSource>());

        if (boarAI == null)
            boarAI = GetComponent<BoarAI>();
    }

    private void OnEnable()
    {
        if (boarAI != null)
            boarAI.AttackStarted += OnAttackStarted;
    }

    private void OnDisable()
    {
        if (boarAI != null)
            boarAI.AttackStarted -= OnAttackStarted;
    }

    private void Start()
    {
        // Do not grunt immediately when the level starts.
        gruntTimer = Random.Range(idleMinInterval, idleMaxInterval);
    }

    private void Update()
    {
        voice.Tick();

        if (boarAI == null || Time.deltaTime <= 0f)
            return;

        bool isChasing = boarAI.IsChasing;

        // Scream once when the chase begins.
        if (isChasing && !wasChasing)
        {
            Play(chaseStartSound, chaseVolume);
            gruntTimer = Random.Range(chaseMinInterval, chaseMaxInterval);
        }

        wasChasing = isChasing;

        gruntTimer -= Time.deltaTime;

        // Wait until the current sound is finished.
        if (gruntTimer > 0f || voice.IsPlaying)
            return;

        if (isChasing)
        {
            PlayRandom(chaseGrunts, chaseVolume);
            gruntTimer = Random.Range(chaseMinInterval, chaseMaxInterval);
        }
        else
        {
            PlayRandom(idleGrunts, idleVolume);
            gruntTimer = Random.Range(idleMinInterval, idleMaxInterval);
        }
    }

    private void OnAttackStarted()
    {
        PlayRandom(attackSounds, attackVolume);
    }

    private void PlayRandom(AudioSegment[] segments, float volume)
    {
        if (segments == null || segments.Length == 0)
            return;

        Play(segments[Random.Range(0, segments.Length)], volume);
    }

    private void Play(AudioSegment segment, float volume)
    {
        voice.Play(segment, volume, Random.Range(0.92f, 1.08f));
    }
}
