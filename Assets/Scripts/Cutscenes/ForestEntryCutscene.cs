using System.Collections;
using Cinemachine;
using StarterAssets;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Mengelola barrier 4TH WALL antara halaman rumah Nenek dan kawasan hutan,
/// serta menjalankan cutscene + notifikasi GoW Aksara Jawa -> Alfabet saat Wirabaya melangkah ke hutan.
/// </summary>
public class ForestEntryCutscene : MonoBehaviour
{
    [Header("Barrier & Trigger")]
    [Tooltip("Collider solid pada 4TH WALL yang menahan player sebelum punya pedang.")]
    public Collider solidBarrierCollider;
    [Tooltip("Trigger area tepat di depan gerbang hutan untuk memicu cutscene setelah pedang diambil.")]
    public Collider cutsceneTriggerCollider;

    [Header("Prerequisite")]
    public string requiredSwordObjectiveId = "obj_AmbilPedang";
    public string blockedPrompt = "Selesaikan persiapan & ambil pedang di gudang sebelum memasuki hutan!";

    [Header("Cutscene Camera & Movement")]
    public CinemachineVirtualCameraBase forestCamera;
    public int forestCameraPriority = 115;
    public CinemachineVirtualCameraBase gameplayFollowCamera;
    public Vector3 forestWalkTarget;
    public float walkSpeed = 2.1f;
    public float postBannerHoldSeconds = 2.6f;

    [Header("GoW Region Discovery Banner")]
    public string regionHeader = "WILAYAH: DITEMUKAN";
    public string regionAksara = "ꦲꦭꦱ꧀ ꦮꦤꦒꦶꦫꦶ";
    public string regionLatin = "ALAS WANAGIRI";
    public string regionSubtitle = "Hutan Belantara — Sarang Babi Hutan Liar";

    [Header("Quest Progression")]
    public string completeObjectiveId = "obj_CariBabi";
    public string cookedObjectiveId = "obj_NyalakanApi";
    public string returnBlockedPrompt = "Kalahkan babi hutan & bawa daging mentah sebelum kembali ke rumah!";

    [Header("Forest Optimization & Return Lock")]
    [Tooltip("Objek rumah/gudang yang collider-nya dimatikan selama wirabaya bertarung di hutan agar lebih ringan.")]
    public Transform[] houseRootsToOptimize;

    private bool hasPlayed = false;
    private bool inForestPhase = false;
    private bool houseCollidersDisabled = false;
    private bool holdingLock = false;
    private float lastPromptTime = -10f;
    private PlayerControl playerControl;
    private PlayerItemController playerItemController;
    private readonly System.Collections.Generic.List<Collider> disabledHomeColliders = new System.Collections.Generic.List<Collider>();

    private void Awake()
    {
        if (cutsceneTriggerCollider == null) cutsceneTriggerCollider = GetComponent<Collider>();
        playerControl = FindFirstObjectByType<PlayerControl>(FindObjectsInactive.Include);
        playerItemController = FindFirstObjectByType<PlayerItemController>(FindObjectsInactive.Include);
        if (forestCamera != null) forestCamera.Priority = 0;
        RefreshBarrierState();
    }

    private void OnDestroy()
    {
        SetHomeCollidersEnabled(true);
        ReleaseCutsceneLock();
    }

    private void BeginCutsceneLock()
    {
        if (holdingLock) return;
        holdingLock = true;
        CutsceneLock.Begin();
    }

    private void ReleaseCutsceneLock()
    {
        if (!holdingLock) return;
        holdingLock = false;
        CutsceneLock.End();
    }

    private bool IsForestUnlocked()
    {
        if (playerControl == null) playerControl = FindFirstObjectByType<PlayerControl>(FindObjectsInactive.Include);
        if (playerControl != null && playerControl.hasSwordEquipped) return true;
        if (QuestManager.Instance != null && QuestManager.Instance.HasCompletedObjective(requiredSwordObjectiveId)) return true;
        return false;
    }

    private bool IsCarryingMeatOrCookDone()
    {
        if (QuestManager.Instance != null && QuestManager.Instance.HasCompletedObjective(cookedObjectiveId)) return true;
        if (playerItemController == null) playerItemController = FindFirstObjectByType<PlayerItemController>(FindObjectsInactive.Include);
        if (playerItemController != null && playerItemController.currentItem != null && playerItemController.currentAmount > 0)
        {
            if (playerItemController.currentItem.itemName.IndexOf("daging", System.StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return true;
            }
        }
        return false;
    }

    private void SetHomeCollidersEnabled(bool enable)
    {
        if (!enable)
        {
            if (houseCollidersDisabled) return;
            disabledHomeColliders.Clear();
            if (houseRootsToOptimize != null)
            {
                for (int r = 0; r < houseRootsToOptimize.Length; r++)
                {
                    Transform root = houseRootsToOptimize[r];
                    if (root == null) continue;
                    var cols = root.GetComponentsInChildren<Collider>(true);
                    for (int c = 0; c < cols.Length; c++)
                    {
                        if (cols[c] != null && cols[c].enabled)
                        {
                            cols[c].enabled = false;
                            disabledHomeColliders.Add(cols[c]);
                        }
                    }
                }
            }
            houseCollidersDisabled = true;
            Debug.Log($"[ForestEntryCutscene] Optimalisasi aktif: {disabledHomeColliders.Count} collider rumah/gudang dimatikan selama di hutan.");
        }
        else
        {
            if (!houseCollidersDisabled) return;
            for (int i = 0; i < disabledHomeColliders.Count; i++)
            {
                if (disabledHomeColliders[i] != null) disabledHomeColliders[i].enabled = true;
            }
            disabledHomeColliders.Clear();
            houseCollidersDisabled = false;
            Debug.Log("[ForestEntryCutscene] Collider rumah/gudang diaktifkan kembali untuk memasak & masuk rumah.");
        }
    }

    private void RefreshBarrierState()
    {
        if (solidBarrierCollider == null) return;

        if (!hasPlayed)
        {
            solidBarrierCollider.enabled = !IsForestUnlocked();
            return;
        }

        if (inForestPhase)
        {
            bool canReturn = IsCarryingMeatOrCookDone();
            if (canReturn)
            {
                solidBarrierCollider.enabled = false;
                SetHomeCollidersEnabled(true);
                inForestPhase = false;
                PlayerInteraction.ShowExternalPrompt("Daging dibawa! Kembali ke rumah & bakar di api unggun.", 2.6f);
            }
            else
            {
                solidBarrierCollider.enabled = true;
            }
        }
    }

    private void Update()
    {
        RefreshBarrierState();
    }

    private void OnTriggerEnter(Collider other)
    {
        HandlePlayerOverlap(other);
    }

    private void OnTriggerStay(Collider other)
    {
        HandlePlayerOverlap(other);
    }

    private void HandlePlayerOverlap(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        if (!IsForestUnlocked())
        {
            if (Time.time - lastPromptTime > 2.2f)
            {
                lastPromptTime = Time.time;
                PlayerInteraction.ShowExternalPrompt(blockedPrompt, 2.0f);
            }
            return;
        }

        if (hasPlayed)
        {
            if (inForestPhase && !IsCarryingMeatOrCookDone() && Time.time - lastPromptTime > 2.2f)
            {
                lastPromptTime = Time.time;
                PlayerInteraction.ShowExternalPrompt(returnBlockedPrompt, 2.2f);
            }
            return;
        }

        hasPlayed = true;
        StartCoroutine(PlayCutsceneRoutine(other.transform));
    }

    private IEnumerator PlayCutsceneRoutine(Transform playerTr)
    {
        BeginCutsceneLock();

        var tpc = playerTr.GetComponent<ThirdPersonController>();
        var cc = playerTr.GetComponent<CharacterController>();
        var pi = playerTr.GetComponent<PlayerInput>();
        var si = playerTr.GetComponent<StarterAssetsInputs>();
        var anim = playerTr.GetComponent<Animator>();
        var pc = playerTr.GetComponent<PlayerControl>();
        var inter = playerTr.GetComponent<PlayerInteraction>();

        if (si != null)
        {
            si.move = Vector2.zero;
            si.look = Vector2.zero;
            si.jump = false;
            si.sprint = false;
            si.cursorInputForLook = false;
        }
        if (pi != null) pi.enabled = false;
        if (tpc != null) { tpc.DisableMovement = true; tpc.ResetVerticalVelocity(); tpc.enabled = false; }
        if (pc != null) pc.enabled = false;
        if (inter != null) inter.enabled = false;

        if (forestCamera != null)
        {
            forestCamera.PreviousStateIsValid = false;
            forestCamera.Priority = forestCameraPriority;
        }

        // Jalan pelan masuk ke gerbang hutan agar terasa sinematik
        float timeout = 3.2f;
        float timer = 0f;
        while (timer < timeout)
        {
            timer += Time.deltaTime;
            Vector3 cur = playerTr.position;
            Vector3 flat = new Vector3(forestWalkTarget.x - cur.x, 0f, forestWalkTarget.z - cur.z);
            float dist = flat.magnitude;
            if (dist <= 0.15f) break;

            Vector3 dir = flat / dist;
            playerTr.rotation = Quaternion.Slerp(playerTr.rotation, Quaternion.LookRotation(dir), Time.deltaTime * 8f);
            Vector3 next = Vector3.MoveTowards(cur, new Vector3(forestWalkTarget.x, cur.y, forestWalkTarget.z), walkSpeed * Time.deltaTime);
            if (cc != null && cc.enabled) cc.Move(next - cur);
            else playerTr.position = next;

            if (anim != null)
            {
                anim.SetBool("Grounded", true);
                anim.SetFloat("Speed", walkSpeed);
                anim.SetFloat("MotionSpeed", 1f);
            }
            yield return null;
        }

        if (anim != null)
        {
            anim.SetFloat("Speed", 0f);
            anim.SetFloat("MotionSpeed", 1f);
        }

        // Putar notifikasi GoW Aksara Jawa -> Alfabet saat menjejakkan kaki di hutan
        if (RegionDiscoveryUI.Instance != null)
        {
            RegionDiscoveryUI.Instance.Show(regionHeader, regionAksara, regionLatin, regionSubtitle);
        }
        else if (ChapterBannerUI.Instance != null)
        {
            ChapterBannerUI.Instance.ShowChapter(regionHeader, regionLatin, regionSubtitle, regionAksara);
        }

        yield return new WaitForSeconds(postBannerHoldSeconds);

        // Kembalikan kamera menghadap hutan selatan
        if (tpc != null)
        {
            Vector3 southDir = (forestWalkTarget - transform.position);
            southDir.y = 0f;
            float yaw = southDir.sqrMagnitude > 0.01f
                ? Quaternion.LookRotation(southDir.normalized).eulerAngles.y
                : playerTr.eulerAngles.y;
            tpc.SetCameraTargetAngles(yaw, 14f);
        }

        if (forestCamera != null) forestCamera.Priority = 0;
        if (gameplayFollowCamera != null) gameplayFollowCamera.PreviousStateIsValid = false;

        yield return new WaitForSeconds(0.55f);

        if (si != null)
        {
            si.move = Vector2.zero;
            si.look = Vector2.zero;
            si.cursorInputForLook = true;
            si.cursorLocked = true;
        }
        if (tpc != null) { tpc.enabled = true; tpc.DisableMovement = false; tpc.ResetVerticalVelocity(); }
        if (pi != null) pi.enabled = true;
        if (pc != null) pc.enabled = true;
        if (inter != null) inter.enabled = true;

        ReleaseCutsceneLock();

        // Aktifkan optimalisasi: matikan collider sekitar rumah & tutup jalan kembali sampai membawa daging
        if (!IsCarryingMeatOrCookDone())
        {
            inForestPhase = true;
            SetHomeCollidersEnabled(true); // ensure clean base
            SetHomeCollidersEnabled(false);
            if (solidBarrierCollider != null) solidBarrierCollider.enabled = true;
        }

        if (!string.IsNullOrEmpty(completeObjectiveId) && QuestManager.Instance != null)
        {
            if (QuestManager.Instance.IsObjectiveActive(completeObjectiveId))
            {
                QuestManager.Instance.AddProgress(completeObjectiveId, 1);
            }
        }
    }
}
