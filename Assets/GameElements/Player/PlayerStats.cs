using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class PlayerStats : MonoBehaviour
{
    [Header("Health")]
    public int   maxHealth             = 120;
    public int   currentHealth;
    public Slider healthBar;

    [Header("XP & Levelling")]
    public int   currentLevel          = 1;
    public int   currentXP             = 0;
    public int   xpToNextLevel         = 80;
    public float xpDifficultyMultiplier = 1.25f;

    public Slider             xpBar;
    public TextMeshProUGUI    levelText;

    // ── Auto-scaling per level-up (tunable in Inspector) ────
    [Header("Auto Level-Up Scaling")]
    public float healthScalePerLevel   = 1.08f;  // +8% max health each level
    public float moveSpeedScalePerLevel = 1.04f; // +4% move speed each level
    public float dashForceScalePerLevel = 1.05f; // +5% dash force each level
    // PlayerMovement and PlayerCombat resolved once in Start
    private PlayerMovement playerMovement;
    private PlayerCombat   playerCombat;

    // ── Event: any script subscribes without touching this file ─
    public event System.Action<int> OnLevelUp;
    public static PlayerStats Instance { get; private set; }

    private SpriteRenderer sr;
    private Color          originalColor;
    private ScoreManager   scoreManager;

    void Awake() { Instance = this; }

    void Start()
    {
        currentHealth  = maxHealth;
        RefreshHealthBar();

        if (xpBar) { xpBar.maxValue = xpToNextLevel; xpBar.value = 0; }

        UpdateLevelText();
        sr            = GetComponent<SpriteRenderer>();
        originalColor = sr.color;
        scoreManager  = FindObjectOfType<ScoreManager>();

        // Cache sibling components for auto-scaling
        playerMovement = GetComponent<PlayerMovement>();
        playerCombat   = GetComponent<PlayerCombat>();
    }

    // ── Health bar max kept in sync (called after any maxHealth change) ──
    public void RefreshHealthBar()
    {
        if (healthBar) { healthBar.maxValue = maxHealth; healthBar.value = currentHealth; }
    }

    public void TakeDamage(int damage)
    {
        if (currentHealth <= 0) return;
        currentHealth = Mathf.Max(currentHealth - damage, 0);
        if (healthBar) healthBar.value = currentHealth;
        StopCoroutine("DamageFlash");
        StartCoroutine("DamageFlash");
        CombatLog.Instance?.Log("-" + damage + " HP");
        if (currentHealth <= 0) Die();
    }

    public void Heal(int amount)
    {
        currentHealth = Mathf.Min(currentHealth + amount, maxHealth);
        if (healthBar) healthBar.value = currentHealth;
    }

    public void GainXP(int amount)
    {
        currentXP += amount;
        while (currentXP >= xpToNextLevel) LevelUp();
        if (xpBar) xpBar.value = currentXP;
        CombatLog.Instance?.Log("+" + amount + " XP");
    }

    void Die()
    {
        scoreManager?.GameOver();
        GameManager.Instance.TriggerDefeat();
        gameObject.SetActive(false);
    }

    void LevelUp()
    {
        currentXP    -= xpToNextLevel;
        currentLevel++;
        xpToNextLevel = Mathf.RoundToInt(xpToNextLevel * xpDifficultyMultiplier);

        if (xpBar) { xpBar.maxValue = xpToNextLevel; xpBar.value = currentXP; }
        UpdateLevelText();

        // ── Auto-scale stats — no pause, no cards, game continues ──
        ApplyLevelUpScaling();

        // Full heal on level up (feels rewarding, same as before)
        Heal(maxHealth);

        Debug.Log("[ImmUNITY] Reached Level " + currentLevel + "!");
        CombatLog.Instance?.Log("★ Level " + currentLevel + "! Stats increased.");

        // Broadcast for attack unlocks, spawner activation, crosshair etc.
        OnLevelUp?.Invoke(currentLevel);
    }

    void ApplyLevelUpScaling()
    {
        // Health
        maxHealth = Mathf.RoundToInt(maxHealth * healthScalePerLevel);
        RefreshHealthBar();

        // Move speed
        if (playerMovement != null)
            playerMovement.moveSpeed *= moveSpeedScalePerLevel;

        // Dash force
        if (playerCombat != null)
            playerCombat.dashForce *= dashForceScalePerLevel;
    }

    void UpdateLevelText()
    {
        if (levelText) levelText.text = "Lvl " + currentLevel;
    }

    IEnumerator DamageFlash()
    {
        sr.color = new Color(1f, 0.6f, 0.6f);
        yield return new WaitForSeconds(0.1f);
        sr.color = originalColor;
    }
}