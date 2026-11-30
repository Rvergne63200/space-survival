using UnityEngine;

public static class GlobalDepthAuto
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Init()
    {
        Camera.onPreCull += cam => cam.depthTextureMode |= DepthTextureMode.Depth;
    }
}
