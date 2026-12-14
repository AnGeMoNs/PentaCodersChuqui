using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

// Cada seccion se guarda en la escena. El jugador no necesita construir la interfaz al iniciar.
public static class HospitalUI
{
    private static readonly Color Ivory = new Color32(246, 238, 213, 255);
    private static readonly Color Copper = new Color32(229, 158, 109, 255);
    private static readonly Color Sage = new Color32(170, 204, 190, 255);
    private static readonly Color Ink = new Color32(15, 30, 29, 255);
    private static readonly Color Shade = new Color32(3, 11, 12, 207);
    private static readonly Color Paper = new Color32(228, 218, 190, 255);
    private static readonly Vector2 TopLeft = new(0, 1);
    private static readonly Vector2 TopRight = new(1, 1);
    private static readonly Vector2 Top = new(.5f, 1);
    private static readonly Vector2 Bottom = new(.5f, 0);

    public static void BuildMenu(MainMenuController controller)
    {
        var canvas = ScreenCanvas("Menú principal");
        var shade = Cover(canvas, "Sombra lateral", new Color32(5, 15, 15, 255));
        shade.gameObject.AddComponent<MenuShade>();

        var menu = Rect(canvas, "Hospital Roy H. Glover", 280, 0, 560, 650, new Vector2(.075f, .5f));
        Cross(menu, -268, 266);
        Label(menu, "Hospital", "H O S P I T A L    R O Y   H .   G L O V E R", -4, 266, 480, 28, 16, Sage, TextAlignmentOptions.Left);
        Label(menu, "Título", "ECOS DE", 0, 191, 560, 78, 65, Ivory, TextAlignmentOptions.Left);
        Label(menu, "Lugar", "<b>CHUQUICAMATA</b>", 0, 123, 560, 74, 62, Ivory, TextAlignmentOptions.Left);
        Block(menu, "Cobre", -237, 59, 86, 3, Copper);

        Option(menu, "JUGAR", -144, -4, 272, 50, controller.PlayGame, true);
        Option(menu, "CONTROLES", -144, -64, 272, 50, controller.ToggleControlsPanel);
        Option(menu, "SALIR", -144, -124, 272, 50, controller.QuitGame);
        controller.volumeSlider = SettingSlider(menu, "V O L U M E N", "Volumen general", -144, -198, .85f, controller.OnVolumeChanged);
        controller.brightnessSlider = SettingSlider(menu, "B R I L L O", "Brillo general", -144, -264, .5f, controller.OnBrightnessChanged);
        controller.menuMusicClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/Music/Theme.wav");
        controller.buttonClickClip = ClickSound();

        controller.controlsPanel = Modal(canvas, "Controles");
        var sheet = Block(controller.controlsPanel.transform, "Guía", 0, 0, 610, 604, Ink).rectTransform;
        Heading(sheet, "Controles", 242);
        string[] keys = { "W A S D", "Ratón", "Mayús + W", "Ctrl", "E", "Clic derecho", "F", "Esc" };
        string[] actions = { "Moverse", "Mirar", "Correr", "Agacharse", "Interactuar, leer o esconderse", "Subir o bajar la cámara", "Visión nocturna con cámara", "Pausar o cerrar" };
        for (int i = 0; i < keys.Length; i++)
        {
            int y = 163 - i * 46;
            Label(sheet, "Tecla", keys[i], -157, y, 148, 35, 19, Copper, TextAlignmentOptions.Left);
            Label(sheet, "Acción", actions[i], 88, y, 315, 35, 20, Ivory, TextAlignmentOptions.Left);
        }
        Option(sheet, "VOLVER    [Esc]", 0, -238, 272, 48, controller.ToggleControlsPanel);
        EditorUtility.SetDirty(controller);
    }

    public static UIManager BuildHUD()
    {
        var canvas = ScreenCanvas("Interfaz del hospital");
        var ui = canvas.gameObject.AddComponent<UIManager>();
        var hud = Cover(canvas, "Exploración", Color.clear);
        ui.hud = hud.gameObject;
        BuildViewfinder(ui, hud);

        Block(hud, "Borde de mira", 0, 0, 7, 7, Shade);
        Block(hud, "Mira", 0, 0, 4, 4, Ivory);

        // Vineta roja breve cuando Sebastian hiere al jugador
        var flash = Stretch(hud, "Destello de daño").gameObject.AddComponent<Image>();
        flash.color = new Color(0.55f, 0.04f, 0.05f, 0f);
        flash.raycastTarget = false;
        ui.damageFlashImage = flash;

        // Barra de vida en esquina inferior izquierda
        ui.healthPercentText = Label(hud, "Etiqueta vida", "VIDA  100%", 134, 84, 175, 22, 14, Ivory, TextAlignmentOptions.Left, Vector2.zero);
        var health = Block(hud, "Salud", 134, 64, 175, 8, Shade, Vector2.zero);
        ui.healthFillImage = Meter(health);

        var stamina = Block(hud, "Resistencia", 134, 46, 175, 6, Shade, Vector2.zero);
        ui.staminaFillImage = Meter(stamina);
        stamina.gameObject.SetActive(false);
        ui.interactionText = Label(hud, "Interacción", "", 0, -70, 790, 65, 21, Ivory);
        ui.messageText = Label(hud, "Mensaje", "", 0, 101, 980, 74, 21, Ivory, anchor: Bottom);
        ui.interactionText.gameObject.SetActive(false);
        ui.messageText.gameObject.SetActive(false);

        var outline = AssetDatabase.LoadAssetAtPath<Material>(
            "Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF - Outline.mat");
        foreach (var text in hud.GetComponentsInChildren<TMP_Text>(true))
            text.fontSharedMaterial = outline;

        BuildDocument(ui, canvas);
        BuildKeypad(ui, canvas);
        BuildPauseAndEnding(ui, canvas);
        return ui;
    }

    private static void BuildViewfinder(UIManager ui, RectTransform parent)
    {
        var view = Cover(parent, "Visor", Color.clear);
        ui.cameraHudPanel = view.gameObject;
        var overlay = Cover(view, "Visión nocturna", new Color32(10, 90, 19, 39));
        ui.nightVisionOverlay = overlay.gameObject;
        ui.noiseRawImage = Stretch(overlay, "Grano").gameObject.AddComponent<RawImage>();
        ui.noiseRawImage.raycastTarget = false;
        overlay.gameObject.SetActive(false);

        foreach (var corner in new[] { TopLeft, TopRight, Vector2.zero, Vector2.right })
        {
            int x = corner.x == 0 ? 1 : -1;
            int y = corner.y == 0 ? 1 : -1;
            Block(view, "Guía horizontal", x * 48, y * 27, 44, 2, Ivory, corner);
            Block(view, "Guía vertical", x * 27, y * 48, 2, 44, Ivory, corner);
        }
        ui.recIndicatorDot = Block(view, "Grabación", 56, -56, 12, 12, new Color32(249, 80, 62, 255), TopLeft).gameObject;
        ui.recordingTimeText = Label(view, "Tiempo", "REC   00:00:00", 162, -56, 190, 32, 21, Ivory, anchor: TopLeft);
        ui.nightVisionStateText = Label(view, "Filtro", "", 0, -56, 420, 32, 19, Ivory, anchor: Top);
        ui.batteryPercentText = Label(view, "Carga", "", -157, -56, 69, 28, 21, Ivory, anchor: TopRight);
        Block(view, "Batería", -85, -56, 66, 22, Ivory, TopRight);
        Block(view, "Polo", -50, -56, 5, 10, Ivory, TopRight);
        ui.batteryFillImage = Meter(Block(view, "Interior", -85, -56, 60, 16, Ink, TopRight));
        view.gameObject.SetActive(false);
    }

    private static void BuildDocument(UIManager ui, RectTransform canvas)
    {
        ui.documentPanel = Modal(canvas, "Lectura");
        var sheet = Block(ui.documentPanel.transform, "Documento", 0, 0, 764, 562, Paper).rectTransform;
        Cross(sheet, -319, 222);
        Label(sheet, "Archivo", "HOSPITAL ROY H. GLOVER     /     ARCHIVO CLÍNICO", 15, 222, 620, 30, 16, Ink, TextAlignmentOptions.Left);
        Block(sheet, "Línea", 0, 189, 662, 2, Ink);
        ui.documentTitleText = Label(sheet, "Título", "", 0, 137, 662, 76, 30, Ink, TextAlignmentOptions.Left);
        ui.documentTitleText.fontStyle = FontStyles.Bold;
        ui.documentBodyText = Label(sheet, "Contenido", "", 0, -45, 662, 266, 22, Ink, TextAlignmentOptions.TopLeft);
        ui.documentBodyText.lineSpacing = 9;
        Option(sheet, "CERRAR    [E / Esc]", 203, -220, 254, 44, ui.CloseDocumentPanel);
    }

    private static void BuildKeypad(UIManager ui, RectTransform canvas)
    {
        ui.keypadPanel = Modal(canvas, "Teclado");
        var panel = Block(ui.keypadPanel.transform, "Acceso", 0, 0, 388, 562, Ink).rectTransform;
        Label(panel, "Acceso", "C Ó D I G O   D E   A C C E S O", 0, 233, 332, 38, 17, Sage);
        Block(panel, "LCD", 0, 166, 308, 68, new Color32(6, 17, 15, 255));
        ui.keypadDisplayText = Label(panel, "Código", "_ _ _ _", 0, 166, 291, 60, 39, new Color32(179, 242, 184, 255));

        for (int i = 0; i < 10; i++)
        {
            int index = i == 0 ? 10 : i - 1;
            string digit = i.ToString();
            var key = Option(panel, digit, (index % 3 - 1) * 106, 82 - index / 3 * 71, 96, 60, null);
            UnityEventTools.AddStringPersistentListener(key.onClick, ui.OnKeypadDigitButton, digit);
        }
        Option(panel, "Borrar", -106, -131, 96, 60, ui.OnKeypadClearButton);
        Option(panel, "OK", 106, -131, 96, 60, ui.OnKeypadSubmitButton, true);
        Option(panel, "CERRAR    [Esc]", 0, -220, 308, 46, ui.OnKeypadCloseButton);
    }

    private static void BuildPauseAndEnding(UIManager ui, RectTransform canvas)
    {
        ui.pausePanel = Modal(canvas, "Pausa");
        var pause = ui.pausePanel.AddComponent<PauseMenuController>();
        var card = Block(ui.pausePanel.transform, "Menú", 0, 0, 410, 535, Ink).rectTransform;
        Heading(card, "Pausa", 200);
        Option(card, "REANUDAR", 0, 102, 272, 48, pause.ResumeGame, true);
        Option(card, "REINICIAR PARTIDA", 0, 42, 272, 48, pause.RestartLevel);
        Option(card, "MENÚ PRINCIPAL", 0, -18, 272, 48, pause.ReturnToMainMenu);
        pause.volumeSlider = SettingSlider(card, "V O L U M E N", "Volumen general", 0, -96, .85f, pause.OnVolumeChanged);
        pause.brightnessSlider = SettingSlider(card, "B R I L L O", "Brillo general", 0, -164, .5f, pause.OnBrightnessChanged);
        pause.buttonClickClip = ClickSound();

        ui.endingPanel = Modal(canvas, "Final");
        ui.endingPanel.GetComponent<Image>().color = new Color32(5, 13, 13, 255);
        var end = ui.endingPanel.transform;
        Cross(end, 0, 174);
        Label(end, "Resultado", "Victoria  ·  Descanso en paz", 0, 102, 880, 84, 45, Ivory);
        Label(end, "Cierre", "Encontraste los restos de Sebastián en la morgue. Su alma por fin descansó.", 0, 34, 880, 48, 21, Sage);
        ui.endingSummaryText = Label(end, "Resumen", "", 0, -14, 880, 36, 18, Copper);
        Option(end, "MENÚ PRINCIPAL", 0, -96, 272, 50, pause.ReturnToMainMenu, true);
        Option(end, "VOLVER A JUGAR", 0, -159, 272, 50, pause.RestartLevel);

        ui.defeatPanel = Modal(canvas, "Derrota");
        ui.defeatPanel.GetComponent<Image>().color = new Color32(15, 5, 6, 255);
        var defeat = ui.defeatPanel.transform;
        Cross(defeat, 0, 156);
        Label(defeat, "Resultado", "Atrapado por Sebastián", 0, 83, 840, 84, 47, Copper);
        Label(defeat, "Cierre", "El fantasma del niño te alcanzó en la oscuridad.", 0, 16, 830, 48, 22, Sage);
        Option(defeat, "REINTENTAR", 0, -88, 272, 50, pause.RestartLevel, true);
        Option(defeat, "MENÚ PRINCIPAL", 0, -151, 272, 50, pause.ReturnToMainMenu);
    }

    // Las medidas estan en pixeles de referencia. Expand conserva todo el contenido al cambiar de aspecto.
    private static RectTransform ScreenCanvas(string name)
    {
        var root = new GameObject(name, typeof(RectTransform), typeof(Canvas));
        root.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = root.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1366, 768);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
        root.AddComponent<GraphicRaycaster>();
        return root.GetComponent<RectTransform>();
    }

    private static RectTransform Rect(Transform parent, string name, float x, float y,
        float width, float height, Vector2? anchor = null)
    {
        var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        rect.anchorMin = rect.anchorMax = anchor ?? new Vector2(.5f, .5f);
        rect.anchoredPosition = new Vector2(x, y);
        rect.sizeDelta = new Vector2(width, height);
        return rect;
    }

    private static RectTransform Stretch(Transform parent, string name)
    {
        var rect = Rect(parent, name, 0, 0, 0, 0);
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        return rect;
    }

    private static RectTransform Cover(Transform parent, string name, Color color)
    {
        var rect = Stretch(parent, name);
        if (color.a > 0) rect.gameObject.AddComponent<Image>().color = color;
        return rect;
    }

    private static GameObject Modal(Transform parent, string name)
    {
        var modal = Cover(parent, name, Shade).gameObject;
        modal.SetActive(false);
        return modal;
    }

    private static Image Block(Transform parent, string name, float x, float y,
        float width, float height, Color color, Vector2? anchor = null)
    {
        var image = Rect(parent, name, x, y, width, height, anchor).gameObject.AddComponent<Image>();
        image.color = color;
        image.raycastTarget = false;
        return image;
    }

    private static Image Meter(Image background)
    {
        var fill = Stretch(background.transform, "Nivel").gameObject.AddComponent<Image>();
        fill.color = Sage;
        fill.raycastTarget = false;
        return fill;
    }

    private static TMP_Text Label(Transform parent, string name, string value, float x, float y,
        float width, float height, float size, Color color,
        TextAlignmentOptions alignment = TextAlignmentOptions.Center, Vector2? anchor = null)
    {
        var rect = Rect(parent, name, x, y, width, height, anchor);
        var label = rect.gameObject.AddComponent<TextMeshProUGUI>();
        label.font = TMP_Settings.defaultFontAsset;
        label.raycastTarget = false;
        label.text = value;
        label.fontSize = label.fontSizeMax = size;
        label.fontSizeMin = Mathf.Min(16, size);
        label.enableAutoSizing = true;
        label.color = color;
        label.alignment = alignment;
        return label;
    }

    private static void Cross(Transform parent, float x, float y)
    {
        Block(parent, "Cruz", x, y, 24, 8, Copper);
        Block(parent, "Cruz", x, y, 8, 24, Copper);
    }

    private static void Heading(Transform parent, string text, int y)
    {
        Label(parent, "Título", text, 0, y, 370, 56, 36, Ivory);
        Block(parent, "Cobre", 0, y - 43, 64, 3, Copper);
    }

    private static Button Option(Transform parent, string title, int x, int y, int width, int height,
        UnityAction action, bool primary = false)
    {
        var background = Block(parent, title, x, y, width, height, Color.white);
        background.raycastTarget = true;
        var button = background.gameObject.AddComponent<Button>();
        button.targetGraphic = background;
        // Evita que Enter vuelva a pulsar el ultimo digito seleccionado con el raton.
        button.navigation = new Navigation { mode = Navigation.Mode.None };
        var colors = ColorBlock.defaultColorBlock;
        colors.normalColor = primary ? Copper : new Color32(37, 65, 61, 249);
        colors.highlightedColor = primary ? Ivory : new Color32(62, 100, 89, 255);
        colors.pressedColor = primary ? Sage : Ink;
        button.colors = colors;
        Label(background.transform, "Texto", title, 0, 0, width - 12, height - 4,
            title.Length == 1 ? 25 : 18, primary ? Ink : Ivory);
        if (action != null) UnityEventTools.AddVoidPersistentListener(button.onClick, action);
        return button;
    }

    private static Slider SettingSlider(Transform parent, string title, string name, int x, int y,
        float initialValue, UnityAction<float> changed)
    {
        Label(parent, title, title, x, y, 272, 26, 15, Sage, TextAlignmentOptions.Left);
        var area = Block(parent, name, x, y - 28, 272, 33, Color.clear);
        area.raycastTarget = true;
        var line = Block(area.transform, "Pista", 0, 0, 272, 4, new Color32(77, 102, 94, 255));
        var fill = Meter(line);
        var handle = Block(area.transform, "Control", 0, 0, 10, 0, Ivory);
        var slider = area.gameObject.AddComponent<Slider>();
        slider.fillRect = fill.rectTransform;
        slider.handleRect = handle.rectTransform;
        slider.targetGraphic = handle;
        slider.value = initialValue;
        UnityEventTools.AddPersistentListener(slider.onValueChanged, changed);
        return slider;
    }

    private static AudioClip ClickSound() =>
        AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/SFX/REMenuClick.wav");
}
