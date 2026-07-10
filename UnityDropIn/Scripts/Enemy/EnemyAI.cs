using System.Collections;
using UnityEngine;

// IA de enemigo con máquina de estados (FSM):
// Idle → Patrol → Chase → Windup (telegraph) → Strike → Recover.
// Usa CharacterController para moverse (se desliza solo contra paredes,
// suficiente para el prototipo gris — en Fase 2+ migraremos a NavMesh).
//
// Diseño clave: el ataque tiene una ANTICIPACIÓN visible (el cuerpo se
// tiñe de rojo durante el windup). Si el jugador retrocede a tiempo,
// esquiva. Eso convierte cada encuentro en un duelo de espaciado.
[RequireComponent(typeof(CharacterController))]
public class EnemyAI : MonoBehaviour
{
    public enum State { Idle, Patrol, Chase, Windup, Recover, Staggered, Dead }
    public State Current { get; private set; } = State.Idle;

    [Header("Movimiento")]
    public float walkSpeed = 2f;
    public float chaseSpeed = 3.6f;
    public float turnSpeed = 8f;
    public float wanderRadius = 4f;

    [Header("Detección")]
    public float sightRange = 11f;
    public float sightAngle = 110f;     // cono de visión total
    public float proximityRange = 2.5f; // te "escucha" aunque no te vea

    [Header("Ataque")]
    public float attackRange = 2.0f;
    public float attackDamage = 25f;
    public float windupTime = 0.55f;    // ventana para esquivar
    public float recoverTime = 0.8f;
    public float staggerTime = 0.35f;

    [Header("Feedback")]
    public Color telegraphColor = new Color(0.85f, 0.15f, 0.2f);

    CharacterController cc;
    Renderer bodyRenderer;
    Color baseColor;
    Vector3 spawnPos;
    Quaternion spawnRot;
    Vector3 patrolTarget;
    float stateTimer;
    float patrolTimeout;

    void Start()
    {
        cc = GetComponent<CharacterController>();
        bodyRenderer = GetComponentInChildren<Renderer>();
        if (bodyRenderer != null) baseColor = bodyRenderer.material.color;

        spawnPos = transform.position;
        spawnRot = transform.rotation;
        stateTimer = Random.Range(1f, 3f);

        GameManager.Instance.RegisterEnemy(this);
    }

    void Update()
    {
        if (Current == State.Dead) return;

        var gm = GameManager.Instance;
        stateTimer -= Time.deltaTime;
        Vector3 move = Vector3.zero;

        switch (Current)
        {
            case State.Idle:
                if (stateTimer <= 0f)
                {
                    patrolTarget = RandomPointNearSpawn();
                    patrolTimeout = 6f;
                    Current = State.Patrol;
                }
                if (CanSeePlayer()) Current = State.Chase;
                break;

            case State.Patrol:
                patrolTimeout -= Time.deltaTime;
                move = MoveDirTowards(patrolTarget) * walkSpeed;
                if (FlatDistance(patrolTarget) < 0.4f || patrolTimeout <= 0f)
                {
                    Current = State.Idle;
                    stateTimer = Random.Range(1.5f, 3.5f);
                }
                if (CanSeePlayer()) Current = State.Chase;
                break;

            case State.Chase:
                if (gm.PlayerDead)
                {
                    patrolTarget = spawnPos;
                    patrolTimeout = 15f;
                    Current = State.Patrol;
                    break;
                }
                FaceTowards(gm.Player.position);
                move = MoveDirTowards(gm.Player.position) * chaseSpeed;
                if (FlatDistance(gm.Player.position) < attackRange)
                {
                    Current = State.Windup;
                    stateTimer = windupTime;
                }
                break;

            case State.Windup:
                FaceTowards(gm.Player.position);
                // Telegraph: el cuerpo se enciende en rojo mientras carga el golpe
                SetTint(Color.Lerp(baseColor, telegraphColor, 1f - Mathf.Max(0f, stateTimer) / windupTime));
                if (stateTimer <= 0f)
                {
                    Strike();
                    SetTint(baseColor);
                    Current = State.Recover;
                    stateTimer = recoverTime;
                }
                break;

            case State.Recover:
                if (stateTimer <= 0f) Current = State.Chase;
                break;

            case State.Staggered:
                if (stateTimer <= 0f) Current = State.Chase;
                break;
        }

        cc.SimpleMove(move); // SimpleMove aplica gravedad por nosotros
    }

    // ---- Percepción ----

    bool CanSeePlayer()
    {
        var gm = GameManager.Instance;
        if (gm.Player == null || gm.PlayerDead) return false;

        float dist = FlatDistance(gm.Player.position);
        if (dist < proximityRange) return true;   // demasiado cerca: te oye
        if (dist > sightRange) return false;

        Vector3 toPlayer = gm.Player.position - transform.position;
        toPlayer.y = 0f;
        if (Vector3.Angle(transform.forward, toPlayer) > sightAngle * 0.5f) return false;

        // ¿Hay pared en medio?
        Vector3 eye = transform.position + Vector3.up * 1.5f;
        Vector3 playerEye = gm.Player.position + Vector3.up * 1.5f;
        if (Physics.Linecast(eye, playerEye, out RaycastHit hit))
            return hit.collider.GetComponentInParent<FirstPersonController>() != null;

        return true;
    }

    // ---- Ataque ----

    void Strike()
    {
        var gm = GameManager.Instance;
        if (gm.PlayerDead) return;

        // Golpea solo si el jugador sigue en rango y de frente.
        // Retroceder durante el windup = esquivar.
        Vector3 toPlayer = gm.Player.position - transform.position;
        toPlayer.y = 0f;
        bool inRange = FlatDistance(gm.Player.position) < attackRange * 1.35f;
        bool inFront = Vector3.Angle(transform.forward, toPlayer) < 70f;

        if (inRange && inFront)
            gm.PlayerHealth.TakeDamage(attackDamage, transform.position);
    }

    // ---- Reacciones (las llama EnemyHealth) ----

    public void OnDamaged(bool canStagger)
    {
        if (Current == State.Dead) return;
        if (canStagger)
        {
            SetTint(baseColor);
            Current = State.Staggered;
            stateTimer = staggerTime;
        }
        else if (Current == State.Idle || Current == State.Patrol)
        {
            Current = State.Chase; // los pesados no se aturden, pero sí se enteran
        }
    }

    public void OnDeath()
    {
        Current = State.Dead;
        SetTint(new Color(0.08f, 0.07f, 0.10f)); // se apaga
        cc.enabled = false;
        StartCoroutine(SinkAndHide());
    }

    IEnumerator SinkAndHide()
    {
        float t = 0f;
        while (t < 2.2f)
        {
            transform.position += Vector3.down * 0.5f * Time.deltaTime;
            t += Time.deltaTime;
            yield return null;
        }
        gameObject.SetActive(false);
    }

    // Revivir en su puesto (al descansar en santuario o al morir el jugador).
    public void ResetToSpawn()
    {
        StopAllCoroutines();
        gameObject.SetActive(true);
        cc.enabled = false;
        transform.SetPositionAndRotation(spawnPos, spawnRot);
        cc.enabled = true;
        GetComponent<EnemyHealth>().ResetHealth();
        SetTint(baseColor);
        Current = State.Idle;
        stateTimer = Random.Range(1f, 3f);
    }

    // ---- Utilidades ----

    Vector3 MoveDirTowards(Vector3 target)
    {
        Vector3 dir = target - transform.position;
        dir.y = 0f;
        return dir.sqrMagnitude < 0.01f ? Vector3.zero : dir.normalized;
    }

    void FaceTowards(Vector3 target)
    {
        Vector3 dir = target - transform.position;
        dir.y = 0f;
        if (dir.sqrMagnitude < 0.01f) return;
        transform.rotation = Quaternion.Slerp(
            transform.rotation, Quaternion.LookRotation(dir), turnSpeed * Time.deltaTime);
    }

    float FlatDistance(Vector3 target)
    {
        Vector3 d = target - transform.position;
        d.y = 0f;
        return d.magnitude;
    }

    Vector3 RandomPointNearSpawn()
    {
        Vector2 offset = Random.insideUnitCircle * wanderRadius;
        return spawnPos + new Vector3(offset.x, 0f, offset.y);
    }

    void SetTint(Color c)
    {
        if (bodyRenderer != null) bodyRenderer.material.color = c;
    }
}
