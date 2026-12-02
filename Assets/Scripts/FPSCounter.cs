using UnityEngine;

public class FPSCounter : MonoBehaviour
{
    [SerializeField] float updateInterval = 0.5f;

    int frames;
    float elapsed;
    float fps;
    GUIStyle style;

    void Start()
    {
        QualitySettings.vSyncCount = 0;      
        Application.targetFrameRate = 60;
        DontDestroyOnLoad(gameObject);
    }

    void Update()
    {
        frames++;
        elapsed += Time.unscaledDeltaTime;

        if (elapsed >= updateInterval)
        {
            fps = frames / elapsed;
            frames = 0;
            elapsed = 0f;
        }
    }

    void OnGUI()
    {
        if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name == "MainMenu") return;
        if (style == null)
        {
            style = new GUIStyle(GUI.skin.label);
            style.fontStyle = FontStyle.Bold;
            style.alignment = TextAnchor.MiddleCenter;
        }

        int shown = Mathf.RoundToInt(fps);
        style.fontSize = Mathf.Max(24, Screen.height / 24);
        style.normal.textColor = shown >= 30 ? Color.green : Color.red;

        float w = Screen.width * 0.3f;
        float h = style.fontSize * 1.6f;
        float x = (Screen.width - w) * 0.5f;
        float y = Screen.height - h - 10f;

        Color old = GUI.color;
        GUI.color = new Color(0f, 0f, 0f, 0.5f);
        GUI.DrawTexture(new Rect(x, y, w, h), Texture2D.whiteTexture);
        GUI.color = old;

        GUI.Label(new Rect(x, y, w, h), "FPS: " + shown, style);
    }
}