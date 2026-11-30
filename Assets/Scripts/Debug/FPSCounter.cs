using UnityEngine;

public class FPSCounter : MonoBehaviour
{
    [SerializeField] float updateInterval = 0.5f;
    [SerializeField] int fontSize = 24;

    float accumulatedTime;
    int frameCount;
    float fps;
    GUIStyle style;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void AutoCreate()
    {
        var go = new GameObject("FPSCounter");
        go.AddComponent<FPSCounter>();
        DontDestroyOnLoad(go);
    }

    void Update()
    {
        accumulatedTime += Time.unscaledDeltaTime;
        frameCount++;

        if (accumulatedTime >= updateInterval)
        {
            fps = frameCount / accumulatedTime;
            accumulatedTime = 0f;
            frameCount = 0;
        }
    }

    void OnGUI()
    {
        if (style == null)
        {
            style = new GUIStyle(GUI.skin.label)
            {
                fontSize = fontSize,
                fontStyle = FontStyle.Bold
            };
        }

        style.normal.textColor = fps >= 60f ? Color.green : fps >= 30f ? Color.yellow : Color.red;

        float ms = fps > 0 ? 1000f / fps : 0f;
        GUI.Label(new Rect(10, 10, 300, 40), $"{fps:0} FPS ({ms:0.0} ms)", style);
    }
}
