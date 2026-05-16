using UnityEngine;

public class InfiniteScroll : MonoBehaviour
{
   
    public float scrollSpeed = 2f;
    public int totalImages = 3;

    private float imageWidth;

    void Start()
    {
       
        imageWidth = GetComponent<SpriteRenderer>().bounds.size.x;
    }

    void Update()
    {
       
        transform.Translate(Vector3.left * scrollSpeed * Time.deltaTime);

        if (transform.position.x < -imageWidth)
        {
           
            Vector3 jumpVector = Vector3.right * (imageWidth * totalImages);
            
          
            transform.position += jumpVector;
        }
    }
}