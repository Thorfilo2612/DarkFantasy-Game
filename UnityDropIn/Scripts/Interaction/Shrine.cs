using UnityEngine;

// El santuario (nuestra "hoguera"): descansar cura, fija el punto de
// respawn y revive a todos los enemigos (el trato clásico del soulslike).
// Con F gastas esencia para subir el daño.
public class Shrine : Interactable
{
    public override string Prompt
    {
        get
        {
            var stats = GameManager.Instance.PlayerStats;
            return $"[E] Descansar    [F] Fortalecer daño ({stats.NextUpgradeCost} esencia)";
        }
    }

    public override void Interact(Interactor who)
    {
        var gm = GameManager.Instance;
        gm.RespawnPoint = gm.Player.position;
        gm.PlayerHealth.RestoreFull();
        gm.PlayerStamina.RestoreFull();
        gm.ResetEnemies(); // descansar tiene precio: el mundo se rearma
    }

    public override void InteractSecondary(Interactor who)
    {
        GameManager.Instance.PlayerStats.TryUpgrade();
    }
}
