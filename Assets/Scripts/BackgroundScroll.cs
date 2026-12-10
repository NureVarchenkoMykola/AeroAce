using UnityEngine;

public class BackgroundScroll : MonoBehaviour
{
    public static BackgroundScroll instance;

    public float scrollSpeed = 2f;
    public Sprite[] backgrounds;
    public bool randomStart = true;
    public GameObject cloudPrefab;
    public float cloudSpawnInterval = 2.0f;

    private float spriteHeight;
    private bool isClone = false;
    private SpriteRenderer sr;
    private BackgroundScroll partner;
    private int currentIndex = 0;
    private int pendingIndex = -1;
    private float fadeAlpha = 0f;
    private bool fadingOut = false;
    private bool fadingIn = false;
    private Texture2D fadeTex;
    private float cloudTimer = 0f;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();

        if (!isClone)
        {
            instance = this;
            CreateFadeTexture();

            if (backgrounds != null && backgrounds.Length > 0)
            {
                currentIndex = randomStart ? Random.Range(0, backgrounds.Length) : 0;
                pendingIndex = currentIndex;
                ApplySprite(currentIndex);
            }
        }

        spriteHeight = sr.bounds.size.y;

        if (!isClone)
        {
            GameObject clone = Instantiate(
                gameObject,
                transform.position + new Vector3(0f, spriteHeight, 0f),
                Quaternion.identity,
                transform.parent
            );
            BackgroundScroll cloneScript = clone.GetComponent<BackgroundScroll>();
            cloneScript.isClone = true;
            cloneScript.partner = this;
            cloneScript.pendingIndex = currentIndex;
            cloneScript.ApplySprite(currentIndex);
            clone.GetComponent<SpriteRenderer>().flipY = true;

            partner = cloneScript;
        }
    }

    void CreateFadeTexture()
    {
        fadeTex = new Texture2D(1, 1);
        fadeTex.SetPixel(0, 0, Color.white);
        fadeTex.Apply();
    }

    void Update()
    {
        transform.Translate(Vector3.down * scrollSpeed * Time.deltaTime);

        if (transform.position.y <= -spriteHeight)
        {
            transform.position += new Vector3(0f, spriteHeight * 2f, 0f);
            if (pendingIndex >= 0 && !fadingOut)
            {
                currentIndex = pendingIndex;
                ApplySprite(currentIndex);
            }
        }

        if (!isClone)
        {
            UpdateRandomClouds();
            UpdateFade();
        }
    }

    void UpdateRandomClouds()
    {
        if (cloudPrefab == null) return;
        cloudTimer += Time.deltaTime;
        if (cloudTimer >= cloudSpawnInterval)
        {
            cloudTimer = 0f;
            float x = Random.Range(-2.0f, 2.0f);
            Instantiate(cloudPrefab, new Vector3(x, 6.2f, -0.3f), Quaternion.identity);
        }
    }

    void UpdateFade()
    {
        if (fadingOut)
        {
            fadeAlpha += Time.deltaTime * 2.8f;
            if (fadeAlpha >= 1f)
            {
                fadeAlpha = 1f;
                fadingOut = false;
                fadingIn = true;

                if (pendingIndex >= 0)
                {
                    currentIndex = pendingIndex;
                    ApplySprite(currentIndex);
                    if (partner != null)
                    {
                        partner.currentIndex = pendingIndex;
                        partner.ApplySprite(pendingIndex);
                    }
                }
            }
        }
        else if (fadingIn)
        {
            fadeAlpha -= Time.deltaTime * 2.6f;
            if (fadeAlpha <= 0f)
            {
                fadeAlpha = 0f;
                fadingIn = false;
            }
        }
    }

    void OnGUI()
    {
        if (isClone || fadeTex == null || fadeAlpha <= 0.001f) return;

        Color prev = GUI.color;
        GUI.color = new Color(0.92f, 0.94f, 0.98f, fadeAlpha * 0.45f);
        GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), fadeTex);
        GUI.color = prev;
    }

    void ApplySprite(int index)
    {
        if (sr == null || backgrounds == null || backgrounds.Length == 0) return;
        int safeIndex = Mathf.Clamp(index, 0, backgrounds.Length - 1);
        if (backgrounds[safeIndex] != null)
        {
            sr.sprite = backgrounds[safeIndex];
        }
    }

    public void NextBackground()
    {
        if (isClone || backgrounds == null || backgrounds.Length == 0) return;

        int nextIndex = (currentIndex + 1) % backgrounds.Length;
        pendingIndex = nextIndex;
        if (partner != null)
        {
            partner.pendingIndex = nextIndex;
        }
        fadingOut = true;
        fadingIn = false;
    }
}