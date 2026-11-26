using System.Linq;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class BrickLevelSetup
{
    private const string MainMenuPath = "Assets/Scenes/MainMenu.unity";
    private const string Level1Path = "Assets/Scenes/level01.unity";
    private const string Level2Path = "Assets/Scenes/level02.unity";
    private const string Level3Path = "Assets/Scenes/level03.unity";

    private static readonly string[] BrickSpritePaths =
    {
        "Assets/sprites/rectangle-red.png",
        "Assets/sprites/rectangle-yellow.png",
        "Assets/sprites/rectangle-green.png",
        "Assets/sprites/rectangle-blue.png",
        "Assets/sprites/rectangle-purple.png",
        "Assets/sprites/rectangle-grey.png"
    };

    [MenuItem("Juego/Construir Menu y Niveles 1, 2 y 3")]
    public static void BuildAllLevels()
    {
        Sprite[] brickSprites = BrickSpritePaths.Select(LoadSprite).ToArray();
        for (int i = 0; i < brickSprites.Length; i++)
        {
            if (brickSprites[i] == null)
            {
                Debug.LogError("[BrickLevelSetup] No se pudo cargar el sprite: " + BrickSpritePaths[i]);
                return;
            }
        }

        Sprite uiPanelSprite = LoadSprite("Assets/sprites/ui-image.png");
        Sprite ballSprite = LoadSprite("Assets/sprites/ball.png");
        Sprite paddleSprite = LoadSprite("Assets/sprites/paddle.png");
        Font uiFont = LoadBuiltinFont();

        // 1. Construir niveles 1, 2 y 3 (partiendo siempre de level01 como plantilla limpia)
        BuildSingleLevel(
            sourceScenePath: Level1Path,
            targetScenePath: Level1Path,
            levelNumber: 1,
            nextLevelName: "level02",
            isFinalLevel: false,
            rows: 4,
            cols: 11,
            xSpacing: 1.25f,
            startY: 3.85f,
            yStep: 0.70f,
            ballSpeed: 8.5f,
            brickSprites: brickSprites,
            uiPanelSprite: uiPanelSprite,
            uiFont: uiFont
        );

        BuildSingleLevel(
            sourceScenePath: Level1Path,
            targetScenePath: Level2Path,
            levelNumber: 2,
            nextLevelName: "level03",
            isFinalLevel: false,
            rows: 6,
            cols: 12,
            xSpacing: 1.20f,
            startY: 4.05f,
            yStep: 0.62f,
            ballSpeed: 9.5f,
            brickSprites: brickSprites,
            uiPanelSprite: uiPanelSprite,
            uiFont: uiFont
        );

        BuildSingleLevel(
            sourceScenePath: Level1Path,
            targetScenePath: Level3Path,
            levelNumber: 3,
            nextLevelName: "level01",
            isFinalLevel: true,
            rows: 8,
            cols: 13,
            xSpacing: 1.16f,
            startY: 4.10f,
            yStep: 0.58f,
            ballSpeed: 10.5f,
            brickSprites: brickSprites,
            uiPanelSprite: uiPanelSprite,
            uiFont: uiFont
        );

        // 2. Construir escena llamativa de Menu Principal
        BuildMainMenuScene(brickSprites, ballSprite, paddleSprite, uiPanelSprite, uiFont);

        // 3. Registrar MainMenu primero y luego los 3 niveles
        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(MainMenuPath, true),
            new EditorBuildSettingsScene(Level1Path, true),
            new EditorBuildSettingsScene(Level2Path, true),
            new EditorBuildSettingsScene(Level3Path, true)
        };

        EditorSceneManager.OpenScene(MainMenuPath, OpenSceneMode.Single);
        AssetDatabase.SaveAssets();
        Debug.Log("[BrickLevelSetup] Menu Principal y Niveles 1, 2 y 3 construidos con exito.");
    }

    private static void BuildMainMenuScene(
        Sprite[] brickSprites,
        Sprite ballSprite,
        Sprite paddleSprite,
        Sprite uiPanelSprite,
        Font uiFont)
    {
        Scene scene = EditorSceneManager.OpenScene(Level1Path, OpenSceneMode.Single);

        // Conservar camara, fondo y luz 2D; limpiar elementos jugables
        CleanupObjectsByTag("Block");
        DestroyAllNamed(
            "BlocksContainer", "GameHUD", "EventSystem",
            "MainMenuUI", "MenuController", "loseTrigger"
        );

        var gm = Object.FindFirstObjectByType<GameManager>();
        if (gm != null) Object.DestroyImmediate(gm.gameObject);

        var paddle = Object.FindFirstObjectByType<playerMovemont>();
        if (paddle != null) Object.DestroyImmediate(paddle.gameObject);

        var ball = Object.FindFirstObjectByType<ballmovement>();
        if (ball != null) Object.DestroyImmediate(ball.gameObject);

        // Eliminar muros laterales/superior de nivel jugable
        foreach (var sr in Object.FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None))
        {
            if (sr.gameObject.name.StartsWith("wall"))
            {
                Object.DestroyImmediate(sr.gameObject);
            }
            else if (sr.gameObject.name.Contains("background"))
            {
                sr.color = new Color(0.32f, 0.36f, 0.58f, 1f);
            }
        }

        // Controlador del menu
        GameObject ctrlObj = new GameObject("MenuController");
        MainMenuController menuCtrl = ctrlObj.AddComponent<MainMenuController>();

        // Canvas del Menu Principal
        GameObject canvasObj = CreateCanvas("MainMenuUI", 10);

        // Capa oscura sutil de contraste arcade
        GameObject darkTint = CreatePanel(
            canvasObj.transform, "BackdropTint",
            Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero,
            null, new Color(0.03f, 0.04f, 0.12f, 0.56f)
        );
        StretchFull(darkTint.GetComponent<RectTransform>());

        // Titulo llamativo en 3 capas arriba
        CreateLayeredBannerTitle(
            canvasObj.transform,
            "MenuTitleGroup",
            new Vector2(0f, 245f),
            new Vector2(1280f, 190f),
            "BRICK BREAKER",
            106,
            uiFont,
            new Color(1f, 0.94f, 0.45f, 1f),
            new Color(0.15f, 0.85f, 1f, 0.48f),
            new Color(0.05f, 0.03f, 0.14f, 0.95f),
            out RectTransform titleGroup,
            out Text titleMain,
            out Text titleGlow
        );

        // Cinta / Subtitulo Arcade
        GameObject subPill = CreatePanel(
            canvasObj.transform, "SubtitlePill",
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            new Vector2(0f, 138f), new Vector2(760f, 52f),
            uiPanelSprite, new Color(0.12f, 0.18f, 0.42f, 0.88f)
        );
        AddOutline(subPill, new Color(0.25f, 0.85f, 1f, 0.85f), new Vector2(2f, -2f));
        CreateText(
            subPill.transform, "SubtitleText", uiFont,
            "EDICIÓN ARCADE  •  3 NIVELES DE ACCIÓN",
            26, new Color(0.75f, 0.96f, 1f, 1f),
            Vector2.zero, new Vector2(730f, 44f)
        );

        // Tarjeta central del Menu
        GameObject menuCard = CreatePanel(
            canvasObj.transform, "MenuCard",
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            new Vector2(0f, -95f), new Vector2(880f, 385f),
            uiPanelSprite, new Color(0.05f, 0.08f, 0.19f, 0.92f)
        );
        AddOutline(menuCard, new Color(0.20f, 0.78f, 1f, 0.90f), new Vector2(3f, -3f));

        // Boton principal JUGAR AHORA
        GameObject playBtnObj = CreateActionButton(
            menuCard.transform, "PlayButton",
            new Vector2(0f, 108f), new Vector2(540f, 94f),
            uiPanelSprite, uiFont,
            "JUGAR AHORA", 42,
            new Color(0.10f, 0.74f, 0.44f, 1f),
            new Color(0.65f, 1f, 0.82f, 0.95f),
            menuCtrl.PlayFromStart
        );

        // Etiqueta Selector de Nivel
        CreateText(
            menuCard.transform, "SelectLevelLabel", uiFont,
            "SELECCIÓN DIRECTA DE NIVEL",
            22, new Color(0.78f, 0.85f, 1f, 0.9f),
            new Vector2(0f, 22f), new Vector2(600f, 36f)
        );

        // 3 botones de nivel
        CreateActionButton(
            menuCard.transform, "Level1Btn",
            new Vector2(-245f, -38f), new Vector2(220f, 76f),
            uiPanelSprite, uiFont,
            "NIVEL 1\n44 Bloques", 23,
            new Color(0.82f, 0.24f, 0.28f, 1f),
            new Color(1f, 0.65f, 0.65f, 0.9f),
            menuCtrl.PlayLevel1
        );

        CreateActionButton(
            menuCard.transform, "Level2Btn",
            new Vector2(0f, -38f), new Vector2(220f, 76f),
            uiPanelSprite, uiFont,
            "NIVEL 2\n72 Bloques", 23,
            new Color(0.84f, 0.56f, 0.12f, 1f),
            new Color(1f, 0.88f, 0.45f, 0.9f),
            menuCtrl.PlayLevel2
        );

        CreateActionButton(
            menuCard.transform, "Level3Btn",
            new Vector2(245f, -38f), new Vector2(220f, 76f),
            uiPanelSprite, uiFont,
            "NIVEL 3\n104 Bloques", 23,
            new Color(0.50f, 0.24f, 0.82f, 1f),
            new Color(0.82f, 0.62f, 1f, 0.9f),
            menuCtrl.PlayLevel3
        );

        // Boton Salir
        CreateActionButton(
            menuCard.transform, "QuitButton",
            new Vector2(0f, -132f), new Vector2(250f, 56f),
            uiPanelSprite, uiFont,
            "SALIR", 25,
            new Color(0.24f, 0.26f, 0.36f, 0.95f),
            new Color(0.55f, 0.60f, 0.75f, 0.8f),
            menuCtrl.QuitGame
        );

        // Barra inferior de controles
        GameObject controlsBar = CreatePanel(
            canvasObj.transform, "ControlsBar",
            new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
            new Vector2(0f, 44f), new Vector2(960f, 50f),
            uiPanelSprite, new Color(0.04f, 0.06f, 0.14f, 0.84f)
        );
        CreateText(
            controlsBar.transform, "ControlsText", uiFont,
            "CONTROLES:   [A / D] o [← / →] Mover Paleta   •   [Espacio] Lanzar Bola",
            24, new Color(0.92f, 0.94f, 1f, 0.95f),
            Vector2.zero, new Vector2(920f, 44f)
        );

        menuCtrl.SetReferences(
            titleGroup,
            titleMain,
            titleGlow,
            playBtnObj.GetComponent<RectTransform>(),
            brickSprites,
            ballSprite,
            paddleSprite
        );

        EnsureEventSystem();

        EditorUtility.SetDirty(menuCtrl);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene, MainMenuPath);
        Debug.Log($"[BrickLevelSetup] Guardada escena de Menu Principal: {MainMenuPath}");
    }

    private static void BuildSingleLevel(
        string sourceScenePath,
        string targetScenePath,
        int levelNumber,
        string nextLevelName,
        bool isFinalLevel,
        int rows,
        int cols,
        float xSpacing,
        float startY,
        float yStep,
        float ballSpeed,
        Sprite[] brickSprites,
        Sprite uiPanelSprite,
        Font uiFont)
    {
        Scene scene = EditorSceneManager.OpenScene(sourceScenePath, OpenSceneMode.Single);
        Material urpSpriteMat = ExtractBrickMaterial();

        CleanupObjectsByTag("Block");
        DestroyAllNamed("BlocksContainer", "GameHUD", "EventSystem");

        GameObject container = new GameObject("BlocksContainer");
        int totalBlocks = PopulateBrickGrid(
            container.transform, rows, cols, xSpacing, startY, yStep, brickSprites, urpSpriteMat
        );

        GameManager gm = Object.FindFirstObjectByType<GameManager>();
        if (gm == null)
        {
            GameObject gmObj = new GameObject("GameManager");
            gm = gmObj.AddComponent<GameManager>();
        }
        gm.ConfigureLevel(levelNumber, nextLevelName, isFinalLevel);

        ballmovement ballMove = Object.FindFirstObjectByType<ballmovement>();
        if (ballMove != null)
        {
            ballMove.SetTargetSpeed(ballSpeed);
            EditorUtility.SetDirty(ballMove);
        }

        EnsureLoseTrigger2D();
        BuildHUD(gm, levelNumber, totalBlocks, uiPanelSprite, uiFont);
        EnsureEventSystem();

        EditorUtility.SetDirty(gm);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene, targetScenePath);

        Debug.Log($"[BrickLevelSetup] Guardada escena {targetScenePath} | Nivel {levelNumber} | Bloques: {totalBlocks} | Velocidad bola: {ballSpeed}");
    }

    private static Material ExtractBrickMaterial()
    {
        GameObject[] existingBlocks = GameObject.FindGameObjectsWithTag("Block");
        foreach (GameObject block in existingBlocks)
        {
            SpriteRenderer sr = block.GetComponent<SpriteRenderer>();
            if (sr != null && sr.sharedMaterial != null)
                return sr.sharedMaterial;
        }
        return null;
    }

    private static void CleanupObjectsByTag(string tagName)
    {
        GameObject[] objs = GameObject.FindGameObjectsWithTag(tagName);
        foreach (GameObject obj in objs)
        {
            Object.DestroyImmediate(obj);
        }
    }

    private static void DestroyAllNamed(params string[] names)
    {
        foreach (string objName in names)
        {
            GameObject existing = GameObject.Find(objName);
            while (existing != null)
            {
                Object.DestroyImmediate(existing);
                existing = GameObject.Find(objName);
            }
        }
    }

    private static int PopulateBrickGrid(
        Transform parent,
        int rows,
        int cols,
        float xSpacing,
        float startY,
        float yStep,
        Sprite[] brickSprites,
        Material urpSpriteMat)
    {
        float halfWidth = (cols - 1) * xSpacing * 0.5f;
        int count = 0;

        for (int r = 0; r < rows; r++)
        {
            float y = startY - r * yStep;
            Sprite rowSprite = brickSprites[r % brickSprites.Length];

            for (int c = 0; c < cols; c++)
            {
                float x = -halfWidth + c * xSpacing;

                GameObject brick = new GameObject($"Block_R{r + 1:D2}_C{c + 1:D2}");
                brick.transform.SetParent(parent, false);
                brick.transform.position = new Vector3(x, y, 0f);
                brick.tag = "Block";

                SpriteRenderer sr = brick.AddComponent<SpriteRenderer>();
                sr.sprite = rowSprite;
                sr.sortingOrder = 1;
                if (urpSpriteMat != null)
                    sr.sharedMaterial = urpSpriteMat;

                BoxCollider2D col = brick.AddComponent<BoxCollider2D>();
                col.size = new Vector2(1f, 0.5f);

                count++;
            }
        }

        return count;
    }

    private static void BuildHUD(GameManager gm, int levelNumber, int totalBlocks, Sprite panelSprite, Font font)
    {
        GameObject canvasObj = CreateCanvas("GameHUD", 20);

        // Barra superior izquierda: Nivel
        Text levelText = CreateBadge(
            canvasObj.transform, "LevelBadge",
            new Vector2(0f, 1f), new Vector2(0f, 1f),
            new Vector2(190f, -54f), new Vector2(310f, 70f),
            panelSprite, font, $"NIVEL {levelNumber} / 3", 32,
            new Color(0.95f, 0.90f, 0.45f, 1f)
        );

        // Barra superior centro: Bloques rotos en el nivel
        Text brokenText = CreateBadge(
            canvasObj.transform, "BrokenBadge",
            new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
            new Vector2(0f, -54f), new Vector2(540f, 70f),
            panelSprite, font, $"BLOQUES ROTOS: 0 / {totalBlocks}", 32,
            Color.white
        );

        // Barra superior derecha: Total acumulado
        Text totalText = CreateBadge(
            canvasObj.transform, "TotalBadge",
            new Vector2(1f, 1f), new Vector2(1f, 1f),
            new Vector2(-190f, -54f), new Vector2(320f, 70f),
            panelSprite, font, "TOTAL: 0", 32,
            new Color(0.65f, 0.95f, 1f, 1f)
        );

        // Aviso inferior de lanzamiento
        GameObject hintPanel = CreatePanel(
            canvasObj.transform, "LaunchHint",
            new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
            new Vector2(0f, 105f), new Vector2(620f, 64f),
            panelSprite, new Color(0.06f, 0.08f, 0.15f, 0.78f)
        );
        CreateText(
            hintPanel.transform, "HintText", font,
            "Pulsa [Espacio] para lanzar la bola", 30,
            new Color(0.95f, 0.95f, 0.85f, 1f),
            Vector2.zero, new Vector2(590f, 54f)
        );

        // Panel de Nivel Completado
        GameObject clearPanel = CreatePanel(
            canvasObj.transform, "LevelClearPanel",
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            Vector2.zero, new Vector2(780f, 260f),
            panelSprite, new Color(0.05f, 0.08f, 0.16f, 0.94f)
        );
        AddOutline(clearPanel, new Color(0.35f, 1f, 0.65f, 0.9f), new Vector2(3f, -3f));
        Text clearText = CreateText(
            clearPanel.transform, "LevelClearText", font,
            $"¡NIVEL {levelNumber} COMPLETADO!", 46,
            new Color(0.45f, 1f, 0.65f, 1f),
            Vector2.zero, new Vector2(720f, 200f)
        );
        clearPanel.SetActive(false);

        // Panel de Victoria Final (Nivel 3)
        GameObject winPanel = CreatePanel(
            canvasObj.transform, "VictoryPanel",
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            Vector2.zero, new Vector2(860f, 460f),
            panelSprite, new Color(0.06f, 0.07f, 0.18f, 0.96f)
        );
        AddOutline(winPanel, new Color(1f, 0.84f, 0.28f, 0.95f), new Vector2(3f, -3f));
        Text winText = CreateText(
            winPanel.transform, "VictoryText", font,
            "¡VICTORIA!\n¡Completaste todos los niveles!", 42,
            new Color(1f, 0.88f, 0.35f, 1f),
            new Vector2(0f, 70f), new Vector2(780f, 230f)
        );
        CreateActionButton(
            winPanel.transform, "ReplayButton",
            new Vector2(-185f, -125f), new Vector2(330f, 80f),
            panelSprite, font, "JUGAR DE NUEVO", 30,
            new Color(0.14f, 0.66f, 0.40f, 1f),
            new Color(0.60f, 1f, 0.78f, 0.9f),
            gm.PlayFromLevel1
        );
        CreateActionButton(
            winPanel.transform, "WinMenuButton",
            new Vector2(185f, -125f), new Vector2(330f, 80f),
            panelSprite, font, "MENÚ PRINCIPAL", 30,
            new Color(0.20f, 0.38f, 0.78f, 1f),
            new Color(0.55f, 0.80f, 1f, 0.9f),
            gm.GoToMainMenu
        );
        winPanel.SetActive(false);

        // Panel de GAME OVER llamativo
        GameObject gameOverPanel = BuildGameOverOverlay(
            canvasObj.transform, panelSprite, font, gm,
            out Text gameOverStatsText
        );

        gm.SetHUDReferences(
            levelText, brokenText, totalText, hintPanel,
            clearPanel, clearText, winPanel, winText,
            gameOverPanel, gameOverStatsText
        );
    }

    private static GameObject BuildGameOverOverlay(
        Transform canvasTransform,
        Sprite panelSprite,
        Font font,
        GameManager gm,
        out Text statsText)
    {
        GameObject overlay = CreatePanel(
            canvasTransform, "GameOverPanel",
            Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero,
            null, new Color(0.04f, 0.01f, 0.05f, 0.84f)
        );
        StretchFull(overlay.GetComponent<RectTransform>());

        GameObject card = CreatePanel(
            overlay.transform, "GameOverCard",
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            Vector2.zero, new Vector2(920f, 520f),
            panelSprite, new Color(0.08f, 0.03f, 0.09f, 0.96f)
        );
        AddOutline(card, new Color(1f, 0.24f, 0.34f, 0.95f), new Vector2(4f, -4f));

        // Franjas neon decorativas arriba y abajo de la tarjeta
        CreatePanel(
            card.transform, "TopNeonStripe",
            new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
            new Vector2(0f, -18f), new Vector2(820f, 8f),
            null, new Color(1f, 0.28f, 0.36f, 0.95f)
        );
        CreatePanel(
            card.transform, "BottomNeonStripe",
            new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
            new Vector2(0f, 18f), new Vector2(820f, 8f),
            null, new Color(1f, 0.58f, 0.16f, 0.95f)
        );

        // Letras GAME OVER bien padres en 3 capas (Glow + Sombra 3D + Principal con Outline)
        CreateLayeredBannerTitle(
            card.transform,
            "GameOverTitleGroup",
            new Vector2(0f, 130f),
            new Vector2(880f, 175f),
            "GAME OVER",
            116,
            font,
            new Color(1f, 0.22f, 0.32f, 1f),
            new Color(1f, 0.45f, 0.12f, 0.48f),
            new Color(0.06f, 0f, 0.04f, 0.98f),
            out RectTransform titleGroup,
            out Text titleMain,
            out Text titleGlow
        );

        // Subtitulo llamativo
        CreateText(
            card.transform, "GameOverSubtitle", font,
            "¡SE CAYÓ LA PELOTA!",
            34, new Color(1f, 0.86f, 0.28f, 1f),
            new Vector2(0f, 22f), new Vector2(760f, 52f)
        );

        // Estadistica de nivel/bloques rotos
        statsText = CreateText(
            card.transform, "GameOverStatsText", font,
            "Nivel 1 / 3   •   Bloques rotos: 0 / 44\nPulsa [Espacio] o [R] para reintentar",
            28, new Color(0.92f, 0.92f, 0.98f, 1f),
            new Vector2(0f, -52f), new Vector2(820f, 92f)
        );

        // Botones de Reintentar y Menu
        CreateActionButton(
            card.transform, "RetryButton",
            new Vector2(-195f, -160f), new Vector2(340f, 84f),
            panelSprite, font, "REINTENTAR", 32,
            new Color(0.12f, 0.72f, 0.42f, 1f),
            new Color(0.65f, 1f, 0.80f, 0.95f),
            gm.RestartGame
        );

        CreateActionButton(
            card.transform, "GameOverMenuButton",
            new Vector2(195f, -160f), new Vector2(340f, 84f),
            panelSprite, font, "MENÚ PRINCIPAL", 30,
            new Color(0.24f, 0.34f, 0.78f, 1f),
            new Color(0.58f, 0.78f, 1f, 0.95f),
            gm.GoToMainMenu
        );

        // Efecto animado de entrada y brillo neon
        GameOverFX fx = overlay.AddComponent<GameOverFX>();
        fx.Configure(titleGroup, titleMain, titleGlow, card.GetComponent<RectTransform>());

        overlay.SetActive(false);
        return overlay;
    }

    private static void CreateLayeredBannerTitle(
        Transform parent,
        string groupName,
        Vector2 anchoredPos,
        Vector2 size,
        string content,
        int fontSize,
        Font font,
        Color mainColor,
        Color glowColor,
        Color shadow3DColor,
        out RectTransform groupRect,
        out Text mainText,
        out Text glowText)
    {
        GameObject group = new GameObject(groupName);
        group.transform.SetParent(parent, false);
        groupRect = group.AddComponent<RectTransform>();
        groupRect.anchorMin = new Vector2(0.5f, 0.5f);
        groupRect.anchorMax = new Vector2(0.5f, 0.5f);
        groupRect.pivot = new Vector2(0.5f, 0.5f);
        groupRect.anchoredPosition = anchoredPos;
        groupRect.sizeDelta = size;

        // 1. Capa de Glow trasero
        glowText = CreateRawText(
            group.transform, groupName + "_Glow", font, content,
            fontSize + 4, glowColor, Vector2.zero, size
        );
        glowText.rectTransform.localScale = new Vector3(1.03f, 1.05f, 1f);
        Outline glowOutline = glowText.gameObject.AddComponent<Outline>();
        glowOutline.effectColor = glowColor;
        glowOutline.effectDistance = new Vector2(6f, -6f);

        // 2. Capa Sombra 3D arcade
        Text shadow3D = CreateRawText(
            group.transform, groupName + "_Shadow3D", font, content,
            fontSize, shadow3DColor, new Vector2(7f, -9f), size
        );
        Outline s3dOutline = shadow3D.gameObject.AddComponent<Outline>();
        s3dOutline.effectColor = shadow3DColor;
        s3dOutline.effectDistance = new Vector2(3f, -3f);

        // 3. Capa Principal con Outline grueso
        mainText = CreateRawText(
            group.transform, groupName + "_Main", font, content,
            fontSize, mainColor, Vector2.zero, size
        );
        Outline mainOutline = mainText.gameObject.AddComponent<Outline>();
        mainOutline.effectColor = Color.black;
        mainOutline.effectDistance = new Vector2(4f, -4f);
        Shadow mainShadow = mainText.gameObject.AddComponent<Shadow>();
        mainShadow.effectColor = new Color(0f, 0f, 0f, 0.9f);
        mainShadow.effectDistance = new Vector2(3f, -4f);
    }

    private static GameObject CreateActionButton(
        Transform parent,
        string name,
        Vector2 anchoredPos,
        Vector2 sizeDelta,
        Sprite sprite,
        Font font,
        string label,
        int fontSize,
        Color bgColor,
        Color borderColor,
        UnityAction onClickAction)
    {
        GameObject btnObj = CreatePanel(
            parent, name,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            anchoredPos, sizeDelta, sprite, bgColor
        );
        AddOutline(btnObj, borderColor, new Vector2(2.5f, -2.5f));

        Button btn = btnObj.AddComponent<Button>();
        btn.targetGraphic = btnObj.GetComponent<Image>();
        ColorBlock cb = btn.colors;
        cb.normalColor = Color.white;
        cb.highlightedColor = new Color(1.15f, 1.15f, 1.15f, 1f);
        cb.pressedColor = new Color(0.82f, 0.82f, 0.82f, 1f);
        btn.colors = cb;

        UnityEventTools.AddPersistentListener(btn.onClick, onClickAction);

        CreateText(
            btnObj.transform, name + "_Label", font, label,
            fontSize, Color.white, Vector2.zero,
            new Vector2(sizeDelta.x - 20f, sizeDelta.y - 10f)
        );
        return btnObj;
    }

    private static GameObject CreateCanvas(string name, int sortingOrder)
    {
        GameObject canvasObj = new GameObject(name);
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = sortingOrder;

        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        canvasObj.AddComponent<GraphicRaycaster>();
        return canvasObj;
    }

    private static Text CreateBadge(
        Transform parent,
        string name,
        Vector2 anchorMin,
        Vector2 anchorMax,
        Vector2 anchoredPos,
        Vector2 sizeDelta,
        Sprite panelSprite,
        Font font,
        string initialText,
        int fontSize,
        Color textColor)
    {
        GameObject panel = CreatePanel(
            parent, name, anchorMin, anchorMax, anchoredPos, sizeDelta,
            panelSprite, new Color(0.05f, 0.08f, 0.15f, 0.78f)
        );
        return CreateText(
            panel.transform, name + "_Text", font, initialText, fontSize,
            textColor, Vector2.zero, new Vector2(sizeDelta.x - 24f, sizeDelta.y - 10f)
        );
    }

    private static GameObject CreatePanel(
        Transform parent,
        string name,
        Vector2 anchorMin,
        Vector2 anchorMax,
        Vector2 anchoredPos,
        Vector2 sizeDelta,
        Sprite sprite,
        Color color)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(parent, false);
        RectTransform rt = obj.AddComponent<RectTransform>();
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = anchoredPos;
        rt.sizeDelta = sizeDelta;

        Image img = obj.AddComponent<Image>();
        if (sprite != null)
        {
            img.sprite = sprite;
            img.type = Image.Type.Sliced;
        }
        img.color = color;
        return obj;
    }

    private static Text CreateText(
        Transform parent,
        string name,
        Font font,
        string content,
        int fontSize,
        Color color,
        Vector2 anchoredPos,
        Vector2 sizeDelta)
    {
        Text txt = CreateRawText(parent, name, font, content, fontSize, color, anchoredPos, sizeDelta);
        Shadow shadow = txt.gameObject.AddComponent<Shadow>();
        shadow.effectColor = new Color(0f, 0f, 0f, 0.85f);
        shadow.effectDistance = new Vector2(2f, -2f);
        return txt;
    }

    private static Text CreateRawText(
        Transform parent,
        string name,
        Font font,
        string content,
        int fontSize,
        Color color,
        Vector2 anchoredPos,
        Vector2 sizeDelta)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(parent, false);
        RectTransform rt = obj.AddComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = anchoredPos;
        rt.sizeDelta = sizeDelta;

        Text txt = obj.AddComponent<Text>();
        txt.font = font;
        txt.text = content;
        txt.fontSize = fontSize;
        txt.fontStyle = FontStyle.Bold;
        txt.color = color;
        txt.alignment = TextAnchor.MiddleCenter;
        txt.horizontalOverflow = HorizontalWrapMode.Wrap;
        txt.verticalOverflow = VerticalWrapMode.Overflow;
        return txt;
    }

    private static void AddOutline(GameObject obj, Color color, Vector2 distance)
    {
        Outline outline = obj.AddComponent<Outline>();
        outline.effectColor = color;
        outline.effectDistance = distance;
    }

    private static void StretchFull(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }

    private static void EnsureLoseTrigger2D()
    {
        GameObject loseObj = GameObject.Find("loseTrigger");
        if (loseObj == null)
        {
            loseObj = new GameObject("loseTrigger");
        }

        // El proyecto original tenia BoxCollider 3D con IsTrigger=0; lo reemplazamos por BoxCollider2D Trigger
        foreach (Collider col3d in loseObj.GetComponents<Collider>())
        {
            Object.DestroyImmediate(col3d);
        }

        loseObj.transform.position = new Vector3(0f, -5.65f, 0f);
        loseObj.transform.localScale = Vector3.one;

        BoxCollider2D col2d = loseObj.GetComponent<BoxCollider2D>();
        if (col2d == null)
        {
            col2d = loseObj.AddComponent<BoxCollider2D>();
        }
        col2d.isTrigger = true;
        col2d.offset = Vector2.zero;
        col2d.size = new Vector2(24f, 1.8f);

        EditorUtility.SetDirty(loseObj);
    }

    private static void EnsureEventSystem()
    {
        if (Object.FindFirstObjectByType<EventSystem>() != null)
            return;

        GameObject es = new GameObject("EventSystem");
        es.AddComponent<EventSystem>();
        es.AddComponent<StandaloneInputModule>();
    }

    private static Sprite LoadSprite(string path)
    {
        Sprite s = AssetDatabase.LoadAssetAtPath<Sprite>(path);
        if (s != null)
            return s;

        Object[] allAssets = AssetDatabase.LoadAllAssetsAtPath(path);
        return allAssets.OfType<Sprite>().FirstOrDefault();
    }

    private static Font LoadBuiltinFont()
    {
        Font f = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (f == null)
            f = Resources.GetBuiltinResource<Font>("Arial.ttf");
        return f;
    }
}
