using UnityEngine; 
using System.Collections; 

public class Enemy : MonoBehaviour
{
    public int health = 3; // ok so enemy has 3 health
    public Projectile projectilePrefab; // this is prefab for projctile enemy will shoot
    public float shootInterval = 2f; // time gap b/w each shot
    public float detectRange = 10f; // how far enemy can detect player
    private Transform player; // stores player pos so we can access it
    private SpriteRenderer sr; // used to change enemy sprite color
    private Color originalColor; // saves originl sprite color
    private float nextShot; // stores time when enemy can shoot agin

    void Start()
    {
        PlayerController pc = FindFirstObjectByType<PlayerController>(); // first we find player
        if (pc != null) player = pc.transform; // if player exiss, save its pos
        sr = GetComponentInChildren<SpriteRenderer>(); // now we get sprite renderer from enemy or its child
        if (sr != null) originalColor = sr.color; // if sprite renderer exists, save its orginal color
        nextShot = Time.time +1f; // enemy start shooting after 1 sec
    }

    void Update()
    {
        if (player == null || projectilePrefab == null) return; //if player or projectile is missing just return
        float dx = player.position.x-transform.position.x; // calculate horizontal dist bw player and enemy
        float dy = Mathf.Abs(player.position.y -transform.position.y); // calculate vertical dist, abs make it always +ve
        if (Mathf.Abs(dx) <= detectRange && dy < 3f && Time.time >= nextShot) // check if player is close eniguh and enemy can shoot again
        {
            nextShot = Time.time +shootInterval; // ok so tis set time for next shot using shoot interval
            Shoot(Mathf.Sign(dx)); // sign tell us if player is on rigt or left side
        }
    }

    void Shoot(float dir) // ok so this handle shooting in given direction
    {
        Vector3 spawnPos = transform.position + new Vector3(0.8f*dir, 0f, 0f); // calculate spawn position little beside enemy
        Projectile p = Instantiate(projectilePrefab, spawnPos, Quaternion.identity); // create projectil at spawn position
        p.Launch(new Vector2(dir, 0f)); // launch it horizontaly to player
        AudioManager.PlaySfx(Sfx.EnemyShoot); // play enemy sfx sound
    }

    public void TakeDamage(int amount) // ok now this runs whenn enemy take damage
    {
        health -=amount; // reduce health by damage amt
        StopAllCoroutines(); // stop any old hit sprites
        if (health <= 0) // check if enemy health reached 0 or below
        {AudioManager.PlaySfx(Sfx.EnemyDie); // play enemy death sfx
            Destroy(gameObject); // remove enemny
            return; 
        }
        AudioManager.PlaySfx(Sfx.EnemyHit); // play sfx when enemy gets hit
        StartCoroutine(HitFlash()); //make enemy flash
    }
    IEnumerator HitFlash() // ok this make enemhy flash
    {
        if (sr != null) sr.color = Color.white; // change enemy color to whie when hit
        yield return new WaitForSeconds(0.1f); // wait for 0.1 secs
        if (sr != null) sr.color = originalColor; // change sprite back to orginal color
    }
}