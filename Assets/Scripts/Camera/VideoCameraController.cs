using UnityEngine;
using UnityEngine.InputSystem;

// Maneja el visor de la videocamara, el zoom leve y el paso a vision nocturna
public class VideoCameraController : MonoBehaviour
{
    [Header("Referencias")]
    public NightVisionController nightVision;
    public Transform cameraModel;
    public Camera playerCamera;

    [Header("Posiciones")]
    [SerializeField] private Vector3 loweredPosition = new Vector3(0.28f, -0.32f, 0.42f);
    [SerializeField] private Vector3 raisedPosition = new Vector3(0.05f, -0.12f, 0.2f);
    [SerializeField] private float moveSpeed = 10f;

    [Header("Zoom")]
    [SerializeField] private float normalFieldOfView = 65f;
    [SerializeField] private float raisedFieldOfView = 55f;

    [Header("Sonidos")]
    public AudioSource audioSource;
    public AudioClip raiseClip;
    public AudioClip lowerClip;

    private UIManager _ui;
    private bool _isRaised;
    private float _recordingTime;

    private void Start()
    {
        _ui = UIManager.Instance;
        if (cameraModel != null) cameraModel.localPosition = loweredPosition;
        _ui.ShowCameraHUD(false);
    }

    private void Update()
    {
        if (Mouse.current != null && Mouse.current.rightButton.wasPressedThisFrame)
        {
            if (_isRaised) LowerCamera();
            else RaiseCamera();
        }

        if (Keyboard.current != null && Keyboard.current.fKey.wasPressedThisFrame)
        {
            if (_isRaised) nightVision.Toggle();
            else _ui.ShowMessage("Levanta la cámara (Clic derecho) para activar la visión nocturna.", 2.5f);
        }

        UpdateCameraTransition();

        if (_isRaised)
        {
            _recordingTime += Time.deltaTime;
            _ui.UpdateRecordingTime(_recordingTime);
        }
    }

    public void RaiseCamera()
    {
        _isRaised = true;
        if (audioSource != null && raiseClip != null) audioSource.PlayOneShot(raiseClip);
        _ui.ShowCameraHUD(true);
    }

    public void LowerCamera()
    {
        _isRaised = false;
        if (audioSource != null && lowerClip != null) audioSource.PlayOneShot(lowerClip);

        // Baja tambien la vision nocturna para no seguir gastando pila
        nightVision.TurnOff();
        _ui.ShowCameraHUD(false);
    }

    private void UpdateCameraTransition()
    {
        if (cameraModel != null)
        {
            Vector3 target = _isRaised ? raisedPosition : loweredPosition;
            cameraModel.localPosition = Vector3.Lerp(cameraModel.localPosition, target, moveSpeed * Time.deltaTime);

            bool hideMesh = _isRaised && (cameraModel.localPosition - raisedPosition).sqrMagnitude < 0.0025f;
            if (cameraModel.gameObject.activeSelf == hideMesh)
                cameraModel.gameObject.SetActive(!hideMesh);
        }

        if (playerCamera != null)
        {
            float targetFov = _isRaised ? raisedFieldOfView : normalFieldOfView;
            if (Mathf.Abs(playerCamera.fieldOfView - targetFov) > 0.05f)
                playerCamera.fieldOfView = Mathf.Lerp(playerCamera.fieldOfView, targetFov, moveSpeed * Time.deltaTime);
        }
    }

    public bool IsRaised => _isRaised;
}
