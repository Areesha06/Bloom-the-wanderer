using UnityEngine;

public class ClueItem : Interactable
{
    public string clueTitle = "Clue"; //title or name of clue
    [TextArea(3, 8)] public string clueBody; //stores clue description
    void Reset() { prompt = "Press E to read"; } //when player approcahes clue

    public override void Interact() //when inetrect with clue
    {
        AudioManager.PlaySfx(Sfx.Clue); //play sound effect
        bool isNew = Inventory.Instance.AddClue(clueTitle, clueBody); //add clue to inventory
        GameUI.Instance.ShowClue(clueTitle, clueBody); //show clue on screen
        if (isNew) GameUI.Instance.ShowMessage("Clue added to inventory"); //after closing show message, but only if clue is added first time
    }
}