using UnityEngine;

// Base para todo objeto interactuable del mundo (santuarios, puertas,
// palancas, loot...). Hereda de esta clase y define el texto del prompt
// y qué pasa al presionar E (y opcionalmente F).
public abstract class Interactable : MonoBehaviour
{
    public abstract string Prompt { get; }

    // Acción principal (tecla E)
    public abstract void Interact(Interactor who);

    // Acción secundaria opcional (tecla F)
    public virtual void InteractSecondary(Interactor who) { }
}
