using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class PlayerControllerNewInput : MonoBehaviour
{
    public float moveSpeed = 6f;
    public float jumpForce = 10f;

    private Rigidbody rb;
    private bool isGrounded;
    private Vector2 moveInput = Vector2.zero;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
    }

    // Send Messages erwartet diese Signatur: InputValue
    public void OnMove(InputValue value)
    {
        // value.Get<Vector2>() liefert WASD / Pfeile als Vector2
        moveInput = value.Get<Vector2>();
    }

    public void OnJump(InputValue value)
    {
        Debug.Log($"OnJump called, pressed={value.isPressed}, grounded={isGrounded}");
        // value.isPressed oder value.Get<float>() (1/0) je nach Binding
        if (value.isPressed && isGrounded)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            isGrounded = false;
        }
    }

    void FixedUpdate()
    {
        Vector3 move = new Vector3(moveInput.x, 0f, moveInput.y) * moveSpeed;
        rb.linearVelocity = new Vector3(move.x, rb.linearVelocity.y, move.z);
    }

    void OnCollisionEnter(Collision collision)
    {
        Debug.Log("Collided with: " + collision.gameObject.name);
    
        if (collision.gameObject.CompareTag("Floor") || collision.gameObject.CompareTag("Pathway"))
        {
            isGrounded = true;
        }
    }


    // Optional: Trigger als GameOver
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Floor")) // z.B. Lava als Trigger
        {
            Debug.Log("Game Over");
            Destroy(gameObject);
        }
    }
}
