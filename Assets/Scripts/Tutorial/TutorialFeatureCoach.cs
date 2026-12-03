using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using StarterAssets;

/// <summary>
/// Pengarah & penguji bertahap seluruh fitur pemain di scene Tutorial:
/// - Menguji input nyata untuk WASD (jalan), Left Shift (lari), dan Space (lompat)
/// - Menampilkan notifikasi bergaya Alur 1 (ChapterBannerUI Aksara Jawa, RegionDiscoveryUI, & gold stage toast)
/// - Menampilkan kartu panduan kontrol & fitur di layar sesuai tahapan objektif
/// - Membuka akses senjata saat memasuki fase Parry/Battle dan menjaga agar tidak softlock mati saat latihan.
/// </summary>
public class TutorialFeatureCoach : MonoBehaviour
{
    [Header("Player & UI References")]
    public Transform playerTransform;
    public StarterAssetsInputs playerInputs;
    public PlayerControl playerControl;
    public PlayerStatus playerStatus;
    public PlayerParry playerParry;
    public PlayerTakedown playerTakedown;

    [Header("Alur-1 Banners & Audio")]
    public ChapterBannerUI chapterBanner;
    public RegionDiscoveryUI regionDiscovery;
    public AudioSource sfxSource;
    public AudioClip notifyClip;
    public AudioClip confirmClip;

    [Header("Coach Banner UI")]
    public GameObject hintCardRoot;
    public TMP_Text hintTitleText;
    public TMP_Text hintBodyText;

    [Header("Stage Notification Toast UI")]
    public GameObject toastRoot;
    public CanvasGroup toastCanvasGroup;
    public TMP_Text toastBadgeText;
    public TMP_Text toastTitleText;
    public TMP_Text toastSubtitleText;

    [Header("Objective IDs")]
    public string wasdObjectiveId = "obj_Tut_Wasd";
    public string sprintObjectiveId = "obj_Tut_Sprint";
    public string jumpObjectiveId = "obj_Tut_Jump";
    public string parkourObjectiveId = "obj_Tut_Parkour";
    public string collectWoodObjectiveId = "obj_Tut_KumpulKayu";
    public string buildWoodObjectiveId = "obj_Tut_TaruhKayu";
    public string stealthObjectiveId = "obj_Tut_Stealth";
    public string parryObjectiveId = "obj_Tut_Parry";
    public string battleObjectiveId = "obj_Tut_Battle3Guard";
    public string bicara1Id = "obj_Tut_Bicara1";
    public string bicara2Id = "obj_Tut_Bicara2";
    public string bicara3Id = "obj_Tut_Bicara3";
    public string bicara4Id = "obj_Tut_Bicara4";
    public string bicara5Id = "obj_Tut_Bicara5";

    private float wasdDistanceAccum = 0f;
    private float sprintTimeAccum = 0f;
    private bool wasJumpPressed = false;
    private bool hasUnlockedWeaponForParry = false;
    private bool hasShownPrologBanner = false;
    private bool hasShownRegionBanner = false;
    private Vector3 lastPlayerPos;
    private string lastActiveObjectiveId = "";
    private Coroutine toastRoutine;

    private void Start()
    {
        if (playerTransform == null)
        {
            var tpc = FindFirstObjectByType<ThirdPersonController>();
            if (tpc != null) playerTransform = tpc.transform;
        }
        if (playerTransform != null)
        {
            lastPlayerPos = playerTransform.position;
            if (playerInputs == null) playerInputs = playerTransform.GetComponent<StarterAssetsInputs>();
            if (playerControl == null) playerControl = playerTransform.GetComponent<PlayerControl>();
            if (playerStatus == null) playerStatus = playerTransform.GetComponent<PlayerStatus>();
            if (playerParry == null) playerParry = playerTransform.GetComponent<PlayerParry>();
            if (playerTakedown == null) playerTakedown = playerTransform.GetComponent<PlayerTakedown>();
        }

        if (chapterBanner == null) chapterBanner = FindFirstObjectByType<ChapterBannerUI>(FindObjectsInactive.Include);
        if (regionDiscovery == null) regionDiscovery = FindFirstObjectByType<RegionDiscoveryUI>(FindObjectsInactive.Include);

        if (playerParry != null) playerParry.parryObjectiveId = parryObjectiveId;
        if (playerTakedown != null) playerTakedown.takedownObjectiveId = stealthObjectiveId;

        if (playerControl != null)
        {
            playerControl.hasSwordEquipped = false;
            playerControl.isSwordSheathed = true;
            playerControl.requireSwordToAttack = true;
            if (playerControl.SwordInHand != null) playerControl.SwordInHand.SetActive(false);
        }

        EnsureGameplayCanvasActive();
        EnsureHintCard();
        EnsureToastUi();
        RefreshHintDisplay();

        if (!hasShownPrologBanner)
        {
            hasShownPrologBanner = true;
            StartCoroutine(PlayPrologBannerSoon());
        }
    }

    private IEnumerator PlayPrologBannerSoon()
    {
        yield return new WaitForSeconds(0.55f);
        if (chapterBanner != null)
        {
            chapterBanner.ShowChapter(
                "PROLOG",
                "PELATARAN PENGAWAL",
                "Temui sosok pengawal di pelataran ujian",
                "ꦥꦼꦭꦠꦫꦤ꧀ ꦥꦼꦔꦮꦭ꧀"
            );
        }
        else
        {
            ShowStageToast("PROLOG", "PELATARAN PENGAWAL", "Temui sosok pengawal di pelataran ujian", playConfirm: false);
        }
    }

    private void Update()
    {
        if (QuestManager.Instance == null || QuestManager.Instance.currentQuest == null)
        {
            SetHintVisible(false);
            return;
        }

        // Jaga agar tidak mati softlock selama latihan di scene Tutorial
        if (playerStatus != null && playerStatus.health < 18f)
        {
            playerStatus.Heal(35f);
        }

        bool isPausedOrDialogue = Time.timeScale <= 0.01f
            || CutsceneLock.IsPlaying
            || (DialogueManager.Instance != null && DialogueManager.Instance.subtitlePanel != null && DialogueManager.Instance.subtitlePanel.activeInHierarchy);

        ObjectiveProgress activeObj = GetCurrentActiveObjective();
        string activeId = activeObj != null ? activeObj.objectiveId : "";

        if (activeId != lastActiveObjectiveId)
        {
            lastActiveObjectiveId = activeId;
            OnObjectiveChanged(activeId);
        }

        if (isPausedOrDialogue || string.IsNullOrEmpty(activeId) || activeId == bicara1Id)
        {
            SetHintVisible(false);
            if (playerTransform != null) lastPlayerPos = playerTransform.position;
            return;
        }

        SetHintVisible(true);
        EvaluateStageInput(activeId);
    }

    private void OnObjectiveChanged(string activeId)
    {
        wasdDistanceAccum = 0f;
        sprintTimeAccum = 0f;
        if (playerTransform != null) lastPlayerPos = playerTransform.position;

        if ((activeId == parryObjectiveId || activeId == battleObjectiveId) && !hasUnlockedWeaponForParry)
        {
            hasUnlockedWeaponForParry = true;
            if (playerControl != null)
            {
                playerControl.requireSwordToAttack = true;
                playerControl.UnlockWeapon(autoDraw: activeId == battleObjectiveId);
            }
        }

        RefreshHintDisplay();
        TriggerStageNotificationForObjective(activeId);
    }

    private void TriggerStageNotificationForObjective(string activeId)
    {
        if (string.IsNullOrEmpty(activeId) || activeId == bicara1Id) return;

        if (activeId == wasdObjectiveId)
            ShowStageToast("TAHAP 1 • GERAK DASAR", "KENDALI GERAK WIRABAYA", "Uji langkah [WASD], berlari, dan melompat");
        else if (activeId == sprintObjectiveId)
            ShowStageToast("GERAK DASAR", "UJI KECEPATAN", "Tahan [Left Shift] + [WASD] untuk berlari", playConfirm: true);
        else if (activeId == jumpObjectiveId)
            ShowStageToast("GERAK DASAR", "UJI KETANGKASAN", "Tekan [Space] untuk melompat", playConfirm: true);
        else if (activeId == parkourObjectiveId)
        {
            if (!hasShownRegionBanner && regionDiscovery != null)
            {
                hasShownRegionBanner = true;
                regionDiscovery.Show(
                    "WILAYAH: ARENA UJIAN",
                    "ꦥꦼꦭꦠꦫꦤ꧀ ꦩꦗꦥꦲꦶꦠ꧀",
                    "PELATARAN MAJAPAHIT",
                    "Taklukkan 5 rintangan Parkour menggunakan [Space]"
                );
            }
            else
            {
                ShowStageToast("TAHAP 2 • PARKOUR", "LINTASAN 5 RINTANGAN", "Lompati dan panjat Obstacle 1 hingga 5 [Space]", playConfirm: true);
            }
        }
        else if (activeId == collectWoodObjectiveId)
            ShowStageToast("PARKOUR TUNTAS!", "UJIAN API UNGGUN", "Kumpulkan 8 kayu [F] sambil waspadai Guard pengganggu", playConfirm: true);
        else if (activeId == bicara2Id)
            ShowStageToast("API UNGGUN MENYALA!", "LAPOR KE SENSEI", "Temui Sensei di pos Api Unggun [F]", playConfirm: true);
        else if (activeId == parryObjectiveId)
            ShowStageToast("TAHAP 4 • PENANGKISAN", "PEDANG & PARRY", "Hunus pedang [R] dan tangkis serangan Guard [Klik Kanan]");
        else if (activeId == bicara3Id)
            ShowStageToast("TANGKISAN SEMPURNA!", "LANJUT KE KESENYAPAN", "Temui Sensei [F] untuk latihan menyergap", playConfirm: true);
        else if (activeId == stealthObjectiveId)
            ShowStageToast("TAHAP 5 • KESENYAPAN", "PENYERGAPAN SENYAP", "Endap dari belakang di luar kerucut merah, tekan [E]");
        else if (activeId == bicara4Id)
            ShowStageToast("PENYERGAPAN BERSIH!", "MENUJU UJIAN AKHIR", "Temui Sensei [F] sebelum pertarungan 3 Pengawal", playConfirm: true);
        else if (activeId == battleObjectiveId)
            ShowStageToast("UJIAN AKHIR • TEMPUR", "3 PENGAWAL PENJAGA", "Gunakan Combo, Heavy, Parry, Lock [Tab], & Skill [C/B/V]");
        else if (activeId == bicara5Id)
            ShowStageToast("UJIAN PROLOG SELESAI!", "SEMUA PENGAWAL TUMBANG", "Temui Sensei [F] di Candi Bentar menuju Chapter 1", playConfirm: true);
    }

    public void ShowStageToast(string badge, string title, string subtitle, bool playConfirm = false)
    {
        EnsureToastUi();
        if (toastBadgeText != null) toastBadgeText.text = badge;
        if (toastTitleText != null) toastTitleText.text = title;
        if (toastSubtitleText != null) toastSubtitleText.text = subtitle;

        AudioClip clip = playConfirm && confirmClip != null ? confirmClip : notifyClip;
        LayeredSfxPlayer.Instance.PlayCombinedClip(clip, playConfirm ? "UINotify" : "UIConfirm", null, 0.85f, 0.97f, 1.04f, 0f, ignoreListenerPause: true);

        if (toastRoot != null && toastCanvasGroup != null)
        {
            toastRoot.SetActive(true);
            if (toastRoutine != null) StopCoroutine(toastRoutine);
            toastRoutine = StartCoroutine(ToastFadeRoutine());
        }
    }

    private IEnumerator ToastFadeRoutine()
    {
        toastCanvasGroup.blocksRaycasts = false;
        toastCanvasGroup.interactable = false;

        float fadeIn = 0.28f;
        float hold = 2.6f;
        float fadeOut = 0.55f;

        float t = 0f;
        while (t < fadeIn)
        {
            t += Time.deltaTime;
            toastCanvasGroup.alpha = Mathf.Clamp01(t / fadeIn);
            yield return null;
        }
        toastCanvasGroup.alpha = 1f;

        yield return new WaitForSeconds(hold);

        t = 0f;
        while (t < fadeOut)
        {
            t += Time.deltaTime;
            toastCanvasGroup.alpha = 1f - Mathf.Clamp01(t / fadeOut);
            yield return null;
        }
        toastCanvasGroup.alpha = 0f;
        toastRoot.SetActive(false);
        toastRoutine = null;
    }

    private void EvaluateStageInput(string activeId)
    {
        if (playerTransform == null) return;

        Vector3 flatDelta = playerTransform.position - lastPlayerPos;
        flatDelta.y = 0f;
        float movedDist = flatDelta.magnitude;
        lastPlayerPos = playerTransform.position;

        bool hasMoveInput = playerInputs != null
            ? playerInputs.move.sqrMagnitude > 0.04f
            : (Mathf.Abs(Input.GetAxisRaw("Horizontal")) > 0.05f || Mathf.Abs(Input.GetAxisRaw("Vertical")) > 0.05f);

        if (activeId == wasdObjectiveId)
        {
            if (hasMoveInput) wasdDistanceAccum += movedDist;
            if (wasdDistanceAccum >= 3.0f)
            {
                QuestManager.Instance.AddProgress(wasdObjectiveId, 1);
            }
        }
        else if (activeId == sprintObjectiveId)
        {
            bool isSprinting = (playerInputs != null && playerInputs.sprint) || Input.GetKey(KeyCode.LeftShift);
            if (isSprinting && hasMoveInput && movedDist > 0.005f)
            {
                sprintTimeAccum += Time.deltaTime;
                if (sprintTimeAccum >= 1.0f)
                {
                    QuestManager.Instance.AddProgress(sprintObjectiveId, 1);
                }
            }
        }
        else if (activeId == jumpObjectiveId)
        {
            bool jumpNow = (playerInputs != null && playerInputs.jump) || Input.GetKeyDown(KeyCode.Space);
            if (jumpNow && !wasJumpPressed)
            {
                QuestManager.Instance.AddProgress(jumpObjectiveId, 1);
            }
            wasJumpPressed = jumpNow;
        }
    }

    private void RefreshHintDisplay()
    {
        if (hintTitleText == null || hintBodyText == null) return;

        string id = lastActiveObjectiveId;
        if (id == bicara1Id)
            SetHintVisible(false);
        else if (id == wasdObjectiveId)
            SetHintText("FITUR 1: GERAK DASAR", "Gunakan tombol [W] [A] [S] [D] untuk berjalan & gerakkan mouse memutar kamera.");
        else if (id == sprintObjectiveId)
            SetHintText("FITUR 2: BERLARI (SPRINT)", "Tahan [Left Shift] sambil tekan [W A S D] selama beberapa langkah untuk berlari cepat!");
        else if (id == jumpObjectiveId)
            SetHintText("FITUR 3: LOMPAT", "Tekan [Space] untuk melompat!");
        else if (id == parkourObjectiveId)
            SetHintText("FITUR 4: PARKOUR (5 RINTANGAN)", "Dekati balok rintangan 1 sampai 5 sambil berlari, tekan [Space] untuk memanjat/Vault!");
        else if (id == collectWoodObjectiveId)
            SetHintText("FITUR 5: NYUSUN & PENGGANGGU", "Ambil kayu [F] di sekitar tungku (lepas item [Q]). Waspada Guard pengganggu!");
        else if (id == buildWoodObjectiveId)
            SetHintText("FITUR 5: SUSUN API UNGGUN", "Dekati lingkaran api unggun & tekan [F] untuk memasang kayu sambil hindari/tangkis Guard!");
        else if (id == bicara2Id)
            SetHintText("TEMUI SENSEI", "Api unggun menyala & Guard mundur! Temui Sensei di dekat api unggun [F] untuk latihan menangkis (Parry).");
        else if (id == parryObjectiveId)
            SetHintText("FITUR 6: SENJATA & PARRY", "Tekan [R] tarik pedang! Tunggu indikator Parry di atas kepala lalu tekan [Klik Kanan] tepat waktu!");
        else if (id == bicara3Id)
            SetHintText("TEMUI SENSEI", "Tangkisan tepat! Temui Sensei [F] untuk uji kesenyapan (Stealth Takedown).");
        else if (id == stealthObjectiveId)
            SetHintText("FITUR 7: STEALTH TAKEDOWN", "Hindari area pandang merah Guard, dekati dari belakang lalu tekan [E] saat ikon Takedown muncul!");
        else if (id == bicara4Id)
            SetHintText("TEMUI SENSEI", "Penyergapan rapi! Temui Sensei [F] untuk ujian tempur melawan 3 Guard!");
        else if (id == battleObjectiveId)
            SetHintText("FITUR 8: COMBAT & SKILL (3 GUARD)", "[Klik Kiri] Serang Cepat  |  [Tahan Klik Kiri] Heavy  |  [Klik Kanan] Parry  |  [Tab] Lock Target  |  [C] Charge Mana  |  [B] Skill Buaya  |  [V] Awakening");
        else if (id == bicara5Id)
            SetHintText("UJIAN SELESAI", "Semua 3 Guard tumbang! Temui Sensei di depan Candi Bentar [F] menuju Chapter 1.");
        else
            SetHintVisible(false);
    }

    private void SetHintText(string title, string body)
    {
        hintTitleText.text = title;
        hintBodyText.text = body;
    }

    private void SetHintVisible(bool visible)
    {
        if (hintCardRoot != null && hintCardRoot.activeSelf != visible)
        {
            hintCardRoot.SetActive(visible);
        }
    }

    private ObjectiveProgress GetCurrentActiveObjective()
    {
        if (QuestManager.Instance == null || QuestManager.Instance.currentQuest == null) return null;
        foreach (var o in QuestManager.Instance.currentQuest.objectives)
        {
            if (o != null && !o.isCompleted) return o;
        }
        return null;
    }

    private Canvas FindGameplayCanvas()
    {
        if (DialogueManager.Instance != null && DialogueManager.Instance.subtitlePanel != null)
        {
            var dlgCanvas = DialogueManager.Instance.subtitlePanel.GetComponentInParent<Canvas>(true);
            if (dlgCanvas != null) return dlgCanvas;
        }
        var pm = GameObject.Find("PlayerManager");
        if (pm != null)
        {
            Transform cTr = pm.transform.Find("Canvas");
            if (cTr != null)
            {
                var c = cTr.GetComponent<Canvas>();
                if (c != null) return c;
            }
        }
        var qui = GetComponent<QuestUI>();
        if (qui != null && qui.titleText != null && qui.titleText.canvas != null)
            return qui.titleText.canvas;
        return FindFirstObjectByType<Canvas>(FindObjectsInactive.Include);
    }

    private void EnsureGameplayCanvasActive()
    {
        Canvas cv = FindGameplayCanvas();
        if (cv != null)
        {
            if (!cv.gameObject.activeSelf) cv.gameObject.SetActive(true);
            if (!cv.enabled) cv.enabled = true;
            if (cv.transform.localScale.sqrMagnitude < 0.001f)
                cv.transform.localScale = Vector3.one;
        }
    }

    private void EnsureHintCard()
    {
        if (hintCardRoot != null) return;
        Canvas cv = FindGameplayCanvas();
        if (cv == null) return;

        var root = new GameObject("TutorialHintCard", typeof(RectTransform), typeof(Image));
        root.transform.SetParent(cv.transform, false);
        var rt = root.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0f);
        rt.anchorMax = new Vector2(0.5f, 0f);
        rt.pivot = new Vector2(0.5f, 0f);
        rt.anchoredPosition = new Vector2(0f, 140f);
        rt.sizeDelta = new Vector2(780f, 78f);

        var bg = root.GetComponent<Image>();
        bg.color = new Color(0.05f, 0.06f, 0.09f, 0.84f);
        bg.raycastTarget = false;

        var topLine = new GameObject("GoldDivider", typeof(RectTransform), typeof(Image));
        topLine.transform.SetParent(root.transform, false);
        var lrt = topLine.GetComponent<RectTransform>();
        lrt.anchorMin = new Vector2(0.5f, 1f);
        lrt.anchorMax = new Vector2(0.5f, 1f);
        lrt.pivot = new Vector2(0.5f, 1f);
        lrt.anchoredPosition = Vector2.zero;
        lrt.sizeDelta = new Vector2(620f, 2f);
        var lImg = topLine.GetComponent<Image>();
        lImg.color = new Color(0.88f, 0.70f, 0.35f, 0.90f);
        lImg.raycastTarget = false;

        var titleGo = new GameObject("Title", typeof(RectTransform), typeof(TextMeshProUGUI));
        titleGo.transform.SetParent(root.transform, false);
        var trt = titleGo.GetComponent<RectTransform>();
        trt.anchorMin = new Vector2(0f, 0.52f);
        trt.anchorMax = new Vector2(1f, 0.96f);
        trt.offsetMin = new Vector2(16f, 0f);
        trt.offsetMax = new Vector2(-16f, -3f);
        var tTmp = titleGo.GetComponent<TextMeshProUGUI>();
        tTmp.fontSize = 17f;
        tTmp.alignment = TextAlignmentOptions.Center;
        tTmp.color = new Color(0.95f, 0.80f, 0.38f, 1f);
        tTmp.fontStyle = FontStyles.Bold;
        tTmp.raycastTarget = false;

        var bodyGo = new GameObject("Body", typeof(RectTransform), typeof(TextMeshProUGUI));
        bodyGo.transform.SetParent(root.transform, false);
        var brt = bodyGo.GetComponent<RectTransform>();
        brt.anchorMin = new Vector2(0f, 0.04f);
        brt.anchorMax = new Vector2(1f, 0.54f);
        brt.offsetMin = new Vector2(16f, 4f);
        brt.offsetMax = new Vector2(-16f, 0f);
        var bTmp = bodyGo.GetComponent<TextMeshProUGUI>();
        bTmp.fontSize = 14.5f;
        bTmp.alignment = TextAlignmentOptions.Center;
        bTmp.color = new Color(0.95f, 0.95f, 0.95f, 1f);
        bTmp.textWrappingMode = TextWrappingModes.Normal;
        bTmp.raycastTarget = false;

        hintCardRoot = root;
        hintTitleText = tTmp;
        hintBodyText = bTmp;
        root.SetActive(false);
    }

    private void EnsureToastUi()
    {
        if (toastRoot != null && toastCanvasGroup != null) return;
        Canvas cv = FindGameplayCanvas();
        if (cv == null) return;

        Transform existing = cv.transform.Find("TutorialToastBanner");
        if (existing != null)
        {
            toastRoot = existing.gameObject;
            toastCanvasGroup = toastRoot.GetComponent<CanvasGroup>();
            toastBadgeText = existing.Find("Badge")?.GetComponent<TMP_Text>();
            toastTitleText = existing.Find("Title")?.GetComponent<TMP_Text>();
            toastSubtitleText = existing.Find("Subtitle")?.GetComponent<TMP_Text>();
            if (sfxSource == null) sfxSource = toastRoot.GetComponent<AudioSource>();
            return;
        }

        var root = new GameObject("TutorialToastBanner", typeof(RectTransform), typeof(CanvasGroup));
        root.transform.SetParent(cv.transform, false);
        var rt = root.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 1f);
        rt.anchorMax = new Vector2(0.5f, 1f);
        rt.pivot = new Vector2(0.5f, 1f);
        rt.anchoredPosition = new Vector2(0f, -38f);
        rt.sizeDelta = new Vector2(620f, 104f);

        var cg = root.GetComponent<CanvasGroup>();
        cg.alpha = 0f;
        cg.blocksRaycasts = false;
        cg.interactable = false;

        var bgGo = new GameObject("Background", typeof(RectTransform), typeof(Image));
        bgGo.transform.SetParent(root.transform, false);
        var bgrt = bgGo.GetComponent<RectTransform>();
        bgrt.anchorMin = Vector2.zero;
        bgrt.anchorMax = Vector2.one;
        bgrt.offsetMin = Vector2.zero;
        bgrt.offsetMax = Vector2.zero;
        var bgImg = bgGo.GetComponent<Image>();
        bgImg.color = new Color(0.05f, 0.06f, 0.08f, 0.78f);
        bgImg.raycastTarget = false;

        var divGo = new GameObject("GoldDivider", typeof(RectTransform), typeof(Image));
        divGo.transform.SetParent(root.transform, false);
        var drt = divGo.GetComponent<RectTransform>();
        drt.anchorMin = new Vector2(0.5f, 1f);
        drt.anchorMax = new Vector2(0.5f, 1f);
        drt.pivot = new Vector2(0.5f, 0.5f);
        drt.anchoredPosition = new Vector2(0f, -33f);
        drt.sizeDelta = new Vector2(390f, 2f);
        var dImg = divGo.GetComponent<Image>();
        dImg.color = new Color(0.88f, 0.70f, 0.35f, 0.92f);
        dImg.raycastTarget = false;

        TMP_FontAsset badgeFont = hintTitleText != null ? hintTitleText.font : null;
        TMP_FontAsset bodyFont = hintBodyText != null ? hintBodyText.font : null;

        toastBadgeText = CreateToastText(root.transform, "Badge", new Vector2(0f, -8f), new Vector2(580f, 22f), 13.5f, new Color(0.92f, 0.76f, 0.42f, 1f), FontStyles.Bold, badgeFont);
        toastTitleText = CreateToastText(root.transform, "Title", new Vector2(0f, -38f), new Vector2(580f, 34f), 22f, Color.white, FontStyles.Bold, badgeFont);
        toastSubtitleText = CreateToastText(root.transform, "Subtitle", new Vector2(0f, -74f), new Vector2(580f, 22f), 14f, new Color(0.86f, 0.86f, 0.86f, 0.94f), FontStyles.Normal, bodyFont);

        var aud = root.GetComponent<AudioSource>();
        if (aud == null) aud = root.AddComponent<AudioSource>();
        aud.playOnAwake = false;
        aud.spatialBlend = 0f;

        sfxSource = aud;
        toastRoot = root;
        toastCanvasGroup = cg;
        root.SetActive(false);
    }

    private static TMP_Text CreateToastText(Transform parent, string name, Vector2 pos, Vector2 size, float fontSize, Color col, FontStyles style, TMP_FontAsset font)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
        go.transform.SetParent(parent, false);
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 1f);
        rt.anchorMax = new Vector2(0.5f, 1f);
        rt.pivot = new Vector2(0.5f, 1f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
        var tmp = go.GetComponent<TextMeshProUGUI>();
        if (font != null) tmp.font = font;
        tmp.fontSize = fontSize;
        tmp.color = col;
        tmp.fontStyle = style;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.raycastTarget = false;
        return tmp;
    }
}
