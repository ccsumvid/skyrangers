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
