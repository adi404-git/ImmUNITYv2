using UnityEngine;

public class EnemyHealthAndXP : MonoBehaviour
{
    public int maxHealth = 100;
    public int xpReward = 20;
    public int damageToPlayer = 10;

    private int currentHealth;
    private SpriteRenderer sprite;
    private Color originalColor;
    private bool isDead = false;

    // Instance reference (not static — static survives scene reload and goes stale)
    private PlayerStats playerStats;

    void Start()
    {
        currentHealth = maxHealth;
        sprite = GetComponent<SpriteRenderer>();
        if (sprite) originalColor = sprite.color;

        playerStats = FindObjectOfType<PlayerStats>();
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return; // Guard against hitting a dying enemy twice

        currentHealth -= damage;

        // Stop any running flash, restart cleanly — prevents color stacking
        StopCoroutine("FlashDamage");
        StartCoroutine("FlashDamage");

        if (currentHealth <= 0)
            Die();
    }

    void Die()
    {
        if (isDead) return; // Prevent double-death from rapid hits
        isDead = true;

        if (playerStats != null)
            playerStats.GainXP(xpReward);

        Destroy(gameObject);
    }

    System.Collections.IEnumerator FlashDamage()
    {
        if (sprite) sprite.color = Color.white;
        yield return new WaitForSeconds(0.1f);
        // Only restore if still alive (not destroyed mid-flash)
        if (sprite) sprite.color = originalColor;
    }
}