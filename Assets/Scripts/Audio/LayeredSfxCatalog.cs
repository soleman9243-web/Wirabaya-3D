using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Katalog kombinasi efek suara berlapis (Multi-Layer SFX) untuk combat impact, VFX, gerak, dan UI.
/// Disimpan sebagai ScriptableObject di Resources/LayeredSfxCatalog.
/// </summary>
[CreateAssetMenu(fileName = "LayeredSfxCatalog", menuName = "Audio/Layered SFX Catalog")]
public class LayeredSfxCatalog : ScriptableObject
{
    [Serializable]
    public class SfxLayer
    {
        [Tooltip("Variasi clip dalam 1 layer (akan dipilih acak agar tidak monoton).")]
        public AudioClip[] variants = Array.Empty<AudioClip>();

        [Tooltip("Jeda realtime sebelum layer ini berbunyi (detik, 0 = serentak langsung).")]
        [Min(0f)] public float delaySeconds = 0f;

        [Tooltip("Pengali volume relatif layer ini.")]
        [Range(0f, 1.5f)] public float volume = 1f;

        [Tooltip("Rentang variasi pitch minimal & maksimal.")]
        [Range(0.5f, 1.8f)] public float pitchMin = 0.94f;
        [Range(0.5f, 1.8f)] public float pitchMax = 1.06f;

        [Tooltip("0 = suara 2D jelas di telinga pemain, 1 = 3D spasial penuh.")]
        [Range(0f, 1f)] public float spatialBlend = 0.25f;
    }

    [Serializable]
    public class SfxComboCue
    {
        public string cueId;
        [Tooltip("Jeda minimal antar pemanggilan cue yang sama (detik unscaled) agar tidak tumpang tindih berlebihan.")]
        [Min(0f)] public float minInterval = 0.045f;
        [Range(0f, 1.5f)] public float masterScale = 1f;
        [Tooltip("True agar suara UI tetap terdengar saat Settings/Pause mem-pause AudioListener.")]
        public bool ignoreListenerPause = false;
        public SfxLayer[] layers = Array.Empty<SfxLayer>();
    }

    public List<SfxComboCue> cues = new List<SfxComboCue>();

    private Dictionary<string, SfxComboCue> _lookup;

    private void OnEnable()
    {
        RebuildLookup();
    }

    public void RebuildLookup()
    {
        _lookup = new Dictionary<string, SfxComboCue>(StringComparer.OrdinalIgnoreCase);
        if (cues == null) return;
        foreach (var cue in cues)
        {
            if (cue != null && !string.IsNullOrEmpty(cue.cueId))
            {
                _lookup[cue.cueId] = cue;
            }
        }
    }

    public bool TryGetCue(string cueId, out SfxComboCue cue)
    {
        if (string.IsNullOrEmpty(cueId))
        {
            cue = null;
            return false;
        }
        if (_lookup == null || _lookup.Count != (cues != null ? cues.Count : 0))
        {
            RebuildLookup();
        }
        return _lookup.TryGetValue(cueId, out cue);
    }
}
