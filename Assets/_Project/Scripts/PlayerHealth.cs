using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 5;
    public float invincibleTime = 1f;
    public Transform respawnPoint;
    public CameraFollow cam;
    public HealthBar healthBar;
    public int maxLives = 3;
    public Image[] hearts;
    public int Lives { get; private set; }    

    public int CurrentHealth { get; private set; }

    private bool invincible;
    private SpriteRenderer sr;
    private Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponentInChildren<SpriteRenderer>();
        CurrentHealth = maxHealth;
        Lives = maxLives;
    }

    void Start()
    {
        UpdateBar();
        UpdateLives();
    }

    public void TakeDamage(int amount)
    {
        if (invincible) return;

        CurrentHealth = Mathf.Max(0, CurrentHealth - amount);
        AudioManager.PlaySfx(Sfx.Hurt);
        UpdateBar();

        if (CurrentHealth <= 0)
        {
            Respawn();
        }
        else
        {
            StartCoroutine(InvincibilityFlash());
        }
    }

    public void Heal(int amount)
    {
        CurrentHealth = Mathf.Min(maxHealth, CurrentHealth + amount);
        UpdateBar();
    }

    public void SetRespawnPoint(Transform point)
    {
        respawnPoint = point;
    }

    public void Respawn()
    {
        Lives--;
        UpdateLives();

        if (Lives <= 0)
        {
            if (PauseMenu.Instance != null) PauseMenu.Instance.ShowDefeat();
            return;
        }

        AudioManager.PlaySfx(Sfx.Respawn);
        StopAllCoroutines();
        invincible = false;
        if (sr != null) sr.enabled = true;

        CurrentHealth = maxHealth;
        UpdateBar();

        if (respawnPoint != null)
            transform.position = respawnPoint.position;

        rb.linearVelocity = Vector2.zero;

        if (cam != null) cam.SnapToTarget();
    }

    IEnumerator InvincibilityFlash()
    {
        invincible = true;
        float timer = 0f;
        while (timer < invincibleTime)
        {
            if (sr != null) sr.enabled = !sr.enabled;
            yield return new WaitForSeconds(0.1f);
            timer += 0.1f;
        }
        if (sr != null) sr.enabled = true;
        invincible = false;
    }

    void UpdateBar()
    {
        if (healthBar != null) healthBar.SetHealth(CurrentHealth, maxHealth);
    }
    void UpdateLives()
    {
        for (int i = 0; i < hearts.Length; i++)
            if (hearts[i] != null) hearts[i].enabled = i < Lives;
    }
}