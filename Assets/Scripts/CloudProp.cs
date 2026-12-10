using UnityEngine;

public class CloudProp : MonoBehaviour
{
    public Sprite[] cloudSprites;
    public float fallSpeed = 2.6f;
    public float minScale = 0.11f;
    public float maxScale = 0.19f;

    private SpriteRenderer sr;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        if (sr != null && cloudSprites != null && cloudSprites.Length > 0)
        {
            sr.sprite = cloudSprites[Random.Range(0, cloudSprites.Length)];
            float baseAlpha = sr.color.a > 0.05f ? sr.color.a : 0.78f;
            float alpha = Mathf.Clamp01(baseAlpha * Random.Range(0.75f, 1.0f));
            Color c = sr.color;
            c.a = alpha;
            sr.color = c;
            sr.sortingOrder = 0;
        }

        transform.rotation = Quaternion.Euler(0f, 0f, Random.Range(-22f, 22f));
        float s = Random.Range(minScale, maxScale);
        transform.localScale = new Vector3(s, s, 1f);
    }

    void Update()
    {
        transform.Translate(Vector3.down * fallSpeed * Time.deltaTime, Space.World);
        if (transform.position.y < -7f)
        {
            Destroy(gameObject);
        }
    }
}