using System.Collections;
using UnityEngine;

[DefaultExecutionOrder(1000)]
public class JuiceManager : MonoBehaviour
{
    private static JuiceManager instance;
    public static JuiceManager Instance
    {
        get
        {
            if (instance == null)
            {
                instance = FindAnyObjectByType<JuiceManager>();
                if (instance == null)
                    instance = new GameObject("JuiceManager").AddComponent<JuiceManager>();
            }
            return instance;
        }
    }
    public bool effectsEnabled = true; 

    private Transform cam;
    private Vector3 appliedOffset;
    private float shakePower;
    private float shakeTime;
    private float shakeDuration;

    private bool isHitStopping;
    private Coroutine hitStopRoutine;

    private void Awake()
    {
        if (instance != null && instance != this) { Destroy(gameObject); return; }
        instance = this;
    }

    public void HitStop(float duration = 0.05f)
    {
        if (!effectsEnabled) return; 
        if (Time.timeScale == 0f && !isHitStopping) return;

        if (hitStopRoutine != null) StopCoroutine(hitStopRoutine);
        hitStopRoutine = StartCoroutine(HitStopRoutine(duration));
    }

    private IEnumerator HitStopRoutine(float duration)
    {
        isHitStopping = true;
        Time.timeScale = 0f;
        yield return new WaitForSecondsRealtime(duration);
        Time.timeScale = 1f;
        isHitStopping = false;
        hitStopRoutine = null;
    }

    private void OnDisable()
    {
        if (isHitStopping)
        {
            Time.timeScale = 1f;
            isHitStopping = false;
        }
    }

    public void Shake(float power = 0.15f, float duration = 0.15f)
    {
        if (!effectsEnabled) return; 
        if (Camera.main == null) return;
        cam = Camera.main.transform;
        shakePower = Mathf.Max(shakePower, power);  
        shakeDuration = duration;
        shakeTime = duration;
    }

    private void Update()
    {
        if (cam != null && appliedOffset != Vector3.zero)
        {
            cam.position -= appliedOffset;
            appliedOffset = Vector3.zero;
        }
    }

    private void LateUpdate()
    {
        if (cam == null || shakeTime <= 0f)
        {
            shakePower = 0f;
            return;
        }

        shakeTime -= Time.unscaledDeltaTime;
        float fade = Mathf.Clamp01(shakeTime / shakeDuration);
        Vector2 rnd = Random.insideUnitCircle * shakePower * fade;
        appliedOffset = new Vector3(rnd.x, rnd.y, 0f);
        cam.position += appliedOffset;
    }
}
