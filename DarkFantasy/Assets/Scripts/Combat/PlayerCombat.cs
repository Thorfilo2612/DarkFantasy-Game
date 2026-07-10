using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Ataque melee del jugador con tres fases (anticipación → golpe → recuperación).
// El golpe detecta enemigos con una esfera frente a la cámara.
// Al conectar: hitstop (congela el tiempo un instante) + kick de cámara.
// Esas dos cosas son el 80% de que un golpe "se sienta" bien.
public class PlayerCombat : MonoBehaviour
{
    [Header("Timing (segundos)")]
    public float windupTime = 0.32f;    // anticipación antes del golpe
    public float recoveryTime = 0.45f;  // no puedes atacar de nuevo hasta recuperar

    [Header("Alcance")]
    public float range = 2.3f;
    public float hitRadius = 1.0f;

    [Header("Costo y feedback")]
    public float staminaCost = 22f;
    public float hitstopDuration = 0.06f;
    public float cameraKick = 1.6f;

    public enum Phase { Ready, Windup, Recovery }
    public Phase Current { get; private set; } = Phase.Ready;

    Camera cam;
    PlayerStamina stamina;
    PlayerStats stats;
    FirstPersonController fpc;

    void Awake()
    {
        cam = GetComponentInChildren<Camera>();
        stamina = GetComponent<PlayerStamina>();
        stats = GetComponent<PlayerStats>();
        fpc = GetComponent<FirstPersonController>();
    }

    void Update()
    {
        if (GameManager.Instance.PlayerDead) return;

        if (Current == Phase.Ready && Input.GetMouseButtonDown(0))
        {
            // Sin estamina no hay ataque: administrar el recurso ES el combate.
            if (stamina.TryConsume(staminaCost))
                StartCoroutine(AttackRoutine());
        }
    }

    IEnumerator AttackRoutine()
    {
        Current = Phase.Windup;
        yield return new WaitForSeconds(windupTime);

        DoHit();

        Current = Phase.Recovery;
        yield return new WaitForSeconds(recoveryTime);
        Current = Phase.Ready;
    }

    void DoHit()
    {
        Vector3 center = cam.transform.position + cam.transform.forward * (range * 0.65f);
        bool hitSomething = false;
        var alreadyHit = new HashSet<IDamageable>();

        foreach (var col in Physics.OverlapSphere(center, hitRadius))
        {
            // No golpearse a sí mismo
            if (col.GetComponentInParent<FirstPersonController>() != null) continue;

            var target = col.GetComponentInParent<IDamageable>();
            if (target == null || target.IsDead || alreadyHit.Contains(target)) continue;

            alreadyHit.Add(target);
            target.TakeDamage(stats.CurrentDamage, col.ClosestPoint(cam.transform.position));
            hitSomething = true;
        }

        if (hitSomething)
        {
            fpc.AddKick(cameraKick);
            StartCoroutine(HitStop());
        }
    }

    IEnumerator HitStop()
    {
        Time.timeScale = 0.05f;
        yield return new WaitForSecondsRealtime(hitstopDuration);
        Time.timeScale = 1f;
    }
}
