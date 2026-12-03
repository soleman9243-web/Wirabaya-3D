using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Trigger portal menuju scene pertarungan Boss setelah pemain menemui Tabib.
/// Mendukung masuk langsung lewat trigger collider maupun tombol interaksi [F] (via InteractObject).
/// </summary>
public class BossPortalTrigger : MonoBehaviour
{
    [Header("Quest Gate & Scene")]
    [Tooltip("Objective yang harus sedang aktif agar portal terbuka.")]
    public string requiredActiveObjectiveId = "obj_MenujuBungaBoss";
    [Tooltip("Cadangan: objective sebelumnya yang sudah selesai agar gerbang tetap bisa dimasuki.")]
    public string fallbackCompletedObjectiveId = "obj_TemuiTabib";
    [Tooltip("Objective yang diselesaikan sesaat sebelum pindah scene.")]
    public string completeObjectiveId = "obj_MenujuBungaBoss";
    [Tooltip("Nama scene Boss (Assets/Alur/Boss.unity).")]
    public string targetSceneName = "Boss";

    [Header("Audio & Visual")]
    public AudioSource audioSource;
    public AudioClip portalEnterClip;
    public float fadeOutDuration = 1.0f;

    [Header("Pesan Jika Terkunci")]
    public string lockedHintText = "Temui Tabib di selatan desa terlebih dahulu sebelum menuju Arena Penjaga Bunga!";
    [SerializeField] private float hintCooldown = 3.0f;

    private bool isTransitioning = false;
    private float nextHintTime = 0f;

    private void Awake()
    {
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (isTransitioning) return;
        if (!IsPlayerCollider(other)) return;

        TryEnterBossScene();
    }

    public void TryEnterBossScene()
    {
        if (isTransitioning) return;

        if (!IsPortalUnlocked())
        {
            if (Time.unscaledTime >= nextHintTime)
            {
                nextHintTime = Time.unscaledTime + hintCooldown;
                Debug.Log($"[BossPortalTrigger] Terkunci: {lockedHintText}");
                if (ChapterBannerUI.Instance != null)
                {
                    ChapterBannerUI.Instance.ShowChapter(
                        "GERBANG TERKUNCI",
                        "Temui Tabib Terlebih Dahulu",
                        lockedHintText);
                }
            }
            return;
        }

        StartCoroutine(EnterBossSequence());
    }

    private bool IsPortalUnlocked()
    {
        if (QuestManager.Instance == null) return true;

        bool activeMatch = !string.IsNullOrEmpty(requiredActiveObjectiveId) &&
                           QuestManager.Instance.IsObjectiveActive(requiredActiveObjectiveId);
        bool fallbackMatch = !string.IsNullOrEmpty(fallbackCompletedObjectiveId) &&
                             QuestManager.Instance.HasCompletedObjective(fallbackCompletedObjectiveId);
        bool alreadyDone = !string.IsNullOrEmpty(completeObjectiveId) &&
                           QuestManager.Instance.HasCompletedObjective(completeObjectiveId);

        return activeMatch || fallbackMatch || alreadyDone;
    }

    private IEnumerator EnterBossSequence()
    {
        isTransitioning = true;

        LayeredSfxPlayer.Instance.PlayCombinedClip(portalEnterClip, "PortalEnter", transform.position, 0.95f, 0.98f, 1.02f, 0f, ignoreListenerPause: true);

        if (QuestManager.Instance != null && !string.IsNullOrEmpty(completeObjectiveId))
        {
            if (QuestManager.Instance.IsObjectiveActive(completeObjectiveId))
            {
                QuestManager.Instance.AddProgress(completeObjectiveId, 1);
            }
        }

        if (GameSceneManager.Instance != null)
        {
            GameSceneManager.Instance.ChangeScene(targetSceneName);
            yield break;
        }

        if (ScreenFader.Instance != null)
        {
            yield return ScreenFader.Instance.FadeOut(fadeOutDuration);
        }

        SceneManager.LoadScene(targetSceneName);
    }

    private static bool IsPlayerCollider(Collider other)
    {
        if (other == null) return false;
        if (other.CompareTag("Player")) return true;
        return other.GetComponentInParent<StarterAssets.ThirdPersonController>() != null;
    }
}
