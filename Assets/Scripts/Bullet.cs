using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 12f;
    private bool hasHit = false;

    void Update()
    {
        transform.Translate(
            Vector3.up * speed * Time.deltaTime
        );

        if (transform.position.y > 6f)
        {
            Destroy(gameObject);
        }
    }

    public bool TryRegisterHit()
    {
        if (hasHit) return false;

        hasHit = true;

        if (GameManager.instance != null)
        {
            GameManager.instance.RegisterHit();
        }

        Destroy(gameObject);

        return true;
    }
}
