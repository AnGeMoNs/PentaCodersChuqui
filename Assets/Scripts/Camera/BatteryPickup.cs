using UnityEngine;

// Pila recogible que suma carga a la camara del jugador
public class BatteryPickup : Interactable
{
    [SerializeField] private float chargeAmount = 40f;
    [SerializeField] private AudioClip pickupClip;

    public override void Interact(PlayerInteraction player)
    {
        CameraBattery battery = player.GetComponent<CameraBattery>();
        if (battery == null) return;

        int before = Mathf.CeilToInt(battery.ChargePercent);
        if (!battery.Recharge(chargeAmount))
        {
            UIManager.Instance.ShowMessage("La batería ya está al máximo.", 2f);
            return;
        }

        AudioManager.Instance.PlaySFX(pickupClip);
        UIManager.Instance.ShowMessage("Batería recargada +" + (Mathf.CeilToInt(battery.ChargePercent) - before) + "%", 2.5f);
        gameObject.SetActive(false);
    }
}
