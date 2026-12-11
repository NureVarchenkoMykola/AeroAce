using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    public GameObject mainPanel;
    public GameObject highScoresPanel;

    [Header("High Scores UI")]
    public Transform scoresContainer;
    public HighScoreEntryUI highScoreEntryPrefab;

    private void Start()
    {
        Time.timeScale = 1f;
        ShowMainMenu();
    }

    public void StartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainScene");
    }

    public void ShowHighScores()
    {
        mainPanel.SetActive(false);
        highScoresPanel.SetActive(true);

        RefreshHighScores();
    }

    private void RefreshHighScores()
    {
        foreach (Transform child in scoresContainer)
        {
            child.gameObject.SetActive(false);
            Destroy(child.gameObject);
        }

        LeaderboardData data = Leaderboard.Load();

        for (int i = 0; i < data.records.Count; i++)
        {
            RunStatistics record = data.records[i];

            HighScoreEntryUI entry = Instantiate(
                highScoreEntryPrefab,
                scoresContainer
            );

            entry.SetData(
                i + 1,
                record.score,
                record.aircraftDestroyed,
                record.zeppelinsDestroyed,
                record.shotsFired,
                record.Accuracy
            );
        }
    }

    public void ShowMainMenu()
    {
        highScoresPanel.SetActive(false);
        mainPanel.SetActive(true);
    }

    public void ExitGame()
    {
        Application.Quit();
    }
}