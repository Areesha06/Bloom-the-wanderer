using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    public void LoadScene(string sceneName) // ok so this load scene using name passed to it
    {
        Time.timeScale = 1f; // make sure game is not paused before loading scene
        SceneManager.LoadScene(sceneName); // lod scene with given name
    }

    public void ReloadCurrentScene() // reload scene currently running
    {
        Time.timeScale = 1f; // reset game speed in case game was pausd
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex); // get curr scenes build index and load it agin
    }

    public void QuitGame() // close game
    {
        Time.timeScale = 1f; // reset game speed before quitting
        Application.Quit(); // quit game when running as exe like build one 
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false; // stop play mode when running inside unity editto
#endif
    }
}