using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("--- MOVEMENT ---")]
    public float forwardSpeed = 10f;
    public float laneChangeSpeed = 10f;

    [Header("--- JUMPING ---")]
    public float jumpForce = 8f;

    [Header("--- LANES ---")]
    public float laneDistance = 2.5f;

    [Header("--- SPEED INCREASE ---")]
    public float speedIncrease = 0.5f;

    // Private variables — not shown in Inspector
    private int currentLane = 1;
    private float targetX = 0f;
    private bool isGrounded = true;
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        currentLane = 1;
        targetX = 0f;
    }

    void Update()
    {
        if (GameManager.Instance == null)
            return;

        if (GameManager.Instance.gameOver)
            return;

        HandleInput();

        forwardSpeed += speedIncrease * Time.deltaTime;
    }

    void FixedUpdate()
    {
        if (GameManager.Instance == null)
            return;

        if (GameManager.Instance.gameOver)
            return;

        MovePlayer();
    }

    void HandleInput()
    {
        // --- MOVE LEFT ---
        if (Input.GetKeyDown(KeyCode.LeftArrow) ||
            Input.GetKeyDown(KeyCode.A))
        {
            if (currentLane > 0)
            {
                currentLane--;
                UpdateTargetX();
            }
        }

        // --- MOVE RIGHT ---
        if (Input.GetKeyDown(KeyCode.RightArrow) ||
            Input.GetKeyDown(KeyCode.D))
        {
            if (currentLane < 2)
            {
                currentLane++;
                UpdateTargetX();
            }
        }

        // --- JUMP ---
        if (Input.GetKeyDown(KeyCode.Space) ||
            Input.GetKeyDown(KeyCode.UpArrow) ||
            Input.GetKeyDown(KeyCode.W))
        {
            if (isGrounded)
            {
                rb.AddForce(
                    Vector3.up * jumpForce,
                    ForceMode.Impulse
                );
                isGrounded = false;
            }
        }
    }

    void UpdateTargetX()
    {
        targetX = (currentLane - 1) * laneDistance;
    }

    void MovePlayer()
    {
        float newX = Mathf.MoveTowards(
            transform.position.x,
            targetX,
            laneChangeSpeed * Time.fixedDeltaTime
        );

        rb.MovePosition(new Vector3(
            newX,
            rb.position.y,
            rb.position.z + forwardSpeed * Time.fixedDeltaTime
        ));
    }

    private void OnCollisionEnter(Collision collision)
    {
        // Land back on ground — allow jumping again
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }

        // Hit obstacle — trigger game over
        if (collision.gameObject.CompareTag("Obstacle"))
        {
            GameManager.Instance.GameOver();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Obstacle"))
        {
            GameManager.Instance.GameOver();
        }
    }
}