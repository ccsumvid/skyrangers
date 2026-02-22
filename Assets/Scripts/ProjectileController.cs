using UnityEngine;

public class ProjectileController : MonoBehaviour
{
    public float damage = 10f;
    public float speed = 10f;
    public bool isPlayerProjectile = true;
    public float lifetime = 3f;

    private Vector2 _direction;

    public void Initialize(Vector2 direction)
    {
        _direction = direction.normalized;
        Destroy(gameObject, lifetime);
    }

    private void Update()
    {
        transform.Translate(_direction * speed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isPlayerProjectile && other.CompareTag("Enemy"))
        {
            other.GetComponent<EnemyController>()?.TakeDamage(damage);
            Destroy(gameObject);
        }
        else if (!isPlayerProjectile && other.CompareTag("Player"))
        {
            other.GetComponent<PlayerController>()?.TakeDamage(damage);
            Destroy(gameObject);
        }
    }
}
