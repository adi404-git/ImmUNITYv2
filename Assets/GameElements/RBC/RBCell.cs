using UnityEngine;

public class RBCell : MonoBehaviour
{
    public float flowSpeed = 5f;
    public float destroyXPosition = -11f;
    public float destroyX2Position = 15f;

    [Header("Cancer Mutation")]
    [Range(0f, 1f)]
    public float cancerChance = 0.3f;   // 30% on antibody hit
    public Sprite cancerSprite;          // Assign in Inspector

    private Transform cachedTransform;
    private bool isCancer = false;

    void Start()
    {
        cachedTransform = transform;
    }

    void Update()
    {
        if (isCancer) return; // EnemyAI takes over movement after mutation

        cachedTransform.Translate(Vector3.left * (flowSpeed * Time.deltaTime));

        float x = cachedTransform.position.x;
        if (x < destroyXPosition || x > destroyX2Position)
            Destroy(gameObject);
    }

    // Called by AntibodyProjectile when it hits an RBC
    public void OnHitByAntibody()
    {
        if (isCancer) return;

        if (Random.value <= cancerChance)
            TransformToCancer();
    }

    void TransformToCancer()
    {
        isCancer = true;

        if (cancerSprite != null)
        {
            SpriteRenderer sr = GetComponent<SpriteRenderer>();
            if (sr != null) sr.sprite = cancerSprite;
        }

        gameObject.AddComponent<CancerCell>();
    }
}