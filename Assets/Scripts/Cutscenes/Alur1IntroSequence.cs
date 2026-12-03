using System.Collections;
using Cinemachine;
using StarterAssets;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Cutscene pembuka in-scene untuk Alur 1:
/// Wirabaya membuka pintu rumah, berjalan keluar ke halaman depan, pintu menutup,
/// lalu HUD menyala, notifikasi Chapter 1 tampil, dan Quest 1 dimulai.
/// </summary>
public class Alur1IntroSequence : MonoBehaviour
{
    [Header("Player & Door")]
    public Transform playerTransform;
    public InteractDoor houseDoor;
    public CinemachineVirtualCameraBase introCamera;
    public int introCameraPriority = 100;

    [Header("Cutscene Waypoints (World Space)")]
    public Vector3 startInsidePosition;
    public Vector3 walkOutWaypoint;
    public Vector3 finishOutsidePosition;
    public float walkSpeed = 1.85f;
    public float preOpenDelay = 0.45f;
    public float afterOpenWait = 0.45f;
    public bool closeDoorAfterExit = true;

    [Header("Transition & Camera Alignment")]
    public float fadeOutDuration = 0.45f;
    public float fadeInDuration = 0.45f;
    public CinemachineVirtualCameraBase gameplayFollowCamera;
    public float postCutsceneCameraPitch = 12f;

    [Header("UI & Progression")]
    [Tooltip("Daftar elemen UI HUD yang disembunyikan saat cutscene (misal Stamina, Crosshair, BloodOverlay — pisahkan dari FadePanel!).")]
    public GameObject[] gameplayHudElements;
    public QuestUI questUI;
    public ChapterBannerUI chapterBanner;
    public QuestManager questManager;
    public QuestData firstQuest;
    public float questDelayAfterChapterBanner = 0.55f;

    [Header("Behavior")]
    public bool playOnStart = true;

    private ThirdPersonController tpc;
    private CharacterController cc;
    private PlayerInput playerInput;
    private StarterAssetsInputs starterInputs;
    private Animator animator;
    private PlayerControl playerControl;
    private PlayerInteraction playerInteraction;
    private Collider doorCollider;
    private CinemachineBrain cinemachineBrain;
    private bool holdingCutsceneLock = false;

    private void BeginCutsceneLock()
    {
        if (holdingCutsceneLock) return;
        holdingCutsceneLock = true;
        CutsceneLock.Begin();
    }

    private void EndCutsceneLock()
    {
        if (!holdingCutsceneLock) return;
        holdingCutsceneLock = false;
        CutsceneLock.End();
    }

    private void OnDestroy()
    {
        EndCutsceneLock();
    }

    private void Awake()
    {
        ResolveReferences();

        bool skipIntro = !playOnStart
            || (SaveManager.Instance != null && SaveManager.Instance.IsRestoringSave)
            || StoryFlowState.IsPostBossKerajaanPending;

        if (skipIntro)
        {
            playOnStart = false;
            if (introCamera != null) introCamera.Priority = 0;
            SetGameplayHudVisible(true);
            SetPlayerControlEnabled(true);
            EndCutsceneLock();
            return;
        }

        if (playOnStart)
        {
            BeginCutsceneLock();
            var fader = FindFirstObjectByType<ScreenFader>(FindObjectsInactive.Include);
            if (fader != null) fader.SetBlackImmediate();

            SetGameplayHudVisible(false);
            HideQuestHudImmediate();
            HideStrayUiImmediate();
            SetPlayerControlEnabled(false);

            // Kunci kamera langsung ke IntroDoorCamera sejak Frame 0 agar tidak blend dari dalam rumah
            if (introCamera != null)
            {
                introCamera.Priority = introCameraPriority;
                SnapCameraCutTo(introCamera.transform);
            }
        }
    }

    private void Start()
    {
        if (!playOnStart) return;
        StartCoroutine(RunIntroRoutine());
    }

    private void ResolveReferences()
    {
        if (playerTransform == null)
        {
            var foundTpc = FindFirstObjectByType<ThirdPersonController>(FindObjectsInactive.Include);
            if (foundTpc != null) playerTransform = foundTpc.transform;
        }

        if (playerTransform != null)
        {
            tpc = playerTransform.GetComponent<ThirdPersonController>();
            cc = playerTransform.GetComponent<CharacterController>();
            playerInput = playerTransform.GetComponent<PlayerInput>();
            starterInputs = playerTransform.GetComponent<StarterAssetsInputs>();
            animator = playerTransform.GetComponent<Animator>();
            playerControl = playerTransform.GetComponent<PlayerControl>();
            playerInteraction = playerTransform.GetComponent<PlayerInteraction>();
        }

        if (questManager == null) questManager = FindFirstObjectByType<QuestManager>(FindObjectsInactive.Include);
        if (questUI == null) questUI = FindFirstObjectByType<QuestUI>(FindObjectsInactive.Include);
        if (chapterBanner == null) chapterBanner = FindFirstObjectByType<ChapterBannerUI>(FindObjectsInactive.Include);
        if (houseDoor != null && doorCollider == null) doorCollider = houseDoor.GetComponent<Collider>();
        if (cinemachineBrain == null) cinemachineBrain = FindFirstObjectByType<CinemachineBrain>(FindObjectsInactive.Include);
    }

    private void HideQuestHudImmediate()
    {
        if (questUI == null) return;
        if (questUI.titleText != null)
        {
            questUI.titleText.text = "";
            questUI.titleText.gameObject.SetActive(false);
        }
        if (questUI.objectiveText != null)
        {
            questUI.objectiveText.text = "";
            questUI.objectiveText.gameObject.SetActive(false);
        }
    }

    private void HideStrayUiImmediate()
    {
        if (playerInteraction != null && playerInteraction.interactionText != null)
        {
            playerInteraction.interactionText.SetActive(false);
        }
        var dlgMgr = FindFirstObjectByType<DialogueManager>(FindObjectsInactive.Include);
        if (dlgMgr != null && dlgMgr.subtitlePanel != null)
        {
            dlgMgr.subtitlePanel.SetActive(false);
        }
        var pressGo = GameObject.Find("PressText");
        if (pressGo != null) pressGo.SetActive(false);
        var treeMiniGo = GameObject.Find("TreeMinigame");
        if (treeMiniGo != null) treeMiniGo.SetActive(false);
    }

    private void SnapCameraCutTo(Transform camPose)
    {
        if (cinemachineBrain == null || camPose == null) return;
        cinemachineBrain.transform.SetPositionAndRotation(camPose.position, camPose.rotation);
    }

    private void SetGameplayHudVisible(bool visible)
    {
        if (gameplayHudElements == null) return;
        for (int i = 0; i < gameplayHudElements.Length; i++)
        {
            if (gameplayHudElements[i] != null)
            {
                gameplayHudElements[i].SetActive(visible);
            }
        }
    }

    private IEnumerator RunIntroRoutine()
    {
        ResolveReferences();

        // Pastikan HUD & teks Objective mati serta kontrol player dikunci selama adegan pembuka
        BeginCutsceneLock();
        SetGameplayHudVisible(false);
        HideQuestHudImmediate();
        HideStrayUiImmediate();
        SetPlayerControlEnabled(false);

        // Pastikan IntroDoorCamera aktif penuh dengan Cut saat awal scene (tanpa melewati tembok rumah)
        if (introCamera != null)
        {
            introCamera.Priority = introCameraPriority;
            introCamera.PreviousStateIsValid = false;
            SnapCameraCutTo(introCamera.transform);
        }

        // Pastikan pintu tertutup di awal, collider sementara nonaktif saat jalan agar aman dari gesekan
        if (houseDoor != null) houseDoor.SetOpenImmediate(false);
        if (doorCollider != null) doorCollider.enabled = false;

        // Posisikan Wirabaya tepat di dalam rumah menghadap pintu keluar
        Vector3 flatDir = (walkOutWaypoint - startInsidePosition);
        flatDir.y = 0f;
        Quaternion facingRot = flatDir.sqrMagnitude > 0.001f
            ? Quaternion.LookRotation(flatDir.normalized)
            : (playerTransform != null ? playerTransform.rotation : Quaternion.identity);

        WarpPlayer(startInsidePosition, facingRot);

        if (animator != null)
        {
            animator.SetBool("Grounded", true);
            animator.SetBool("Jump", false);
            animator.SetBool("FreeFall", false);
            animator.SetFloat("Speed", 0f);
            animator.SetFloat("MotionSpeed", 1f);
        }

        yield return new WaitForSeconds(preOpenDelay);

        // 1. Buka pintu rumah
        if (houseDoor != null)
        {
            houseDoor.OpenDoorProgrammatic();
        }
        yield return new WaitForSeconds(afterOpenWait);

        // 2. Wirabaya berjalan keluar melewati pintu sampai halaman depan yang luas
        yield return StartCoroutine(WalkToPoint(walkOutWaypoint));
        yield return StartCoroutine(WalkToPoint(finishOutsidePosition));

        // 3. Berhenti dengan pose idle menghadap halaman depan
        Vector3 outwardDir = finishOutsidePosition - walkOutWaypoint;
        outwardDir.y = 0f;
        if (outwardDir.sqrMagnitude > 0.001f && playerTransform != null)
        {
            playerTransform.rotation = Quaternion.LookRotation(outwardDir.normalized);
        }
        if (animator != null)
        {
            animator.SetFloat("Speed", 0f);
            animator.SetFloat("MotionSpeed", 1f);
        }

        // 4. Mulai tutup pintu lalu jalankan Fade Out transisi dari cutscene ke gameplay
        if (closeDoorAfterExit && houseDoor != null)
        {
            houseDoor.CloseDoorProgrammatic();
        }
        yield return new WaitForSeconds(0.25f);

        if (ScreenFader.Instance != null)
        {
            yield return StartCoroutine(ScreenFader.Instance.FadeOut(fadeOutDuration));
        }

        // 5. Saat layar hitam: pastikan pintu tertutup rapi, pindahkan kamera ke belakang Wirabaya (di LUAR rumah), nyalakan HUD gameplay
        if (closeDoorAfterExit && houseDoor != null)
        {
            houseDoor.SetOpenImmediate(false);
        }
        if (doorCollider != null) doorCollider.enabled = true;

        CinemachineBlendDefinition savedBlend = default;
        bool hasSavedBlend = false;
        if (cinemachineBrain != null)
        {
            savedBlend = cinemachineBrain.m_DefaultBlend;
            cinemachineBrain.m_DefaultBlend = new CinemachineBlendDefinition(CinemachineBlendDefinition.Style.Cut, 0f);
            hasSavedBlend = true;
        }

        if (tpc != null && outwardDir.sqrMagnitude > 0.001f)
        {
            float yaw = Quaternion.LookRotation(outwardDir.normalized).eulerAngles.y;
            tpc.SetCameraTargetAngles(yaw, postCutsceneCameraPitch);
        }

        if (introCamera != null) introCamera.Priority = 0;

        if (gameplayFollowCamera != null)
        {
            gameplayFollowCamera.PreviousStateIsValid = false;
        }
        var activeVcams = FindObjectsByType<CinemachineVirtualCameraBase>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
        for (int i = 0; i < activeVcams.Length; i++)
        {
            if (activeVcams[i] != null) activeVcams[i].PreviousStateIsValid = false;
        }

        // Biarkan Cinemachine mengunci PlayerFollowCamera di frame hitam sebelum Fade In
        yield return null;
        yield return null;

        if (hasSavedBlend && cinemachineBrain != null)
        {
            cinemachineBrain.m_DefaultBlend = savedBlend;
        }

        SetGameplayHudVisible(true);
        HideQuestHudImmediate();
        SetPlayerControlEnabled(true);
        EndCutsceneLock();

        // 6. Fade In ke kontrol gameplay utama (bebas dari pintu & tembok rumah)
        if (ScreenFader.Instance != null)
        {
            yield return StartCoroutine(ScreenFader.Instance.FadeIn(fadeInDuration));
        }

        // 7. Tampilkan notifikasi Chapter 1
        if (chapterBanner != null)
        {
            chapterBanner.ShowDefaultChapter();
        }

        yield return new WaitForSeconds(questDelayAfterChapterBanner);

        // 8. Mulai Quest 1 (baru memunculkan TitleText & ObjectiveText)
        if (questManager != null && firstQuest != null)
        {
            if (!questManager.gameObject.activeSelf) questManager.gameObject.SetActive(true);
            questManager.StartQuest(firstQuest);
        }
    }

    private IEnumerator WalkToPoint(Vector3 targetWorldPos)
    {
        if (playerTransform == null) yield break;

        while (true)
        {
            Vector3 current = playerTransform.position;
            Vector3 delta = targetWorldPos - current;
            Vector3 flatDelta = new Vector3(delta.x, 0f, delta.z);
            float dist = flatDelta.magnitude;

            if (dist <= 0.08f) break;

            Vector3 dir = flatDelta / dist;
            Quaternion targetRot = Quaternion.LookRotation(dir);
            playerTransform.rotation = Quaternion.Slerp(playerTransform.rotation, targetRot, Time.deltaTime * 10f);

            float step = walkSpeed * Time.deltaTime;
            Vector3 nextPos = Vector3.MoveTowards(current, targetWorldPos, step);

            if (cc != null && cc.enabled)
            {
                cc.Move(nextPos - current);
            }
            else
            {
                playerTransform.position = nextPos;
            }

            if (animator != null)
            {
                animator.SetBool("Grounded", true);
                animator.SetFloat("Speed", walkSpeed);
                animator.SetFloat("MotionSpeed", 1f);
            }

            yield return null;
        }
    }

    private void WarpPlayer(Vector3 pos, Quaternion rot)
    {
        if (playerTransform == null) return;
        bool hadCc = cc != null && cc.enabled;
        if (hadCc) cc.enabled = false;
        playerTransform.SetPositionAndRotation(pos, rot);
        if (hadCc) cc.enabled = true;
    }

    private void SetPlayerControlEnabled(bool enabled)
    {
        if (starterInputs != null)
        {
            starterInputs.move = Vector2.zero;
            starterInputs.look = Vector2.zero;
            starterInputs.jump = false;
            starterInputs.sprint = false;
            starterInputs.cursorInputForLook = enabled;
            starterInputs.cursorLocked = true;
        }

        if (playerInput != null)
        {
            playerInput.enabled = enabled;
        }

        if (tpc != null)
        {
            tpc.DisableMovement = !enabled;
            tpc.ResetVerticalVelocity();
            tpc.enabled = enabled;
        }

        if (playerControl != null)
        {
            playerControl.enabled = enabled;
        }

        if (playerInteraction != null)
        {
            playerInteraction.enabled = enabled;
        }
    }
}
