using UnityEngine;

public class CampfireBlueprint : MonoBehaviour
{
    [Header("Quest Settings")]
    public string requireObjectiveId;
    [Tooltip("Minimal progres requireObjectiveId agar hologram muncul & bisa diisi (misal 1 pohon ditebang). 0 = wajib selesai penuh.")]
    public int requireObjectiveMinProgress = 1;
    public string completeObjectiveId = "build_campfire";

    [Header("Consumption & Progress")]
    [Tooltip("Jika aktif, tiap potongan kayu menambah 1 progres ke completeObjectiveId (selaras targetAmount=5).")]
    public bool progressPerPiece = false;

    [Tooltip("Jika aktif, interaksi menuntut pemain memegang kayu dan mengonsumsi 1 kayu tiap potongan.")]
    public bool requireAndConsumeHeldWood = false;
    public string requiredWoodKeyword = "kayu";

    [Header("Visuals")]
    public GameObject[] hologramPieces;
    public GameObject[] woodPieces;
    public GameObject finalCampfire;

    private int currentStep = 0;
    private PlayerItemController cachedPlayerItem;

    private void Start()
    {
        if (woodPieces != null)
        {
            foreach (var wood in woodPieces) if (wood != null) wood.SetActive(false);
        }
        if (finalCampfire != null) finalCampfire.SetActive(false);

        if (hologramPieces != null)
        {
            foreach (var holo in hologramPieces) if (holo != null) holo.SetActive(true);
        }

        gameObject.SetActive(false);

        if (QuestManager.Instance != null)
        {
            QuestManager.Instance.onQuestUpdated.AddListener(CheckIfCanAppear);
            if (QuestManager.Instance.currentQuest != null)
            {
                CheckIfCanAppear(QuestManager.Instance.currentQuest.data);
            }
        }
    }

    private void CheckIfCanAppear(QuestData data)
    {
        if (gameObject.activeSelf) return;
        if (QuestManager.Instance == null || QuestManager.Instance.currentQuest == null) return;

        if (string.IsNullOrEmpty(requireObjectiveId))
        {
            gameObject.SetActive(true);
            return;
        }

        if (QuestManager.Instance.HasObjectiveProgress(requireObjectiveId, requireObjectiveMinProgress))
        {
            gameObject.SetActive(true);
        }
    }

    public void PlaceWoodVisual()
    {
        if (woodPieces == null || hologramPieces == null) return;
        if (currentStep >= woodPieces.Length || currentStep >= hologramPieces.Length) return;

        if (requireAndConsumeHeldWood)
        {
            if (cachedPlayerItem == null)
            {
                cachedPlayerItem = FindFirstObjectByType<PlayerItemController>();
            }
            if (cachedPlayerItem == null || !cachedPlayerItem.IsHoldingItemNamed(requiredWoodKeyword) || !cachedPlayerItem.ConsumeOneItem())
            {
                Debug.LogWarning("CampfireBlueprint: Pemain perlu memegang kayu untuk membangun api unggun!");
                PlayerInteraction.ShowExternalPrompt("Pegang Kayu dulu! (Tebang pohon & lepas kapak [Q])", 2.0f);
                return;
            }
        }

        if (woodPieces[currentStep] != null) woodPieces[currentStep].SetActive(true);
        if (hologramPieces[currentStep] != null) hologramPieces[currentStep].SetActive(false);

        currentStep++;

        if (currentStep >= woodPieces.Length)
        {
            FinishBuilding();
        }
        else if (requireAndConsumeHeldWood && cachedPlayerItem != null && cachedPlayerItem.currentAmount <= 0)
        {
            PlayerInteraction.ShowExternalPrompt($"Kayu terpasang ({currentStep}/{woodPieces.Length}). Tebang pohon lagi untuk sisa kayu!", 2.4f);
        }

        if (progressPerPiece && QuestManager.Instance != null && !string.IsNullOrEmpty(completeObjectiveId))
        {
            QuestManager.Instance.AddUnlockedObjectiveProgress(completeObjectiveId, 1, requireObjectiveId, requireObjectiveMinProgress);
        }
    }

    private void FinishBuilding()
    {
        if (woodPieces != null)
        {
            foreach (var wood in woodPieces) if (wood != null) wood.SetActive(false);
        }

        if (finalCampfire != null) finalCampfire.SetActive(true);

        var col = GetComponent<Collider>();
        if (col != null) col.enabled = false;

        if (!progressPerPiece && QuestManager.Instance != null && !string.IsNullOrEmpty(completeObjectiveId) && QuestManager.Instance.IsObjectiveActive(completeObjectiveId))
        {
            QuestManager.Instance.AddProgress(completeObjectiveId, 1);
        }
    }

    private void OnDestroy()
    {
        if (QuestManager.Instance != null)
        {
            QuestManager.Instance.onQuestUpdated.RemoveListener(CheckIfCanAppear);
        }
    }
}