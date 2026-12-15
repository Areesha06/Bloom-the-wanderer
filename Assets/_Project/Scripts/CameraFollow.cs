using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target; // store obj camera should follow
    public float smoothTime = 0.15f; // how smoothly and quickly camera follows the obj
    public Vector2 offset= new Vector2(0f, 1.5f); // kep camera slightly above obj

    [Header("Optional limits (tick to use)")] //heading in unity insector for us
    public bool useLimits = false; // if camera movement limited tobounds
    public float minX= -100f, maxX =100f; //max min horizontal camera pos
    public float minY= -100f, maxY =100f;//max min vertical camera pos
    private Vector3 velocity; //movement speed of camera

    void Start()
    {SnapToTarget();} //move camera to player immediatly

    void LateUpdate()
    {
        if (target ==null) return; //if no obj, return
        Vector3 desired = new Vector3(target.position.x + offset.x,target.position.y + offset.y,transform.position.z); //calculate where camer should move, horizontally vertically and depth
        if (useLimits) //if camera is limited to bounds
        {desired.x = Mathf.Clamp(desired.x, minX, maxX);//kep it in allowed limts for x
        desired.y = Mathf.Clamp(desired.y, minY, maxY); //and for y
        }
        transform.position =Vector3.SmoothDamp(transform.position, desired, ref velocity, smoothTime); //smoothly move camera to desired pos
    }

    public void SnapToTarget()
    {
        if (target ==null) return; //if no obj assigned retun
        transform.position = new Vector3(target.position.x + offset.x, target.position.y + offset.y,transform.position.z); //calculate the pos for camera
        velocity =Vector3.zero; //reset camera velocity
    }
}