using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// One-shot project setup. Run via menu: Sky Rangers → Setup Project
/// Creates all BirdData assets, LevelData assets, prefabs, and scenes
/// with Inspector references pre-wired.
/// </summary>
public static class SkyRangersSetup
{
    const string PrefabsPath = "Assets/Prefabs";
    const string BirdsPath   = "Assets/Data/Birds";
    const string LevelsPath  = "Assets/Data/Levels";
    const string ScenesPath  = "Assets/Scenes";

    // ─── Entry Point ─────────────────────────────────────────────────────────

    [MenuItem("Sky Rangers/Setup Project")]
    public static void SetupProject()
    {
        EnsureFolders();

        var (eagle, hummingbird, owl) = CreateBirdAssets();
        var level1 = CreateLevelAssets();
        var prefabs = CreatePrefabs();

        WireProjectileToPrefabs(prefabs);

        CreateOpeningScene();
        CreateBirdSelectionScene(eagle, hummingbird, owl, prefabs.birdButton);
        CreateLevelSelectScene(new[] { level1 }, prefabs.levelButton);
        CreateGameplayScene(prefabs);

        RegisterBuildSettings();

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log("[Sky Rangers] Setup complete! Open Assets/Scenes/OpeningScreen.unity to start.");
    }

    // ─── Folders ─────────────────────────────────────────────────────────────

    static void EnsureFolders()
    {
        string[] paths =
        {
            "Assets/Scripts", "Assets/Editor",
            "Assets/Tests/EditMode", "Assets/Tests/PlayMode",
            "Assets/Data/Birds", "Assets/Data/Levels",
            "Assets/Scenes", "Assets/Prefabs", "Assets/Sprites"
        };
        foreach (var path in paths)
            Directory.CreateDirectory(path);
    }

    // ─── Bird Data Assets ─────────────────────────────────────────────────────

    static (BirdData eagle, BirdData hummingbird, BirdData owl) CreateBirdAssets()
    {
        var eagle = CreateBird("Eagle",
            maxHP: 150, speed: 5f, damage: 20f, fireRate: 0.5f, fireRateMult: 1f,
            slowRadius: 3f, slowMult: 0.7f);

        var hummingbird = CreateBird("Hummingbird",
            maxHP: 80, speed: 7.5f, damage: 12f, fireRate: 0.25f, fireRateMult: 2f);

        var owl = CreateBird("Owl",
            maxHP: 100, speed: 5f, damage: 15f, fireRate: 0.5f, fireRateMult: 1f,
            detectionRangeMult: 0.5f);

        return (eagle, hummingbird, owl);
    }

    static BirdData CreateBird(string name, int maxHP, float speed, float damage,
        float fireRate, float fireRateMult,
        float detectionRangeMult = 1f, float slowRadius = 0f, float slowMult = 1f)
    {
        string path = $"{BirdsPath}/{name}.asset";
        var existing = AssetDatabase.LoadAssetAtPath<BirdData>(path);
        if (existing != null) return existing;

        var bird = ScriptableObject.CreateInstance<BirdData>();
        bird.birdName               = name;
        bird.maxHP                  = maxHP;
        bird.moveSpeed              = speed;
        bird.damagePerShot          = damage;
        bird.fireRate               = fireRate;
        bird.fireRateMultiplier     = fireRateMult;
        bird.detectionRangeMultiplier = detectionRangeMult;
        bird.enemySlowRadius        = slowRadius;
        bird.enemySlowMultiplier    = slowMult;

        AssetDatabase.CreateAsset(bird, path);
        return bird;
    }

    // ─── Level Data Assets ────────────────────────────────────────────────────

    static LevelData CreateLevelAssets()
    {
        return CreateLevel(1, "Tutorial", "Sky Fields", new EnemyWave[]
        {
            new EnemyWave { enemyType = EnemyType.BasicDrone, enemyCount = 3, spawnDelay = 1.5f, waveDelay = 0f },
            new EnemyWave { enemyType = EnemyType.BasicDrone, enemyCount = 5, spawnDelay = 1f,   waveDelay = 3f },
        });
    }

    static LevelData CreateLevel(int index, string levelName, string worldName, EnemyWave[] waves)
    {
        string path = $"{LevelsPath}/Level_{index:D2}_{levelName.Replace(" ", "")}.asset";
        var existing = AssetDatabase.LoadAssetAtPath<LevelData>(path);
        if (existing != null) return existing;

        var level = ScriptableObject.CreateInstance<LevelData>();
        level.levelIndex = index;
        level.levelName  = levelName;
        level.worldName  = worldName;
        level.waves      = waves;

        AssetDatabase.CreateAsset(level, path);
        return level;
    }

    // ─── Prefabs ──────────────────────────────────────────────────────────────

    struct Prefabs
    {
        public GameObject birdButton;
        public GameObject levelButton;
        public GameObject projectile;
        public GameObject[] enemies; // indexed by EnemyType enum
    }

    static Prefabs CreatePrefabs()
    {
        AssetDatabase.SaveAssets(); // flush before creating prefabs

        return new Prefabs
        {
            birdButton  = CreateButtonPrefab("BirdButton", "Eagle"),
            levelButton = CreateButtonPrefab("LevelButton", "1"),
            projectile  = CreateProjectilePrefab(),
            enemies = new[]
            {
                CreateEnemyPrefab("BasicDrone", hp: 30,  speed: 2f, shootInterval: 2.0f, damage: 10f, range: 10f),
                CreateEnemyPrefab("FastDrone",  hp: 20,  speed: 4f, shootInterval: 1.5f, damage: 10f, range: 10f),
                CreateEnemyPrefab("Turret",     hp: 60,  speed: 0f, shootInterval: 1.0f, damage: 10f, range: 10f),
                CreateEnemyPrefab("Boss",       hp: 300, speed: 1.5f, shootInterval: 1.0f, damage: 25f, range: 15f),
            }
        };
    }

    // Wire projectile prefab into each enemy prefab after both are created
    static void WireProjectileToPrefabs(Prefabs prefabs)
    {
        foreach (var enemyPrefab in prefabs.enemies)
        {
            if (enemyPrefab == null) continue;
            string path = AssetDatabase.GetAssetPath(enemyPrefab);

            using (var scope = new PrefabUtility.EditPrefabContentsScope(path))
            {
                var enemy = scope.prefabContentsRoot.GetComponent<EnemyController>();
                if (enemy != null)
                    enemy.projectilePrefab = prefabs.projectile;
            }
        }
    }

    static GameObject CreateButtonPrefab(string name, string defaultLabel)
    {
        string path = $"{PrefabsPath}/{name}.prefab";
        var existing = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if (existing != null) return existing;

        var root = new GameObject(name);
        var rt = root.AddComponent<RectTransform>();
        rt.sizeDelta = new Vector2(180, 60);
        root.AddComponent<Image>();
        root.AddComponent<Button>();

        var textGo = new GameObject("Text");
        textGo.transform.SetParent(root.transform, false);
        var textRt = textGo.AddComponent<RectTransform>();
        textRt.anchorMin = Vector2.zero;
        textRt.anchorMax = Vector2.one;
        textRt.offsetMin = textRt.offsetMax = Vector2.zero;
        var text = textGo.AddComponent<Text>();
        text.text      = defaultLabel;
        text.alignment = TextAnchor.MiddleCenter;
        text.color     = Color.white;
        text.fontSize  = 20;

        var prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
        Object.DestroyImmediate(root);
        return prefab;
    }

    static GameObject CreateProjectilePrefab()
    {
        string path = $"{PrefabsPath}/Projectile.prefab";
        var existing = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if (existing != null) return existing;

        var go = new GameObject("Projectile");
        go.AddComponent<SpriteRenderer>();
        var rb = go.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        var col = go.AddComponent<CircleCollider2D>();
        col.isTrigger = true;
        col.radius = 0.1f;
        go.AddComponent<ProjectileController>();

        var prefab = PrefabUtility.SaveAsPrefabAsset(go, path);
        Object.DestroyImmediate(go);
        return prefab;
    }

    static GameObject CreateEnemyPrefab(string name, int hp, float speed,
        float shootInterval, float damage, float range)
    {
        string path = $"{PrefabsPath}/{name}.prefab";
        var existing = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if (existing != null) return existing;

        var go = new GameObject(name);
        go.tag = "Enemy";
        go.AddComponent<SpriteRenderer>();
        var rb = go.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        go.AddComponent<CircleCollider2D>();

        var enemy = go.AddComponent<EnemyController>();
        enemy.maxHP          = hp;
        enemy.moveSpeed      = speed;
        enemy.shootInterval  = shootInterval;
        enemy.damage         = damage;
        enemy.detectionRange = range;
        // projectilePrefab wired separately in WireProjectileToPrefabs()

        var prefab = PrefabUtility.SaveAsPrefabAsset(go, path);
        Object.DestroyImmediate(go);
        return prefab;
    }

    // ─── Scene: OpeningScreen ─────────────────────────────────────────────────

    static void CreateOpeningScene()
    {
        string path = $"{ScenesPath}/OpeningScreen.unity";
        if (File.Exists(path)) return;

        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        MakeCamera("Main Camera", new Color(0.1f, 0.4f, 0.8f));

        var canvas = MakeCanvas("Canvas");
        MakeLabel(canvas.transform, "TitleText", "SKY RANGERS", new Vector2(0, 80), new Vector2(400, 80), 40);

        var btnGo = new GameObject("StartButton");
        btnGo.transform.SetParent(canvas.transform, false);
        var btnRt = btnGo.AddComponent<RectTransform>();
        btnRt.anchoredPosition = new Vector2(0, -40);
        btnRt.sizeDelta = new Vector2(220, 65);
        btnGo.AddComponent<Image>();
        var btn = btnGo.AddComponent<Button>();
        MakeLabel(btnGo.transform, "Text", "PLAY", Vector2.zero, Vector2.zero, fullStretch: true);

        var mgr = new GameObject("OpeningScreenManager");
        var os = mgr.AddComponent<OpeningScreen>();
        os.startButton = btn;

        EditorSceneManager.SaveScene(scene, path);
    }

    // ─── Scene: BirdSelectionScene ────────────────────────────────────────────

    static void CreateBirdSelectionScene(BirdData eagle, BirdData hummingbird,
        BirdData owl, GameObject birdButtonPrefab)
    {
        string path = $"{ScenesPath}/BirdSelectionScene.unity";
        if (File.Exists(path)) return;

        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        MakeCamera("Main Camera", new Color(0.1f, 0.4f, 0.8f));

        var canvas = MakeCanvas("Canvas");
        MakeLabel(canvas.transform, "TitleText", "SELECT YOUR BIRD",
            new Vector2(0, 160), new Vector2(500, 70), 36);

        var container = new GameObject("BirdButtonContainer");
        container.transform.SetParent(canvas.transform, false);
        var crt = container.AddComponent<RectTransform>();
        crt.anchoredPosition = Vector2.zero;
        crt.sizeDelta = new Vector2(620, 100);
        var hlg = container.AddComponent<HorizontalLayoutGroup>();
        hlg.spacing = 20f;
        hlg.childAlignment = TextAnchor.MiddleCenter;
        hlg.childForceExpandWidth = false;
        hlg.childForceExpandHeight = false;

        var mgr = new GameObject("BirdSelectionManager");
        var bs = mgr.AddComponent<BirdSelection>();
        bs.availableBirds         = new[] { eagle, hummingbird, owl };
        bs.birdButtonPrefab       = birdButtonPrefab;
        bs.birdSelectionContainer = crt;

        EditorSceneManager.SaveScene(scene, path);
    }

    // ─── Scene: LevelSelectScene ──────────────────────────────────────────────

    static void CreateLevelSelectScene(LevelData[] levels, GameObject levelButtonPrefab)
    {
        string path = $"{ScenesPath}/LevelSelectScene.unity";
        if (File.Exists(path)) return;

        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        MakeCamera("Main Camera", new Color(0.05f, 0.2f, 0.5f));

        var canvas = MakeCanvas("Canvas");
        MakeLabel(canvas.transform, "TitleText", "SELECT LEVEL",
            new Vector2(0, 200), new Vector2(400, 60), 36);

        var grid = new GameObject("LevelGrid");
        grid.transform.SetParent(canvas.transform, false);
        var grt = grid.AddComponent<RectTransform>();
        grt.anchoredPosition = Vector2.zero;
        grt.sizeDelta = new Vector2(600, 400);
        var glg = grid.AddComponent<GridLayoutGroup>();
        glg.cellSize      = new Vector2(100, 80);
        glg.spacing       = new Vector2(10, 10);
        glg.childAlignment = TextAnchor.MiddleCenter;

        var mgr = new GameObject("LevelSelectManager");
        var ls = mgr.AddComponent<LevelSelect>();
        ls.allLevels         = levels;
        ls.levelButtonPrefab = levelButtonPrefab;
        ls.levelGrid         = grt;

        EditorSceneManager.SaveScene(scene, path);
    }

    // ─── Scene: GameplayScene ─────────────────────────────────────────────────

    static void CreateGameplayScene(Prefabs prefabs)
    {
        string path = $"{ScenesPath}/GameplayScene.unity";
        if (File.Exists(path)) return;

        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        // Camera (child of player for simple follow)
        var camGo = new GameObject("Main Camera");
        camGo.tag = "MainCamera";
        var cam = camGo.AddComponent<Camera>();
        cam.orthographic     = true;
        cam.orthographicSize = 6f;
        cam.clearFlags       = CameraClearFlags.SolidColor;
        cam.backgroundColor  = new Color(0.05f, 0.2f, 0.5f);
        cam.transform.position = new Vector3(0, 0, -10);

        // Player
        var playerGo = new GameObject("Player");
        playerGo.tag = "Player";
        playerGo.AddComponent<SpriteRenderer>();
        var prb = playerGo.AddComponent<Rigidbody2D>();
        prb.gravityScale = 0f;
        prb.constraints  = RigidbodyConstraints2D.FreezeRotation;
        playerGo.AddComponent<CircleCollider2D>();
        var playerCtrl = playerGo.AddComponent<PlayerController>();
        playerCtrl.projectilePrefab = prefabs.projectile;

        camGo.transform.SetParent(playerGo.transform, false);
        camGo.transform.localPosition = new Vector3(0, 0, -10);

        // Spawn points at four corners
        var spawnParent = new GameObject("SpawnPoints");
        var corners = new Vector2[] {
            new Vector2(-9, 6), new Vector2(9, 6),
            new Vector2(-9, -6), new Vector2(9, -6)
        };
        var spawnPoints = new Transform[4];
        for (int i = 0; i < 4; i++)
        {
            var sp = new GameObject($"SpawnPoint_{i + 1}");
            sp.transform.SetParent(spawnParent.transform, false);
            sp.transform.position = corners[i];
            spawnPoints[i] = sp.transform;
        }

        // LevelManager
        var lmGo = new GameObject("LevelManager");
        var lm = lmGo.AddComponent<LevelManager>();
        lm.enemyPrefabs = prefabs.enemies;
        lm.spawnPoints  = spawnPoints;

        // UI Canvas
        var canvas = MakeCanvas("UICanvas");

        // HP Bar (top-left)
        var hpBarGo = new GameObject("HPBar");
        hpBarGo.transform.SetParent(canvas.transform, false);
        var hbRt = hpBarGo.AddComponent<RectTransform>();
        hbRt.anchorMin       = new Vector2(0, 1);
        hbRt.anchorMax       = new Vector2(0, 1);
        hbRt.pivot           = new Vector2(0, 1);
        hbRt.anchoredPosition = new Vector2(20, -20);
        hbRt.sizeDelta       = new Vector2(220, 22);
        var hpSlider = hpBarGo.AddComponent<Slider>();
        hpSlider.value = 1f;

        var hpTextGo = MakeLabel(canvas.transform, "HPText", "150 / 150",
            new Vector2(250, -31), new Vector2(140, 28));
        var hpText = hpTextGo.GetComponent<Text>();
        hpText.alignment = TextAnchor.MiddleLeft;

        // Win Panel
        var winPanel = MakePanel(canvas.transform, "WinPanel", new Color(0f, 0.6f, 0.1f, 0.9f));
        MakeLabel(winPanel.transform, "WinText", "MISSION COMPLETE",
            new Vector2(0, 100), new Vector2(340, 60), 30);
        var starsTextGo = MakeLabel(winPanel.transform, "StarsText", "* * *",
            new Vector2(0, 20), new Vector2(300, 70), 48);
        var starsText = starsTextGo.GetComponent<Text>();
        var nextLevelBtn    = MakePanelButton(winPanel.transform, "NextLevelButton",    "NEXT LEVEL",    new Vector2(0, -60));
        var levelSelectBtn1 = MakePanelButton(winPanel.transform, "LevelSelectButton",  "LEVEL SELECT",  new Vector2(0, -125));
        winPanel.SetActive(false);

        // Fail Panel
        var failPanel = MakePanel(canvas.transform, "FailPanel", new Color(0.75f, 0.05f, 0.05f, 0.9f));
        MakeLabel(failPanel.transform, "FailText", "MISSION FAILED",
            new Vector2(0, 80), new Vector2(340, 60), 30);
        var retryBtn        = MakePanelButton(failPanel.transform, "RetryButton",           "RETRY",        new Vector2(0, -20));
        var levelSelectBtn2 = MakePanelButton(failPanel.transform, "FailLevelSelectButton", "LEVEL SELECT", new Vector2(0, -85));
        failPanel.SetActive(false);

        // Joystick (bottom-left)
        var jGo = new GameObject("Joystick");
        jGo.transform.SetParent(canvas.transform, false);
        var jRt = jGo.AddComponent<RectTransform>();
        jRt.anchorMin       = new Vector2(0, 0);
        jRt.anchorMax       = new Vector2(0, 0);
        jRt.pivot           = new Vector2(0, 0);
        jRt.anchoredPosition = new Vector2(60, 60);
        jRt.sizeDelta       = new Vector2(150, 150);
        jGo.AddComponent<Image>().color = new Color(1, 1, 1, 0.25f);
        var joystick = jGo.AddComponent<Joystick>();

        // Wire joystick to player
        playerCtrl.joystick = joystick;

        // UIManager — wire all references
        var uiGo = new GameObject("UIManager");
        var ui = uiGo.AddComponent<UIManager>();
        ui.hpBar              = hpSlider;
        ui.hpText             = hpText;
        ui.winPanel           = winPanel;
        ui.starsText          = starsText;
        ui.nextLevelButton    = nextLevelBtn;
        ui.levelSelectButton  = levelSelectBtn1;
        ui.failPanel          = failPanel;
        ui.retryButton        = retryBtn;
        ui.failLevelSelectButton = levelSelectBtn2;

        EditorSceneManager.SaveScene(scene, path);
    }

    // ─── Build Settings ───────────────────────────────────────────────────────

    static void RegisterBuildSettings()
    {
        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene($"{ScenesPath}/OpeningScreen.unity",      true),
            new EditorBuildSettingsScene($"{ScenesPath}/BirdSelectionScene.unity", true),
            new EditorBuildSettingsScene($"{ScenesPath}/LevelSelectScene.unity",   true),
            new EditorBuildSettingsScene($"{ScenesPath}/GameplayScene.unity",      true),
        };
    }

    // ─── UI Helpers ───────────────────────────────────────────────────────────

    static GameObject MakeCanvas(string name)
    {
        var go = new GameObject(name);
        var c = go.AddComponent<Canvas>();
        c.renderMode = RenderMode.ScreenSpaceOverlay;
        var cs = go.AddComponent<CanvasScaler>();
        cs.uiScaleMode         = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        cs.referenceResolution = new Vector2(1080, 1920); // portrait mobile
        go.AddComponent<GraphicRaycaster>();
        return go;
    }

    static void MakeCamera(string name, Color bgColor)
    {
        var go = new GameObject(name);
        go.tag = "MainCamera";
        var cam = go.AddComponent<Camera>();
        cam.orthographic    = true;
        cam.clearFlags      = CameraClearFlags.SolidColor;
        cam.backgroundColor = bgColor;
    }

    static GameObject MakeLabel(Transform parent, string name, string text,
        Vector2 pos, Vector2 size, int fontSize = 24, bool fullStretch = false)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        var rt = go.AddComponent<RectTransform>();
        if (fullStretch)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = rt.offsetMax = Vector2.zero;
        }
        else
        {
            rt.anchoredPosition = pos;
            rt.sizeDelta        = size;
        }
        var t = go.AddComponent<Text>();
        t.text      = text;
        t.alignment = TextAnchor.MiddleCenter;
        t.color     = Color.white;
        t.fontSize  = fontSize;
        return go;
    }

    static GameObject MakePanel(Transform parent, string name, Color color)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        var rt = go.AddComponent<RectTransform>();
        rt.anchorMin       = new Vector2(0.5f, 0.5f);
        rt.anchorMax       = new Vector2(0.5f, 0.5f);
        rt.pivot           = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = Vector2.zero;
        rt.sizeDelta       = new Vector2(420, 360);
        go.AddComponent<Image>().color = color;
        return go;
    }

    static Button MakePanelButton(Transform parent, string name, string label, Vector2 pos)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        var rt = go.AddComponent<RectTransform>();
        rt.anchoredPosition = pos;
        rt.sizeDelta        = new Vector2(240, 58);
        go.AddComponent<Image>();
        var btn = go.AddComponent<Button>();
        MakeLabel(go.transform, "Text", label, Vector2.zero, Vector2.zero, fullStretch: true);
        return btn;
    }
}
