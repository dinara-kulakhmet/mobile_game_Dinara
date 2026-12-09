using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Pool;
using System.Collections.Generic;

public class PlayerAttack : MonoBehaviour
{
    [Header("Projectile")]
    [SerializeField] private PlayerProjectile projectilePrefab;

    [Header("Pool")]
    [SerializeField] private int poolDefaultCapacity = 10;
    [SerializeField] private int poolMaxSize = 30;
    [SerializeField] private bool usePooling = true;   
    [SerializeField] private int prewarmCount = 20;

    private PlayerStats stats;
    private InputAction attackAction;
    private SpriteRenderer spriteRenderer;
    private float nextAttackTime;
    private ObjectPool<PlayerProjectile> projectilePool;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();

        PlayerController controller = GetComponent<PlayerController>();
        if (controller != null) stats = controller.Stats;

        attackAction = new InputAction("Attack", InputActionType.Button);
        attackAction.AddBinding("<Keyboard>/x");
        attackAction.AddBinding("<Gamepad>/buttonWest");

        projectilePool = new ObjectPool<PlayerProjectile>(
            createFunc:      () => Instantiate(projectilePrefab),
            actionOnGet:     p => p.gameObject.SetActive(true),
            actionOnRelease: p => p.gameObject.SetActive(false),
            actionOnDestroy: p => { if (p != null) Destroy(p.gameObject); },
            collectionCheck: false,
            defaultCapacity: poolDefaultCapacity,
            maxSize:         poolMaxSize);
    }

    private void Start()
    {
    if (!usePooling || projectilePrefab == null) return;

    var warm = new List<PlayerProjectile>();
    for (int i = 0; i < prewarmCount; i++) warm.Add(projectilePool.Get());
    foreach (var p in warm) projectilePool.Release(p);
    }

    private void OnEnable()
    {
        attackAction.Enable();
    }

    private void OnDisable()
    {
        attackAction.Disable();
    }

    private void OnDestroy()
    {
        attackAction.Dispose();
    }

    private void Update()
    {
        if (Time.timeScale == 0f) return;

        if (attackAction.IsPressed() && Time.time >= nextAttackTime)
        {
            Shoot();
        }
    }

    private void Shoot()
    {
        if (projectilePrefab == null || stats == null)
        {
            Debug.LogWarning("PlayerAttack: Projectile Prefab or PlayerStats is not assigned", this);
            return;
        }

        nextAttackTime = Time.time + stats.attackCooldown;

        float direction = (spriteRenderer != null && spriteRenderer.flipX) ? -1f : 1f;

        Vector2 offset = stats.projectileSpawnOffset;
        Vector3 spawnPosition = transform.position + new Vector3(offset.x * direction, offset.y, 0f);

        Vector2 dir = new Vector2(direction, 0f);
        if (usePooling)
        {
        PlayerProjectile projectile = projectilePool.Get();
        projectile.transform.SetPositionAndRotation(spawnPosition, Quaternion.identity);
        projectile.Launch(dir, stats, projectilePool);
        }
        else
        {
        PlayerProjectile projectile = Instantiate(projectilePrefab, spawnPosition, Quaternion.identity);
        projectile.Launch(dir, stats, null); 
        }

        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlayShootSound();
        }
    }
}