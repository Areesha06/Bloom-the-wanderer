using UnityEngine;

public class MessageZone : MonoBehaviour
{
    [TextArea] public string message; //message to show
    public float seconds = 4f; //for how long
    private bool shown; //if shown already or not

    void OnTriggerEnter2D(Collider2D other) //when we enter zone
    {
        if (shown || !other.CompareTag("Player")) return; //if already shown before to us, do nothing
        shown =true; //else shown is tru
        GameUI.Instance.ShowMessage(message, seconds); // and show usmessage
    }
}