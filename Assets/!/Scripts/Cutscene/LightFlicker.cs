using UnityEngine;

/// <summary>
/// Makes a light (campfire, lantern, headlamp) flicker using Perlin noise.
/// </summary>
[RequireComponent(typeof(Light))]
public class LightFlicker : MonoBehaviour
{
    [SerializeField] private float minIntensity = 1.5f;
    [SerializeField] private float maxIntensity = 2.5f;
    [SerializeField] private float flickerSpeed = 3f;

    private Light targetLight;
    private float noiseOffset;

    private void Awake()
    {
        targetLight = GetComponent<Light>();
        noiseOffset = Random.Range(0f, 100f);
    }

    private void Update()
    {
        float noise = Mathf.PerlinNoise(noiseOffset, Time.time * flickerSpeed);
        targetLight.intensity = Mathf.Lerp(minIntensity, maxIntensity, noise);
    }
}
