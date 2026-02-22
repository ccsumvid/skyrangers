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
