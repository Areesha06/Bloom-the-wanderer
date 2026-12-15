using UnityEngine;

public class Cobweb : MonoBehaviour
{
    public int health = 2; // ok so this is how many hits cobweb can take before being destroyed
    private SpriteRenderer sr; // sprite rnderer

    void Awake()
    {sr = GetComponentInChildren<SpriteRenderer>();} // find SpriteRenderer attached to this obj or its childs
    public void TakeDamage(int amount) //  cobweb get hit
    {
        AudioManager.PlaySfx(Sfx.Cobweb); // plau cobweb damage sofx
        health -= amount; // reduce cobweb health by amt of damage 
        if (health <= 0) // check if conweb health has reached zero or below
        {Destroy(gameObject); // destory cobweb if no health left
            return; 
        }
        if (sr != null) // check if spriterenderer was found
        {Color c = sr.color; // get current color of conweb sprite
        c.a = 0.5f; // chneges alpha value to 0.5, making sprittransparent
        sr.color = c; // aply updated color to sprite
        }
    }
}