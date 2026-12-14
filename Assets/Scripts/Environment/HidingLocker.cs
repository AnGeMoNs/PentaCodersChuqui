using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

// Casillero donde el jugador puede ocultarse de Sebastian y espiar por las rejillas
public sealed class HidingLocker : Interactable
{
    public Transform doorHinge;
    public Transform insidePoint;
    public Transform exitPoint;
    public AudioClip doorOpenClip;
    public AudioClip doorCloseClip;

    [SerializeField] private float closedAngle = 6f;
    [SerializeField] private float openAngle = 96f;

    public bool IsOccupied { get; private set; }
    private bool transitioning;
    private int enteredFrame;
    private GameManager game;
    private UIManager ui;
    private AudioManager audioMgr;

    private void Start()
    {
        interactionText = "Esconderse en el casillero";
        game = GameManager.Instance;
        ui = UIManager.Instance;
        audioMgr = AudioManager.Instance;
        if (doorHinge != null)
            doorHinge.localRotation = Quaternion.Euler(0f, closedAngle, 0f);
    }

    public override string GetInteractionText() =>
        IsOccupied ? "Salir del casillero" : "Esconderse en el casillero";

    public override void Interact(PlayerInteraction player)
    {
        if (transitioning || IsOccupied) return;
        if (game == null || game.IsEnded || game.IsPaused || game.IsPlayerHiding) return;
        StartCoroutine(EnterRoutine());
    }

    private void Update()
    {
        if (!IsOccupied || transitioning) return;
        if (game == null || game.IsPaused || game.IsEnded) return;
        if (ui != null && (ui.IsDocumentOpen || ui.IsKeypadOpen)) return;

        ui?.ShowInteractionText("[E]  Salir del casillero");

        if (Time.frameCount != enteredFrame && Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
            StartCoroutine(ExitRoutine(false));
    }

    // Se usa cuando Sebastian te vio entrar y abre la puerta de golpe
    public void ForceEject()
    {
        if (!IsOccupied) return;
        StopAllCoroutines();
        StartCoroutine(ExitRoutine(true));
    }

    private IEnumerator EnterRoutine()
    {
        transitioning = true;
        enteredFrame = Time.frameCount;
        var movement = game.movement;
        var cc = movement.GetComponent<CharacterController>();

        bool spottedEntering = game.ghost != null && game.ghost.OnPlayerEnteredLocker(this);

        game.SetActiveLocker(this);
        movement.SetHiding(true, insidePoint.forward);
        if (cc != null) cc.enabled = false;
        ui?.HideInteractionText();

        PlaySound(doorOpenClip, 0.55f);
        yield return RotateDoor(openAngle, 0.22f);

        Vector3 startPos = movement.transform.position;
        Quaternion startRot = movement.transform.rotation;
        Quaternion targetRot = Quaternion.LookRotation(insidePoint.forward, Vector3.up);
        for (float t = 0f; t < 0.28f; t += Time.deltaTime)
        {
            float p = Mathf.SmoothStep(0f, 1f, t / 0.28f);
            movement.transform.position = Vector3.Lerp(startPos, insidePoint.position, p);
            movement.transform.rotation = Quaternion.Slerp(startRot, targetRot, p);
            yield return null;
        }
        movement.transform.position = insidePoint.position;
        movement.transform.rotation = targetRot;

        PlaySound(doorCloseClip, 0.5f);
        yield return RotateDoor(0f, 0.24f);

        IsOccupied = true;
        transitioning = false;
        enteredFrame = Time.frameCount;

        if (spottedEntering)
            ui?.ShowMessage("¡Sebastián te vio entrar al casillero!", 3f);
        else
            ui?.ShowMessage("Escondido. Puedes mirar por las rejillas y usar la cámara.", 3f);
    }

    private IEnumerator ExitRoutine(bool forced)
    {
        transitioning = true;
        IsOccupied = false;
        ui?.HideInteractionText();

        var movement = game.movement;
        var cc = movement.GetComponent<CharacterController>();

        PlaySound(doorOpenClip, forced ? 0.9f : 0.55f);
        yield return RotateDoor(openAngle, forced ? 0.14f : 0.22f);

        Vector3 startPos = movement.transform.position;
        float moveDur = forced ? 0.16f : 0.26f;
        for (float t = 0f; t < moveDur; t += Time.deltaTime)
        {
            float p = Mathf.SmoothStep(0f, 1f, t / moveDur);
            movement.transform.position = Vector3.Lerp(startPos, exitPoint.position, p);
            yield return null;
        }
        movement.transform.position = exitPoint.position;

        if (cc != null) cc.enabled = true;
        movement.SetHiding(false, Vector3.forward);
        game.SetActiveLocker(null);

        if (!forced)
        {
            PlaySound(doorCloseClip, 0.45f);
            yield return RotateDoor(closedAngle, 0.24f);
        }
        transitioning = false;
    }

    private IEnumerator RotateDoor(float targetYaw, float duration)
    {
        if (doorHinge == null) yield break;
        Quaternion start = doorHinge.localRotation;
        Quaternion end = Quaternion.Euler(0f, targetYaw, 0f);
        for (float t = 0f; t < duration; t += Time.deltaTime)
        {
            doorHinge.localRotation = Quaternion.Slerp(start, end, Mathf.SmoothStep(0f, 1f, t / duration));
            yield return null;
        }
        doorHinge.localRotation = end;
    }

    private void PlaySound(AudioClip clip, float volume)
    {
        if (clip != null && audioMgr != null) audioMgr.PlaySFX(clip, volume);
    }
}
