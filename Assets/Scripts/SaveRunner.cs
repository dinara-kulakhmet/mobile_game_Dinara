using UnityEngine;

public class SaveRunner : MonoBehaviour
{
    static SaveRunner instance;

    void Awake()
    {
        if (instance != null) { Destroy(gameObject); return; }
        instance = this;
        DontDestroyOnLoad(gameObject);
        SaveManager.Load();
    }

    void OnApplicationPause(bool paused) { if (paused) SaveManager.Save(); }
    void OnApplicationQuit() { SaveManager.Save(); }
}
