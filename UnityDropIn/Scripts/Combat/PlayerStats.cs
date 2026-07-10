using UnityEngine;

// Progresión RPG mínima de la Fase 1: UN solo stat (daño) que sube
// gastando esencia en el santuario. El costo escala con cada nivel.
public class PlayerStats : MonoBehaviour
{
    public float baseDamage = 20f;
    public float damagePerLevel = 6f;
    public int damageLevel = 1;

    public float CurrentDamage => baseDamage + damagePerLevel * (damageLevel - 1);
    public int NextUpgradeCost => 4 + (damageLevel - 1) * 3;

    public bool TryUpgrade()
    {
        if (!GameManager.Instance.SpendEssence(NextUpgradeCost)) return false;
        damageLevel++;
        return true;
    }
}
