using UnityEngine;
using Cinemachine;

public class ChoiceWallDetector : MonoBehaviour
{
    [Tooltip("Kamera depan yang akan menyala jika kamera ini terhalang tembok")]
    public CinemachineVirtualCameraBase frontCamera;
    
    [Tooltip("Layer tembok atau rintangan")]
    public LayerMask obstacleLayer;

    [Tooltip("Transform dari karakter Player (contoh: PlayerArmature atau Hips)")]
    public Transform playerTransform;

    [Header("UI Canvas Switching")]
    [Tooltip("Canvas pilihan yang muncul jika kamera belakang aktif (kiri)")]
    public GameObject mainCanvas;
    
    [Tooltip("Canvas pilihan yang muncul jika kamera depan aktif (kanan)")]
    public GameObject frontCanvas;

    private CinemachineVirtualCameraBase backCamera;

    void Awake()
    {
        backCamera = GetComponent<CinemachineVirtualCameraBase>();

        // Auto-find player jika belum diisi di Inspector
        if (playerTransform == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) playerTransform = p.transform;
        }
    }

    void Update()
    {
        if (backCamera == null || frontCamera == null) return;

        // Script ini hanya bekerja jika kamera belakang sedang diaktifkan oleh DialogueManager
        if (backCamera.Priority > 0)
        {
            // Auto-find player jika hilang/belum terisi
            if (playerTransform == null)
            {
                GameObject p = GameObject.FindGameObjectWithTag("Player");
                if (p != null) playerTransform = p.transform;
            }

            bool isBlocked = false;

            if (playerTransform != null)
            {
                // Titik target di dada player
                Vector3 targetPos = playerTransform.position + Vector3.up * 1.2f;
                Vector3 camPos = transform.position;
                Vector3 dirToTarget = (targetPos - camPos).normalized;
                float distToTarget = Vector3.Distance(camPos, targetPos);

                // Berhenti sedikit sebelum menyentuh player agar tidak menabrak collider tubuh player sendiri
                float checkDistance = Mathf.Max(0.1f, distToTarget - 0.35f);

                // Gunakan RaycastAll untuk menyaring trigger dan collider milik player sendiri
                RaycastHit[] hits = Physics.RaycastAll(camPos, dirToTarget, checkDistance, obstacleLayer, QueryTriggerInteraction.Ignore);

                foreach (var hit in hits)
                {
                    // Lewati jika yang tertabrak adalah trigger atau bagian dari tubuh player
                    if (hit.collider.isTrigger) continue;
                    if (hit.transform == playerTransform || hit.transform.IsChildOf(playerTransform)) continue;

                    // Benar-benar ada tembok fisik yang menghalangi pandangan kamera ke player
                    isBlocked = true;
                    Debug.Log($"[ChoiceWallDetector] Kamera terhalang oleh: {hit.collider.gameObject.name} (Layer: {LayerMask.LayerToName(hit.collider.gameObject.layer)}). Beralih ke FrontChoiceCam.");
                    break;
                }

                // Debug visual di Scene View (Hijau = Aman/MainChoice, Merah = Terhalang/FrontChoice)
                Debug.DrawLine(camPos, targetPos, isBlocked ? Color.red : Color.green);
            }

            if (isBlocked)
            {
                // Jika BENAR-BENAR ada tembok, kamera depan aktif mengalahkan kamera belakang
                frontCamera.Priority = backCamera.Priority + 1;
                if (mainCanvas != null) mainCanvas.SetActive(false);
                if (frontCanvas != null) frontCanvas.SetActive(true);
            }
            else
            {
                // JIKA TIDAK ADA TEMBOK: Main Choice Cam (belakang) SELALU yang menyala!
                frontCamera.Priority = 0;
                backCamera.Priority = 20; // Pastikan kamera belakang tetap prioritas tertinggi
                if (mainCanvas != null) mainCanvas.SetActive(true);
                if (frontCanvas != null) frontCanvas.SetActive(false);
            }
        }
        else
        {
            // Jika dialog tidak aktif (Priority 0), matikan kamera depan dan UI
            frontCamera.Priority = 0;
            if (mainCanvas != null) mainCanvas.SetActive(false);
            if (frontCanvas != null) frontCanvas.SetActive(false);
        }
    }
}
