using UnityEngine;

public class RoomDoor : Interactable
{
    public Transform destination; // this is where player will be appear when they enter door
    public bool setAsRespawnPoint = true; // so this decide if this door should also become our new respawn point
    public bool requiresRedShard = false; // this checks if player need a red shard to unlock this door
    public bool requiresBlueShard = false; // this checks if player need a blue shard to unlock this door
    public string doorPrompt = "Press E to enter"; // interaction prompt that shows near door

    void Awake()
    {prompt = doorPrompt; // ok so here we set prompt to our door prompt so it shows press e to enter
    }

    public override void Interact()
    {GameUI ui = GameUI.Instance; // get our shared gameui instace so we can show mesages
        if (destination == null) // check if we have a destinatin assigned in unity inspector
        {ui.ShowMessage("This door is locked for now."); // if theres no destination then show that door is locked
            return; 
        }
        if (requiresRedShard && Inventory.Instance.redShards <= 0) // check if dooor needs red shard and player doesnt have any
        {ui.ShowMessage("Find the red shards first!"); // show locked mesage to player
            return;
        }
        if (requiresBlueShard && Inventory.Instance.blueShards <= 0) // check if dooor needs blue shard and player doesnt have any
        {ui.ShowMessage("Get the blue shards from the wizard!"); // show locked mesage to player
            return;
        }
        PlayerController pc = FindFirstObjectByType<PlayerController>(); // find player controler in our scene
        if (pc == null) return; // if player doesnt exist then stop here
        AudioManager.PlaySfx(Sfx.Door); // play door sfx when player enters
        pc.transform.position = destination.position; // move player to destination pos
        Rigidbody2D rb = pc.GetComponent<Rigidbody2D>(); // get player rigidbofy so we can stop any movement after teloporintg
        if (rb != null) rb.linearVelocity = Vector2.zero; // reset velocity so player doesnt keep moving after telport
        if (setAsRespawnPoint) // check if this door shhould become our new respawn point
        {PlayerHealth ph = pc.GetComponent<PlayerHealth>(); // get player health script
            if (ph != null) ph.SetRespawnPoint(destination); // now if health script exists then save this location as respawn point
        }
        CameraFollow cam = FindFirstObjectByType<CameraFollow>(); // find camera follow script in scene
        if (cam != null) cam.SnapToTarget(); // this make camera snap to plaer at new location
    }
}