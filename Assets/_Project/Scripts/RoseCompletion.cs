using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class RoseCompletion : MonoBehaviour
{
    public ShardDrag[] shards;
    public Image roseGlow;

    public float endingDelay = 8f;

    private bool completed = false;

    void Start()
    {
        // hide glow at the start
        Color color = roseGlow.color;
        color.a = 0f;
        roseGlow.color = color;
    }

    void Update()
    {
        // check if puzzle is already completed
        if (completed) return;

        // check if all shards are placed
        if (shards.Length != 6) return;

        foreach (ShardDrag shard in shards)
        {
            if (shard == null || !shard.placed)
                return;
        }

        completed = true;

        StartCoroutine(ShowGlow());
        StartCoroutine(LoadEnding());
    }

    IEnumerator ShowGlow()
    {
        Color color = roseGlow.color;

        // slowly make the glow appear
        for (float i = 0; i < 1; i += Time.deltaTime / 2f)
        {
            color.a = i * 0.15f;
            roseGlow.color = color;

            yield return null;
        }

        float time = 0f;

        // keep the glow gently pulsating
        while (true)
        {
            time += Time.deltaTime;

            color.a = 0.225f - Mathf.Cos(time * 1.5f) * 0.075f;
            roseGlow.color = color;

            yield return null;
        }
    }

    IEnumerator LoadEnding()
    {
        // wait before loading the ending story
        yield return new WaitForSeconds(endingDelay);

        // load the final story scene
        SceneManager.LoadScene("storyEnd");
    }
}