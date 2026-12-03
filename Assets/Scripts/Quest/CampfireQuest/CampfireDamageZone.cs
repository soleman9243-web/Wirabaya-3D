using UnityEngine;

/// <summary>
/// Memberikan damage berkala apabila pemain berdiri terlalu dekat dengan api unggun yang sudah menyala.
/// Pasang pada objek api final (FinalMesh) atau child-nya tepat di titik pusat nyala api.
/// </summary>
public class CampfireDamageZone : MonoBehaviour
{
    [Header("Fire Damage Settings")]
    [Tooltip("Radius bahaya api dalam satuan meter dunia.")]
    public float damageRadius = 1.35f;

    [Tooltip("Toleransi beda ketinggian Y dari titik pusat api.")]
    public float maxHeightOffset = 2.0f;

    [Tooltip("Damage tiap kali terkena panas api.")]
    public float damagePerTick = 10f;

    [Tooltip("Jeda antar damage (detik) selama pemain berdiri terlalu dekat.")]
    public float damageInterval = 0.85f;

    [Tooltip("Pesan peringatan yang muncul sebentar saat pemain terbakar.")]
    public string burnWarningText = "Terlalu dekat dengan api unggun!";

    [Header("Audio (Opsional)")]
    public AudioSource audioSource;
    public AudioClip burnClip;

    private float nextDamageTime = 0f;
    private PlayerStatus cachedPlayerStatus;

    private void OnEnable()
    {
        nextDamageTime = Time.time + 0.35f;
    }

    private void Update()
    {
        if (Time.timeScale <= 0f) return;
        if (DialogueManager.Instance != null && DialogueManager.Instance.subtitlePanel != null && DialogueManager.Instance.subtitlePanel.activeSelf)
        {
            return;
        }

        if (cachedPlayerStatus == null)
        {
            cachedPlayerStatus = PlayerStatus.Instance != null
                ? PlayerStatus.Instance
                : FindFirstObjectByType<PlayerStatus>();
        }
        if (cachedPlayerStatus == null || cachedPlayerStatus.IsDead) return;

        Vector3 playerPos = cachedPlayerStatus.transform.position;
        Vector3 firePos = transform.position;

        float flatDist = Vector2.Distance(new Vector2(playerPos.x, playerPos.z), new Vector2(firePos.x, firePos.z));
        float heightDiff = Mathf.Abs(playerPos.y - firePos.y);

        if (flatDist <= damageRadius && heightDiff <= maxHeightOffset)
        {
            if (Time.time >= nextDamageTime)
            {
                nextDamageTime = Time.time + damageInterval;
                cachedPlayerStatus.TakeDamage(damagePerTick);

                // Kombinasi burst api singkat via voice pool (tidak menumpuk loop 8 detik bertubi-tubi)
                if (!LayeredSfxPlayer.Instance.PlayCue("CampfireBurn", transform.position, 0.85f) && audioSource != null && burnClip != null)
                {
                    audioSource.PlayOneShot(burnClip, 0.55f);
                }

                if (!string.IsNullOrEmpty(burnWarningText))
                {
                    PlayerInteraction.ShowExternalPrompt(burnWarningText, 1.1f);
                }
            }
        }
    }

#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1f, 0.35f, 0.1f, 0.7f);
        Gizmos.DrawWireSphere(transform.position, damageRadius);
    }
#endif
}
