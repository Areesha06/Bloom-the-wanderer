using UnityEngine;
using UnityEngine.InputSystem;

public class StarRoomPuzzle : MonoBehaviour
{
    public PressurePlate plate1; // this is our first pressure plate where we put heavy block
    public PressurePlate plate2; // second plate where pllayer need to stand
    public Transform player; // gets player pos so we can check how close they are
    public Transform mirror; // this is our mirroor that player needs to get close to
    public SpriteRenderer telescope; // get telescope sprite so we can change its color when puzzle is solved
    public GameObject star; // our star objct that we activate after solving puzzle
    public float interactionDistance = 6f; // how close player need to be to mirror to activate it
    public float hintDistance = 3f; // how far player can be from plate when hints stop showing
    private bool solved = false; // keep track of wheter puzzle has been solved or not
    public bool TelescopeUnlocked => solved; // this basically returns true if puzzle is solved so other scripts can check it

    void Start()
    {star.SetActive(false);} // ok so when game starts we hide star becuase player hasnt solved puzzle yet

    void Update()
    {
        if (solved) // check if puzzzle is already solved
            return;
        ShowHint(); // show player hints base on what they still need to do
        if (!plate1.isPressed || !plate2.isPressed) // check if both pressure plates are presed or not
            return; // if even one plate isnt pressed then puzzle cant be solved yet
        float distance = Vector2.Distance(player.position, mirror.position); // calculate dist between player and mirror
        if (distance > interactionDistance) // check if player is too far away from mirror
            return; 
        if (Keyboard.current != null && Keyboard.current.fKey.wasPressedThisFrame && Inventory.Instance != null && Inventory.Instance.redShards > 0) // check if f is pressed and player has atleast one red shard
        {
            solved = true; // ok so now puzzle is solved
            AudioManager.PlaySfx(Sfx.Solved); // play sfx when puzzle is completed
            telescope.color = Color.green; // change telescpe color to green so player knows its activeted
            if (GameUI.Instance != null) // check if gameui exists
                GameUI.Instance.ShowMessage("The telescope is powered on!"); // show mesage that telescope is now working
            Debug.Log("Star Room puzzle solved!"); // print in console that puzzle has been solved
        }
    }
    void ShowHint()
    {
        GameUI ui = GameUI.Instance; // get our shared gameui instace so we can show hints
        if (ui == null || ui.IsAnyPanelOpen) return; // if gameui doesnt exist or another panel is open then dont show hints
        if (Vector2.Distance(player.position, plate2.transform.position) > hintDistance) // check if player is too far from second plate
            return; // if too far then stop showing hints
        if (!plate1.isPressed) // check if frst plate has been pressed yet
            ui.SetHint("Push the heavy block onto the first plate"); 
        else if (!plate2.isPressed) // if first plate is presed then check second plate
            ui.SetHint("Stand on the second pressure plate"); 
        else if (Inventory.Instance == null || Inventory.Instance.redShards <= 0) // check if player has any red shaards in inventry
            ui.SetHint("You need the red shard to power the mirror");
        else if (Vector2.Distance(player.position, mirror.position) > interactionDistance) // check if playr is close enough to mirror
            ui.SetHint("Move closer to the mirror"); 
        else
            ui.SetHint("Press F to shine light and activate the telescope"); 
    }
}