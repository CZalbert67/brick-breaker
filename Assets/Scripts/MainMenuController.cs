using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class MainMenuController : MonoBehaviour
{
    [Header("Animated UI References")]
    [SerializeField] private RectTransform titleGroup;
    [SerializeField] private Text titleMainText;
    [SerializeField] private Text titleGlowText;
    [SerializeField] private RectTransform playButtonRect;

    [Header("Background Visual Assets")]
    [SerializeField] private Sprite[] decoBrickSprites;
    [SerializeField] private Sprite ballSprite;
    [SerializeField] private Sprite paddleSprite;

    private readonly List<FloatingBlock> floatingBlocks = new List<FloatingBlock>();
    private Transform decoBall;
    private Vector2 decoBallVel = new Vector2(4.2f, 3.6f);
    private Transform decoPaddle;
    private float elapsed = 0f;

    private struct FloatingBlock
    {
        public Transform tr;
        public Vector3 basePos;
        public float speed;
        public float phase;
        public float rotSpeed;
    }

    public void SetReferences(
        RectTransform titleGrp,
        Text mainTxt,
        Text glowTxt,
        RectTransform playBtn,
        Sprite[] bricks,
        Sprite ball,
        Sprite paddle)
    {
        titleGroup = titleGrp;
        titleMainText = mainTxt;
        titleGlowText = glowTxt;
        playButtonRect = playBtn;
        decoBrickSprites = bricks;
        ballSprite = ball;
        paddleSprite = paddle;
    }

    private void Start()
    {
        if (GetComponent<BrickAudio>() == null)
        {
            gameObject.AddComponent<BrickAudio>();
        }

        SpawnArcadeBackdrop();
    }

    private void SpawnArcadeBackdrop()
    {
        if (decoBrickSprites == null || decoBrickSprites.Length == 0) return;

        GameObject backdropRoot = new GameObject("MenuArcadeBackdrop");

        // Marco decorativo de ladrillos flotantes alrededor de los bordes y fondo
        float[] xs = { -7.2f, -5.8f, -4.4f, 4.4f, 5.8f, 7.2f, -6.5f, 6.5f, -3.0f, 3.0f, -1.5f, 1.5f };
        float[] ys = { 3.6f, -3.2f, 2.2f, -2.4f, 3.8f, -3.6f, 0.4f, 0.2f, 4.1f, 4.1f, -4.1f, -4.1f };

        for (int i = 0; i < xs.Length; i++)
        {
            GameObject b = new GameObject($"DecoBrick_{i}");
            b.transform.SetParent(backdropRoot.transform, false);
            b.transform.position = new Vector3(xs[i], ys[i], 0f);
            float scale = Random.Range(0.85f, 1.25f);
            b.transform.localScale = new Vector3(scale, scale, 1f);

            SpriteRenderer sr = b.AddComponent<SpriteRenderer>();
            sr.sprite = decoBrickSprites[i % decoBrickSprites.Length];
            sr.color = new Color(1f, 1f, 1f, 0.35f);
            sr.sortingOrder = 0;

            floatingBlocks.Add(new FloatingBlock
            {
                tr = b.transform,
                basePos = b.transform.position,
                speed = Random.Range(1.0f, 1.9f),
                phase = Random.Range(0f, Mathf.PI * 2f),
                rotSpeed = Random.Range(-14f, 14f)
            });
        }

        if (ballSprite != null)
        {
            GameObject ballObj = new GameObject("DecoBall");
            ballObj.transform.SetParent(backdropRoot.transform, false);
            ballObj.transform.position = new Vector3(-2.5f, -1.5f, 0f);
            ballObj.transform.localScale = new Vector3(1.25f, 1.25f, 1f);
            SpriteRenderer sr = ballObj.AddComponent<SpriteRenderer>();
            sr.sprite = ballSprite;
            sr.color = new Color(0.75f, 0.95f, 1f, 0.55f);
            sr.sortingOrder = 1;
            decoBall = ballObj.transform;
        }

        if (paddleSprite != null)
        {
            GameObject padObj = new GameObject("DecoPaddle");
            padObj.transform.SetParent(backdropRoot.transform, false);
            padObj.transform.position = new Vector3(0f, -4.45f, 0f);
            SpriteRenderer sr = padObj.AddComponent<SpriteRenderer>();
            sr.sprite = paddleSprite;
            sr.color = new Color(1f, 1f, 1f, 0.48f);
            sr.sortingOrder = 1;
            decoPaddle = padObj.transform;
        }
    }

    private void Update()
    {
        elapsed += Time.deltaTime;

        // Flotacion y brillo del titulo principal
        if (titleGroup != null)
        {
            float bobY = Mathf.Sin(elapsed * 2.2f) * 6f;
            titleGroup.anchoredPosition = new Vector2(0f, 245f + bobY);
        }

        if (titleGlowText != null)
        {
            Color glow = Color.Lerp(
                new Color(0.15f, 0.85f, 1f, 0.45f),
                new Color(1f, 0.30f, 0.78f, 0.55f),
                (Mathf.Sin(elapsed * 2.5f) + 1f) * 0.5f
            );
            titleGlowText.color = glow;
        }

        if (titleMainText != null)
        {
            titleMainText.color = Color.Lerp(
                new Color(1f, 0.94f, 0.45f, 1f),
                new Color(0.45f, 0.96f, 1f, 1f),
                (Mathf.Sin(elapsed * 1.8f) + 1f) * 0.5f
            );
        }

        // Pulso atractivo en el boton principal JUGAR
        if (playButtonRect != null)
        {
            float pulse = 1f + Mathf.Sin(elapsed * 3.8f) * 0.035f;
            playButtonRect.localScale = new Vector3(pulse, pulse, 1f);
        }

        // Animacion de bloques decorativos en el fondo
        for (int i = 0; i < floatingBlocks.Count; i++)
        {
            FloatingBlock fb = floatingBlocks[i];
            if (fb.tr == null) continue;
            float yOffset = Mathf.Sin(elapsed * fb.speed + fb.phase) * 0.25f;
            fb.tr.position = fb.basePos + new Vector3(0f, yOffset, 0f);
            fb.tr.Rotate(0f, 0f, fb.rotSpeed * Time.deltaTime);
        }

        // Pelota y paleta demo rebotando en el fondo
        if (decoBall != null)
        {
            Vector3 p = decoBall.position + (Vector3)(decoBallVel * Time.deltaTime);
            if (p.x > 8.1f || p.x < -8.1f)
            {
                decoBallVel.x = -decoBallVel.x;
                p.x = Mathf.Clamp(p.x, -8.1f, 8.1f);
            }
            if (p.y > 4.4f || p.y < -4.1f)
            {
                decoBallVel.y = -decoBallVel.y;
                p.y = Mathf.Clamp(p.y, -4.1f, 4.4f);
            }
            decoBall.position = p;

            if (decoPaddle != null)
            {
                Vector3 pp = decoPaddle.position;
                pp.x = Mathf.Lerp(pp.x, Mathf.Clamp(p.x, -7.2f, 7.2f), Time.deltaTime * 4.5f);
                decoPaddle.position = pp;
            }
        }

        // Atajo rapido: Enter o Espacio para iniciar desde el Nivel 1
        bool startPressed = false;
        try
        {
            if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space))
                startPressed = true;
        }
        catch { }

#if ENABLE_INPUT_SYSTEM
        try
        {
            var kb = Keyboard.current;
            if (kb != null && (kb.enterKey.wasPressedThisFrame || kb.spaceKey.wasPressedThisFrame))
                startPressed = true;
        }
        catch { }
#endif

        if (startPressed)
        {
            PlayFromStart();
        }
    }

    public void PlayFromStart()
    {
        BrickAudio.Instance?.PlayButtonClick();
        GameManager.ResetGlobalProgress();
        SceneManager.LoadScene("level01");
    }

    public void PlayLevel1()
    {
        BrickAudio.Instance?.PlayButtonClick();
        GameManager.ResetGlobalProgress();
        SceneManager.LoadScene("level01");
    }

    public void PlayLevel2()
    {
        BrickAudio.Instance?.PlayButtonClick();
        GameManager.ResetGlobalProgress();
        SceneManager.LoadScene("level02");
    }

    public void PlayLevel3()
    {
        BrickAudio.Instance?.PlayButtonClick();
        GameManager.ResetGlobalProgress();
        SceneManager.LoadScene("level03");
    }

    public void QuitGame()
    {
        BrickAudio.Instance?.PlayButtonClick();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
