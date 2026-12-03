using TMPro;
using UnityEngine;

public class EndgameText : MonoBehaviour
{
    public TMP_Text scoreTitleText; // Text component to display the score title
    public TMP_Text scoreText; // Text component to display the score
    public TMP_Text timeTitleText; // Text component to display the time title
    public TMP_Text timeSurvivedText; // Text component to display the time survived
    public TMP_Text gameMode_DifficultyTitleText; // Text component to display the game mode and difficulty title
    public TMP_Text gameMode_DifficultyText; // Text component to display the game mode and difficulty
    public TMP_Text trashLevelTitleText; // Text component to display the trash level title
    public TMP_Text trashLevelText; // Text component to display the trash level
    public TMP_Text congratsText; // Text component to display the congratulations message

    void Start()
    {
        // Set the score title
        scoreTitleText.SetText(TextManager.tm.GetUIText(TextManager.UIText.score_title));
        // Set the score value
        scoreText.SetText(DataManager.score + "");
        // Set the time title
        timeTitleText.SetText(TextManager.tm.GetUIText(TextManager.UIText.time_title));
        // If the game mode is endless
        if (DataManager.gameMode == DataManager.GameMode.Endless)
        {
            // Set the time survived value for endless mode
            timeSurvivedText.SetText(DataManager.timeSurvived + "");
            // Set the game mode and difficulty text for endless mode
            gameMode_DifficultyTitleText.SetText(TextManager.tm.GetUIText(TextManager.UIText.game_mode_title));
            gameMode_DifficultyText.SetText(TextManager.tm.GetUIText(TextManager.UIText.endless_mode));
        }
        // If the game mode is normal
        else
        {
            // Set the time survived value for normal mode
            timeSurvivedText.SetText("60");
            // Set the game mode and difficulty text for normal mode
            gameMode_DifficultyTitleText.SetText(TextManager.tm.GetUIText(TextManager.UIText.game_difficulty_title));
            switch (DataManager.difficulty)
            {
                case DataManager.Difficulty.Easy:
                    gameMode_DifficultyText.SetText(TextManager.tm.GetUIText(TextManager.UIText.easy_difficulty));
                    break;
                case DataManager.Difficulty.Normal:
                    gameMode_DifficultyText.SetText(TextManager.tm.GetUIText(TextManager.UIText.normal_difficulty));
                    break;
                case DataManager.Difficulty.Hard:
                    gameMode_DifficultyText.SetText(TextManager.tm.GetUIText(TextManager.UIText.hard_difficulty));
                    break;
            }
        }
        // Set the trash level title and value
        trashLevelTitleText.SetText(TextManager.tm.GetUIText(TextManager.UIText.trash_level_title));
        trashLevelText.SetText(DataManager.trashLevel + " %");
        if (DataManager.trashLevel == 0)
        {
            // If the trash level is 0, set the congratulations message for a perfect score
            congratsText.SetText(TextManager.tm.GetUIText(TextManager.UIText.congrats_message_score));
        }
        else if (DataManager.timeSurvived >= 120)
        {
            // If the time survived is greater than or equal to 120, set the congratulations message for surviving a long time
            congratsText.SetText(TextManager.tm.GetUIText(TextManager.UIText.congrats_message_difficulty));
        }
        else
        {
            // If neither condition is met, hide the congratulations message
            congratsText.gameObject.SetActive(false);
        }
    }
}
