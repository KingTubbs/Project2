using UnityEngine;

public class MovementScript : MonoBehaviour
{

    public float moveSpeed = 2f;
    public float maxSpeed = 4f;

    public float rotationSpeed = 200f;
    public Rigidbody2D rb;

    private float moveInput;
    private float rotationInput;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        moveInput = Input.GetAxisRaw("Vertical");
        rotationInput = Input.GetAxisRaw("Horizontal");
    }

    void FixedUpdate()
    {
        rb.MoveRotation(rb.rotation - rotationInput * rotationSpeed * Time.fixedDeltaTime);

        Vector2 moveDirection = transform.up * moveInput;
        rb.AddForce(moveDirection * moveSpeed);

        if (rb.linearVelocity.magnitude > maxSpeed)
            rb.linearVelocity = rb.linearVelocity.normalized * maxSpeed;
    }
}
