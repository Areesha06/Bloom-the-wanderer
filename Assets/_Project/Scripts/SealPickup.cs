using UnityEngine;

public class SealPickup : MonoBehaviour
{
    public GameObject[] mustBeCleared;
    private float nextMessage;

    bool AllCleared()
    {
        foreach (GameObject g in mustBeCleared)
            if (g != null) return false;
        return true;
    }

    void OnTriggerStay2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        if (!AllCleared())
        {
            if (Time.time >= nextMessage)
            {
                nextMessage = Time.time + 3f;
                GameUI.Instance.ShowMessage("The seal is buried under webs and spiders!");
            }
            return;
        }

        Inventory.Instance.hasSeal = true;
        GameUI.Instance.ShowMessage("You found the royal seal!");
        AudioManager.PlaySfx(Sfx.Pickup);
        Destroy(gameObject);
    }
}