using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("Stats")]
    public float speed = 3.2f;
    public int maxHealth = 3;
    public int scoreValue = 100;
    public GameObject explosionPrefab;
    public float explosionScale = 1f;

    [Header("Boss Settings")]
    public bool isBoss = false;
    public float bossStopY = 2.6f;
    public float bossFireInterval = 1.1f;
    public GameObject bossBulletPrefab;

    [Header("Health Bar")]
    public float hpBarOffsetY = 0.65f;
    public float hpBarWidth = 0.9f;

    private int currentHealth;
    private Transform hpFill;
    private SpriteRenderer hpFillRenderer;
    private float bossDir = 1f;
    private float bossFireTimer = 0f;

    void Start()
    {
        currentHealth = maxHealth;
        CreateHealthBar();
    }

    void CreateHealthBar()
    {
        Texture2D tex = new Texture2D(1, 1);
        tex.SetPixel(0, 0, Color.white);
        tex.Apply();
        Sprite barSprite = Sprite.Create(tex, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 1f);

        GameObject barRoot = new GameObject("HPBar");
        barRoot.transform.SetParent(transform, false);
        float invScaleX = 1f / Mathf.Max(0.01f, transform.localScale.x);
        float invScaleY = 1f / Mathf.Max(0.01f, transform.localScale.y);
        barRoot.transform.localPosition = new Vector3(0f, hpBarOffsetY * invScaleY, 0f);
        barRoot.transform.localScale = new Vector3(hpBarWidth * invScaleX, 0.1f * invScaleY, 1f);

        SpriteRenderer bg = barRoot.AddComponent<SpriteRenderer>();
        bg.sprite = barSprite;
        bg.color = new Color(0f, 0f, 0f, 0.7f);
        bg.sortingOrder = 10;

        GameObject fillObj = new GameObject("Fill");
        fillObj.transform.SetParent(barRoot.transform, false);
        fillObj.transform.localScale = new Vector3(0.94f, 0.7f, 1f);

        hpFill = fillObj.transform;
        hpFillRenderer = fillObj.AddComponent<SpriteRenderer>();
        hpFillRenderer.sprite = barSprite;
        hpFillRenderer.color = new Color(0.2f, 0.95f, 0.3f, 1f);
        hpFillRenderer.sortingOrder = 11;
    }

    void UpdateHealthBar()
    {
        if (hpFill == null) return;
        float ratio = Mathf.Clamp01((float)currentHealth / maxHealth);
        hpFill.localScale = new Vector3(0.94f * ratio, 0.7f, 1f);
        hpFill.localPosition = new Vector3(-(1f - ratio) * 0.47f, 0f, 0f);
        hpFillRenderer.color = Color.Lerp(new Color(0.95f, 0.2f, 0.15f), new Color(0.2f, 0.95f, 0.3f), ratio);
    }

    void Update()
    {
        if (isBoss)
        {
            if (transform.position.y > bossStopY)
            {
                transform.Translate(Vector3.down * speed * Time.deltaTime);
            }
            else
            {
                transform.Translate(Vector3.right * bossDir * (speed * 0.9f) * Time.deltaTime);
                if (transform.position.x > 0.95f) bossDir = -1f;
                if (transform.position.x < -0.95f) bossDir = 1f;

                bossFireTimer += Time.deltaTime;
                if (bossFireTimer >= bossFireInterval)
                {
                    bossFireTimer = 0f;
                    FireBossTurrets();
                }
            }
        }
        else
        {
            transform.Translate(Vector3.down * speed * Time.deltaTime);
            if (transform.position.y < -6f)
            {
                Destroy(gameObject);
            }
        }
    }

    void FireBossTurrets()
    {
        Vector3[] offsets = { new Vector3(-0.85f, -0.55f, 0f), new Vector3(0f, -0.65f, 0f), new Vector3(0.85f, -0.55f, 0f) };
        Vector2[] dirs = { new Vector2(-0.22f, -1f), Vector2.down, new Vector2(0.22f, -1f) };

        for (int i = 0; i < offsets.Length; i++)
        {
            if (bossBulletPrefab != null)
            {
                float angle = Mathf.Atan2(dirs[i].y, dirs[i].x) * Mathf.Rad2Deg + 90f;
                GameObject shot = Instantiate(bossBulletPrefab, transform.position + offsets[i], Quaternion.Euler(0f, 0f, angle));
                EnemyBullet eb = shot.GetComponent<EnemyBullet>();
                if (eb != null) eb.direction = dirs[i];
            }
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<Bullet>() != null)
        {
            Destroy(other.gameObject);
            currentHealth--;
            UpdateHealthBar();

            if (currentHealth <= 0)
            {
                if (explosionPrefab != null)
                {
                    GameObject exp = Instantiate(explosionPrefab, transform.position, Quaternion.identity);
                    exp.transform.localScale *= explosionScale;
                }
                if (RetroAudioManager.instance != null) RetroAudioManager.instance.PlayExplosion(isBoss);
                if (GameManager.instance != null) GameManager.instance.AddScore(scoreValue);
                if (isBoss && EnemySpawner.instance != null) EnemySpawner.instance.OnBossDefeated();

                Destroy(gameObject);
            }
            else
            {
                if (RetroAudioManager.instance != null) RetroAudioManager.instance.PlayHit();
            }
        }
        else if (other.GetComponent<PlayerController>() != null)
        {
            if (explosionPrefab != null) Instantiate(explosionPrefab, other.transform.position, Quaternion.identity);
            if (RetroAudioManager.instance != null) RetroAudioManager.instance.PlayExplosion(true);
            Destroy(other.gameObject);
            if (GameManager.instance != null) GameManager.instance.GameOver();
        }
    }
}