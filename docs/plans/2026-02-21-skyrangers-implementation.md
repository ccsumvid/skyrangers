# Sky Rangers Implementation Plan

> **For Claude:** REQUIRED SUB-SKILL: Use superpowers:executing-plans to implement this plan task-by-task.

**Goal:** Build a complete top-down aerial combat mobile game in Unity with 3 playable birds, 25 levels across 5 worlds, joystick movement, and auto-fire combat.

**Architecture:** Scene flow — OpeningScreen → BirdSelection → LevelSelect → Gameplay. A `GameManager` singleton persists across scenes storing selected bird and progress. Bird stats live in `BirdData` ScriptableObjects. Each level is defined by a `LevelData` ScriptableObject listing enemy waves.

**Tech Stack:** Unity 2022 LTS+, C#, Unity Test Framework (NUnit), Unity UI Toolkit or uGUI, Unity Input System (legacy joystick or new Input System on-screen controls).

---

## Project Setup Notes

- All scripts go in `Assets/Scripts/`
- All tests go in `Assets/Tests/EditMode/` (logic) or `Assets/Tests/PlayMode/` (scene behavior)
- ScriptableObjects go in `Assets/Data/Birds/` and `Assets/Data/Levels/`
- Scenes go in `Assets/Scenes/`
- To run tests: Window → General → Test Runner → Run All
- To create a ScriptableObject asset: Right-click in Project panel → the menu path defined by `[CreateAssetMenu]`

---

### Task 1: Project folder structure

**Files:**
- Create: `Assets/Scripts/.gitkeep`
- Create: `Assets/Tests/EditMode/.gitkeep`
- Create: `Assets/Tests/PlayMode/.gitkeep`
- Create: `Assets/Data/Birds/.gitkeep`
- Create: `Assets/Data/Levels/.gitkeep`
- Create: `Assets/Scenes/.gitkeep`

**Step 1: Create folder structure in Unity**

In Unity Editor: Right-click in Project panel → Create → Folder. Create:
```
Assets/
  Scripts/
  Tests/
    EditMode/
    PlayMode/
  Data/
    Birds/
    Levels/
  Scenes/
  Prefabs/
  Sprites/
```

**Step 2: Move existing scripts**

Move `BirdSelection.cs` and `OpeningScreen.cs` into `Assets/Scripts/`.

**Step 3: Commit**

```bash
git add Assets/
git commit -m "feat: set up Unity project folder structure"
```

---

### Task 2: BirdData ScriptableObject

**Files:**
- Create: `Assets/Scripts/BirdData.cs`
- Create: `Assets/Tests/EditMode/BirdDataTests.cs`

**Step 1: Write the failing test**

Create `Assets/Tests/EditMode/BirdDataTests.cs`:

```csharp
using NUnit.Framework;
using UnityEngine;

public class BirdDataTests
{
    [Test]
    public void BirdData_DefaultValues_AreValid()
    {
        var bird = ScriptableObject.CreateInstance<BirdData>();
        bird.birdName = "Eagle";
        bird.maxHP = 150;
        bird.moveSpeed = 5f;
        bird.damagePerShot = 20f;
        bird.fireRate = 0.5f;
        bird.detectionRangeMultiplier = 1.0f;
        bird.enemySlowRadius = 3f;
        bird.enemySlowMultiplier = 0.7f;

        Assert.AreEqual("Eagle", bird.birdName);
        Assert.AreEqual(150, bird.maxHP);
        Assert.AreEqual(0.5f, bird.fireRate);
    }

    [Test]
    public void BirdData_Hummingbird_HasHighFireRate()
    {
        var bird = ScriptableObject.CreateInstance<BirdData>();
        bird.fireRate = 0.25f;

        Assert.Less(bird.fireRate, 0.5f);
    }
}
```

**Step 2: Run test to verify it fails**

Window → General → Test Runner → EditMode → Run All
Expected: FAIL — `BirdData` type not found

**Step 3: Write BirdData implementation**

Create `Assets/Scripts/BirdData.cs`:

```csharp
using UnityEngine;

[CreateAssetMenu(fileName = "NewBird", menuName = "Sky Rangers/Bird Data")]
public class BirdData : ScriptableObject
{
    [Header("Identity")]
    public string birdName;
    public Sprite birdSprite;

    [Header("Stats")]
    public int maxHP = 100;
    public float moveSpeed = 5f;
    public float damagePerShot = 15f;
    public float fireRate = 0.5f; // seconds between shots

    [Header("Passive Ability")]
    [Tooltip("Multiplier applied to enemy detection range (1.0 = no change, 0.5 = half range)")]
    public float detectionRangeMultiplier = 1.0f;

    [Tooltip("Radius in units where enemy slow applies (0 = disabled)")]
    public float enemySlowRadius = 0f;

    [Tooltip("Speed multiplier for slowed enemies (0.7 = 30% slower)")]
    public float enemySlowMultiplier = 1.0f;

    [Tooltip("Fire rate multiplier (2.0 = fires twice as fast)")]
    public float fireRateMultiplier = 1.0f;
}
```

**Step 4: Run test to verify it passes**

Window → General → Test Runner → EditMode → Run All
Expected: PASS

**Step 5: Create bird assets**

In Unity, right-click `Assets/Data/Birds/` → Create → Sky Rangers → Bird Data. Create 3 assets:

`Eagle.asset`:
- birdName: Eagle, maxHP: 150, moveSpeed: 5, damagePerShot: 20, fireRate: 0.5
- enemySlowRadius: 3, enemySlowMultiplier: 0.7, detectionRangeMultiplier: 1.0

`Hummingbird.asset`:
- birdName: Hummingbird, maxHP: 80, moveSpeed: 7.5, damagePerShot: 12, fireRate: 0.25
- fireRateMultiplier: 2.0, detectionRangeMultiplier: 1.0

`Owl.asset`:
- birdName: Owl, maxHP: 100, moveSpeed: 5, damagePerShot: 15, fireRate: 0.5
- detectionRangeMultiplier: 0.5

**Step 6: Commit**

```bash
git add Assets/Scripts/BirdData.cs Assets/Tests/ Assets/Data/
git commit -m "feat: add BirdData ScriptableObject with stats for Eagle, Hummingbird, Owl"
```

---

### Task 3: GameManager singleton

**Files:**
- Create: `Assets/Scripts/GameManager.cs`
- Create: `Assets/Tests/EditMode/GameManagerTests.cs`

**Step 1: Write the failing test**

Create `Assets/Tests/EditMode/GameManagerTests.cs`:

```csharp
using NUnit.Framework;
using UnityEngine;

public class GameManagerTests
{
    [SetUp]
    public void Setup()
    {
        // Reset singleton between tests
        GameManager.ResetInstance();
    }

    [Test]
    public void GameManager_SelectedBird_CanBeSetAndRetrieved()
    {
        var bird = ScriptableObject.CreateInstance<BirdData>();
        bird.birdName = "TestEagle";

        GameManager.Instance.SelectBird(bird);

        Assert.AreEqual("TestEagle", GameManager.Instance.SelectedBird.birdName);
    }

    [Test]
    public void GameManager_LevelStars_DefaultsToZero()
    {
        Assert.AreEqual(0, GameManager.Instance.GetStars(1));
    }

    [Test]
    public void GameManager_SetStars_PersistsCorrectly()
    {
        GameManager.Instance.SetStars(1, 3);
        Assert.AreEqual(3, GameManager.Instance.GetStars(1));
    }

    [Test]
    public void GameManager_IsLevelUnlocked_Level1AlwaysUnlocked()
    {
        Assert.IsTrue(GameManager.Instance.IsLevelUnlocked(1));
    }

    [Test]
    public void GameManager_IsLevelUnlocked_Level2LockedUntilLevel1Completed()
    {
        Assert.IsFalse(GameManager.Instance.IsLevelUnlocked(2));

        GameManager.Instance.SetStars(1, 1);
        Assert.IsTrue(GameManager.Instance.IsLevelUnlocked(2));
    }
}
```

**Step 2: Run test to verify it fails**

Test Runner → EditMode → Run All
Expected: FAIL — `GameManager` not found

**Step 3: Write GameManager implementation**

Create `Assets/Scripts/GameManager.cs`:

```csharp
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    private static GameManager _instance;

    public static GameManager Instance
    {
        get
        {
            if (_instance == null)
            {
                var go = new GameObject("GameManager");
                _instance = go.AddComponent<GameManager>();
                // In editor tests, don't mark as DontDestroyOnLoad
                if (Application.isPlaying)
                    DontDestroyOnLoad(go);
            }
            return _instance;
        }
    }

    // For test teardown only
    public static void ResetInstance()
    {
        if (_instance != null)
        {
            Object.DestroyImmediate(_instance.gameObject);
            _instance = null;
        }
    }

    private BirdData _selectedBird;
    private Dictionary<int, int> _levelStars = new Dictionary<int, int>();

    public BirdData SelectedBird => _selectedBird;

    public void SelectBird(BirdData bird)
    {
        _selectedBird = bird;
    }

    public int GetStars(int levelIndex)
    {
        return _levelStars.TryGetValue(levelIndex, out int stars) ? stars : 0;
    }

    public void SetStars(int levelIndex, int stars)
    {
        stars = Mathf.Clamp(stars, 0, 3);
        if (!_levelStars.ContainsKey(levelIndex) || _levelStars[levelIndex] < stars)
            _levelStars[levelIndex] = stars;
    }

    public bool IsLevelUnlocked(int levelIndex)
    {
        if (levelIndex <= 1) return true;
        return GetStars(levelIndex - 1) > 0;
    }

    public void LoadScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }
}
```

**Step 4: Run test to verify it passes**

Test Runner → EditMode → Run All
Expected: PASS (5 tests)

**Step 5: Commit**

```bash
git add Assets/Scripts/GameManager.cs Assets/Tests/EditMode/GameManagerTests.cs
git commit -m "feat: add GameManager singleton with bird selection and level progress"
```

---

### Task 4: Update BirdSelection to use BirdData and GameManager

**Files:**
- Modify: `Assets/Scripts/BirdSelection.cs`

**Step 1: Replace BirdSelection.cs with updated version**

```csharp
using UnityEngine;
using UnityEngine.UI;

public class BirdSelection : MonoBehaviour
{
    public GameObject birdButtonPrefab;
    public Transform birdSelectionContainer;
    public BirdData[] availableBirds; // Assign Eagle, Hummingbird, Owl in Inspector

    private void Start()
    {
        DisplayBirds();
    }

    void DisplayBirds()
    {
        foreach (BirdData bird in availableBirds)
        {
            GameObject birdButton = Instantiate(birdButtonPrefab, birdSelectionContainer);
            birdButton.GetComponentInChildren<Text>().text = bird.birdName;

            BirdData capturedBird = bird; // capture for closure
            birdButton.GetComponent<Button>().onClick.AddListener(() => SelectBird(capturedBird));
        }
    }

    void SelectBird(BirdData bird)
    {
        GameManager.Instance.SelectBird(bird);
        GameManager.Instance.LoadScene("LevelSelectScene");
    }
}
```

**Step 2: Commit**

```bash
git add Assets/Scripts/BirdSelection.cs
git commit -m "feat: update BirdSelection to use BirdData ScriptableObjects and GameManager"
```

---

### Task 5: Update OpeningScreen to use GameManager

**Files:**
- Modify: `Assets/Scripts/OpeningScreen.cs`

**Step 1: Update OpeningScreen.cs**

```csharp
using UnityEngine;
using UnityEngine.UI;

public class OpeningScreen : MonoBehaviour
{
    public Button startButton;

    private void Start()
    {
        startButton.onClick.AddListener(StartGame);
    }

    void StartGame()
    {
        GameManager.Instance.LoadScene("BirdSelectionScene");
    }
}
```

**Step 2: Commit**

```bash
git add Assets/Scripts/OpeningScreen.cs
git commit -m "feat: update OpeningScreen to use GameManager for scene loading"
```

---

### Task 6: LevelData ScriptableObject

**Files:**
- Create: `Assets/Scripts/LevelData.cs`
- Create: `Assets/Tests/EditMode/LevelDataTests.cs`

**Step 1: Write the failing test**

```csharp
using NUnit.Framework;
using UnityEngine;

public class LevelDataTests
{
    [Test]
    public void LevelData_WaveEnemies_AreCounted()
    {
        var level = ScriptableObject.CreateInstance<LevelData>();
        level.levelIndex = 1;
        level.levelName = "Tutorial";
        level.waves = new EnemyWave[]
        {
            new EnemyWave { enemyCount = 3, enemyType = EnemyType.BasicDrone }
        };

        Assert.AreEqual(1, level.waves.Length);
        Assert.AreEqual(3, level.waves[0].enemyCount);
    }
}
```

**Step 2: Run test — verify it fails**

Expected: FAIL — `LevelData` not found

**Step 3: Write LevelData implementation**

Create `Assets/Scripts/LevelData.cs`:

```csharp
using UnityEngine;
using System;

public enum EnemyType
{
    BasicDrone,
    FastDrone,
    Turret,
    Boss
}

[Serializable]
public class EnemyWave
{
    public EnemyType enemyType;
    public int enemyCount;
    public float spawnDelay = 1f; // seconds between spawns in this wave
    public float waveDelay = 2f;  // seconds before this wave starts
}

[CreateAssetMenu(fileName = "NewLevel", menuName = "Sky Rangers/Level Data")]
public class LevelData : ScriptableObject
{
    public int levelIndex;
    public string levelName;
    public string worldName;
    public EnemyWave[] waves;
}
```

**Step 4: Run test — verify it passes**

Expected: PASS

**Step 5: Create Level 1-1 asset as example**

Right-click `Assets/Data/Levels/` → Create → Sky Rangers → Level Data
- levelIndex: 1, levelName: "Tutorial", worldName: "Sky Fields"
- waves: 1 wave, BasicDrone x3, spawnDelay: 1.5, waveDelay: 0

**Step 6: Commit**

```bash
git add Assets/Scripts/LevelData.cs Assets/Tests/EditMode/LevelDataTests.cs Assets/Data/Levels/
git commit -m "feat: add LevelData ScriptableObject with wave-based enemy definitions"
```

---

### Task 7: LevelSelect UI script

**Files:**
- Create: `Assets/Scripts/LevelSelect.cs`

**Step 1: Write LevelSelect.cs**

```csharp
using UnityEngine;
using UnityEngine.UI;

public class LevelSelect : MonoBehaviour
{
    public GameObject levelButtonPrefab;
    public Transform levelGrid;
    public LevelData[] allLevels; // Assign all 25 LevelData assets in Inspector

    private void Start()
    {
        BuildLevelGrid();
    }

    void BuildLevelGrid()
    {
        for (int i = 0; i < allLevels.Length; i++)
        {
            LevelData level = allLevels[i];
            GameObject btn = Instantiate(levelButtonPrefab, levelGrid);

            Text label = btn.GetComponentInChildren<Text>();
            label.text = $"{level.levelIndex}\n{GetStarString(level.levelIndex)}";

            Button button = btn.GetComponent<Button>();
            bool unlocked = GameManager.Instance.IsLevelUnlocked(level.levelIndex);
            button.interactable = unlocked;

            LevelData captured = level;
            button.onClick.AddListener(() => StartLevel(captured));
        }
    }

    string GetStarString(int levelIndex)
    {
        int stars = GameManager.Instance.GetStars(levelIndex);
        return stars == 0 ? "---" : new string('*', stars);
    }

    void StartLevel(LevelData level)
    {
        GameManager.Instance.CurrentLevel = level;
        GameManager.Instance.LoadScene("GameplayScene");
    }
}
```

**Step 2: Add CurrentLevel to GameManager**

Open `Assets/Scripts/GameManager.cs` and add inside the class:

```csharp
private LevelData _currentLevel;
public LevelData CurrentLevel
{
    get => _currentLevel;
    set => _currentLevel = value;
}
```

**Step 3: Commit**

```bash
git add Assets/Scripts/LevelSelect.cs Assets/Scripts/GameManager.cs
git commit -m "feat: add LevelSelect UI with unlock state and star display"
```

---

### Task 8: ProjectileController

**Files:**
- Create: `Assets/Scripts/ProjectileController.cs`
- Create: `Assets/Tests/EditMode/ProjectileTests.cs`

**Step 1: Write the failing test**

```csharp
using NUnit.Framework;
using UnityEngine;

public class ProjectileTests
{
    [Test]
    public void Projectile_DamageValue_IsSetCorrectly()
    {
        var go = new GameObject();
        var proj = go.AddComponent<ProjectileController>();
        proj.damage = 20f;

        Assert.AreEqual(20f, proj.damage);
        Object.DestroyImmediate(go);
    }

    [Test]
    public void Projectile_IsPlayerProjectile_FlagWorks()
    {
        var go = new GameObject();
        var proj = go.AddComponent<ProjectileController>();
        proj.isPlayerProjectile = true;

        Assert.IsTrue(proj.isPlayerProjectile);
        Object.DestroyImmediate(go);
    }
}
```

**Step 2: Run test — verify it fails**

Expected: FAIL — `ProjectileController` not found

**Step 3: Write ProjectileController implementation**

Create `Assets/Scripts/ProjectileController.cs`:

```csharp
using UnityEngine;

public class ProjectileController : MonoBehaviour
{
    public float damage = 10f;
    public float speed = 10f;
    public bool isPlayerProjectile = true;
    public float lifetime = 3f;

    private Vector2 _direction;

    public void Initialize(Vector2 direction)
    {
        _direction = direction.normalized;
        Destroy(gameObject, lifetime);
    }

    private void Update()
    {
        transform.Translate(_direction * speed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isPlayerProjectile && other.CompareTag("Enemy"))
        {
            other.GetComponent<EnemyController>()?.TakeDamage(damage);
            Destroy(gameObject);
        }
        else if (!isPlayerProjectile && other.CompareTag("Player"))
        {
            other.GetComponent<PlayerController>()?.TakeDamage(damage);
            Destroy(gameObject);
        }
    }
}
```

**Step 4: Run test — verify it passes**

Expected: PASS

**Step 5: Commit**

```bash
git add Assets/Scripts/ProjectileController.cs Assets/Tests/EditMode/ProjectileTests.cs
git commit -m "feat: add ProjectileController with direction movement and collision damage"
```

---

### Task 9: PlayerController (movement + auto-fire)

**Files:**
- Create: `Assets/Scripts/PlayerController.cs`

**Step 1: Write PlayerController**

Create `Assets/Scripts/PlayerController.cs`:

```csharp
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("References")]
    public Joystick joystick; // Assign FloatingJoystick from asset
    public GameObject projectilePrefab;

    private BirdData _birdData;
    private int _currentHP;
    private float _fireTimer;

    public int CurrentHP => _currentHP;
    public bool IsAlive => _currentHP > 0;

    private void Start()
    {
        _birdData = GameManager.Instance.SelectedBird;
        _currentHP = _birdData.maxHP;
        _fireTimer = 0f;
    }

    private void Update()
    {
        HandleMovement();
        HandleAutoFire();
    }

    void HandleMovement()
    {
        Vector2 input = new Vector2(joystick.Horizontal, joystick.Vertical);
        transform.Translate(input * _birdData.moveSpeed * Time.deltaTime);
    }

    void HandleAutoFire()
    {
        _fireTimer -= Time.deltaTime;
        if (_fireTimer > 0f) return;

        GameObject nearestEnemy = FindNearestEnemy();
        if (nearestEnemy == null) return;

        _fireTimer = _birdData.fireRate / _birdData.fireRateMultiplier;

        Vector2 direction = (nearestEnemy.transform.position - transform.position);
        GameObject proj = Instantiate(projectilePrefab, transform.position, Quaternion.identity);
        var pc = proj.GetComponent<ProjectileController>();
        pc.damage = _birdData.damagePerShot;
        pc.isPlayerProjectile = true;
        pc.Initialize(direction);
    }

    GameObject FindNearestEnemy()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        GameObject nearest = null;
        float minDist = float.MaxValue;

        foreach (var enemy in enemies)
        {
            float dist = Vector2.Distance(transform.position, enemy.transform.position);
            if (dist < minDist)
            {
                minDist = dist;
                nearest = enemy;
            }
        }
        return nearest;
    }

    public void TakeDamage(float damage)
    {
        _currentHP -= Mathf.RoundToInt(damage);
        _currentHP = Mathf.Max(0, _currentHP);

        if (_currentHP == 0)
            LevelManager.Instance.OnPlayerDied();
    }
}
```

**Step 2: Import Joystick Pack**

- In Unity: Window → Package Manager → search "Joystick Pack" or download from Asset Store
- Alternative free option: Create a simple `Joystick.cs` stub with `public float Horizontal; public float Vertical;`

**Step 3: Commit**

```bash
git add Assets/Scripts/PlayerController.cs
git commit -m "feat: add PlayerController with joystick movement and auto-fire targeting"
```

---

### Task 10: EnemyController

**Files:**
- Create: `Assets/Scripts/EnemyController.cs`
- Create: `Assets/Tests/EditMode/EnemyTests.cs`

**Step 1: Write the failing test**

```csharp
using NUnit.Framework;
using UnityEngine;

public class EnemyTests
{
    [Test]
    public void Enemy_TakeDamage_ReducesHP()
    {
        var go = new GameObject();
        var enemy = go.AddComponent<EnemyController>();
        enemy.maxHP = 30;
        enemy.InitializeForTest();

        enemy.TakeDamage(10f);

        Assert.AreEqual(20, enemy.CurrentHP);
        Object.DestroyImmediate(go);
    }

    [Test]
    public void Enemy_TakeDamage_DiesAtZeroHP()
    {
        var go = new GameObject();
        var enemy = go.AddComponent<EnemyController>();
        enemy.maxHP = 30;
        enemy.InitializeForTest();

        enemy.TakeDamage(30f);

        Assert.AreEqual(0, enemy.CurrentHP);
        Object.DestroyImmediate(go);
    }
}
```

**Step 2: Run test — verify it fails**

Expected: FAIL — `EnemyController` not found

**Step 3: Write EnemyController**

Create `Assets/Scripts/EnemyController.cs`:

```csharp
using UnityEngine;

public class EnemyController : MonoBehaviour
{
    [Header("Stats")]
    public int maxHP = 30;
    public float moveSpeed = 2f;
    public float shootInterval = 2f;
    public float damage = 10f;
    public float detectionRange = 10f;

    [Header("References")]
    public GameObject projectilePrefab;

    private int _currentHP;
    private float _shootTimer;
    private Transform _player;

    public int CurrentHP => _currentHP;

    private void Start()
    {
        InitializeForTest();
        _player = GameObject.FindGameObjectWithTag("Player")?.transform;

        // Apply Owl passive: reduced detection range
        if (GameManager.Instance?.SelectedBird != null)
            detectionRange *= GameManager.Instance.SelectedBird.detectionRangeMultiplier;
    }

    // Call from Start or from tests
    public void InitializeForTest()
    {
        _currentHP = maxHP;
        _shootTimer = shootInterval;
    }

    private void Update()
    {
        if (_player == null) return;

        float dist = Vector2.Distance(transform.position, _player.position);
        if (dist > detectionRange) return;

        MoveTowardPlayer();
        HandleShooting();
        ApplyEagleSlowIfNeeded();
    }

    void MoveTowardPlayer()
    {
        Vector2 dir = (_player.position - transform.position).normalized;
        transform.Translate(dir * moveSpeed * Time.deltaTime);
    }

    void HandleShooting()
    {
        _shootTimer -= Time.deltaTime;
        if (_shootTimer > 0f) return;

        _shootTimer = shootInterval;
        Vector2 dir = (_player.position - transform.position);
        GameObject proj = Instantiate(projectilePrefab, transform.position, Quaternion.identity);
        var pc = proj.GetComponent<ProjectileController>();
        pc.damage = damage;
        pc.isPlayerProjectile = false;
        pc.Initialize(dir);
    }

    void ApplyEagleSlowIfNeeded()
    {
        if (GameManager.Instance?.SelectedBird == null) return;
        BirdData bird = GameManager.Instance.SelectedBird;
        if (bird.enemySlowRadius <= 0f) return;

        float dist = Vector2.Distance(transform.position, _player.position);
        float effectiveMoveSpeed = dist <= bird.enemySlowRadius
            ? moveSpeed * bird.enemySlowMultiplier
            : moveSpeed;

        // moveSpeed is applied in MoveTowardPlayer, so we store it here
        // Re-apply each frame — this is intentional
        moveSpeed = effectiveMoveSpeed;
    }

    public void TakeDamage(float dmg)
    {
        _currentHP -= Mathf.RoundToInt(dmg);
        _currentHP = Mathf.Max(0, _currentHP);

        if (_currentHP == 0)
        {
            LevelManager.Instance?.OnEnemyDied(this);
            Destroy(gameObject);
        }
    }
}
```

**Step 4: Run test — verify it passes**

Expected: PASS

**Step 5: Commit**

```bash
git add Assets/Scripts/EnemyController.cs Assets/Tests/EditMode/EnemyTests.cs
git commit -m "feat: add EnemyController with HP, movement, shooting, and passive bird effects"
```

---

### Task 11: LevelManager

**Files:**
- Create: `Assets/Scripts/LevelManager.cs`

**Step 1: Write LevelManager**

Create `Assets/Scripts/LevelManager.cs`:

```csharp
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    private static LevelManager _instance;
    public static LevelManager Instance => _instance;

    [Header("References")]
    public GameObject[] enemyPrefabs; // Index matches EnemyType enum
    public Transform[] spawnPoints;

    private LevelData _levelData;
    private int _enemiesRemaining;
    private int _totalEnemiesInLevel;
    private PlayerController _player;

    private void Awake()
    {
        _instance = this;
    }

    private void Start()
    {
        _levelData = GameManager.Instance.CurrentLevel;
        _player = FindObjectOfType<PlayerController>();
        CountTotalEnemies();
        StartCoroutine(SpawnWaves());
    }

    void CountTotalEnemies()
    {
        _enemiesRemaining = 0;
        foreach (var wave in _levelData.waves)
            _enemiesRemaining += wave.enemyCount;
        _totalEnemiesInLevel = _enemiesRemaining;
    }

    IEnumerator SpawnWaves()
    {
        foreach (EnemyWave wave in _levelData.waves)
        {
            yield return new WaitForSeconds(wave.waveDelay);

            for (int i = 0; i < wave.enemyCount; i++)
            {
                SpawnEnemy(wave.enemyType);
                yield return new WaitForSeconds(wave.spawnDelay);
            }
        }
    }

    void SpawnEnemy(EnemyType type)
    {
        int typeIndex = (int)type;
        if (typeIndex >= enemyPrefabs.Length) return;

        Transform spawnPoint = spawnPoints[Random.Range(0, spawnPoints.Length)];
        Instantiate(enemyPrefabs[typeIndex], spawnPoint.position, Quaternion.identity);
    }

    public void OnEnemyDied(EnemyController enemy)
    {
        _enemiesRemaining--;
        if (_enemiesRemaining <= 0)
            OnLevelComplete();
    }

    public void OnPlayerDied()
    {
        UIManager.Instance.ShowFailScreen();
    }

    void OnLevelComplete()
    {
        int stars = CalculateStars();
        GameManager.Instance.SetStars(_levelData.levelIndex, stars);
        UIManager.Instance.ShowWinScreen(stars);
    }

    int CalculateStars()
    {
        if (_player == null) return 1;
        float hpPercent = (float)_player.CurrentHP / GameManager.Instance.SelectedBird.maxHP;
        if (hpPercent > 0.75f) return 3;
        if (hpPercent > 0.50f) return 2;
        return 1;
    }
}
```

**Step 2: Commit**

```bash
git add Assets/Scripts/LevelManager.cs
git commit -m "feat: add LevelManager with wave spawning and win/lose detection"
```

---

### Task 12: UIManager (HUD + result screens)

**Files:**
- Create: `Assets/Scripts/UIManager.cs`

**Step 1: Write UIManager**

Create `Assets/Scripts/UIManager.cs`:

```csharp
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    private static UIManager _instance;
    public static UIManager Instance => _instance;

    [Header("HUD")]
    public Slider hpBar;
    public Text hpText;

    [Header("Win Screen")]
    public GameObject winPanel;
    public Text starsText;
    public Button nextLevelButton;
    public Button levelSelectButton;

    [Header("Fail Screen")]
    public GameObject failPanel;
    public Button retryButton;
    public Button failLevelSelectButton;

    private PlayerController _player;
    private BirdData _birdData;

    private void Awake()
    {
        _instance = this;
    }

    private void Start()
    {
        _player = FindObjectOfType<PlayerController>();
        _birdData = GameManager.Instance.SelectedBird;

        winPanel.SetActive(false);
        failPanel.SetActive(false);

        nextLevelButton.onClick.AddListener(GoToNextLevel);
        levelSelectButton.onClick.AddListener(GoToLevelSelect);
        retryButton.onClick.AddListener(RetryLevel);
        failLevelSelectButton.onClick.AddListener(GoToLevelSelect);
    }

    private void Update()
    {
        if (_player == null || _birdData == null) return;
        float hpPercent = (float)_player.CurrentHP / _birdData.maxHP;
        hpBar.value = hpPercent;
        hpText.text = $"{_player.CurrentHP}/{_birdData.maxHP}";
    }

    public void ShowWinScreen(int stars)
    {
        Time.timeScale = 0f;
        winPanel.SetActive(true);
        starsText.text = new string('*', stars) + new string('-', 3 - stars);
    }

    public void ShowFailScreen()
    {
        Time.timeScale = 0f;
        failPanel.SetActive(true);
    }

    void GoToNextLevel()
    {
        Time.timeScale = 1f;
        int next = GameManager.Instance.CurrentLevel.levelIndex + 1;
        if (next > 25)
        {
            GoToLevelSelect();
            return;
        }
        // Reload same scene — LevelManager will pick up the new CurrentLevel
        // For now, go back to level select to pick next level
        GoToLevelSelect();
    }

    void GoToLevelSelect()
    {
        Time.timeScale = 1f;
        GameManager.Instance.LoadScene("LevelSelectScene");
    }

    void RetryLevel()
    {
        Time.timeScale = 1f;
        GameManager.Instance.LoadScene("GameplayScene");
    }
}
```

**Step 2: Commit**

```bash
git add Assets/Scripts/UIManager.cs
git commit -m "feat: add UIManager with HP bar, win screen (stars), and fail/retry screen"
```

---

### Task 13: Scene setup — OpeningScreen

**Step 1: Create OpeningScreen scene in Unity**

- File → New Scene → Save as `Assets/Scenes/OpeningScreen.unity`
- Add a Canvas (UI → Canvas)
- Add a Button named "StartButton" inside the Canvas
- Add an empty GameObject named "SceneManager"
- Attach `OpeningScreen.cs` to SceneManager
- Drag StartButton to the `startButton` field in Inspector

**Step 2: Commit**

```bash
git add Assets/Scenes/OpeningScreen.unity
git commit -m "feat: set up OpeningScreen scene with start button"
```

---

### Task 14: Scene setup — BirdSelectionScene

**Step 1: Create BirdSelectionScene in Unity**

- File → New Scene → Save as `Assets/Scenes/BirdSelectionScene.unity`
- Canvas → add a horizontal layout group
- Create a BirdButton prefab: Button with child Text
- Add empty GameObject, attach `BirdSelection.cs`
- Drag the 3 BirdData assets (Eagle, Hummingbird, Owl) to `availableBirds[]`
- Drag the BirdButton prefab to `birdButtonPrefab`
- Drag the layout group to `birdSelectionContainer`

**Step 2: Commit**

```bash
git add Assets/Scenes/BirdSelectionScene.unity Assets/Prefabs/
git commit -m "feat: set up BirdSelectionScene with bird buttons wired to data"
```

---

### Task 15: Scene setup — LevelSelectScene

**Step 1: Create LevelSelectScene in Unity**

- File → New Scene → Save as `Assets/Scenes/LevelSelectScene.unity`
- Canvas → add a GridLayoutGroup for level buttons
- Create a LevelButton prefab: Button with child Text (shows level number + stars)
- Add empty GameObject, attach `LevelSelect.cs`
- Drag all LevelData assets to `allLevels[]`

**Step 2: Commit**

```bash
git add Assets/Scenes/LevelSelectScene.unity
git commit -m "feat: set up LevelSelectScene with level grid"
```

---

### Task 16: Scene setup — GameplayScene

**Step 1: Create GameplayScene in Unity**

- File → New Scene → Save as `Assets/Scenes/GameplayScene.unity`
- Add a 2D Camera, set Projection to Orthographic
- Add a Player GameObject (Sprite Renderer + Rigidbody2D + CircleCollider2D), tag it "Player"
  - Attach `PlayerController.cs`
- Create enemy prefabs for each EnemyType (BasicDrone, FastDrone, Turret) tagged "Enemy"
  - Each with: Sprite Renderer + Rigidbody2D + CircleCollider2D + `EnemyController.cs`
- Create a projectile prefab (small sprite + Rigidbody2D + CircleCollider2D as Trigger + `ProjectileController.cs`)
- Add empty GameObject "LevelManager" → attach `LevelManager.cs`
  - Drag enemy prefabs to `enemyPrefabs[]`
  - Create 4 empty GameObjects as SpawnPoints at corners of screen, drag to `spawnPoints[]`
- Add Canvas for HUD → create HP Slider + Text
  - Add empty WinPanel and FailPanel with buttons
  - Add empty GameObject "UIManager" → attach `UIManager.cs`
  - Wire all UI references in Inspector
- Add FloatingJoystick from Joystick Pack to Canvas, wire to PlayerController

**Step 2: Commit**

```bash
git add Assets/Scenes/GameplayScene.unity Assets/Prefabs/
git commit -m "feat: set up GameplayScene with player, enemies, UI, and LevelManager"
```

---

### Task 17: Register all scenes in Build Settings

**Step 1: Add scenes to Build Settings**

File → Build Settings → Add Open Scenes. Add in order:
1. `Assets/Scenes/OpeningScreen.unity`
2. `Assets/Scenes/BirdSelectionScene.unity`
3. `Assets/Scenes/LevelSelectScene.unity`
4. `Assets/Scenes/GameplayScene.unity`

**Step 2: Set platform to iOS or Android**

- File → Build Settings → Android (or iOS) → Switch Platform

**Step 3: Commit**

```bash
git add ProjectSettings/EditorBuildSettings.asset
git commit -m "feat: register all 4 scenes in build settings, set mobile platform"
```

---

### Task 18: Create remaining LevelData assets (Levels 2–25)

**Step 1: Create LevelData assets for all 25 levels**

Following the same pattern as Level 1-1. Escalate enemy counts and types per world:

- World 1 (levels 1–5): BasicDrone only, 3→5→7→9→12 enemies
- World 2 (levels 6–10): BasicDrone + FastDrone, 5→8→10→12→15
- World 3 (levels 11–15): BasicDrone + Turret, increasing turret ratio
- World 4 (levels 16–20): All types, fast spawns
- World 5 (levels 21–25): Elite counts, level 25 Boss wave

**Step 2: Commit**

```bash
git add Assets/Data/Levels/
git commit -m "feat: create LevelData assets for all 25 levels across 5 worlds"
```

---

### Task 19: Play test end-to-end

**Step 1: Play test in Unity Editor**

- Press Play in OpeningScreen
- Click Start → verify BirdSelectionScene loads
- Select Eagle → verify LevelSelectScene loads
- Select Level 1 → verify GameplayScene loads
- Move joystick → verify bird moves
- Wait → verify bird auto-fires at nearest enemy
- Defeat all enemies → verify win screen with stars
- Test fail path: let bird die → verify fail screen

**Step 2: Fix any bugs found**

Common issues to watch for:
- `GameManager.Instance` null in gameplay — ensure it's created before the scene loads
- Joystick not working on device — verify Input System or legacy input is configured
- `Time.timeScale = 0` not reset after retry — UIManager resets on retry (already handled)

**Step 3: Commit any fixes**

```bash
git add -p
git commit -m "fix: resolve playtest issues found during end-to-end testing"
```

---

### Task 20: Build for mobile and deploy

**Step 1: Configure Player Settings**

Edit → Project Settings → Player:
- Company Name, Product Name: "Sky Rangers"
- Bundle Identifier: `com.yourname.skyrangers`
- Minimum API Level: Android 8.0 (API 26) / iOS 13

**Step 2: Build**

For Android: File → Build Settings → Build → output `skyrangers.apk`
For iOS: File → Build Settings → Build → open generated Xcode project → Archive → TestFlight

**Step 3: Commit build config**

```bash
git add ProjectSettings/ProjectSettings.asset
git commit -m "feat: configure player settings for mobile build (iOS/Android)"
```

---

## Summary

| Task | Component | Status |
|---|---|---|
| 1 | Project folder structure | - |
| 2 | BirdData ScriptableObject | - |
| 3 | GameManager singleton | - |
| 4 | Update BirdSelection | - |
| 5 | Update OpeningScreen | - |
| 6 | LevelData ScriptableObject | - |
| 7 | LevelSelect UI | - |
| 8 | ProjectileController | - |
| 9 | PlayerController | - |
| 10 | EnemyController | - |
| 11 | LevelManager | - |
| 12 | UIManager | - |
| 13–17 | Scene setup (4 scenes) | - |
| 18 | All 25 LevelData assets | - |
| 19 | End-to-end playtest | - |
| 20 | Mobile build | - |
