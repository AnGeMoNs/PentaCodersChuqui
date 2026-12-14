using UnityEngine;
using UnityEngine.InputSystem;

// Movimiento en primera persona: caminar, correr con estamina, agacharse y mirar desde un casillero
[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Velocidades")]
    [SerializeField] private float walkSpeed = 2.7f;
    [SerializeField] private float runSpeed = 5.0f;
    [SerializeField] private float crouchSpeed = 1.4f;
    [SerializeField] private float gravity = -9.81f;

    [Header("Estamina")]
    [SerializeField] private float maxStamina = 100f;
    [SerializeField] private float staminaDrain = 24f;
    [SerializeField] private float staminaRegen = 14f;
    [SerializeField] private float minStaminaToRun = 25f;

    [Header("Camara y Mouse")]
    public Transform cameraHolder;
    [SerializeField] private float mouseSensitivity = 0.12f;
    [SerializeField] private float maxLookAngle = 80f;

    [Header("Agacharse")]
    [SerializeField] private float standHeight = 1.8f;
    [SerializeField] private float crouchHeight = 1.0f;
    [SerializeField] private float standCameraY = 1.65f;
    [SerializeField] private float crouchCameraY = 0.9f;
    [SerializeField] private float crouchSpeedLerp = 8f;

    [Header("Sonidos")]
    public AudioSource footstepSource;
    public AudioClip[] footstepClips;
    public AudioClip tiredClip;
    [SerializeField] private float walkStepTime = 0.52f;
    [SerializeField] private float runStepTime = 0.32f;

    private CharacterController _controller;
    private UIManager _ui;
    private AudioManager _audio;
    private float _verticalVelocity;
    private float _pitch;
    private float _stepTimer;
    private float _currentCamY;
    private float _currentStamina;
    private bool _isRunning;
    private bool _isCrouching;
    private bool _isExhausted;
    private bool _isHiding;
    private float _hideBaseYaw;
    private float _hideYawOffset;

    private void Awake()
    {
        _controller = GetComponent<CharacterController>();
        _currentCamY = standCameraY;
        _currentStamina = maxStamina;
    }

    private void Start()
    {
        _ui = UIManager.Instance;
        _audio = AudioManager.Instance;
        _ui.UpdateStamina(1f, false);
    }

    private void Update()
    {
        RotateView();
        if (_isHiding)
        {
            _isRunning = false;
            if (cameraHolder != null)
            {
                _currentCamY = Mathf.Lerp(_currentCamY, 1.58f, crouchSpeedLerp * Time.deltaTime);
                cameraHolder.localPosition = new Vector3(0f, _currentCamY, 0f);
            }
            UpdateStamina();
            return;
        }
        UpdateCrouch();
        MovePlayer();
        UpdateStamina();
    }

    // Bloquea el desplazamiento al esconderse y deja mirar solo hacia la puerta del casillero
    public void SetHiding(bool hiding, Vector3 lookForward)
    {
        _isHiding = hiding;
        _isRunning = false;
        _isCrouching = false;
        if (hiding)
        {
            Vector3 flat = lookForward;
            flat.y = 0f;
            if (flat.sqrMagnitude > 0.001f)
                _hideBaseYaw = Quaternion.LookRotation(flat.normalized, Vector3.up).eulerAngles.y;
            _hideYawOffset = 0f;
            _pitch = Mathf.Clamp(_pitch, -22f, 22f);
            if (_controller != null)
            {
                _controller.height = standHeight;
                _controller.center = new Vector3(0f, standHeight * 0.5f, 0f);
            }
        }
    }

    private void RotateView()
    {
        if (Mouse.current == null || cameraHolder == null) return;

        Vector2 delta = Mouse.current.delta.ReadValue() * mouseSensitivity;
        if (_isHiding)
        {
            _hideYawOffset = Mathf.Clamp(_hideYawOffset + delta.x, -42f, 42f);
            transform.eulerAngles = new Vector3(0f, _hideBaseYaw + _hideYawOffset, 0f);
            _pitch = Mathf.Clamp(_pitch - delta.y, -22f, 22f);
            cameraHolder.localEulerAngles = new Vector3(_pitch, 0f, 0f);
            return;
        }

        transform.Rotate(0f, delta.x, 0f);
        _pitch = Mathf.Clamp(_pitch - delta.y, -maxLookAngle, maxLookAngle);
        cameraHolder.localEulerAngles = new Vector3(_pitch, 0f, 0f);
    }

    private void UpdateCrouch()
    {
        Keyboard kb = Keyboard.current;
        if (kb == null) return;

        bool crouchInput = kb.leftCtrlKey.isPressed || kb.rightCtrlKey.isPressed;

        // Si hay techo bajo arriba no deja levantarse
        if (!crouchInput && _isCrouching)
        {
            Vector3 origin = transform.position + Vector3.up * crouchHeight;
            float dist = standHeight - crouchHeight;
            if (Physics.SphereCast(origin, _controller.radius * 0.85f, Vector3.up, out _, dist, ~0, QueryTriggerInteraction.Ignore))
                crouchInput = true;
        }

        _isCrouching = crouchInput;

        float targetH = _isCrouching ? crouchHeight : standHeight;
        if (Mathf.Abs(_controller.height - targetH) > 0.01f)
        {
            _controller.height = Mathf.Lerp(_controller.height, targetH, crouchSpeedLerp * Time.deltaTime);
            _controller.center = new Vector3(0f, _controller.height * 0.5f, 0f);
        }

        float targetCamY = _isCrouching ? crouchCameraY : standCameraY;
        _currentCamY = Mathf.Lerp(_currentCamY, targetCamY, crouchSpeedLerp * Time.deltaTime);
        if (cameraHolder != null)
            cameraHolder.localPosition = new Vector3(0f, _currentCamY, 0f);
    }

    private void MovePlayer()
    {
        Keyboard kb = Keyboard.current;
        if (kb == null) return;

        float x = kb.dKey.ReadValue() - kb.aKey.ReadValue();
        float z = kb.wKey.ReadValue() - kb.sKey.ReadValue();
        Vector3 dir = (transform.right * x + transform.forward * z).normalized;

        bool wantsRun = (kb.leftShiftKey.isPressed || kb.rightShiftKey.isPressed) && z > 0f && !_isCrouching;
        _isRunning = wantsRun && !_isExhausted && _currentStamina > 0f;

        float speed = _isCrouching ? crouchSpeed : (_isRunning ? runSpeed : walkSpeed);

        if (_controller.isGrounded && _verticalVelocity < 0f)
            _verticalVelocity = -2f;
        _verticalVelocity += gravity * Time.deltaTime;

        Vector3 velocity = dir * speed;
        velocity.y = _verticalVelocity;
        _controller.Move(velocity * Time.deltaTime);

        PlayFootsteps(dir.sqrMagnitude > 0.05f && _controller.isGrounded);
    }

    private void UpdateStamina()
    {
        if (!_isRunning && _currentStamina >= maxStamina) return;
        float rate = _isRunning ? -staminaDrain : staminaRegen;
        _currentStamina = Mathf.Clamp(_currentStamina + rate * Time.deltaTime, 0, maxStamina);
        if (_currentStamina <= 0f && !_isExhausted)
        {
            _isExhausted = true;
            _audio.PlaySFX(tiredClip, .7f);
            _ui.ShowMessage("Descansa antes de volver a correr.", 2f);
        }
        if (_currentStamina >= minStaminaToRun) _isExhausted = false;

        _ui.UpdateStamina(_currentStamina / maxStamina, _isExhausted);
    }

    private void PlayFootsteps(bool moving)
    {
        if (!moving || footstepSource == null || footstepClips == null || footstepClips.Length == 0)
        {
            _stepTimer = 0f;
            return;
        }

        float interval = _isRunning ? runStepTime : (_isCrouching ? walkStepTime * 1.4f : walkStepTime);
        _stepTimer += Time.deltaTime;

        if (_stepTimer >= interval)
        {
            _stepTimer = 0f;
            AudioClip clip = footstepClips[Random.Range(0, footstepClips.Length)];
            footstepSource.pitch = Random.Range(0.9f, 1.08f);
            footstepSource.PlayOneShot(clip, _isCrouching ? 0.35f : (_isRunning ? 0.95f : 0.65f));
        }
    }

    public bool IsRunning => _isRunning;
    public bool IsCrouching => _isCrouching;
    public bool IsHiding => _isHiding;
    public float StaminaNormalized => _currentStamina / maxStamina;
}
