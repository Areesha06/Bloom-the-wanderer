using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class PlayerInteractor : MonoBehaviour
{
    private List<Interactable> nearby = new List<Interactable>(); // so this store all objects near player that we can interract with
    void OnTriggerEnter2D(Collider2D other)
    {
        Interactable i = other.GetComponent<Interactable>(); // ok so now here we check if object we colided with has an intearctable script on it
        if (i != null && !nearby.Contains(i)) nearby.Add(i); // if it does and its not already in our list then add it
    }
    void OnTriggerExit2D(Collider2D other)
    {Interactable i = other.GetComponent<Interactable>(); // same thing, we check if object has inetarcable script
        if (i != null) nearby.Remove(i); // so if it does then remove from our list since player moved away
    }
    void Update()
    {
        GameUI ui = GameUI.Instance; // now get our shared gameui instance
        if (ui == null) return; // if theres no gameui then just retrn
        nearby.RemoveAll(x => x == null); // remove any obj from list that dont exist in game
        Interactable target = null; // this will store obj that player can crrently interact with
        foreach (Interactable i in nearby) // now we go thru all objects near player
        {if (i.CanInteract) { target = i; break; } // if object can be interacted with then make it our target and stop checkng further
        }
        if (target == null || ui.IsAnyPanelOpen) // now if theres no interactable object or any ui panel is already open
        {ui.SetPrompt(""); // sow we hide interaction prompt since player cannot interact right now
            return;
        }
        ui.SetPrompt(target.prompt); // show interaction prompt for curr object
        Keyboard kb = Keyboard.current; // get keyboard so we can check which key player press
        if (kb != null && kb.eKey.wasPressedThisFrame && Time.frameCount != ui.LastChangeFrame)
            target.Interact(); // so if player presses e and keybord exists, interact with object, also check that ui was not chaned in same frame
    }
}