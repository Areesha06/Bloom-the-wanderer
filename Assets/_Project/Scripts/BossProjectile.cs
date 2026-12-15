using UnityEngine;

public class BossProjectile : MonoBehaviour
{
    public float speed =5f; //firebal speed
    public int damage =2; //its daamge
    private Vector2 moveDirection = Vector2.left; //inital direction of movment

    void Start()
    {Destroy(gameObject, 4f);} //destroy fireball after 4 secs

    public void Launch(Vector2 dir) //get directin of fireball
    {
        moveDirection = dir.normalized;  //just make the direction vectors length 1
        if (dir.x > 0) //if its moving to right
        {transform.localScale = new Vector3(-Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z); //flip it so it faces right direction
        }
    }
    void Update()
    { transform.Translate(moveDirection*speed*Time.deltaTime, Space.World);} // ok so this move fireball in its assigned direction, speed controls how fast it move, Time.deltaTime makes the movement smooth and independent of frame rate, Space.World mean it moves according to the world direction

    void OnTriggerEnter2D(Collider2D other)  // runs iffireball touches another objects trigger collider
    {
        if (other.name.Contains("King") || other.name.Contains("Shield") || other.name.Contains("SkullGoon"))
        {return;} // if theyre king, shield, goons, do nothing and do not destroy fireball
        if (other.CompareTag("Player")) //if it hit player
        {
            other.gameObject.SendMessage("TakeDamage", damage, SendMessageOptions.DontRequireReceiver); //take the damage
            Destroy(gameObject); //destroy fireball
            return;
        }
        if (other.name.Contains("Wall") || other.name.Contains("Ground") || other.name.Contains("Platform"))
        {Destroy(gameObject);} //if fireball hit ground etc just destroy it
    }
}