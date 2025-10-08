using UnityEngine;

public class patrolScript : MonoBehaviour
{
    public float moveDistance = 5f;   
    public float moveSpeed = 2f;      

    private Vector3 startPos;

    void Start()
    {
        startPos = transform.position;
    }

    void Update()
    {
        // Move forward 
        transform.position += transform.up * moveSpeed * Time.deltaTime;

        //go back when reaching movedistance
        if (moveDistance != 0)
        {
            if (Vector3.Distance(transform.position, startPos) >= moveDistance)
            {
                transform.Rotate(0f, 0f, 180f);
                startPos = transform.position;
            }
        }
        
    }
}
