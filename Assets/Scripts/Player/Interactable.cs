using UnityEngine;

// Base para cualquier objeto que se usa con la tecla E
public abstract class Interactable : MonoBehaviour
{
    [SerializeField] protected string interactionText = "Interactuar";

    public virtual string GetInteractionText() => interactionText;

    public abstract void Interact(PlayerInteraction player);
}
