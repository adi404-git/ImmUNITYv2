using UnityEngine;

public class ProteinPickup : MonoBehaviour
{
    public float flowSpeed = 2f;
    public float rotationSpeed = 90f;

    [Range(0f, 1f)]
    public float healPercent = 0.2f;

    public float destroyX = -15f;

    private Transform cachedTransform;

    void Start()
    {
        cachedTransform = transform;
    }

    void Update()
    {
        cachedTransform.Translate(Vector2.left * (flowSpeed * Time.deltaTime), Space.World);
        cachedTransform.Rotate(0f, 0f, rotationSpeed * Time.deltaTime);

        if (cachedTransform.position.x < destroyX)
            Destroy(gameObject);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        PlayerStats stats = other.GetComponent<PlayerStats>();
        if (stats != null)
        {
            int healAmount = Mathf.RoundToInt(stats.maxHealth * healPercent);
            // Use Heal() so the health bar slider is also updated correctly
            stats.Heal(healAmount);
        }

        CombatLog.Instance?.Log("Consumed Protein! Health +20%");
        Destroy(gameObject);
    }
}