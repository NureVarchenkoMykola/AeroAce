using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 6f;

    [Header("Shooting")]
    public GameObject bulletPrefab;
    public float fireRate = 0.25f;

    [Header("Health")]
    public int maxHealth = 5;
    public Text healthText;
    public GameObject explosionPrefab;

    private int currentHealth;
    private bool isDead = false;
    private float nextFireTime = 0f;

    [Header("Damage Effects")]
    public float hitFlashDuration = 0.2f;
    public Color hitColor = new Color(1f, 0.2f, 0.2f);
    public Color healColor = new Color(0.3f, 1f, 0.3f);

    private SpriteRenderer spriteRenderer;
    private Color originalColor;
    private Coroutine hitFlashCoroutine;

    void Start()
    {
        currentHealth = maxHealth;

        spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        if (spriteRenderer != null)
        {
            originalColor = spriteRenderer.color;
        }

        UpdateHealthUI();
    }

    void Update()
    {
        if (isDead) return;

        Move();
        Shoot();
    }

    void Move()
    {
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveY = Input.GetAxisRaw("Vertical");

        Vector3 movement = new Vector3(moveX, moveY, 0f)
            .normalized * moveSpeed * Time.deltaTime;

        transform.Translate(movement);

        float clampedX = Mathf.Clamp(
            transform.position.x, -2.3f, 2.3f);

        float clampedY = Mathf.Clamp(
            transform.position.y, -4.3f, 4.3f);

        transform.position = new Vector3(
            clampedX, clampedY, 0f);
    }

    
    void Shoot()
    {
        if ((Input.GetKey(KeyCode.Space) ||
            Input.GetMouseButton(0)) &&
            Time.time >= nextFireTime)
        {
            if (bulletPrefab == null) return;

            nextFireTime = Time.time + fireRate;

            Vector3 spawnPos = transform.position +
                new Vector3(0f, 0.8f, 0f);

            Instantiate(
                bulletPrefab,
                spawnPos,
                Quaternion.identity
            );

            if (GameManager.instance != null)
            {
                GameManager.instance.RegisterShot();
            }

            if (RetroAudioManager.instance != null)
            {
                RetroAudioManager.instance.PlayShoot();
            }
        }
    }

    public void Heal(int amount)
    {
        if (isDead || amount <= 0) return;

        if (currentHealth >= maxHealth) return;

        currentHealth = Mathf.Min(
            currentHealth + amount, maxHealth
        );

        UpdateHealthUI();

        if (hitFlashCoroutine != null)
        {
            StopCoroutine(hitFlashCoroutine);
        }

        hitFlashCoroutine = StartCoroutine(
            FlashColor(healColor)
        );
    }

    IEnumerator FlashColor(Color flashColor)
    {
        if (spriteRenderer == null)
            yield break;

        spriteRenderer.color = flashColor;

        yield return new WaitForSeconds(hitFlashDuration);

        spriteRenderer.color = originalColor;

        hitFlashCoroutine = null;
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return;

        currentHealth = Mathf.Max(0, currentHealth - damage);

        UpdateHealthUI();

        if (currentHealth <= 0)
        {
            Die();
        }
        else
        {
            if (RetroAudioManager.instance != null)
            {
                RetroAudioManager.instance.PlayHit();
            }

            if (hitFlashCoroutine != null)
            {
                StopCoroutine(hitFlashCoroutine);
            }

            hitFlashCoroutine = StartCoroutine(FlashColor(hitColor));
        }
    }

    void UpdateHealthUI()
    {
        if (healthText == null) return;

        healthText.text = "HP: " + currentHealth + "/" + maxHealth;

        float healthPercent = (float)currentHealth / maxHealth;

        if (healthPercent > 0.6f)
            healthText.color = new Color32(243, 232, 205, 255);
        else if (healthPercent > 0.2f)
            healthText.color = Color.yellow;
        else
            healthText.color = Color.red;
    }

    public void Die()
    {
        if (isDead) return;

        isDead = true;
        currentHealth = 0;

        UpdateHealthUI();

        if (explosionPrefab != null)
        {
            Instantiate(explosionPrefab,
                transform.position, Quaternion.identity);
        }

        if (RetroAudioManager.instance != null)
            RetroAudioManager.instance.PlayExplosion(true);

        Destroy(gameObject);

        if (GameManager.instance != null)
            GameManager.instance.GameOver();
    }
}
