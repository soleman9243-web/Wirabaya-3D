using UnityEngine;

[System.Serializable]
public class SoundGroup
{
    [Tooltip("Nama grup (misal: 'Step', 'Attack', 'Wood', 'Takedown')")]
    public string groupName;
    [Tooltip("Opsional: ID kombinasi di LayeredSfxCatalog (kosongkan = pakai groupName)")]
    public string layeredCueId;
    [Tooltip("Daftar variasi suara untuk grup ini")]
    public AudioClip[] clips;
}

/// <summary>
/// Komponen untuk membunyikan kombinasi SFX melalui Animation Event menggunakan voice pool independen
/// sehingga animasi cepat / multi-hit tidak pernah saling memotong atau macet.
/// </summary>
[RequireComponent(typeof(AudioSource))]
public class AnimationSoundPlayer : MonoBehaviour
{
    [Header("=== Daftar Grup Suara ===")]
    [Tooltip("Grup animasi (Step, Attack, Wood, Takedown) — diputar berlapis lewat LayeredSfxPlayer.")]
    [SerializeField] private SoundGroup[] soundGroups;

    [Header("=== Pengaturan ===")]
    [Range(0f, 1f)]
    [SerializeField] private float volume = 1f;

    [Tooltip("Apakah pitch akan sedikit diacak setiap kali suara dimainkan?")]
    [SerializeField] private bool randomizePitch = true;

    [Range(0f, 0.3f)]
    [SerializeField] private float pitchVariation = 0.08f;

    [Tooltip("Jika true dan grup memiliki lebih dari 1 clip, gabungkan 2 variasi clip secara berlapis.")]
    [SerializeField] private bool combineGroupClips = true;

    private AudioSource audioSource;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource != null)
        {
            audioSource.playOnAwake = false;
            audioSource.loop = false;
        }
    }

    /// <summary>
    /// Memainkan kombinasi SFX dari grup animasi lewat pool voice independen.
    /// </summary>
    public void PlayRandomFromGroup(string groupName)
    {
        SoundGroup matched = null;
        if (soundGroups != null)
        {
            foreach (var group in soundGroups)
            {
                if (group != null && string.Equals(group.groupName, groupName, System.StringComparison.OrdinalIgnoreCase))
                {
                    matched = group;
                    break;
                }
            }
        }

        string cueId = matched != null && !string.IsNullOrEmpty(matched.layeredCueId) ? matched.layeredCueId : groupName;
        bool playedCue = LayeredSfxPlayer.Instance.PlayCue(cueId, transform.position, volume);

        if (matched != null && matched.clips != null && matched.clips.Length > 0)
        {
            int idxA = Random.Range(0, matched.clips.Length);
            AudioClip clipA = matched.clips[idxA];

            if (!playedCue)
            {
                AudioClip clipB = (combineGroupClips && matched.clips.Length > 1)
                    ? matched.clips[(idxA + 1) % matched.clips.Length]
                    : null;
                float spread = randomizePitch ? pitchVariation : 0f;
                LayeredSfxPlayer.Instance.PlayClipBlend(clipA, clipB, transform.position, volume, spread);
            }
            return;
        }

        if (!playedCue)
        {
            Debug.LogWarning($"AnimationSoundPlayer: Grup dengan nama '{groupName}' tidak ditemukan atau kosong!");
        }
    }

    /// <summary>
    /// Memainkan 1 suara spesifik berdasarkan nama clip-nya melalui voice pool.
    /// </summary>
    public void PlaySoundByName(string clipName)
    {
        if (soundGroups == null || soundGroups.Length == 0) return;

        foreach (var group in soundGroups)
        {
            if (group == null || group.clips == null) continue;
            foreach (var clip in group.clips)
            {
                if (clip != null && clip.name == clipName)
                {
                    float spread = randomizePitch ? pitchVariation : 0f;
                    LayeredSfxPlayer.Instance.PlayCombinedClip(
                        clip, null, transform.position, volume, 1f - spread, 1f + spread);
                    return;
                }
            }
        }
    }
}
