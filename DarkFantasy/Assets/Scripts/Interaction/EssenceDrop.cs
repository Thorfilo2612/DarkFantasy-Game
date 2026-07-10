using UnityEngine;

// La "mancha de sangre": al morir sueltas toda tu esencia aquí.
// Si vuelves a tocarla, la recuperas. Si mueres de nuevo con esencia
// encima, la mancha anterior se pierde para siempre. Riesgo real = tensión.
public class EssenceDrop : MonoBehaviour
{
    public int amount;

    float baseY;

    public static EssenceDrop Spawn(Vector3 position, int amount)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        go.name = "EsenciaPerdida";
        go.transform.position = position + Vector3.up * 0.6f;
        go.transform.localScale = Vector3.one * 0.45f;

        var col = go.GetComponent<SphereCollider>();
        col.isTrigger = true;
        col.radius = 3f; // radio de recogida generoso (en espacio local)

        var rend = go.GetComponent<Renderer>();
        rend.material.color = new Color(0.90f, 0.15f, 0.25f); // carmesí (paleta del juego)

        var glow = go.AddComponent<Light>();
        glow.type = LightType.Point;
        glow.color = new Color(0.85f, 0.20f, 0.30f);
        glow.range = 5f;
        glow.intensity = 2.2f;

        var drop = go.AddComponent<EssenceDrop>();
        drop.amount = amount;
        return drop;
    }

    void Start() { baseY = transform.position.y; }

    void Update()
    {
        // Rotación + flote suave para que se lea como "algo especial"
        transform.Rotate(0f, 90f * Time.deltaTime, 0f);
        var p = transform.position;
        p.y = baseY + Mathf.Sin(Time.time * 2f) * 0.15f;
        transform.position = p;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.GetComponentInParent<FirstPersonController>() == null) return;
        GameManager.Instance.RecoverEssence(amount);
        Destroy(gameObject);
    }
}
