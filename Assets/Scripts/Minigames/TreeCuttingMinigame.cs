using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using Cinemachine;
using TMPro;

public class TreeCuttingMinigame : MonoBehaviour
{
    // Singleton agar mudah dipanggil dari script mana saja (misal script Player) tanpa perlu ditaruh di tiap pohon
    public static TreeCuttingMinigame Instance { get; private set; }

    [Header("UI References")]
    [Tooltip("Objek Canvas atau Panel yang membungkus UI minigame.")]
    [SerializeField] private GameObject minigameUI;
    [Tooltip("Background Bar tempat target dan garis berada.")]
    [SerializeField] private RectTransform minigameBar;
    [Tooltip("Kotak target yang harus ditepatkan.")]
    [SerializeField] private RectTransform targetArea;
    [Tooltip("Garis yang bergerak bolak-balik.")]
    [SerializeField] private RectTransform movingLine;
    [Tooltip("Teks TMP petunjuk klik kiri saat menebang (kosongkan untuk deteksi otomatis di dalam Minigame UI).")]
    [SerializeField] private TMP_Text chopHintText;
    [Tooltip("Arahan teks bahasa Inggris yang muncul selama minigame tebang pohon.")]
    [SerializeField] private string chopHintMessage = "Left Click in the target zone";

    [Header("Quest UI Integration")]
    [Tooltip("Sembunyikan UI Quest sementara selama menebang pohon berlangsung, lalu munculkan kembali saat selesai.")]
    [SerializeField] private bool hideQuestUiDuringMinigame = true;
    [Tooltip("Objek UI Quest tambahan yang disembunyikan (kosongkan untuk auto-detect TitleText & ObjectiveText).")]
    [SerializeField] private GameObject[] questUiElementsToHide;

    [Header("Cinematics & Effects")]
    [Tooltip("Kamera (Virtual Camera Cinemachine) yang dibawa player.")]
    [SerializeField] private CinemachineVirtualCamera treeCamera;
    [Tooltip("Sumber getaran kamera saat kapak mengenai pohon.")]
    [SerializeField] private CinemachineImpulseSource shakeImpulse;

    [Space(4)]
    [Tooltip("Kunci angle ChopCamera secara konsisten dari belakang-kanan bahu player saat menebang.")]
    [SerializeField] private bool lockConsistentChopCamera = true;
    [Tooltip("Priority ChopCamera saat menebang agar selalu mengalahkan PlayerFollowCamera.")]
    [SerializeField] private int chopCameraPriority = 1000;
    [SerializeField] private float chopCameraFOV = 40f;
    [Tooltip("Sudut kamera relatif terhadap arah player ke pohon (derajat ke kanan, posisi over-the-right-shoulder agar player dan batang pohon sama-sama jelas terlihat).")]
    [SerializeField] private float chopCamShoulderAngle = 46f;
    [Tooltip("Jarak dasar ChopCamera di belakang area tebang (dekat jarak normal PlayerFollowCamera agar saat selesai transisi nyaris tak bergerak).")]
    [SerializeField] private float chopCamDistance = 3.85f;
    [Tooltip("Geseran posisi kamera ke kanan bahu player agar karakter & pohon bergeser ke kiri frame dan memberi ruang bagi UI bar.")]
    [SerializeField] private float chopCamShoulderRightOffset = 0.72f;
    [Tooltip("Tinggi posisi ChopCamera relatif terhadap kaki player.")]
    [SerializeField] private float chopCamCameraElevation = 1.85f;
    [Tooltip("Geseran titik bidik ke kanan titik tengah player-pohon agar pohon tetap nyaman di sisi kiri dan tidak terpotong tepi layar.")]
    [SerializeField] private float chopCamLookRightOffset = 0.85f;
    [Tooltip("Tinggi titik bidik ChopCamera relatif terhadap kaki player.")]
    [SerializeField] private float chopCamTargetElevation = 1.48f;
    [Tooltip("Durasi blend halus saat masuk ke sudut kamera tebang pohon (detik).")]
    [SerializeField] private float chopCamEnterBlendDuration = 0.45f;
    [Tooltip("Durasi blend singkat saat keluar ke PlayerFollowCamera supaya langsung fokus melihat pohon tumbang.")]
    [SerializeField] private float chopCamExitBlendDuration = 0.25f;

    [Space(4)]
    [Tooltip("Kekuatan getaran kamera saat berhasil mengenai target (dibuat sangat halus / hampir tak terlihat).")]
    [SerializeField] private float hitCameraShakeForce = 0.05f;
    [Tooltip("Durasi getaran kamera saat berhasil (detik).")]
    [SerializeField] private float hitCameraShakeDuration = 0.14f;

    [Space(4)]
    [Tooltip("Kekuatan getaran kamera saat bar tebang pohon tidak berhasil / melenceng (lebih besar dari saat berhasil).")]
    [SerializeField] private float failCameraShakeForce = 0.75f;
    [Tooltip("Durasi getaran kamera saat bar gagal (detik). Isi <= 0 untuk mengikuti Fail Delay.")]
    [SerializeField] private float failCameraShakeDuration = 0.5f;
    [Tooltip("Intensitas getaran horizontal UI bar saat gagal (pixel).")]
    [SerializeField] private float failUIShakeIntensityX = 10f;
    [Tooltip("Intensitas getaran vertikal UI bar saat gagal (pixel).")]
    [SerializeField] private float failUIShakeIntensityY = 5f;

    [Header("Settings")]
    [Tooltip("Centang ini jika UI Bar Anda berbentuk vertikal (berdiri), hilangkan centang jika horizontal (mendatar).")]
    [SerializeField] private bool isVertical = true;
    [SerializeField] private float baseLineSpeed = 500f;
    [Tooltip("Kecepatan dikalikan dengan nilai ini setiap kali berhasil memukul target.")]
    [SerializeField] private float speedMultiplierPerHit = 1.25f;
    [SerializeField] private int maxHits = 3;

    [Header("Difficulty & Penalties")]
    [Tooltip("Daftar ukuran target area dari tebangan pertama hingga terakhir. (Misal: 100, 75, 50)")]
    [SerializeField] private float[] targetWidths = { 100f, 75f, 50f };
    [Tooltip("Kecepatan tambahan saat pemain gagal memukul (dikali per jumlah gagal).")]
    [SerializeField] private float speedMultiplierPerFail = 1.2f;
    [Tooltip("Batas maksimal akumulasi gagal yang mempercepat garis. Jika diset 3, maka gagal ke-4 tidak akan membuat garis bertambah cepat lagi.")]
    [SerializeField] private int maxFailPenaltyCount = 3;
    [Tooltip("Waktu delay pinalti (detik) tambahan garis berhenti saat pemain gagal memukul.")]
    [SerializeField] private float failDelay = 1f;
    [Tooltip("Waktu tunggu (detik) dari saat diklik hingga kapak menyentuh pohon (sesuaikan dengan animasi ayunan agar efek getar sinkron).")]
    [SerializeField] private float strikeHitDelay = 0.4f;

    [Header("Player Integration")]
    [Tooltip("Posisi Transform pemain (untuk menghitung arah jatuh pohon & pergerakan).")]
    public Transform playerTransform;
    [Tooltip("Komponen Animator pemain untuk memutar animasi tebang.")]
    public Animator playerAnimator;
    [Tooltip("Jarak dari titik tengah pohon saat karakter menebang (karakter akan otomatis maju sedekat angka ini).")]
    public float choppingDistance = 1.2f;
    [Tooltip("Offset rotasi karakter (derajat). Ubah jika animasi ayunan karakter melenceng ke kiri/kanan pohon.")]
    public float playerRotationOffset = 0f;

    [Header("Animation Triggers (Opsional)")]
    public string startChoppingTrigger = "StartChopping";
    public string chopStrikeTrigger = "ChopStrike";
    public string stopChoppingTrigger = "StopChopping";

    [Header("Events")]
    public UnityEvent OnMinigameComplete;
    public UnityEvent OnMinigameFailedRound;

    private CuttableTree currentTree;
    private float currentLineSpeed;
    private bool isPlaying = false;
    private bool movingRight = true;
    private MonoBehaviour playerMovement;
    private bool isStriking = false;
    private Coroutine strikeCoroutine;
    private Coroutine cameraShakeCoroutine;
    private RectTransform cachedUiRect;
    private Vector2 cachedUiOriginalPos;
    private bool hasCachedUiOriginalPos = false;
    private Camera activeFallbackCam;
    private Vector3 activeFallbackOriginalLocalPos;
    private bool hasFallbackCamOffset = false;
    private CinemachineImpulseDefinition failImpulseDefinition;

    private readonly List<GameObject> hiddenQuestObjects = new List<GameObject>();
    private bool hasSavedTreeCamState = false;
    private int savedTreeCamPriority;
    private float savedTreeCamFOV;
    private Transform savedTreeCamFollow;
    private Transform savedTreeCamLookAt;
    private bool hasRegisteredBlendOverride = false;
    private CinemachineCore.GetBlendOverrideDelegate previousBlendOverride;

    public bool IsPlaying => isPlaying;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        RegisterBlendOverride();
        ApplyChopHintText();
        if (minigameUI != null) minigameUI.SetActive(false);
    }

    private void OnEnable()
    {
        if (Instance == this)
        {
            RegisterBlendOverride();
        }
    }

    private void Start()
    {
        ApplyChopHintText();
        if (minigameUI != null)
        {
            minigameUI.SetActive(false);
        }
    }

    private void Update()
    {
        if (!isPlaying) return;

        // Keluar dari minigame jika memencet ESC
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            QuitMinigame();
            return;
        }

        // Garis hanya bergerak dan menerima klik jika UI tebang sudah tampil dan tidak sedang mengayun
        if ((minigameUI == null || minigameUI.activeSelf) && !isStriking)
        {
            MoveLine();

            // Menggunakan klik kiri untuk memukul
            if (Input.GetMouseButtonDown(0))
            {
                CheckHit();
            }
        }
    }

    /// <summary>
    /// Panggil fungsi ini dari script Player saat mendeteksi/memotong pohon.
    /// Contoh: TreeCuttingMinigame.Instance.StartMinigame(pohonYangDitebang);
    /// </summary>
    public void StartMinigame(CuttableTree targetTree)
    {
        if (targetTree == null) return;
        
        currentTree = targetTree;

        if (currentTree.currentHits >= maxHits) 
        {
            Debug.LogWarning("Minigame di pohon ini sudah selesai ditebang!");
            return;
        }

        // BUG FIX: Cek apakah player sedang di udara (isGrounded) agar tidak bisa terbang saat menebang
        if (playerTransform != null)
        {
            MonoBehaviour movement = playerTransform.GetComponent("ThirdPersonController") as MonoBehaviour;
            if (movement == null) movement = playerTransform.GetComponent("StarterAssets.ThirdPersonController") as MonoBehaviour;
            
            if (movement != null)
            {
                System.Reflection.FieldInfo groundedField = movement.GetType().GetField("Grounded");
                if (groundedField != null)
                {
                    bool isGrounded = (bool)groundedField.GetValue(movement);
                    if (!isGrounded)
                    {
                        Debug.LogWarning("Tunggu sampai mendarat sebelum menebang!");
                        currentTree = null; // Reset
                        return; // Batal mulai minigame jika sedang di udara
                    }
                }
            }
            else
            {
                // Fallback jika menggunakan CharacterController biasa
                CharacterController cc = playerTransform.GetComponent<CharacterController>();
                if (cc != null && !cc.isGrounded)
                {
                    Debug.LogWarning("Tunggu sampai mendarat sebelum menebang!");
                    currentTree = null;
                    return;
                }
            }
        }

        // SYARAT: Cek apakah player memiliki akses kapak
        if (!CanPlayerUseAxeForMinigame())
        {
            Debug.LogWarning("Anda harus memegang kapak terlebih dahulu untuk menebang pohon!");
            currentTree = null;
            if (minigameUI != null) minigameUI.SetActive(false);
            return;
        }

        PrepareAxeVisualForChopping();

        // Pindah posisi mendekati pohon ke titik yang selalu tetap di depan luka tebangan
        Vector3 newPos;
        if (currentTree.choppingPoint != null)
        {
            // Gunakan posisi dari titik potong (Game Object kosong)
            newPos = currentTree.choppingPoint.position;
        }
        else
        {
            // Fallback: Tentukan arah tetap dari pohon ke pemain
            Vector3 fixedDirToPlayer = -currentTree.transform.forward;
            fixedDirToPlayer.y = 0; // Abaikan perbedaan tinggi
            if (fixedDirToPlayer == Vector3.zero) fixedDirToPlayer = -Vector3.forward;
            fixedDirToPlayer.Normalize();

            // Hitung posisi baru
            newPos = currentTree.transform.position + (fixedDirToPlayer * choppingDistance);
        }

        // Dapatkan referensi movement controller
        if (playerTransform != null)
        {
            playerMovement = playerTransform.GetComponent("ThirdPersonController") as MonoBehaviour;
            if (playerMovement == null) playerMovement = playerTransform.GetComponent("StarterAssets.ThirdPersonController") as MonoBehaviour;
        }

        // Sembunyikan UI Quest begitu interaksi menebang dimulai agar layar fokus ke minigame
        if (hideQuestUiDuringMinigame)
        {
            HideQuestUI();
        }

        // Mulai rutin jalan otomatis ke titik tebang
        if (walkCoroutine != null) StopCoroutine(walkCoroutine);
        walkCoroutine = StartCoroutine(WalkToTreeRoutine(newPos, currentTree.transform.position));
    }

    private Coroutine walkCoroutine;
    public float autoWalkSpeed = 2f;
    private bool suspendedHandItemDuringChop = false;

    private System.Collections.IEnumerator WalkToTreeRoutine(Vector3 targetPos, Vector3 lookPos)
    {
        isPlaying = true; // Kunci supaya pemain nggak gerak manual & minigame nggak ke-trigger dobel

        if (playerMovement != null) playerMovement.enabled = false;
        SetTpcDisableMovement(playerMovement, true);

        CharacterController cc = playerTransform.GetComponent<CharacterController>();
        
        targetPos.y = playerTransform.position.y;
        float distance = Vector3.Distance(new Vector3(playerTransform.position.x, 0, playerTransform.position.z), new Vector3(targetPos.x, 0, targetPos.z));

        // Kalau jaraknya lebih dari 0.15 meter, jalan ke titik tersebut
        if (distance > 0.15f)
        {
            if (playerAnimator != null)
            {
                playerAnimator.SetFloat("Speed", autoWalkSpeed);
                playerAnimator.SetFloat("MotionSpeed", 1f);
            }

            float timeout = 4f; // Failsafe kalau nyangkut (maksimal 4 detik jalan)
            while (distance > 0.15f && timeout > 0f)
            {
                timeout -= Time.deltaTime;

                Vector3 dir = (targetPos - playerTransform.position);
                dir.y = 0;
                dir.Normalize();

                if (dir != Vector3.zero)
                {
                    playerTransform.rotation = Quaternion.Slerp(playerTransform.rotation, Quaternion.LookRotation(dir), Time.deltaTime * 10f);
                }

                if (cc != null)
                {
                    cc.SimpleMove(dir * autoWalkSpeed); // SimpleMove otomatis menempel di terrain
                }
                else
                {
                    playerTransform.position = Vector3.MoveTowards(playerTransform.position, targetPos, autoWalkSpeed * Time.deltaTime);
                }

                distance = Vector3.Distance(new Vector3(playerTransform.position.x, 0, playerTransform.position.z), new Vector3(targetPos.x, 0, targetPos.z));
                yield return null;
            }
        }

        // PASTIKAN animasi jalan dan lari benar-benar dimatikan (reset ke 0)
        // Ini mengatasi bug karakter masih berlari/jalan saat minigame karena input terakhir tertahan.
        if (playerAnimator != null)
        {
            playerAnimator.SetFloat("Speed", 0f);
            playerAnimator.SetFloat("MotionSpeed", 0f);
        }

        // Putar badan menghadap persis ke tengah pohon (koreksi akhir)
        lookPos.y = playerTransform.position.y;
        playerTransform.LookAt(lookPos);
        if (playerRotationOffset != 0f) playerTransform.Rotate(0, playerRotationOffset, 0);

        // Pastikan masih memiliki akses kapak sebelum membuka UI minigame
        if (!CanPlayerUseAxeForMinigame())
        {
            QuitMinigame();
            yield break;
        }

        // Setelah sampai di titik, mulai UI dan gamenya!
        StartMinigameCore();
    }

    private bool CanPlayerUseAxeForMinigame()
    {
        if (playerTransform != null)
        {
            var tpc = playerTransform.GetComponent<StarterAssets.ThirdPersonController>();
            if (tpc != null && tpc.HasAxeAccess())
            {
                return true;
            }
        }

        return IsPlayerHoldingAxe();
    }

    private void PrepareAxeVisualForChopping()
    {
        suspendedHandItemDuringChop = false;
        if (playerTransform == null) return;

        var itemCtrl = playerTransform.GetComponent<PlayerItemController>();
        bool isResourceAxeInHand = IsItemControllerHoldingAxe(itemCtrl);

        // Hanya sembunyikan item non-kapak (misal kayu/daging) jika memakai kapak permanen.
        // Jika kapak adalah item di PlayerItemController (kapak Resource Alur 1), biarkan kapak tetap terlihat di tangan!
        if (itemCtrl != null && itemCtrl.currentAmount > 0 && !isResourceAxeInHand)
        {
            itemCtrl.SuspendHandVisualForTool(true);
            suspendedHandItemDuringChop = true;
        }
        else if (itemCtrl != null && isResourceAxeInHand)
        {
            itemCtrl.SuspendHandVisualForTool(false);
        }

        var pc = playerTransform.GetComponent<PlayerControl>();
        if (pc != null && pc.IsAxeWeaponEquipped() && pc.isSwordSheathed)
        {
            pc.ForceDrawImmediate();
        }
    }

    private bool IsItemControllerHoldingAxe(PlayerItemController itemCtrl)
    {
        if (itemCtrl == null || itemCtrl.currentItem == null || itemCtrl.currentAmount <= 0) return false;
        string itemName = itemCtrl.currentItem.itemName ?? string.Empty;
        string modelName = itemCtrl.currentItem.heldModelName ?? string.Empty;
        return itemName.IndexOf("kapak", System.StringComparison.OrdinalIgnoreCase) >= 0
            || itemName.IndexOf("axe", System.StringComparison.OrdinalIgnoreCase) >= 0
            || modelName.IndexOf("kapak", System.StringComparison.OrdinalIgnoreCase) >= 0
            || modelName.IndexOf("axe", System.StringComparison.OrdinalIgnoreCase) >= 0;
    }

    private bool IsPlayerHoldingAxe()
    {
        if (playerTransform != null)
        {
            var tpc = playerTransform.GetComponent<StarterAssets.ThirdPersonController>();
            if (tpc != null)
            {
                return tpc.IsHoldingAxe();
            }

            var itemCtrl = playerTransform.GetComponent<PlayerItemController>();
            if (itemCtrl != null)
            {
                if (itemCtrl.currentItem != null && itemCtrl.currentAmount > 0)
                {
                    string itemName = itemCtrl.currentItem.itemName ?? string.Empty;
                    string modelName = itemCtrl.currentItem.heldModelName ?? string.Empty;
                    if (itemName.IndexOf("kapak", System.StringComparison.OrdinalIgnoreCase) >= 0
                        || itemName.IndexOf("axe", System.StringComparison.OrdinalIgnoreCase) >= 0
                        || modelName.IndexOf("kapak", System.StringComparison.OrdinalIgnoreCase) >= 0
                        || modelName.IndexOf("axe", System.StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        return true;
                    }
                }

                if (itemCtrl.rightHandItemContainer != null)
                {
                    for (int i = 0; i < itemCtrl.rightHandItemContainer.childCount; i++)
                    {
                        Transform child = itemCtrl.rightHandItemContainer.GetChild(i);
                        if (child.gameObject.activeInHierarchy
                            && (child.name.IndexOf("kapak", System.StringComparison.OrdinalIgnoreCase) >= 0
                                || child.name.IndexOf("axe", System.StringComparison.OrdinalIgnoreCase) >= 0))
                        {
                            return true;
                        }
                    }
                }
            }
        }

        var fallbackTpc = FindFirstObjectByType<StarterAssets.ThirdPersonController>();
        return fallbackTpc != null && fallbackTpc.IsHoldingAxe();
    }

    private void StartMinigameCore()
    {
        // Reset state
        isStriking = false;
        if (strikeCoroutine != null) StopCoroutine(strikeCoroutine);

        if (hideQuestUiDuringMinigame)
        {
            HideQuestUI();
        }

        // Mainkan animasi bersiap tebang
        if (playerAnimator != null)
        {
            if (!string.IsNullOrEmpty(stopChoppingTrigger)) playerAnimator.ResetTrigger(stopChoppingTrigger);
            if (!string.IsNullOrEmpty(chopStrikeTrigger)) playerAnimator.ResetTrigger(chopStrikeTrigger);
            if (!string.IsNullOrEmpty(startChoppingTrigger)) playerAnimator.SetTrigger(startChoppingTrigger);
        }

        // Pastikan teks arahan bahasa Inggris terpasang & tampilkan UI
        ApplyChopHintText();
        if (minigameUI != null)
        {
            minigameUI.SetActive(true);
            CacheAndResetUiPosition();
        }
        isPlaying = true;

        // Kunci angle ChopCamera di belakang-kanan bahu player (sama setiap pohon)
        ActivateChopCamera();
        EnsureActiveCamerasCanHearImpulse();
        
        UpdateTargetSize();
        
        // Kalkulasi kecepatan saat ini berdasarkan hit dan fail
        int countedFails = Mathf.Min(currentTree.currentFails, maxFailPenaltyCount);
        currentLineSpeed = baseLineSpeed * Mathf.Pow(speedMultiplierPerHit, currentTree.currentHits) * Mathf.Pow(speedMultiplierPerFail, countedFails);
        
        RandomizeTargetPosition();
        UpdateTreeVisuals();
        
        // Mulai garis dari tengah sumbu gerak bar
        if (movingLine != null)
        {
            movingLine.anchoredPosition = isVertical
                ? new Vector2(movingLine.anchoredPosition.x, 0f)
                : new Vector2(0f, movingLine.anchoredPosition.y);
        }
    }

    private float GetHalfExtentAlongAxis(RectTransform child, bool verticalAxis)
    {
        if (child == null) return 0f;

        Vector2 rightVec = child.localRotation * Vector3.right;
        Vector2 upVec = child.localRotation * Vector3.up;
        float halfW = (child.rect.width * Mathf.Abs(child.localScale.x)) * 0.5f;
        float halfH = (child.rect.height * Mathf.Abs(child.localScale.y)) * 0.5f;

        return verticalAxis
            ? Mathf.Abs(rightVec.y) * halfW + Mathf.Abs(upVec.y) * halfH
            : Mathf.Abs(rightVec.x) * halfW + Mathf.Abs(upVec.x) * halfH;
    }

    private bool IsChildRotatedPerpendicular(RectTransform child)
    {
        if (child == null) return false;
        Vector2 rightVec = child.localRotation * Vector3.right;
        return isVertical
            ? Mathf.Abs(rightVec.x) > Mathf.Abs(rightVec.y)
            : Mathf.Abs(rightVec.y) > Mathf.Abs(rightVec.x);
    }

    private float GetTravelMaxLimit(RectTransform child)
    {
        if (minigameBar == null) return 0f;
        float barHalf = (isVertical ? minigameBar.rect.height : minigameBar.rect.width) * 0.5f;
        float childHalf = GetHalfExtentAlongAxis(child, isVertical);
        return Mathf.Max(0f, barHalf - childHalf);
    }

    private void UpdateTargetSize()
    {
        if (targetWidths != null && targetWidths.Length > 0 && targetArea != null)
        {
            int index = Mathf.Clamp(currentTree.currentHits, 0, targetWidths.Length - 1);
            float newSize = targetWidths[index];
            bool useYDelta = isVertical ^ IsChildRotatedPerpendicular(targetArea);
            targetArea.sizeDelta = useYDelta
                ? new Vector2(targetArea.sizeDelta.x, newSize)
                : new Vector2(newSize, targetArea.sizeDelta.y);
        }
    }

    private void MoveLine()
    {
        if (minigameBar == null || movingLine == null) return;

        float maxLimit = GetTravelMaxLimit(movingLine);
        float minLimit = -maxLimit;

        float step = currentLineSpeed * Time.deltaTime;

        if (movingRight) // Jika vertical, ini berarti bergerak ke ATAS
        {
            if (isVertical)
            {
                movingLine.anchoredPosition += new Vector2(0, step);
                if (movingLine.anchoredPosition.y >= maxLimit)
                {
                    movingLine.anchoredPosition = new Vector2(movingLine.anchoredPosition.x, maxLimit);
                    movingRight = false;
                }
            }
            else
            {
                movingLine.anchoredPosition += new Vector2(step, 0);
                if (movingLine.anchoredPosition.x >= maxLimit)
                {
                    movingLine.anchoredPosition = new Vector2(maxLimit, movingLine.anchoredPosition.y);
                    movingRight = false;
                }
            }
        }
        else // Jika vertical, ini berarti bergerak ke BAWAH
        {
            if (isVertical)
            {
                movingLine.anchoredPosition -= new Vector2(0, step);
                if (movingLine.anchoredPosition.y <= minLimit)
                {
                    movingLine.anchoredPosition = new Vector2(movingLine.anchoredPosition.x, minLimit);
                    movingRight = true;
                }
            }
            else
            {
                movingLine.anchoredPosition -= new Vector2(step, 0);
                if (movingLine.anchoredPosition.x <= minLimit)
                {
                    movingLine.anchoredPosition = new Vector2(minLimit, movingLine.anchoredPosition.y);
                    movingRight = true;
                }
            }
        }
    }

    private void CheckHit()
    {
        if (isStriking || targetArea == null || movingLine == null) return;

        float targetHalf = GetHalfExtentAlongAxis(targetArea, isVertical);
        float targetCenter = isVertical ? targetArea.anchoredPosition.y : targetArea.anchoredPosition.x;
        float targetMin = targetCenter - targetHalf;
        float targetMax = targetCenter + targetHalf;

        float linePos = isVertical ? movingLine.anchoredPosition.y : movingLine.anchoredPosition.x;

        bool isHit = (linePos >= targetMin && linePos <= targetMax);

        if (strikeCoroutine != null) StopCoroutine(strikeCoroutine);
        strikeCoroutine = StartCoroutine(StrikeRoutine(isHit));
    }

    private System.Collections.IEnumerator StrikeRoutine(bool isHit)
    {
        isStriking = true;

        if (isHit)
        {
            // Animasi ayunan kapak hanya dijalankan saat tebasan berhasil mengenai target area
            if (playerAnimator != null && !string.IsNullOrEmpty(chopStrikeTrigger))
            {
                playerAnimator.ResetTrigger(chopStrikeTrigger);
                playerAnimator.SetTrigger(chopStrikeTrigger);
            }

            // Tunggu animasi ayunan kapak sampai kapak seolah-olah menyentuh pohon
            yield return new WaitForSeconds(strikeHitDelay);

            // SUKSES MENEBANG (Dapatkan impact, efek partikel, dan lanjut progress)
            currentTree.currentHits++;
            UpdateTreeVisuals();
            LayeredSfxPlayer.Instance.PlayCue("TreeChopHit", currentTree != null ? currentTree.transform.position : transform.position);

            // Efek partikel dan getar (terjadi pas kapak nyentuh pohon)
            if (currentTree != null && currentTree.hitParticle != null) 
            {
                // Cek apakah partikel ini berupa Prefab (belum ada di Scene)
                if (!currentTree.hitParticle.gameObject.scene.IsValid())
                {
                    // Spawn partikel baru di posisi pohon (ketinggian dada)
                    ParticleSystem spawnedParticle = Instantiate(currentTree.hitParticle, currentTree.transform.position + Vector3.up * 1.2f, Quaternion.identity);
                    LayeredSfxPlayer.ForceUnscaledParticles(spawnedParticle.gameObject);
                    spawnedParticle.Play(true);
                    Destroy(spawnedParticle.gameObject, spawnedParticle.main.duration + 1f); // Bersihkan setelah selesai
                }
                else
                {
                    // Partikel sudah ada di dalam Scene
                    currentTree.hitParticle.gameObject.SetActive(true);
                    LayeredSfxPlayer.ForceUnscaledParticles(currentTree.hitParticle.gameObject);
                    currentTree.hitParticle.Play(true);
                }
            }

            StartCameraShake(hitCameraShakeForce, hitCameraShakeDuration);

            if (currentTree.currentHits >= maxHits)
            {
                MinigameWin();
            }
            else
            {
                // Lanjut ke tebasan berikutnya
                UpdateTargetSize();
                int countedFails = Mathf.Min(currentTree.currentFails, maxFailPenaltyCount);
                currentLineSpeed = baseLineSpeed * Mathf.Pow(speedMultiplierPerHit, currentTree.currentHits) * Mathf.Pow(speedMultiplierPerFail, countedFails);
                RandomizeTargetPosition();
                
                isStriking = false;
            }
        }
        else
        {
            // GAGAL MENEBANG: animasi tebang tidak berjalan, UI bar + kamera ikut shake lebih kuat
            if (playerAnimator != null && !string.IsNullOrEmpty(chopStrikeTrigger))
            {
                playerAnimator.ResetTrigger(chopStrikeTrigger);
            }

            if (currentTree != null)
            {
                currentTree.currentFails++;
            }
            
            OnMinigameFailedRound?.Invoke();
            LayeredSfxPlayer.Instance.PlayCue("TreeChopFail", transform.position);

            float camShakeDur = failCameraShakeDuration > 0f ? failCameraShakeDuration : failDelay;
            StartCameraShake(failCameraShakeForce, camShakeDur);

            CacheAndResetUiPosition();

            float shakeTimer = 0f;
            while (shakeTimer < failDelay)
            {
                shakeTimer += Time.deltaTime;

                if (cachedUiRect != null)
                {
                    float offsetX = UnityEngine.Random.Range(-failUIShakeIntensityX, failUIShakeIntensityX);
                    float offsetY = UnityEngine.Random.Range(-failUIShakeIntensityY, failUIShakeIntensityY);
                    cachedUiRect.anchoredPosition = cachedUiOriginalPos + new Vector2(offsetX, offsetY);
                }

                yield return null;
            }

            // Kembalikan UI ke posisi semula setelah selesai getar
            RestoreUiPosition();

            // Perbarui kecepatan akibat pinalti gagal
            int countedFails = currentTree != null ? Mathf.Min(currentTree.currentFails, maxFailPenaltyCount) : 0;
            currentLineSpeed = baseLineSpeed * Mathf.Pow(speedMultiplierPerHit, currentTree != null ? currentTree.currentHits : 0) * Mathf.Pow(speedMultiplierPerFail, countedFails);
            
            isStriking = false;
        }
    }

    private void StartCameraShake(float force, float duration)
    {
        if (force <= 0f || duration <= 0f) return;

        EnsureActiveCamerasCanHearImpulse();
        if (shakeImpulse != null)
        {
            shakeImpulse.GenerateImpulseWithForce(force);
        }

        if (cameraShakeCoroutine != null)
        {
            StopCoroutine(cameraShakeCoroutine);
            RestoreFallbackCameraPosition();
        }
        cameraShakeCoroutine = StartCoroutine(CameraShakeRoutine(force, duration));
    }

    private System.Collections.IEnumerator CameraShakeRoutine(float force, float duration)
    {
        bool hasActiveVcamListener = HasActiveVirtualCameraListener();
        activeFallbackCam = !hasActiveVcamListener ? Camera.main : null;
        hasFallbackCamOffset = activeFallbackCam != null;
        if (hasFallbackCamOffset)
        {
            activeFallbackOriginalLocalPos = activeFallbackCam.transform.localPosition;
        }

        float timer = 0f;
        float burstInterval = 0.06f;
        float nextBurstTime = 0f;

        while (timer < duration)
        {
            timer += Time.deltaTime;
            float decay = 1f - Mathf.Clamp01(timer / Mathf.Max(0.01f, duration));

            if (hasActiveVcamListener)
            {
                if (timer >= nextBurstTime)
                {
                    EmitCameraImpulseBurst(force, decay);
                    nextBurstTime += burstInterval;
                }
            }
            else if (hasFallbackCamOffset && activeFallbackCam != null)
            {
                float strength = force * 0.25f * decay;
                activeFallbackCam.transform.localPosition = activeFallbackOriginalLocalPos + new Vector3(
                    UnityEngine.Random.Range(-strength, strength),
                    UnityEngine.Random.Range(-strength, strength),
                    0f
                );
            }

            yield return null;
        }

        RestoreFallbackCameraPosition();
        cameraShakeCoroutine = null;
    }

    private void CacheAndResetUiPosition()
    {
        if (minigameUI == null) return;
        if (cachedUiRect == null)
        {
            cachedUiRect = minigameUI.GetComponent<RectTransform>();
        }
        if (cachedUiRect != null)
        {
            if (!hasCachedUiOriginalPos)
            {
                cachedUiOriginalPos = cachedUiRect.anchoredPosition;
                hasCachedUiOriginalPos = true;
            }
            else
            {
                cachedUiRect.anchoredPosition = cachedUiOriginalPos;
            }
        }
    }

    private void RestoreFallbackCameraPosition()
    {
        if (hasFallbackCamOffset && activeFallbackCam != null)
        {
            activeFallbackCam.transform.localPosition = activeFallbackOriginalLocalPos;
        }
        hasFallbackCamOffset = false;
        activeFallbackCam = null;
    }

    private void RestoreUiPosition()
    {
        if (cachedUiRect != null && hasCachedUiOriginalPos)
        {
            cachedUiRect.anchoredPosition = cachedUiOriginalPos;
        }
    }

    private void RestoreUiAndCameraState()
    {
        RestoreUiPosition();
        RestoreFallbackCameraPosition();
    }

    private CinemachineVirtualCameraBase GetActiveBrainVirtualCamera()
    {
        Camera mainCam = Camera.main;
        if (mainCam == null) return null;

        CinemachineBrain brain = mainCam.GetComponent<CinemachineBrain>();
        if (brain != null && brain.ActiveVirtualCamera is Component activeVcamComp)
        {
            return activeVcamComp.GetComponent<CinemachineVirtualCameraBase>();
        }
        return null;
    }

    private void EnsureActiveCamerasCanHearImpulse()
    {
        EnsureListenerOnVcam(treeCamera);
        EnsureListenerOnVcam(GetActiveBrainVirtualCamera());
    }

    private void EnsureListenerOnVcam(CinemachineVirtualCameraBase vcam)
    {
        if (vcam == null) return;
        CinemachineImpulseListener listener = vcam.GetComponent<CinemachineImpulseListener>();
        if (listener == null)
        {
            listener = vcam.gameObject.AddComponent<CinemachineImpulseListener>();
            listener.m_ApplyAfter = CinemachineCore.Stage.Noise;
            listener.m_ChannelMask = 1;
            listener.m_Gain = 1f;
            listener.m_Use2DDistance = false;
            listener.m_UseCameraSpace = true;
        }
    }

    private bool HasActiveVirtualCameraListener()
    {
        if (treeCamera != null && treeCamera.isActiveAndEnabled && treeCamera.GetComponent<CinemachineImpulseListener>() != null)
        {
            return true;
        }

        CinemachineVirtualCameraBase activeBrainVcam = GetActiveBrainVirtualCamera();
        return activeBrainVcam != null && activeBrainVcam.GetComponent<CinemachineImpulseListener>() != null;
    }

    private void EmitCameraImpulseBurst(float baseForce, float decay)
    {
        if (failImpulseDefinition == null)
        {
            failImpulseDefinition = new CinemachineImpulseDefinition
            {
                m_ImpulseChannel = 1,
                m_ImpulseShape = CinemachineImpulseDefinition.ImpulseShapes.Rumble,
                m_ImpulseDuration = 0.14f,
                m_ImpulseType = CinemachineImpulseDefinition.ImpulseTypes.Uniform,
                m_DissipationRate = 0.25f,
                m_DissipationDistance = 100f,
                m_PropagationSpeed = 343f
            };
        }

        Vector2 dir = UnityEngine.Random.insideUnitCircle;
        if (dir.sqrMagnitude < 0.1f) dir = new Vector2(1f, 0.5f);
        dir.Normalize();

        Vector3 vel = new Vector3(dir.x, dir.y, 0f) * (baseForce * Mathf.Max(0.2f, decay));
        Vector3 origin = playerTransform != null ? playerTransform.position : transform.position;
        failImpulseDefinition.CreateEvent(origin, vel);
    }

    private void OnDisable()
    {
        if (isPlaying)
        {
            QuitMinigame();
        }
        else
        {
            RestoreQuestUI();
            RestoreChopCamera();
        }

        UnregisterBlendOverride();
    }

    private void OnDestroy()
    {
        UnregisterBlendOverride();
    }

    private void RegisterBlendOverride()
    {
        if (hasRegisteredBlendOverride) return;
        previousBlendOverride = CinemachineCore.GetBlendOverride;
        CinemachineCore.GetBlendOverride = OnCinemachineBlendOverride;
        hasRegisteredBlendOverride = true;
    }

    private void UnregisterBlendOverride()
    {
        if (!hasRegisteredBlendOverride) return;
        if (CinemachineCore.GetBlendOverride == (CinemachineCore.GetBlendOverrideDelegate)OnCinemachineBlendOverride)
        {
            CinemachineCore.GetBlendOverride = previousBlendOverride;
        }
        previousBlendOverride = null;
        hasRegisteredBlendOverride = false;
    }

    private CinemachineBlendDefinition OnCinemachineBlendOverride(
        ICinemachineCamera fromVcam,
        ICinemachineCamera toVcam,
        CinemachineBlendDefinition defaultBlend,
        MonoBehaviour owner)
    {
        if (treeCamera != null)
        {
            GameObject chopCamObj = treeCamera.gameObject;
            if (toVcam != null && toVcam.VirtualCameraGameObject == chopCamObj)
            {
                return new CinemachineBlendDefinition(
                    CinemachineBlendDefinition.Style.EaseInOut,
                    Mathf.Max(0f, chopCamEnterBlendDuration));
            }

            if (fromVcam != null && fromVcam.VirtualCameraGameObject == chopCamObj)
            {
                return new CinemachineBlendDefinition(
                    CinemachineBlendDefinition.Style.EaseInOut,
                    Mathf.Max(0f, chopCamExitBlendDuration));
            }
        }

        if (previousBlendOverride != null)
        {
            return previousBlendOverride(fromVcam, toVcam, defaultBlend, owner);
        }

        return defaultBlend;
    }

    private void ApplyChopHintText()
    {
        if (chopHintText == null && minigameUI != null)
        {
            TMP_Text[] candidates = minigameUI.GetComponentsInChildren<TMP_Text>(true);
            TMP_Text fallback = null;
            for (int i = 0; i < candidates.Length; i++)
            {
                TMP_Text t = candidates[i];
                if (t == null) continue;
                bool isInsideBar = minigameBar != null && (t.transform == minigameBar || t.transform.IsChildOf(minigameBar));
                if (!isInsideBar)
                {
                    chopHintText = t;
                    break;
                }
                if (fallback == null) fallback = t;
            }
            if (chopHintText == null) chopHintText = fallback;
        }

        if (chopHintText == null) return;

        if (!string.IsNullOrEmpty(chopHintMessage))
        {
            chopHintText.text = chopHintMessage;
        }

        chopHintText.alignment = TextAlignmentOptions.Center;
        chopHintText.textWrappingMode = TextWrappingModes.NoWrap;
        chopHintText.overflowMode = TextOverflowModes.Overflow;
        if (chopHintText.fontSize > 28f)
        {
            chopHintText.fontSize = 26f;
        }

        RectTransform rt = chopHintText.rectTransform;
        if (rt != null && rt.sizeDelta.x < 420f)
        {
            rt.sizeDelta = new Vector2(420f, rt.sizeDelta.y);
        }
    }

    private void HideQuestUI()
    {
        if (!hideQuestUiDuringMinigame) return;

        var candidates = new List<GameObject>();
        if (questUiElementsToHide != null)
        {
            for (int i = 0; i < questUiElementsToHide.Length; i++)
            {
                if (questUiElementsToHide[i] != null) candidates.Add(questUiElementsToHide[i]);
            }
        }

        QuestUI[] questUIs = FindObjectsByType<QuestUI>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        for (int i = 0; i < questUIs.Length; i++)
        {
            QuestUI q = questUIs[i];
            if (q == null) continue;
            if (q.titleText != null) candidates.Add(q.titleText.gameObject);
            if (q.objectiveText != null) candidates.Add(q.objectiveText.gameObject);

            // Hanya nonaktifkan objek QuestUI sendiri bila memang berupa elemen UI Canvas, bukan QuestManager
            if (q.GetComponent<RectTransform>() != null && q.GetComponent<QuestManager>() == null)
            {
                candidates.Add(q.gameObject);
            }
        }

        TryCollectNamedHudElement(candidates, "TitleText");
        TryCollectNamedHudElement(candidates, "ObjectiveText");

        for (int i = 0; i < candidates.Count; i++)
        {
            GameObject go = candidates[i];
            if (go != null && go.activeSelf && !hiddenQuestObjects.Contains(go))
            {
                go.SetActive(false);
                hiddenQuestObjects.Add(go);
            }
        }
    }

    private static void TryCollectNamedHudElement(List<GameObject> targetList, string objectName)
    {
        GameObject nonDialogue = GameObject.Find("NonDialogue");
        if (nonDialogue != null)
        {
            Transform child = nonDialogue.transform.Find(objectName);
            if (child != null) targetList.Add(child.gameObject);
        }

        GameObject found = GameObject.Find(objectName);
        if (found != null && found.GetComponent<RectTransform>() != null)
        {
            targetList.Add(found);
        }
    }

    private void RestoreQuestUI()
    {
        for (int i = 0; i < hiddenQuestObjects.Count; i++)
        {
            if (hiddenQuestObjects[i] != null)
            {
                hiddenQuestObjects[i].SetActive(true);
            }
        }
        hiddenQuestObjects.Clear();
    }

    private void ActivateChopCamera()
    {
        if (treeCamera == null) return;

        if (!hasSavedTreeCamState)
        {
            savedTreeCamPriority = treeCamera.Priority;
            savedTreeCamFOV = treeCamera.m_Lens.FieldOfView;
            savedTreeCamFollow = treeCamera.Follow;
            savedTreeCamLookAt = treeCamera.LookAt;
            hasSavedTreeCamState = true;
        }

        if (lockConsistentChopCamera && playerTransform != null)
        {
            treeCamera.Follow = null;
            treeCamera.LookAt = null;
            treeCamera.transform.SetParent(null, true);
            treeCamera.transform.localScale = Vector3.one;

            Vector3 playerPos = playerTransform.position;
            Vector3 toTree = currentTree != null
                ? (currentTree.transform.position - playerPos)
                : playerTransform.forward * choppingDistance;
            toTree.y = 0f;
            float treeDist = toTree.magnitude;
            if (treeDist < 0.05f)
            {
                toTree = playerTransform.forward;
                toTree.y = 0f;
                treeDist = choppingDistance;
            }
            if (toTree.sqrMagnitude < 0.0001f) toTree = Vector3.forward;
            toTree.Normalize();

            // Tempatkan kamera di belakang bahu kanan berorientasi terhadap vektor player->pohon
            // sehingga batang pohon di sisi kiri DAN Wirabaya beserta ayunan kapak sama-sama terlihat utuh.
            Vector3 camFwd = (Quaternion.Euler(0f, chopCamShoulderAngle, 0f) * toTree).normalized;
            Vector3 camRight = Vector3.Cross(Vector3.up, camFwd).normalized;

            float clampedTreeDist = Mathf.Clamp(treeDist, 1.0f, 3.8f);
            Vector3 subjectMid = playerPos + toTree * (clampedTreeDist * 0.35f);
            float dynamicDistance = chopCamDistance + Mathf.Max(0f, clampedTreeDist - 1.2f) * 0.30f;

            Vector3 lookTarget = subjectMid + camRight * chopCamLookRightOffset + Vector3.up * chopCamTargetElevation;
            Vector3 desiredCamPos = subjectMid - camFwd * dynamicDistance + camRight * chopCamShoulderRightOffset + Vector3.up * chopCamCameraElevation;

            if (Physics.Raycast(desiredCamPos + Vector3.up * 2f, Vector3.down, out RaycastHit groundHit, 4.5f, ~0, QueryTriggerInteraction.Ignore))
            {
                Collider gCol = groundHit.collider;
                bool isSubject = gCol != null && (gCol.transform.IsChildOf(playerTransform) || (currentTree != null && gCol.transform.IsChildOf(currentTree.transform)));
                if (!isSubject)
                {
                    desiredCamPos.y = Mathf.Max(desiredCamPos.y, groundHit.point.y + 0.9f);
                }
            }

            Vector3 camDir = desiredCamPos - lookTarget;
            float camDist = camDir.magnitude;
            if (camDist > 0.01f)
            {
                camDir /= camDist;
                RaycastHit[] hits = Physics.SphereCastAll(lookTarget, 0.18f, camDir, camDist, ~0, QueryTriggerInteraction.Ignore);
                float nearestDist = camDist;
                for (int i = 0; i < hits.Length; i++)
                {
                    Collider col = hits[i].collider;
                    if (col == null) continue;
                    if (col.transform.IsChildOf(playerTransform)) continue;
                    if (currentTree != null && col.transform.IsChildOf(currentTree.transform)) continue;
                    if (hits[i].distance < nearestDist)
                    {
                        nearestDist = hits[i].distance;
                    }
                }
                desiredCamPos = lookTarget + camDir * Mathf.Max(1.6f, nearestDist - 0.1f);
            }

            Quaternion chopRot = Quaternion.LookRotation((lookTarget - desiredCamPos).normalized, Vector3.up);
            treeCamera.transform.position = desiredCamPos;
            treeCamera.transform.rotation = chopRot;
            treeCamera.m_Lens.FieldOfView = chopCameraFOV;

            SyncFollowCameraToPose(chopRot, resetFollowState: true);
        }

        treeCamera.Priority = chopCameraPriority;
        treeCamera.gameObject.SetActive(true);
    }

    private void RestoreChopCamera()
    {
        if (treeCamera == null || !hasSavedTreeCamState) return;

        // Sinkronkan PlayerFollowCamera ke sudut ChopCamera sebelum dinonaktifkan, dan biarkan ChopCamera
        // tetap berada di pose dunia saat ini agar blend keluar Cinemachine tidak menyapu ke posisi lokal lama.
        SyncFollowCameraToPose(treeCamera.transform.rotation, resetFollowState: false);

        treeCamera.Priority = savedTreeCamPriority;
        treeCamera.m_Lens.FieldOfView = savedTreeCamFOV;
        treeCamera.Follow = savedTreeCamFollow;
        treeCamera.LookAt = savedTreeCamLookAt;
        treeCamera.gameObject.SetActive(false);
        hasSavedTreeCamState = false;
    }

    private void SyncFollowCameraToPose(Quaternion cameraRotation, bool resetFollowState)
    {
        Vector3 euler = cameraRotation.eulerAngles;
        float pitch = euler.x > 180f ? euler.x - 360f : euler.x;
        float yaw = euler.y;

        if (playerTransform != null)
        {
            var tpc = playerTransform.GetComponent<StarterAssets.ThirdPersonController>();
            if (tpc != null)
            {
                tpc.SetCameraTargetAngles(yaw, pitch);
            }
        }

        if (!resetFollowState) return;

        CinemachineVirtualCameraBase[] allVcams = FindObjectsByType<CinemachineVirtualCameraBase>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
        for (int i = 0; i < allVcams.Length; i++)
        {
            if (allVcams[i] != null && allVcams[i] != treeCamera)
            {
                allVcams[i].PreviousStateIsValid = false;
            }
        }
    }

    private void MinigameWin()
    {
        CuttableTree completedTree = currentTree;
        CleanupMinigameSession(stopCameraShake: false);

        // Picu animasi jatuh dan dissolve
        if (completedTree != null)
        {
            completedTree.TriggerFallAndDissolve(playerTransform);
            completedTree.DisableInteraction(); // Matikan interaksi agar teks tidak muncul lagi
        }

        OnMinigameComplete?.Invoke();
    }

    /// <summary>
    /// FIX B Helper: Set DisableMovement pada ThirdPersonController via reflection.
    /// Tanpa ini, WeightAnimationScript tidak tahu bahwa movement sedang dikunci.
    /// </summary>
    private void SetTpcDisableMovement(MonoBehaviour tpc, bool value)
    {
        if (tpc == null) return;
        
        // Coba cari sebagai Field (karena di StarterAssets biasanya public bool DisableMovement;)
        System.Reflection.FieldInfo field = tpc.GetType().GetField("DisableMovement");
        if (field != null)
        {
            field.SetValue(tpc, value);
            return;
        }

        // Fallback coba cari sebagai Property
        System.Reflection.PropertyInfo prop = tpc.GetType().GetProperty("DisableMovement");
        if (prop != null && prop.CanWrite)
        {
            prop.SetValue(tpc, value);
        }
    }

    private void QuitMinigame()
    {
        CleanupMinigameSession(stopCameraShake: true);
    }

    private void CleanupMinigameSession(bool stopCameraShake)
    {
        isPlaying = false;
        isStriking = false;
        if (strikeCoroutine != null)
        {
            StopCoroutine(strikeCoroutine);
            strikeCoroutine = null;
        }
        if (stopCameraShake && cameraShakeCoroutine != null)
        {
            StopCoroutine(cameraShakeCoroutine);
            cameraShakeCoroutine = null;
        }
        if (walkCoroutine != null)
        {
            StopCoroutine(walkCoroutine);
            walkCoroutine = null;
        }

        RestoreUiAndCameraState();
        RestoreQuestUI();
        if (minigameUI != null) minigameUI.SetActive(false);
        RestoreChopCamera();

        // Panggil animasi berhenti dan bersihkan sisa trigger
        if (playerAnimator != null)
        {
            if (!string.IsNullOrEmpty(chopStrikeTrigger)) playerAnimator.ResetTrigger(chopStrikeTrigger);
            if (!string.IsNullOrEmpty(startChoppingTrigger)) playerAnimator.ResetTrigger(startChoppingTrigger);
            if (!string.IsNullOrEmpty(stopChoppingTrigger)) playerAnimator.SetTrigger(stopChoppingTrigger);
        }

        if (playerMovement != null) playerMovement.enabled = true;
        // FIX B: Lepas DisableMovement agar WeightAnimationScript kembali normal
        SetTpcDisableMovement(playerMovement, false);

        if (suspendedHandItemDuringChop && playerTransform != null)
        {
            var pc = playerTransform.GetComponent<PlayerControl>();
            var itemCtrl = playerTransform.GetComponent<PlayerItemController>();
            if (itemCtrl != null && itemCtrl.currentAmount > 0)
            {
                if (pc != null && pc.IsAxeWeaponEquipped()) pc.ForceSheathImmediate();
                itemCtrl.SuspendHandVisualForTool(false);
            }
        }
        suspendedHandItemDuringChop = false;

        currentTree = null;
    }

    private void RandomizeTargetPosition()
    {
        if (minigameBar == null || targetArea == null) return;

        float maxLimit = GetTravelMaxLimit(targetArea);
        float minLimit = -maxLimit;
        
        float randomPos = Random.Range(minLimit, maxLimit);
        
        if (isVertical)
            targetArea.anchoredPosition = new Vector2(targetArea.anchoredPosition.x, randomPos);
        else
            targetArea.anchoredPosition = new Vector2(randomPos, targetArea.anchoredPosition.y);
    }

    private void UpdateTreeVisuals()
    {
        if (currentTree == null || currentTree.treeStages == null || currentTree.treeStages.Length == 0) return;

        // Nonaktifkan semua model di pohon yang sedang dipotong
        for (int i = 0; i < currentTree.treeStages.Length; i++)
        {
            if (currentTree.treeStages[i] != null)
                currentTree.treeStages[i].SetActive(false);
        }

        // Aktifkan model yang sesuai dengan jumlah hit
        int stageIndex = Mathf.Clamp(currentTree.currentHits, 0, currentTree.treeStages.Length - 1);
        if (currentTree.treeStages[stageIndex] != null)
        {
            currentTree.treeStages[stageIndex].SetActive(true);
        }
    }
}
