using UnityEngine;
using UnityEngine.SceneManagement;

public class WinScreen : MonoBehaviour
{
    [SerializeField] private GameObject winPanel;

    [Header("Juice")]
    [Tooltip("Префаб VFX_Win (конфетти).")]
    [SerializeField] private ParticleSystem winVfx;

    [Tooltip("Если Canvas панели победы в режиме Screen Space - Overlay, переключить его на Screen Space - Camera, чтобы конфетти было видно поверх UI.")]
    [SerializeField] private bool fixOverlayCanvas = true;

    private ParticleSystem spawnedVfx;

    private void Start()
    {
        if (winPanel != null)
        {
            winPanel.SetActive(false);
        }
    }

    public void Show()
    {
        if (winPanel != null)
        {
            winPanel.SetActive(true);
        }

        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlayWinSound();
        }

        SpawnWinVfx();

        Time.timeScale = 0f;
    }

    private void SpawnWinVfx()
    {
        if (winVfx == null)
        {
            Debug.LogWarning("WinScreen: Win Vfx is not assigned in this scene", this);
            return;
        }

        Camera cam = Camera.main;
        if (cam == null) cam = FindAnyObjectByType<Camera>();

        Vector3 pos = Vector3.zero;
        if (cam != null)
        {
            pos = cam.transform.position;
            pos.y += cam.orthographic ? cam.orthographicSize * 0.8f : 3f;
            pos.z = 0f;
            FixOverlayCanvas(cam);
        }
        else
        {
            Debug.LogWarning("WinScreen: no camera found for confetti", this);
        }

        if (spawnedVfx != null)
        {
            Destroy(spawnedVfx.gameObject);
        }

        spawnedVfx = Instantiate(winVfx, pos, Quaternion.identity, null);
        spawnedVfx.gameObject.SetActive(true);

        foreach (ParticleSystem ps in spawnedVfx.GetComponentsInChildren<ParticleSystem>(true))
        {
            ParticleSystem.MainModule main = ps.main;
            main.useUnscaledTime = true;
        }

        foreach (ParticleSystemRenderer r in spawnedVfx.GetComponentsInChildren<ParticleSystemRenderer>(true))
        {
            r.sortingLayerName = "Default";
            r.sortingOrder = 500;
        }

        spawnedVfx.Clear(true);
        spawnedVfx.Play(true);

        Debug.Log("WinScreen: confetti spawned at " + pos, this);
    }

    private void FixOverlayCanvas(Camera cam)
    {
        if (!fixOverlayCanvas || winPanel == null) return;

        Canvas canvas = winPanel.GetComponentInParent<Canvas>();
        if (canvas == null) return;

        canvas = canvas.rootCanvas;
        if (canvas.renderMode != RenderMode.ScreenSpaceOverlay) return;

        canvas.renderMode = RenderMode.ScreenSpaceCamera;
        canvas.worldCamera = cam;
        canvas.planeDistance = cam.orthographic ? 10f : Mathf.Max(cam.nearClipPlane + 1f, 5f);
        canvas.sortingOrder = 0;
    }

    public void BackToMenu()
    {
        Time.timeScale = 1f;

        if (spawnedVfx != null)
        {
            Destroy(spawnedVfx.gameObject);
            spawnedVfx = null;
        }

        if (winPanel != null)
        {
            winPanel.SetActive(false);
        }

        GameOverManager gameOverManager = FindAnyObjectByType<GameOverManager>();
        if (gameOverManager != null)
        {
            gameOverManager.ResetLives();
        }

        if (PointsManager.Instance != null)
        {
            PointsManager.Instance.ResetScore();
        }

        if (PersistentUI.Instance != null)
        {
            PersistentUI.Instance.gameObject.SetActive(false);
        }

        SceneManager.LoadScene(0);
    }
}