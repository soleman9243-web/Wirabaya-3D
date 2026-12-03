using UnityEngine;

/// <summary>
/// Komponen otomatis pada prefab VFX (hit, slash, parry, ledakan) agar:
/// 1. ParticleSystem memakai unscaled time (tidak macet saat hitstop Time.timeScale = 0).
/// 2. Memutar kombinasi SFX di LayeredSfxPlayer saat VFX muncul tanpa terpotong Destroy.
/// </summary>
public class VfxSpawnAudio : MonoBehaviour
{
    [Tooltip("ID kombinasi SFX pada Resources/LayeredSfxCatalog.")]
    public string cueId = "ImpactFleshSpark";
    [Range(0f, 1.5f)] public float volumeScale = 1f;
    [Tooltip("Paksa partikel memakai unscaledTime agar tidak membeku saat Hitstop.")]
    public bool forceUnscaledParticles = true;
    [Tooltip("Opsional: hancurkan objek VFX otomatis setelah detik ini (0 = jangan sentuh).")]
    [Min(0f)] public float autoDestroyAfter = 3f;

    private bool scheduledDestroy = false;

    private void OnEnable()
    {
        if (forceUnscaledParticles)
        {
            LayeredSfxPlayer.ForceUnscaledParticles(gameObject);
        }

        if (!string.IsNullOrEmpty(cueId))
        {
            LayeredSfxPlayer.Instance.PlayCue(cueId, transform.position, volumeScale);
        }

        if (autoDestroyAfter > 0f && !scheduledDestroy && Application.isPlaying)
        {
            scheduledDestroy = true;
            Destroy(gameObject, autoDestroyAfter);
        }
    }
}
