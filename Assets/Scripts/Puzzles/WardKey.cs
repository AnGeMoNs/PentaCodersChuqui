using UnityEngine;

// Llave retenida por seguro electrico en el piso 2 que desbloquea la subida a Pediatria
public sealed class WardKey : Interactable
{
    [SerializeField] private HospitalPanel circuit;
    [SerializeField] private DoorController door;
    [SerializeField] private AudioClip pickupClip;

    public bool Collected { get; private set; }

    public void Configure(HospitalPanel circuit, DoorController door, AudioClip pickup)
    {
        this.circuit = circuit;
        this.door = door;
        pickupClip = pickup;
        door.Lock("Necesitas la llave del piso 3. Revisa los paneles 01 y 02.");
    }

    public override string GetInteractionText() =>
        circuit.IsSolved ? "Recoger llave del piso 3" : "Llave retenida";

    public override void Interact(PlayerInteraction player)
    {
        if (Collected) return;
        if (!circuit.IsSolved)
        {
            UIManager.Instance.ShowMessage("El seguro eléctrico retiene la llave. Restablece el circuito del panel 02.");
            return;
        }

        Collected = true;
        door.Unlock();
        AudioManager.Instance.PlaySFX(pickupClip);
        UIManager.Instance.ShowMessage("Tienes la llave. Usa E en la puerta al piso 3.");
        gameObject.SetActive(false);
    }
}
