using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))] // making sure rigidbofy is attached to player
public class PlayerController : MonoBehaviour
{
    [Header("Movement")] //to see movement settings in inspector
    public float moveSpeed = 6f; // control how fast player moves
    public float jumpForce = 12f; // control how stronng player jumps
    [Header("Ground Check")] // to see ground checkin settings
    public Transform groundCheck; // pos used to check if player is touching ground
    public float groundCheckRadius = 0.15f; // size of ground detecton circle
    public LayerMask groundLayer; // decide which layers count as ground
    private Rigidbody2D rb; // player rigidbody
    private float moveInput; // store horizotal movement input
    private bool jumpPressed; // check if jump key was presed
    private bool isGrounded; // store if player is touching ground
    public float FacingDirection { get; private set; } = 1f; // store which diection player is facing 1 right and -1 left
    public bool inputLocked; // stop player control when true
    public bool IsGrounded => isGrounded; // let other scripts read ground status

    void Awake()
    {rb = GetComponent<Rigidbody2D>();} // get rigidbofy attached to player

    void Update()
    {
        Keyboard kb = Keyboard.current; // get keyboard input
        if (kb == null) return; // so westop if keyboard is unavailable
        if (inputLocked) { moveInput = 0f; jumpPressed = false; return; } // ok so basicalyt this stop movement and jumping if control are locked
        moveInput = 0f; // reset movement input before checing keys
        if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) moveInput -= 1f; // move left when a or left arrow is held
        if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) moveInput += 1f; // move right when d or right arrow is held
        if (moveInput != 0f) FacingDirection = Mathf.Sign(moveInput); // uodate facing direction based on movemnt
        if (kb.wKey.wasPressedThisFrame || kb.upArrowKey.wasPressedThisFrame) // check if any jump key was pressed this frame
            jumpPressed = true; 
    }
    void FixedUpdate()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer); // ok soi this basicaly check if ground exists inside circle
        rb.linearVelocity = new Vector2(moveInput*moveSpeed, rb.linearVelocity.y); // changing horizontal speed while keeping current vertical speed
        if (jumpPressed && isGrounded) // so we jump only if jump was pressed and player is grounded
        {rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce); // apply upward velocity while keeping horizontal movement
            AudioManager.PlaySfx(Sfx.Jump); // play jump sfx
        }
        jumpPressed = false; // reset jump input so it does not keep jumping
    }
    void OnDrawGizmosSelected() //so this basically draw a ground detction area
    {
        if (groundCheck == null) return; // stop if groundhceck is not assigned
        Gizmos.color = Color.green; // setting colour to green
        Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius); // draw ground detction circle in scene view
    }
    public bool hasHeartShard = false; // check if player has collected heart shard
    public void EquipHeartShard()
    {hasHeartShard = true; // marking heart shard as collcted
        Debug.Log("Heart Shard equipped!");
    }
}