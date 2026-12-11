using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [Header("Game UI")]
    public Text scoreText;
    public GameObject gameOverPanel;

    [Header("Mission Report UI")]
    public Text finalScoreText;
    public Text aircraftText;
    public Text zeppelinsText;
    public Text shotsText;
    public Text hitsText;
    public Text accuracyText;

    [Header("Scene Settings")]
    public string mainMenuScene = "MainMenu";

    private RunStatistics statistics = new RunStatistics();
    private bool isGameOver = false;

    void Awake()
    {
        instance = this;
        Time.timeScale = 1f;
    }

    void Start()
    {
        UpdateScoreUI();

        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);
    }

    public void AddScore(int points)
    {
        if (isGameOver) return;

        statistics.score += points;
        UpdateScoreUI();
    }

    void UpdateScoreUI()
    {
        if (scoreText != null)
        {
            scoreText.text = "SCORE: " + statistics.score;
        }
    }

    public void RegisterShot()
    {
        if (isGameOver) return;

        statistics.shotsFired++;
    }

    public void RegisterHit()
    {
        if (isGameOver) return;

        statistics.successfulHits++;
    }

    public void RegisterEnemyDestroyed(bool isBoss)
    {
        if (isGameOver) return;

        if (isBoss)
            statistics.zeppelinsDestroyed++;
        else
            statistics.aircraftDestroyed++;
    }

    public int GetScore()
    {
        return statistics.score;
    }

    public void GameOver()
    {
        if (isGameOver) return;

        isGameOver = true;

        Leaderboard.SaveResult(statistics);

        if (RetroAudioManager.instance != null)
        {
            RetroAudioManager.instance.PlayGameOver();
        }

        UpdateMissionReport();

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }

        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().name
        );
    }

    public void ReturnToMenu()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(mainMenuScene);
    }

    private void UpdateMissionReport()
    {
        if (finalScoreText != null)
            finalScoreText.text = statistics.score.ToString();

        if (aircraftText != null)
            aircraftText.text = statistics.aircraftDestroyed.ToString();

        if (zeppelinsText != null)
            zeppelinsText.text = statistics.zeppelinsDestroyed.ToString();

        if (shotsText != null)
            shotsText.text = statistics.shotsFired.ToString();

        if (hitsText != null)
            hitsText.text = statistics.successfulHits.ToString();

        if (accuracyText != null)
            accuracyText.text = statistics.Accuracy.ToString("F1") + "%";
    }
}