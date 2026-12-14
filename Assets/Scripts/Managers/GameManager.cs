using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// Control principal del flujo de partida, vida, pausa y finales
public sealed class GameManager : GenericSingleton<GameManager>
{
    public PlayerMovement movement;
    public PlayerInteraction interaction;
    public VideoCameraController cameraControl;
    public GameObject sebastian;
    public SebastianGhost ghost;
    public FlickeringLight archiveLight;
    public Light peacefulLight;
    public AudioClip childSound;
    public AudioClip lastSound;
    public AudioClip defeatSound;

    public const float MaxHealth = 100f;
    public float CurrentHealth { get; private set; } = MaxHealth;
    public HidingLocker ActiveLocker { get; private set; }
    public bool IsPlayerHiding => ActiveLocker != null;
    public bool IsPaused { get; private set; }
    public bool IsEnded => ending || defeated;

    private bool ending;
    private bool defeated;
    private float elapsedTime;
    private int documentsRead;
    private int timesSpotted;
    private UIManager ui;
    private AudioManager audioMgr;
    private Transform mainCamTransform;

    protected override void Initialization()
    {
        Application.targetFrameRate = 60;
        Time.timeScale = 1f;
        CurrentHealth = MaxHealth;
        DisplaySettings.ResetCache();
        DisplaySettings.ApplySavedBrightness();
        SetGameplayInputEnabled(true);
    }

    private void Start()
    {
        ui = UIManager.Instance;
        audioMgr = AudioManager.Instance;
        if (Camera.main != null) mainCamTransform = Camera.main.transform;

        ui.UpdateHealth(1f);
        ui.ShowMessage("01   /   Admisión     ·     Lee la nota de recepción con E.", 5f);
    }

    private void Update()
    {
        if (!IsPaused && !IsEnded) elapsedTime += Time.deltaTime;
        if (IsEnded || Keyboard.current == null || !Keyboard.current.escapeKey.wasPressedThisFrame) return;

        // Esc cierra primero cualquier ventana abierta antes de pausar
        if (ui.IsDocumentOpen) ui.CloseDocumentPanel();
        else if (ui.IsKeypadOpen) ui.ActiveKeypad.CloseKeypad();
        else SetPaused(!IsPaused);
    }

    private void SetPaused(bool paused)
    {
        IsPaused = paused;
        Time.timeScale = paused ? 0f : 1f;
        ui.ShowPausePanel(paused);
        SetGameplayInputEnabled(!paused);
    }

    public void ResumeGame() => SetPaused(false);

    public void SetGameplayInputEnabled(bool active)
    {
        movement.enabled = interaction.enabled = cameraControl.enabled = active;
        Cursor.lockState = active ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !active;
    }

    public void RegisterDocumentRead() => documentsRead++;
    public void RegisterSpotted() => timesSpotted++;
    public void SetActiveLocker(HidingLocker locker) => ActiveLocker = locker;

    // Aplica dano al jugador y dispara derrota si llega a cero
    public void DamagePlayer(float amount, Transform attacker)
    {
        if (IsEnded) return;
        CurrentHealth = Mathf.Max(0f, CurrentHealth - amount);
        ui.UpdateHealth(CurrentHealth / MaxHealth);
        ui.FlashDamage();

        if (CurrentHealth <= 0f)
        {
            TriggerDefeatSequence(attacker);
            return;
        }

        audioMgr.PlaySFX(defeatSound != null ? defeatSound : lastSound, 0.7f);
        ui.ShowMessage(
            $"¡Sebastián te atacó! ({Mathf.CeilToInt(CurrentHealth)}% de vida restante) — Corre o escóndete.", 3.5f);
    }

    public void TriggerEndingSequence()
    {
        if (IsEnded) return;
        ending = true;
        if (ghost != null) ghost.DisableGhost();
        StartCoroutine(Ending());
    }

    public void TriggerDefeatSequence(Transform attacker)
    {
        if (IsEnded) return;
        defeated = true;
        if (ghost != null) ghost.EnterAttackState();
        StartCoroutine(Defeat(attacker));
    }

    // Secuencia corta cuando Sebastian logra matar al jugador
    private IEnumerator Defeat(Transform attacker)
    {
        cameraControl.LowerCamera();
        SetGameplayInputEnabled(false);
        audioMgr.PlaySFX(defeatSound != null ? defeatSound : lastSound, .9f);

        if (attacker != null && mainCamTransform != null)
        {
            Quaternion start = mainCamTransform.rotation;
            Vector3 lookPos = attacker.position + Vector3.up * 1.12f;
            Quaternion target = Quaternion.LookRotation((lookPos - mainCamTransform.position).normalized);
            for (float t = 0; t < .38f; t += Time.deltaTime)
            {
                mainCamTransform.rotation = Quaternion.Slerp(start, target, Mathf.SmoothStep(0, 1, t / .38f));
                yield return null;
            }
        }
        yield return new WaitForSeconds(1.15f);
        if (ghost != null) ghost.DisableGhost();
        ui.ShowDefeatPanel();
    }

    // Final en la morgue: Sebastian aparece en calma junto a su cuerpo y se desvanece
    private IEnumerator Ending()
    {
        cameraControl.LowerCamera();
        SetGameplayInputEnabled(false);
        if (mainCamTransform == null && Camera.main != null) mainCamTransform = Camera.main.transform;

        Quaternion start = mainCamTransform.rotation;
        Quaternion target = Quaternion.LookRotation(sebastian.transform.position + Vector3.up * 1.05f - mainCamTransform.position);
        audioMgr.PlaySFX(childSound, .65f);
        if (archiveLight != null) archiveLight.TriggerIntenseFlicker(1.4f);

        for (float t = 0; t < 1.1f; t += Time.deltaTime)
        {
            mainCamTransform.rotation = Quaternion.Slerp(start, target, Mathf.SmoothStep(0, 1, t / 1.1f));
            yield return null;
        }

        sebastian.SetActive(true);
        Vector3 startPos = sebastian.transform.position;
        var endAnim = sebastian.GetComponentInChildren<SebastianAnimator>(true);
        if (endAnim != null)
        {
            endAnim.lookTarget = mainCamTransform;
            endAnim.DissolveAmount = 1f;
            endAnim.SetMode(SebastianAnimator.PoseMode.Ending);
        }

        // Aparece de a poco mientras sube la luz calida sobre la mesa
        for (float t = 0; t < 1.2f; t += Time.deltaTime)
        {
            float p = Mathf.SmoothStep(0, 1, t / 1.2f);
            if (endAnim != null) endAnim.DissolveAmount = 1f - p;
            if (peacefulLight != null) peacefulLight.intensity = Mathf.Lerp(0f, 2.6f, p);
            yield return null;
        }

        ui.ShowMessage("El alma de Sebastián por fin puede descansar en paz.", 4f);
        audioMgr.PlaySFX(lastSound, .6f);
        yield return new WaitForSeconds(1.6f);

        // Sube despacio y se disuelve para cerrar la historia
        for (float t = 0; t < 2.4f; t += Time.deltaTime)
        {
            float p = Mathf.SmoothStep(0, 1, t / 2.4f);
            sebastian.transform.position = startPos + Vector3.up * (0.55f * p);
            if (endAnim != null) endAnim.DissolveAmount = p;
            if (peacefulLight != null) peacefulLight.intensity = Mathf.Lerp(2.6f, 0.4f, p);
            yield return null;
        }

        sebastian.SetActive(false);
        if (archiveLight != null) archiveLight.SetForcedOff(true);
        yield return new WaitForSeconds(.7f);
        ui.ShowEndingPanel(elapsedTime, documentsRead, timesSpotted, Mathf.CeilToInt(CurrentHealth));
    }

    public void RestartLevel() => Load(SceneManager.GetActiveScene().name);
    public void LoadMainMenu() => Load("MainMenu");

    private static void Load(string scene)
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(scene);
    }
}
