using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// Centraliza el HUD, visor de camara, notas, teclado y pantallas de fin de partida
public class UIManager : GenericSingleton<UIManager>
{
    [Header("Exploración")]
    public GameObject hud;
    public TMP_Text interactionText;
    public TMP_Text messageText;
    public Image staminaFillImage;
    public Image healthFillImage;
    public TMP_Text healthPercentText;
    public Image damageFlashImage;

    [Header("Visor")]
    public GameObject cameraHudPanel;
    public GameObject nightVisionOverlay;
    public RawImage noiseRawImage;
    public GameObject recIndicatorDot;
    public TMP_Text recordingTimeText;
    public Image batteryFillImage;
    public TMP_Text batteryPercentText;
    public TMP_Text nightVisionStateText;

    [Header("Archivo")]
    public GameObject documentPanel;
    public TMP_Text documentTitleText;
    public TMP_Text documentBodyText;

    [Header("Acceso")]
    public GameObject keypadPanel;
    public TMP_Text keypadDisplayText;

    [Header("Pausa y final")]
    public GameObject pausePanel;
    public GameObject endingPanel;
    public TMP_Text endingSummaryText;
    public GameObject defeatPanel;

    public bool IsDocumentOpen => documentPanel.activeSelf;
    public bool IsKeypadOpen => keypadPanel.activeSelf;
    public KeypadPuzzle ActiveKeypad { get; private set; }

    private GameObject staminaBar;
    private float messageTime;
    private float damageFlashAlpha;
    private int lastSecond = -1;
    private int lastHealthInt = -1;
    private int documentOpenedFrame;
    private Action onDocumentClosed;
    private Texture2D noise;

    protected override void Initialization()
    {
        if (staminaFillImage != null) staminaBar = staminaFillImage.transform.parent.gameObject;
    }

    private void Update()
    {
        // Evita cerrar la nota en el mismo frame en que se abrio
        if (IsDocumentOpen && Time.frameCount != documentOpenedFrame &&
            Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
            CloseDocumentPanel();

        if (!hud.activeSelf) return;

        // Desvanece el destello rojo despues de recibir un golpe
        if (damageFlashImage != null && damageFlashAlpha > 0f)
        {
            damageFlashAlpha = Mathf.Max(0f, damageFlashAlpha - Time.deltaTime * 1.15f);
            damageFlashImage.color = new Color(0.55f, 0.04f, 0.05f, damageFlashAlpha);
        }

        if (messageTime > 0f)
        {
            messageTime -= Time.deltaTime;
            if (messageTime <= 0f) messageText.gameObject.SetActive(false);
        }

        if (!cameraHudPanel.activeSelf) return;
        bool blink = Time.time % 1f < 0.55f;
        if (recIndicatorDot.activeSelf != blink) recIndicatorDot.SetActive(blink);
        if (nightVisionOverlay.activeSelf)
            noiseRawImage.uvRect = new Rect(Time.frameCount * 0.37f, Time.frameCount * 0.29f, 6, 3);
    }

    public void ShowInteractionText(string text)
    {
        if (interactionText.text != text) interactionText.text = text;
        if (!interactionText.gameObject.activeSelf) interactionText.gameObject.SetActive(true);
    }

    public void HideInteractionText()
    {
        if (interactionText.gameObject.activeSelf) interactionText.gameObject.SetActive(false);
    }

    public void ShowMessage(string message, float duration = 3f)
    {
        messageText.text = message;
        if (!messageText.gameObject.activeSelf) messageText.gameObject.SetActive(true);
        messageTime = duration;
    }

    public void UpdateStamina(float normalized, bool exhausted)
    {
        // Solo mostramos la barra de estamina mientras no esta llena
        if (staminaBar == null) staminaBar = staminaFillImage.transform.parent.gameObject;
        bool visible = normalized < 1f;
        if (staminaBar.activeSelf != visible) staminaBar.SetActive(visible);
        if (!visible) return;

        staminaFillImage.rectTransform.anchorMax = new Vector2(Mathf.Clamp01(normalized), 1);
        staminaFillImage.color = exhausted ? new Color32(255, 135, 96, 255) : new Color32(201, 224, 201, 255);
    }

    public void UpdateHealth(float normalized)
    {
        if (healthFillImage == null) return;
        float clamped = Mathf.Clamp01(normalized);
        int pct = Mathf.CeilToInt(clamped * 100f);
        if (pct == lastHealthInt) return;
        lastHealthInt = pct;

        healthFillImage.rectTransform.anchorMax = new Vector2(clamped, 1);
        healthFillImage.color = clamped <= 0.35f
            ? new Color32(226, 78, 66, 255)
            : (clamped <= 0.65f ? new Color32(229, 158, 109, 255) : new Color32(170, 204, 190, 255));
        if (healthPercentText != null)
            healthPercentText.text = $"VIDA  {pct}%";
    }

    public void FlashDamage()
    {
        damageFlashAlpha = 0.48f;
        if (damageFlashImage != null)
            damageFlashImage.color = new Color(0.55f, 0.04f, 0.05f, damageFlashAlpha);
    }

    public void ShowCameraHUD(bool visible) => cameraHudPanel.SetActive(visible);

    public void ShowNightVisionOverlay(bool active)
    {
        if (active && noise == null) CreateNoise();
        nightVisionOverlay.SetActive(active);
        nightVisionStateText.text = active ? "[F]  VISIÓN NOCTURNA ACTIVA" : "[F]  ACTIVAR VISIÓN NOCTURNA";
        nightVisionStateText.color = active ? new Color32(165, 255, 173, 255) : Color.white;
    }

    // Genera una textura chica repetida para simular el ruido de la camara
    private void CreateNoise()
    {
        const int size = 128;
        noise = new Texture2D(size, size, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Repeat };
        var random = new System.Random(1985);
        var pixels = new Color32[size * size];
        for (int i = 0; i < pixels.Length; i++)
        {
            byte green = (byte)random.Next(35, 215);
            byte alpha = (byte)(i / size % 3 == 0 ? 56 : 27);
            pixels[i] = new Color32(20, green, 34, alpha);
        }
        noise.SetPixels32(pixels);
        noise.Apply(false, true);
        noiseRawImage.texture = noise;
    }

    private void OnDestroy()
    {
        if (noise != null) Destroy(noise);
    }

    public void UpdateRecordingTime(float seconds)
    {
        int time = Mathf.FloorToInt(seconds);
        if (time == lastSecond) return;
        lastSecond = time;
        recordingTimeText.text = $"REC   {time / 3600:00}:{time / 60 % 60:00}:{time % 60:00}";
    }

    public void UpdateBattery(float percent, bool isLow)
    {
        batteryFillImage.rectTransform.anchorMax = new Vector2(Mathf.Clamp01(percent / 100f), 1);
        batteryFillImage.color = isLow ? new Color32(255, 135, 96, 255) : new Color32(173, 236, 197, 255);
        batteryPercentText.text = $"{Mathf.RoundToInt(percent)}%";
        batteryPercentText.color = isLow ? batteryFillImage.color : Color.white;
    }

    private void ShowPanel(GameObject panel, bool visible)
    {
        HideInteractionText();
        hud.SetActive(!visible);
        panel.SetActive(visible);
    }

    public void OpenDocumentPanel(string title, string body, Action onCloseCallback = null)
    {
        documentOpenedFrame = Time.frameCount;
        onDocumentClosed = onCloseCallback;
        documentTitleText.text = title;
        documentBodyText.text = body;
        ShowPanel(documentPanel, true);
    }

    public void CloseDocumentPanel()
    {
        if (!IsDocumentOpen) return;
        ShowPanel(documentPanel, false);
        Action callback = onDocumentClosed;
        onDocumentClosed = null;
        callback?.Invoke();
    }

    public void OpenKeypadPanel(KeypadPuzzle keypad)
    {
        ActiveKeypad = keypad;
        ShowPanel(keypadPanel, true);
    }

    public void CloseKeypadPanel()
    {
        ActiveKeypad = null;
        ShowPanel(keypadPanel, false);
    }

    public void UpdateKeypadDisplay(string value) => keypadDisplayText.text = value;
    public void OnKeypadDigitButton(string digit) => ActiveKeypad?.PressNumber(digit);
    public void OnKeypadClearButton() => ActiveKeypad?.ClearInput();
    public void OnKeypadSubmitButton() => ActiveKeypad?.SubmitCode();
    public void OnKeypadCloseButton() => ActiveKeypad?.CloseKeypad();
    public void ShowPausePanel(bool show) => ShowPanel(pausePanel, show);

    public void ShowEndingPanel(float elapsedSeconds = 0f, int documents = 0, int spotted = 0, int healthRemaining = 100)
    {
        if (endingSummaryText != null)
        {
            int total = Mathf.FloorToInt(elapsedSeconds);
            endingSummaryText.text = $"Tiempo: {total / 60:00}:{total % 60:00}   ·   Documentos: {documents}   ·   Veces visto: {spotted}   ·   Vida: {healthRemaining}%";
        }
        ShowPanel(endingPanel, true);
    }

    public void ShowDefeatPanel() => ShowPanel(defeatPanel, true);
}
