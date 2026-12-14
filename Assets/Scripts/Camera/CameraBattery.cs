using UnityEngine;

// Maneja la carga de la camara con una reserva chica para no quedar bloqueado sin pilas
public sealed class CameraBattery : MonoBehaviour
{
    [SerializeField] private float drainPerSecond = 2f;
    [SerializeField] private float lowBatteryThreshold = 25f;
    private const float Reserve = 10f;

    public float ChargePercent { get; private set; } = 100f;
    public bool HasCharge => ChargePercent > 0f;

    private UIManager ui;
    private bool draining;
    private int lastPercent = -1;

    private void Start()
    {
        ui = UIManager.Instance;
        RefreshUI();
    }

    private void Update()
    {
        // Si esta apagada y baja del 10%, recupera despacio hasta esa reserva minima
        if (draining) ChargePercent = Mathf.Max(0, ChargePercent - drainPerSecond * Time.deltaTime);
        else if (ChargePercent < Reserve) ChargePercent = Mathf.Min(Reserve, ChargePercent + Time.deltaTime);
        else return;

        RefreshUI();
    }

    public void SetDraining(bool active) => draining = active;

    public bool Recharge(float amount)
    {
        if (ChargePercent >= 100f) return false;
        ChargePercent = Mathf.Min(100f, ChargePercent + amount);
        RefreshUI();
        return true;
    }

    private void RefreshUI()
    {
        int percent = Mathf.CeilToInt(ChargePercent);
        if (percent == lastPercent) return;
        lastPercent = percent;
        if (ui != null) ui.UpdateBattery(percent, percent <= lowBatteryThreshold);
    }
}
