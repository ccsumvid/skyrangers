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
