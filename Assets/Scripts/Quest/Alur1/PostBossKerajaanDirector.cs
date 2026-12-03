using System.Collections;
using Cinemachine;
using UnityEngine;
using UnityEngine.AI;
using Wirabaya.UI;

/// <summary>
/// Mengatur fase pasca-kemenangan Boss Raja Babi Hutan di Alur 1.unity:
/// 1. Melewati cutscene pembuka pintu & langsung memulai Quest 7 (QAlur1_Quest7_Kerajaan).
/// 2. Menempatkan Nenek siap menerima Sari Bunga Penawar (obj_AntarBungaNenek).
/// 3. Mengaktifkan pendampingan Nenek menuju Gerbang Kerajaan (candiBentarMajapahit / kerajaan).
/// </summary>
public class PostBossKerajaanDirector : MonoBehaviour
{
    [Header("Quest & Dialogues")]
    public QuestData postBossQuest;
    public DialogueData nenekObatDialogue;
    public DialogueData gerbangKerajaanDialogue;
    public ChapterDefinition act1Chapter;

    [Header("Scene Actors & Positions")]
    public Vector3 playerSpawnPos;
    public Quaternion playerSpawnRot = Quaternion.identity;
    public GameObject nenekObject;
    public Vector3 nenekOutsidePos;
    public Quaternion nenekOutsideRot = Quaternion.identity;
    public RuntimeAnimatorController nenekStandAnimator;
    public KerajaanGateTrigger kerajaanGateTrigger;

    [Header("Village Road Departure -> Royal Courtyard")]
    public Transform roadDeparturePoint;
    public GameObject roadDepartureBeacon;
    public float roadDepartureRadius = 5.5f;
    public Vector3 royalApproachPos;
    public Quaternion royalApproachRot = Quaternion.identity;

    [Header("Feedback")]
    public GameObject healVfxPrefab;
    public AudioClip healClip;

    private bool activated = false;
    private bool companionStarted = false;
    private bool departedToRoyalGate = false;
    private bool travelInProgress = false;
    private Transform playerTf;
    private NavMeshAgent nenekAgent;
    private NPCFollower nenekFollower;
    private Animator nenekAnimator;

    public bool IsActivated => activated;
    public bool IsCompanionStarted => companionStarted;
    public bool HasDepartedToRoyalGate => departedToRoyalGate;

    private void Start()
    {
        if (StoryFlowState.IsPostBossKerajaanPending &&
            (SaveManager.Instance == null || !SaveManager.Instance.IsRestoringSave))
        {
            ActivatePostBossPhase();
        }
    }

    public void ActivateFromSave()
    {
        if (activated) return;
        activated = true;
        HookQuestListener();

        var qm = QuestManager.Instance ?? FindFirstObjectByType<QuestManager>(FindObjectsInactive.Include);
        bool needCompanionNow = qm != null &&
            (qm.IsObjectiveActive("obj_BawaNenekKerajaan") || qm.IsObjectiveActive("obj_TibaGerbangKerajaan"));

        if (roadDepartureBeacon != null) roadDepartureBeacon.SetActive(false);
        if (kerajaanGateTrigger != null && kerajaanGateTrigger.beaconMarker != null)
            kerajaanGateTrigger.beaconMarker.SetActive(false);

        var tpc = FindFirstObjectByType<StarterAssets.ThirdPersonController>();
        if (tpc != null)
        {
            playerTf = tpc.transform;
            if (kerajaanGateTrigger != null &&
                Vector3.Distance(playerTf.position, kerajaanGateTrigger.transform.position) < 85f)
            {
                departedToRoyalGate = true;
            }
        }

        PrepareNenekActor(moveToOutsideSpot: false);
        if (needCompanionNow)
        {
            StartCoroutine(BeginCompanionDelayed(skipVfx: true));
        }
        else
        {
            ConfigureNenekDialogueForAntarObat();
        }
    }

    public void ActivatePostBossPhase()
    {
        if (activated) return;
        activated = true;

        var tpc = FindFirstObjectByType<StarterAssets.ThirdPersonController>();
        if (tpc != null)
        {
            playerTf = tpc.transform;
            var cc = tpc.GetComponent<CharacterController>();
            if (cc != null) cc.enabled = false;
            tpc.transform.SetPositionAndRotation(playerSpawnPos, playerSpawnRot);
            if (cc != null) cc.enabled = true;
            tpc.enabled = true;
            tpc.SetCameraTargetAngles(playerSpawnRot.eulerAngles.y, 10f);
        }

        PrepareNenekActor(moveToOutsideSpot: true);
        ConfigureNenekDialogueForAntarObat();
        HookQuestListener();

        var qm = QuestManager.Instance ?? FindFirstObjectByType<QuestManager>(FindObjectsInactive.Include);
        if (qm != null && postBossQuest != null)
        {
            if (!qm.gameObject.activeSelf) qm.gameObject.SetActive(true);
            qm.StartQuest(postBossQuest);
        }

        if (ChapterBannerUI.Instance != null)
        {
            ChapterBannerUI.Instance.ShowChapter(
                "KEMBALI DARI RIMBA",
                "Obati & Bawa Nenek ke Kerajaan",
                "Berikan Sari Bunga Penawar kepada Nenek di halaman rumah!");
        }

        if (roadDepartureBeacon != null)
        {
            roadDepartureBeacon.SetActive(false);
        }
        if (kerajaanGateTrigger != null && kerajaanGateTrigger.beaconMarker != null)
        {
            kerajaanGateTrigger.beaconMarker.SetActive(false);
        }

        if (SaveManager.Instance != null)
        {
            SaveManager.Instance.AutoSave(act1Chapter);
        }
    }

    private void HookQuestListener()
    {
        var qm = QuestManager.Instance ?? FindFirstObjectByType<QuestManager>(FindObjectsInactive.Include);
        if (qm != null)
        {
            qm.onQuestUpdated.RemoveListener(OnQuestUpdated);
            qm.onQuestUpdated.AddListener(OnQuestUpdated);
        }
    }

    private void OnDestroy()
    {
        if (QuestManager.Instance != null)
        {
            QuestManager.Instance.onQuestUpdated.RemoveListener(OnQuestUpdated);
        }
    }

    private void OnQuestUpdated(QuestData data)
    {
        if (companionStarted) return;
        if (QuestManager.Instance != null && QuestManager.Instance.IsObjectiveActive("obj_BawaNenekKerajaan"))
        {
            StartCoroutine(BeginCompanionDelayed(skipVfx: false));
        }
    }

    private void PrepareNenekActor(bool moveToOutsideSpot)
    {
        if (nenekObject == null)
        {
            var dlg = FindFirstObjectByType<NPCDialogueTrigger>(FindObjectsInactive.Include);
            if (dlg != null && dlg.name.IndexOf("Nenek", System.StringComparison.OrdinalIgnoreCase) >= 0)
            {
                nenekObject = dlg.gameObject;
            }
        }
        if (nenekObject == null) return;

        nenekObject.SetActive(true);
        if (moveToOutsideSpot)
        {
            nenekObject.transform.SetPositionAndRotation(nenekOutsidePos, nenekOutsideRot);
        }

        nenekAnimator = nenekObject.GetComponentInChildren<Animator>(true);
        if (nenekAnimator != null && nenekStandAnimator != null)
        {
            nenekAnimator.runtimeAnimatorController = nenekStandAnimator;
            nenekAnimator.applyRootMotion = false;
        }

        foreach (var col in nenekObject.GetComponents<Collider>())
        {
            col.enabled = true;
        }
    }

    private void ConfigureNenekDialogueForAntarObat()
    {
        if (nenekObject == null || nenekObatDialogue == null) return;
        var dlg = nenekObject.GetComponent<NPCDialogueTrigger>();
        if (dlg != null)
        {
            dlg.dialogue = nenekObatDialogue;
            dlg.completeObjectiveIdOnEnd = "obj_AntarBungaNenek";
            dlg.stageOverrides = null;
        }

        var io = nenekObject.GetComponent<InteractObject>();
        if (io != null)
        {
            io.enabled = true;
            io.requireCompletedObjectiveId = "";
            io.objectiveId = "";
            io.interactionText = "Berikan Sari Bunga Penawar [F]";
        }
    }

    private IEnumerator BeginCompanionDelayed(bool skipVfx)
    {
        companionStarted = true;

        if (!skipVfx && nenekObject != null)
        {
            if (healVfxPrefab != null)
            {
                var vfx = Instantiate(healVfxPrefab, nenekObject.transform.position + Vector3.up * 1.1f, Quaternion.identity);
                LayeredSfxPlayer.ForceUnscaledParticles(vfx);
                Destroy(vfx, 3.5f);
            }
            if (LayeredSfxPlayer.Instance != null)
            {
                LayeredSfxPlayer.Instance.PlayCombinedClip(healClip, "UINotify", nenekObject.transform.position, 0.9f, 0.97f, 1.03f, 0.2f, ignoreListenerPause: true);
            }
        }

        yield return new WaitForSeconds(0.45f);

        if (nenekObject != null)
        {
            var io = nenekObject.GetComponent<InteractObject>();
            if (io != null) io.enabled = false;

            nenekAgent = nenekObject.GetComponent<NavMeshAgent>();
            if (nenekAgent == null) nenekAgent = nenekObject.AddComponent<NavMeshAgent>();
            nenekAgent.speed = 3.8f;
            nenekAgent.stoppingDistance = 2.4f;
            nenekAgent.radius = 0.38f;
            nenekAgent.height = 1.65f;
            nenekAgent.enabled = true;

            if (NavMesh.SamplePosition(nenekObject.transform.position, out NavMeshHit hit, 5f, NavMesh.AllAreas))
            {
                nenekAgent.Warp(hit.position);
            }

            nenekFollower = nenekObject.GetComponent<NPCFollower>();
            if (nenekFollower == null) nenekFollower = nenekObject.AddComponent<NPCFollower>();
            var tpc = FindFirstObjectByType<StarterAssets.ThirdPersonController>();
            if (tpc != null) playerTf = tpc.transform;
            nenekFollower.target = playerTf;
            nenekFollower.animator = nenekAnimator;
            nenekFollower.stoppingDistance = 2.4f;
            nenekFollower.followSpeed = 3.8f;
            nenekFollower.StartFollowing();
        }

        if (kerajaanGateTrigger != null)
        {
            kerajaanGateTrigger.nenekTransform = nenekObject != null ? nenekObject.transform : null;
            if (kerajaanGateTrigger.gateDialogue == null) kerajaanGateTrigger.gateDialogue = gerbangKerajaanDialogue;
        }

        bool needVillageDeparture = roadDeparturePoint != null
            && !departedToRoyalGate
            && playerTf != null
            && kerajaanGateTrigger != null
            && Vector3.Distance(playerTf.position, kerajaanGateTrigger.transform.position) > 70f;

        if (roadDepartureBeacon != null) roadDepartureBeacon.SetActive(needVillageDeparture);
        if (kerajaanGateTrigger != null && kerajaanGateTrigger.beaconMarker != null)
            kerajaanGateTrigger.beaconMarker.SetActive(!needVillageDeparture);

        if (ChapterBannerUI.Instance != null)
        {
            if (needVillageDeparture)
            {
                ChapterBannerUI.Instance.ShowChapter(
                    "MENUJU ISTANA",
                    "Bawa Nenek ke Jalan Keluar Desa",
                    "Tuntun Nenek menuju penanda emas untuk berangkat ke Gerbang Istana Majapahit!");
            }
            else
            {
                ChapterBannerUI.Instance.ShowChapter(
                    "MENUJU ISTANA",
                    "Bawa Nenek ke Gerbang Kerajaan",
                    "Tuntun Nenek memasuki Candi Bentar Istana Majapahit!");
            }
        }

        if (SaveManager.Instance != null)
        {
            SaveManager.Instance.AutoSave(act1Chapter);
        }
    }

    private void Update()
    {
        if (!companionStarted || travelInProgress || nenekObject == null || playerTf == null) return;
        if (QuestManager.Instance == null || !QuestManager.Instance.IsObjectiveActive("obj_BawaNenekKerajaan")) return;

        // Fallback aman bila area sekitar rumah belum tersambung NavMesh: gerakkan Nenek mengikuti pemain di permukaan tanah
        if (nenekAgent == null || !nenekAgent.isOnNavMesh)
        {
            Vector3 toPlayer = playerTf.position - nenekObject.transform.position;
            toPlayer.y = 0f;
            float dist = toPlayer.magnitude;
            if (dist > 2.8f)
            {
                Vector3 nextPos = nenekObject.transform.position + toPlayer.normalized * (3.8f * Time.deltaTime);
                if (Physics.Raycast(nextPos + Vector3.up * 2.5f, Vector3.down, out RaycastHit gHit, 8f))
                {
                    nextPos.y = gHit.point.y;
                }
                nenekObject.transform.position = nextPos;
                if (toPlayer.sqrMagnitude > 0.01f)
                {
                    nenekObject.transform.rotation = Quaternion.Slerp(
                        nenekObject.transform.rotation,
                        Quaternion.LookRotation(toPlayer.normalized),
                        Time.deltaTime * 8f);
                }
                if (nenekAnimator != null) nenekAnimator.SetFloat("Speed", 2.5f);
            }
            else if (nenekAnimator != null)
            {
                nenekAnimator.SetFloat("Speed", 0f);
            }
        }

        // Tahap 1 escort: tiba di titik jalan desa -> transisi menuju pelataran Candi Bentar Istana Majapahit
        if (!departedToRoyalGate && roadDeparturePoint != null)
        {
            Vector3 pFlat = new Vector3(playerTf.position.x, 0f, playerTf.position.z);
            Vector3 rFlat = new Vector3(roadDeparturePoint.position.x, 0f, roadDeparturePoint.position.z);
            if (Vector3.Distance(pFlat, rFlat) <= roadDepartureRadius)
            {
                StartCoroutine(DepartVillageToRoyalGateRoutine());
                return;
            }
        }

        // Tahap 2 escort: setelah berada di area Candi Bentar, selesaikan obj_BawaNenekKerajaan saat sudah sangat dekat gerbang
        if (kerajaanGateTrigger != null && (departedToRoyalGate || roadDeparturePoint == null))
        {
            float distGate = Vector3.Distance(playerTf.position, kerajaanGateTrigger.transform.position);
            if (distGate <= 10.5f)
            {
                QuestManager.Instance.AddProgress("obj_BawaNenekKerajaan", 1);
            }
        }
    }

    private IEnumerator DepartVillageToRoyalGateRoutine()
    {
        if (travelInProgress || departedToRoyalGate) yield break;
        travelInProgress = true;
        departedToRoyalGate = true;
        if (roadDepartureBeacon != null) roadDepartureBeacon.SetActive(false);

        CutsceneLock.Begin();
        if (nenekFollower != null) nenekFollower.PauseFollowing();

        if (ChapterBannerUI.Instance != null)
        {
            ChapterBannerUI.Instance.ShowChapter(
                "PERJALANAN MENUJU ISTANA",
                "Gerbang Istana Majapahit",
                "Tuntun Nenek memasuki Candi Bentar Istana.");
        }

        if (ScreenFader.Instance != null)
        {
            yield return ScreenFader.Instance.FadeOut(0.55f);
        }
        else
        {
            yield return new WaitForSecondsRealtime(0.35f);
        }

        if (playerTf != null && royalApproachPos.sqrMagnitude > 1f)
        {
            var tpc = playerTf.GetComponent<StarterAssets.ThirdPersonController>();
            var cc = playerTf.GetComponent<CharacterController>();
            if (cc != null) cc.enabled = false;
            playerTf.SetPositionAndRotation(royalApproachPos, royalApproachRot);
            if (cc != null) cc.enabled = true;
            if (tpc != null) tpc.SetCameraTargetAngles(royalApproachRot.eulerAngles.y, 10f);
        }

        if (nenekObject != null && royalApproachPos.sqrMagnitude > 1f)
        {
            Vector3 nenekSpot = royalApproachPos
                - (royalApproachRot * Vector3.right) * 1.4f
                - (royalApproachRot * Vector3.forward) * 1.1f;
            if (NavMesh.SamplePosition(nenekSpot, out NavMeshHit hit, 5f, NavMesh.AllAreas))
            {
                nenekSpot = hit.position;
            }
            else if (Physics.Raycast(nenekSpot + Vector3.up * 4f, Vector3.down, out RaycastHit gHit, 12f))
            {
                nenekSpot.y = gHit.point.y;
            }

            if (nenekAgent != null && nenekAgent.enabled && NavMesh.SamplePosition(nenekSpot, out NavMeshHit warpHit, 4f, NavMesh.AllAreas))
            {
                nenekAgent.Warp(warpHit.position);
            }
            else
            {
                nenekObject.transform.position = nenekSpot;
            }
            nenekObject.transform.rotation = royalApproachRot;
        }

        if (kerajaanGateTrigger != null && kerajaanGateTrigger.beaconMarker != null)
        {
            kerajaanGateTrigger.beaconMarker.SetActive(true);
        }

        if (nenekFollower != null) nenekFollower.ResumeFollowing();

        if (ScreenFader.Instance != null)
        {
            yield return ScreenFader.Instance.FadeIn(0.55f);
        }

        CutsceneLock.End();
        travelInProgress = false;
    }
}
