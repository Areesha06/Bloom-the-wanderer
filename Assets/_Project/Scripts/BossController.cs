using UnityEngine;

public class BossController : MonoBehaviour
{
    [Header("Stats & Settings")] //this create heading in unity inspector so we can chnage values from there
    public int health = 120; //boss's health for now
    public GameObject shield; //hos shield
    public GameObject platform;  //his trigger platform
    public BossArenaManager arenaManager; //and arena manager to know if boss fight has begun
    [Header("Movement")] //same for movemnt
    public float moveSpeed =2.5f; //speed
    public float stopDistance =2.5f; //when he stops moving to playter
    [Header("Attack")] //same for attack
    public GameObject projectilePrefab; //his projectile
    public float attackRate =3f; //how often he shoot fire
    private Transform player; //our player so boss knows where we are
    private Rigidbody2D rb; // boss rigidbody for movment
    private Collider2D platformCollider; //platform collider for his patroll area
    private Collider2D bossCollider; //his collider
    private SpriteRenderer spriteRenderer; //and sprite renderer
    private float attackTimer =0f; //how much time has passed since last attack
    private bool wasPlayerOnPlatform = false; //flag to check if player on platform
    void Start()
    {
        rb = GetComponent<Rigidbody2D>(); //so get the rigidbofy
        bossCollider =GetComponent<Collider2D>(); //collider
        spriteRenderer =GetComponent<SpriteRenderer>(); //and sprite renderer

        if (rb != null) //if rigidbody assigned
        {rb.constraints = RigidbodyConstraints2D.FreezeRotation;} //stop him from rotatating, yes this happened for some reason
        if (platform != null) //if platform has been assigned
        {platformCollider = platform.GetComponent<Collider2D>();} //get its collider
        GameObject playerObj = GameObject.FindWithTag("Player"); //our player gameobject
        if (playerObj != null) //if player has been found
        {player = playerObj.transform;} //get its position etc
        if (shield != null) //if sheild is assigned
        {shield.SetActive(true);} // set it active
    }

    public void StartBossBattle(){} //called by arena manager

    void Update()
    {
        GameObject minionLeft =GameObject.Find("SkullGoon(Clone)"); //check for spawned minion named SkullGoon
        if (minionLeft== null) minionLeft = GameObject.Find("SkullGoon"); //if not found, check for its actual prefab
        if (minionLeft== null) minionLeft = GameObject.FindWithTag("Enemy"); //if not found, fidn with enemy tag
        if (shield != null) // if shield is assigned
        {shield.SetActive(minionLeft != null);}  // keep it active if all minioms are alive
        bool isPlayerOnPlatform = IsPlayerOnMyPlatform(); //for boss detetction 
        if (isPlayerOnPlatform) //if player is on his area
        {
            if (!wasPlayerOnPlatform) //and hes just enetred it
            {attackTimer = 0f; //reset attack timer
                Shoot();} //attack us 
            else
            {attackTimer += Time.deltaTime; //if player was already on the platform, just increase attack timer
                if (attackTimer >= attackRate) //if enough time has passed since last attack
                {attackTimer = 0f; //reset timer, and shoot us
                    Shoot();
                }
            }
        }
        else //if player is not on the platform at all
        {attackTimer = 0f; //just reset attack timer
        }
        wasPlayerOnPlatform =isPlayerOnPlatform; //saves player current platform status
    }

    void FixedUpdate()
    {
        if (player == null || platformCollider == null || rb == null) return; //check if player, collider or rigidbody are missing or not
        if (!IsPlayerOnMyPlatform()) return; //ifplayer isnt on his platform, just return
        float playerOffsetX = player.position.x - rb.position.x; //flip kings direction to follow us
        if (spriteRenderer != null) //if sprite is assigned
        {spriteRenderer.flipX = (playerOffsetX < 0f); //also flip sprite to face us
        }
        Bounds bounds = platformCollider.bounds; //get platofrm boundaries
        float halfWidth = bossCollider != null ? bossCollider.bounds.extents.x : 0.5f; //gets half width of boss collider, if not assigned use 0.5
        float minX = bounds.min.x +halfWidth;  //leftmos postion boss can reach
        float maxX = bounds.max.x -halfWidth; //rightmost position boss can reach
        float targetX = rb.position.x; //set target position to boss curr pos
        if (Mathf.Abs(playerOffsetX) > stopDistance) //if player is far away from stopping distance
        {float direction = Mathf.Sign(playerOffsetX); // //get the direction of player 1 for right, -1 left
            targetX = Mathf.Clamp(player.position.x-(direction*stopDistance), minX, maxX); //ok so this basically calculate position near player while keeping boss inside platform
        }
        float nextX = Mathf.MoveTowards(rb.position.x, targetX, moveSpeed*Time.fixedDeltaTime); //calculate bosss next x pos based on its speed
        rb.MovePosition(new Vector2(nextX, rb.position.y)); //move boss horizontally, keep y same
    }

    bool IsPlayerOnMyPlatform() // check whether player is standing on da boss platform
    {
        if (player ==null || platformCollider ==null) return false; //if they are missing, return false
        Bounds bounds = platformCollider.bounds; //getplatform bounds
        bool withinX = player.position.x >= bounds.min.x && player.position.x <= bounds.max.x; //checkif player is horizontally inside platformm
        bool onTopY = player.position.y >= (bounds.max.y-0.5f) && player.position.y <= (bounds.max.y+2.5f); //check if player is close to top of platform
        return withinX && onTopY; //return true if yeah
    }

    void Shoot()
    {
        Animator anim = GetComponent<Animator>(); //get the animator
        if (anim != null) //if its assigend an anmition
        { anim.Play("KingAttack"); //play thae clip
        }

        if (projectilePrefab != null && player != null) //if prefab for fireball and player are assigned
        {
            float shootDirX = (player.position.x > transform.position.x) ? 1f : -1f; // ok so this decide whether to shoot right or left base on player position
            Vector3 spawnPos = transform.position + new Vector3(shootDirX*1.2f,0f,0f); // set fireball starting position slightly in front bosss
            GameObject fireball = Instantiate(projectilePrefab, spawnPos, Quaternion.identity); //create the fireball
            BossProjectile projScript = fireball.GetComponent<BossProjectile>(); //check if it has script for the projectile
            if (projScript != null) //if yess
            {projScript.Launch(new Vector2(shootDirX, 0f)); //SHOOT USS
            }
        }
    }

    public void TakeDamage(int damageAmount) //now boss takes damage 
    {
        if (shield != null && shield.activeSelf) //but if shiled is there, he cant take damage
        {return;} //so just return
        health -= 25; //else we reduce the health, we can change this later obv
        if (health <= 0) //if he has no health left
        {if (arenaManager != null) //and we have our area manager assigned
            {arenaManager.OnBossDefeated();} //defeat him
            Destroy(gameObject); //DESTROY HIMM
        } 
    }

    void OnCollisionEnter2D(Collision2D collision) //this runs when he physically collide with us
    {
        if (collision.gameObject.CompareTag("Player")) //ifwe are player
        {collision.gameObject.SendMessage("TakeDamage", 1, SendMessageOptions.DontRequireReceiver);} //we take damage, like by 1
    }
}