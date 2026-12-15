using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement; //this is used to go between scenes in game
using TMPro;

public class StorySceneManager : MonoBehaviour
{
    [Header("UI Elements")] // heading to shwo in unity inspector
    public TextMeshProUGUI dialogueText; // this is where our story text will appear on screen
    [Header("Next Level Configuration")] // another headder for settings related to next level
    [Tooltip("Exact name of the scene to load after the intro finishes")] // shows a small tooltip in unity when we hover over this field for our easy
    public string firstLevelSceneName = "WizardHub"; // name of scene we want to load after story is finised
    [Header("Story Dialogue")] // header for all our story lines
    [TextArea(2, 4)] // makes text area bigger in inspector so we can edit story lines easily
    public string[] storyLines = new string[]
    {"Somewhere across the stars, the Little Prince woke up to find his Rose fading.","Her petals had lost their glow, scattered across quiet, forgotten worlds.","To help her bloom again, he has to journey through the dark and find each lost Heart Shard.","Get past the King's guards, defeat the Evil King, and bring back the first piece of her heart." //so this is all story lines that we want to show one by one
    };

    private int currentIndex = 0; // this keeps track of which story line we are currently showing
    void Start()
    {
        if (storyLines.Length > 0) // ok so this check if we actually have any story lines to show
        {
            currentIndex = 0; // we start from first line
            DisplayCurrentLine(); // show first story line on screen
        }
        else
        {
            LoadFirstLevel();} // if no story lines are added then just go straight to first level
    }
    void Update()
    {
        Keyboard keyboard = Keyboard.current; // now, we get current keyboard so we can check if player prsses a key
        if (keyboard != null &&
            (keyboard.spaceKey.wasPressedThisFrame || keyboard.enterKey.wasPressedThisFrame) || (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)) // check if player presses space, enter or left mouse button
        {
            OnNextClicked();} // move to next story line
    }
    public void OnNextClicked()
    {
        currentIndex++; // move to next line in our story as we increse index
        if (currentIndex < storyLines.Length) // check if there are still more liines left to show
        {DisplayCurrentLine();} // if yes then show next line
        else
        {LoadFirstLevel();} // if all lines are finished then load first levl
    }
    void DisplayCurrentLine()
    {
        if (dialogueText != null) // check if dialogue text object is assigned
        {dialogueText.text = storyLines[currentIndex];} // show curr story line in our text box
    }
    void LoadFirstLevel()
    {SceneManager.LoadScene(firstLevelSceneName);} // ok so now we load wizardhub scene after story is finished
}