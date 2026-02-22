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
