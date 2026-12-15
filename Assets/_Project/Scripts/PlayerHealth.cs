using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 5; // ok so this is max health player can have
    public float invincibleTime =1f; // duration of inviniility after taking damage
    public Transform respawnPoint; // pos where player return after dying
    public CameraFollow cam; // camera follow script
    public HealthBar healthBar; // health bar ui
    public int maxLives =3; // total lives player start with
    public Image[] hearts; // ui image used to show remaining lives
    public int Lives {get; private set;} // lets other scripts read lives but only this scrript can change them    
    public int CurrentHealth { get; private set;} // lets other scripts read current health
    private bool invincible; // checks if player is currently invinible
    private SpriteRenderer sr; // player sprite renderer
    private Rigidbody2D rb; // our player rigidbody

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>(); // get rigidbody2d attached to player
        sr = GetComponentInChildren<SpriteRenderer>(); // find spriterendere on player or its childs
        CurrentHealth = maxHealth; // set health to max at start
        Lives = maxLives; // set lives to max at start
    }

    void Start()
    {
        UpdateBar(); // update health bar when game starts
        UpdateLives(); // show start number of lives
    }
    public void TakeDamage(int amount)
    {
        if (invincible) return; // ignoring damage while player is invincible
        CurrentHealth = Mathf.Max(0, CurrentHealth-amount); // reduce health but make sure it never goes below 0
        AudioManager.PlaySfx(Sfx.Hurt); // play hurt sfx
        UpdateBar(); // update health bar after damage
        if (CurrentHealth <= 0) // check if player has run out of health
        {Respawn();} // the  we respawn da player
        else //if not 
        {StartCoroutine(InvincibilityFlash());} // start temporary invinciility and flash effect
    }
    public void Heal(int amount)
    {CurrentHealth =Mathf.Min(maxHealth, CurrentHealth+amount); // adding health but make sure it does not go above max
        UpdateBar(); // update health bar after healing
    }
    public void SetRespawnPoint(Transform point)
    {respawnPoint = point;} // changing respawn pos to given point
    public void Respawn()
    {
        Lives--; // losing one life
        UpdateLives(); // update hearts shown on screen
        if (Lives <= 0) // check if player has no lives left
        {
            if (PauseMenu.Instance != null) PauseMenu.Instance.ShowDefeat(); // now here we show defeat screen if pause menu existss
            return;
        }
        AudioManager.PlaySfx(Sfx.Respawn); // play respawn sound
        StopAllCoroutines();
        invincible = false; // reset invincibility
        if (sr != null) sr.enabled = true; // make sure player sprite is visible
        CurrentHealth = maxHealth; // so restore full health
        UpdateBar(); // thenupdate health bar
        if (respawnPoint != null) //now  check if a respawn point has been assigned
            transform.position = respawnPoint.position; // moving player to respawn position
        rb.linearVelocity = Vector2.zero; // stop player movement
        if (cam != null) cam.SnapToTarget(); // make cameraa immediatly follow player at new pos
    }
    IEnumerator InvincibilityFlash()
    {
        invincible = true; // make temporary invincibility on
        float timer = 0f; // start timer for invinibility duration
        while (timer < invincibleTime) // repeat until invinciblity time is over
        {
            if (sr != null) sr.enabled = !sr.enabled; // swictj sprite visibility to create flash effect
            yield return new WaitForSeconds(0.1f); // so basically here we wait before next flash
            timer += 0.1f; // adding 0.1 seconds to timer
        }
        if (sr != null) sr.enabled = true; // make sure sprite is visible after flash
        invincible = false; // allow player to take dammage again
    }
    void UpdateBar()
    {
        if (healthBar != null) healthBar.SetHealth(CurrentHealth, maxHealth); // now we update health bar 
    }
    void UpdateLives()
    {
        for (int i = 0; i < hearts.Length; i++) // going thru each heart image
            if (hearts[i] != null) hearts[i].enabled = i < Lives; // show hearts for remaining lives and hide extra ones
    }
}