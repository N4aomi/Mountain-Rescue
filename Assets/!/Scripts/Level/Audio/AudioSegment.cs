using System;
using UnityEngine;

/// <summary>
/// A part of a longer audio file (for example one grunt inside a long boar recording).
/// </summary>
[Serializable]
public class AudioSegment
{
    public AudioClip clip;

    [Tooltip("Second in the file where the sound starts.")]
    public float startTime;

    [Tooltip("How many seconds to play. 0 = until the end of the file.")]
    public float length;
}

/// <summary>
/// Plays AudioSegments on one AudioSource and fades them out at the end.
/// Call Tick() every frame from the owning component.
/// </summary>
public class SegmentVoice
{
    private readonly AudioSource source;
    private readonly float fadeOutDuration;

    private float segmentEnd;
    private float baseVolume;

    public bool IsPlaying => source != null && source.isPlaying;

    public SegmentVoice(AudioSource source, float fadeOutDuration = 0.2f)
    {
        this.source = source;
        this.fadeOutDuration = fadeOutDuration;
        source.playOnAwake = false;
        source.loop = false;
    }

    public void Play(AudioSegment segment, float volume, float pitch = 1f)
    {
        if (segment == null || segment.clip == null)
            return;

        float clipLength = segment.clip.length;
        float start = Mathf.Clamp(segment.startTime, 0f, Mathf.Max(0f, clipLength - 0.05f));

        segmentEnd = segment.length > 0f
            ? Mathf.Min(start + segment.length, clipLength)
            : clipLength;

        baseVolume = volume;

        source.Stop();
        source.clip = segment.clip;
        source.pitch = pitch;
        source.volume = volume;
        source.time = start;
        source.Play();
    }

    /// <summary>Fades the sound out shortly before the end of the segment.</summary>
    public void Tick()
    {
        if (!IsPlaying)
            return;

        // AudioSource.time only advances while the sound is audible,
        // so this also works while the game is paused.
        float remaining = segmentEnd - source.time;

        if (remaining <= 0f)
        {
            source.Stop();
            return;
        }

        if (remaining < fadeOutDuration)
            source.volume = baseVolume * (remaining / fadeOutDuration);
    }

}
