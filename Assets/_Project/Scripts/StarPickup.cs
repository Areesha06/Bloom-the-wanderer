using UnityEngine;

public class StarPickup : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other) // run when another object interact with starcollider
    {
        if (!other.CompareTag("Player")) return; // check if object entering is player
        Inventory.Instance.hasStar = true; // uodate inventory to show player has collected star
        GameUI.Instance.ShowMessage("You captured a star!"); 
        AudioManager.PlaySfx(Sfx.Pickup); // plau pickup sound effects
        Destroy(gameObject); // remoce collected star from scene
    }
}