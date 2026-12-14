using UnityEngine;

// Dispara ruidos lejanos al azar por el hospital para mantener la tension incluso cuando no hay nadie cerca
public sealed class HorrorAmbience : MonoBehaviour
{
    public Transform player;
    public AudioClip[] eerieClips;
    [SerializeField] private float minDelay = 16f;
    [SerializeField] private float maxDelay = 32f;

    private AudioSource emitter;
    private GameManager game;
    private float timer;
    private int lastIndex = -1;

    private void Start()
    {
        game = GameManager.Instance;
        emitter = gameObject.AddComponent<AudioSource>();
        emitter.spatialBlend = 1f;
        emitter.minDistance = 4f;
        emitter.maxDistance = 26f;
        emitter.rolloffMode = AudioRolloffMode.Linear;
        timer = Random.Range(10f, 18f);
    }

    private void Update()
    {
        if (player == null || eerieClips == null || eerieClips.Length == 0) return;
        if (game != null && (game.IsPaused || game.IsEnded)) return;

        timer -= Time.deltaTime;
        if (timer > 0f) return;

        timer = Random.Range(minDelay, maxDelay);

        int idx = Random.Range(0, eerieClips.Length);
        if (eerieClips.Length > 1 && idx == lastIndex) idx = (idx + 1) % eerieClips.Length;
        lastIndex = idx;

        // Coloca la fuente a unos metros fuera de vista para que el sonido venga de algun pasillo
        float ang = Random.Range(0f, Mathf.PI * 2f);
        float dist = Random.Range(7f, 14f);
        transform.position = player.position + new Vector3(Mathf.Cos(ang) * dist, Random.Range(0.2f, 1.8f), Mathf.Sin(ang) * dist);
        emitter.pitch = Random.Range(0.86f, 1.04f);
        emitter.PlayOneShot(eerieClips[idx], Random.Range(0.28f, 0.48f));
    }
}
