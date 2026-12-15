using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;

public class DarkRoomLighting : MonoBehaviour
{
    public Light2D globalLight; // main light of room
    public Light2D shardLight; // special light that comes from red shard
    private bool playerInside = false; // this check if player is currently inside dark room or not

    void Start()
    {shardLight.enabled =false;} // so when game starts, shard light is off

    void Update()
    {
        if (playerInside && Keyboard.current != null &&
            Keyboard.current.fKey.wasPressedThisFrame) // so we chck if player is inside, keybard exists and F ws pressed
        {
            if (Inventory.Instance.redShards > 0) // now we check if player has 1 red shard in inventory
            {shardLight.enabled = !shardLight.enabled; // ify do, we on shard light, so if its on it turns off and same for opppsote
                AudioManager.PlaySfx(Sfx.Light); // play light ssfx whenever player on it
            }
        }
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) //  check if player enter rom
        {
            playerInside =true; // now we mark that player is insie dark room
            globalLight.intensity =0.02f; // make main room light dim so room become dark
        }
    }
    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player")) //check if player leave
        {
            playerInside= false; // mark that player is not inside room
            globalLight.intensity = 1f; // get main light to its normal brightness
            shardLight.enabled = false; // turn off shard light when player leabe room
        }
    }
}