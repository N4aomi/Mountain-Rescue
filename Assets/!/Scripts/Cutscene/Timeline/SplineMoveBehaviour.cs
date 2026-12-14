using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Splines;

/// <summary>Runtime data of a SplineMoveClip.</summary>
[Serializable]
public class SplineMoveBehaviour : PlayableBehaviour
{
    public SplineContainer path;
    public float startPosition;
    public float endPosition = 1f;
    public AnimationCurve easing;

    /// <summary>Returns the normalized spline position for a clip progress value (0-1).</summary>
    public float GetSplinePosition(float clipProgress)
    {
        float eased = easing != null && easing.length > 0
            ? easing.Evaluate(clipProgress)
            : clipProgress;

        return Mathf.Lerp(startPosition, endPosition, eased);
    }
}
