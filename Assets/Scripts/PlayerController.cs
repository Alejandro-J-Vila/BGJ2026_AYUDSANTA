using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public InputActionReference inputAction;
    private float speed = 10f;
    private Rigidbody2D rb;
    private Vector2 inputDirection;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void OnEnable()
    {
        inputAction.action.Enable();
    }

    private void OnDisable()
    {
        inputAction.action.Disable();
    }

    private void Update()
    {
        inputDirection = inputAction.action.ReadValue<Vector2>();

        if (inputDirection.x > 0.01f)
        {
            transform.rotation = Quaternion.Euler(0f, 180f, 0f);
        }
        else if (inputDirection.x < -0.01f)
        {
            transform.rotation = Quaternion.identity;
        }
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(inputDirection.x * speed, rb.linearVelocity.y);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Trash"))
        {
            Destroy(collision.gameObject);
        }
    }
}