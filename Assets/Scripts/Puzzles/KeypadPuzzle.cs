using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

// Teclado numerico reutilizable para abrir puertas con clave de 4 digitos
public sealed class KeypadPuzzle : Interactable
{
    [SerializeField] private string correctCode = "1985";
    [SerializeField] private string unlockMessage = "Acceso autorizado. Sube al piso 2.";
    [SerializeField] private DoorController targetDoor;
    [SerializeField] private Renderer statusLightRenderer;
    [SerializeField] private Material unlockedLightMaterial;
    [SerializeField] private AudioClip keyPressClip;
    [SerializeField] private AudioClip successClip;
    [SerializeField] private AudioClip errorClip;

    private static readonly Key[] Digits =
    {
        Key.Digit0, Key.Digit1, Key.Digit2, Key.Digit3, Key.Digit4,
        Key.Digit5, Key.Digit6, Key.Digit7, Key.Digit8, Key.Digit9
    };

    private string input = "";
    private bool showingError;
    public bool IsPanelOpen { get; private set; }
    public bool IsSolved { get; private set; }

    public void Configure(DoorController door, string code = "1985",
        string lockHint = "Introduce el año del incidente en el teclado numérico.",
        string successText = "Acceso autorizado. Sube al piso 2.")
    {
        targetDoor = door;
        correctCode = code;
        unlockMessage = successText;
        door.Lock(lockHint);
    }

    private void Update()
    {
        if (!IsPanelOpen || showingError) return;
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null) return;

        for (int i = 0; i < Digits.Length; i++)
        {
            if (keyboard[Digits[i]].wasPressedThisFrame || keyboard[Key.Numpad0 + i].wasPressedThisFrame)
                PressNumber(i.ToString());
        }

        if (keyboard.backspaceKey.wasPressedThisFrame) ClearInput();
        else if (keyboard.enterKey.wasPressedThisFrame || keyboard.numpadEnterKey.wasPressedThisFrame) SubmitCode();
    }

    public override string GetInteractionText() => IsSolved ? "Acceso autorizado" : "Usar teclado numérico";

    public override void Interact(PlayerInteraction player)
    {
        if (IsSolved) UIManager.Instance.ShowMessage(unlockMessage);
        else OpenKeypad();
    }

    public void OpenKeypad()
    {
        if (IsSolved || IsPanelOpen) return;
        IsPanelOpen = true;
        input = "";
        UIManager.Instance.OpenKeypadPanel(this);
        UpdateDisplay();
        GameManager.Instance.SetGameplayInputEnabled(false);
    }

    public void CloseKeypad()
    {
        if (!IsPanelOpen) return;
        StopAllCoroutines();
        showingError = false;
        IsPanelOpen = false;
        UIManager.Instance.CloseKeypadPanel();
        GameManager.Instance.SetGameplayInputEnabled(true);
    }

    public void PressNumber(string digit)
    {
        if (!IsPanelOpen || showingError || input.Length >= correctCode.Length) return;
        input += digit;
        AudioManager.Instance.PlaySFX(keyPressClip);
        UpdateDisplay();
    }

    public void ClearInput()
    {
        if (!IsPanelOpen || showingError) return;
        input = "";
        AudioManager.Instance.PlaySFX(keyPressClip);
        UpdateDisplay();
    }

    private void UpdateDisplay()
    {
        // Quita el foco del boton para que Enter no repita el ultimo numero tocado con el mouse
        if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);
        string digits = input.PadRight(correctCode.Length, '_');
        UIManager.Instance.UpdateKeypadDisplay(string.Join(" ", digits.ToCharArray()));
    }

    public void SubmitCode()
    {
        if (!IsPanelOpen || showingError) return;
        if (input != correctCode)
        {
            StartCoroutine(ShowError());
            return;
        }

        IsSolved = true;
        AudioManager.Instance.PlaySFX(successClip);
        if (statusLightRenderer != null && unlockedLightMaterial != null)
            statusLightRenderer.sharedMaterial = unlockedLightMaterial;

        CloseKeypad();
        targetDoor.UnlockAndOpen();
        UIManager.Instance.ShowMessage(unlockMessage);
    }

    private IEnumerator ShowError()
    {
        showingError = true;
        AudioManager.Instance.PlaySFX(errorClip);
        UIManager.Instance.UpdateKeypadDisplay("ERROR");
        yield return new WaitForSecondsRealtime(0.75f);
        input = "";
        showingError = false;
        UpdateDisplay();
    }
}
