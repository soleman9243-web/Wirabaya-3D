using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Pemutar SFX kombinasi multi-layer dengan pool 24 voice AudioSource independen (DontDestroyOnLoad).
/// Tahan terhadap Time.timeScale = 0 (Hitstop) dan tidak pernah terpotong saat prefab/proyektil di-Destroy.
/// </summary>
public class LayeredSfxPlayer : MonoBehaviour
{
    private const int VoicePoolSize = 24;

    private static LayeredSfxPlayer _instance;
    public static LayeredSfxPlayer Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindAnyObjectByType<LayeredSfxPlayer>();
                if (_instance == null)
                {
                    var go = new GameObject("LayeredSfxPlayer (Auto)");
                    _instance = go.AddComponent<LayeredSfxPlayer>();
                }
            }
            return _instance;
        }
    }

    [SerializeField] private LayeredSfxCatalog catalog;

    private AudioSource[] voices;
    private int nextVoiceIndex = 0;
    private readonly Dictionary<string, float> lastPlayedUnscaled = new Dictionary<string, float>(System.StringComparer.OrdinalIgnoreCase);

    public LayeredSfxCatalog Catalog
    {
        get
        {
            if (catalog == null) catalog = Resources.Load<LayeredSfxCatalog>("LayeredSfxCatalog");
            return catalog;
        }
    }

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this;
        DontDestroyOnLoad(gameObject);
        EnsurePoolInitialized();
        if (catalog == null) catalog = Resources.Load<LayeredSfxCatalog>("LayeredSfxCatalog");
    }

    private void EnsurePoolInitialized()
    {
        if (voices != null && voices.Length == VoicePoolSize) return;

        voices = new AudioSource[VoicePoolSize];
        for (int i = 0; i < VoicePoolSize; i++)
        {
            var voiceGo = new GameObject($"SFX_Voice_{i:00}");
            voiceGo.transform.SetParent(transform, false);
            var src = voiceGo.AddComponent<AudioSource>();
            src.playOnAwake = false;
            src.loop = false;
            src.spatialBlend = 0.2f;
            src.minDistance = 4f;
            src.maxDistance = 36f;
            src.rolloffMode = AudioRolloffMode.Linear;
            voices[i] = src;
        }
    }

    /// <summary>
    /// Memutar seluruh kombinasi layer untuk cueId pada pool voice independen.
    /// </summary>
    public bool PlayCue(string cueId, Vector3? worldPos = null, float volumeScale = 1f, bool forceBypassCooldown = false)
    {
        if (string.IsNullOrEmpty(cueId)) return false;
        var cat = Catalog;
        if (cat == null || !cat.TryGetCue(cueId, out var cue) || cue.layers == null || cue.layers.Length == 0)
            return false;

        if (!forceBypassCooldown && cue.minInterval > 0f && !CanTriggerCooldown(cueId, cue.minInterval))
            return false;

        float sfxSetting = GetSfxSettingVolume();
        float cueGain = Mathf.Clamp01(volumeScale) * cue.masterScale * sfxSetting;

        foreach (var layer in cue.layers)
        {
            AudioClip clip = PickVariant(layer);
            if (clip == null) continue;

            float layerVol = Mathf.Clamp(cueGain * layer.volume, 0f, 1.2f);
            float pitch = Random.Range(Mathf.Min(layer.pitchMin, layer.pitchMax), Mathf.Max(layer.pitchMin, layer.pitchMax));

            if (layer.delaySeconds <= 0.005f)
            {
                PlayOnNextVoice(clip, worldPos, layerVol, pitch, layer.spatialBlend, cue.ignoreListenerPause);
            }
            else
            {
                StartCoroutine(PlayDelayedRealtime(clip, layer.delaySeconds, worldPos, layerVol, pitch, layer.spatialBlend, cue.ignoreListenerPause));
            }
        }

        return true;
    }

    /// <summary>
    /// Memutar 1 clip utama (dari Inspector) melalui voice pool sambil menggabungkannya
    /// dengan layer tambahan dari catalog (jika tersedia) agar suara selalu penuh & anti macet.
    /// </summary>
    public void PlayCombinedClip(
        AudioClip primaryClip,
        string overlayCueId = null,
        Vector3? worldPos = null,
        float primaryVolume = 1f,
        float pitchMin = 0.94f,
        float pitchMax = 1.06f,
        float spatialBlend = 0.2f,
        bool ignoreListenerPause = false)
    {
        float sfxSetting = GetSfxSettingVolume();
        if (primaryClip != null)
        {
            float pitch = Random.Range(pitchMin, pitchMax);
            PlayOnNextVoice(primaryClip, worldPos, Mathf.Clamp01(primaryVolume) * sfxSetting, pitch, spatialBlend, ignoreListenerPause);
        }

        if (!string.IsNullOrEmpty(overlayCueId))
        {
            PlayCue(overlayCueId, worldPos, Mathf.Clamp01(primaryVolume), forceBypassCooldown: primaryClip == null);
        }
    }

    /// <summary>
    /// Memutar banyak variasi clip sekaligus pada voice terpisah (untuk grup AnimationSoundPlayer custom).
    /// </summary>
    public void PlayClipBlend(AudioClip first, AudioClip second, Vector3? worldPos = null, float volume = 1f, float pitchSpread = 0.08f)
    {
        float sfxSetting = GetSfxSettingVolume();
        if (first != null)
        {
            PlayOnNextVoice(first, worldPos, Mathf.Clamp01(volume) * sfxSetting, Random.Range(1f - pitchSpread, 1f + pitchSpread), 0.2f, false);
        }
        if (second != null && second != first)
        {
            StartCoroutine(PlayDelayedRealtime(second, 0.02f, worldPos, Mathf.Clamp01(volume) * 0.72f * sfxSetting, Random.Range(0.92f, 1.08f), 0.25f, false));
        }
    }

    /// <summary>
    /// Menginstansiasi VFX impact agar tetap aktif walau Time.timeScale = 0 (hitstop)
    /// sekaligus memutar kombinasi SFX terkait secara aman tanpa terpotong.
    /// </summary>
    public static GameObject SpawnImpactVfx(GameObject vfxPrefab, Vector3 position, Quaternion rotation, string cueId = null, float autoDestroyDelay = 3f)
    {
        GameObject vfx = null;
        if (vfxPrefab != null)
        {
            vfx = Instantiate(vfxPrefab, position, rotation);
            if (!vfx.activeSelf) vfx.SetActive(true);
            ForceUnscaledParticles(vfx);
            if (autoDestroyDelay > 0f)
            {
                Destroy(vfx, autoDestroyDelay);
            }
        }

        if (!string.IsNullOrEmpty(cueId))
        {
            Instance.PlayCue(cueId, position);
        }

        return vfx;
    }

    /// <summary>
    /// Memastikan seluruh ParticleSystem pada VFX impact menggunakan unscaled time & langsung play
    /// agar partikel tidak ikut membeku saat hitstop (Time.timeScale = 0 / 0.05).
    /// </summary>
    public static void ForceUnscaledParticles(GameObject vfxRoot)
    {
        if (vfxRoot == null) return;
        var systems = vfxRoot.GetComponentsInChildren<ParticleSystem>(true);
        foreach (var ps in systems)
        {
            if (ps == null) continue;
            var main = ps.main;
            main.useUnscaledTime = true;
            if (!ps.isPlaying)
            {
                ps.Clear(true);
                ps.Play(true);
            }
        }
    }

    private IEnumerator PlayDelayedRealtime(AudioClip clip, float delay, Vector3? worldPos, float volume, float pitch, float spatialBlend, bool ignoreListenerPause)
    {
        yield return new WaitForSecondsRealtime(delay);
        PlayOnNextVoice(clip, worldPos, volume, pitch, spatialBlend, ignoreListenerPause);
    }

    private void PlayOnNextVoice(AudioClip clip, Vector3? worldPos, float volume, float pitch, float spatialBlend, bool ignoreListenerPause)
    {
        if (clip == null || volume <= 0.001f) return;
        EnsurePoolInitialized();

        // Cari voice yang sedang menganggur terlebih dahulu agar suara panjang tidak pernah tertimpa
        AudioSource chosen = null;
        for (int attempt = 0; attempt < voices.Length; attempt++)
        {
            int idx = (nextVoiceIndex + attempt) % voices.Length;
            if (voices[idx] != null && !voices[idx].isPlaying)
            {
                chosen = voices[idx];
                nextVoiceIndex = (idx + 1) % voices.Length;
                break;
            }
        }

        if (chosen == null)
        {
            chosen = voices[nextVoiceIndex];
            nextVoiceIndex = (nextVoiceIndex + 1) % voices.Length;
        }

        if (chosen == null) return;

        if (worldPos.HasValue)
        {
            chosen.transform.position = worldPos.Value;
            chosen.spatialBlend = Mathf.Clamp01(spatialBlend);
        }
        else
        {
            chosen.transform.position = Vector3.zero;
            chosen.spatialBlend = 0f;
        }

        chosen.ignoreListenerPause = ignoreListenerPause;
        chosen.pitch = Mathf.Clamp(pitch, 0.5f, 2f);
        chosen.volume = 1f;
        chosen.PlayOneShot(clip, Mathf.Clamp(volume, 0f, 1.25f));
    }

    private bool CanTriggerCooldown(string key, float interval)
    {
        float now = Time.unscaledTime;
        if (lastPlayedUnscaled.TryGetValue(key, out float lastTime) && now - lastTime < interval)
        {
            return false;
        }
        lastPlayedUnscaled[key] = now;
        return true;
    }

    private static AudioClip PickVariant(LayeredSfxCatalog.SfxLayer layer)
    {
        if (layer == null || layer.variants == null || layer.variants.Length == 0) return null;
        if (layer.variants.Length == 1) return layer.variants[0];
        return layer.variants[Random.Range(0, layer.variants.Length)];
    }

    private static float GetSfxSettingVolume()
    {
        return Mathf.Clamp01(PlayerPrefs.GetFloat("Setting_SFXVol", 1f));
    }
}
