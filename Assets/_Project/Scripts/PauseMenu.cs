using UnityEngine;
using UnityEngine.InputSystem;

public class PauseMenu : MonoBehaviour
{
    public static PauseMenu Instance; // ok so this is singelt0n pattern so eveyrone can asces pause menu
    public GameObject pausePanel; // this is our main pause menu panel
    public GameObject settingsPanel; // panel for settings
    public GameObject controlsPanel; // panel shwing game control
    public GameObject endPanel; // panel shown when player win
    public GameObject defeatPanel; // panel shown when player loses
    private bool finished; // check if game has already ended

    void Awake()
    {
        Instance = this; // ok so this is crrent object to our instance
        Time.timeScale = 1f; // making sure game time is normal when scene starts
    }

    void Start()
    {
        pausePanel.SetActive(false); // hidig pause menu at start
        settingsPanel.SetActive(false); // hiding settings panel
        controlsPanel.SetActive(false); // hiding conrols panel
        endPanel.SetActive(false); // hiding win panel
        defeatPanel.SetActive(false); // hiding defeat panel
    }

    void Update()
    { Keyboard kb = Keyboard.current; // getting keboad so we can check key press
        if (kb == null || finished || !kb.escapeKey.wasPressedThisFrame) return; // if keyboard is missing or game ended or esc was not press just reutn
        if (pausePanel.activeSelf) { Resume(); return; } // if pause menu is already open then esc closes it and resume game
        GameUI ui = GameUI.Instance; // getting game UI instance
        if (ui != null && (ui.IsAnyPanelOpen || Time.frameCount == ui.LastChangeFrame)) return; // not opening pause menu if another UI panel is open or chaned during curr frame
        Pause(); // open pause menu
    }
    public void Pause()
    {
        pausePanel.SetActive(true); // sjow pause menu
        Freeze(true); // stop game time
    }
    public void Resume()
    {
        pausePanel.SetActive(false); // hide pause menu
        settingsPanel.SetActive(false); // also close setting if it was open
        controlsPanel.SetActive(false); // also close controls if it was open
        Freeze(false); // making game time normal again
    }
    public void ShowEnd()
    {
        if (finished) return; // so this make sure win screen doesnt open more than once
        finished = true; // mark game as finished
        endPanel.SetActive(true); // showing win screeen
        Freeze(true); // stop game time
        AudioManager.PlaySfx(Sfx.Win); // playing win sfx
    }
    public void ShowDefeat()
    {
        if (finished) return; // making sure defeat screen doesnt open more than once
        finished = true; // mark game as finished
        defeatPanel.SetActive(true); // shwo defeat screen
        Freeze(true); // stop game time
        AudioManager.PlaySfx(Sfx.Defeat); // play defeat sfx
    }
    void Freeze(bool on)
    {
        Time.timeScale = on ? 0f : 1f; // set game time to 0 when paausing and back to normal when resume
        if (GameUI.Instance != null)
        {GameUI.Instance.menuOpen = on; // tell gameui if menu is currntly open
            GameUI.Instance.MarkChange(); // tell gameui that menu state has changed
        }
    }
}