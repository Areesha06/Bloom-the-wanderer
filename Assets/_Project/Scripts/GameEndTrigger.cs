using UnityEngine;

public class GameEndTrigger : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other) // if we enter triger zone
    {
        if (other.CompareTag("Player") && PauseMenu.Instance != null) // check that entering obj is us and that PauseMenu exist
            PauseMenu.Instance.ShowEnd(); // show gamee ending screen
    }
}