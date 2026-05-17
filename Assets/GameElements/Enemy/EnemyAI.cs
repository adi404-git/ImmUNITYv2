using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyAI : MonoBehaviour
{
    public float moveSpeed = 2f;
    public float rotationSpeed = 5f;

    private Transform player;
    private Transform cachedTransform;
    private Rigidbody2D rb;

    void Start()
    {
        cachedTransform = transform;
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.freezeRotation = true; // Rotation handled manually

        FindPlayer();
    }

    void FindPlayer()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
            player = playerObj.transform;
    }

    void FixedUpdate()
    {
        // Don't move while game isn't running
        if (!GameManager.Instance.IsPlaying()) return;

        // Re-find player if lost (e.g. briefly disabled, then re-enabled)
        if (player == null)
        {
            FindPlayer();
            return;
        }

        Vector3 diff = player.position - cachedTransform.position;
        float sqrDist = diff.sqrMagnitude;
        if (sqrDist < 0.0001f) return;

        // Normalize once, reuse for both move and rotate
        float invMag = 1f / Mathf.Sqrt(sqrDist);
        Vector3 direction = diff * invMag;

        // Move via Rigidbody2D — respects physics, no jitter/tunnelling
        Vector2 newPos = rb.position + (Vector2)(direction * moveSpeed * Time.fixedDeltaTime);
        rb.MovePosition(newPos);

        // Rotation — enemy faces player (thanks to gemini)
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        Quaternion targetRot = Quaternion.Euler(0f, 0f, angle + 180f);
        cachedTransform.rotation = Quaternion.Slerp(cachedTransform.rotation, targetRot, rotationSpeed * Time.fixedDeltaTime);
    }
}