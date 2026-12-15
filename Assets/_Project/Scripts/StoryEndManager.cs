using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class StoryEndManager : MonoBehaviour
{
    [Header("UI Elements")]
    public TextMeshProUGUI dialogueText;

    [Header("Story Dialogue")]
    [TextArea(2, 4)]
    public string[] storyLines = new string[]
    {
        "After travelling across distant worlds and overcoming countless dangers, the Little Prince had finally found every lost shard.",

        "As he placed the last piece together, a gentle golden light surrounded his Rose.",

        "Her petals bloomed once again, and the warmth he thought he had lost returned.",

        "The Little Prince realised that no distance was too great and no journey too difficult for someone he truly loved.",

        "Together, they returned to their little planet, where they watched the stars and sunsets once more.",

        "And the Little Prince and his beloved Rose lived happily ever after.",

        "The End."
    };

    private int currentIndex = 0;

    void Start()
    {
        DisplayCurrentLine();
    }

    void Update()
    {
        Keyboard keyboard = Keyboard.current;

        if ((keyboard != null &&
            (keyboard.spaceKey.wasPressedThisFrame ||
             keyboard.enterKey.wasPressedThisFrame)) ||
            (Mouse.current != null &&
             Mouse.current.leftButton.wasPressedThisFrame))
        {
            OnNextClicked();
        }
    }

    public void OnNextClicked()
    {
        if (currentIndex < storyLines.Length - 1)
        {
            currentIndex++;
            DisplayCurrentLine();
        }
    }

    void DisplayCurrentLine()
    {
        if (dialogueText != null && storyLines.Length > 0)
        {
            dialogueText.text = storyLines[currentIndex];
        }
    }
}