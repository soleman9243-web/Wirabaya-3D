using TMPro;
using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    public Camera playerCamera;
    public float interactionDistance = 3f;
    public GameObject interactionText;

    public KeyCode interactKey = KeyCode.F;

    private InteractObject currentInteractable;

    [SerializeField] private LayerMask interactMask;

    private InteractObject triggerInteractable;

    private ParkourController parkourController;
    private StarterAssets.ThirdPersonController thirdPersonController;

    private static PlayerInteraction activeInstance;
    private string externalPromptMessage;
    private float externalPromptTimer;

    public static void ShowExternalPrompt(string message, float duration = 0.25f)
    {
        if (activeInstance == null || string.IsNullOrEmpty(message)) return;
        activeInstance.externalPromptMessage = message;
        activeInstance.externalPromptTimer = Mathf.Max(activeInstance.externalPromptTimer, duration);
    }

    public static void ClearInteractTarget(InteractObject target)
    {
        if (activeInstance == null || target == null) return;
        if (activeInstance.triggerInteractable == target) activeInstance.triggerInteractable = null;
        if (activeInstance.currentInteractable == target) activeInstance.currentInteractable = null;
        if (activeInstance.interactionText != null && activeInstance.triggerInteractable == null && activeInstance.currentInteractable == null)
        {
            activeInstance.interactionText.SetActive(false);
        }
    }

    private void Awake()
    {
        activeInstance = this;
        if (interactionText != null)
        {
            interactionText.SetActive(false);
        }
    }

    private void Start()
    {
        if (playerCamera == null)
        {
            playerCamera = Camera.main;
        }

        parkourController = GetComponent<ParkourController>();
        thirdPersonController = GetComponent<StarterAssets.ThirdPersonController>();
        
        // 1. Sembunyikan UI saat game baru mulai
        if (interactionText != null)
        {
            interactionText.SetActive(false);
        }
    }

    private void Update()
    {
        if (CutsceneLock.IsPlaying)
        {
            currentInteractable = null;
            triggerInteractable = null;
            externalPromptMessage = null;
            externalPromptTimer = 0f;
            if (interactionText != null) interactionText.SetActive(false);
            return;
        }

        // Sembunyikan teks interaksi secara paksa jika pemain sedang sibuk (Parkour, Takedown, atau Dialog)
        bool isBusy = false;
        if (parkourController != null && parkourController.InAction) isBusy = true;
        if (thirdPersonController != null && thirdPersonController.IsInFinisher) isBusy = true;
        if (DialogueManager.Instance != null && DialogueManager.Instance.subtitlePanel != null && DialogueManager.Instance.subtitlePanel.activeSelf) isBusy = true;
        if (TreeCuttingMinigame.Instance != null && TreeCuttingMinigame.Instance.IsPlaying) isBusy = true;

        if (isBusy)
        {
            if (currentInteractable != null)
            {
                ToggleOutline(currentInteractable, false);
                currentInteractable = null;
                interactionText.SetActive(false);
            }
            return;
        }

        HandleDetection();
        HandleInput();
    }

    private void HandleDetection()
    {
        InteractObject foundInteractable = null;

        // 1. Prioritas Pertama: Raycast (Bidikan langsung untuk objek yang !useAreaTrigger atau allowBothRaycastAndTrigger)
        Ray ray = playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
        if (Physics.Raycast(ray, out RaycastHit rayHit, interactionDistance, interactMask))
        {
            InteractObject interactable = rayHit.collider.GetComponent<InteractObject>();
            if (interactable != null && (!interactable.useAreaTrigger || (interactable.allowBothRaycastAndTrigger && rayHit.distance <= 3.5f)))
            {
                foundInteractable = interactable;
            }
        }

        // 21. Jika tidak ada yang dibidik, cek apakah Player sedang berdiri di dalam Trigger fisik (OnTriggerEnter)
        if (triggerInteractable != null && !IsTriggerInteractableValid(triggerInteractable))
        {
            triggerInteractable = null;
        }
        if (foundInteractable == null && triggerInteractable != null)
        {
            foundInteractable = triggerInteractable;
        }

        // Pesan eksternal (misal tangan penuh [Q]) prioritas tampil sementara di atas prompt normal
        if (externalPromptTimer > 0f && !string.IsNullOrEmpty(externalPromptMessage))
        {
            externalPromptTimer -= Time.deltaTime;
            if (interactionText != null)
            {
                if (!interactionText.activeSelf) interactionText.SetActive(true);
                TextMeshProUGUI textComponent = interactionText.GetComponent<TextMeshProUGUI>();
                if (textComponent != null && textComponent.text != externalPromptMessage)
                {
                    textComponent.text = externalPromptMessage;
                }
            }
            return;
        }

        // Update UI
        if (foundInteractable != null)
        {
            string newText = foundInteractable.GetInteractionText(thirdPersonController);

            // Jika teks kosong (misal karena syarat quest / kapak tidak terpenuhi), sembunyikan UI!
            if (string.IsNullOrEmpty(newText))
            {
                if (currentInteractable != null)
                {
                    ToggleOutline(currentInteractable, false);
                    currentInteractable = null;
                }
                if (interactionText != null && interactionText.activeSelf)
                {
                    interactionText.SetActive(false);
                }
            }
            else
            {
                // Tampilkan jika berbeda objek ATAU butuh update teks
                TextMeshProUGUI textComponent = interactionText.GetComponent<TextMeshProUGUI>();
                bool textNeedsUpdate = textComponent != null && textComponent.text != newText;

                if (currentInteractable != foundInteractable || textNeedsUpdate)
                {
                    if (currentInteractable != null && currentInteractable != foundInteractable)
                    {
                        ToggleOutline(currentInteractable, false);
                    }

                    currentInteractable = foundInteractable;
                    ToggleOutline(currentInteractable, true);

                    interactionText.SetActive(true);

                    if (textComponent != null)
                    {
                        textComponent.text = newText;
                    }
                }
            }
        }
        else
        {
            // Jika keluar dari area semua objek
            if (currentInteractable != null)
            {
                ToggleOutline(currentInteractable, false);
                currentInteractable = null;
            }

            if (externalPromptTimer > 0f && !string.IsNullOrEmpty(externalPromptMessage))
            {
                externalPromptTimer -= Time.deltaTime;
                if (interactionText != null)
                {
                    if (!interactionText.activeSelf) interactionText.SetActive(true);
                    TextMeshProUGUI textComponent = interactionText.GetComponent<TextMeshProUGUI>();
                    if (textComponent != null && textComponent.text != externalPromptMessage)
                    {
                        textComponent.text = externalPromptMessage;
                    }
                }
            }
            else if (interactionText != null && interactionText.activeSelf)
            {
                interactionText.SetActive(false);
            }
        }
    }

    private void ToggleOutline(InteractObject interactObj, bool state)
    {
        if (interactObj != null)
        {
            // Cek apakah ada script Outline di objek interactable (atau anak-anaknya)
            Outline outline = interactObj.GetComponent<Outline>();
            if (outline == null) outline = interactObj.GetComponentInChildren<Outline>();

            if (outline != null)
            {
                outline.enabled = state;
            }
        }
    }

    private void HandleInput()
    {
        // Untuk testing di komputer menggunakan keyboard
        if (Input.GetKeyDown(interactKey))
        {
            ExecuteInteraction();
        }
    }

    // Method ini bisa dipasang di fungsi OnClick() pada UI Button di layar HP
    public void InteractViaMobileUI()
    {
        ExecuteInteraction();
    }

    private void ExecuteInteraction()
    {
        if (currentInteractable != null)
        {
            currentInteractable.Interact(thirdPersonController);
        }
    }

    private void OnDrawGizmos()
    {
        if (playerCamera == null) return;

        Gizmos.color = Color.red;
        Vector3 origin = playerCamera.transform.position;
        Vector3 direction = playerCamera.transform.forward;

        Gizmos.DrawLine(origin, origin + direction * interactionDistance);
        Gizmos.DrawSphere(origin + direction * interactionDistance, 0.05f);
    }

    // Dipanggil otomatis oleh Unity saat Player menyentuh benda ber-Trigger
    private void OnTriggerEnter(Collider other)
    {
        // Pastikan bendanya ada di layer Interact
        if (((1 << other.gameObject.layer) & interactMask) != 0)
        {
            InteractObject interactable = other.GetComponent<InteractObject>();
            if (interactable != null && interactable.useAreaTrigger)
            {
                triggerInteractable = interactable;
            }
        }
    }

    // Dipanggil saat Player keluar dari Trigger tersebut
    private bool IsTriggerInteractableValid(InteractObject io)
    {
        if (io == null || !io.enabled || !io.gameObject.activeInHierarchy) return false;
        var cols = io.GetComponents<Collider>();
        for (int i = 0; i < cols.Length; i++)
        {
            if (cols[i] != null && cols[i].enabled && cols[i].isTrigger) return true;
        }
        return false;
    }

    private void OnTriggerExit(Collider other)
    {
        if (((1 << other.gameObject.layer) & interactMask) != 0)
        {
            InteractObject interactable = other.GetComponent<InteractObject>();
            if (interactable != null && interactable == triggerInteractable)
            {
                triggerInteractable = null;
            }
        }
    }
}