using System.Collections;
using UnityEngine;

// Puerta giratoria del hospital, puede quedar trabada hasta cumplir un acertijo
public sealed class DoorController : Interactable
{
    [SerializeField] private Transform doorHinge;
    [SerializeField] private float openAngle = 95f;
    [SerializeField, Min(0.1f)] private float openSpeed = 3f;
    [SerializeField] private bool isLocked;
    [SerializeField] private string lockedMessage;
    [SerializeField] private AudioClip openClip;
    [SerializeField] private AudioClip lockedClip;

    private Quaternion closedRotation;
    public bool IsLocked => isLocked;
    public bool IsOpen { get; private set; }

    private void Awake()
    {
        if (doorHinge == null) doorHinge = transform;
        closedRotation = doorHinge.localRotation;
    }

    public void SetOpenAngle(float angle) => openAngle = angle;

    public void Lock(string hint)
    {
        isLocked = true;
        lockedMessage = hint;
    }

    public void Unlock() => isLocked = false;

    public override string GetInteractionText()
    {
        if (isLocked) return "Puerta bloqueada";
        return IsOpen ? "Cerrar puerta" : "Abrir puerta";
    }

    public override void Interact(PlayerInteraction player)
    {
        if (isLocked)
        {
            AudioManager.Instance.PlaySFX(lockedClip);
            UIManager.Instance.ShowMessage(lockedMessage);
            return;
        }

        ToggleDoor();
    }

    public void UnlockAndOpen()
    {
        Unlock();
        if (!IsOpen) ToggleDoor();
    }

    private void ToggleDoor()
    {
        IsOpen = !IsOpen;
        AudioManager.Instance.PlaySFX(openClip);
        StopAllCoroutines();
        StartCoroutine(RotateDoor(IsOpen ? openAngle : 0f));
    }

    // Mueve la bisagra solo mientras abre o cierra para no gastar CPU en Update
    private IEnumerator RotateDoor(float angle)
    {
        Quaternion target = closedRotation * Quaternion.Euler(0f, angle, 0f);
        while (doorHinge.localRotation != target)
        {
            float step = 90f * openSpeed * Time.deltaTime;
            doorHinge.localRotation = Quaternion.RotateTowards(doorHinge.localRotation, target, step);
            yield return null;
        }
        doorHinge.localRotation = target;
    }
}
