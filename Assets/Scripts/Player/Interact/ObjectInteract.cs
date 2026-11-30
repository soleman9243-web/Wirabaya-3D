using UnityEngine;
using UnityEngine.Events;

public class InteractObject : MonoBehaviour
{
    [Header("Interaction")]
    public string interactionText = "Interact";
    [Tooltip("Centang ini jika kamu ingin interaksi menggunakan sistem Area (tanpa dibidik). Biarkan kosong jika ingin dibidik pakai Raycast.")]
    public bool useAreaTrigger = false;
    [Tooltip("Jika true, tetap bisa dideteksi lewat bidikan raycast dekat maupun trigger.")]
    public bool allowBothRaycastAndTrigger = false;
    public UnityEvent onInteract;

    [Header("Story (Optional)")]
    public StoryEvent storyEvent;

    [Header("Quest")]
    public string objectiveId;
    public int questAmount = 1;

    [Header("Lock Requirement (Opsional)")]
    [Tooltip("Isi dengan ID objektif (misal obj_Campfire) agar objek/NPC ini HANYA BISA diinteract SETELAH objektif tersebut selesai/mencapai progres.")]
    public string requireCompletedObjectiveId;
    [Tooltip("Jika > 0, cukup progres requireCompletedObjectiveId mencapai nilai ini (tanpa menunggu selesai penuh). 0 = wajib selesai penuh.")]
    public int requireMinObjectiveProgress = 0;
    [Tooltip("Centang jika interaksi ini hanya muncul & bisa dilakukan saat player memegang kapak (otomatis aktif jika terkait CuttableTree).")]
    public bool requireAxe = false;

    [Header("Minigame (Optional)")]
    public bool useMinigame;
    public bool disableQuestProgressUntilMinigameComplete = true;

    private bool _cachedRequiresAxe;
    private bool _hasEvaluatedAxeReq;
    private StarterAssets.ThirdPersonController _cachedPlayerTpc;

    private void Awake()
    {             
        // Otomatis matikan efek Outline di awal agar tidak perlu repot uncheck manual di Inspector
        Outline outline = GetComponent<Outline>();
        if (outline == null) outline = GetComponentInChildren<Outline>();

        if (outline != null)
        {
            outline.enabled = false;
        }
    }

    private bool RequiresAxe()
    {
        if (requireAxe) return true;
        if (!_hasEvaluatedAxeReq)
        {
            _hasEvaluatedAxeReq = true;
            _cachedRequiresAxe = GetComponent<CuttableTree>() != null
                || GetComponentInParent<CuttableTree>() != null
                || HasCuttableTreePersistentTarget();
        }
        return _cachedRequiresAxe;
    }

    private bool HasCuttableTreePersistentTarget()
    {
        if (onInteract == null) return false;
        int count = onInteract.GetPersistentEventCount();
        for (int i = 0; i < count; i++)
        {
            if (onInteract.GetPersistentTarget(i) is CuttableTree)
            {
                return true;
            }
        }
        return false;
    }

    public bool CanInteractNow(StarterAssets.ThirdPersonController playerTpc = null)
    {
        // Cek apakah interaksi ini dikunci oleh syarat objektif tertentu
        if (!string.IsNullOrEmpty(requireCompletedObjectiveId) && QuestManager.Instance != null)
        {
            if (!QuestManager.Instance.HasObjectiveProgress(requireCompletedObjectiveId, requireMinObjectiveProgress))
            {
                return false;
            }
        }

        if (RequiresAxe())
        {
            if (playerTpc == null)
            {
                if (_cachedPlayerTpc == null)
                {
                    _cachedPlayerTpc = FindFirstObjectByType<StarterAssets.ThirdPersonController>();
                }
                playerTpc = _cachedPlayerTpc;
            }

            if (playerTpc == null || !playerTpc.HasAxeAccess())
            {
                return false;
            }
        }

        return true;
    }

    public string GetInteractionText() => GetInteractionText(null);

    public string GetInteractionText(StarterAssets.ThirdPersonController playerTpc)
    {
        if (!CanInteractNow(playerTpc))
        {
            return string.Empty; // Sembunyikan teks interact & outline karena syarat belum terpenuhi
        }

        return interactionText;
    }

    public void Interact() => Interact(null);

    public void Interact(StarterAssets.ThirdPersonController playerTpc)
    {
        // Cek gembok objektif & kapak
        if (!CanInteractNow(playerTpc))
        {
            Debug.Log("Interaksi diblokir! Syarat objektif/kapak belum terpenuhi.");
            return;
        }

        Debug.Log("INTERACT: " + gameObject.name);

        onInteract?.Invoke();

        if (storyEvent != null)
        {
            Debug.Log("TRIGGER STORY EVENT");
            storyEvent.Trigger();
            return;
        }

        if (useMinigame)
        {
            // MinigameManager.Instance.StartMinigame(this);
            Debug.Log("MINIGAME TRIGGERED");
            return;
        }
        CompleteQuestProgress();
    }

    public void CompleteQuestProgress()
    {
        if (!string.IsNullOrEmpty(objectiveId))
        {
            QuestManager.Instance.AddProgress(objectiveId, questAmount);
        }
    }
}    