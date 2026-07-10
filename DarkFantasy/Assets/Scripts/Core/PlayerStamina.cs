using UnityEngine;

// Sistema de estamina estilo soulslike: atacar y sprintar consumen,
// regenera tras una pausa. Si llegas a 0 sprintando quedas "exhausto"
// y no puedes volver a sprintar hasta recuperar un mínimo (castigo por
// administrar mal el recurso — de aquí nace la tensión del combate).
public class PlayerStamina : MonoBehaviour
{
    [Header("Valores")]
    public float max = 100f;
    public float sprintDrainPerSecond = 14f;
    public float regenPerSecond = 26f;
    public float regenDelay = 0.9f;          // pausa antes de regenerar

    float current;
    float lastSpendTime;
    bool exhausted;

    public float Current => current;
    public float Fraction => current / max;
    public bool CanSprint => !exhausted && current > 0f;

    void Awake() { current = max; }

    void Update()
    {
        if (Time.time - lastSpendTime >= regenDelay && current < max)
        {
            current = Mathf.Min(max, current + regenPerSecond * Time.deltaTime);
            if (exhausted && current >= max * 0.3f) exhausted = false;
        }
    }

    // Para costos puntuales (ataques). Devuelve false si no alcanza.
    public bool TryConsume(float amount)
    {
        if (current < amount) return false;
        current -= amount;
        lastSpendTime = Time.time;
        return true;
    }

    // Drenaje continuo del sprint.
    public void ConsumeSprint(float deltaTime)
    {
        current -= sprintDrainPerSecond * deltaTime;
        lastSpendTime = Time.time;
        if (current <= 0f) { current = 0f; exhausted = true; }
    }

    public void RestoreFull() { current = max; exhausted = false; }
}
