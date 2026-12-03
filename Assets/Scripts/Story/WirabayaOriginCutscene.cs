using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace Wirabaya.UI
{
    [System.Serializable]
    public struct WirabayaStorySlide
    {
        public string aksaraTitle;
        public string chapterHeading;
        [TextArea(3, 6)]
        public string narrativeText;
        public float autoAdvanceAfterSeconds;
    }

    /// <summary>
    /// Menjalankan cutscene naratif berbasis tulisan tentang Asal Usul Wirabaya
    /// dengan gaya Majapahit (Aksara Jawa, Cinzel, Caudex) lalu berpindah halus ke scene Tutorial.
    /// </summary>
    public class WirabayaOriginCutscene : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private CanvasGroup contentCanvasGroup;
        [SerializeField] private TextMeshProUGUI aksaraText;
        [SerializeField] private TextMeshProUGUI headingText;
        [SerializeField] private TextMeshProUGUI bodyText;
        [SerializeField] private TextMeshProUGUI promptText;
        [SerializeField] private UnityEngine.UI.Button skipButton;

        [Header("Navigation")]
        [SerializeField] private string nextSceneName = "Tutorial";
        [SerializeField] private string gamelanBgmName = "BGM_1";

        [Header("Timing")]
        [SerializeField] private float charDelay = 0.032f;
        [SerializeField] private float slideFadeDuration = 0.55f;
        [SerializeField] private float fadeOutToTutorialDuration = 0.9f;

        [Header("Audio")]
        [SerializeField] private AudioClip advanceClip;
        [SerializeField] private AudioClip typeTickClip;

        [Header("Story Slides")]
        [SerializeField] private WirabayaStorySlide[] slides;

        private AudioSource sfxSource;
        private int currentIndex;
        private bool isTyping;
        private bool finishTypingRequested;
        private bool advanceRequested;
        private bool isEnding;

        private void Awake()
        {
            Time.timeScale = 1f;
            AudioListener.pause = false;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            sfxSource = GetComponent<AudioSource>();
            if (sfxSource == null)
            {
                sfxSource = gameObject.AddComponent<AudioSource>();
                sfxSource.playOnAwake = false;
                sfxSource.spatialBlend = 0f;
            }

            if (slides == null || slides.Length == 0)
            {
                slides = BuildDefaultOriginSlides();
            }

            if (skipButton != null)
            {
                skipButton.onClick.RemoveListener(SkipAllToTutorial);
                skipButton.onClick.AddListener(SkipAllToTutorial);
            }

            if (contentCanvasGroup != null) contentCanvasGroup.alpha = 0f;
        }

        private void Start()
        {
            EnsureGamelanContinues();
            StartCoroutine(RunCutsceneRoutine());
        }

        private void Update()
        {
            if (isEnding) return;

            if (WasAdvancePressed())
            {
                if (isTyping) finishTypingRequested = true;
                else advanceRequested = true;
            }
            else if (WasSkipPressed())
            {
                SkipAllToTutorial();
            }
        }

        private void EnsureGamelanContinues()
        {
            var am = AudioManager.Instance;
            if (am == null) return;
            float bgmVol = PlayerPrefs.GetFloat("Setting_BGMVol", 0.35f);
            float masterVol = PlayerPrefs.GetFloat("Setting_MasterVol", 1f);
            AudioListener.volume = masterVol;
            am.SetBGMVolume(bgmVol);
            am.PlayBGM(gamelanBgmName);
        }

        private IEnumerator RunCutsceneRoutine()
        {
            var fader = ScreenFader.Instance ?? FindFirstObjectByType<ScreenFader>(FindObjectsInactive.Include);
            if (fader != null)
            {
                fader.SetBlackImmediate();
                yield return StartCoroutine(fader.FadeIn(0.85f));
            }

            for (currentIndex = 0; currentIndex < slides.Length; currentIndex++)
            {
                if (isEnding) yield break;

                WirabayaStorySlide slide = slides[currentIndex];
                if (aksaraText != null) aksaraText.text = slide.aksaraTitle;
                if (headingText != null) headingText.text = slide.chapterHeading;
                if (bodyText != null) bodyText.text = string.Empty;
                if (promptText != null) promptText.text = "Klik / Spasi untuk lanjut";

                yield return StartCoroutine(FadeContent(0f, 1f, slideFadeDuration));

                isTyping = true;
                finishTypingRequested = false;
                advanceRequested = false;

                string fullText = slide.narrativeText ?? string.Empty;
                int charCount = 0;
                for (int i = 0; i < fullText.Length; i++)
                {
                    if (isEnding) yield break;
                    if (finishTypingRequested)
                    {
                        if (bodyText != null) bodyText.text = fullText;
                        break;
                    }

                    if (bodyText != null) bodyText.text = fullText.Substring(0, i + 1);
                    char c = fullText[i];
                    charCount++;
                    if (typeTickClip != null && !char.IsWhiteSpace(c) && charCount % 3 == 0)
                    {
                        float sfxVol = PlayerPrefs.GetFloat("Setting_SFXVol", 1f);
                        sfxSource.PlayOneShot(typeTickClip, Mathf.Clamp01(sfxVol) * 0.22f);
                    }

                    float wait = (c == '.' || c == ',' || c == '—') ? charDelay * 3.5f : charDelay;
                    yield return new WaitForSeconds(wait);
                }

                isTyping = false;
                if (promptText != null)
                {
                    promptText.text = (currentIndex == slides.Length - 1)
                        ? "Klik / Spasi untuk memasuki Pelataran Pengawal"
                        : "Klik / Spasi untuk melanjutkan  •  [Esc] Lewati";
                }

                float hold = 0f;
                float autoDur = slide.autoAdvanceAfterSeconds > 0f ? slide.autoAdvanceAfterSeconds : 7.5f;
                while (!advanceRequested && hold < autoDur && !isEnding)
                {
                    hold += Time.deltaTime;
                    yield return null;
                }

                if (advanceRequested && advanceClip != null)
                {
                    float sfxVol = PlayerPrefs.GetFloat("Setting_SFXVol", 1f);
                    sfxSource.PlayOneShot(advanceClip, Mathf.Clamp01(sfxVol) * 0.55f);
                }

                yield return StartCoroutine(FadeContent(1f, 0f, slideFadeDuration * 0.85f));
            }

            if (!isEnding)
            {
                SkipAllToTutorial();
            }
        }

        public void SkipAllToTutorial()
        {
            if (isEnding) return;
            isEnding = true;
            if (advanceClip != null && sfxSource != null)
            {
                float sfxVol = PlayerPrefs.GetFloat("Setting_SFXVol", 1f);
                sfxSource.PlayOneShot(advanceClip, Mathf.Clamp01(sfxVol) * 0.6f);
            }
            StartCoroutine(LoadTutorialRoutine());
        }

        private IEnumerator LoadTutorialRoutine()
        {
            var fader = ScreenFader.Instance ?? FindFirstObjectByType<ScreenFader>(FindObjectsInactive.Include);
            if (fader != null)
            {
                yield return StartCoroutine(fader.FadeOut(fadeOutToTutorialDuration));
            }

            AsyncOperation op = SceneManager.LoadSceneAsync(nextSceneName);
            if (op != null)
            {
                while (!op.isDone) yield return null;
            }
        }

        private IEnumerator FadeContent(float from, float to, float duration)
        {
            if (contentCanvasGroup == null) yield break;
            float elapsed = 0f;
            float dur = Mathf.Max(0.05f, duration);
            while (elapsed < dur)
            {
                elapsed += Time.deltaTime;
                contentCanvasGroup.alpha = Mathf.Lerp(from, to, Mathf.Clamp01(elapsed / dur));
                yield return null;
            }
            contentCanvasGroup.alpha = to;
        }

        private static bool WasAdvancePressed()
        {
#if ENABLE_INPUT_SYSTEM
            bool kb = Keyboard.current != null &&
                (Keyboard.current.spaceKey.wasPressedThisFrame || Keyboard.current.enterKey.wasPressedThisFrame || Keyboard.current.numpadEnterKey.wasPressedThisFrame);
            bool mouse = Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame && !IsPointerOverSkipButton();
            return kb || mouse;
#else
            bool kb = Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return);
            bool mouse = Input.GetMouseButtonDown(0) && !IsPointerOverSkipButton();
            return kb || mouse;
#endif
        }

        private static bool IsPointerOverSkipButton()
        {
            var es = UnityEngine.EventSystems.EventSystem.current;
            if (es == null) return false;
            var obj = es.currentSelectedGameObject;
            if (obj != null && obj.name.Contains("Skip")) return true;
#if ENABLE_INPUT_SYSTEM
            Vector2 pos = Mouse.current != null ? Mouse.current.position.ReadValue() : Vector2.zero;
#else
            Vector2 pos = Input.mousePosition;
#endif
            var pe = new UnityEngine.EventSystems.PointerEventData(es) { position = pos };
            var hits = new System.Collections.Generic.List<UnityEngine.EventSystems.RaycastResult>();
            es.RaycastAll(pe, hits);
            for (int i = 0; i < hits.Count; i++)
            {
                if (hits[i].gameObject != null && hits[i].gameObject.name.Contains("Skip")) return true;
            }
            return false;
        }

        private static bool WasSkipPressed()
        {
#if ENABLE_INPUT_SYSTEM
            return Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;
#else
            return Input.GetKeyDown(KeyCode.Escape);
#endif
        }

        public static WirabayaStorySlide[] BuildDefaultOriginSlides()
        {
            return new[]
            {
                new WirabayaStorySlide
                {
                    aksaraTitle = "ꦏꦭ ꦩꦗꦥꦲꦶꦠ꧀",
                    chapterHeading = "KALA SENJA MAJAPAHIT",
                    narrativeText = "Di ufuk timur tanah Jawa, tatkala kejayaan kerajaan mulai diuji oleh bayang-bayang perpecahan,\nberdirilah sebuah kampung sunyi di kaki rimba Alas Wanagiri.",
                    autoAdvanceAfterSeconds = 7.5f
                },
                new WirabayaStorySlide
                {
                    aksaraTitle = "ꦢꦫꦃ ꦥꦼꦤ꧀ꦝꦼꦏꦂ",
                    chapterHeading = "DARAH WIRABAYA",
                    narrativeText = "Di rumah kayu sederhana itu tumbuh seorang pemuda bernama Wirabaya —\nnama warisan ksatria leluhur yang bermakna keberanian dalam menghadapi marabahaya.",
                    autoAdvanceAfterSeconds = 7.5f
                },
                new WirabayaStorySlide
                {
                    aksaraTitle = "ꦒꦼꦭꦥ꧀ ꦤꦶꦁ ꦮꦤꦒꦶꦫꦶ",
                    chapterHeading = "ANCAMAN DI TAPAL BATAS",
                    narrativeText = "Saat para pengawal bersenjata mulai menutup jalan warga dan teror merayap hingga halaman rumah,\nWirabaya bersumpah melindungi sang Nenek serta tanah kelahirannya.",
                    autoAdvanceAfterSeconds = 7.5f
                },
                new WirabayaStorySlide
                {
                    aksaraTitle = "ꦥꦼꦭꦠꦫꦤ꧀ ꦥꦼꦔꦮꦭ꧀",
                    chapterHeading = "MENEMPA RAGA DAN JIWA",
                    narrativeText = "Sebelum menjejak belantara liar seorang diri, seorang guru tua bernama Sensei\nmemanggilnya menuju Pelataran Pengawal untuk menempa gerak, tangkisan, dan kebijaksanaan.",
                    autoAdvanceAfterSeconds = 8.0f
                },
                new WirabayaStorySlide
                {
                    aksaraTitle = "ꦄꦮꦭ꧀ ꦥꦼꦂꦗꦭꦤ꧀",
                    chapterHeading = "ASAL USUL WIRABAYA",
                    narrativeText = "Kisah sang pendekar bermula dari langkah pertama di balik pintu rumah ini.\nAngkat bilahmu, dan buktikan arti namamu.",
                    autoAdvanceAfterSeconds = 6.5f
                }
            };
        }
    }
}
