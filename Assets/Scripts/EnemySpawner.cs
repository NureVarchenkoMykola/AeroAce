using UnityEngine;
using UnityEngine.UI;

public class EnemySpawner : MonoBehaviour
{
    public static EnemySpawner instance;

    public GameObject[] enemyPrefabs;
    public GameObject bossPrefab;
    public float spawnInterval = 1.5f;
    public int bossScoreInterval = 1000;

    [Header("Wave UI")]
    public Text waveText;

    [Header("Difficulty Settings")]
    public float speedIncreasePerWave = 0.02f;
    public float healthIncreasePerWave = 0.05f;
    public float bossHealthIncreasePerWave = 0.10f;
    public float spawnIntervalDecreasePerWave = 0.08f;
    public float fireIntervalDecreasePerWave = 0.03f;

    [Header("Difficulty Limits")]
    public float maxSpeedMultiplier = 1.2f;
    public float maxHealthMultiplier = 1.5f;
    public float maxBossHealthMultiplier = 2f;
    public float minSpawnInterval = 0.9f;
    public float minFireIntervalMultiplier = 0.7f;

    public int CurrentWave { get; private set; } = 1;

    private float timer = 0f;
    private float initialSpawnInterval;
    private int nextBossScore;
    private bool bossActive = false;

    public float SpeedMultiplier =>
        Mathf.Min(
            maxSpeedMultiplier,
            1f + (CurrentWave - 1) * speedIncreasePerWave
        );

    public float HealthMultiplier =>
        Mathf.Min(
            maxHealthMultiplier,
            1f + (CurrentWave - 1) * healthIncreasePerWave
        );

    public float BossHealthMultiplier =>
        Mathf.Min(
            maxBossHealthMultiplier,
            1f + (CurrentWave - 1) * bossHealthIncreasePerWave
        );

    public float FireIntervalMultiplier =>
        Mathf.Max(
            minFireIntervalMultiplier,
            1f - (CurrentWave - 1) * fireIntervalDecreasePerWave
        );

    void Awake()
    {
        instance = this;
        nextBossScore = bossScoreInterval;
        initialSpawnInterval = spawnInterval;
        CurrentWave = 1;

        UpdateWaveUI();
    }

    void Update()
    {
        if (bossActive) return;

        if (GameManager.instance != null &&
            bossPrefab != null &&
            GameManager.instance.GetScore() >= nextBossScore)
        {
            bossActive = true;

            Instantiate(
                bossPrefab,
                new Vector3(0f, 6.5f, 0f),
                Quaternion.identity
            );

            return;
        }

        timer += Time.deltaTime;

        if (timer >= spawnInterval &&
            enemyPrefabs != null &&
            enemyPrefabs.Length > 0)
        {
            timer = 0f;

            int idx = Random.Range(0, enemyPrefabs.Length);
            float randomX = Random.Range(-2.0f, 2.0f);

            Instantiate(
                enemyPrefabs[idx],
                new Vector3(randomX, 6f, 0f),
                Quaternion.identity
            );
        }
    }

    void UpdateWaveUI()
    {
        if (waveText != null)
        {
            waveText.text = "WAVE " + CurrentWave;
        }
    }

    public void OnBossDefeated()
    {
        bossActive = false;
        CurrentWave++;

        UpdateWaveUI();

        int currentScore = GameManager.instance != null
            ? GameManager.instance.GetScore()
            : nextBossScore;

        nextBossScore = currentScore + bossScoreInterval;

        spawnInterval = Mathf.Max(
            minSpawnInterval,
            initialSpawnInterval -
            (CurrentWave - 1) * spawnIntervalDecreasePerWave
        );

        if (BackgroundScroll.instance != null)
        {
            BackgroundScroll.instance.NextBackground();
        }
    }
}