using UnityEngine;

public class Explosion : MonoBehaviour
{
    public Sprite[] frames;
    public float frameDuration = 0.11f;

    private SpriteRenderer sr;
    private int currentFrame = 0;
    private float timer = 0f;
    private Vector3 baseScale;

    void Start()
    {
        transform.position = new Vector3(transform.position.x, transform.position.y, -2f);
        transform.rotation = Quaternion.identity;

        sr = GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            sr.sortingOrder = 50;
            sr.maskInteraction = SpriteMaskInteraction.None;
        }

        baseScale = new Vector3(transform.localScale.x, transform.localScale.y, 1f);

        if (frames != null && frames.Length > 0 && sr != null)
        {
            sr.sprite = frames[0];
        }
    }

    void Update()
    {
        if (frames == null || frames.Length == 0 || sr == null)
        {
            Destroy(gameObject);
            return;
        }

        timer += Time.deltaTime;
        float progress = Mathf.Clamp01(timer / frameDuration);

        float scaleMultiplier = 1f + (currentFrame * 0.14f) + (progress * 0.1f);
        transform.localScale = baseScale * scaleMultiplier;

        if (currentFrame == frames.Length - 1)
        {
            Color c = sr.color;
            c.a = Mathf.Lerp(1f, 0f, progress);
            sr.color = c;
        }

        if (timer >= frameDuration)
        {
            timer = 0f;
            currentFrame++;

            if (currentFrame >= frames.Length)
            {
                Destroy(gameObject);
            }
            else
            {
                sr.sprite = frames[currentFrame];
            }
        }
    }
}