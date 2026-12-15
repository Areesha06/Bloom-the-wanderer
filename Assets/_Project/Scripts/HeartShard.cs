using UnityEngine;
public class HeartShard : MonoBehaviour
{
    [Header("Idle Bobbing")] // ok so this is headin gfor inspecor
    public float floatSpeed =2.5f; // control how fast shard move up down
    public float floatHeight = 0.2f; // control how high and low shard float
    private Vector3 startPosition; // store orginal pos of shard

    void Start()
    {startPosition = transform.position;} // save starting pos when game begin

    void Update()
    {
        float newY = startPosition.y + Mathf.Sin(Time.time * floatSpeed) * floatHeight; // ok so now we use sin to create smooth up down movment
        transform.position = new Vector3(startPosition.x, newY, startPosition.z); // update pos onlyh for y
    }
    void OnTriggerEnter2D(Collider2D collision) // ok so when shard trigger collider is interacted wirh
    {
        if (!collision.CompareTag("Player")) return; // only allow playr to collect this shard
        collision.gameObject.SendMessage("EquipHeartShard", SendMessageOptions.DontRequireReceiver); // send message to player to equip heart sharrd but dont give eror if method is mising
        if (Inventory.Instance != null)
        {
            Inventory.Instance.hasHeartShard = true; // if inventory exist mark heart shard as collected
            Inventory.Instance.CheckEnding();
        }
        

        if (GameUI.Instance != null) GameUI.Instance.ShowMessage("You found Rose's heart shard!"); // show message when player collect shard
        AudioManager.PlaySfx(Sfx.Pickup); // play pickup sfx
        Destroy(gameObject); // remove shard
    }
}