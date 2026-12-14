using UnityEngine;

// Dispara un sonido ambiental una sola vez cuando el jugador pasa por la zona
[RequireComponent(typeof(AudioSource))]
public sealed class WardSound : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        GetComponent<AudioSource>().Play();
        GetComponent<Collider>().enabled = false;
    }
}
