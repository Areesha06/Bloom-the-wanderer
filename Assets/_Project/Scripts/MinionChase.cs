using UnityEngine; 

public class MinionChase : MonoBehaviour
{
    public float speed = 2f; // ok so this control how fast minion moves
    [SerializeField] private GameObject platform; // platform on whch minion will move back and forth 
    private Rigidbody2D rb; // store rigidbody for physics moveent
    private Collider2D platformCollider; // store platform collider to get its boundries
    private Collider2D enemyCollider; // store minion collider to calculte its width
    private float directionX = 1f; // starts moving to right

    void Start()
    {
        rb = GetComponent<Rigidbody2D>(); // get rigidbody from minion
        enemyCollider = GetComponent<Collider2D>(); // get minion collider
        if (rb != null) // check if rigidbody exists
        {rb.constraints = RigidbodyConstraints2D.FreezeRotation;} // ok so this prevent minion from rotating
        platformCollider = platform.GetComponent<Collider2D>(); // get collider from assigned platform
    }

    void FixedUpdate() // ok so now we handle minion movement using physics update
    {
        Bounds platformBounds = platformCollider.bounds; // get platform boundry in world space
        float enemyHalfWidth = enemyCollider != null ? enemyCollider.bounds.extents.x : 0f; // get half of minion width or use 0 if collider mising
        float minX = platformBounds.min.x + enemyHalfWidth; // calculate left limit so minion stay on platform
        float maxX = platformBounds.max.x - enemyHalfWidth; // calculat right limit so minion stay on platform
        if (minX > maxX) // check if platform is too small for minion width
        {minX = maxX = platformBounds.center.x;} // keep both limit at platform center
        if (Mathf.Approximately(minX, maxX)) // check if both limit are almost equal
        {rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y); // stop horizontal movment but keep vertical velocity
            return;} // stop here since minon has no space to move
        float nextX = rb.position.x +directionX*speed*Time.fixedDeltaTime; // calculate where minion will be in next moment
        if (nextX < minX) // check if minion is about to cross left limit
        {
            directionX = 1f; // so we change direction to right
            rb.position = new Vector2(minX, rb.position.y); // move minion back to left edge
        }
        else if (nextX >maxX) // so check if minion about to cross right limit
        {
            directionX = -1f; // change direction to left
            rb.position = new Vector2(maxX, rb.position.y); // move minion back to right edge
        }
        rb.linearVelocity = new Vector2(directionX*speed, rb.linearVelocity.y); // move minion in current direction while keping vertical velocity same
        if (directionX > 0) // check if minin is moving right
        {transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);} // so this make sure sprite faces right
        else // if minion is moving left
        {transform.localScale = new Vector3(-Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);} // so we flip sprite to face left
    }
    void OnCollisionEnter2D(Collision2D collision) // oks o if minion interacts with other obj
    {
        if (collision.gameObject.CompareTag("Player")) // check if collided object is player
        {collision.gameObject.SendMessage("TakeDamage", 1, SendMessageOptions.DontRequireReceiver);} // player take 1 damagee
    }
}