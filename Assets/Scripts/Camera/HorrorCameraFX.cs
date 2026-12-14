using UnityEngine;

// Agrega balanceo leve al caminar y temblor de camara cuando Sebastian esta cerca
public sealed class HorrorCameraFX : MonoBehaviour
{
    public PlayerMovement movement;
    public SebastianGhost ghost;
    public Transform cameraTransform;

    [SerializeField] private float walkBobFreq = 7.2f;
    [SerializeField] private float runBobFreq = 11.5f;
    [SerializeField] private float walkBobAmp = 0.022f;
    [SerializeField] private float runBobAmp = 0.045f;
    [SerializeField] private float maxFearShake = 0.014f;

    private CharacterController controller;
    private GameManager game;
    private Vector3 baseLocalPos;
    private float bobPhase;
    private float fearLevel;

    private void Start()
    {
        game = GameManager.Instance;
        if (movement != null) controller = movement.GetComponent<CharacterController>();
        if (cameraTransform != null) baseLocalPos = cameraTransform.localPosition;
    }

    private void LateUpdate()
    {
        if (cameraTransform == null || movement == null) return;
        if (game != null && (game.IsPaused || game.IsEnded))
        {
            cameraTransform.localPosition = Vector3.Lerp(cameraTransform.localPosition, baseLocalPos, Time.deltaTime * 10f);
            return;
        }

        Vector3 offset = Vector3.zero;

        // Balanceo suave al moverse fuera de un casillero
        if (controller != null && !movement.IsHiding && controller.isGrounded)
        {
            Vector3 horiz = controller.velocity;
            horiz.y = 0f;
            float speed = horiz.magnitude;
            if (speed > 0.35f)
            {
                bool running = movement.IsRunning;
                float freq = running ? runBobFreq : walkBobFreq;
                float amp = movement.IsCrouching ? walkBobAmp * 0.5f : (running ? runBobAmp : walkBobAmp);
                bobPhase += Time.deltaTime * freq;
                offset.y += Mathf.Sin(bobPhase) * amp;
                offset.x += Mathf.Cos(bobPhase * 0.5f) * amp * 0.55f;
            }
            else
            {
                bobPhase = 0f;
            }
        }

        // Temblor nervioso de camara segun que tan cerca o agresivo este Sebastian
        float targetFear = ghost != null ? ghost.FearIntensity : 0f;
        fearLevel = Mathf.MoveTowards(fearLevel, targetFear, Time.deltaTime * 2.5f);
        if (fearLevel > 0.02f)
        {
            float t = Time.time * 27f;
            float amp = fearLevel * maxFearShake;
            offset.x += (Mathf.PerlinNoise(t, 1.3f) - 0.5f) * 2f * amp;
            offset.y += (Mathf.PerlinNoise(3.7f, t) - 0.5f) * 2f * amp;
        }

        cameraTransform.localPosition = Vector3.Lerp(cameraTransform.localPosition, baseLocalPos + offset, Time.deltaTime * 14f);
    }
}
