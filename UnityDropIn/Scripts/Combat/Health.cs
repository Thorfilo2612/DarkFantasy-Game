using UnityEngine;

// Vida del jugador. No regenera sola (estilo souls): solo cura el santuario.
public class Health : MonoBehaviour, IDamageable
{
    public float max = 100f;

    float current;

    public float Current => current;
    public float Fraction => current / max;
    public bool IsDead => current <= 0f;

    // El HUD se suscribe para el flash rojo de daño.
    public event System.Action<float> OnDamaged;

    void Awake() { current = max; }

    public void TakeDamage(float amount, Vector3 hitPoint)
    {
        if (IsDead || GameManager.Instance.PlayerDead) return;

        current -= amount;
        OnDamaged?.Invoke(amount);

        if (current <= 0f)
        {
            current = 0f;
            GameManager.Instance.OnPlayerDeath();
        }
    }

    public void RestoreFull() { current = max; }
}
