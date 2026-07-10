using UnityEngine;

// Parpadeo orgánico de luz usando ruido Perlin (nunca se repite igual).
// Vende la fantasía de fuego/energía espectral incluso en el prototipo gris.
[RequireComponent(typeof(Light))]
public class LightFlicker : MonoBehaviour
{
    public float baseIntensity = 2f;
    public float amount = 0.6f;   // cuánto varía la intensidad
    public float speed = 3f;      // qué tan rápido parpadea

    Light lightSource;
    float seed;

    void Awake()
    {
        lightSource = GetComponent<Light>();
        seed = Random.value * 100f; // cada luz parpadea distinto
    }

    void Update()
    {
        float noise = Mathf.PerlinNoise(seed, Time.time * speed);
        lightSource.intensity = baseIntensity + (noise - 0.5f) * 2f * amount;
    }
}
