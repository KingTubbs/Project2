using UnityEngine;

public class PlayerCollision : MonoBehaviour
{

    private bool touchingGoal;
    private bool touchingRim;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        touchingGoal = false;
        touchingRim = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (touchingGoal && !touchingRim)
        {
            Debug.Log("inside goal");
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Obstacle"))
        {
            Debug.Log("hit obstacle");
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Pickup"))
        {
            Debug.Log("Picked up item!");
            Destroy(other.gameObject);
        }

        if (other.CompareTag("Goal"))
        {
            touchingGoal = true;
        }

        if (other.CompareTag("Rim"))
        {
            touchingRim = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Goal"))
        {
            touchingGoal = false;
        }

        if (other.CompareTag("Rim"))
        {
            touchingRim = false;
        }
    }

}
