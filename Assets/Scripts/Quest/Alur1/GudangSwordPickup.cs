using UnityEngine;

/// <summary>
/// Pengambilan pedang Wirabaya di Gudang setelah kapak digantung.
/// Setelah diambil, pedang terpasang permanen di PlayerControl (tidak bisa di-drop)
/// dan kapak di gudang terkunci menjadi pajangan.
/// </summary>
public class GudangSwordPickup : MonoBehaviour
{
    [Header("References")]
    public GameObject swordVisual;
    public GudangAxeHanger axeHanger;
    public InteractObject interactObject;

    [Header("Quest Progression")]
    public string requireHungObjectiveId = "obj_GantungKapak";
    public string takeSwordObjectiveId = "obj_AmbilPedang";

    private bool isTaken = false;

    private void Awake()
    {
        if (interactObject == null) interactObject = GetComponent<InteractObject>();
        if (axeHanger == null) axeHanger = FindFirstObjectByType<GudangAxeHanger>(FindObjectsInactive.Include);
    }

    public void TryPickupSword()
    {
        if (isTaken) return;

        bool canTake = QuestManager.Instance != null &&
            (QuestManager.Instance.IsObjectiveActive(takeSwordObjectiveId)
             || QuestManager.Instance.HasCompletedObjective(requireHungObjectiveId));

        if (axeHanger != null && !axeHanger.isAxeHung) canTake = false;

        if (!canTake)
        {
            PlayerInteraction.ShowExternalPrompt("Gantung kembali kapak di gudang terlebih dahulu!", 2.2f);
            return;
        }

        var playerItem = FindFirstObjectByType<PlayerItemController>();
        if (playerItem != null && playerItem.currentItem != null && playerItem.currentAmount > 0)
        {
            PlayerInteraction.ShowExternalPrompt($"Lepas {playerItem.currentItem.itemName} [Q] dulu sebelum mengambil pedang!", 2.0f);
            return;
        }

        var pc = FindFirstObjectByType<PlayerControl>();
        if (pc != null)
        {
            pc.requireSwordToAttack = true;
            pc.UnlockWeapon(autoDraw: true);
        }

        if (axeHanger != null)
        {
            axeHanger.LockAsPermanentDisplay();
        }

        isTaken = true;
        if (swordVisual != null) swordVisual.SetActive(false);
        if (interactObject != null)
        {
            interactObject.enabled = false;
            PlayerInteraction.ClearInteractTarget(interactObject);
        }
        foreach (var col in GetComponents<Collider>())
        {
            if (col != null && col.isTrigger) col.enabled = false;
        }

        if (QuestManager.Instance != null && QuestManager.Instance.IsObjectiveActive(takeSwordObjectiveId))
        {
            QuestManager.Instance.AddProgress(takeSwordObjectiveId, 1);
        }

        PlayerInteraction.ShowExternalPrompt("Pedang diambil! Menujulah ke hutan selatan untuk berburu babi.", 2.6f);
    }
}
