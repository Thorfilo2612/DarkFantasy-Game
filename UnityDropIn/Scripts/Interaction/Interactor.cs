using UnityEngine;

// Detecta objetos interactuables mirándolos de cerca (raycast desde la cámara).
// E = acción principal, F = acción secundaria. El HUD lee 'Current' para el prompt.
public class Interactor : MonoBehaviour
{
    public float range = 2.6f;

    Camera cam;

    public Interactable Current { get; private set; }

    void Awake() { cam = GetComponentInChildren<Camera>(); }

    void Update()
    {
        Current = null;
        if (GameManager.Instance.PlayerDead) return;

        if (Physics.Raycast(cam.transform.position, cam.transform.forward, out RaycastHit hit, range))
            Current = hit.collider.GetComponentInParent<Interactable>();

        if (Current == null) return;

        if (Input.GetKeyDown(KeyCode.E)) Current.Interact(this);
        if (Input.GetKeyDown(KeyCode.F)) Current.InteractSecondary(this);
    }
}
