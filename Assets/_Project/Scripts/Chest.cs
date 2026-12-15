using UnityEngine; 
using UnityEngine.InputSystem; // allow us to detect keyboard input
using TMPro; // allow us to use TextMeshPro for shwoing text


public class Chest : Interactable
{
    public string correctCode = "463"; // the correct code for opening chest
    public GameObject codePanel; // store ui panel where player enters code
    public TMP_Text codeText; // store text that displays entered numbers and messagess
    public Color openedColor = new Color(1f, 0.85f, 0.2f); // sets chest color after it opens if no open sprite
    public Sprite openSprite; // store sprite that will appear when chest open
    private string entered = ""; // store numbers entered by player intialy empty
    private string feedback = ""; // store messages such as wrong code etc
    private bool isOpen; // check if code panel is currently open
    private bool unlocked; // check if chest has already been unlocked

    // store keyboard keys 0 to 9 from top nubers
    static readonly Key[] digitKeys = {Key.Digit0, Key.Digit1, Key.Digit2, Key.Digit3, Key.Digit4,Key.Digit5, Key.Digit6, Key.Digit7, Key.Digit8, Key.Digit9};
    // store keyboard keys 0 to 9 from numpad
    static readonly Key[] numpadKeys = {Key.Numpad0, Key.Numpad1, Key.Numpad2, Key.Numpad3, Key.Numpad4,Key.Numpad5, Key.Numpad6, Key.Numpad7, Key.Numpad8, Key.Numpad9};
    public override bool CanInteract => !unlocked; //chest can only be interacted with if it has not been unlocked yet

    void Reset() 
    {prompt = "Press E to enter code";} // message for player

    void Start() 
    {codePanel.SetActive(false); // hide code panel at beginning
    }

    public override void Interact() // runs when player interacts with chest
    {
        isOpen = true; // Marks code panel as open
        entered = ""; // clear any previously entered numbers
        feedback = ""; // clear any previous messages
        codePanel.SetActive(true); // make code panel visible
        GameUI.Instance.codePanelOpen = true; // tell GameUI script that code panel is open
        GameUI.Instance.MarkChange(); // recordd that a UI change happed
        Refresh(); // updat code panel to show current info
    }

    void Update()
    {
        if (!isOpen) return; // stop if code panel is not open
        Keyboard kb = Keyboard.current; // get keyboard currently being used
        if (kb == null) return; // return if no keyboard detected
        if (Time.frameCount == GameUI.Instance.LastChangeFrame) return;
        // stop keyboard input if ui changed during this same frame
        if (kb.escapeKey.wasPressedThisFrame) // check if player just pressed esc
        {
            Close(); // clos code panel
            return;
        }

        if (kb.backspaceKey.wasPressedThisFrame && entered.Length > 0)
        // check if back was pressed and there is at least one no. entered
        {
            entered = entered.Substring(0, entered.Length-1);
            // remov last entered no.
            feedback = ""; // clear any previous error message
            Refresh(); // update code panel
        }

        // check all possible number keys from 0 to 9.
        for (int d = 0; d < 10; d++)
        {
            if (entered.Length < 3 &&
                (kb[digitKeys[d]].wasPressedThisFrame || kb[numpadKeys[d]].wasPressedThisFrame))
            // check two thing, player has entered fewer than 3 number, either normal number key or numpad key was presd
            {
                entered += d.ToString(); // cvnert number into text and add it to entered code
                feedback = ""; // clear any previous error message
                Refresh(); // so we update code panel to display new number
            }
        }

        if ((kb.enterKey.wasPressedThisFrame || kb.numpadEnterKey.wasPressedThisFrame)
            && entered.Length == 3)
        // ok so this basicly check if enter or numpadenter was pressed and exactly 3 numbers have been enter
            Submit(); // check if entered code is corret
    }

    void Submit() // check entered code and opens chest if its corect
    {
        if (entered == correctCode) // if we eneter correct code
        {
            unlocked = true; // mark chest as unlocked so it cannot be opened agin
            AudioManager.PlaySfx(Sfx.ChestOpen); // play chest opening sound
            SpriteRenderer sr = GetComponent<SpriteRenderer>();// get SpriteRenderer attached to chestt
            if (openSprite != null) // check if an open chest sprite has been assigned
            {
                sr.sprite = openSprite; // change chest image to open chest sprite
                sr.color = Color.white; // reset sprite color to white s its original colors show correctl
            }
            else // ekse if no open sprite has been assigned
            {
                sr.color = openedColor; // change chest color to show that its opened
            }

            Inventory.Instance.redShards++; // add one red shard to player inventory
            GameUI.Instance.ShowMessage( "The chest opened! Red shard collected!");
            Close(); // clos code panel
        }
        else // e;se if entered code is incorrectt
        {
            AudioManager.PlaySfx(Sfx.WrongCode); // plau incorrect code sound
            feedback = "<color=#ff5555>Wrong code. Try again.</color>"; //erro message
            entered = ""; // clear incorrect code so player can try again
            Refresh(); // updet panel to show error message
        }
    }

    void Close() // close code panel
    {
        isOpen = false; // mark code panel as closed
        codePanel.SetActive(false); // hide code pane
        GameUI.Instance.codePanelOpen = false; // tell GameUI that code panel is no longer openn
        GameUI.Instance.MarkChange(); // record a ui change happened
    }

    void Refresh() // update what is displayed on code pane
    {
        string slots = ""; // creaet empty string to store three code slotss
        for (int i = 0; i < 3; i++) //so we run 3 times because code has 3 digits
        {
            slots += (i < entered.Length ? entered[i].ToString() : "_") + "  ";
            // if number has been entered for this position, show, else show _, add spaces between slots
        }
        codeText.text = "ENTER 3-DIGIT CODE\n\n<size=150%>" + slots + "</size>\n\n" + feedback + "\n\n<size=60%>Enter = confirm   Backspace = delete   Esc = close</size>";
        // update panel with code heading, 3 code slots, feedback or error message, instructions for using keyboard
    }
}