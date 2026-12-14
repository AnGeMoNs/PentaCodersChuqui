using UnityEngine;

// Nota o registro legible; si es el final dispara la secuencia de cierre
public sealed class DocumentItem : Interactable
{
    [SerializeField] private string documentTitle = "Nota";
    [SerializeField, TextArea(4, 10)] private string documentBody;
    [SerializeField] private bool isFinalExpediente;
    [SerializeField] private AudioClip readClip;
    private bool alreadyRead;

    public void Configure(string prompt, string title, string body, bool isFinal = false)
    {
        interactionText = prompt;
        documentTitle = title;
        documentBody = body;
        isFinalExpediente = isFinal;
    }

    public override void Interact(PlayerInteraction player)
    {
        if (!alreadyRead)
        {
            alreadyRead = true;
            GameManager.Instance.RegisterDocumentRead();
        }
        AudioManager.Instance.PlaySFX(readClip);
        GameManager.Instance.SetGameplayInputEnabled(false);
        UIManager.Instance.OpenDocumentPanel(documentTitle, documentBody, OnClosed);
    }

    private void OnClosed()
    {
        if (isFinalExpediente) GameManager.Instance.TriggerEndingSequence();
        else GameManager.Instance.SetGameplayInputEnabled(true);
    }
}
