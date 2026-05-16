using UnityEngine;

public class RBCell : MonoBehaviour
{
    public float flowSpeed = 5f;
    public float destroyXPosition = -11f; // When to delete (Left side of screen)
    public float destroyX2Position = 15f; 
    //Just in case the RBC drifts to right side by Physics this will ensure it gets destroyed so it doesnt lag the game.
    void Update()
    {
        transform.Translate(Vector3.left * flowSpeed * Time.deltaTime);

        if (transform.position.x < destroyXPosition)
        {
            Destroy(gameObject);
        }
        if (transform.position.x > destroyX2Position)
        {
            Destroy(gameObject);
        }
    }
}