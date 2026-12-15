using UnityEngine;

public class Hazard : MonoBehaviour
{
    public int damage =1; // damage spike give to us
    void OnTriggerStay2D(Collider2D other) // if were near spike
    {
        PlayerHealth health = other.GetComponent<PlayerHealth>(); // get healthh component from object inside trigger
        if (health != null) health.TakeDamage(damage); // iff component exists guve damage amount
    }
}