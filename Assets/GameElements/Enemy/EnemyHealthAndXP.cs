using UnityEngine;

public class EnemyHealthAndXP : MonoBehaviour
{
    public int maxHealth = 100; // Bacterium = 100, Rhinovirus = 30
    public int xpReward = 20;   // How much XP player gets
    public int damageToPlayer = 10; // How much it hurts if player bumps it

    private int currentHealth;
    private SpriteRenderer sprite;
    private Color originalColor;

    void Start()
    {
        currentHealth = maxHealth;
        sprite = GetComponent<SpriteRenderer>();
        if (sprite) originalColor = sprite.color;
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        
        // Visual Feedback (Flash White)
        StartCoroutine(FlashDamage());

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
       
        PlayerStats player = FindObjectOfType<PlayerStats>();
        if (player != null)
        {
            player.GainXP(xpReward);
        }

       
        Debug.Log($"{gameObject.name} Died.");
        Destroy(gameObject);
    }

    
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            //Rest I have added in the player stats i made This is just to link it
        }
    }

    System.Collections.IEnumerator FlashDamage()
    {
        if (sprite) sprite.color = Color.white;
        yield return new WaitForSeconds(0.1f);
        if (sprite) sprite.color = originalColor;
    }
}