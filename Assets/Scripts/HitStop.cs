using System.Collections;
using UnityEngine;

public class HitStop : MonoBehaviour
{
    public static HitStop Instance { get; private set; }

    private Coroutine routine;
    private float originalScale = 1f;

    private void Awake()
    {
        Instance = this;
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    private void OnDisable()
    {
        if (routine != null)
        {
            Time.timeScale = originalScale;
            routine = null;
        }
    }

    public void Do(float duration = 0.05f)
    {
        if (routine != null) return;           
        if (Time.timeScale == 0f) return;      
        routine = StartCoroutine(Routine(duration));
    }

    public void Cancel()
    {
        if (routine != null)
        {
            StopCoroutine(routine);
            routine = null;
        }
    }

    private IEnumerator Routine(float duration)
    {
        originalScale = Time.timeScale;
        Time.timeScale = 0f;
        yield return new WaitForSecondsRealtime(duration);
        Time.timeScale = originalScale;
        routine = null;
    }
}
