using UnityEngine;
using UnityEngine.Rendering.Universal;

// Makes the campfire's light and flame waver.
public class Flicker : MonoBehaviour
{
    public Light2D fireLight;
    public Transform flame;
    public float strength = 0.25f;
    public float speed = 6f;

    float baseIntensity;
    Vector3 baseScale;

    void Awake()
    {
        baseIntensity = fireLight.intensity;
        baseScale = flame.localScale;
    }

    void Update()
    {
        float wobble = Mathf.PerlinNoise(Time.time * speed, 0f) * 2 - 1; // -1 to 1
        fireLight.intensity = baseIntensity * (1 + wobble * strength);
        flame.localScale = baseScale * (1 + wobble * strength);
    }
}
