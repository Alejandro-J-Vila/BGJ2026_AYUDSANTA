using TMPro;
using UnityEngine;

public class DifficultyDescription : MonoBehaviour
{
    public TMP_Text difficultyDescriptionText;

    void Start()
    {
        difficultyDescriptionText.gameObject.SetActive(false);
    }

    public void ShowEasyDescription()
    {
        difficultyDescriptionText.text = TextManager.tm.GetUIText(TextManager.UIText.easy_difficulty_description);
        difficultyDescriptionText.gameObject.SetActive(true);
    }

    public void ShowNormalDescription()
    {
        difficultyDescriptionText.text = TextManager.tm.GetUIText(TextManager.UIText.normal_difficulty_description);
        difficultyDescriptionText.gameObject.SetActive(true);
    }

    public void ShowHardDescription()
    {
        difficultyDescriptionText.text = TextManager.tm.GetUIText(TextManager.UIText.hard_difficulty_description);
        difficultyDescriptionText.gameObject.SetActive(true);
    }

    public void ShowEndlessModeDescription()
    {
        difficultyDescriptionText.text = TextManager.tm.GetUIText(TextManager.UIText.endless_mode_description);
        difficultyDescriptionText.gameObject.SetActive(true);
    }

    public void HideDescription()
    {
        difficultyDescriptionText.gameObject.SetActive(false);
    }
}
