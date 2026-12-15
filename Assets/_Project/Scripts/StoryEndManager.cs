using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class StoryEndManager : MonoBehaviour
{
    [Header("UI Elements")] // heading to shwo in unity inspector
    public TextMeshProUGUI dialogueText; // this is where our story text will appear on screen
    [Header("Story Dialogue")] // header for all our story lines
    [TextArea(2, 4)] // makes text area bigger in inspector so we can edit story lines easily
    public string[] storyLines = new string[]
    {"After travelling across distant worlds and overcoming countless dangers, the Little Prince had finally found every lost shard.","As he placed the last piece together, a gentle golden light surrounded his Rose.","Her petals bloomed once again, and the warmth he thought he had lost returned.","The Little Prince realised that no distance was too great and no journey too difficult for someone he truly loved.","Together, they returned to their little planet, where they watched the stars and sunsets once more.","And the Little Prince and his beloved Rose lived happily ever after.","The End."
    }; //so this is all story lines that we want to show one by one

    private int currentIndex = 0; // this keeps track of which story line we are currently showing
    void Start()
    {DisplayCurrentLine();} // show end story lines on screen

    void Update()
    {
        Keyboard keyboard = Keyboard.current; // now, we get current keyboard so we can check if player prsses a key
        if ((keyboard != null && (keyboard.spaceKey.wasPressedThisFrame || keyboard.enterKey.wasPressedThisFrame)) || (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)) // check if player presses space, enter or left mouse button
        {OnNextClicked();} // move to next story line
    }
    public void OnNextClicked()
    {
        if (currentIndex < storyLines.Length -1) // check if there are still more liines left to show
        {
            currentIndex++; // move to next line in our story as we increse index
            DisplayCurrentLine(); // if yes then show next line
        }
    }
    void DisplayCurrentLine()
    {
        if (dialogueText != null && storyLines.Length > 0) // check if dialogue text object is assigned and we have lines in stroy array
        {dialogueText.text = storyLines[currentIndex];} // show curr story line in our text box
    }
}