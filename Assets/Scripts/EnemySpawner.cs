using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public static EnemySpawner instance;

    public GameObject[] enemyPrefabs;
    public GameObject bossPrefab;
    public float spawnInterval = 1.5f;
    public int bossScoreInterval = 1000;

    private float timer = 0f;
    private int nextBossScore;
    private bool bossActive = false;

    void Awake()
    {
        instance = this;
        nextBossScore = bossScoreInterval;
    }

    void Update()
    {
        if (bossActive) return;

        if (GameManager.instance != null && bossPrefab != null && GameManager.instance.GetScore() >= nextBossScore)
        {
            bossActive = true;
            Instantiate(bossPrefab, new Vector3(0f, 6.5f, 0f), Quaternion.identity);
            return;
        }

        timer += Time.deltaTime;
        if (timer >= spawnInterval && enemyPrefabs != null && enemyPrefabs.Length > 0)
        {
            timer = 0f;
            int idx = Random.Range(0, enemyPrefabs.Length);
            float randomX = Random.Range(-2.0f, 2.0f);
            Instantiate(enemyPrefabs[idx], new Vector3(randomX, 6f, 0f), Quaternion.identity);
        }
    }

    public void OnBossDefeated()
    {
        bossActive = false;
        int currentScore = GameManager.instance != null ? GameManager.instance.GetScore() : nextBossScore;
        nextBossScore = currentScore + bossScoreInterval;
        spawnInterval = Mathf.Max(0.75f, spawnInterval - 0.15f);

        if (BackgroundScroll.instance != null)
        {
            BackgroundScroll.instance.NextBackground();
        }
    }
}