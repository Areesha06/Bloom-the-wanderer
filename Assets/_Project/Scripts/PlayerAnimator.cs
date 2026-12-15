using UnityEngine;

public class PlayerAnimator : MonoBehaviour
{
    public SpriteRenderer sr; // ok so this is used to show and change plaer sprites
    public Sprite[] idle; // array with all idle aniation frame
    public Sprite[] run; // array with running animation frames
    public Sprite[] jump; // array with jumping animation frame
    public Sprite[] fall; // array with faling animtion frame
    public Sprite[] blast; // array withh attack animation frames
    public float fps = 8f; // speed of normal animation, like the frames persec
    public float blastFps = 14f; // attack anmation play faster
    public bool faceLeftByDefault = false; // ok so this decide which direction player face at start
    private PlayerController pc; // player contoeroller
    private Rigidbody2D rb; //and player rigidbody
    private Sprite[] current; // store animation currently playing
    private float timer; // keep track of animtion time
    private float attackTimer = -1f; // minus mean attack animation is not playing

    void Awake()
    {
        pc = GetComponent<PlayerController>(); // get playercontroller attached to same object
        rb = GetComponent<Rigidbody2D>(); // get rigidbofy for it as well
    }
    public void PlayAttack()
    {
        if (blast == null || blast.Length == 0) return; // check if attack animation frames exist
        attackTimer = 0f; // start attack animtion from first frame
    }
    void Update()
    {
        if (sr == null) return; // stop here if sprite renderer is mssing
        bool facingLeft = pc.FacingDirection < 0f; // check if player is facing left
        sr.flipX = faceLeftByDefault ? !facingLeft : facingLeft; // flip sprite base on player direction and start facing side
        if (attackTimer >= 0f) // check if attack animaton is currently play
        {
            int i = (int)(attackTimer*blastFps); // calclating which attack frame should show
            if (i < blast.Length) // check if there are stiill attack frame left
            {
                sr.sprite = blast[i]; // show current attack frame
                attackTimer += Time.deltaTime; // update attack timer
                return; 
            }
            attackTimer = -1f; // mark attack animation as finished
            current = null; // and thwen reset curr animation so normal animation can start again
        }
        Vector2 v = rb.linearVelocity; // get curr player velocity
        Sprite[] next; // store which animation should plaay next
        if (!pc.IsGrounded) // check if player is in air
            next = (v.y > 0.1f || fall == null || fall.Length == 0) ? jump : fall; // play jump if going up and fall if going down, if fall frames are mising then jump animation is used
        else if (Mathf.Abs(v.x) > 0.1f && run != null && run.Length > 0) // ok so basicaly this check if player is moving horizontlly and run animation exists
            next = run; // play run animation
        else
            next =idle; // if player is not moving then play idle animtion
        if (next != current) // check if animation has changed
        {
            current = next; // update current animation
            timer = 0f; // restart animation from first frame
        }
        if (current == null || current.Length == 0) return; // stop if curr animation has no frame
        timer += Time.deltaTime; // add time passed since last frame
        int index = (int)(timer*fps)%current.Length; // ok so this calculate frame index and loop back to start after last frame
        sr.sprite = current[index]; // shpw selected animation frame
    }
}