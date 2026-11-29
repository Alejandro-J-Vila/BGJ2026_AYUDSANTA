using System.Collections;
using UnityEngine;

public class SeagullBehaviour : MonoBehaviour
{
    public enum SeagullType : byte { Common, Bomber, Drone }
    public SeagullType seagullType;
    private GameObject[] trashPrefabs;
    private Transform[] droneLeftDropPoints;
    private Transform[] droneRightDropPoints;
    private Transform droneLeftExitPoint;
    private Transform droneRightExitPoint;
    private float speed;
    private float lifeTime;
    private float minDropTime;
    private float maxDropTime;
    private float startDelay;
    private float dropRate;
    private float dropInterval;

    private void Start()
    {
        if(seagullType == SeagullType.Common)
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
        if(seagullType != SeagullType.Drone)
        {
            transform.Translate(Vector2.right * speed * Time.deltaTime);
        }
    }

    public void ConfigureReferences(GameObject[] trashPrefabs, Transform[] leftDrops, Transform[] rightDrops, Transform leftExit, Transform rightExit)
    {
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
        SoundManager.sm.PlaySoundOneShot(SoundManager.SoundTrack.Drop_Trash); // Play the trash drop sound effect
        int randomIndex = Random.Range(0, trashPrefabs.Length);
        Instantiate(trashPrefabs[randomIndex], transform.position, Quaternion.identity);
    }

    private void CommonSeagullBehavior()
    {
        speed = 8f;
        lifeTime = 5f;
        minDropTime = 0.3f;
        maxDropTime = 2.5f;
        float randomDropTime = Random.Range(minDropTime, maxDropTime);
        Invoke("DropTrash", randomDropTime);
    }

    private void BomberSeagullBehavior()
    {
        speed = 3f;
        lifeTime = 7f;
        startDelay = 0.8f;
        dropRate = 0.8f;
        InvokeRepeating("DropTrash", startDelay, dropRate);
    }

    private void DroneSeagullBehavior()
    {
        speed = 16f;
        dropInterval = 1f;
        StartCoroutine(SeekAndDeployTrash());
    }

    private IEnumerator SeekAndDeployTrash()
    {
        // Determine the side the drone spawned on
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
