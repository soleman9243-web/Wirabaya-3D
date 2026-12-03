using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Menampilkan banner notifikasi Chapter (misal Chapter 1) di atas layar secara non-blocking.
/// </summary>
public class ChapterBannerUI : MonoBehaviour
{
    public static ChapterBannerUI Instance { get; private set; }

    [Header("UI References")]
    public CanvasGroup canvasGroup;
    public TMP_Text chapterLabelText;
    public TMP_Text chapterTitleText;
    public TMP_Text chapterSubtitleText;
    public Image dividerLine;

    [Header("Default Content")]
    public string defaultChapterLabel = "CHAPTER 1";
    public string defaultChapterAksara = "ꦥꦼꦫꦥꦶꦪꦤ꧀ ꦠꦼꦥꦶ ꦲꦭꦱ꧀";
    public string defaultChapterTitle = "PERAPIAN DI TEPI HUTAN";
    public string defaultChapterSubtitle = "Mulai kehidupan di rumah Nenek sebelum menapaki belantara";

    [Header("GoW Aksara -> Alfabet Scramble Effect")]
    public bool enableAksaraCompile = true;
    public string scramblePool = "ꦏꦐꦑꦒꦓꦔꦕꦖꦗꦘꦙꦚꦛꦜꦝꦞꦟꦠꦡꦢꦣꦤꦥꦦꦧꦨꦩꦪꦫꦬꦭꦮꦯꦰꦱꦲ";
    public float aksaraHoldBeforeCompile = 0.65f;
    public float compileStepInterval = 0.045f;
    public int scrambleRollsPerChar = 3;
    public Color compileHighlightColor = new Color(1f, 0.88f, 0.45f, 1f);
    public Color normalTitleColor = Color.white;

    [Header("Timing & Audio")]
    public float fadeInDuration = 0.45f;
    public float holdDuration = 2.6f;
    public float fadeOutDuration = 0.75f;
    public AudioSource audioSource;
    public AudioClip notifyClip;
    public AudioClip decodeTickClip;

    private Coroutine showRoutine;
    private string activeAksaraTitle;
    private string activeLatinTitle;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        HideImmediate();
    }

    public void HideImmediate()
    {
        StopAllCoroutines();
        showRoutine = null;
        if (canvasGroup != null)
        {
            canvasGroup.alpha = 0f;
            canvasGroup.blocksRaycasts = false;
            canvasGroup.interactable = false;
        }
    }

    public void ShowDefaultChapter()
    {
        ShowChapter(defaultChapterLabel, defaultChapterTitle, defaultChapterSubtitle, defaultChapterAksara);
    }

    public void ShowChapter(string label, string title, string subtitle, string aksaraTitle = null)
    {
        if (!gameObject.activeSelf) gameObject.SetActive(true);
        activeLatinTitle = string.IsNullOrEmpty(title) ? defaultChapterTitle : title;
        activeAksaraTitle = !string.IsNullOrEmpty(aksaraTitle) ? aksaraTitle : BuildAksaraSeed(activeLatinTitle.Length);

        if (chapterLabelText != null) chapterLabelText.text = label;
        if (chapterTitleText != null)
        {
            chapterTitleText.text = enableAksaraCompile ? activeAksaraTitle : activeLatinTitle;
            chapterTitleText.color = normalTitleColor;
        }
        if (chapterSubtitleText != null)
        {
            chapterSubtitleText.text = subtitle;
            chapterSubtitleText.alpha = enableAksaraCompile ? 0f : 1f;
        }

        if (showRoutine != null) StopCoroutine(showRoutine);
        StopAllCoroutines();
        showRoutine = StartCoroutine(ShowSequenceRoutine());
    }

    private string BuildAksaraSeed(int length)
    {
        if (string.IsNullOrEmpty(scramblePool)) return activeLatinTitle;
        var sb = new System.Text.StringBuilder(length);
        for (int i = 0; i < length; i++)
        {
            char c = activeLatinTitle[i];
            sb.Append(c == ' ' ? ' ' : scramblePool[Random.Range(0, scramblePool.Length)]);
        }
        return sb.ToString();
    }

    private IEnumerator ShowSequenceRoutine()
    {
        LayeredSfxPlayer.Instance.PlayCombinedClip(notifyClip, "UINotify", null, 0.85f, 0.98f, 1.03f, 0f, ignoreListenerPause: true);

        if (canvasGroup == null) yield break;

        canvasGroup.blocksRaycasts = false;
        canvasGroup.interactable = false;

        float startSpacing = 22f;
        float endSpacing = 6f;
        if (chapterTitleText != null) chapterTitleText.characterSpacing = startSpacing;

        float elapsed = 0f;
        while (elapsed < fadeInDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / Mathf.Max(0.01f, fadeInDuration));
            canvasGroup.alpha = t;
            if (chapterTitleText != null)
                chapterTitleText.characterSpacing = Mathf.Lerp(startSpacing, endSpacing, 1f - Mathf.Pow(1f - t, 3f));
            yield return null;
        }
        canvasGroup.alpha = 1f;
        if (chapterTitleText != null) chapterTitleText.characterSpacing = endSpacing;

        if (enableAksaraCompile && chapterTitleText != null && !string.IsNullOrEmpty(activeLatinTitle))
        {
            yield return new WaitForSeconds(aksaraHoldBeforeCompile);
            yield return StartCoroutine(CompileAksaraToLatinRoutine());
        }

        if (chapterSubtitleText != null && chapterSubtitleText.alpha < 1f)
        {
            float subElapsed = 0f;
            float subDur = 0.45f;
            while (subElapsed < subDur)
            {
                subElapsed += Time.deltaTime;
                chapterSubtitleText.alpha = Mathf.Clamp01(subElapsed / subDur);
                yield return null;
            }
            chapterSubtitleText.alpha = 1f;
        }

        yield return new WaitForSeconds(holdDuration);

        elapsed = 0f;
        while (elapsed < fadeOutDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / Mathf.Max(0.01f, fadeOutDuration));
            canvasGroup.alpha = 1f - t;
            if (chapterTitleText != null)
                chapterTitleText.characterSpacing = Mathf.Lerp(endSpacing, 26f, t * t);
            yield return null;
        }

        canvasGroup.alpha = 0f;
        showRoutine = null;
    }

    private IEnumerator CompileAksaraToLatinRoutine()
    {
        string latin = activeLatinTitle;
        string aksara = activeAksaraTitle;
        if (chapterTitleText == null || string.IsNullOrEmpty(latin)) yield break;

        int targetLen = latin.Length;
        char[] currentChars = new char[targetLen];
        string hexHighlight = ColorUtility.ToHtmlStringRGB(compileHighlightColor);

        for (int i = 0; i < targetLen; i++)
        {
            if (latin[i] == ' ')
            {
                currentChars[i] = ' ';
            }
            else if (!string.IsNullOrEmpty(aksara) && i < aksara.Length && aksara[i] != ' ')
            {
                currentChars[i] = aksara[i];
            }
            else
            {
                currentChars[i] = scramblePool[Random.Range(0, scramblePool.Length)];
            }
        }

        chapterTitleText.text = new string(currentChars);

        for (int i = 0; i < targetLen; i++)
        {
            if (latin[i] == ' ')
            {
                currentChars[i] = ' ';
                continue;
            }

            for (int r = 0; r < scrambleRollsPerChar; r++)
            {
                currentChars[i] = scramblePool[Random.Range(0, scramblePool.Length)];
                for (int j = i + 1; j < targetLen; j++)
                {
                    if (currentChars[j] != ' ' && r == 0 && Random.value < 0.35f)
                        currentChars[j] = scramblePool[Random.Range(0, scramblePool.Length)];
                }

                // Sorot slot karakter yang sedang ter-compile
                var sb = new System.Text.StringBuilder(targetLen + 24);
                sb.Append(currentChars, 0, i);
                sb.Append("<color=#").Append(hexHighlight).Append('>').Append(currentChars[i]).Append("</color>");
                if (i + 1 < targetLen) sb.Append(currentChars, i + 1, targetLen - (i + 1));
                chapterTitleText.text = sb.ToString();

                yield return new WaitForSeconds(compileStepInterval);
            }

            currentChars[i] = latin[i];
            chapterTitleText.text = new string(currentChars);
            if (audioSource != null && decodeTickClip != null)
            {
                audioSource.PlayOneShot(decodeTickClip, 0.35f);
            }
        }

        chapterTitleText.text = latin;
    }
}
