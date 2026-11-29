using UnityEngine;

public class Trash : MonoBehaviour
{
    private bool collided = false;

    private void OnCollisionEnter2D(Collision2D collision)
    {

        if (collided)
        {
            return;
        }

        
        if (collision.gameObject.CompareTag("Player") || collision.gameObject.CompareTag("Ground"))
        {
            
            collided = true;

            
            gameObject.layer = LayerMask.NameToLayer("OnlyGround");

            
            if (collision.gameObject.CompareTag("Player"))
            {
                SoundManager.sm.PlaySoundOneShot(SoundManager.SoundTrack.Catch_Trash); // Play the trash catch sound effect
                Destroy(gameObject);
            }
            else if (collision.gameObject.CompareTag("Ground"))
            {
                SoundManager.sm.PlaySoundOneShot(SoundManager.SoundTrack.Miss_Trash); // Play the trash miss sound effect
                GameObject.Find("GameManager").GetComponent<GameManager>().IncreaseTrashLevel();
            }
        }
    }
}
