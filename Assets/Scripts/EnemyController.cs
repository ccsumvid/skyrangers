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
