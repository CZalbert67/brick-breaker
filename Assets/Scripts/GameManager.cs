using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class GameManager : MonoBehaviour
{
    public static int TotalBlocksBrokenGlobal { get; private set; } = 0;

    [Header("Level Configuration")]
    [SerializeField] private int levelNumber = 1;
    [SerializeField] private string nextLevelName = "level02";
    [SerializeField] private bool isFinalLevel = false;
    [SerializeField] private float nextLevelDelay = 0.65f;

    [Header("HUD References")]
    [SerializeField] private Text levelText;
    [SerializeField] private Text blocksBrokenText;
    [SerializeField] private Text totalBrokenText;
    [SerializeField] private GameObject launchHintObj;
    [SerializeField] private GameObject levelClearPanel;
    [SerializeField] private Text levelClearText;
    [SerializeField] private GameObject victoryPanel;
    [SerializeField] private Text victorySummaryText;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private Text gameOverStatsText;

    private int totalBlocksInLevel = 0;
    private int blocksBrokenInLevel = 0;
    private bool levelCompleted = false;
    private bool isGameOver = false;
    private float victoryTime = 0f;
    private float gameOverTime = 0f;

    public static void ResetGlobalProgress()
    {
        TotalBlocksBrokenGlobal = 0;
    }

    private void Start()
    {
        if (GetComponent<BrickAudio>() == null)
        {
            gameObject.AddComponent<BrickAudio>();
        }

        // Count all Block-tagged objects present in the scene
        GameObject[] blocks = GameObject.FindGameObjectsWithTag("Block");
        totalBlocksInLevel = blocks.Length;
        blocksBrokenInLevel = 0;
        levelCompleted = false;
        isGameOver = false;

        if (levelClearPanel != null) levelClearPanel.SetActive(false);
        if (victoryPanel != null) victoryPanel.SetActive(false);
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        if (launchHintObj != null) launchHintObj.SetActive(true);

        UpdateHUD();
    }

    private void Update()
    {
        if (isGameOver && Time.time - gameOverTime > 0.45f)
        {
            if (WasActionKeyPressed())
            {
                RestartGame();
                return;
            }
            if (WasEscapePressed())
            {
                GoToMainMenu();
                return;
            }
        }

        if (isFinalLevel && levelCompleted && Time.time - victoryTime > 0.8f)
        {
            if (WasActionKeyPressed())
            {
                PlayFromLevel1();
            }
            else if (WasEscapePressed())
            {
                GoToMainMenu();
            }
        }
    }

    private bool WasActionKeyPressed()
    {
        bool pressed = false;
        try
        {
            if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.R) || Input.GetKeyDown(KeyCode.Return))
                pressed = true;
        }
        catch { }

#if ENABLE_INPUT_SYSTEM
        try
        {
            var kb = Keyboard.current;
            if (kb != null && (kb.spaceKey.wasPressedThisFrame || kb.rKey.wasPressedThisFrame || kb.enterKey.wasPressedThisFrame))
                pressed = true;
        }
        catch { }
#endif
        return pressed;
    }

    private bool WasEscapePressed()
    {
        bool pressed = false;
        try
        {
            if (Input.GetKeyDown(KeyCode.Escape))
                pressed = true;
        }
        catch { }

#if ENABLE_INPUT_SYSTEM
        try
        {
            var kb = Keyboard.current;
            if (kb != null && kb.escapeKey.wasPressedThisFrame)
                pressed = true;
        }
        catch { }
#endif
        return pressed;
    }

    public void OnBallLaunched()
    {
        if (launchHintObj != null)
        {
            launchHintObj.SetActive(false);
        }
    }

    public void OnBlockBroken()
    {
        if (levelCompleted || isGameOver) return;

        blocksBrokenInLevel++;
        TotalBlocksBrokenGlobal++;
        UpdateHUD();

        if (blocksBrokenInLevel >= totalBlocksInLevel)
        {
            CompleteCurrentLevel();
        }
    }

    private void UpdateHUD()
    {
        if (levelText != null)
        {
            levelText.text = $"NIVEL {levelNumber} / 3";
        }
        if (blocksBrokenText != null)
        {
            blocksBrokenText.text = $"BLOQUES ROTOS: {blocksBrokenInLevel} / {totalBlocksInLevel}";
        }
        if (totalBrokenText != null)
        {
            totalBrokenText.text = $"TOTAL: {TotalBlocksBrokenGlobal}";
        }
    }

    private void CompleteCurrentLevel()
    {
        levelCompleted = true;
        BrickAudio.Instance?.PlayLevelClear();

        if (isFinalLevel)
        {
            victoryTime = Time.time;
            // Freeze ball smoothly
            var ball = FindFirstObjectByType<ballmovement>();
            if (ball != null)
            {
                var rb = ball.GetComponent<Rigidbody2D>();
                if (rb != null) rb.linearVelocity = Vector2.zero;
            }

            if (victorySummaryText != null)
            {
                victorySummaryText.text = $"¡HAS COMPLETADO LOS 3 NIVELES!\n\nBloques rotos en total: {TotalBlocksBrokenGlobal}\n\nPulsa [Espacio] o [R] para volver a jugar";
            }
            if (victoryPanel != null)
            {
                victoryPanel.SetActive(true);
            }
        }
        else
        {
            StartCoroutine(LoadNextLevelRoutine());
        }
    }

    private IEnumerator LoadNextLevelRoutine()
    {
        if (levelClearText != null)
        {
            levelClearText.text = $"¡NIVEL {levelNumber} COMPLETADO!\nPasando al Nivel {levelNumber + 1}...";
        }
        if (levelClearPanel != null)
        {
            levelClearPanel.SetActive(true);
        }

        yield return new WaitForSeconds(nextLevelDelay);

        if (!string.IsNullOrEmpty(nextLevelName))
        {
            SceneManager.LoadScene(nextLevelName);
        }
    }

    public void TriggerGameOver()
    {
        if (levelCompleted || isGameOver) return;

        isGameOver = true;
        gameOverTime = Time.time;

        if (launchHintObj != null) launchHintObj.SetActive(false);

        var ball = FindFirstObjectByType<ballmovement>();
        if (ball != null)
        {
            ball.enabled = false;
            var rb = ball.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.linearVelocity = Vector2.zero;
                rb.simulated = false;
            }
        }

        var paddle = FindFirstObjectByType<playerMovemont>();
        if (paddle != null)
        {
            paddle.enabled = false;
        }

        BrickAudio.Instance?.PlayGameOver();

        if (gameOverStatsText != null)
        {
            gameOverStatsText.text =
                $"Nivel {levelNumber} / 3   •   Bloques rotos: {blocksBrokenInLevel} / {totalBlocksInLevel}\n" +
                "Pulsa [Espacio] o [R] para reintentar";
        }

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }
    }

    public void RestartGame()
    {
        if (levelCompleted) return;
        BrickAudio.Instance?.PlayButtonClick();
        // Revert broken count from failed attempt so global counter stays accurate
        TotalBlocksBrokenGlobal = Mathf.Max(0, TotalBlocksBrokenGlobal - blocksBrokenInLevel);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void PlayFromLevel1()
    {
        BrickAudio.Instance?.PlayButtonClick();
        TotalBlocksBrokenGlobal = 0;
        SceneManager.LoadScene("level01");
    }

    public void GoToMainMenu()
    {
        BrickAudio.Instance?.PlayButtonClick();
        TotalBlocksBrokenGlobal = 0;
        SceneManager.LoadScene("MainMenu");
    }

    public void ConfigureLevel(int lvl, string nextLvl, bool finalLvl)
    {
        levelNumber = lvl;
        nextLevelName = nextLvl;
        isFinalLevel = finalLvl;
    }

    public void SetHUDReferences(
        Text lvlTxt,
        Text brokenTxt,
        Text totalTxt,
        GameObject hintObj,
        GameObject clearPanel,
        Text clearTxt,
        GameObject winPanel,
        Text winTxt,
        GameObject overPanel,
        Text overStatsTxt)
    {
        levelText = lvlTxt;
        blocksBrokenText = brokenTxt;
        totalBrokenText = totalTxt;
        launchHintObj = hintObj;
        levelClearPanel = clearPanel;
        levelClearText = clearTxt;
        victoryPanel = winPanel;
        victorySummaryText = winTxt;
        gameOverPanel = overPanel;
        gameOverStatsText = overStatsTxt;
    }
}
