using System.Collections;
using UnityEngine;

/// <summary>
/// Mengelola BGM khusus pertarungan boss, SFX kemenangan, notifikasi awal/kemenangan,
/// dan kondisi cursor agar transisi Boss -> Main Menu / scene selanjutnya mulus.
/// </summary>
public class BossSceneFlowHelper : MonoBehaviour
{
    [Header("Audio Boss Fight")]
    public AudioClip bossBgmClip;
    [Range(0f, 1f)] public float bossBgmVolume = 0.55f;
    public AudioClip victoryClip;
    public BoarBossAI boarBoss;

    [Header("Banner Intro & Kemenangan")]
    public bool showBossBannerOnStart = true;
    public string introLabel = "PERTARUNGAN PUNCAK";
    public string introTitle = "Penjaga Bunga Penawar";
    public string introSubtitle = "Kalahkan Raja Babi Hutan untuk menyelamatkan Nenek!";

    private AudioSource bgmSource;
    private AudioSource sfxSource;
    private bool victoryHandled = false;

    private void Start()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.StopBGM();
        }

        bgmSource = gameObject.AddComponent<AudioSource>();
        bgmSource.loop = true;
        bgmSource.spatialBlend = 0f;
        bgmSource.playOnAwake = false;
        bgmSource.clip = bossBgmClip;

        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.loop = false;
        sfxSource.spatialBlend = 0f;
        sfxSource.playOnAwake = false;

        if (bossBgmClip != null)
        {
            bgmSource.volume = GetBgmVolume();
            bgmSource.Play();
        }

        if (boarBoss == null)
        {
            boarBoss = FindFirstObjectByType<BoarBossAI>();
        }
        if (boarBoss != null)
        {
            boarBoss.OnBossDied.AddListener(OnBossDefeated);
        }

        if (showBossBannerOnStart && ChapterBannerUI.Instance != null)
        {
            ChapterBannerUI.Instance.ShowChapter(introLabel, introTitle, introSubtitle);
        }
    }

    private void Update()
    {
        if (bgmSource != null && bgmSource.isPlaying && !victoryHandled)
        {
            bgmSource.volume = GetBgmVolume();
        }
    }

    private float GetBgmVolume()
    {
        float master = PlayerPrefs.GetFloat("Setting_MasterVol", 1f);
        float bgm = PlayerPrefs.GetFloat("Setting_BGMVol", 0.35f);
        return Mathf.Clamp01(bossBgmVolume * master * bgm * 1.4f);
    }

    private void OnBossDefeated()
    {
        if (victoryHandled) return;
        victoryHandled = true;
        StartCoroutine(HandleVictorySequence());
    }

    private IEnumerator HandleVictorySequence()
    {
        if (ChapterBannerUI.Instance != null)
        {
            ChapterBannerUI.Instance.ShowChapter(
                "KEMENANGAN",
                "Raja Babi Hutan Dikalahkan!",
                "Bunga Penawar Rimba berhasil direbut!");
        }

        if (bgmSource != null)
        {
            float startVol = bgmSource.volume;
            float t = 0f;
            while (t < 1.2f)
            {
                t += Time.unscaledDeltaTime;
                bgmSource.volume = Mathf.Lerp(startVol, 0f, Mathf.Clamp01(t / 1.2f));
                yield return null;
            }
            bgmSource.Stop();
        }

        LayeredSfxPlayer.Instance.PlayCombinedClip(victoryClip, "BossVictory", null, 1f, 1f, 1f, 0f, ignoreListenerPause: true);
        yield break;
    }

    private void OnDestroy()
    {
        if (boarBoss != null)
        {
            boarBoss.OnBossDied.RemoveListener(OnBossDefeated);
        }

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayAllBGM();
        }
    }
}
