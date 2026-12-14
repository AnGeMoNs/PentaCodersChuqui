#if UNITY_EDITOR
using System;
using System.Collections;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

// Prueba manual desde el menu. Solo escribe el informe en la raiz del proyecto.
[InitializeOnLoad]
public static class HospitalWalkthrough
{
    private const string Request = "Chuqui.Recorrido";
    private const string Report = "Recorrido.log";
    private static CharacterController body;
    private static PlayerInteraction player;
    private static string result;
    private static double deadline;

    static HospitalWalkthrough() => EditorApplication.playModeStateChanged += OnModeChanged;

    [MenuItem("Ecos/Probar recorrido completo")]
    public static void Run()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode ||
            SceneManager.GetActiveScene().name != "HospitalNivel1")
            throw new InvalidOperationException("Abre HospitalNivel1 fuera de Play Mode.");
        File.WriteAllText(Report, $"Prueba de HospitalNivel1 con Unity {Application.unityVersion}\n");
        SessionState.SetBool(Request, true);
        EditorApplication.EnterPlaymode();
    }

    private static void OnModeChanged(PlayModeStateChange mode)
    {
        if (!SessionState.GetBool(Request, false)) return;
        if (mode == PlayModeStateChange.EnteredPlayMode)
        {
            result = null;
            deadline = EditorApplication.timeSinceStartup + 150;
            Application.logMessageReceived += OnLog;
            EditorApplication.update += Monitor;
            var manager = Object.FindFirstObjectByType<GameManager>();
            if (manager == null) result = "FALLO. No hay GameManager.";
            else manager.StartCoroutine(Exercise(manager));
        }
        if (mode == PlayModeStateChange.ExitingPlayMode || mode == PlayModeStateChange.EnteredEditMode)
        {
            Application.logMessageReceived -= OnLog;
            EditorApplication.update -= Monitor;
            SessionState.EraseBool(Request);
            if (result == null) Write("INTERRUMPIDO. Se salió de Play Mode.");
        }
    }

    private static void OnLog(string message, string trace, LogType type)
    {
        if (type == LogType.Exception || type == LogType.Error || type == LogType.Assert)
            result ??= $"FALLO. {message}\n{trace}";
    }

    private static void Monitor()
    {
        if (EditorApplication.timeSinceStartup >= deadline) result ??= "FALLO. Tiempo agotado.";
        if (result == null) return;
        EditorApplication.update -= Monitor;
        Write(result);
        EditorApplication.ExitPlaymode();
    }

    private static void Write(string line) => File.AppendAllText(Report, line + "\n");

    private static void Check(bool condition, string description)
    {
        if (!condition) throw new InvalidOperationException(description + " en " + body.transform.position);
        Write("OK   " + description);
    }

    // Desplazamiento por pasos cortos. La altura solo cambia por gravedad o por las colisiones.
    private static IEnumerator Walk(float x, float y, float z)
    {
        var goal = new Vector3(x, y, z);
        int remaining = 60 + Mathf.CeilToInt(Vector3.Distance(body.transform.position, goal) * 20);
        while (true)
        {
            var delta = goal - body.transform.position;
            delta.y = 0;
            if (delta.magnitude < .035f) break;
            if (--remaining < 0) throw new InvalidOperationException($"Atasco en {body.transform.position} hacia {goal}");
            body.transform.forward = delta;
            body.Move(Vector3.ClampMagnitude(delta, .09f) + Vector3.down * .06f);
            if (remaining % 4 == 0) yield return null;
        }
        yield return null;
        Check(Mathf.Abs(body.transform.position.y - y) < .25f, "Llegada a " + goal);
    }

    private static IEnumerator Stairs(float center, int direction, float baseY)
    {
        Vector3 Point(float offset, float rise, float distance) =>
            new(center + direction * offset, baseY + rise, direction * distance);
        var path = new[] {
            Point(0, 0, 1.6f), Point(0, 0, 4.45f), Point(1.3f, 0, 4.45f),
            Point(1.3f, 2, 10.6f), Point(-1.3f, 2, 10.6f),
            Point(-1.3f, 4, 4.45f), Point(0, 4, 4.45f), Point(0, 4, 1.6f)
        };
        // Volver a bajar comprueba que permanecen abiertos los accesos al reactivar una planta.
        for (int pass = 0; pass < 3; pass++)
        {
            foreach (var point in path) yield return Walk(point.x, point.y, point.z);
            Array.Reverse(path);
        }
    }

    // Antes de interactuar, comprueba que un rayo de la camara alcanza el objeto sin atravesar paredes.
    private static void Use(Interactable target)
    {
        Physics.SyncTransforms();
        var eye = Camera.main.transform;
        foreach (var collider in target.GetComponentsInChildren<Collider>())
        {
            var direction = collider.bounds.center - eye.position;
            if (!Physics.Raycast(eye.position, direction, out var hit, 2.6f, ~0, QueryTriggerInteraction.Ignore)) continue;
            if (hit.collider.GetComponentInParent<Interactable>() != target) continue;
            eye.forward = direction;
            target.Interact(player);
            return;
        }
        throw new InvalidOperationException($"No se alcanza {target.name} en {target.transform.position} desde {eye.position}");
    }

    private static void Enter(KeypadPuzzle pad, string digits)
    {
        foreach (char digit in digits) pad.PressNumber(digit.ToString());
        pad.SubmitCode();
    }

    private static void Buttons(HospitalPanel panel, params int[] sequence)
    {
        // Ambos paneles se miran hacia -Z. A la izquierda queda el mayor valor de X.
        var buttons = panel.GetComponentsInChildren<PanelButton>().OrderByDescending(b => b.transform.position.x).ToArray();
        Check(buttons.Length == 3, panel.name + " con tres botones");
        foreach (int button in sequence) Use(buttons[button - 1]);
    }

    private static IEnumerator Exercise(GameManager game)
    {
        yield return null;
        yield return null;
        body = game.movement.GetComponent<CharacterController>();
        player = game.interaction;
        game.movement.enabled = false;
        if (game.ghost != null) game.ghost.DisableGhost();
        var ui = UIManager.Instance;
        Check(Vector3.Distance(body.transform.position, new(-2, 0, 0)) < .4f, "Inicio en recepción");
        yield return Walk(.26f, 0, 0);
        var receptionNote = Object.FindObjectsByType<DocumentItem>(FindObjectsSortMode.None)
            .OrderBy(item => Vector3.Distance(body.transform.position, item.transform.position)).First();
        Use(receptionNote);
        Check(ui.IsDocumentOpen && !player.enabled, "Lectura de la nota en recepción");
        ui.CloseDocumentPanel();
        Check(!ui.IsDocumentOpen && player.enabled, "Vuelta a la exploración");
        game.movement.enabled = false;
        yield return Walk(16, 0, 0);
        var code = Object.FindFirstObjectByType<HiddenCode>();
        bool Visible() => code.GetComponentsInChildren<Renderer>().Any(r => r.enabled);
        Check(!Visible(), "Pista oculta");
        game.cameraControl.RaiseCamera();
        Object.FindFirstObjectByType<NightVisionController>().TurnOn();
        Check(Visible(), "Pista visible con visión nocturna");
        yield return new WaitForSeconds(.65f);
        var battery = body.GetComponent<CameraBattery>();
        Check(battery.ChargePercent < 100, "Consumo de la batería");
        game.cameraControl.LowerCamera();
        Check(!Visible(), "Pista oculta al bajar la cámara");

        yield return Walk(17.53f, 0, 0);
        yield return Walk(17.53f, 0, 1.32f);
        Use(Object.FindFirstObjectByType<BatteryPickup>());
        Check(battery.ChargePercent == 100, "Recarga con la pila de Enfermería");
        yield return Walk(17.53f, 0, 0);
        yield return Walk(24, 0, 0);
        yield return Walk(24, 0, 1.6f);
        var door = Object.FindFirstObjectByType<DoorController>();
        Use(door);
        Check(door.IsLocked && !door.IsOpen, "Acceso 1 cerrado");
        var pad = Object.FindFirstObjectByType<KeypadPuzzle>();
        Use(pad);
        Enter(pad, "1111");
        Check(ui.IsKeypadOpen && !pad.IsSolved && door.IsLocked, "Código incorrecto rechazado");
        yield return new WaitForSecondsRealtime(1);
        Enter(pad, "1985");
        Check(pad.IsSolved && !ui.IsKeypadOpen && !door.IsLocked && door.IsOpen, "Teclado operativo");
        game.movement.enabled = false;
        yield return new WaitForSeconds(.6f);
        yield return Stairs(24, 1, 0);
        Check(!ui.endingPanel.activeSelf, "Piso 2 sin victoria anticipada");

        var panels = Object.FindObjectsByType<HospitalPanel>(FindObjectsSortMode.None);
        var generator = panels.Single(p => p.IsGenerator);
        var circuit = panels.Single(p => !p.IsGenerator);
        var key = Object.FindFirstObjectByType<WardKey>();
        var upperDoor = Object.FindFirstObjectByType<DoorController>();

        yield return Walk(24, 4, 0);
        yield return Walk(16, 4, 0);
        yield return Walk(16, 4, -1.55f);
        Buttons(circuit, 1, 3);
        Check(!circuit.IsSolved, "Circuito inactivo antes del arranque");
        yield return Walk(16, 4, 0);
        yield return Walk(8, 4, 0);
        yield return Walk(8, 4, -1.6f);
        Use(upperDoor);
        Check(upperDoor.IsLocked && !upperDoor.IsOpen, "Puerta 2 bloqueada antes de obtener la llave");
        yield return Walk(8, 4, 0);
        yield return Walk(0, 4, 0);
        yield return Walk(0, 4, 1.55f);
        Use(key);
        Check(!key.Collected && upperDoor.IsLocked, "Llave retenida por el seguro");
        yield return Walk(0, 4, 0);

        yield return Walk(24, 4, 0);
        yield return Walk(24, 4, -1.55f);
        Buttons(generator, 2, 1, 3, 1);
        Check(!generator.IsSolved, "El arranque incorrecto reinicia la secuencia");
        Buttons(generator, 2, 3, 1);
        Check(generator.IsSolved && !circuit.IsSolved, "Generador encendido");
        yield return Walk(24, 4, 0);
        yield return Walk(16, 4, 0);
        yield return Walk(16, 4, -1.55f);
        Buttons(circuit, 2);
        Check(!circuit.IsSolved, "Combinación incorrecta del circuito");
        Buttons(circuit, 2, 1, 3);
        Check(circuit.IsSolved && upperDoor.IsLocked, "Circuito listo, falta recoger la llave");
        yield return Walk(16, 4, 0);
        yield return Walk(0, 4, 0);
        yield return Walk(0, 4, 1.55f);
        Use(key);
        Check(key.Collected && !upperDoor.IsLocked, "Llave recogida");
        yield return Walk(0, 4, 0);
        yield return Walk(8, 4, 0);
        yield return Walk(8, 4, -1.6f);
        Use(upperDoor);
        Check(upperDoor.IsOpen, "Apertura del acceso al piso 3");
        yield return new WaitForSeconds(.6f);
        yield return Stairs(8, -1, 4);

        yield return Walk(8, 8, 8.8f);
        yield return Walk(26.5f, 8, 8.8f);
        yield return Walk(26.5f, 8, 17.2f);
        yield return Walk(20, 8, 17.2f);
        var file = Object.FindObjectsByType<DocumentItem>(FindObjectsSortMode.None)
            .OrderBy(item => Vector3.Distance(item.transform.position, new(18, 9, 17.2f))).First();
        Use(file);
        Check(ui.IsDocumentOpen && !ui.endingPanel.activeSelf, "Lectura del expediente en piso 3");
        yield return null;
        ui.CloseDocumentPanel();
        yield return Walk(26.5f, 8, 17.6f);
        var pad3 = Object.FindObjectsByType<KeypadPuzzle>(FindObjectsSortMode.None)
            .OrderBy(p => Vector3.Distance(p.transform.position, body.transform.position)).First();
        Use(pad3);
        Enter(pad3, "0317");
        Check(pad3.IsSolved, "Teclado al piso 4 (0317)");
        game.movement.enabled = false;
        yield return new WaitForSeconds(.6f);
        yield return Stairs(26.5f, 1, 8);

        yield return Walk(26.5f, 12, 16f);
        yield return Walk(7f, 12, 16f);
        yield return Walk(7f, 12, 14.3f);
        var pad4 = Object.FindObjectsByType<KeypadPuzzle>(FindObjectsSortMode.None)
            .OrderBy(p => Vector3.Distance(p.transform.position, body.transform.position)).First();
        Use(pad4);
        Enter(pad4, "4019");
        Check(pad4.IsSolved, "Teclado a la Morgue (4019)");
        game.movement.enabled = false;
        yield return new WaitForSeconds(.6f);
        yield return Stairs(7f, -1, 12);

        yield return Walk(7f, 16, 16f);
        yield return Walk(25.2f, 16, 16f);
        var bodyDoc = Object.FindObjectsByType<DocumentItem>(FindObjectsSortMode.None)
            .OrderBy(item => Vector3.Distance(item.transform.position, new(27.2f, 17f, 16f))).First();
        Use(bodyDoc);
        Check(ui.IsDocumentOpen && !ui.endingPanel.activeSelf, "Examen del cuerpo quemado en la Morgue");
        yield return null;
        ui.CloseDocumentPanel();
        yield return new WaitForSeconds(7.2f);
        Check(ui.endingPanel.activeSelf, "Final de descanso en paz al examinar el cuerpo");
        result ??= "ÉXITO. Recorrido completo de cinco pisos hasta la Morgue.";
    }
}
#endif
