using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public GameObject seagullRightSpawn; // Reference to the right seagull spawn point
    public GameObject seagullLeftSpawn; // Reference to the left seagull spawn point
    public GameObject[] seagullPrefabs; // Array of seagull prefabs to spawn
    public GameObject[] trashPrefabs; // Array of trash prefabs that seagulls can drop
    public Transform[] droneLeftDropPoints; // Array of left drop points for the seagull drone
    public Transform[] droneRightDropPoints; // Array of right drop points for the seagull drone
    public Transform droneLeftExitPoint; // Reference to the left exit point for the seagull drone
    public Transform droneRightExitPoint; // Reference to the right exit point for the seagull drone
    private float topSeagullSpawnLimitY = 4; // Upper limit for the Y position where seagulls can spawn
    private float bottomSeagullSpawnLimitY = 0; // Lower limit for the Y position where seagulls can spawn
    private float seagullSpawnTimer = 0; // Timer to track when to spawn the next seagull
    private float seagullSpawnInterval; // Interval between seagull spawns
    private GameManager gm; // Reference to the GameManager script

    void Start()
    {
        // Get the GameManager component from the GameManager object in the scene
        gm = GameObject.Find("GameManager").GetComponent<GameManager>();
        // Update the spawn interval based on the current difficulty level
        UpdateDifficulty();
    }

    void Update()
    {
        // Check if the game is paused; if so, do not proceed with spawning
        if (gm.IsGamePaused())
        {
            return;
        }
        // Increment the seagull spawn timer
        seagullSpawnTimer += Time.deltaTime;
        // Check if the spawn timer has reached or exceeded the spawn interval
        if (seagullSpawnTimer >= seagullSpawnInterval)
        {
            // Play the seagull sound effect and spawn a new seagull
            SoundManager.sm.PlaySoundOneShot(SoundManager.SoundTrack.Seagull);
            SpawnSeagull();
            // Reset the spawn timer after spawning a seagull
            seagullSpawnTimer = 0f;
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
            // Set the flight direction to face left
            flightDirection = Quaternion.Euler(0, 180, 0);
        }
        else
        {
            spawnPosition = seagullLeftSpawn.transform.position;
            // Set the flight direction to face right
            flightDirection = Quaternion.identity;
        }
        // Update the Y position of the spawn position to the randomly generated value
        spawnPosition.y = randomY;
        // Randomly select a seagull prefab from the array of available prefabs
        int randomIndex = Random.Range(0, seagullPrefabs.Length);
        // Instantiate the seagull prefab at the calculated position with the appropriate rotation
        SeagullBehaviour seagull = Instantiate(seagullPrefabs[randomIndex], spawnPosition, flightDirection).GetComponent<SeagullBehaviour>();
        seagull.ConfigureReferences(trashPrefabs, droneLeftDropPoints, droneRightDropPoints, droneLeftExitPoint, droneRightExitPoint);
    }

    public void UpdateDifficulty()
    {
        // Adjust the seagull spawn interval based on the current difficulty level
        switch (DataManager.difficulty)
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
}
