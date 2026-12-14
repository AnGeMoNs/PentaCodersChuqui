using UnityEngine;

// Texto oculto en la pared que solo se ve al activar la vision nocturna
public sealed class HiddenCode : MonoBehaviour
{
    private GameObject label;

    private void Awake()
    {
        label = transform.GetChild(0).gameObject;
        SetRevealed(false);
    }

    public void SetRevealed(bool revealed)
    {
        if (label == null) label = transform.GetChild(0).gameObject;
        if (label.activeSelf != revealed) label.SetActive(revealed);
    }
}
