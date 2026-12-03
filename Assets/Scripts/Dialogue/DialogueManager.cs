using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using Cinemachine;
using StarterAssets;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance;

    [Header("UI Subtitle")]
    public GameObject subtitlePanel;
    public TextMeshProUGUI speakerNameText;
    public TextMeshProUGUI dialogueText;
    public float typeSpeed = 0.03f;

    [Header("UI Choices")]
    [Tooltip("Masukkan semua Panel Canvas Pilihan (misal: MainChoiceCanvas dan FrontChoiceCanvas)")]
    public GameObject[] choicePanels;
    [Tooltip("Masukkan tempat tombol dimunculkan untuk masing-masing Canvas")]
    public Transform[] choiceContainers;
    [Tooltip("Masukkan Prefab Tombol untuk masing-masing Canvas secara berurutan")]
    public GameObject[] choiceButtonPrefabs;

    [Header("Other UI")]
    [Tooltip("Masukkan GameObjects (misal: Canvas utama, Health Bar, Minimap, dll) yang ingin disembunyikan saat dialog berlangsung.")]
    public GameObject[] uiElementsToHide;

    private DialogueData currentDialogue;
    private int currentNodeIndex;
    private bool isTyping;
    private bool isShowingChoices;
    private Coroutine typingCoroutine;
    
    // Callbacks
    private Action onDialogueComplete;

    // Cameras
    private CinemachineVirtualCameraBase currentNPCCam;
    private CinemachineVirtualCameraBase currentPlayerCam;
    private CinemachineVirtualCameraBase currentChoiceCam;
    private CinemachineVirtualCameraBase playerFollowCam;
    private int savedPlayerFollowPriority = 10;
    private CinemachineVirtualCameraBase activeCam;

    private StarterAssetsInputs playerInputs;
    private ThirdPersonController playerController;
    private Animator playerAnimator;
    private Animator currentNPCAnim;

    private List<DialogueNode> currentBranch;
    private List<int> currentPath = new List<int>();
    private Action<List<int>> onDialogueStateChanged;

    private Material alwaysOnTopMat;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        // Buat material khusus agar UI tidak tembus/tenggelam ke dalam tembok
        alwaysOnTopMat = new Material(Shader.Find("UI/Default"));
        alwaysOnTopMat.SetInt("unity_GUIZTestMode", (int)UnityEngine.Rendering.CompareFunction.Always);

        if (subtitlePanel) subtitlePanel.SetActive(false);
        if (choicePanels != null)
        {
            foreach (var panel in choicePanels)
            {
                if (panel)
                {
                    panel.SetActive(false);
                    // Terapkan material anti-tembok ke semua UI dasar di dalam panel pilihan
                    ApplyAlwaysOnTopMaterial(panel);
                }
            }
        }
    }

    private void ApplyAlwaysOnTopMaterial(GameObject targetObj)
    {
        Graphic[] graphics = targetObj.GetComponentsInChildren<Graphic>(true);
        foreach (var g in graphics)
        {
            TextMeshProUGUI tmp = g as TextMeshProUGUI;
            if (tmp != null)
            {
                // TMP menggunakan material khusus, jadi buat duplikat dari material fontnya
                if (tmp.fontSharedMaterial != null)
                {
                    Material fontMat = new Material(tmp.fontSharedMaterial);
                    fontMat.SetInt("unity_GUIZTestMode", (int)UnityEngine.Rendering.CompareFunction.Always);
                    // Beberapa shader TMP menggunakan _ZTestMode
                    if (fontMat.HasProperty("_ZTestMode"))
                    {
                        fontMat.SetInt("_ZTestMode", (int)UnityEngine.Rendering.CompareFunction.Always);
                    }
                    tmp.fontSharedMaterial = fontMat;
                }
            }
            else
            {
                // Untuk background/image biasa, gunakan material UI anti-tembok
                g.material = alwaysOnTopMat;
            }
        }
    }

    public void StartDialogue(DialogueData data, Action onComplete, CinemachineVirtualCameraBase npcCam, CinemachineVirtualCameraBase playerCam, CinemachineVirtualCameraBase choiceCam, Animator npcAnim, Transform npcTransform = null, List<int> savedPath = null, Action<List<int>> onStateChanged = null, bool rotateNPC = true)
    {
        if (ChapterBannerUI.Instance != null) ChapterBannerUI.Instance.HideImmediate();
        currentDialogue = data;
        onDialogueComplete = onComplete;
        currentNPCCam = npcCam;
        currentPlayerCam = playerCam;
        currentChoiceCam = choiceCam;
        currentNPCAnim = npcAnim;
        onDialogueStateChanged = onStateChanged;

        // Sembunyikan UI lain (Health Bar, dll)
        if (uiElementsToHide != null)
        {
            foreach (var uiObj in uiElementsToHide)
            {
                if (uiObj != null) uiObj.SetActive(false);
            }
        }

        currentNodeIndex = 0;
        subtitlePanel.SetActive(true);
        isShowingChoices = false;
        
        if (choicePanels != null)
        {
            foreach (var panel in choicePanels) if (panel) panel.SetActive(false);
        }

        // Cari PlayerFollowCamera dan matikan prioritasnya selama dialog agar tidak ikut campur
        if (playerFollowCam == null)
        {
            var allVcams = FindObjectsByType<CinemachineVirtualCameraBase>(FindObjectsSortMode.None);
            foreach (var v in allVcams)
            {
                if (v.gameObject.name == "PlayerFollowCamera" || v.CompareTag("PlayerCamera"))
                {
                    playerFollowCam = v;
                    break;
                }
            }
        }

        if (playerFollowCam != null)
        {
            savedPlayerFollowPriority = playerFollowCam.Priority > 0 ? playerFollowCam.Priority : 10;
            playerFollowCam.Priority = 0; // Kunci ke 0 agar dialog camera 100% murni memegang kontrol!
        }

        // Cari player inputs & controller jika belum ada
        if (playerInputs == null)
        {
            playerInputs = FindFirstObjectByType<StarterAssetsInputs>();
            playerController = FindFirstObjectByType<ThirdPersonController>();
            if (playerController != null)
            {
                playerAnimator = playerController.GetComponent<Animator>();
            }
        }

        // AUTO-FIX: Hapus dummy CinemachineVirtualCamera di PlayerArmature jika ada!
        // Jika PlayerArmature punya VCam, Cinemachine menganggap DialogueCam & ChoiceCam sebagai SLAVE dan mengabaikannya.
        if (playerController != null)
        {
            var dummyVcam = playerController.GetComponent<CinemachineVirtualCameraBase>();
            if (dummyVcam != null)
            {
                Debug.LogWarning($"[DialogueManager] Menghapus dummy VCam di {playerController.gameObject.name} agar DialogueCam & ChoiceCam terdaftar di Cinemachine!");
                DestroyImmediate(dummyVcam);

                // Beritahu semua kamera anak bahwa parent sudah bersih sehingga langsung terdaftar di CinemachineCore
                var childVcams = playerController.GetComponentsInChildren<CinemachineVirtualCameraBase>(true);
                foreach (var cv in childVcams)
                {
                    cv.SendMessage("OnTransformParentChanged", SendMessageOptions.DontRequireReceiver);
                }
            }
        }

        // Cek dan masukkan pedang jika sedang dipegang
        if (playerController != null)
        {
            PlayerControl pc = playerController.GetComponent<PlayerControl>();
            if (pc != null && pc.hasSwordEquipped && !pc.isSwordSheathed)
            {
                pc.ToggleSwordSheath();
            }
        }

        // Matikan gerakan, tapi SEMBUNYIKAN kursor (akan muncul saat ada pilihan)
        if (playerInputs != null)
        {
            playerInputs.cursorLocked = true;
            playerInputs.cursorInputForLook = false;
            playerInputs.move = Vector2.zero;
            playerInputs.look = Vector2.zero;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        if (playerController != null)
        {
            playerController.enabled = false;
        }

        // Paksa animasi kembali ke Idle agar tidak nyangkut di animasi jalan/lari
        if (playerAnimator != null)
        {
            playerAnimator.SetFloat("Speed", 0f);
            playerAnimator.SetFloat("MotionSpeed", 1f); // SET KE 1 AGAR IDLE TIDAK KE-PAUSE
        }

        // Bikin Saling Hadap
        if (npcTransform != null && playerController != null)
        {
            if (rotateNPC)
            {
                Vector3 directionToPlayer = (playerController.transform.position - npcTransform.position).normalized;
                directionToPlayer.y = 0;
                if (directionToPlayer != Vector3.zero)
                    npcTransform.rotation = Quaternion.LookRotation(directionToPlayer);
            }

            Vector3 directionToNPC = (npcTransform.position - playerController.transform.position).normalized;
            directionToNPC.y = 0;
            if (directionToNPC != Vector3.zero)
                playerController.transform.rotation = Quaternion.LookRotation(directionToNPC);
        }

        currentBranch = currentDialogue.nodes;
        currentPath = new List<int>();

        if (savedPath != null && savedPath.Count > 0)
        {
            currentPath.AddRange(savedPath);
            // Melacak ulang cabang terakhir dari memori (Path: [NodeIndex, ChoiceIndex, NodeIndex, ChoiceIndex, ...])
            for (int i = 0; i < currentPath.Count; i += 2)
            {
                int nIdx = currentPath[i];
                int cIdx = currentPath[i + 1];
                currentBranch = currentBranch[nIdx].choices[cIdx].branchNodes;
            }
        }

        currentNodeIndex = 0;
        PlayNode(currentNodeIndex);
    }

    private void PlayNode(int index)
    {
        if (currentBranch == null || index < 0 || index >= currentBranch.Count)
        {
            EndDialogue();
            return;
        }

        // BUG FIX: Update index saat ini!
        currentNodeIndex = index;

        DialogueNode node = currentBranch[index];
        if (node == null)
        {
            Debug.LogError($"[DialogueManager] DialogueNode at index {index} is NULL! Pastikan tidak ada elemen kosong di Inspector DialogueData.");
            EndDialogue();
            return;
        }

        speakerNameText.text = node.speakerName;
        
        // Handle Camera & Animasi
        SwitchCamera(node.cameraType.ToString());
        SetTalkingAnimation(node.cameraType.ToString());

        // Clear choices
        isShowingChoices = false;

        // Sembunyikan kursor kembali (kursor hanya muncul saat ada pilihan)
        if (playerInputs != null)
        {
            playerInputs.cursorLocked = true;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
        if (choiceContainers != null)
        {
            foreach (var container in choiceContainers)
            {
                if (container)
                {
                    foreach (Transform child in container) Destroy(child.gameObject);
                }
            }
        }
        
        if (choicePanels != null)
        {
            foreach (var panel in choicePanels) if (panel) panel.SetActive(false);
        }

        if (typingCoroutine != null) StopCoroutine(typingCoroutine);
        typingCoroutine = StartCoroutine(TypeSentence(node));
    }

    private IEnumerator TypeSentence(DialogueNode node)
    {
        isTyping = true;
        dialogueText.text = "";
        foreach (char letter in node.dialogueText.ToCharArray())
        {
            dialogueText.text += letter;
            yield return new WaitForSeconds(typeSpeed);
        }
        isTyping = false;
        
        // Berhenti bicara saat teks selesai, kecuali jika ada pilihan (agar animasi tidak berhenti)
        if (!node.hasChoices)
        {
            SetTalkingAnimation("None");
        }
        else
        {
            ShowChoices(node);
        }
    }

    public bool IsDialogueActive => subtitlePanel != null && subtitlePanel.activeSelf;
    public bool IsShowingChoices => isShowingChoices;

    private void Update()
    {
        if (!IsDialogueActive) return;

        if (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
        {
            AdvanceOrSkipDialogue();
        }
    }

    public void AdvanceOrSkipDialogue()
    {
        if (!IsDialogueActive || currentBranch == null || currentNodeIndex < 0 || currentNodeIndex >= currentBranch.Count) return;

        DialogueNode node = currentBranch[currentNodeIndex];
        if (node == null) return;

        if (isTyping)
        {
            if (typingCoroutine != null) StopCoroutine(typingCoroutine);
            dialogueText.text = node.dialogueText;
            isTyping = false;

            if (!node.hasChoices)
            {
                SetTalkingAnimation("None");
            }
            else
            {
                ShowChoices(node);
            }
        }
        else if (!node.hasChoices)
        {
            if (node.endDialogueAfterThis)
            {
                EndDialogue();
            }
            else if (node.jumpToNode)
            {
                PlayNode(node.nextNodeId);
            }
            else
            {
                currentNodeIndex++;
                PlayNode(currentNodeIndex);
            }
        }
    }

    private void ShowChoices(DialogueNode node)
    {
        if (isShowingChoices) return; // Prevent spawning twice
        isShowingChoices = true;

        // Otomatis pindah ke kamera khusus pilihan saat UI pilihan muncul
        SwitchCamera("Choice");

        // Munculkan kursor agar player bisa memilih
        if (playerInputs != null)
        {
            playerInputs.cursorLocked = false;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        // Panel akan diaktifkan secara dinamis oleh ChoiceWallDetector, 
        // tapi kita spawn tombolnya di SEMUA container yang terdaftar.
        
        for (int i = 0; i < node.choices.Length; i++)
        {
            var choice = node.choices[i];
            int cIndex = i; // lambda capture
            int nIndex = currentNodeIndex; // lambda capture

            if (choiceContainers != null)
            {
                for (int c = 0; c < choiceContainers.Length; c++)
                {
                    Transform container = choiceContainers[c];
                    if (container == null) continue;

                    // Ambil prefab yang sesuai dengan index container (fallback ke index terakhir jika kurang)
                    GameObject prefabToUse = null;
                    if (choiceButtonPrefabs != null && choiceButtonPrefabs.Length > 0)
                    {
                        prefabToUse = choiceButtonPrefabs[Mathf.Min(c, choiceButtonPrefabs.Length - 1)];
                    }
                    
                    if (prefabToUse == null) continue;

                    GameObject btnObj = Instantiate(prefabToUse, container);
                    
                    // Reset rotasi dan posisi agar tidak membelakangi atau terbang kemana-mana
                    btnObj.transform.localPosition = Vector3.zero;
                    btnObj.transform.localRotation = Quaternion.identity;
                    btnObj.transform.localScale = Vector3.one;
                    
                    // Terapkan material anti-tembok ke tombol yang baru dispawn
                    ApplyAlwaysOnTopMaterial(btnObj);

                    TextMeshProUGUI textComp = btnObj.GetComponentInChildren<TextMeshProUGUI>();
                    if (textComp != null)
                    {
                        textComp.textWrappingMode = TextWrappingModes.Normal;
                        textComp.text = choice.choiceText;

                        Vector2 pref = textComp.GetPreferredValues(choice.choiceText);
                        if (pref.x > 250f)
                        {
                            var le = btnObj.GetComponent<UnityEngine.UI.LayoutElement>();
                            if (le == null) le = btnObj.AddComponent<UnityEngine.UI.LayoutElement>();
                            le.preferredWidth = 275f;
                            var csf = btnObj.GetComponent<UnityEngine.UI.ContentSizeFitter>();
                            if (csf != null)
                            {
                                csf.horizontalFit = UnityEngine.UI.ContentSizeFitter.FitMode.PreferredSize;
                                csf.verticalFit = UnityEngine.UI.ContentSizeFitter.FitMode.PreferredSize;
                            }
                        }
                    }
                    
                    Button btn = btnObj.GetComponent<Button>();
                    if (btn != null)
                    {
                        btn.onClick.AddListener(() => OnChoiceSelected(nIndex, cIndex, choice));
                    }

                    // --- Tambahan Efek Hover Smooth Munculkan Background ---
                    Image bgImage = btnObj.GetComponent<Image>();
                    if (bgImage != null)
                    {
                        ButtonHoverFade fader = btnObj.GetComponent<ButtonHoverFade>();
                        if (fader == null) fader = btnObj.AddComponent<ButtonHoverFade>();
                        fader.bgImage = bgImage;
                    }
                    // ------------------------------------------------
                }
            }
        }

        if (choiceContainers != null)
        {
            Canvas.ForceUpdateCanvases();
            foreach (var container in choiceContainers)
            {
                if (container is RectTransform crt)
                {
                    LayoutRebuilder.ForceRebuildLayoutImmediate(crt);
                }
            }
        }
    }

    private void OnChoiceSelected(int nodeIndex, int choiceIndex, DialogueChoice choice)
    {
        // Beritahu NPC bahwa pemain telah membuat pilihan bersarang
        currentPath.Add(nodeIndex);
        currentPath.Add(choiceIndex);
        onDialogueStateChanged?.Invoke(currentPath);
        
        // Pindah cabang atau gunakan logika lawas
        if (choice.branchNodes != null && choice.branchNodes.Count > 0)
        {
            currentBranch = choice.branchNodes;
            currentNodeIndex = 0;
            PlayNode(0);
        }
        else
        {
            if (choice.nextNodeId >= 0) PlayNode(choice.nextNodeId);
            else EndDialogue();
        }
    }

    private void SwitchCamera(string camID)
    {
        if (currentNPCCam) currentNPCCam.Priority = 0;
        if (currentPlayerCam) currentPlayerCam.Priority = 0;
        if (currentChoiceCam) currentChoiceCam.Priority = 0;
        if (playerFollowCam) playerFollowCam.Priority = 0; // Pastikan PlayerFollowCamera selalu 0 selama dialog
        
        // Priority 20 to override the Player's camera
        if (camID == "NPC" && currentNPCCam != null)
        {
            activeCam = currentNPCCam;
            activeCam.Priority = 20;
        }
        else if (camID == "Player" && currentPlayerCam != null)
        {
            activeCam = currentPlayerCam;
            activeCam.Priority = 20;
        }
        else if (camID == "Choice" && currentChoiceCam != null)
        {
            activeCam = currentChoiceCam;
            activeCam.Priority = 20;
        }
        else
        {
            activeCam = null;
        }

        // === DEBUG: Lacak SEMUA kamera via CinemachineCore ===
        Debug.Log($"[SwitchCamera] camID={camID} | activeCam={(activeCam != null ? activeCam.name : "NULL")} | priority={(activeCam != null ? activeCam.Priority : -1)}");
        
        if (activeCam != null)
        {
            Transform p = activeCam.transform.parent;
            bool hasParentVcam = p != null && p.GetComponent<CinemachineVirtualCameraBase>() != null;
            Debug.Log($"[SwitchCamera] activeCam '{activeCam.name}': Parent='{(p != null ? p.name : "ROOT")}', ParentHasVCam={hasParentVcam}, isActiveAndEnabled={activeCam.isActiveAndEnabled}");
        }
        
        // Pakai CinemachineCore untuk list semua kamera (satu per baris agar tidak terpotong)
        int vcamCount = CinemachineCore.Instance.VirtualCameraCount;
        Debug.Log($"[SwitchCamera] === CINEMACHINE REGISTRY === Total={vcamCount}");
        for (int dbgI = 0; dbgI < vcamCount; dbgI++)
        {
            var vc = CinemachineCore.Instance.GetVirtualCamera(dbgI);
            Debug.Log($"[VCAM {dbgI}] {vc.gameObject.name} → Priority={vc.Priority} | Active={vc.isActiveAndEnabled} | Type={vc.GetType().Name}");
        }
        
        var brain = CinemachineCore.Instance.BrainCount > 0 ? CinemachineCore.Instance.GetActiveBrain(0) : null;
        if (brain != null)
        {
            var liveCam = brain.ActiveVirtualCamera as CinemachineVirtualCameraBase;
            Debug.Log($"[SwitchCamera] Brain.LiveCamera={brain.ActiveVirtualCamera?.Name ?? "NULL"} | LivePriority={(liveCam != null ? liveCam.Priority : -1)}");
        }
    }

    private void SetTalkingAnimation(string camID)
    {
        if (currentNPCAnim != null)
        {
            currentNPCAnim.SetBool("IsTalking", camID == "NPC");
        }
        if (playerAnimator != null)
        {
            playerAnimator.SetBool("IsTalking", camID == "Player");
        }
    }

    private void EndDialogue()
    {
        SetTalkingAnimation("None");
        subtitlePanel.SetActive(false);
        isShowingChoices = false;
        
        if (choicePanels != null)
        {
            foreach (var panel in choicePanels) if (panel) panel.SetActive(false);
        }
        
        // Kembalikan UI lain
        if (uiElementsToHide != null)
        {
            foreach (var uiObj in uiElementsToHide)
            {
                if (uiObj != null) uiObj.SetActive(true);
            }
        }

        if (activeCam != null)
        {
            activeCam.Priority = 0;
            activeCam = null;
        }

        // Kembalikan gerakan dan sembunyikan kursor
        if (playerInputs != null)
        {
            playerInputs.cursorLocked = true;
            playerInputs.cursorInputForLook = true;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        if (playerController != null)
        {
            playerController.enabled = true;
            // Selaraskan sudut PlayerFollowCamera menghadap ke depan player agar kamera tidak miring/aneh saat selesai dialog
            playerController.SetCameraTargetAngles(playerController.transform.eulerAngles.y, 0f);
        }

        // Kembalikan prioritas PlayerFollowCamera setelah dialog selesai
        if (playerFollowCam != null)
        {
            playerFollowCam.Priority = savedPlayerFollowPriority > 0 ? savedPlayerFollowPriority : 10;
        }

        onDialogueComplete?.Invoke();
    }

public class ButtonHoverFade : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public Image bgImage;
    public float fadeSpeed = 10f; // Kecepatan transisi fade
    public float restingAlpha = 0.65f;
    public float hoverAlpha = 0.96f;

    private Coroutine fadeCoroutine;

    private void Awake()
    {
        if (bgImage == null) bgImage = GetComponent<Image>();
        
        // Mulai dengan latar gelap semi-transparan agar pilihan terbaca jelas sebelum di-hover
        if (bgImage != null)
        {
            Color c = bgImage.color;
            c.a = restingAlpha;
            bgImage.color = c;
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (fadeCoroutine != null) StopCoroutine(fadeCoroutine);
        fadeCoroutine = StartCoroutine(FadeTo(hoverAlpha));
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (fadeCoroutine != null) StopCoroutine(fadeCoroutine);
        fadeCoroutine = StartCoroutine(FadeTo(restingAlpha));
    }

    private IEnumerator FadeTo(float targetAlpha)
    {
        if (bgImage == null) yield break;

        Color c = bgImage.color;
        
        // Lakukan interpolasi agar nilainya smooth berubah perlahan
        while (Mathf.Abs(c.a - targetAlpha) > 0.01f)
        {
            c.a = Mathf.Lerp(c.a, targetAlpha, Time.deltaTime * fadeSpeed);
            bgImage.color = c;
            yield return null;
        }

        // Setel nilai pastinya di akhir agar tidak tanggung
        c.a = targetAlpha;
        bgImage.color = c;
    }
}

}
