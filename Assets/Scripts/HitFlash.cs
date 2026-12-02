using System.Collections;
using UnityEngine;

public class HitFlash : MonoBehaviour
{
    [SerializeField] private Material flashMaterial;
    [SerializeField] private float duration = 0.1f;

    private static readonly int FlashAmount = Shader.PropertyToID("_FlashAmount");

    private SpriteRenderer sr;
    private Material mat;
    private bool createdMaterial;
    private Coroutine routine;

    private void Awake()
    {
        sr = GetComponentInChildren<SpriteRenderer>();
        if (sr == null) return;

        if (flashMaterial != null)
        {
            mat = new Material(flashMaterial);  
            sr.material = mat;
            createdMaterial = true;
        }
        else
        {
            mat = sr.material;
        }
    }

    public void Flash()
    {
        if (mat == null || !mat.HasProperty(FlashAmount)) return;
        if (routine != null) StopCoroutine(routine);
        routine = StartCoroutine(FlashRoutine());
    }

    private IEnumerator FlashRoutine()
    {
        mat.SetFloat(FlashAmount, 1f);
        yield return new WaitForSecondsRealtime(duration);   
        mat.SetFloat(FlashAmount, 0f);
        routine = null;
    }

    private void OnDisable()
    {
        if (mat != null && mat.HasProperty(FlashAmount)) mat.SetFloat(FlashAmount, 0f);
    }

    private void OnDestroy()
    {
        if (createdMaterial && mat != null) Destroy(mat);
    }
}
