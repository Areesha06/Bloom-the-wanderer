using UnityEngine; 
using UnityEngine.InputSystem; // ok so, this is for keyboard inputs

[RequireComponent(typeof(Rigidbody2D), typeof(PlayerController))] // makes sure player has rigisbody and playercontorler 
public class LibraryTopDownMovement : MonoBehaviour
{
    public float moveSpeed = 5f; // control how fast player moves inside librry
    public bool IsInLibrary { get; private set; } // check if player is inside library
    private Rigidbody2D rb; // store player rigidbody for physics movemnt
    private PlayerController playerController; //player controller
    private float normalGravity; // save normal gravity so we can restore it after leaving library
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>(); // get rigidbofy from player
        playerController = GetComponent<PlayerController>(); // get playercontroller from same object
    }
    private void FixedUpdate()
    {
        if (!IsInLibrary) // first check if player is insside library
            return; // if not then dont run top down movemmnt
        var keyboard = Keyboard.current; // get current keyboard
        if (keyboard == null || playerController.inputLocked) // check if keyboard is mising or player input is locked
        {
            rb.linearVelocity = Vector2.zero; // stop player movement
            return;
        }
        Vector2 direction = Vector2.zero; // ok so now we create direction vector and start with no movement
        if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed) // check if a or left arrow is pressed
            direction.x -=1; // move left
        if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) // check if d or right arrow is pressed
            direction.x += 1; // move right
        if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed) // check if s or down arrow is pressed
            direction.y -= 1; // move down
        if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed) // check if s or up arrow is pressed
            direction.y += 1; // move up
        rb.linearVelocity = direction.normalized*moveSpeed; // oks o we also normalize direction so diagonal movment is not faster and muliply by speed
    }
    private void OnTriggerEnter2D(Collider2D other) //basically detect when u enter library
    {
        if (IsInLibrary || other.gameObject.name != "LibraryRoomTrigger") // check if alreay inside library or entered a diffrent trigger
            return;
        normalGravity = rb.gravityScale; // save normal gravity before changing it
        IsInLibrary = true; // ok so now we mark player as inside library
        rb.gravityScale = 0f; // turn off gravity for top down movement
        rb.linearVelocity = Vector2.zero; // stop any movement when entering
    }
    private void OnTriggerExit2D(Collider2D other) // runs when player leaves library
    {
        if (!IsInLibrary || other.gameObject.name != "LibraryRoomTrigger") // check if player is not in lirary
            return; 
        IsInLibrary = false; // mark player as outsiide library
        rb.gravityScale = normalGravity; // restore gravity to its previous value
        rb.linearVelocity =Vector2.zero; // stop movemnt when leaving library
    }
}