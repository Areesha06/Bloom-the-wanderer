using UnityEngine;

public class MusicZone : MonoBehaviour
{
    public AudioClip music;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && AudioManager.Instance != null)
            AudioManager.Instance.PlayMusic(music);
    }
}