using UnityEngine;

/// <summary>
/// Tempat menggantung kapak kembali di Gudang setelah api unggun menyala.
/// Begitu Wirabaya mengambil pedang, kapak terkunci permanen sebagai pajangan dan tidak dapat diambil lagi.
/// </summary>
public class GudangAxeHanger : MonoBehaviour
{
    [Header("References")]
    public GameObject hangingAxeVisual;
    public InteractObject interactObject;

    [Header("Quest Progression")]
    public string requireCampfireObjectiveId = "obj_BuatCampfire";
    public string hangObjectiveId = "obj_GantungKapak";
    public string axeItemObjectiveId = "obj_AmbilKapak";

    public bool isAxeHung { get; private set; }
    public bool isLockedAsDisplay { get; private set; }

    private void Awake()
    {
        if (interactObject == null) interactObject = GetComponent<InteractObject>();
        ApplyVisualState();
    }

    private void ApplyVisualState()
    {
        if (hangingAxeVisual != null)
        {
            hangingAxeVisual.SetActive(isAxeHung || isLockedAsDisplay);
        }
    }

    public void TryHangAxe()
    {
        if (isLockedAsDisplay || isAxeHung)
        {
            PlayerInteraction.ShowExternalPrompt("Kapak sudah tergantung sebagai pajangan di gudang.", 1.8f);
            return;
        }

        bool campfireDone = QuestManager.Instance != null && QuestManager.Instance.HasCompletedObjective(requireCampfireObjectiveId);
        bool hangActive = QuestManager.Instance != null && QuestManager.Instance.IsObjectiveActive(hangObjectiveId);

        if (!campfireDone && !hangActive)
        {
            PlayerInteraction.ShowExternalPrompt("Nyalakan api unggun depan rumah dulu sebelum menggantung kapak!", 2.2f);
            return;
        }

        // Konsumsi kapak jika masih dipegang, atau bersihkan kapak yang sempat dijatuhkan di tanah agar tidak softlock
        var itemCtrl = FindFirstObjectByType<PlayerItemController>();
        if (itemCtrl != null && itemCtrl.currentItem != null && itemCtrl.currentItem.questObjectiveId == axeItemObjectiveId)
        {
            itemCtrl.ConsumeCurrentItem();
        }
        CleanupWorldAxes();

        isAxeHung = true;
        ApplyVisualState();

        if (interactObject != null)
        {
            interactObject.enabled = false;
            PlayerInteraction.ClearInteractTarget(interactObject);
        }

        if (QuestManager.Instance != null && QuestManager.Instance.IsObjectiveActive(hangObjectiveId))
        {
            QuestManager.Instance.AddProgress(hangObjectiveId, 1);
        }

        PlayerInteraction.ShowExternalPrompt("Kapak digantung kembali di gudang! Sekarang ambil pedang.", 2.4f);
    }

    public void LockAsPermanentDisplay()
    {
        isAxeHung = true;
        isLockedAsDisplay = true;
        ApplyVisualState();
        CleanupWorldAxes();

        if (interactObject != null)
        {
            interactObject.enabled = false;
            PlayerInteraction.ClearInteractTarget(interactObject);
        }
        foreach (var col in GetComponents<Collider>())
        {
            if (col != null && col.isTrigger) col.enabled = false;
        }
    }

    private void CleanupWorldAxes()
    {
        var drops = FindObjectsByType<DroppedItem>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        for (int i = 0; i < drops.Length; i++)
        {
            var d = drops[i];
            if (d != null && d.itemData != null && d.itemData.questObjectiveId == axeItemObjectiveId)
            {
                d.gameObject.SetActive(false);
                Destroy(d.gameObject);
            }
        }
    }
}
