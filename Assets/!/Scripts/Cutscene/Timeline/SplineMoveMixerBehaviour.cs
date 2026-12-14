using UnityEngine;
using UnityEngine.Playables;

/// <summary>
/// Blends all active SplineMoveClips of a track and applies the
/// resulting position and rotation to the bound Transform.
/// </summary>
public class SplineMoveMixerBehaviour : PlayableBehaviour
{
    public bool snapToGround;
    public LayerMask groundLayers;
    public float heightOffset;
    public bool faceMovementDirection;

    private const float RaycastHeight = 50f;

    public override void ProcessFrame(Playable playable, FrameData info, object playerData)
    {
        Transform target = playerData as Transform;
        if (target == null)
            return;

        Vector3 blendedPosition = Vector3.zero;
        Quaternion blendedRotation = target.rotation;
        float totalWeight = 0f;

        int inputCount = playable.GetInputCount();
        for (int i = 0; i < inputCount; i++)
        {
            float weight = playable.GetInputWeight(i);
            if (weight <= 0f)
                continue;

            var input = (ScriptPlayable<SplineMoveBehaviour>)playable.GetInput(i);
            SplineMoveBehaviour clip = input.GetBehaviour();
            if (clip == null || clip.path == null)
                continue;

            double duration = input.GetDuration();
            float clipProgress = duration > 0d
                ? Mathf.Clamp01((float)(input.GetTime() / duration))
                : 0f;

            float splinePosition = clip.GetSplinePosition(clipProgress);

            Vector3 position = clip.path.EvaluatePosition(splinePosition);
            Vector3 tangent = clip.path.EvaluateTangent(splinePosition);

            // Walking backwards along the spline means facing the other way.
            if (clip.endPosition < clip.startPosition)
                tangent = -tangent;

            tangent.y = 0f;
            Quaternion rotation = tangent.sqrMagnitude > 0.0001f
                ? Quaternion.LookRotation(tangent.normalized, Vector3.up)
                : target.rotation;

            blendedPosition += position * weight;
            blendedRotation = totalWeight <= 0f
                ? rotation
                : Quaternion.Slerp(blendedRotation, rotation, weight / (totalWeight + weight));

            totalWeight += weight;
        }

        if (totalWeight <= 0f)
            return;

        blendedPosition /= totalWeight;

        if (snapToGround)
            blendedPosition.y = GetGroundHeight(blendedPosition);

        blendedPosition.y += heightOffset;

        target.position = blendedPosition;

        if (faceMovementDirection)
            target.rotation = blendedRotation;
    }

    private float GetGroundHeight(Vector3 position)
    {
        Vector3 origin = position + Vector3.up * RaycastHeight;

        if (Physics.Raycast(origin, Vector3.down, out RaycastHit hit,
                RaycastHeight * 2f, groundLayers, QueryTriggerInteraction.Ignore))
        {
            return hit.point.y;
        }

        return position.y;
    }
}
