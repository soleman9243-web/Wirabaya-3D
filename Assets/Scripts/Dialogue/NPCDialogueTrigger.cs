using UnityEngine;
using UnityEngine.Events;
using Cinemachine;

public class NPCDialogueTrigger : MonoBehaviour
{
    [System.Serializable]
    public struct QuestDialogueOverride
    {
        public string requiredActiveObjectiveId;
        public DialogueData dialogue;
        public string completeObjectiveIdOnEnd;
    }

    [Header("Dialogue Data")]
    public DialogueData dialogue;

    [Header("Stage-Based Dialogue Overrides (Optional)")]
    [Tooltip("Dipakai jika NPC yang sama memiliki dialog lanjutan pada objektif quest tertentu (misal obj_BicaraNenek2).")]
    public QuestDialogueOverride[] stageOverrides;

    [Header("Cameras")]
    [Tooltip("Camera to activate when speaker says something with Camera ID 'NPC'")]
    public CinemachineVirtualCameraBase npcCamera;
    [Tooltip("Camera to activate when speaker says something with Camera ID 'Player'")]
    public CinemachineVirtualCameraBase playerCamera;
    [Tooltip("Camera to activate during choices, Camera ID 'Choice'")]
    public CinemachineVirtualCameraBase choiceCamera;

    [Header("Animator")]
    [Tooltip("Masukkan Animator milik NPC ini. (Animator Player otomatis terdeteksi)")]
    public Animator npcAnimator;

    [Header("Behavior")]
    [Tooltip("Matikan ini jika NPC sedang tidur atau tidak boleh menghadap ke player saat diajak bicara.")]
    public bool facePlayer = true;

    [Header("Events")]
    [Tooltip("Event dipanggil setelah dialog selesai. Bisa disambungkan ke CompleteQuestProgress di ObjectInteract.")]
    public UnityEvent onDialogueEnd;

    [Header("Quest Integration")]
    [Tooltip("ID objektif yang akan diselesaikan secara otomatis saat dialog berakhir (contoh: obj_BicaraKePelatih)")]
    public string completeObjectiveIdOnEnd;

    [Header("State (Otomatis)")]
    [Tooltip("Sistem akan menyimpan jalur (path) pilihan agar tidak mengulang dari awal jika sudah pernah memilih opsi bersarang.")]
    public System.Collections.Generic.List<int> savedPath = new System.Collections.Generic.List<int>();

    private QuestDialogueOverride? activeOverride;

    // Fungsi ini dipanggil dari UnityEvent OnInteract milik ObjectInteract.cs
    public void StartDialogue()
    {
        if (DialogueManager.Instance == null)
        {
            Debug.LogError("DialogueManager belum ada di scene! Buat GameObject dan tambahkan script DialogueManager.");
            return;
        }

        DialogueData selectedDialogue = dialogue;
        activeOverride = null;

        if (stageOverrides != null && QuestManager.Instance != null)
        {
            foreach (var ov in stageOverrides)
            {
                if (!string.IsNullOrEmpty(ov.requiredActiveObjectiveId)
                    && ov.dialogue != null
                    && QuestManager.Instance.IsObjectiveActive(ov.requiredActiveObjectiveId))
                {
                    selectedDialogue = ov.dialogue;
                    activeOverride = ov;
                    break;
                }
            }
        }

        if (selectedDialogue == null)
        {
            Debug.LogWarning("DialogueData masih kosong di NPC ini!");
            return;
        }

        // Untuk stage override (misal dialog ke-2 setelah berburu), mulai fresh tanpa memakai savedPath dari dialog ke-1
        var pathToUse = activeOverride.HasValue ? null : savedPath;
        System.Action<System.Collections.Generic.List<int>> stateCallback = activeOverride.HasValue ? null : OnDialogueStateChanged;

        DialogueManager.Instance.StartDialogue(selectedDialogue, OnDialogueComplete, npcCamera, playerCamera, choiceCamera, npcAnimator, transform, pathToUse, stateCallback, facePlayer);
    }

    private void OnDialogueStateChanged(System.Collections.Generic.List<int> newPath)
    {
        // Simpan jalur pilihan bersarang
        savedPath = new System.Collections.Generic.List<int>(newPath);
    }

    private void OnDialogueComplete()
    {
        string objToComplete = activeOverride.HasValue
            ? activeOverride.Value.completeObjectiveIdOnEnd
            : completeObjectiveIdOnEnd;
        activeOverride = null;

        if (!string.IsNullOrEmpty(objToComplete) && QuestManager.Instance != null)
        {
            if (QuestManager.Instance.IsObjectiveActive(objToComplete))
            {
                QuestManager.Instance.AddProgress(objToComplete, 1);
            }
        }

        onDialogueEnd?.Invoke();
    }
}
