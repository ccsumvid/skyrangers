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
