using UnityEngine;
using UnityEngine.InputSystem;

public class PauseMenu : MonoBehaviour
{
    public static PauseMenu Instance;

    public GameObject pausePanel;
    public GameObject settingsPanel;
    public GameObject controlsPanel;
    public GameObject endPanel;
    public GameObject defeatPanel;

    private bool finished;

    void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;
    }

    void Start()
    {
        pausePanel.SetActive(false);
        settingsPanel.SetActive(false);
        controlsPanel.SetActive(false);
        endPanel.SetActive(false);
        defeatPanel.SetActive(false);
    }

    void Update()
    {
        Keyboard kb = Keyboard.current;
        if (kb == null || finished || !kb.escapeKey.wasPressedThisFrame) return;

        if (pausePanel.activeSelf) { Resume(); return; }

        // Don't pause if Esc was just used to close the clue, inventory, chest or telescope panel
        GameUI ui = GameUI.Instance;
        if (ui != null && (ui.IsAnyPanelOpen || Time.frameCount == ui.LastChangeFrame)) return;

        Pause();
    }

    public void Pause()
    {
        pausePanel.SetActive(true);
        Freeze(true);
    }

    public void Resume()
    {
        pausePanel.SetActive(false);
        settingsPanel.SetActive(false);
        controlsPanel.SetActive(false);
        Freeze(false);
    }

    public void ShowEnd()
    {
        if (finished) return;
        finished = true;
        endPanel.SetActive(true);
        Freeze(true);
        AudioManager.PlaySfx(Sfx.Win);
    }

    public void ShowDefeat()
    {
        if (finished) return;
        finished = true;
        defeatPanel.SetActive(true);
        Freeze(true);
        AudioManager.PlaySfx(Sfx.Defeat);
    }

    void Freeze(bool on)
    {
        Time.timeScale = on ? 0f : 1f;
        if (GameUI.Instance != null)
        {
            GameUI.Instance.menuOpen = on;
            GameUI.Instance.MarkChange();
        }
    }
}