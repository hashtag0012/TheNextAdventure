using UnityEngine;
using TMPro;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health")]
    public int maxHealth = 100;
    public int currentHealth;

    [Header("UI")]
    public TextMeshProUGUI healthText;

    [Header("Respawn")]
    public Transform respawnPoint;
    public float respawnDelay = 2f;

    [Header("Damage Settings")]
    public float invincibilityTime = 0.5f;

    private bool isDead = false;
    private bool isInvincible = false;

    void Start()
    {
        currentHealth = maxHealth;
        UpdateUI();
    }

    public void TakeDamage(int amount)
    {
        if (isDead || isInvincible) return;

        currentHealth -= amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        UpdateUI();

        if (currentHealth <= 0)
        {
            Die();
        }
        else
        {
            StartCoroutine(Invincibility());
        }
    }

    void Die()
    {
        isDead = true;
        Debug.Log("Player Died");

        // Disable movement if you have a controller script
        var movement = GetComponent<MonoBehaviour>(); // replace with your movement script if needed
        // Example:
        // GetComponent<PlayerMovement>().enabled = false;

        StartCoroutine(Respawn());
    }

    System.Collections.IEnumerator Respawn()
    {
        yield return new WaitForSeconds(respawnDelay);

        currentHealth = maxHealth;
        UpdateUI();

        if (respawnPoint != null)
            transform.position = respawnPoint.position;

        isDead = false;

        // Re-enable movement if disabled
        // GetComponent<PlayerMovement>().enabled = true;
    }

    System.Collections.IEnumerator Invincibility()
    {
        isInvincible = true;
        yield return new WaitForSeconds(invincibilityTime);
        isInvincible = false;
    }

    void UpdateUI()
    {
        if (healthText != null)
            healthText.text = "Health: " + currentHealth;
    }
}