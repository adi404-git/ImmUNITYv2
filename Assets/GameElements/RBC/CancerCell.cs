using UnityEngine;

// Attached at runtime when an RBC transforms. Reuses EnemyHealthAndXP + EnemyAI.
public class CancerCell : MonoBehaviour
{
    public int maxHealth = 60;
    public int xpReward = 35;
    public int damageToPlayer = 15;
    public float moveSpeed = 1.8f;
    public float rotationSpeed = 3f;

    void Start()
    {
        // Wire up EnemyHealthAndXP
        EnemyHealthAndXP hp = gameObject.AddComponent<EnemyHealthAndXP>();
        hp.maxHealth = maxHealth;
        hp.xpReward = xpReward;
        hp.damageToPlayer = damageToPlayer;

        // Wire up EnemyAI for movement
        EnemyAI ai = gameObject.AddComponent<EnemyAI>();
        ai.moveSpeed = moveSpeed;
        ai.rotationSpeed = rotationSpeed;

        // Tag as Enemy so projectiles and collision logic recognise it
        gameObject.tag = "Enemy";

        Debug.Log("[ImmUNITY] RBC mutated into a Cancer Cell!");
        if (CombatLog.Instance != null)
            CombatLog.Instance.Log("⚠ RBC mutated! Cancer Cell detected!");
    }
}