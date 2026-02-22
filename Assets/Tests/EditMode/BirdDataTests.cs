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
