using System.Collections;
using Cinemachine;
using UnityEngine;
using UnityEngine.AI;
using Wirabaya.UI;

/// <summary>
/// Trigger pada Gerbang Istana Kerajaan (candiBentarMajapahit / kerajaan di Alur 1.unity).
/// Mendeteksi Wirabaya tiba membawa Nenek setelah mengalahkan Raja Babi Hutan,
/// memutar dialog klimaks gerbang istana, lalu memunculkan EndingEpilogueOverlay.
/// </summary>
public class KerajaanGateTrigger : MonoBehaviour
{
    [Header("Quest Gate")]
    public string companionObjectiveId = "obj_BawaNenekKerajaan";
    public string arriveObjectiveId = "obj_TibaGerbangKerajaan";

    [Header("Dialogue & Cameras")]
    public DialogueData gateDialogue;
    public CinemachineVirtualCameraBase gateCamera;
    public CinemachineVirtualCameraBase playerCamera;
    public CinemachineVirtualCameraBase choiceCamera;

    [Header("Nenek & Beacon")]
    public Transform nenekTransform;
    public GameObject beaconMarker;
    public float maxNenekSnapDistance = 9f;
    public AudioClip gateCueClip;

    private bool triggered = false;
    private float nextLockedHintTime = 0f;

    private void Start()
    {
        bool unlocked = IsGatePhaseActive();
        if (beaconMarker != null) beaconMarker.SetActive(unlocked);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (triggered) return;
        if (other == null) return;
        bool isPlayer = other.CompareTag("Player")
            || other.GetComponentInParent<StarterAssets.ThirdPersonController>() != null;
        if (!isPlayer) return;

        TryTriggerRoyalGate();
    }

    public void TryTriggerRoyalGate()
    {
        if (triggered) return;

        if (!IsGatePhaseActive())
        {
            if (Time.unscaledTime >= nextLockedHintTime)
            {
                nextLockedHintTime = Time.unscaledTime + 3.5f;
                if (ChapterBannerUI.Instance != null)
                {
                    ChapterBannerUI.Instance.ShowChapter(
                        "GERBANG ISTANA",
                        "Belum Waktunya ke Kerajaan",
                        "Selesaikan urusan di desa & selamatkan Nenek terlebih dahulu.");
                }
            }
            return;
        }

        triggered = true;
        if (beaconMarker != null) beaconMarker.SetActive(false);

        if (LayeredSfxPlayer.Instance != null)
        {
            LayeredSfxPlayer.Instance.PlayCombinedClip(gateCueClip, "PortalEnter", transform.position, 0.85f, 0.96f, 1.03f, 0f, ignoreListenerPause: true);
        }

        EnsureNenekNearGate();
        CompleteGateObjectives();

        if (DialogueManager.Instance != null && gateDialogue != null)
        {
            var tpc = FindFirstObjectByType<StarterAssets.ThirdPersonController>();
            Transform lookTarget = transform;
            if (playerCamera == null && tpc != null)
            {
                playerCamera = FindPlayerVcam(tpc.transform, "DialogueCam");
            }
            if (choiceCamera == null && tpc != null)
            {
                choiceCamera = FindPlayerVcam(tpc.transform, "MainChoiceCam");
            }
            DialogueManager.Instance.StartDialogue(
                gateDialogue,
                OnGateDialogueEnded,
                gateCamera,
                playerCamera,
                choiceCamera,
                null,
                lookTarget,
                null,
                null,
                rotateNPC: false);
        }
        else
        {
            OnGateDialogueEnded();
        }
    }

    private bool IsGatePhaseActive()
    {
        if (QuestManager.Instance == null) return StoryFlowState.IsPostBossKerajaanPending;
        return QuestManager.Instance.IsObjectiveActive(companionObjectiveId)
            || QuestManager.Instance.IsObjectiveActive(arriveObjectiveId)
            || QuestManager.Instance.HasCompletedObjective(companionObjectiveId);
    }

    private void CompleteGateObjectives()
    {
        if (QuestManager.Instance == null) return;
        if (QuestManager.Instance.IsObjectiveActive(companionObjectiveId))
        {
            QuestManager.Instance.AddProgress(companionObjectiveId, 1);
        }
        if (QuestManager.Instance.IsObjectiveActive(arriveObjectiveId))
        {
            QuestManager.Instance.AddProgress(arriveObjectiveId, 1);
        }
    }

    private void EnsureNenekNearGate()
    {
        if (nenekTransform == null)
        {
            var follower = FindFirstObjectByType<NPCFollower>(FindObjectsInactive.Include);
            if (follower != null) nenekTransform = follower.transform;
        }
        if (nenekTransform == null) return;

        var fol = nenekTransform.GetComponent<NPCFollower>();
        if (fol != null)
        {
            fol.PauseFollowing();
            fol.StopFollowing();
        }

        var tpc = FindFirstObjectByType<StarterAssets.ThirdPersonController>();
        if (tpc != null && Vector3.Distance(nenekTransform.position, tpc.transform.position) > maxNenekSnapDistance)
        {
            Vector3 desired = tpc.transform.position - tpc.transform.right * 1.4f - tpc.transform.forward * 0.6f;
            if (NavMesh.SamplePosition(desired, out NavMeshHit hit, 4f, NavMesh.AllAreas))
            {
                desired = hit.position;
            }
            var agent = nenekTransform.GetComponent<NavMeshAgent>();
            if (agent != null && agent.enabled) agent.Warp(desired);
            else nenekTransform.position = desired;
        }

        Vector3 dirToGate = (transform.position - nenekTransform.position);
        dirToGate.y = 0f;
        if (dirToGate.sqrMagnitude > 0.01f)
        {
            nenekTransform.rotation = Quaternion.LookRotation(dirToGate.normalized);
        }
    }

    private void OnGateDialogueEnded()
    {
        EndingEpilogueOverlay.Show("Main Menu");
    }

    private static CinemachineVirtualCameraBase FindPlayerVcam(Transform root, string vcamName)
    {
        foreach (var vc in root.GetComponentsInChildren<CinemachineVirtualCameraBase>(true))
        {
            if (vc != null && vc.name == vcamName) return vc;
        }
        return null;
    }
}
