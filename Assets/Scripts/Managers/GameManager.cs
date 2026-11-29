using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public GameObject[] trashPiles;
    public TMP_Text timeLeftText;
    private int trashPileIndex = 0;
    private int trashLevel = 0;
    private int maxTrashLevel = 100;
    private float time;
    private float timeLimit = 60;
    private bool gamePaused = false;

    void Start()
    {
        timeLeftText.SetText(timeLimit + "");
        time = timeLimit;
    }

    void Update()
    {
        time -= Time.deltaTime;
        int timeInt = Mathf.CeilToInt(time);
        timeLeftText.SetText(timeInt + "");
        if(timeInt == 0 && trashLevel < maxTrashLevel)
        {
            SceneManager.LoadScene("VictoryScene");
        }
    }

    public void UpdateTrashLevel()
    {
        if (trashLevel > 0 && trashLevel % 20 == 0)
        {
            trashPiles[trashPileIndex].SetActive(true);
            trashPileIndex++;
        }
    }

    public void IncreaseTrashLevel()
    {
        if(trashLevel < maxTrashLevel)
        {
            trashLevel += 5;
            UpdateTrashLevel();
        }
        if(trashLevel == maxTrashLevel)
        {
            SceneManager.LoadScene("DefeatScene");
        }
    }
}
