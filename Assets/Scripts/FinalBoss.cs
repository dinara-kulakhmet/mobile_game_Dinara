using System.Collections;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Collider2D))]
public class FinalBoss : MonoBehaviour
{
    [Header("Data")]
    [SerializeField] private BossStats stats;

    [Header("Health UI")]
    [SerializeField] private Slider healthSlider;
    [SerializeField] private GameObject healthBarRoot;

    [Header("Visuals")]
    [SerializeField] private bool spriteFacesLeft = true;

    [Header("Attacks")]
    [SerializeField] private BossProjectile projectilePrefab;
    [SerializeField] private Transform firePoint;

    [Header("Rain attack")]
    [SerializeField] private GameObject rainWarningPrefab;

    [Header("When defeated")]
    [SerializeField] private WinScreen winScreen;

    [Header("Juice")]
    [SerializeField] private ParticleSystem hitVfx;
    [SerializeField] private ParticleSystem deathVfx;

    private int currentHealth;
    private bool isActive;
    private bool isDead;
    private bool nextAttackIsFan = true;
    private Vector3 startPosition;
    private SpriteRenderer spriteRenderer;
    private Color originalColor = Color.white;
    private PlayerController player;
    private Coroutine flashRoutine;
    private HitFlash hitFlash;

    private bool IsPhaseTwo => currentHealth <= stats.maxHealth / 2;

    private void Awake()
    {
        currentHealth = stats.maxHealth;
        startPosition = transform.position;

        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            originalColor = spriteRenderer.color;
        }

        hitFlash = GetComponent<HitFlash>();
        if (hitFlash == null) hitFlash = GetComponentInChildren<HitFlash>();

        if (healthBarRoot != null)
        {
            healthBarRoot.SetActive(false);
        }

        UpdateHealthBar();
    }

    private IEnumerator Start()
    {
        player = FindAnyObjectByType<PlayerController>();

        yield return null;

        ResolveHealthBar();

        if (!isActive && healthBarRoot != null)
        {
            healthBarRoot.SetActive(false);
        }

        UpdateHealthBar();
    }

    private void Update()
    {
        if (isDead) return;

        if (player == null)
        {
            player = FindAnyObjectByType<PlayerController>();
            return;
        }

        if (!isActive)
        {
            float distance = Vector2.Distance(transform.position, player.transform.position);
            if (distance <= stats.activationRange)
            {
                Activate();
            }
            return;
        }

        Hover();
        FacePlayer();
    }

    private void Activate()
    {
        if (isActive || isDead) return;

        isActive = true;

        ResolveHealthBar();
        UpdateHealthBar();

        if (healthBarRoot != null)
        {
            healthBarRoot.SetActive(true);
        }

        if (projectilePrefab == null)
        {
            Debug.LogWarning("FinalBoss: Projectile Prefab is not assigned, the boss will not attack", this);
        }

        StartCoroutine(AttackLoop());
    }

    private void Hover()
    {
        float offset = (Mathf.Sin(Time.time * stats.hoverSpeed) + 1f) * 0.5f * stats.hoverHeight;
        transform.position = startPosition + Vector3.up * offset;
    }

    private void FacePlayer()
    {
        if (spriteRenderer == null) return;

        bool playerIsRight = player.transform.position.x > transform.position.x;
        spriteRenderer.flipX = playerIsRight ? spriteFacesLeft : !spriteFacesLeft;
    }

    private IEnumerator AttackLoop()
    {
        yield return new WaitForSeconds(stats.firstAttackDelay);

        while (!isDead)
        {
            if (player != null && projectilePrefab != null)
            {
                if (nextAttackIsFan)
                {
                    PlayBossWindup();                          
                    yield return new WaitForSeconds(0.4f);     
                    FireFan();
                }
                else
                {
                    yield return StartCoroutine(RainAttack());
                }

                nextAttackIsFan = !nextAttackIsFan;
            }

            yield return new WaitForSeconds(IsPhaseTwo ? stats.phaseTwoAttackInterval : stats.attackInterval);
        }
    }

    private void FireFan()
    {
        int count = IsPhaseTwo ? stats.phaseTwoFanProjectiles : stats.fanProjectiles;
        Vector3 origin = firePoint != null ? firePoint.position : transform.position;

        Vector2 toPlayer = (player.transform.position - origin).normalized;
        float baseAngle = Mathf.Atan2(toPlayer.y, toPlayer.x) * Mathf.Rad2Deg;

        for (int i = 0; i < count; i++)
        {
            float offset = (i - (count - 1) / 2f) * stats.fanAngle;
            float angle = (baseAngle + offset) * Mathf.Deg2Rad;
            Vector2 direction = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));

            SpawnProjectile(origin, direction, 0f);
        }
    }

    private IEnumerator RainAttack()
    {
        PlayBossWindup();
        int count = IsPhaseTwo ? stats.phaseTwoRainProjectiles : stats.rainProjectiles;
        float[] columns = new float[count];
        float groundY = player.transform.position.y;

        for (int i = 0; i < count; i++)
        {
            columns[i] = player.transform.position.x + Random.Range(-stats.rainSpread, stats.rainSpread);

            if (rainWarningPrefab != null)
            {
                GameObject warning = Instantiate(rainWarningPrefab, new Vector3(columns[i], groundY, 0f), Quaternion.identity);
                Destroy(warning, stats.rainWarningTime);
            }
        }

        yield return new WaitForSeconds(stats.rainWarningTime);

        for (int i = 0; i < count; i++)
        {
            Vector3 position = new Vector3(columns[i], groundY + stats.rainSpawnHeight, 0f);
            SpawnProjectile(position, Vector2.down, stats.rainWallIgnoreTime);
        }
    }

    private void PlayBossWindup()
    {
      if (SoundManager.Instance != null)
        SoundManager.Instance.PlayEnemyWindupSound();
    }

    private void SpawnProjectile(Vector3 position, Vector2 direction, float ignoreWallsFor)
    {
        BossProjectile projectile = Instantiate(projectilePrefab, position, Quaternion.identity);
        projectile.Launch(direction, stats.projectileSpeed, stats.projectileLifetime, ignoreWallsFor);
    }

    public void TakeDamage(int amount)
    {
        if (isDead) return;

        Activate();

        currentHealth = Mathf.Max(currentHealth - amount, 0);
        UpdateHealthBar();

        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlayBossHitSound();
        }

        PlayHitFeedback(currentHealth <= 0);

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void PlayHitFeedback(bool lethal)
    {
        if (hitVfx != null)
            Instantiate(hitVfx, transform.position, Quaternion.identity);

        if (hitFlash != null)
        {
            hitFlash.Flash();   
        }
        else
        {
            if (flashRoutine != null) StopCoroutine(flashRoutine);
            flashRoutine = StartCoroutine(FlashRoutine());
        }

        JuiceManager.Instance.Shake(0.1f, 0.12f);
        if (!lethal) JuiceManager.Instance.HitStop(0.04f);
    }

    private void PlayDeathFeedback()
    {
        if (deathVfx != null)
            Instantiate(deathVfx, transform.position, Quaternion.identity);

        JuiceManager.Instance.Shake(0.3f, 0.4f);
        JuiceManager.Instance.HitStop(0.1f);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (isDead) return;

        PlayerHealth health = collision.collider.GetComponent<PlayerHealth>();
        if (health != null)
        {
            health.TakeDamage();
        }
    }

    private IEnumerator FlashRoutine()
    {
        if (spriteRenderer != null)
        {
            spriteRenderer.color = Color.red;
        }

        yield return new WaitForSeconds(stats.hitFlashTime);

        if (spriteRenderer != null)
        {
            spriteRenderer.color = originalColor;
        }
    }

    private void ResolveHealthBar()
    {
        if (healthSlider != null && healthBarRoot != null) return;

        foreach (Slider s in Resources.FindObjectsOfTypeAll<Slider>())
        {
            if (s.gameObject.scene.IsValid() && s.gameObject.name == "BossHealthBar")
            {
                healthSlider = s;
                healthBarRoot = s.gameObject;
                break;
            }
        }
    }

    private void UpdateHealthBar()
    {
        if (healthSlider != null)
        {
            healthSlider.value = (float)currentHealth / stats.maxHealth;
        }
    }

    private void Die()
    {
        isDead = true;
        PlayDeathFeedback();
          if (SoundManager.Instance != null)
          SoundManager.Instance.PlayDeathSound();

        StopAllCoroutines();

        foreach (BossProjectile projectile in FindObjectsByType<BossProjectile>())
        {
            Destroy(projectile.gameObject);
        }

        foreach (Collider2D col in GetComponentsInChildren<Collider2D>())
        {
            col.enabled = false;
        }

        if (healthBarRoot != null)
        {
            healthBarRoot.SetActive(false);
        }

        StartCoroutine(DeathRoutine());
    }

    private IEnumerator DeathRoutine()
    {
        float duration = stats.deathFadeTime;
        float timer = 0f;

        while (timer < duration)
        {
            timer += Time.deltaTime;

            if (spriteRenderer != null)
            {
                Color color = originalColor;
                color.a = 1f - timer / duration;
                spriteRenderer.color = color;
            }

            yield return null;
        }

        if (winScreen == null)
        {
            foreach (WinScreen w in Resources.FindObjectsOfTypeAll<WinScreen>())
            {
                if (w.gameObject.scene.IsValid())
                {
                    winScreen = w;
                    break;
                }
            }
        }

        LevelController levelController = FindAnyObjectByType<LevelController>();
        if (levelController != null)
       {
         levelController.CompleteLevel();  
       }

        if (winScreen != null)
        {
            winScreen.Show();
        }
        else
        {
            Debug.Log("Boss defeated! WinScreen not found in any loaded scene.", this);
        }

        gameObject.SetActive(false);
    }

    private void OnDestroy()
    {
        if (healthBarRoot != null)
        {
            healthBarRoot.SetActive(false);
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (stats == null) return;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, stats.activationRange);
    }
}