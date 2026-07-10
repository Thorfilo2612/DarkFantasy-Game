using UnityEngine;

// Contrato común para todo lo que puede recibir daño (jugador, enemigos,
// y en el futuro: objetos destructibles). El combate solo habla con esta
// interfaz — no le importa QUÉ está golpeando.
public interface IDamageable
{
    void TakeDamage(float amount, Vector3 hitPoint);
    bool IsDead { get; }
}
