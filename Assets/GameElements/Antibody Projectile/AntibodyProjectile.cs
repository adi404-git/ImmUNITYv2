using UnityEngine;

public class AntibodyProjectile : MonoBehaviour
{
    public float speed    = 15f;
    public int   damage   = 10;
    public float lifetime = 3f;

    Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
    }

    public void Init(Vector2 direction)
    {
        rb.linearVelocity = direction.normalized * speed;
        Destroy(gameObject, lifetime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!GameManager.Instance.IsPlaying()) return;

        // Standard enemy
        if (other.CompareTag("Enemy"))
        {
            other.GetComponent<EnemyHealthAndXP>()?.TakeDamage(damage);
            Destroy(gameObject);
            return;
        }

        // RBC mutation
        if (other.CompareTag("RBC"))
        {
            other.GetComponent<RBCell>()?.OnHitByAntibody();
            Destroy(gameObject);
            return;
        }

        if (other.CompareTag("Wall"))
            Destroy(gameObject);
    }
}