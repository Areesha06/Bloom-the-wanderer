using UnityEngine;

public class MessageZone : MonoBehaviour
{
    [TextArea] public string message;
    public float seconds = 4f;
    private bool shown;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (shown || !other.CompareTag("Player")) return;
        shown = true;
        GameUI.Instance.ShowMessage(message, seconds);
    }
}