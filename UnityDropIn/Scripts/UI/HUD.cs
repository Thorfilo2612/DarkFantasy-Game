using UnityEngine;

// HUD del prototipo dibujado con OnGUI: cero configuración de escena.
// Barras de vida/estamina, esencia, crosshair reactivo al ataque,
// vignette de daño, prompt de interacción y pantalla de muerte.
// (En Fase 3 esto se reemplaza por UI Toolkit / uGUI con arte real.)
public class HUD : MonoBehaviour
{
    static readonly Color HealthColor = new Color(0.55f, 0.10f, 0.16f);  // carmesí oscuro
    static readonly Color StaminaColor = new Color(0.20f, 0.65f, 0.70f); // teal espectral
    static readonly Color BarBack = new Color(0f, 0f, 0f, 0.55f);

    float damageFlash;
    float deathFade;
    float startTime;
    Interactor interactor;
    PlayerCombat combat;
    GUIStyle labelStyle, bigStyle, promptStyle;
    bool subscribed;

    void Start() { startTime = Time.time; }

    void Update()
    {
        var gm = GameManager.Instance;
        if (gm == null || gm.Player == null) return;

        if (!subscribed)
        {
            gm.PlayerHealth.OnDamaged += _ => damageFlash = 1f;
            interactor = gm.Player.GetComponent<Interactor>();
            combat = gm.Player.GetComponent<PlayerCombat>();
            subscribed = true;
        }

        damageFlash = Mathf.Max(0f, damageFlash - Time.deltaTime * 1.6f);
        deathFade = Mathf.MoveTowards(deathFade, gm.PlayerDead ? 1f : 0f,
            Time.deltaTime * (gm.PlayerDead ? 0.7f : 2.5f));
    }

    void OnGUI()
    {
        var gm = GameManager.Instance;
        if (gm == null || gm.Player == null || !subscribed) return;
        EnsureStyles();

        float w = Screen.width, h = Screen.height;

        // Vignette de daño (flash rojo en toda la pantalla)
        if (damageFlash > 0f)
            DrawRect(0, 0, w, h, new Color(0.7f, 0.05f, 0.1f, damageFlash * 0.32f));

        // Barras
        DrawBar(24, 24, 280, 18, gm.PlayerHealth.Fraction, HealthColor);
        DrawBar(24, 48, 210, 11, gm.PlayerStamina.Fraction, StaminaColor);

        // Esencia y daño
        GUI.Label(new Rect(24, 68, 400, 26), $"Esencia: {gm.Essence}", labelStyle);
        GUI.Label(new Rect(24, 92, 400, 26),
            $"Daño: {gm.PlayerStats.CurrentDamage:0}  (nivel {gm.PlayerStats.damageLevel})", labelStyle);

        // Crosshair: crece y se enciende durante el windup del ataque
        float cross = 3f;
        Color crossColor = new Color(1f, 1f, 1f, 0.7f);
        if (combat.Current == PlayerCombat.Phase.Windup) { cross = 6f; crossColor = new Color(0.9f, 0.25f, 0.3f, 0.95f); }
        else if (combat.Current == PlayerCombat.Phase.Recovery) { crossColor = new Color(1f, 1f, 1f, 0.25f); }
        DrawRect(w / 2f - cross / 2f, h / 2f - cross / 2f, cross, cross, crossColor);

        // Prompt de interacción
        if (interactor.Current != null)
            GUI.Label(new Rect(0, h * 0.62f, w, 30), interactor.Current.Prompt, promptStyle);

        // Recordatorio de controles los primeros 20 segundos
        if (Time.time - startTime < 20f)
            GUI.Label(new Rect(24, h - 54, 900, 48),
                "WASD mover  ·  Shift sprint  ·  Espacio saltar  ·  Click izq. atacar  ·  E/F interactuar",
                labelStyle);

        // Pantalla de muerte
        if (deathFade > 0f)
        {
            DrawRect(0, 0, w, h, new Color(0f, 0f, 0f, deathFade * 0.88f));
            var prev = GUI.color;
            GUI.color = new Color(0.75f, 0.12f, 0.18f, deathFade);
            GUI.Label(new Rect(0, h * 0.42f, w, 60), "HAS CAÍDO", bigStyle);
            GUI.color = new Color(0.8f, 0.8f, 0.85f, deathFade * 0.8f);
            GUI.Label(new Rect(0, h * 0.42f + 64, w, 30), "tu esencia quedó donde caíste...", promptStyle);
            GUI.color = prev;
        }
    }

    void DrawBar(float x, float y, float width, float height, float fraction, Color fill)
    {
        DrawRect(x - 2, y - 2, width + 4, height + 4, BarBack);
        DrawRect(x, y, width * Mathf.Clamp01(fraction), height, fill);
    }

    void DrawRect(float x, float y, float width, float height, Color color)
    {
        var prev = GUI.color;
        GUI.color = color;
        GUI.DrawTexture(new Rect(x, y, width, height), Texture2D.whiteTexture);
        GUI.color = prev;
    }

    void EnsureStyles()
    {
        if (labelStyle != null) return;
        labelStyle = new GUIStyle(GUI.skin.label)
        {
            fontSize = 15,
            normal = { textColor = new Color(0.85f, 0.85f, 0.9f) }
        };
        bigStyle = new GUIStyle(GUI.skin.label)
        {
            fontSize = 52,
            fontStyle = FontStyle.Bold,
            alignment = TextAnchor.MiddleCenter
        };
        promptStyle = new GUIStyle(GUI.skin.label)
        {
            fontSize = 18,
            alignment = TextAnchor.MiddleCenter,
            normal = { textColor = new Color(0.9f, 0.9f, 0.95f) }
        };
    }
}
