using UnityEngine;
using System.Collections.Generic;

public class Wizard : Interactable
{
    public int blueShardsReward = 2; // how many blue shards wizard gives us after we complete her task
    private bool met; // so this leep track of wheter player has talked to wizard for first time
    private bool rewarded; // checks if wizard has already given player their reward
    void Reset() { prompt = "Press E to talk"; } // now here we set interaction prompt that shows when player gets close to wizard
    public override void Interact()
    {
        AudioManager.PlaySfx(Sfx.Wizard); // play wizard sound effect whenever player talks to her
        Inventory inv = Inventory.Instance; // get our shared inventry instace so we can check what items player has
        GameUI ui = GameUI.Instance; // get gameui so we can show dialogue and mesages
        if (!met) // check if this is first time player is talking to wizard
        {
            met = true; // mark that player has met wizard now
            ui.ShowClue("The Wizard","Ah, young Prince! The Evil Ruler stole the shards, but I saved two blue ones.\n\n" + "Help me finish my potion and they are yours. I need three things:\n" + "a missing emerald, a captured star, and a royal seal.\n\n" + "Each one is hidden behind one of the three doors. Bring them to me!"); // show wizard first dialogue and explain what items he needs
            return; 
        }
        if (rewarded) // check if player has already completed task and recieved reward
        {
            ui.ShowClue("The Wizard", "Thank you again, Prince! Drink the potion wisely. Good luck against the Evil Ruler!"); // show this dialogue if player talks to wizard again after getting reward
            return; // no need to give reward again so stop here
        }
        List<string> given = new List<string>(); // create a list to store items player gives to wizard
        if (inv.hasEmerald && !inv.gaveEmerald) { inv.hasEmerald = false; inv.gaveEmerald = true; given.Add("the emerald"); } // if player has emerald and hasnt given it yet then remove it from inventry and add it to given list
        if (inv.hasStar && !inv.gaveStar) { inv.hasStar = false;    inv.gaveStar = true;    given.Add("the star"); } // same thing here but for star
        if (inv.hasSeal && !inv.gaveSeal) { inv.hasSeal = false;    inv.gaveSeal = true;    given.Add("the seal"); } // and same for royal seal
        if (inv.gaveEmerald && inv.gaveStar && inv.gaveSeal) // check if player has given all three items to wizard
        {
            rewarded = true; // mark reward as given so player cant recieve it again
            AudioManager.PlaySfx(Sfx.Solved); // play solved sound effect since task is complete
            inv.blueShards += blueShardsReward; // add blue shards to players inventry
            inv.healthPotions += 1; // also give player one health potion as bonus
            ui.ShowClue("The Wizard",
                "You found them all! My potion is finished. Thank you, brave Prince.\n\n" + "Here are the " + blueShardsReward + " blue shards, and a health potion as a bonus.\n" + "<size=70%>(Press H to drink the potion)</size>"); // show final dialogue and tell player what rewards they recieved
            ui.ShowMessage("Received " + blueShardsReward + " blue shards and a health potion!"); // show small mesage confirming rewards
            return; 
        }
        string text = ""; // start with empty string 
        if (given.Count > 0) // check if player gave wizard atleast one item
            text = "Wonderful! Thank you for " + string.Join(" and ", given) + ".\n\n";
        text += "I still need: " + MissingList(inv) + "."; // add list of items wizard still needs
        ui.ShowClue("The Wizard", text); // show updated dialogue with remainng items
    }
    string MissingList(Inventory inv)
    {
        List<string> missing = new List<string>(); // create another list to store items that wizard hasnt recieed yet
        if (!inv.gaveEmerald) missing.Add("the missing emerald"); // if emerald hasnt been given then add it to misssing list
        if (!inv.gaveStar)    missing.Add("a captured star"); // check same thing for star
        if (!inv.gaveSeal)    missing.Add("the royal seal"); // and same for royal seal
        return string.Join(", ", missing); // combine all missing items into one string
    }
}