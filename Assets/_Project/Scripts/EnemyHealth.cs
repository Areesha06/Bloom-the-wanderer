using UnityEngine; 

public class EnemyHealth : MonoBehaviour
{
    public int health = 20; // enemy start with 20 health

    void OnTriggerEnter2D(Collider2D other) // ok so if anyone come near enemy detectb it
    {CheckHit(other.gameObject);} // check obj that touched enemy
    void OnCollisionEnter2D(Collision2D collision) // this run when enemy collides with another obj
    {CheckHit(collision.gameObject);} // also check object that collided with enemy

    void CheckHit(GameObject thingThatHitMe) // ok so this check what object hit enemy
    {string hitName = thingThatHitMe.name.ToLower(); // get object name and convert it to small leter

        if (hitName.Contains("blast") || hitName.Contains("attack") || hitName.Contains("projectile")) // check if name has any of these words
        {TakeDamage(20);} // if yes enemy take20 damage
    }
    public void TakeDamage(int damageAmount) // ok so thi redces enemy health
    {
        health = health-damageAmount; // reduce current health by damahe
        if (health <= 0) // check if health reached 0 or below
        {Destroy(gameObject);} // remove enmy
    }
}