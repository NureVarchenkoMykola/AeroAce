using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 6f;
    public GameObject bulletPrefab;
    public float fireRate = 0.25f;
    
    private float nextFireTime = 0f;

    void Update()
    {
        Move();
        Shoot();
    }

    void Move()
    {
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveY = Input.GetAxisRaw("Vertical");

        Vector3 movement = new Vector3(moveX, moveY, 0f).normalized * moveSpeed * Time.deltaTime;
        transform.Translate(movement);

        float clampedX = Mathf.Clamp(transform.position.x, -2.3f, 2.3f);
        float clampedY = Mathf.Clamp(transform.position.y, -4.3f, 4.3f);
        transform.position = new Vector3(clampedX, clampedY, 0f);
    }

    void Shoot()
    {
        if ((Input.GetKey(KeyCode.Space) || Input.GetMouseButton(0)) && Time.time >= nextFireTime)
        {
            nextFireTime = Time.time + fireRate;
            Vector3 spawnPos = transform.position + new Vector3(0f, 0.8f, 0f);
            Instantiate(bulletPrefab, spawnPos, Quaternion.identity);
            if (RetroAudioManager.instance != null) RetroAudioManager.instance.PlayShoot();
        }
    }
}