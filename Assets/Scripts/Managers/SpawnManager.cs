using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public GameObject seagullRightSpawn;
    public GameObject seagullLeftSpawn;
    public GameObject[] seagullPrefabs;
    public GameObject[] trashPrefabs;
    public Transform[] droneLeftDropPoints;
    public Transform[] droneRightDropPoints;
    public Transform droneLeftExitPoint;
    public Transform droneRightExitPoint;
    private float topSeagullSpawnLimitY = 4f;
    private float bottomSeagullSpawnLimitY = -1f;
    private float seagullSpawnTimer = 0f; // Timer to track when to spawn the next seagull
    private float seagullSpawnInterval; // Interval between seagull spawns

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        switch(DataManager.difficulty)
        {
            case DataManager.Difficulty.Easy:
                seagullSpawnInterval = 6f;
                seagullSpawnTimer = 4f;
                break;
            case DataManager.Difficulty.Normal:
                seagullSpawnInterval = 5f;
                seagullSpawnTimer = 3f;
                break;
            case DataManager.Difficulty.Hard:
                seagullSpawnInterval = 4f;
                seagullSpawnTimer = 2f;
                break;
        }
    }

    // Update is called once per frame
    void Update()
    {
        seagullSpawnTimer += Time.deltaTime; // Increment the timer by the time elapsed since the last frame
        if (seagullSpawnTimer >= seagullSpawnInterval)
        {
            SoundManager.sm.PlaySoundOneShot(SoundManager.SoundTrack.Seagull); // Play the seagull sound effect
            SpawnSeagull();
            seagullSpawnTimer = 0f; // Reset the timer
        }
    }

    private void SpawnSeagull()
    {
        // Randomly choose whether to spawn the seagull on the left or right side
        bool spawnOnRight = Random.value > 0.5f;
        // Generate a random Y position within the specified range
        float randomY = Random.Range(bottomSeagullSpawnLimitY, topSeagullSpawnLimitY);
        Vector3 spawnPosition;
        Quaternion flightDirection;
        // Determine the spawn position based on the chosen side
        if (spawnOnRight)
        {
            spawnPosition = seagullRightSpawn.transform.position;
            flightDirection = Quaternion.Euler(0, 180, 0); // Face left
        }
        else
        {
            spawnPosition = seagullLeftSpawn.transform.position;
            flightDirection = Quaternion.identity; // Face right
        }
        spawnPosition.y = randomY; // Set the Y position to the random value
        int randomIndex = Random.Range(0, seagullPrefabs.Length); // Randomly select a seagull prefab
        // Instantiate the seagull prefab at the calculated position with the appropriate rotation
        SeagullBehaviour seagull = Instantiate(seagullPrefabs[randomIndex], spawnPosition, flightDirection).GetComponent<SeagullBehaviour>();
        seagull.ConfigureReferences(trashPrefabs, droneLeftDropPoints, droneRightDropPoints, droneLeftExitPoint, droneRightExitPoint);
    }
}
