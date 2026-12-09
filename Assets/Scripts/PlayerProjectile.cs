using UnityEngine;
using UnityEngine.Pool;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerProjectile : MonoBehaviour
{
    private Rigidbody2D rb;
    private int damage;
    private float lifeTimer;
    private bool released;
    private IObjectPool<PlayerProjectile> pool;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void Launch(Vector2 direction, PlayerStats stats, IObjectPool<PlayerProjectile> ownerPool)
    {
        pool = ownerPool;
        released = false;
        lifeTimer = stats.projectileLifetime;
        damage = stats.projectileDamage;

        rb.position = transform.position;
        rb.gravityScale = 0f;
        rb.angularVelocity = 0f;
        rb.linearVelocity = direction.normalized * stats.projectileSpeed;

        Vector3 scale = transform.localScale;
        scale.x = Mathf.Abs(scale.x) * (direction.x < 0f ? -1f : 1f);
        transform.localScale = scale;
    }

    private void Update()
    {
        lifeTimer -= Time.deltaTime;
        if (lifeTimer <= 0f) Release(); 
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (released) return;
        if (other.GetComponent<PlayerController>() != null) return;

        FinalBoss boss = other.GetComponentInParent<FinalBoss>();
        if (boss != null)
        {
            boss.TakeDamage(damage);
            Release();
            return;
        }

        if (other.isTrigger) return;

        Release(); 
    }

    private void Release()
    {
        if (released) return; 
        released = true;

        rb.linearVelocity = Vector2.zero;

        if (pool != null) pool.Release(this);
        else Destroy(gameObject); 
    }
}