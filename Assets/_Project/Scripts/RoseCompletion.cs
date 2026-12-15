using UnityEngine; 
using UnityEngine.UI; 
using UnityEngine.SceneManagement;
using System.Collections; 

public class RoseCompletion : MonoBehaviour
{
    public ShardDrag[] shards; //ok so we need all 6 shards that player has to place around rose
    public Image roseGlow; //this is image of rose glow that well make visible
    public float endingDelay = 6f; //how long to wait before loaading ending scene
    private bool completed= false; // so this checks if all shards have been placed already

    void Start()
    {
        Color color = roseGlow.color; //get curent color of rose glow
        color.a = 0f; //set alpha to 0 so glow is invisible at start
        roseGlow.color = color; //apply updatedd color
    }
    void Update()
    {
        if (completed) return; //now, if puzzle is already complted, no need to check again
        if (shards.Length != 6) return; //we only continue if there are 6 shards
        foreach (ShardDrag shard in shards) //now we go through all 6 shards one byy one
        {
            if (shard == null || !shard.placed) //check if any shard is mising or has not been placed yet
                return; //if even one shard is not placed, stop checcking here
        }
        completed = true; //all shards are placed so we mark puzzzle as completed
        StartCoroutine(ShowGlow()); // make rose glow appear
        StartCoroutine(LoadEnding()); // load ending scene after delayy
    }
    IEnumerator ShowGlow()
    {
        Color color = roseGlow.color; // now we get curr color of rose glow
        for (float i = 0; i < 1; i += Time.deltaTime/2f) // increase i over 2 seconds
        {
            color.a = i*0.15f; //increase transperncy to make glow fade in
            roseGlow.color = color; //apply updated color
            yield return null; //wait for next frame before continuing
        }
        float time = 0f; //start timer for da pulsing effect
        while (true) //keep repeeating this effect
        {
            time += Time.deltaTime; //increase timer every frame
            color.a = 0.225f -Mathf.Cos(time*1.5f)*0.075f; //chnage alpha using cos to make glow pulse
            roseGlow.color = color; //apply updated color
            yield return null; //wait for nexxt frame
        }
    }
    IEnumerator LoadEnding()
    {
        yield return new WaitForSeconds(endingDelay); //wait for few sces before continuing
        SceneManager.LoadScene("storyEnd"); //load storyend scene
    }
}