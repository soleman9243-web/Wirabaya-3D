using UnityEngine;
using System.Collections;
using UnityEngine.Events;

public class InteractDoor : MonoBehaviour
{
    [Header("Door Settings")]
    public Transform doorPivot;          // Titik poros pintu
    public float openAngle = 90f;        // Sudut pintu terbuka
    public float openSpeed = 3f;         // Kecepatan buka/tutup
    public bool isOpen = false;          // Status pintu terbuka/tutup
    public bool isOneWay = false;        // Jika true, hanya bisa dibuka sekali

    [Header("Interaction Prompt & Audio (Opsional)")]
    [Tooltip("Komponen InteractObject milik pintu agar teks F otomatis berubah Buka/Tutup.")]
    public InteractObject linkedInteract;
    public string closedInteractionText = "Tekan F untuk Buka Pintu";
    public string openInteractionText = "Tekan F untuk Tutup Pintu";
    public AudioSource audioSource;
    public AudioClip openClip;
    public AudioClip closeClip;

    private Quaternion closedRotation;   // Rotasi awal pintu
    private Quaternion openRotation;     // Rotasi terbuka
    private bool isMoving = false;       // Mencegah animasi ganda
    private bool initialized = false;

    [Header("Events (Optional)")]
    public UnityEvent OnOpened;          // Bisa diisi suara / efek
    public UnityEvent OnClosed;          // Bisa diisi suara / efek

    public bool IsMoving => isMoving;

    private void Awake()
    {
        InitializeDoor();
    }

    private void Start()
    {
        InitializeDoor();
        SyncInteractPrompt();
    }

    private void InitializeDoor()
    {
        if (initialized) return;
        initialized = true;

        if (doorPivot == null)
            doorPivot = transform;
        if (linkedInteract == null)
            linkedInteract = GetComponent<InteractObject>();
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();

        // Simpan rotasi awal pintu dalam keadaan tertutup
        closedRotation = doorPivot.localRotation;
        openRotation = closedRotation * Quaternion.Euler(0f, openAngle, 0f);
    }

    public void ToggleOpenClose()
    {
        if (isMoving) return;
        if (isOneWay && isOpen) return;

        InitializeDoor();
        if (isOpen)
        {
            StartCoroutine(CloseDoor());
        }
        else
        {
            StartCoroutine(OpenDoor());
        }
    }

    /// <summary>
    /// Mengatur status pintu seketika tanpa animasi (untuk setup cutscene awal).
    /// </summary>
    public void SetOpenImmediate(bool open)
    {
        InitializeDoor();
        StopAllCoroutines();
        isMoving = false;
        isOpen = open;
        doorPivot.localRotation = open ? openRotation : closedRotation;
        SyncInteractPrompt();
    }

    /// <summary>
    /// Membuka pintu dengan animasi dari script cutscene tanpa syarat tambahan.
    /// </summary>
    public void OpenDoorProgrammatic()
    {
        InitializeDoor();
        if (isOpen) return;
        StopAllCoroutines();
        StartCoroutine(OpenDoor());
    }

    /// <summary>
    /// Menutup pintu dengan animasi dari script cutscene tanpa syarat tambahan.
    /// </summary>
    public void CloseDoorProgrammatic()
    {
        InitializeDoor();
        if (!isOpen) return;
        StopAllCoroutines();
        StartCoroutine(CloseDoor());
    }

    private void SyncInteractPrompt()
    {
        if (linkedInteract != null)
        {
            linkedInteract.interactionText = isOpen ? openInteractionText : closedInteractionText;
        }
    }

    private IEnumerator OpenDoor()
    {
        isMoving = true;
        LayeredSfxPlayer.Instance.PlayCombinedClip(openClip, "DoorOpen", doorPivot != null ? doorPivot.position : transform.position, 0.9f, 0.96f, 1.04f, 0.45f);

        float t = 0f;
        Quaternion startRot = doorPivot.localRotation;

        while (t < 1f)
        {
            t += Time.deltaTime * openSpeed;
            doorPivot.localRotation = Quaternion.Slerp(startRot, openRotation, Mathf.Clamp01(t));
            yield return null;
        }

        doorPivot.localRotation = openRotation;
        isOpen = true;
        isMoving = false;
        SyncInteractPrompt();
        OnOpened?.Invoke();

        if (isOneWay)
            this.enabled = false;
    }

    private IEnumerator CloseDoor()
    {
        isMoving = true;
        LayeredSfxPlayer.Instance.PlayCombinedClip(closeClip, "DoorClose", doorPivot != null ? doorPivot.position : transform.position, 0.9f, 0.96f, 1.04f, 0.45f);

        float t = 0f;
        Quaternion startRot = doorPivot.localRotation;

        while (t < 1f)
        {
            t += Time.deltaTime * openSpeed;
            doorPivot.localRotation = Quaternion.Slerp(startRot, closedRotation, Mathf.Clamp01(t));
            yield return null;
        }

        doorPivot.localRotation = closedRotation;
        isOpen = false;
        isMoving = false;
        SyncInteractPrompt();
        OnClosed?.Invoke();
    }
}
