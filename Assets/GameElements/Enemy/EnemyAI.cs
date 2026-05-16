using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    public float moveSpeed = 2f;     
    public float rotationSpeed = 5f;  
    
    private Transform player;

    void Start()
    {
      
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
        }
    }

    void Update()
    {
       
        if (player == null) return;

      
        Vector3 direction = player.position - transform.position;
        direction.Normalize();

       
        transform.Translate(direction * moveSpeed * Time.deltaTime, Space.World);

     // thanks to gemini- this code helps the enemy (bacillus) face towards player always
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        Quaternion targetRotation = Quaternion.Euler(new Vector3(0, 0, angle + 180));
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
    }
}