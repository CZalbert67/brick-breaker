using UnityEngine;

public class BrickAudio : MonoBehaviour
{
    public static BrickAudio Instance { get; private set; }

    private AudioSource sfxSource;
    private AudioClip brickClip;
    private AudioClip paddleClip;
    private AudioClip wallClip;
    private AudioClip levelClearClip;
    private AudioClip gameOverClip;
    private AudioClip buttonClickClip;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.playOnAwake = false;

        brickClip = CreateTone("SFX_Brick", 0.09f, 520f, 780f, 0.35f);
        paddleClip = CreateTone("SFX_Paddle", 0.08f, 320f, 440f, 0.32f);
        wallClip = CreateTone("SFX_Wall", 0.06f, 220f, 180f, 0.22f);
        levelClearClip = CreateArpeggio("SFX_Clear", 0.45f, new float[] { 523.25f, 659.25f, 783.99f, 1046.5f }, 0.35f);
        gameOverClip = CreateSequence("SFX_GameOver", 0.65f, new float[] { 392.00f, 349.23f, 293.66f, 196.00f }, 0.38f);
        buttonClickClip = CreateTone("SFX_Click", 0.07f, 600f, 920f, 0.28f);
    }

    private AudioClip CreateTone(string clipName, float duration, float fStart, float fEnd, float gain)
    {
        int sr = 44100;
        int len = Mathf.CeilToInt(sr * duration);
        float[] data = new float[len];
        float phase = 0f;

        for (int i = 0; i < len; i++)
        {
            float t = (float)i / len;
            float env = Mathf.Pow(1f - t, 1.5f);
            float f = Mathf.Lerp(fStart, fEnd, t);
            phase += (2f * Mathf.PI * f) / sr;
            data[i] = Mathf.Sin(phase) * env * gain;
        }

        AudioClip c = AudioClip.Create(clipName, len, 1, sr, false);
        c.SetData(data, 0);
        return c;
    }

    private AudioClip CreateArpeggio(string clipName, float duration, float[] freqs, float gain)
    {
        int sr = 44100;
        int len = Mathf.CeilToInt(sr * duration);
        float[] data = new float[len];

        for (int i = 0; i < len; i++)
        {
            float t = (float)i / len;
            float sum = 0f;
            for (int n = 0; n < freqs.Length; n++)
            {
                float start = (float)n / (freqs.Length + 1);
                if (t >= start)
                {
                    float lt = (t - start) / (1f - start);
                    float env = Mathf.Pow(1f - lt, 1.4f);
                    sum += Mathf.Sin(2f * Mathf.PI * freqs[n] * ((float)i / sr)) * env;
                }
            }
            data[i] = Mathf.Clamp((sum / freqs.Length) * gain * 1.8f, -1f, 1f);
        }

        AudioClip c = AudioClip.Create(clipName, len, 1, sr, false);
        c.SetData(data, 0);
        return c;
    }

    private AudioClip CreateSequence(string clipName, float duration, float[] freqs, float gain)
    {
        int sr = 44100;
        int len = Mathf.CeilToInt(sr * duration);
        float[] data = new float[len];
        float stepLen = 1f / freqs.Length;

        for (int i = 0; i < len; i++)
        {
            float t = (float)i / len;
            int idx = Mathf.Min(freqs.Length - 1, Mathf.FloorToInt(t / stepLen));
            float localT = (t - idx * stepLen) / stepLen;
            float env = Mathf.Pow(1f - localT, 1.25f);
            float f = freqs[idx];
            float wave = Mathf.Sin(2f * Mathf.PI * f * ((float)i / sr)) * 0.75f
                       + Mathf.Sin(2f * Mathf.PI * (f * 0.5f) * ((float)i / sr)) * 0.25f;
            data[i] = Mathf.Clamp(wave * env * gain, -1f, 1f);
        }

        AudioClip c = AudioClip.Create(clipName, len, 1, sr, false);
        c.SetData(data, 0);
        return c;
    }

    public void PlayBrickHit() { if (brickClip != null) sfxSource.PlayOneShot(brickClip); }
    public void PlayPaddleHit() { if (paddleClip != null) sfxSource.PlayOneShot(paddleClip); }
    public void PlayWallHit() { if (wallClip != null) sfxSource.PlayOneShot(wallClip); }
    public void PlayLevelClear() { if (levelClearClip != null) sfxSource.PlayOneShot(levelClearClip); }
    public void PlayGameOver() { if (gameOverClip != null) sfxSource.PlayOneShot(gameOverClip); }
    public void PlayButtonClick() { if (buttonClickClip != null) sfxSource.PlayOneShot(buttonClickClip); }
}
