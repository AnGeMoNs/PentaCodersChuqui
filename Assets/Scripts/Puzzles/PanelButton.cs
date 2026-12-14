using UnityEngine;

// Boton individual dentro de los paneles electricos del piso 2
public sealed class PanelButton : Interactable
{
    [SerializeField] private HospitalPanel panel;
    [SerializeField, Range(0, 2)] private int index;

    public void Configure(HospitalPanel panel, int index)
    {
        this.panel = panel;
        this.index = index;
    }

    public override string GetInteractionText()
    {
        if (panel.IsSolved) return panel.IsGenerator ? "Generador en marcha" : "Circuito restablecido";
        return panel.IsGenerator ? $"Pulsar botón {index + 1}" : $"Accionar interruptor {index + 1}";
    }

    public override void Interact(PlayerInteraction player) => panel.Press(index);
}
