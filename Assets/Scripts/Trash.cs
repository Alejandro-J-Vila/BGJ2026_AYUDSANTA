using UnityEngine;

public class Trash : MonoBehaviour
{
    private bool collided = false; // Flag to track if the trash has already collided with the player or ground

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Check if the trash has already collided with the player or ground
        if (collided)
        {
            return;
        }
        // Check if the collision is with the player or ground
        if (collision.gameObject.CompareTag("Player") || collision.gameObject.CompareTag("Ground"))
        {
            // Set the collided flag to true to prevent further collisions
            collided = true;
            // Change the layer of the trash object to "OnlyGround" to prevent further collisions with the player
            gameObject.layer = LayerMask.NameToLayer("OnlyGround");
            // Play the appropriate sound effect based on the collision
            if (collision.gameObject.CompareTag("Player"))
            {
                // Increase the score when the trash is caught by the player
                SoundManager.sm.PlaySoundOneShot(SoundManager.SoundTrack.Catch_Trash); // Play the trash catch sound effect
                Destroy(gameObject);
            }
            else if (collision.gameObject.CompareTag("Ground"))
            {
                // Increase the trash level when the trash hits the ground
                SoundManager.sm.PlaySoundOneShot(SoundManager.SoundTrack.Miss_Trash); // Play the trash miss sound effect
                GameObject.Find("GameManager").GetComponent<GameManager>().IncreaseTrashLevel();
            }
        }
    }
}
