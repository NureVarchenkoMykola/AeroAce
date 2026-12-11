using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    public float speed = 5.5f;
    public Vector2 direction = Vector2.down;
    public int damage = 1;

    private bool hasHit = false;

    void Update()
    {
        transform.Translate(
            direction.normalized * speed * Time.deltaTime,
            Space.World
        );

        if (transform.position.y < -6f ||
            Mathf.Abs(transform.position.x) > 3.5f)
        {
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (hasHit) return;

        PlayerController player =
            other.GetComponent<PlayerController>();

        if (player != null)
        {
            hasHit = true;

            player.TakeDamage(damage);

            Destroy(gameObject);
        }
    }
}