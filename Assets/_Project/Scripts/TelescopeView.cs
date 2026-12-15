using UnityEngine;
using UnityEngine.InputSystem;

public class TelescopeView : MonoBehaviour
{
    public StarRoomPuzzle puzzle; // ok so this gets our star room puzzle script so we can check if telecope is unlocked
    public Transform player; // gets player pos so we can check how close they are to telescope
    public PlayerController playerMovement; // gets player movemet script
    public GameObject telescopePanel; // our telescope ui panell that opens when player interacts
    public RectTransform telescopeLens; // lens that player moees around to search for star
    public RectTransform targetStar; // where actual star is hidden in telocpe view
    public GameObject roomStar; // star object in our room that we activate once player finds it
    public float interactionDistance = 5f; // how close playyer needs to be before they can open telescope
    public float moveSpeed = 250f; // control how fast telescope lens moves around
    public float selectionDistance = 35f; // how close lens needs to be to star for player to select it
    private bool viewing = false; // keep track of wheter player is currently using telescope
    private bool found = false; // checs if player has already found star

    void Start()
    {telescopePanel.SetActive(false);} // ok so when game starts we hide telescope panel becuase player hasnt opened it yet

    void Update()
    {
        if (Keyboard.current == null) // check if kebyboard is connected
            return; 
        if (!viewing) // if player isnt currently looking thru telescope
        {
            float distance = Vector2.Distance(
                player.position, transform.position
            ); // calculate dist bw player and telescope
            if (!found && puzzle.TelescopeUnlocked && distance <= interactionDistance &&GameUI.Instance != null && !GameUI.Instance.IsAnyPanelOpen) // check if star isnt found, telscope is unlocked and player is close enough
            {GameUI.Instance.SetHint("Press E to open the telescope"); // show hint telling player to press e to open telescope
            }
            if (!found && puzzle.TelescopeUnlocked && distance <= interactionDistance && Keyboard.current.eKey.wasPressedThisFrame) // check if player preses e while close enough and telescope is unlocked
            {OpenTelescope(); // ok so now we open telescope view
            }
            return;
        }
        Vector2 movement = Vector2.zero; // start with no movemnt for telescope lens
        if (Keyboard.current.wKey.isPressed) // check if w is being presed
            movement.y += 1; // move lens up
        if (Keyboard.current.sKey.isPressed) // check if s is being presed
            movement.y -= 1; // move lens down
        if (Keyboard.current.aKey.isPressed) // check if a is being presed
            movement.x -= 1; // move lens to left
        if (Keyboard.current.dKey.isPressed) // check if d is being presed
            movement.x += 1; // move lens to right
        telescopeLens.anchoredPosition += movement.normalized*moveSpeed*Time.deltaTime; // move lens based on keyboard input nd speed
        RectTransform panelRect =telescopePanel.GetComponent<RectTransform>(); // get rect transform of telsocpe panel so we can check its size
        Vector2 position = telescopeLens.anchoredPosition; // get current lens position
        float maxX = panelRect.rect.width/2f; // calculate max horizontal movemnt
        float maxY = panelRect.rect.height/2f; // calculate max vertical movement
        position.x = Mathf.Clamp(position.x, -maxX, maxX); // make sure lens doesnt go outside panel horizontally
        position.y = Mathf.Clamp(position.y, -maxY, maxY); // same thing but for vertical movement
        telescopeLens.anchoredPosition = position; // update lens position 
        float starDistance = Vector2.Distance(telescopeLens.anchoredPosition,targetStar.anchoredPosition); // calculate dist b/w lens and hidden star
        if (Keyboard.current.spaceKey.wasPressedThisFrame && starDistance <= selectionDistance) // check if player prsses space while lens is close enough to star
        {
            found = true; // ok so now we mark star as found
            AudioManager.PlaySfx(Sfx.Solved); // play sfx when star is found
            roomStar.SetActive(true); // and make star appear in room
            Debug.Log("Star found!"); 
            CloseTelescope(); // close telsope view after finding star
        }
        if (Keyboard.current.escapeKey.wasPressedThisFrame) // check if player presses escape to leave telescope
        {
            CloseTelescope(); // close telescope and return to normal game
        }
    }
    void OpenTelescope()
    {
        viewing = true; // set viewng to true so game knows player is using telescope
        telescopePanel.SetActive(true); // show telescope panel on screen
        GameUI.Instance.codePanelOpen = true; // tell gameui that a panel is open so other interactions dont happen
        GameUI.Instance.MarkChange(); // mark that ui has changged this frame
    }
    void CloseTelescope()
    {
        viewing = false; // player is no longer using telescope
        telescopePanel.SetActive(false); // so we hide telescope panel
        GameUI.Instance.codePanelOpen = false; // tell gameui that panel is now closed
        GameUI.Instance.MarkChange(); // update ui change frame so other interractions dont happen at same time
    }
}
