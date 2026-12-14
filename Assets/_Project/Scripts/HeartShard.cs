using UnityEngine;

public class HeartShard : MonoBehaviour
{
    [Header("Idle Bobbing")]
    public float floatSpeed = 2.5f;
    public float floatHeight = 0.2f;

    private Vector3 startPosition;

    void Start()
    {
        startPosition = transform.position;
    }

    void Update()
    {
        // floating motion
        float newY = startPosition.y + Mathf.Sin(Time.time * floatSpeed) * floatHeight;
        transform.position = new Vector3(startPosition.x, newY, startPosition.z);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player")) return;

        collision.gameObject.SendMessage("EquipHeartShard", SendMessageOptions.DontRequireReceiver);

        if (Inventory.Instance != null) Inventory.Instance.hasHeartShard = true;
        if (GameUI.Instance != null) GameUI.Instance.ShowMessage("You found Rose's heart shard!");
        AudioManager.PlaySfx(Sfx.Pickup);

        Destroy(gameObject);
    }
}