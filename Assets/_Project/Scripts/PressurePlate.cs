using UnityEngine;

public class PressurePlate : MonoBehaviour
{
    public GameObject requiredObject; // ok so this is object we need to place on presure plate to activate it
    public bool isPressed =false; // this keep track of wheter plate is currently pressed or not
    private SpriteRenderer spriteRenderer; // this gets sprite renderer so we can change plate color
    private Color originalColor; // store orignal color of plate so we can change it back later

    void Start()
    {spriteRenderer = GetComponent<SpriteRenderer>(); // ok so here we get sprite renderer from same gameobject
        originalColor = spriteRenderer.color; // save its original color so we can get it when object moves away
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject == requiredObject) // now we check if object entering plate is same as required obj
        {isPressed = true; // so plate is activated 
            AudioManager.PlaySfx(Sfx.Plate); // play sfx
            spriteRenderer.color = Color.green; // change plate color to green so player know its activvated
        }
    }
    void OnTriggerExit2D(Collider2D other)
    {
        if (other.gameObject == requiredObject) // check if required object has moved away from plate
        {isPressed = false; // ssnce pplate is no longer activated so set false
            spriteRenderer.color = originalColor; // change color back to orignal one
        }
    }
}