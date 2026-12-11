using UnityEngine;

public class HealthPickup : MonoBehaviour
{
    [Header("Pickup Settings")]
    public int healAmount = 1;
    public float speed = 1.7f;

    private bool collected = false;

    void Update()
    {
        transform.Translate(
            Vector3.down * speed * Time.deltaTime,
            Space.World
        );

        if (transform.position.y < -6f)
        {
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (collected) return;

        PlayerController player =
            other.GetComponentInParent<PlayerController>();

        if (player != null)
        {
            collected = true;

            player.Heal(healAmount);

            Destroy(gameObject);
        }
    }
}
