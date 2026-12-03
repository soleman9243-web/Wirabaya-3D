using UnityEngine;

/// <summary>
/// Menyimpan state progres cerita ringan lintas scene (seperti fase pasca-Boss Babi
/// untuk mengantar Nenek ke Gerbang Kerajaan di Alur 1) serta helper reset lock global.
/// </summary>
public static class StoryFlowState
{
    private const string KeyPostBossKerajaan = "Wirabaya_PostBossKerajaanPending";
    private const string KeyChapter1Completed = "Wirabaya_Chapter1Completed";

    public static bool IsPostBossKerajaanPending => PlayerPrefs.GetInt(KeyPostBossKerajaan, 0) == 1;
    public static bool IsChapter1Completed => PlayerPrefs.GetInt(KeyChapter1Completed, 0) == 1;

    public static void SetPostBossKerajaanPending(bool pending)
    {
        PlayerPrefs.SetInt(KeyPostBossKerajaan, pending ? 1 : 0);
        PlayerPrefs.Save();
    }

    public static void SetChapter1Completed(bool completed)
    {
        PlayerPrefs.SetInt(KeyChapter1Completed, completed ? 1 : 0);
        PlayerPrefs.Save();
    }

    public static void ResetRunFlags()
    {
        PlayerPrefs.SetInt(KeyPostBossKerajaan, 0);
        PlayerPrefs.SetInt(KeyChapter1Completed, 0);
        PlayerPrefs.Save();
    }

    public static void ResetGlobalTimeAndLocks()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;
        CutsceneLock.Clear();
    }
}
