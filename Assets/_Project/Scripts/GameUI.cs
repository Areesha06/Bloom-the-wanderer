using UnityEngine; 
using UnityEngine.InputSystem; // this is for keyboard inputs
using TMPro; // this is for textmeshpro text in UI
using System.Collections; 
using UnityEngine.UI; // this is for UI elements like scroll rect layout

public class GameUI : MonoBehaviour
{
    public static GameUI Instance; // ok so we are using singleton pattern so other scripts access gameui from anywhere
    [Header("Panels")] // this add heading in unity inspector for our panels
    public GameObject cluePanel; // panel that show clues
    public TMP_Text clueText; // text inside clue panel
    public GameObject inventoryPanel; // panel that show inventory
    public TMP_Text inventoryText; // text inside invenory panel
    public ScrollRect inventoryScroll; // this allow us to scroll thru inventory
    [Header("HUD text")] // heading for text shown on game screen
    public TMP_Text messageText; // used for messages
    public TMP_Text promptText; // showw interaction prompts and hint
    [Header("Player")] // heading for player reference
    public PlayerController player; // opur player
    [HideInInspector] public bool codePanelOpen; // store if code panel is open
    [HideInInspector] public bool menuOpen; // same for menu panell
    public int LastChangeFrame { get; private set; } = -1; // store frame when ui was last change
    public bool IsAnyPanelOpen =>cluePanel.activeSelf || inventoryPanel.activeSelf || codePanelOpen || menuOpen; // ok so this check if any panel or menu is currentlu open

    void Awake() { Instance = this; } // set up gameui instance
    void Start()
    {
        cluePanel.SetActive(false); // hide clue panel when game stars
        inventoryPanel.SetActive(false); // hide inventory panel when game start
        messageText.text = ""; // start with empty message
        promptText.text = ""; // start with emty prompt
    }

    void Update()
    {
        Keyboard kb = Keyboard.current; // get curr keyboard so we can check key press
        if (kb != null && Time.frameCount != LastChangeFrame) // check keyboard exists and ui was not already changed in curr frame
        {
            if (cluePanel.activeSelf && (kb.eKey.wasPressedThisFrame || kb.escapeKey.wasPressedThisFrame)) // ok so if clue panel is open and e or esc is pressed
                CloseClue(); // close clue panel
            else if (inventoryPanel.activeSelf && (kb.iKey.wasPressedThisFrame || kb.escapeKey.wasPressedThisFrame)) // if inventory is open and i or esc is pressed
                CloseInventory(); // close invetory panel
            else if (!IsAnyPanelOpen && kb.iKey.wasPressedThisFrame) // if no panel is open and i is pressed
                OpenInventory(); // open inventry
        }
        if (inventoryPanel.activeSelf && inventoryScroll != null && kb != null) // check inventory is open an scroll rect and keyboard exist
        {
            float dir = 0f; // store directin for scrolling
            if (kb.wKey.isPressed || kb.upArrowKey.isPressed) dir += 1f; // w or up arrow scrolls up
            if (kb.sKey.isPressed || kb.downArrowKey.isPressed) dir -= 1f; // s or down arrow scrolls down
            if (dir != 0f) // only scroll if direction key is pressd
                inventoryScroll.verticalNormalizedPosition =Mathf.Clamp01(inventoryScroll.verticalNormalizedPosition + dir*0.8f*Time.unscaledDeltaTime); // change scroll [ps] and keep value bw 0 and 1
        }
        if (player != null) player.inputLocked = IsAnyPanelOpen; // ok so if any panel is open we lock player input so player cant move
    }

    public void MarkChange() { LastChangeFrame = Time.frameCount; } // save current frame whenever ui change
    public void ShowClue(string title, string body) // ok so we shw clue with its title and body
    {
        clueText.text = "<b>" + title + "</b>\n\n" + body +"\n\n<size=70%><i>Press E to close</i></size>"; // clue text
        cluePanel.SetActive(true); // show clue panel
        MarkChange(); // record frame whenn panel opened
    }

    void CloseClue() {cluePanel.SetActive(false); MarkChange(); } // hide clue panel and record change
    void OpenInventory() // ok so now we open inventory panel
    {
        AudioManager.PlaySfx(Sfx.InventoryOpen); // play inventory opening sfx
        inventoryPanel.SetActive(true); // show inventory pannel
        inventoryText.text = Inventory.Instance.BuildSummary(); // get inventory details and show text
        LayoutRebuilder.ForceRebuildLayoutImmediate(inventoryText.rectTransform); // update layout immediatly so size is correct
        if (inventoryScroll != null) inventoryScroll.verticalNormalizedPosition = 1f; // if scroll rect exists start from top
        MarkChange(); // record frame when inventory opned
    }

    void CloseInventory() { inventoryPanel.SetActive(false); MarkChange(); } // hide inventory and record change
    private string interactPrompt = ""; // store curent interaction prompt
    private string hint = ""; // store current hint
    public void SetPrompt(string text) { interactPrompt = text;} // save promptt
    public void SetHint(string text) { hint = text; } // save hint
    void LateUpdate()
    {promptText.text = !string.IsNullOrEmpty(interactPrompt) ? interactPrompt : hint; // ok so this show interaction prompt if available otherwise show hint
        hint = ""; // clear hint so it does not stay forever
    }
    public void ShowMessage(string msg, float seconds =2.5f) // this function show message for given number of sec
    {
        StopAllCoroutines(); // stop any previous messags
        StartCoroutine(MessageRoutine(msg, seconds)); // start coroutine to show new message
    }
    IEnumerator MessageRoutine(string msg, float seconds) // handle how long message stay visible
    {
        messageText.text = msg; // show message on screen
        yield return new WaitForSeconds(seconds); // wait for given number of sec
        messageText.text = ""; // clear message ater waiting
    }
}