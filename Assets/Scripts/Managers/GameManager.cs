using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public TMP_Text trashLevelText;
    private int trashLevel = 0;
    private int maxTrashLevel = 10;
    private bool gamePaused = false;

    void Start()
    {
        trashLevelText.SetText(trashLevel + " %");
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void UpdateTrashLevel()
    {
        trashLevelText.SetText(trashLevel * 10 + " %");
    }

    public void IncreaseTrashLevel()
    {
        if(trashLevel < maxTrashLevel)
        {
            trashLevel++;
            UpdateTrashLevel();
        }
        if(trashLevel == maxTrashLevel)
        {
            SceneManager.LoadScene("DefeatScene");
        }
    }
}
