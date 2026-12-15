using UnityEngine;

public class MusicZone : MonoBehaviour
{
    public AudioClip music; //music we wanna play
    void OnTriggerEnter2D(Collider2D other) //if we enter music zone
    {
        if (other.CompareTag("Player") && AudioManager.Instance != null) //and if that obj is us, and we have audio manager
            AudioManager.Instance.PlayMusic(music); //playy da musicc
    }
}