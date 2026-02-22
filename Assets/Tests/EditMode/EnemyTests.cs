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
