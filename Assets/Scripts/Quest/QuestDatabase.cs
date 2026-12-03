using System.Collections.Generic;
using UnityEngine;

public class QuestDatabase : MonoBehaviour
{
    public static QuestDatabase Instance;

    public List<QuestData> allQuests;
    [Tooltip("Quest tambahan/cabang (misal Post-Boss) yang tidak auto-chain setelah allQuests selesai.")]
    public List<QuestData> extraQuests = new List<QuestData>();

    private void Awake()
    {
        Instance = this;
    }

    public QuestData GetQuest(string questId)
    {
        if (string.IsNullOrEmpty(questId)) return null;
        if (allQuests != null)
        {
            var found = allQuests.Find(q => q != null && q.questId == questId);
            if (found != null) return found;
        }
        if (extraQuests != null)
        {
            return extraQuests.Find(q => q != null && q.questId == questId);
        }
        return null;
    }
}