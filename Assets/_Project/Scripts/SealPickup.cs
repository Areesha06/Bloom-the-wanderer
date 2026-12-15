using UnityEngine;

public class SealPickup : MonoBehaviour
{
    public GameObject[] mustBeCleared; // store obj to be removd before player collect seal
    private float nextMessage; // store time when next message allowed to appear

    bool AllCleared() // check if all required objects have been cleared
    {
        foreach (GameObject g in mustBeCleared) // go through every object in array
            if (g != null) return false; // if even one object still exis, returns false
        return true; 
    }

    void OnTriggerStay2D(Collider2D other) //if we intearct with seal
    {
        if (!other.CompareTag("Player")) return; // check if object inside trigger is uss
        if (!AllCleared()) // check if all required objects have been cleared
        {
            if (Time.time >= nextMessage) // check if enough time has passed before showing message agan
            {nextMessage = Time.time+3f; // set next allowed message time to 3 secs
                GameUI.Instance.ShowMessage( "The seal is buried under webs and spiders!");
            }
            return; 
        }
        Inventory.Instance.hasSeal = true; // set royal seal as collected in inventry
        GameUI.Instance.ShowMessage("You found the royal seal!"); 
        AudioManager.PlaySfx(Sfx.Pickup); // plau pickup sound effec
        Destroy(gameObject); // remove seal 
    }
}