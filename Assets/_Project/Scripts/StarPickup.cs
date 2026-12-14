using UnityEngine;

public class StarPickup : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        Inventory.Instance.hasStar = true;
        GameUI.Instance.ShowMessage("You captured a star!");
        AudioManager.PlaySfx(Sfx.Pickup);
        Destroy(gameObject);
    }
}