using UnityEngine;
using UnityEngine.Rendering;

// Controla el filtro verde de vision nocturna, la luz infrarroja y las pistas ocultas
public class NightVisionController : MonoBehaviour
{
    [Header("Referencias")]
    public CameraBattery battery;
    public Volume nightVisionVolume;
    public Light infraredLight;
    public HiddenCode[] hiddenCodes;

    [Header("Niebla")]
    [SerializeField] private float normalFogDensity = 0.066f;
    [SerializeField] private float nightVisionFogDensity = 0.025f;

    [Header("Sonidos")]
    public AudioSource audioSource;
    public AudioClip turnOnClip;
    public AudioClip turnOffClip;
    public AudioClip noBatteryClip;

    private UIManager _ui;
    private bool _isActive;

    private void Start()
    {
        _ui = UIManager.Instance;
        ApplyNightVision(false);
    }

    private void Update()
    {
        if (_isActive && !battery.HasCharge)
        {
            TurnOff();
            _ui.ShowMessage("Batería agotada. Espera unos segundos o busca una pila.", 3f);
        }
    }

    public void Toggle()
    {
        if (_isActive) TurnOff();
        else TurnOn();
    }

    public void TurnOn()
    {
        if (!battery.HasCharge)
        {
            if (audioSource != null && noBatteryClip != null) audioSource.PlayOneShot(noBatteryClip);
            _ui.ShowMessage("Sin batería en la cámara.", 2.5f);
            return;
        }

        if (audioSource != null && turnOnClip != null) audioSource.PlayOneShot(turnOnClip);
        ApplyNightVision(true);
    }

    public void TurnOff()
    {
        if (!_isActive) return;

        if (audioSource != null && turnOffClip != null) audioSource.PlayOneShot(turnOffClip);
        ApplyNightVision(false);
    }

    // Enciende o apaga todo el paquete de vision nocturna de una sola vez
    private void ApplyNightVision(bool active)
    {
        _isActive = active;

        if (nightVisionVolume != null) nightVisionVolume.weight = active ? 1f : 0f;
        if (infraredLight != null) infraredLight.enabled = active;

        RenderSettings.fogDensity = active ? nightVisionFogDensity : normalFogDensity;

        if (battery != null) battery.SetDraining(active);
        if (_ui != null) _ui.ShowNightVisionOverlay(active);

        if (hiddenCodes == null) return;
        for (int i = 0; i < hiddenCodes.Length; i++)
        {
            if (hiddenCodes[i] != null) hiddenCodes[i].SetRevealed(active);
        }
    }

    public bool IsActive => _isActive;
}
