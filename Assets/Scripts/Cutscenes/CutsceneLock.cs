using UnityEngine;

/// <summary>
/// Menyimpan status global apakah sedang ada cutscene gameplay aktif
/// agar menu Settings (Esc) dan prompt interaksi tidak muncul di tengah cutscene.
/// </summary>
public static class CutsceneLock
{
    private static int activeCount = 0;

    public static bool IsPlaying => activeCount > 0;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetOnLoad()
    {
        activeCount = 0;
    }

    public static void Begin()
    {
        activeCount++;
    }

    public static void End()
    {
        activeCount = Mathf.Max(0, activeCount - 1);
    }

    public static void Clear()
    {
        activeCount = 0;
    }
}
