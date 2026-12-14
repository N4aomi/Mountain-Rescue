using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

/// <summary>
/// Custom Timeline track that moves a Transform along a Spline.
/// Bind the root object of a character (not the object with the Animator).
/// </summary>
[TrackColor(0.95f, 0.55f, 0.15f)]
[TrackClipType(typeof(SplineMoveClip))]
[TrackBindingType(typeof(Transform))]
public class SplineMoveTrack : TrackAsset
{
    [Tooltip("Place the object on the ground below the spline (Terrain or mesh colliders).")]
    public bool snapToGround = true;

    [Tooltip("Layers that count as ground for snapping.")]
    public LayerMask groundLayers = ~0;

    [Tooltip("Extra height above the ground or spline.")]
    public float heightOffset = 0f;

    [Tooltip("Rotate the object so it faces its movement direction.")]
    public bool faceMovementDirection = true;

    public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
    {
        var mixer = ScriptPlayable<SplineMoveMixerBehaviour>.Create(graph, inputCount);
        SplineMoveMixerBehaviour behaviour = mixer.GetBehaviour();
        behaviour.snapToGround = snapToGround;
        behaviour.groundLayers = groundLayers;
        behaviour.heightOffset = heightOffset;
        behaviour.faceMovementDirection = faceMovementDirection;
        return mixer;
    }

    public override void GatherProperties(PlayableDirector director, IPropertyCollector driver)
    {
#if UNITY_EDITOR
        // Lets Timeline restore the original transform after previewing in the editor.
        Transform target = director.GetGenericBinding(this) as Transform;
        if (target != null)
        {
            GameObject go = target.gameObject;
            driver.AddFromName<Transform>(go, "m_LocalPosition.x");
            driver.AddFromName<Transform>(go, "m_LocalPosition.y");
            driver.AddFromName<Transform>(go, "m_LocalPosition.z");
            driver.AddFromName<Transform>(go, "m_LocalRotation.x");
            driver.AddFromName<Transform>(go, "m_LocalRotation.y");
            driver.AddFromName<Transform>(go, "m_LocalRotation.z");
            driver.AddFromName<Transform>(go, "m_LocalRotation.w");
        }
#endif
        base.GatherProperties(director, driver);
    }
}
