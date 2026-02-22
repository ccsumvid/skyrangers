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
