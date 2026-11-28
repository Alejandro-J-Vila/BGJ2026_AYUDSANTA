using UnityEngine;

public class SeagullMovement : MonoBehaviour
{
    private float speed = 8f;
    private float lifeTime = 5f; // Time in seconds before the seagull is destroyed

    private void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    private void Update()
    {
        transform.Translate(Vector2.right * speed * Time.deltaTime);
    }
}
