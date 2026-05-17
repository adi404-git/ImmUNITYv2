using UnityEngine;

public class InfiniteScroll : MonoBehaviour
{
    public float scrollSpeed = 2f;
    public int totalImages = 3;

    private float imageWidth;
    private float jumpDistance;
    private Transform cachedTransform;

    void Start()
    {
        cachedTransform = transform;
        imageWidth = GetComponent<SpriteRenderer>().bounds.size.x;
        // Pre-compute so we don't multiply every frame
        jumpDistance = imageWidth * totalImages;
    }

    void Update()
    {
        cachedTransform.Translate(Vector3.left * (scrollSpeed * Time.deltaTime));

        if (cachedTransform.position.x < -imageWidth)
            cachedTransform.position += new Vector3(jumpDistance, 0f, 0f);
    }
}