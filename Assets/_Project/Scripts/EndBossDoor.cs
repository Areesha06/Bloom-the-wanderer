using UnityEngine; // so we're using unity engine for game objects, vectors and movement

public class EndBossDoor : MonoBehaviour
{
    [Header("Door Settings")] // create heading in unity inspector for door setting
    public float openHeight = 3.5f; //how high door sould move when opening
    public float openSpeed= 2f;    //how fast dooor should open
    private Vector3 closedPosition; //store doors original pos
    private Vector3 targetPosition; //store pos where door should move
    private bool opening = false; //checks if door is currenly opening or not
    private bool kingWasFound = false; //checks if boss king was found at start

    void Start()
    {
        closedPosition = transform.position; //first we store current pos of door
        targetPosition = closedPosition + new Vector3(0f, openHeight, 0f); //now we clauclte target pos by moving door upwards by height
        if (GameObject.Find("BossKing") != null) //check if boss king exists in scene
        {kingWasFound = true;} //if yes, we know boss king was there at start
    }
    void Update()
    {
        if (!opening && kingWasFound) //now, we check if door isnt already opeing and boss king was found at start
        {
            if (GameObject.Find("BossKing") == null) //check if boss king removed from scene
            {opening = true;} //if yes, start opening door
        }
        if (opening) //now if door is opening
        {transform.position = Vector3.MoveTowards(transform.position, targetPosition, openSpeed*Time.deltaTime); //move door towards target pos at smooth speed
        }
    }
}