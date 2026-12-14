using UnityEngine;
using UnityEngine.InputSystem;

// Lanza un rayo desde la camara para detectar objetos interactuables con E
public sealed class PlayerInteraction : MonoBehaviour
{
    public Transform playerCamera;
    [SerializeField] private float interactDistance = 2.6f;
    [SerializeField] private LayerMask interactionLayers = ~0;

    private Interactable current;
    private UIManager ui;
    private GameManager game;
    private int enabledFrame;

    // Evita usar la misma tecla E con la que recien cerraste una nota
    private void OnEnable() => enabledFrame = Time.frameCount;

    private void Start()
    {
        ui = UIManager.Instance;
        game = GameManager.Instance;
    }

    private void OnDisable()
    {
        current = null;
        if (ui != null) ui.HideInteractionText();
    }

    private void Update()
    {
        if (game != null && game.IsPlayerHiding)
        {
            current = null;
            return;
        }

        Interactable target = LookAtTarget();
        if (current != target)
        {
            current = target;
            if (current == null) ui.HideInteractionText();
            else ui.ShowInteractionText("[E] " + current.GetInteractionText());
        }

        if (current == null || Time.frameCount == enabledFrame) return;
        if (Keyboard.current == null || !Keyboard.current.eKey.wasPressedThisFrame) return;

        ui.HideInteractionText();
        current = null;
        target.Interact(this);
    }

    private Interactable LookAtTarget()
    {
        if (playerCamera == null) return null;
        if (!Physics.Raycast(playerCamera.position, playerCamera.forward, out RaycastHit hit, interactDistance, interactionLayers, QueryTriggerInteraction.Ignore))
            return null;

        return hit.collider.GetComponentInParent<Interactable>();
    }
}
