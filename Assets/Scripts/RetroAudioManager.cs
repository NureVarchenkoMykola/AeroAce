using UnityEngine;
using UnityEngine.SceneManagement;

public class RetroAudioManager : MonoBehaviour
{
    public static RetroAudioManager instance;

    [Header("Custom Music Clips (Optional)")]
    public AudioClip battleMusicClip;
    public AudioClip menuMusicClip;

    [Header("Volume Settings")]
    [Range(0f, 1f)] public float battleMusicVolume = 0.18f;
    [Range(0f, 1f)] public float menuMusicVolume = 0.14f;
    [Range(0f, 1f)] public float sfxVolume = 0.45f;

    private AudioSource musicSource;
    private AudioSource sfxSource;

    private AudioClip defaultBattleClip;
    private AudioClip defaultMenuClip;
    private AudioClip shootClip;
    private AudioClip hitClip;
    private AudioClip explosionClip;
    private AudioClip defeatClip;

    private float menuMusicDelay = -1f;

    void Awake()
    {
        instance = this;

        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.loop = true;

        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.volume = sfxVolume;

        shootClip = CreateShootClip();
        hitClip = CreateHitClip();
        explosionClip = CreateExplosionClip();
        defeatClip = CreateDefeatClip();
        defaultBattleClip = CreateWarmBattleMusic();
        defaultMenuClip = CreateCalmMenuMusic();

        if (SceneManager.GetActiveScene().name == "MainMenu")
        {
            PlayMenuMusic();
        }
        else
        {
            PlayBattleMusic();
        }
    }

    void Update()
    {
        if (menuMusicDelay > 0f)
        {
            menuMusicDelay -= Time.unscaledDeltaTime;
            if (menuMusicDelay <= 0f)
            {
                menuMusicDelay = -1f;
                musicSource.clip = menuMusicClip != null ? menuMusicClip : defaultMenuClip;
                musicSource.volume = menuMusicVolume;
                musicSource.loop = true;
                musicSource.Play();
            }
        }
    }

    public void PlayBattleMusic()
    {
        menuMusicDelay = -1f;
        if (musicSource == null) return;
        musicSource.Stop();
        musicSource.clip = battleMusicClip != null ? battleMusicClip : defaultBattleClip;
        musicSource.volume = battleMusicVolume;
        musicSource.loop = true;
        musicSource.Play();
    }

    public void PlayMenuMusic()
    {
        menuMusicDelay = -1f;

        if (musicSource == null) return;

        musicSource.Stop();

        musicSource.clip = menuMusicClip != null
            ? menuMusicClip
            : defaultMenuClip;

        musicSource.volume = menuMusicVolume;
        musicSource.loop = true;
        musicSource.Play();
    }

    public void PlayGameOver()
    {
        if (musicSource != null)
        {
            musicSource.Stop();
        }
        if (sfxSource != null && defeatClip != null)
        {
            sfxSource.PlayOneShot(defeatClip, sfxVolume * 0.9f);
        }
        menuMusicDelay = 0.85f;
    }

    public void PlayShoot()
    {
        if (sfxSource != null && shootClip != null)
            sfxSource.PlayOneShot(shootClip, sfxVolume * 0.55f);
    }

    public void PlayHit()
    {
        if (sfxSource != null && hitClip != null)
            sfxSource.PlayOneShot(hitClip, sfxVolume * 0.75f);
    }

    public void PlayExplosion(bool big = false)
    {
        if (sfxSource != null && explosionClip != null)
            sfxSource.PlayOneShot(explosionClip, big ? sfxVolume * 1.35f : sfxVolume);
    }

    float TriangleWave(float phase)
    {
        return 2f * Mathf.Abs(2f * (phase - Mathf.Floor(phase + 0.5f))) - 1f;
    }

    AudioClip CreateShootClip()
    {
        int sampleRate = 22050;
        int samples = (int)(sampleRate * 0.07f);
        float[] data = new float[samples];
        for (int i = 0; i < samples; i++)
        {
            float t = (float)i / samples;
            float freq = Mathf.Lerp(950f, 220f, t);
            float square = Mathf.Sin(2f * Mathf.PI * freq * i / sampleRate) >= 0 ? 1f : -1f;
            float noise = Random.Range(-0.4f, 0.4f);
            data[i] = (square * 0.5f + noise) * (1f - t);
        }
        AudioClip clip = AudioClip.Create("RetroShoot", samples, 1, sampleRate, false);
        clip.SetData(data, 0);
        return clip;
    }

    AudioClip CreateHitClip()
    {
        int sampleRate = 22050;
        int samples = (int)(sampleRate * 0.05f);
        float[] data = new float[samples];
        for (int i = 0; i < samples; i++)
        {
            float t = (float)i / samples;
            float wave = Mathf.Sin(2f * Mathf.PI * 165f * i / sampleRate);
            data[i] = wave * (1f - t);
        }
        AudioClip clip = AudioClip.Create("RetroHit", samples, 1, sampleRate, false);
        clip.SetData(data, 0);
        return clip;
    }

    AudioClip CreateExplosionClip()
    {
        int sampleRate = 22050;
        int samples = (int)(sampleRate * 0.5f);
        float[] data = new float[samples];
        float lastVal = 0f;
        for (int i = 0; i < samples; i++)
        {
            float t = (float)i / samples;
            float white = Random.Range(-1f, 1f);
            lastVal = Mathf.Lerp(lastVal, white, 0.16f);
            data[i] = lastVal * Mathf.Pow(1f - t, 1.4f);
        }
        AudioClip clip = AudioClip.Create("RetroExplosion", samples, 1, sampleRate, false);
        clip.SetData(data, 0);
        return clip;
    }

    AudioClip CreateDefeatClip()
    {
        int sampleRate = 22050;
        float[] notes = { 220.00f, 196.00f, 174.61f, 146.83f };
        float noteDur = 0.2f;
        int samplesPerNote = (int)(sampleRate * noteDur);
        int totalSamples = samplesPerNote * notes.Length;
        float[] data = new float[totalSamples];

        for (int n = 0; n < notes.Length; n++)
        {
            float freq = notes[n];
            for (int i = 0; i < samplesPerNote; i++)
            {
                float t = (float)i / samplesPerNote;
                float env = Mathf.Sin(Mathf.PI * Mathf.Clamp01(t * 1.1f)) * (n == notes.Length - 1 ? (1f - t * 0.6f) : 1f);
                float phase = freq * i / sampleRate;
                float tone = Mathf.Sin(2f * Mathf.PI * phase) * 0.65f + TriangleWave(phase * 0.5f) * 0.35f;
                data[n * samplesPerNote + i] = tone * env * 0.6f;
            }
        }

        AudioClip clip = AudioClip.Create("DefeatJingle", totalSamples, 1, sampleRate, false);
        clip.SetData(data, 0);
        return clip;
    }

    AudioClip CreateWarmBattleMusic()
    {
        int sampleRate = 22050;
        float stepTime = 0.22f;
        float[] arpNotes = {
            146.83f, 174.61f, 220.00f, 174.61f, 146.83f, 174.61f, 220.00f, 261.63f,
            130.81f, 164.81f, 196.00f, 164.81f, 130.81f, 164.81f, 196.00f, 246.94f,
            116.54f, 146.83f, 174.61f, 146.83f, 116.54f, 146.83f, 174.61f, 220.00f,
            110.00f, 138.59f, 164.81f, 196.00f, 220.00f, 196.00f, 164.81f, 138.59f
        };
        float[] bassNotes = {
            73.42f, 73.42f, 73.42f, 73.42f, 73.42f, 73.42f, 73.42f, 73.42f,
            65.41f, 65.41f, 65.41f, 65.41f, 65.41f, 65.41f, 65.41f, 65.41f,
            58.27f, 58.27f, 58.27f, 58.27f, 58.27f, 58.27f, 58.27f, 58.27f,
            55.00f, 55.00f, 55.00f, 55.00f, 55.00f, 55.00f, 55.00f, 55.00f
        };

        int samplesPerStep = (int)(sampleRate * stepTime);
        int totalSamples = samplesPerStep * arpNotes.Length;
        float[] data = new float[totalSamples];
        float filtered = 0f;

        for (int step = 0; step < arpNotes.Length; step++)
        {
            float arpFreq = arpNotes[step];
            float bassFreq = bassNotes[step];

            for (int i = 0; i < samplesPerStep; i++)
            {
                float t = (float)i / samplesPerStep;
                float env = Mathf.Min(1f, t * 12f) * Mathf.Lerp(1f, 0.35f, t);

                float arpPhase = arpFreq * i / sampleRate;
                float arp = (Mathf.Sin(2f * Mathf.PI * arpPhase) * 0.7f + TriangleWave(arpPhase) * 0.3f) * env * 0.35f;

                float bassPhase = bassFreq * i / sampleRate;
                float bass = Mathf.Sin(2f * Mathf.PI * bassPhase) * 0.55f;

                float raw = (arp + bass) * 0.55f;
                filtered = Mathf.Lerp(filtered, raw, 0.25f);
                data[step * samplesPerStep + i] = filtered;
            }
        }

        AudioClip clip = AudioClip.Create("WarmBattleBGM", totalSamples, 1, sampleRate, false);
        clip.SetData(data, 0);
        return clip;
    }

    AudioClip CreateCalmMenuMusic()
    {
        int sampleRate = 22050;
        float chordTime = 1.6f;
        float[,] chords = {
            { 146.83f, 174.61f, 220.00f },
            { 130.81f, 164.81f, 196.00f },
            { 116.54f, 146.83f, 174.61f },
            { 110.00f, 138.59f, 164.81f }
        };

        int samplesPerChord = (int)(sampleRate * chordTime);
        int chordCount = chords.GetLength(0);
        int totalSamples = samplesPerChord * chordCount;
        float[] data = new float[totalSamples];

        for (int c = 0; c < chordCount; c++)
        {
            for (int i = 0; i < samplesPerChord; i++)
            {
                float t = (float)i / samplesPerChord;
                float env = Mathf.Sin(Mathf.PI * t);
                float mix = 0f;
                for (int n = 0; n < 3; n++)
                {
                    mix += Mathf.Sin(2f * Mathf.PI * chords[c, n] * i / sampleRate);
                }
                data[c * samplesPerChord + i] = (mix / 3f) * env * 0.45f;
            }
        }

        AudioClip clip = AudioClip.Create("CalmMenuBGM", totalSamples, 1, sampleRate, false);
        clip.SetData(data, 0);
        return clip;
    }
}