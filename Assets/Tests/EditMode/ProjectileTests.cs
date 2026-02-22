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
