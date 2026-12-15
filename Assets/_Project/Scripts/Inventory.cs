using UnityEngine;
using UnityEngine.SceneManagement; //to call new scene 
using System.Collections.Generic; // ok so this is for using lists
using System.Text; // this is to build inventry text

public class Inventory : MonoBehaviour
{
    public static Inventory Instance; // ok so we are using singleton pattern so all scripts can access same inventory
    public int redShards; // store how many red shards player has
    public int blueShards; // store how many blue shards player has
    public int healthPotions; // store number of health potions
    public bool hasEmerald; // check if player has colected emerald
    public bool hasStar; // check if player has collected star
    public bool hasSeal; // check if player has collected seal
    public bool hasHeartShard; // check if player has collected heart shard
    public bool gaveEmerald; // check if emeralld was given to wizard
    public bool gaveStar; // check if star given to wizard
    public bool gaveSeal; // check if seal was given to wiizard
    private List<string> clueTitles = new List<string>(); // list that store all collected clue title
    private List<string> clueBodies = new List<string>(); // list that sttore body text for each clue

    void Awake() { Instance = this;} // set up shared inventry when game start

    public bool AddClue(string title, string body) // add new clue to inventory
    {
        if (clueTitles.Contains(title)) return false; // first check if clue already exis so we dont add same
        clueTitles.Add(title); // add clue title to list
        clueBodies.Add(body); // add clue boddy to list
        return true; // return true if clue was added succesfully
    }

    string Status(bool has, bool gave) // ok so this function check status of each potion item
    {
        if (gave) return "given to wizard"; // if item was given then show this status
        return has ? "collected" : "not found"; // else chekck if item is collected or not
    }

    public string BuildSummary() // this function build all inventory info into one text
    {
        StringBuilder sb = new StringBuilder(); //  put all inventory detail together
        sb.AppendLine("<b>INVENTORY</b>\n"); // add inventry heading
        sb.AppendLine("Red shards: " + redShards + "    Blue shards: " + blueShards +"    Health potions: " + healthPotions + "\n"); // show current shard and potion count
        sb.AppendLine("<b>Potion items</b>"); // add heading for potion items
        sb.AppendLine("Emerald: " + Status(hasEmerald, gaveEmerald)); // show emerald if collected or not
        sb.AppendLine("Star: " + Status(hasStar, gaveStar)); // show star if collected or not
        sb.AppendLine("Seal: " + Status(hasSeal, gaveSeal)+ "\n"); // show seal if collected or not
        sb.AppendLine("Heart shard: " + (hasHeartShard ? "collected" : "not found") + "\n"); // show if heart shard was cllected
        sb.AppendLine("<b>Clues</b>"); // add clues heading
        if (clueTitles.Count == 0) sb.AppendLine("(none yet)"); // if no clues were collected show none yet
        for (int i = 0; i < clueTitles.Count; i++) // go thru all collected clues
            sb.AppendLine("\n<b>" + clueTitles[i] + "</b>\n" + clueBodies[i]); // add each clue title and its body to invntory text
        return sb.ToString(); // convert content into one string and retun it
    }

    public bool HasAllShards() // check if all rose shards are collected
    {
        return redShards >= 2 &&
            blueShards >= 2 &&
            hasHeartShard == true;
    }

    public void CheckEnding() // check if player can go to ending level
    {
        if (HasAllShards())
        {
            SceneManager.LoadScene("EndingLevel");
        }
        else
        {
            Debug.Log("Some rose shards are still missing. Go back to collect all.");
        }
    }
}