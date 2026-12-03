using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public GameObject[] trashPiles; // Array of trash pile game objects to activate as trash level increases
    public TMP_Text timeLeftText; // Text component to display the time left in normal mode
    public TMP_Text scoreText; // Text component to display the player's score
    public TMP_Text timeSurvivedText; // Text component to display the time survived in endless mode
    public InputActionReference pauseAction; // Reference to the pause input action
    public GameObject pausePanel; // Reference to the pause panel UI element
    private int trashPileIndex = 0; // Index to keep track of which trash pile to activate next
    private int trashLevel = 0; // Current trash level
    private int maxTrashLevel = 100; // Maximum trash level before the game ends
    private int score = 0; // Player's score
    private float time; // Time left in normal mode
    private float timeSurvived; // Time survived in endless mode
    private float timeLimit = 60; // Time limit for normal mode in seconds
    private SpawnManager sm; // Reference to the SpawnManager for controlling difficulty in endless mode
    private bool gamePaused = false; // Flag to track if the game is paused

    void Start()
    {
        // Hide the pause panel at the start of the game
        pausePanel.SetActive(gamePaused);
        // If the game is in normal mode
        if (DataManager.gameMode == DataManager.GameMode.Normal)
        {
            // Set the time left text to the time limit and initialize the time variable
            timeLeftText.SetText(timeLimit + "");
            time = timeLimit;
            // Hide the time survived text since it's not relevant in normal mode
            timeSurvivedText.gameObject.SetActive(false);
        }
        // If the game is in endless mode
        else
        {
            // Get the SpawnManager component to control difficulty
            sm = GameObject.Find("SpawnManager").GetComponent<SpawnManager>();
            // Set the difficulty to easy at the start of the game
            DataManager.difficulty = DataManager.Difficulty.Easy;
            // Initialize the time survived text and variable
            timeSurvivedText.SetText(timeSurvived + "");
            timeSurvived = 0;
            // Hide the time left text since it's not relevant in endless mode
            timeLeftText.gameObject.SetActive(false);
        }
        // Initialize the score text
        scoreText.SetText(score + "");
    }

    void Update()
    {
        // If the game is paused, do not update the game state
        if (gamePaused)
        {
            return;
        }
        // If the game is in normal mode
        if (DataManager.gameMode == DataManager.GameMode.Normal)
        {
            // Decrease the time left and update the time left text
            time -= Time.deltaTime;
            int timeInt = Mathf.CeilToInt(time);
            timeLeftText.SetText(timeInt + "");
            // If time runs out and the trash level is below the maximum, transition to the victory scene
            if (timeInt == 0 && trashLevel < maxTrashLevel)
            {
                DataManager.score = score;
                DataManager.trashLevel = trashLevel;
                SceneManager.LoadScene("VictoryScene");
            }
        }
        // If the game is in endless mode
        else
        {
            // Increase the time survived and update the time survived text
            timeSurvived += Time.deltaTime;
            int timeSurvivedInt = Mathf.CeilToInt(timeSurvived);
            timeSurvivedText.SetText(timeSurvivedInt + "");
            // Increase difficulty based on time survived
            if (timeSurvivedInt == 60)
            {
                DataManager.difficulty = DataManager.Difficulty.Normal;
                sm.UpdateDifficulty();
            }
            if (timeSurvivedInt == 120)
            {
                DataManager.difficulty = DataManager.Difficulty.Hard;
                sm.UpdateDifficulty();
            }
        }
    }

    private void OnEnable()
    {
        // Enable the pause action and subscribe to its performed event
        pauseAction.action.Enable();
        pauseAction.action.performed += OnPausePerformed;
    }

    private void OnDisable()
    {
        // Unsubscribe from the pause action's performed event and disable it
        pauseAction.action.performed -= OnPausePerformed;
        pauseAction.action.Disable();
    }

    private void OnPausePerformed(InputAction.CallbackContext context)
    {
        // Toggle the game's pause state when the pause action is performed
        PauseTheGame();
    }

    public void PauseTheGame()
    {
        // Toggle the game's pause state and update the time scale and pause panel visibility accordingly
        if (gamePaused)
        {
            Time.timeScale = 1f;
            gamePaused = false;
        }
        else
        {
            Time.timeScale = 0f;
            gamePaused = true;
        }
        pausePanel.SetActive(gamePaused);
    }

    public void UpdateTrashLevel()
    {
        // Update the trash level and activate trash piles at specific intervals to show the progression of trash accumulation
        if (trashLevel > 0 && trashLevel % 20 == 0)
        {
            trashPiles[trashPileIndex].SetActive(true);
            trashPileIndex++;
        }
    }

    public void IncreaseTrashLevel()
    {
        // Increase the trash level by 5 and update the trash level display
        if (trashLevel < maxTrashLevel)
        {
            trashLevel += 5;
            UpdateTrashLevel();
        }
        // If the trash level reaches the maximum, transition to the defeat scene and save relevant game data
        if (trashLevel == maxTrashLevel)
        {
            DataManager.score = score;
            DataManager.trashLevel = trashLevel;
            if (DataManager.gameMode == DataManager.GameMode.Endless)
            {
                DataManager.timeSurvived = Mathf.CeilToInt(timeSurvived);
            }
            SceneManager.LoadScene("DefeatScene");
        }
    }

    public void IncreaseScore()
    {
        // Increase the player's score by 1 and update the score display
        score++;
        scoreText.SetText(score + "");
    }

    public bool IsGamePaused()
    {
        // Return the current pause state of the game
        return gamePaused;
    }
}
