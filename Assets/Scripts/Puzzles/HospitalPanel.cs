using UnityEngine;

// Paneles del piso 2: primero se arranca el generador y despues se encienden los tres pilotos del circuito
public sealed class HospitalPanel : MonoBehaviour
{
    [SerializeField] private HospitalPanel generator;
    [SerializeField] private Renderer[] indicators;
    [SerializeField] private Material dark;
    [SerializeField] private Material lit;
    [SerializeField] private AudioClip clickClip;
    [SerializeField] private AudioClip successClip;
    [SerializeField] private AudioClip errorClip;

    // Orden correcto para arrancar el generador (en pantalla van del 1 al 3)
    private static readonly int[] StartSequence = { 2, 3, 1 };
    private readonly bool[] active = new bool[3];
    private HospitalPanel circuit;
    private int step;

    public bool IsSolved { get; private set; }
    public bool IsGenerator => generator == null;

    public void Configure(HospitalPanel previous, Renderer[] lights, Material off, Material on,
        AudioClip press = null, AudioClip success = null, AudioClip error = null)
    {
        generator = previous;
        indicators = lights;
        dark = off;
        lit = on;
        clickClip = press;
        successClip = success;
        errorClip = error;
        Connect();
    }

    private void Start() => Connect();

    private void Connect()
    {
        if (generator != null && generator.circuit != this)
        {
            generator.circuit = this;
            active[1] = generator.IsSolved;
        }
        RefreshLights();
    }

    public void Press(int index)
    {
        if (index < 0 || index >= active.Length || IsSolved) return;

        if (IsGenerator) StartGenerator(index);
        else if (generator.IsSolved) ToggleCircuit(index);
        else Feedback("Sin corriente. Activa el generador del panel 01.", errorClip);
    }

    private void StartGenerator(int index)
    {
        if (index + 1 != StartSequence[step])
        {
            step = 0;
            System.Array.Clear(active, 0, active.Length);
            Feedback("Arranque fallido. Repite la secuencia desde el principio.", errorClip);
        }
        else
        {
            active[index] = true;
            step++;
            IsSolved = step == StartSequence.Length;
            if (IsSolved)
            {
                if (circuit != null)
                {
                    circuit.active[1] = true;
                    circuit.RefreshLights();
                }
                Feedback("Generador en marcha. Enciende los tres pilotos del panel 02.", successClip);
            }
            else Feedback($"Arranque del generador   {step} / {StartSequence.Length}", clickClip);
        }
        RefreshLights();
    }

    private void ToggleCircuit(int index)
    {
        // Cada interruptor invierte su luz y las luces vecinas
        for (int i = 0; i < active.Length; i++)
            if (Mathf.Abs(index - i) <= 1) active[i] = !active[i];

        IsSolved = active[0] && active[1] && active[2];
        RefreshLights();

        if (IsSolved) Feedback("Circuito restablecido. Recoge la llave del piso 3.", successClip);
        else Feedback($"Pilotos   1 {State(0)}     2 {State(1)}     3 {State(2)}", clickClip);
    }

    private string State(int index) => active[index] ? "encendido" : "apagado";

    private void RefreshLights()
    {
        if (indicators == null) return;
        for (int i = 0; i < indicators.Length && i < active.Length; i++)
            if (indicators[i] != null) indicators[i].sharedMaterial = active[i] ? lit : dark;
    }

    private static void Feedback(string message, AudioClip clip)
    {
        AudioManager.Instance.PlaySFX(clip);
        UIManager.Instance.ShowMessage(message);
    }
}
