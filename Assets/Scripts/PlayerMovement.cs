using UnityEngine;
using TMPro;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movimiento")]
    public float speed = 5f;
    public TextMeshProUGUI countText;
    public GameObject winTextObject;

    [Header("Salto")]
    public float jumpForce = 7f;
    public float groundCheckDistance = 1.1f;

    private Rigidbody rb;
    private int count;
    private Vector3 moveInput;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true; // evita que la cápsula se caiga
        count = 0;

        SetCountText();
        winTextObject.SetActive(false);
    }

    void Update()
    {
        HandleInput();
        Jump();
    }

    void FixedUpdate()
    {
        Move();
    }

    void SetCountText()
    {
        countText.text = "X "+ count.ToString();
        if (count >= 6)
        {
            winTextObject.SetActive(true);
            
        }
    }

    void HandleInput()
    {
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");
        moveInput = new Vector3(x, 0, z);
    }

    void Move()
    {
        Vector3 velocity = moveInput * speed;
        velocity.y = rb.linearVelocity.y; // mantener la gravedad
        rb.linearVelocity = velocity;
    }

    void Jump()
    {
        if (Input.GetKeyDown(KeyCode.Space) && IsGrounded())
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }
    }

    bool IsGrounded()
    {
        // Raycast hacia abajo desde el centro del player
        return Physics.Raycast(transform.position, Vector3.down, groundCheckDistance);
    }

    // Debug para ver el Raycast en la escena
    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawLine(transform.position, transform.position + Vector3.down * groundCheckDistance);
    }

    void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.CompareTag("PickUp"))
        {
            other.gameObject.SetActive(false);
            count = count + 1;

            SetCountText();
        }
        
    }
}
