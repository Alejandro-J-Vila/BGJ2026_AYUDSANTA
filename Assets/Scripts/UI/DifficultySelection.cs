using UnityEngine;
using UnityEngine.SceneManagement;

public class DifficultySelection : MonoBehaviour
{
    private int levelSceneIndex = 2; // Level scene index
    public void EasyDifficulty()
    {
        // Set the game mode to normal
        DataManager.gameMode = DataManager.GameMode.Normal;
        // Set the game difficulty to easy
        DataManager.difficulty = DataManager.Difficulty.Easy;
        // Load the level
        LoadLevel();
    }

    public void NormalDifficulty()
    {
        // Set the game mode to normal
        DataManager.gameMode = DataManager.GameMode.Normal;
        // Set the game difficulty to normal
        DataManager.difficulty = DataManager.Difficulty.Normal;
        // Load the level
        LoadLevel();
    }

    public void HardDifficulty()
    {
        // Set the game mode to normal
        DataManager.gameMode = DataManager.GameMode.Normal;
        // Set the game difficulty to hard
        DataManager.difficulty = DataManager.Difficulty.Hard;
        // Load the level
        LoadLevel();
    }

    public void EndlessMode()
    {
        // Set the game mode to endless
        DataManager.gameMode = DataManager.GameMode.Endless;
        // Load the level
        LoadLevel();
    }

    private void LoadLevel()
    {
        // Load the level scene
        SceneManager.LoadScene(levelSceneIndex);
    }
}
