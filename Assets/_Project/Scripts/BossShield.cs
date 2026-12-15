using UnityEngine;

public class BossShield : MonoBehaviour
{
    void Update()
    {
        bool minionAlive =false; // assume no minion are alive at beginning
        foreach (GameObject obj in Object.FindObjectsByType<GameObject>(FindObjectsSortMode.None))  //search thru all Gameobjects currently in scene
        {
            if (obj.name.ToLower().Contains("skullgoon")) // if objects name contains skullgoon, ignoring capital letter
            {minionAlive =true;  //miniom is alive
                break;}
        }
        //shield remove
        if (!minionAlive) //if minion isnt alive
        {Destroy(gameObject);} //remove shield
    }

    void OnTriggerEnter2D(Collider2D other) // run when another object enters shield trigger collider
    {HandleBlock(other.gameObject);}
    void OnCollisionEnter2D(Collision2D collision) //run when another object physicaly collide with shield
    {HandleBlock(collision.gameObject);}

    void HandleBlock(GameObject incomingObject) // check if incoming object is attack that should be blcked
    {
        string hitName = incomingObject.name.ToLower(); //convert name to lowercase for ease
        if (hitName.Contains("blast") || hitName.Contains("projectile") || hitName.Contains("bullet")) //if object is blast, projectile etc
        {Destroy(incomingObject);} //destroy it so cant hit boss
    }
}