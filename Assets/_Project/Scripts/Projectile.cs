using UnityEngine;

public class Projectile : MonoBehaviour
{
    public float speed = 12f; // ok now this set how fast our projectile move when we shoot it
    public int damage = 1; // how much damage projectile does when it hits soemhtng
    public bool damagesPlayer = false; // this tell us if projectile is suposed to damage player or enemies
    public float lifetime = 3f; // how long projectile stays in game before we destroy it
    public LayerMask groundLayer; // this stores ground layyers so projectile can detect when it hit walls or ground
    private Rigidbody2D rb; // this gets rigidbofy so we can control movement of proectile

    void Awake()
    {rb = GetComponent<Rigidbody2D>();} // ok so here we get rigidbody from same gameobject

    void Start()
    {Destroy(gameObject, lifetime);} // destroy projectile after its time is over so it doesnt stay in game forrever
    public void Launch(Vector2 direction)
    {rb.linearVelocity = direction.normalized*speed;} // now we set its velocity based on direction and speed, normalise make sure it moves at same speed
    void OnTriggerEnter2D(Collider2D other)
    {
        if ((groundLayer.value & (1 << other.gameObject.layer)) != 0) // ok now this basically check if projectile hit something that belongs to ground layer
        {Destroy(gameObject); // if it hits ground or wall then we destroyy projectile
            return; 
        }
        if (damagesPlayer) // now if this projectile damges player
        {
            PlayerHealth ph = other.GetComponent<PlayerHealth>(); // check if object we hit has playerhealth script
            if (ph != null) // if it does then we know its plyer
            {ph.TakeDamage(damage); // apply damage to player using damage
                Destroy(gameObject); // rmove projectile after hitting player
            }
        }
        else // if projectile doesnt damage player then its for enemies
        {string hitName = other.gameObject.name.ToLower(); // get name of object we hit and convert it to lowercase for ease
            if (other.CompareTag("Enemy") || hitName.Contains("SkullGoon") || hitName.Contains("BossShield") || hitName.Contains("BossKing") || hitName.Contains("king")) // check if object is an enemy or boss
            {
                other.gameObject.SendMessage("TakeDamage", damage, SendMessageOptions.DontRequireReceiver); // send the damage fto fucnitn
                Destroy(gameObject); // destroy projectle after hitting enemy
                return; 
            }
        }
    }
}