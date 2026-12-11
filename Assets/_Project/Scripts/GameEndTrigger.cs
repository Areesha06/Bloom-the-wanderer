using UnityEngine;

public class GameEndTrigger : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && PauseMenu.Instance != null)
            PauseMenu.Instance.ShowEnd();
    }
}