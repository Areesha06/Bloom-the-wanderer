using UnityEngine;
using UnityEngine.InputSystem;

public class PotionDrinker : MonoBehaviour
{
    public int healAmount =3; // this is health player get back when using a potion
    private PlayerHealth health; // this store our player health script

    void Awake() { health = GetComponent<PlayerHealth>(); } // ok so here we get playerhealth from same gameobject
    void Update()
    {
        Keyboard kb = Keyboard.current; // now get current keybboard so we can check if h key is pressed
        if (kb == null || !kb.hKey.wasPressedThisFrame) return; // if theres no keyboard or h wasnt pressed then return
        if (GameUI.Instance != null && GameUI.Instance.IsAnyPanelOpen) return; // ok so we dont want player using potions while any ui panel is open
        Inventory inv = Inventory.Instance; // now get our shared inventroy instace
        if (inv == null || inv.healthPotions <= 0) return; // if inventory doesnt exist or we have no potions then return
        if (health.CurrentHealth >= health.maxHealth) // check if player already has full health
        {GameUI.Instance.ShowMessage("Your health is already full."); 
            return; 
        }
        inv.healthPotions--; // now we can remove one potion from inventry since player just used it
        health.Heal(healAmount); // now we restore player healtth by heal amount we set above
        AudioManager.PlaySfx(Sfx.Potion); // play potion sfx
        GameUI.Instance.ShowMessage("You drank the health potion!"); 
    }
}