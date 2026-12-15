using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShooter : MonoBehaviour
{
    public Projectile projectilePrefab; // ok so this is our projecticle prefab that we made in unity, we use it whenever player shoots
    public float cooldown = 0.35f; // this set how much time we have to wait before shooting again
    private PlayerController pc; // ourplayer controller script
    private float nextFire; // store time when we can shoot again
    private PlayerAnimator anim; // our player animmator script

    void Awake()
    {
        pc = GetComponent<PlayerController>(); // ok so here we get player contoller from same gameobject
        anim = GetComponent<PlayerAnimator>(); // same thing heree
    }
    void Update()
    {
        Keyboard kb = Keyboard.current; // get curr keyboard so we can check if player is pressing ctrl
        if (kb == null || projectilePrefab == null) return; // if theres no keyboard or projectile prefab then just retun
        if (pc.inputLocked) return; // if player input is locked just retun
        bool firePressed = kb.leftCtrlKey.wasPressedThisFrame || kb.rightCtrlKey.wasPressedThisFrame; // check if player presed either left or right ctrl key
        if (firePressed && Time.time >= nextFire) // so if ctrl is presed and cooldown is over we can shoot
        {nextFire = Time.time +cooldown; // so now we uodate next fire time so player has to wait before shooting again
            Shoot(); // fire da projectile
        }
    }
    void Shoot()
    {
        float dir = pc.FacingDirection; // get which direcion player is facing so projectile goes in same directtion
        Vector3 spawnPos = transform.position + new Vector3(0.7f*dir, 0f, 0f); // calculate where projectile should appear, little bit infront of player
        Projectile p = Instantiate(projectilePrefab, spawnPos, Quaternion.identity); // create a new projctile at our spawn pos
        p.Launch(new Vector2(dir, 0f)); // now launch projectile in direction player is facing
        if (anim != null) anim.PlayAttack(); // if animator exist then play attack animation
        AudioManager.PlaySfx(Sfx.Blast); // and laslty play blast sfx when player shoots
    }
}