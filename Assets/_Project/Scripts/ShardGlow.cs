using UnityEngine;
using UnityEngine.Rendering.Universal;

public class ShardGlow : MonoBehaviour
{
    public float minIntensity = 1.8f; // lowest brightness shards light can reach
    public float maxIntensity = 3.2f; // highest brightness shard ligh can reach
    public float pulseSpeed = 3f; // how quickly light changes brightness
    private Light2D light2D; // 2D light componen

    void Start()
    {light2D = GetComponent<Light2D>();} // get light2d component attached to this obj

    void Update()
    {
        if (light2D !=null) // so chck that object has a light2d component
        {float wave = (Mathf.Sin(Time.time*pulseSpeed)+1f)/2f; // create smoothly changin value between 0 and 1 using sine wave
            light2D.intensity = Mathf.Lerp(minIntensity, maxIntensity, wave); // slowly change light intesity between min and max values
        }
    }
}