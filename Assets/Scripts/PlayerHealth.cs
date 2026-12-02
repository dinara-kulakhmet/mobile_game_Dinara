using System.Collections;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [Header("Juice")]
    [SerializeField] private ParticleSystem hitVfx;
    [SerializeField] private float shakePower = 0.2f;
    [SerializeField] private float shakeDuration = 0.2f;
    [SerializeField] private float hitStopDuration = 0.06f;

    private PlayerStats stats;
    private SpriteRenderer spriteRenderer;
    private HitFlash hitFlash;
    private bool isInvincible;

    public bool IsInvincible => isInvincible;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        hitFlash = GetComponent<HitFlash>();

        PlayerController controller = GetComponent<PlayerController>();
        if (controller != null) stats = controller.Stats;
    }

    private void OnDisable()
    {
        SetAlpha(1f);
        isInvincible = false;
    }

    public bool TakeDamage()
    {
        if (isInvincible) return false;

        GameOverManager gameOverManager = FindAnyObjectByType<GameOverManager>();
        if (gameOverManager != null)
        {
            gameOverManager.ReduceLives();
        }

        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlayHurtSound();
        }

        if (Time.timeScale > 0f && stats != null)
        {
            StartCoroutine(InvincibilityRoutine());
        }

        PlayHitFeedback();

        return true;
    }

    private void PlayHitFeedback()
    {
        if (hitVfx != null)
            Instantiate(hitVfx, transform.position, Quaternion.identity);

        if (hitFlash != null) hitFlash.Flash();

        JuiceManager.Instance.Shake(shakePower, shakeDuration);
        JuiceManager.Instance.HitStop(hitStopDuration);
    }

    private IEnumerator InvincibilityRoutine()
    {
        isInvincible = true;

        float timer = 0f;
        while (timer < stats.invincibilityTime)
        {
            if (spriteRenderer != null)
            {
                SetAlpha(spriteRenderer.color.a > 0.9f ? 0.3f : 1f);
            }

            yield return new WaitForSeconds(stats.blinkInterval);
            timer += stats.blinkInterval;
        }

        SetAlpha(1f);
        isInvincible = false;
    }

    private void SetAlpha(float alpha)
    {
        if (spriteRenderer == null) return;

        Color color = spriteRenderer.color;
        color.a = alpha;
        spriteRenderer.color = color;
    }
}