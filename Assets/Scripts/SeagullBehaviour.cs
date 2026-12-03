using System.Collections;
using UnityEngine;

public class SeagullBehaviour : MonoBehaviour
{
    // Enum to represent the different types of seagulls
    public enum SeagullType : byte { Common, Bomber, Drone }
    public SeagullType seagullType; // The type of seagull this instance represents
    private GameObject[] trashPrefabs; // Array of trash prefabs that the seagull can drop
    private Transform[] droneLeftDropPoints; // Array of drop points for the drone seagull on the left side
    private Transform[] droneRightDropPoints; // Array of drop points for the drone seagull on the right side
    private Transform droneLeftExitPoint; // The exit point for the drone seagull on the left side
    private Transform droneRightExitPoint; // The exit point for the drone seagull on the right side
    private float speed; // The speed at which the seagull moves
    private float lifeTime; // The lifetime of the seagull before it is destroyed
    private float minDropTime; // The minimum time before the seagull drops trash
    private float maxDropTime; // The maximum time before the seagull drops trash
    private float startDelay; // The delay before the seagull starts dropping trash
    private float dropRate; // The rate at which the seagull drops trash
    private float dropInterval; // The interval between trash drops for the drone seagull
    private GameManager gm; // Reference to the GameManager instance

    private void Start()
    {
        // Get the GameManager component from the GameManager object in the scene
        gm = GameObject.Find("GameManager").GetComponent<GameManager>();
        // Configure the behavior of the seagull based on its type
        if (seagullType == SeagullType.Common)
        {
            CommonSeagullBehavior();
            Destroy(gameObject, lifeTime);
        }
        else if(seagullType == SeagullType.Bomber)
        {
            BomberSeagullBehavior();
            Destroy(gameObject, lifeTime);
        }
        else if(seagullType == SeagullType.Drone)
        {
            DroneSeagullBehavior();
        }
    }

    private void Update()
    {
        // If the game is paused, do not update the seagull's behavior
        if (gm.IsGamePaused())
        {
            return;
        }
        // Move the seagull to the right if it is not a drone type
        if (seagullType != SeagullType.Drone)
        {
            transform.Translate(Vector2.right * speed * Time.deltaTime);
        }
    }

    public void ConfigureReferences(GameObject[] trashPrefabs, Transform[] leftDrops, Transform[] rightDrops, Transform leftExit, Transform rightExit)
    {
        // Configure the references for the seagull based on its type
        if (seagullType == SeagullType.Drone)
        {
            this.droneLeftDropPoints = leftDrops;
            this.droneRightDropPoints = rightDrops;
            this.droneLeftExitPoint = leftExit;
            this.droneRightExitPoint = rightExit;
        }
        this.trashPrefabs = trashPrefabs;
    }

    private void DropTrash()
    {
        // Play the trash drop sound effect and instantiate a random trash prefab at the seagull's position
        SoundManager.sm.PlaySoundOneShot(SoundManager.SoundTrack.Drop_Trash);
        int randomIndex = Random.Range(0, trashPrefabs.Length);
        Instantiate(trashPrefabs[randomIndex], transform.position, Quaternion.identity);
    }

    private void CommonSeagullBehavior()
    {
        // Configure the behavior of the common seagull type
        speed = 8f;
        lifeTime = 5f;
        minDropTime = 0.3f;
        maxDropTime = 2.5f;
        float randomDropTime = Random.Range(minDropTime, maxDropTime);
        Invoke("DropTrash", randomDropTime);
    }

    private void BomberSeagullBehavior()
    {
        // Configure the behavior of the bomber seagull type
        speed = 3f;
        lifeTime = 7f;
        startDelay = 0.8f;
        dropRate = 0.8f;
        InvokeRepeating("DropTrash", startDelay, dropRate);
    }

    private void DroneSeagullBehavior()
    {
        // Configure the behavior of the drone seagull type
        speed = 16f;
        dropInterval = 1f;
        StartCoroutine(SeekAndDeployTrash());
    }

    private IEnumerator SeekAndDeployTrash()
    {
        // Determine the side the drone seagull spawned on
        bool spawnedRight = Mathf.Approximately(Mathf.Sign(transform.position.x), 1f);
        // Determine the opposite side drop points
        Transform[] oppositeSideDrops;
        if (spawnedRight)
        {
            oppositeSideDrops = droneLeftDropPoints;
        }
        else
        {
            oppositeSideDrops = droneRightDropPoints;
        }
        // Determine the same side drop points
        Transform[] sameSideDrops;
        if (spawnedRight)
        {
            sameSideDrops = droneRightDropPoints;
        }
        else
        {
            sameSideDrops = droneLeftDropPoints;
        }
        // Determine the exit point
        Transform exit;
        if (spawnedRight)
        {
            exit = droneRightExitPoint;
        }
        else
        {
            exit = droneLeftExitPoint;
        }
        // Determine the indices of the drop points to use
        int indexFirstDrop = Random.Range(0, oppositeSideDrops.Length);
        int indexSecondDrop = Random.Range(0, sameSideDrops.Length);
        int indexThirdDrop = Random.Range(0, oppositeSideDrops.Length);
        // Determine the flight route based on the drop points
        Transform[] flightRoute = new Transform[]
        {
            oppositeSideDrops[indexFirstDrop],
            sameSideDrops[indexSecondDrop],
            oppositeSideDrops[indexThirdDrop]
        };
        // Move to each drop point, drop trash, and wait for the drop interval
        foreach (Transform dropPoint in flightRoute)
        {
            yield return StartCoroutine(MoveToLocation(dropPoint.position));
            yield return new WaitForSeconds(dropInterval);
            DropTrash();
        }
        // Move to the exit point and destroy the drone seagull
        yield return StartCoroutine(MoveToLocation(exit.position));
        Destroy(gameObject);
    }

    private IEnumerator MoveToLocation(Vector2 location)
    {
        // Determine the direction to face based on the target location
        float diffX = location.x - transform.position.x;
        // Rotate the seagull to face the target location
        if (Mathf.Approximately(diffX, 0f) == false)
        {
            if (Mathf.Sign(diffX) == 1f)
            {
                transform.rotation = Quaternion.identity;
            }
            else
            {
                transform.rotation = Quaternion.Euler(0f, 180f, 0f);
            }
        }
        // Move towards the target location until the seagull reaches it
        while (Mathf.Approximately(Vector2.Distance(transform.position, location), 0f) == false)
        {
            transform.position = Vector2.MoveTowards(transform.position, location, speed * Time.deltaTime);
            yield return null;
        }
        // Ensure the seagull is exactly at the target location
        transform.position = location;
    }
}
