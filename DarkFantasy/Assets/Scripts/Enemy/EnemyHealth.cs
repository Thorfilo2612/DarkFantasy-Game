using UnityEngine;

// Vida del enemigo. Al morir suelta esencia. Los golpes lo aturden
// brevemente (stagger) — salvo los enemigos pesados, que no se inmutan.
public class EnemyHealth : MonoBehaviour, IDamageable
{
    public float max = 60f;
    public int essenceReward = 2;
    public bool canBeStaggered = true;

    float current;
    EnemyAI ai;

    public bool IsDead => current <= 0f;
    public float Fraction => current / max;

    void Awake()
    {
        current = max;
        ai = GetComponent<EnemyAI>();
    }

    public void TakeDamage(float amount, Vector3 hitPoint)
    {
        if (IsDead) return;

        current -= amount;

        if (current <= 0f)
        {
            current = 0f;
            GameManager.Instance.AddEssence(essenceReward);
            ai.OnDeath();
            return;
        }

        ai.OnDamaged(canBeStaggered);
    }

    public void ResetHealth() { current = max; }
}
