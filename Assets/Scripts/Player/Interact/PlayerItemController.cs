using UnityEngine;

public class PlayerItemController : MonoBehaviour
{
    [Header("Current Item")]
    public ItemData currentItem;
    public int currentAmount = 0;

    [Header("Hand Rig")]
    [Tooltip("Transform atau objek di rig tangan Mixamo tempat berkumpulnya semua model 3D item.")]
    public Transform rightHandItemContainer;

    [Header("Controls")]
    public KeyCode dropKey = KeyCode.Q;
    public Transform dropSpawnPoint;

    [Header("Starting Item")]
    [Tooltip("Item bawaan saat scene baru dimulai (kosongkan jika tidak ada)")]
    public ItemData startingItem;
    [Tooltip("Jumlah item bawaan saat scene baru dimulai")]
    public int startingAmount = 1;

    [Header("Animator (Opsional)")]
    public Animator playerAnimator;

    private PlayerControl playerControl;
    private StarterAssets.ThirdPersonController tpc;
    private System.Collections.Generic.List<GameObject> spawnedHandVisuals = new System.Collections.Generic.List<GameObject>();
    private bool handVisualSuspended = false;

    private void Awake()
    {
        playerControl = GetComponent<PlayerControl>();
        tpc = GetComponent<StarterAssets.ThirdPersonController>();
    }

    private void Start()
    {
        // Inisialisasi item awal jika ada
        if (startingItem != null && currentItem == null)
        {
            PickupItem(startingItem, startingAmount);
        }
        else
        {
            UpdateHandVisual();
        }
    }

    private void Update()
    {
        // Fitur Drop Item (diblokir saat pause atau movement terkunci seperti cutscene/dialog)
        bool canDrop = Time.timeScale > 0f && !handVisualSuspended && (tpc == null || !tpc.DisableMovement);
        if (canDrop && Input.GetKeyDown(dropKey))
        {
            if (currentItem != null && currentAmount > 0)
            {
                DropItems();
            }
            else if (playerControl != null && playerControl.hasSwordEquipped)
            {
                PlayerInteraction.ShowExternalPrompt("Pedang tidak bisa dijatuhkan! Tekan [R] untuk sarungkan.", 1.8f);
            }
        }

        // Sinkronisasi status memegang item ke PlayerControl
        if (playerControl != null)
        {
            playerControl.isHoldingItem = (currentItem != null && currentAmount > 0);
        }

#if UNITY_EDITOR
        // Fitur Live Update: Agar kamu bisa melihat perubahan posisi kayu secara langsung (Realtime) saat mengubah nilai di ScriptableObject
        if (currentItem != null && currentAmount > 1 && spawnedHandVisuals.Count > 0)
        {
            if (!string.IsNullOrEmpty(currentItem.heldModelName))
            {
                Transform heldModel = rightHandItemContainer.Find(currentItem.heldModelName);
                if (heldModel != null)
                {
                    for (int i = 0; i < spawnedHandVisuals.Count; i++)
                    {
                        if (spawnedHandVisuals[i] != null)
                        {
                            int stackIndex = i + 1;
                            Vector3 localOffset = new Vector3(
                                stackIndex * currentItem.handStackOffset.x,
                                stackIndex * currentItem.handStackOffset.y,
                                stackIndex * currentItem.handStackOffset.z
                            );
                            spawnedHandVisuals[i].transform.position = heldModel.position + (heldModel.rotation * localOffset);
                        }
                    }
                }
            }
        }
#endif
    }

    public bool CanPickup(ItemData item, int amount)
    {
        // Jika item adalah senjata, pastikan belum punya senjata
        if (item.itemType == ItemType.Weapon)
        {
            return (playerControl != null && !playerControl.hasSwordEquipped);
        }

        // Jika tangan kosong, bisa ambil
        if (currentItem == null || currentAmount == 0) return true;

        // Jika tangan memegang item yang sama dan masih ada slot stack, bisa ambil
        if (currentItem == item && currentAmount + amount <= currentItem.maxStackSize) return true;

        return false;
    }

    public void PickupItem(ItemData item, int amount, bool isFromPlayerDrop = false)
    {
        // Quest Integration: Lakukan ini pertama kali agar item bertipe Weapon tetap terhitung questnya
        // Pastikan hanya menambah quest jika bukan hasil drop dari pemain
        if (!isFromPlayerDrop && QuestManager.Instance != null && !string.IsNullOrEmpty(item.questObjectiveId))
        {
            QuestManager.Instance.AddProgress(item.questObjectiveId, amount);
        }

        if (item.itemType == ItemType.Weapon)
        {
            if (playerControl != null)
            {
                bool isAxe = (!string.IsNullOrEmpty(item.itemName)
                    && (item.itemName.IndexOf("kapak", System.StringComparison.OrdinalIgnoreCase) >= 0
                        || item.itemName.IndexOf("axe", System.StringComparison.OrdinalIgnoreCase) >= 0))
                    || (!string.IsNullOrEmpty(item.heldModelName)
                    && (item.heldModelName.IndexOf("kapak", System.StringComparison.OrdinalIgnoreCase) >= 0
                        || item.heldModelName.IndexOf("axe", System.StringComparison.OrdinalIgnoreCase) >= 0));
                playerControl.UnlockWeapon(autoDraw: isAxe);
                Debug.Log($"Weapon picked up and unlocked: {item.itemName} (autoDraw:{isAxe})");
            }
            return;
        }

        // Jika pemain memegang kapak/senjata saat memungut item sumber daya, sarungkan otomatis agar tidak tumpang tindih di tangan.
        if (playerControl != null && playerControl.hasSwordEquipped && !playerControl.isSwordSheathed)
        {
            playerControl.ForceSheathImmediate();
        }

        if (currentItem == null || currentAmount == 0)
        {
            currentItem = item;
            currentAmount = amount;
        }
        else if (currentItem == item)
        {
            currentAmount += amount;
            currentAmount = Mathf.Min(currentAmount, currentItem.maxStackSize);
        }

        Debug.Log($"Picked up {amount} {item.itemName}. Total: {currentAmount}");
        UpdateHandVisual();
    }

    private void DropItems()
    {
        if (currentItem == null || currentItem.droppedPrefab == null) return;

        Vector3 spawnPos = transform.position + transform.forward * 1f + Vector3.up * 1f;
        if (dropSpawnPoint != null) spawnPos = dropSpawnPoint.position;

        // Munculkan item yang jatuh
        GameObject droppedObj = Instantiate(currentItem.droppedPrefab, spawnPos, transform.rotation);
        DroppedItem droppedItem = droppedObj.GetComponent<DroppedItem>();
        if (droppedItem != null)
        {
            droppedItem.isPlayerDrop = true;
            droppedItem.itemData = currentItem;
            droppedItem.amount = currentAmount;
        }

        Debug.Log($"Dropped {currentAmount} {currentItem.itemName}.");

        // Matikan parameter animasi di Animator (jika ada) sebelum mengosongkan item
        if (playerAnimator != null && !string.IsNullOrEmpty(currentItem.holdingAnimatorParameter))
        {
            playerAnimator.SetBool(currentItem.holdingAnimatorParameter, false);
        }

        // Kosongkan tangan
        currentItem = null;
        currentAmount = 0;
        
        UpdateHandVisual();
    }

    private void UpdateHandVisual()
    {
        if (rightHandItemContainer == null) return;

        // Bersihkan tumpukan visual sebelumnya (jika ada)
        foreach (GameObject spawned in spawnedHandVisuals)
        {
            if (spawned != null) Destroy(spawned);
        }
        spawnedHandVisuals.Clear();

        // Matikan visual item di tangan terlebih dahulu (lewati tulang jari mixamorig & HandSocket, serta kapak aktif jika tidak sedang membawa item)
        bool keepActiveWeaponVisual = !handVisualSuspended
            && (currentItem == null || currentAmount == 0)
            && playerControl != null
            && playerControl.hasSwordEquipped
            && !playerControl.isSwordSheathed
            && playerControl.SwordInHand != null;

        foreach (Transform child in rightHandItemContainer)
        {
            if (child.name.StartsWith("mixamorig:") || child.name == "HandSocket")
            {
                continue;
            }
            if (keepActiveWeaponVisual && child.gameObject == playerControl.SwordInHand)
            {
                continue;
            }
            child.gameObject.SetActive(false);
        }

        if (handVisualSuspended)
        {
            if (playerAnimator != null && currentItem != null && !string.IsNullOrEmpty(currentItem.holdingAnimatorParameter))
            {
                playerAnimator.SetBool(currentItem.holdingAnimatorParameter, false);
            }
            return;
        }

        if (currentItem != null && currentAmount > 0)
        {
            // Update Animator jika ada parameternya
            if (playerAnimator != null && !string.IsNullOrEmpty(currentItem.holdingAnimatorParameter))
            {
                playerAnimator.SetBool(currentItem.holdingAnimatorParameter, true);
            }

            // Cari model dasar
            if (!string.IsNullOrEmpty(currentItem.heldModelName))
            {
                Transform heldModel = rightHandItemContainer.Find(currentItem.heldModelName);
                if (heldModel != null)
                {
                    heldModel.gameObject.SetActive(true);

                    // Buat tumpukan visual jika amount > 1 dan fitur diaktifkan
                    if (currentItem.enableVisualStacking && currentAmount > 1)
                    {
                        int visualCount = Mathf.Min(currentAmount, currentItem.maxVisualStack);
                        for (int i = 1; i < visualCount; i++)
                        {
                            GameObject newVisual = Instantiate(heldModel.gameObject, rightHandItemContainer);
                            newVisual.SetActive(true);
                            
                            // Gunakan offset khusus tangan yang menumpuk lurus (tanpa zig-zag)
                            Vector3 localOffset = new Vector3(
                                i * currentItem.handStackOffset.x,
                                i * currentItem.handStackOffset.y,
                                i * currentItem.handStackOffset.z
                            );

                            // Mengalikan rotasi dengan offset agar posisinya mengikuti arah kayu,
                            // NAMUN tidak terpengaruh oleh skala kayu yang mengecil (misal scale 0.01).
                            // Ini menjamin kayunya pasti bergeser sejauh nilai di Inspector (dalam hitungan meter).
                            newVisual.transform.position = heldModel.position + (heldModel.rotation * localOffset);
                            newVisual.transform.localRotation = heldModel.localRotation;
                            newVisual.transform.localScale = heldModel.localScale;

                            spawnedHandVisuals.Add(newVisual);
                        }
                    }
                }
                else
                {
                    Debug.LogWarning($"Tidak menemukan model dengan nama '{currentItem.heldModelName}' di dalam {rightHandItemContainer.name}!");
                }
            }
        }
    }

    // [New] Fungsi untuk menghapus item dari tangan (contoh: saat selesai dimasak/dipakai)
    public void ConsumeCurrentItem()
    {
        if (currentItem == null) return;

        // Matikan parameter animasi di Animator (jika ada) sebelum mengosongkan item
        if (playerAnimator != null && !string.IsNullOrEmpty(currentItem.holdingAnimatorParameter))
        {
            playerAnimator.SetBool(currentItem.holdingAnimatorParameter, false);
        }

        currentItem = null;
        currentAmount = 0;
        UpdateHandVisual();
        
        if (playerControl != null)
        {
            playerControl.isHoldingItem = false;
        }
    }

    /// <summary>
    /// Menyembunyikan/memunculkan kembali visual item di tangan sementara (misal saat menebang pohon dengan kapak).
    /// </summary>
    public void SuspendHandVisualForTool(bool suspended)
    {
        handVisualSuspended = suspended;
        UpdateHandVisual();
    }

    /// <summary>
    /// True jika player sedang memegang item bertipe/nama yang cocok dan jumlahnya minimal 1.
    /// </summary>
    public bool IsHoldingItemNamed(string keyword)
    {
        if (currentItem == null || currentAmount <= 0) return false;
        if (string.IsNullOrEmpty(keyword)) return true;

        return (!string.IsNullOrEmpty(currentItem.itemName) && currentItem.itemName.IndexOf(keyword, System.StringComparison.OrdinalIgnoreCase) >= 0)
            || (!string.IsNullOrEmpty(currentItem.heldModelName) && currentItem.heldModelName.IndexOf(keyword, System.StringComparison.OrdinalIgnoreCase) >= 0)
            || currentItem.name.IndexOf(keyword, System.StringComparison.OrdinalIgnoreCase) >= 0;
    }

    /// <summary>
    /// Mengurangi jumlah item yang dipegang sebanyak 1 buah dan memperbarui visual tangan.
    /// </summary>
    public bool ConsumeOneItem()
    {
        if (currentItem == null || currentAmount <= 0) return false;

        currentAmount--;
        if (currentAmount <= 0)
        {
            ConsumeCurrentItem();
        }
        else
        {
            UpdateHandVisual();
        }
        return true;
    }
}
