using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public InputActionReference inputAction; // Reference to the input action for player movement
    private GameManager gm; // Reference to the GameManager script
    private float speed = 10f; // Speed at which the player moves
    private Rigidbody2D rb; // Reference to the Rigidbody2D component for physics-based movement
    private Vector2 inputDirection; // Direction of player input for movement

    private void Awake()
    {
        // Get the Rigidbody2D component attached to the player
        rb = GetComponent<Rigidbody2D>();
        // Get the GameManager component from the GameObject named "GameManager"
        gm = GameObject.Find("GameManager").GetComponent<GameManager>();
    }

    private void OnEnable()
    {
        // Enable the input action when the script is enabled
        inputAction.action.Enable();
    }

    private void OnDisable()
    {
        // Disable the input action when the script is disabled
        inputAction.action.Disable();
    }

    private void Update()
    {
        // Check if the game is paused; if so, do not process input
        if (gm.IsGamePaused())
        {
            return;
        }
        // Read the input direction from the input action
        inputDirection = inputAction.action.ReadValue<Vector2>();
        // Rotate the player based on the input direction
        if (inputDirection.x > 0.01f)
        {
            // Rotate the player to face right when moving right
            transform.rotation = Quaternion.Euler(0f, 180f, 0f);
        }
        else if (inputDirection.x < -0.01f)
        {
            // Rotate the player to face left when moving left
            transform.rotation = Quaternion.identity;
        }
    }

    private void FixedUpdate()
    {
        // Check if the game is paused; if so, do not process movement
        if (gm.IsGamePaused())
        {
            return;
        }
        // Move the player based on the input direction and speed, while preserving the current vertical velocity
        rb.linearVelocity = new Vector2(inputDirection.x * speed, rb.linearVelocity.y);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Check if the player collides with a trash object
        if (collision.gameObject.CompareTag("Trash"))
        {
            // Destroy the trash object and increase the player's score
            Destroy(collision.gameObject);
            gm.IncreaseScore();
        }
    }
}