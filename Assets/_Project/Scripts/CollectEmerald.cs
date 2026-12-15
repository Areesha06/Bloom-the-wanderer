using UnityEngine;

public class CollectEmerald : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other) //when were near emenrald
    {
        if (other.CompareTag("Player")) // check if object is us
        {
            Inventory.Instance.hasEmerald =true; // mark emerald as collcted in inventory.
            AudioManager.PlaySfx(Sfx.Pickup); // palu pickup sfx
            Destroy(gameObject); // remoce emerald
        }
    }
}