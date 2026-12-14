using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Splines;
using UnityEngine.Timeline;

/// <summary>
/// One movement segment: moves from startPosition to endPosition
/// (normalized 0-1) along a spline during the clip's duration.
/// </summary>
[Serializable]
public class SplineMoveClip : PlayableAsset, ITimelineClipAsset
{
    public ExposedReference<SplineContainer> path;

    [Range(0f, 1f)] public float startPosition = 0f;
    [Range(0f, 1f)] public float endPosition = 1f;

    [Tooltip("Maps clip progress (x) to path progress (y). Use ease-in/out for natural starts and stops.")]
    public AnimationCurve easing = AnimationCurve.Linear(0f, 0f, 1f, 1f);

    public ClipCaps clipCaps => ClipCaps.Blending;

    public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
    {
        var playable = ScriptPlayable<SplineMoveBehaviour>.Create(graph);
        SplineMoveBehaviour behaviour = playable.GetBehaviour();
        behaviour.path = path.Resolve(graph.GetResolver());
        behaviour.startPosition = startPosition;
        behaviour.endPosition = endPosition;
        behaviour.easing = easing;
        return playable;
    }
}
