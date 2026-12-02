using System.Collections;
using UnityEngine;

public class CameraShake : MonoBehaviour
{
    public static CameraShake Instance { get; private set; }

    private Vector3 baseLocalPos;
    private Coroutine routine;

    private void Awake()
    {
        Instance = this;
        baseLocalPos = transform.localPosition;
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    private void OnDisable()
    {
        transform.localPosition = baseLocalPos;
    }

    public void Shake(float magnitude = 0.15f, float duration = 0.15f)
    {
        if (routine != null) StopCoroutine(routine);
        routine = StartCoroutine(ShakeRoutine(magnitude, duration));
    }

    private IEnumerator ShakeRoutine(float magnitude, float duration)
    {
        float t = 0f;
        while (t < duration)
        {
            t += Time.unscaledDeltaTime;              
            float falloff = 1f - t / duration;          
            Vector2 o = Random.insideUnitCircle * magnitude * falloff;
            transform.localPosition = baseLocalPos + new Vector3(o.x, o.y, 0f);
            yield return null;
        }
        transform.localPosition = baseLocalPos;
        routine = null;
    }
}
