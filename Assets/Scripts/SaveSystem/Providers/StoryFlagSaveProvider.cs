using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Menyimpan & memulihkan StoryFlowState (flag PostBossKerajaanPending & Chapter1Completed)
/// di dalam SaveData.gameFlagKeys / gameFlagValues agar Save/Load tetap sinkron dengan fase cerita.
/// </summary>
public class StoryFlagSaveProvider : MonoBehaviour, ISaveDataProvider
{
    private const string FlagPostBossKerajaan = "PostBossKerajaanPending";
    private const string FlagChapter1Completed = "Chapter1Completed";

    public void PopulateSaveData(SaveData data)
    {
        if (data == null) return;
        SetFlag(data, FlagPostBossKerajaan, StoryFlowState.IsPostBossKerajaanPending);
        SetFlag(data, FlagChapter1Completed, StoryFlowState.IsChapter1Completed);
    }

    public void RestoreFromSaveData(SaveData data)
    {
        if (data == null) return;
        bool postBoss = GetFlag(data, FlagPostBossKerajaan, false);
        bool ch1Done = GetFlag(data, FlagChapter1Completed, false);

        StoryFlowState.SetPostBossKerajaanPending(postBoss);
        StoryFlowState.SetChapter1Completed(ch1Done);

        if (postBoss)
        {
            var director = FindFirstObjectByType<PostBossKerajaanDirector>(FindObjectsInactive.Include);
            if (director != null)
            {
                director.ActivateFromSave();
            }
        }
    }

    private static void SetFlag(SaveData data, string key, bool value)
    {
        if (data.gameFlagKeys == null) data.gameFlagKeys = new List<string>();
        if (data.gameFlagValues == null) data.gameFlagValues = new List<bool>();
        int idx = data.gameFlagKeys.IndexOf(key);
        if (idx >= 0 && idx < data.gameFlagValues.Count)
        {
            data.gameFlagValues[idx] = value;
        }
        else
        {
            data.gameFlagKeys.Add(key);
            data.gameFlagValues.Add(value);
        }
    }

    private static bool GetFlag(SaveData data, string key, bool defaultVal)
    {
        if (data.gameFlagKeys == null || data.gameFlagValues == null) return defaultVal;
        int idx = data.gameFlagKeys.IndexOf(key);
        if (idx >= 0 && idx < data.gameFlagValues.Count) return data.gameFlagValues[idx];
        return defaultVal;
    }
}
