using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Cerebro del loop de la Fase 1: esencia (moneda/XP), muerte y respawn
// del jugador, y registro de enemigos para revivirlos en bloque.
//
// Regla soulslike: al morir sueltas TODA tu esencia donde caíste.
// Si mueres de nuevo llevando esencia, la mancha anterior desaparece.
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public float respawnDelay = 3.5f;

    public int Essence { get; private set; }
    public bool PlayerDead { get; private set; }
    public Vector3 RespawnPoint { get; set; }

    public Transform Player { get; private set; }
    public Health PlayerHealth { get; private set; }
    public PlayerStats PlayerStats { get; private set; }
    public PlayerStamina PlayerStamina { get; private set; }

    readonly List<EnemyAI> enemies = new List<EnemyAI>();
    EssenceDrop activeDrop;

    void Awake()
    {
        Instance = this;

        var fpc = FindFirstObjectByType<FirstPersonController>();
        if (fpc != null)
        {
            Player = fpc.transform;
            PlayerHealth = fpc.GetComponent<Health>();
            PlayerStats = fpc.GetComponent<PlayerStats>();
            PlayerStamina = fpc.GetComponent<PlayerStamina>();
            RespawnPoint = Player.position;
        }
        else
        {
            Debug.LogError("GameManager: no hay FirstPersonController en la escena.");
        }
    }

    public void RegisterEnemy(EnemyAI enemy) { enemies.Add(enemy); }

    public void ResetEnemies()
    {
        foreach (var e in enemies) e.ResetToSpawn();
    }

    // ---- Esencia ----

    public void AddEssence(int amount) { Essence += amount; }

    public bool SpendEssence(int amount)
    {
        if (Essence < amount) return false;
        Essence -= amount;
        return true;
    }

    public void RecoverEssence(int amount)
    {
        Essence += amount;
        activeDrop = null;
    }

    // ---- Muerte y respawn ----

    public void OnPlayerDeath()
    {
        if (PlayerDead) return;
        PlayerDead = true;

        if (Essence > 0)
        {
            if (activeDrop != null) Destroy(activeDrop.gameObject); // la anterior se pierde
            activeDrop = EssenceDrop.Spawn(Player.position, Essence);
            Essence = 0;
        }

        StartCoroutine(RespawnRoutine());
    }

    IEnumerator RespawnRoutine()
    {
        yield return new WaitForSeconds(respawnDelay);

        // Teletransportar un CharacterController requiere apagarlo un frame
        var cc = Player.GetComponent<CharacterController>();
        cc.enabled = false;
        Player.position = RespawnPoint + Vector3.up * 0.1f;
        cc.enabled = true;

        PlayerHealth.RestoreFull();
        PlayerStamina.RestoreFull();
        ResetEnemies();
        PlayerDead = false;
    }
}
