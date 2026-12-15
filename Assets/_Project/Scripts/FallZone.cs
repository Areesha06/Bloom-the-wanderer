using UnityEngine;

public class FallZone : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other) // if we fall in thsi zone
    {
        PlayerHealth ph = other.GetComponent<PlayerHealth>(); // check if object entering zone has a health
        if (ph != null) ph.Respawn(); // if component exists, calls Respawn() to get player back
    }
}