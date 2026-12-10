using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    public float speed = 5.5f;
    public Vector2 direction = Vector2.down;

    void Update()
    {
        transform.Translate(direction.normalized * speed * Time.deltaTime, Space.World);
        if (transform.position.y < -6f || Mathf.Abs(transform.position.x) > 3.5f)
        {
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<PlayerController>() != null)
        {
            if (RetroAudioManager.instance != null) RetroAudioManager.instance.PlayExplosion(true);
            Destroy(other.gameObject);
            if (GameManager.instance != null) GameManager.instance.GameOver();
            Destroy(gameObject);
        }
    }
}