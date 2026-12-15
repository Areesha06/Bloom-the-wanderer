using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement; // needed to load the main menu
using TMPro;

public class StoryEndManager : MonoBehaviour
{
    [Header("UI Elements")] // heading to shwo in unity inspector
    public TextMeshProUGUI dialogueText; // this is where our story text will appear on screen
    [Header("Return To Menu")]
    public float clickDelayOnLastLine = 1.5f; // secs to wait before a click can leave, so the end is not skipped by acidnet
    public float autoReturnSeconds = 10f; // go back to menu after this many secs if not cliked

    [Header("Story Dialogue")] // header for all our story lines
    [TextArea(2, 4)] // makes text area bigger in inspector so we can edit story lines easily
    public string[] storyLines = new string[]
    {"After travelling across distant worlds and overcoming countless dangers, the Little Prince had finally found every lost shard.","As he placed the last piece together, a gentle golden light surrounded his Rose.","Her petals bloomed once again, and the warmth he thought he had lost returned.","The Little Prince realised that no distance was too great and no journey too difficult for someone he truly loved.","Together, they returned to their little planet, where they watched the stars and sunsets once more.","And the Little Prince and his beloved Rose lived happily ever after.","The End."
    }; //so this is all story lines that we want to show one by one

    private int currentIndex = 0; // this keeps track of which story line we are currently showing
    private float lastLineShownTime; // time when the last line the end appers
    private bool leaving = false; // this stop us loadig the menu twice

    void Start()
    {
        Time.timeScale = 1f; // make sure time is runing normally
        lastLineShownTime = Time.unscaledTime;
        DisplayCurrentLine(); // show end story lines on screen
    }

    void Update()
    {
        Keyboard keyboard = Keyboard.current; // now, we get current keyboard so we can check if player prsses a key
        bool pressed = (keyboard != null && (keyboard.spaceKey.wasPressedThisFrame || keyboard.enterKey.wasPressedThisFrame)) || (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame); // space, enter or left mouse button to move to next line
        bool onLastLine = currentIndex >= storyLines.Length - 1; // check if we are on end line
        if (onLastLine) //if yes
        {
            float shownFor = Time.unscaledTime-lastLineShownTime; // so first check how long the endhas been on scren
            if ((pressed && shownFor >= clickDelayOnLastLine) || (autoReturnSeconds > 0f && shownFor >= autoReturnSeconds))
            {ReturnToMenu();} // we can click top go to menu, or if time is up autmotcialy go to menu
            return;
        }
        if (pressed) {OnNextClicked();} // move to next story line
    }
    public void OnNextClicked()
    {
        if (currentIndex < storyLines.Length - 1) // checkk if there is more liines left to show
        {
            currentIndex++; // move to next line in our end story as we increse index
            DisplayCurrentLine(); // if yes then show next line
        }
    }
    void DisplayCurrentLine()
    {
        if (dialogueText != null && storyLines.Length > 0) // check if dialogue text object is assigned and we have lines in stroy array
        {dialogueText.text = storyLines[currentIndex];} // show curr story line in our text box
        if (currentIndex >= storyLines.Length - 1)
        {lastLineShownTime = Time.unscaledTime;} // ythis remember when the end apeared
    }
    void ReturnToMenu() //after ending we can return to main menu
    {
        if (leaving) return; // if we are leaving then just return
        leaving = true; 
        SceneManager.LoadScene("MainMenu"); // load main menu
    }
}