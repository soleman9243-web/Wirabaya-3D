using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace Wirabaya.UI
{
    /// <summary>
    /// Menampilkan epilog naratif pasca-Boss Babi & Gerbang Kerajaan (penutup Babak I)
    /// beserta kredit singkat dengan gaya Aksara Jawa Majapahit sebelum kembali ke Main Menu.
    /// </summary>
    public class EndingEpilogueOverlay : MonoBehaviour
    {
        public static EndingEpilogueOverlay Instance { get; private set; }
        public static bool IsShowing => Instance != null && Instance.epilogueCanvas != null && Instance.epilogueCanvas.gameObject.activeInHierarchy;

        private Canvas epilogueCanvas;
        private CanvasGroup contentGroup;
        private TextMeshProUGUI aksaraText;
        private TextMeshProUGUI headingText;
        private TextMeshProUGUI bodyText;
        private TextMeshProUGUI promptText;
        private UnityEngine.UI.Button returnButton;

        private bool skipCurrentWait = false;
        private bool finishAllRequested = false;
        private bool holdingCutsceneLock = false;

        private struct Slide
        {
            public string Aksara;
            public string Heading;
            public string Body;
            public float HoldSeconds;
        }

        private static readonly Slide[] DefaultSlides =
        {
            new Slide
            {
                Aksara = "ꦧꦸꦔ ꦥꦼꦤꦮꦂ ꦫꦶꦩ꧀ꦧ",
                Heading = "HARAPAN DI AMBANG SENJA",
                Body = "Sari Bunga Penawar memang berhasil menahan demam Nenek sesaat, namun racun tua di tubuhnya kian menggigit. Tabib menegaskan hanya Walyan Istana Majapahit yang mampu menyembuhkannya sepenuhnya.",
                HoldSeconds = 5.5f
            },
            new Slide
            {
                Aksara = "ꦒꦼꦂꦧꦁ ꦏꦼꦫꦗꦄꦤ꧀",
                Heading = "PENGUSIRAN DI GERBANG ISTANA",
                Body = "Menuntun Nenek hingga Candi Bentar Kerajaan, Wirabaya justru dihadang bentak prajurit gerbang—gelar pengkhianat masih melekat padanya. Namun dari balik pelataran istana, sepasang mata Putri Sari diam-diam menyaksikan ketulusannya...",
                HoldSeconds = 6.0f
            },
            new Slide
            {
                Aksara = "ꦠꦩꦠ꧀ ꦧꦧꦏ꧀ ꧑",
                Heading = "TAMAT BABAK I — BERSAMBUNG KE BABAK II",
                Body = "Wirabaya: The Legend of Surabaya\n\nTerima kasih telah menuntaskan seluruh perjalanan dari Pelataran Pengawal hingga Gerbang Istana Majapahit.",
                HoldSeconds = 5.5f
            }
        };

        public static EndingEpilogueOverlay Show(string targetMenuScene = "Main Menu")
        {
            if (Instance == null)
            {
                var existing = FindFirstObjectByType<EndingEpilogueOverlay>(FindObjectsInactive.Include);
                if (existing != null) Instance = existing;
            }
            if (Instance == null)
            {
                var go = new GameObject("EndingEpilogueOverlay");
                Instance = go.AddComponent<EndingEpilogueOverlay>();
            }
            Instance.BeginSequence(targetMenuScene);
            return Instance;
        }

        private void OnDestroy()
        {
            ReleaseLock();
            if (Instance == this) Instance = null;
        }

        private void Update()
        {
            if (!IsShowing) return;
            if (WasAdvancePressed())
            {
                skipCurrentWait = true;
            }
        }

        private void BeginSequence(string targetMenuScene)
        {
            MajapahitUiHelper.EnsureEventSystemExists();
            if (ChapterBannerUI.Instance != null) ChapterBannerUI.Instance.HideImmediate();
            EnsureBuilt(targetMenuScene);

            if (!holdingCutsceneLock)
            {
                holdingCutsceneLock = true;
                CutsceneLock.Begin();
            }

            var tpc = FindFirstObjectByType<StarterAssets.ThirdPersonController>();
            if (tpc != null) tpc.enabled = false;

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            Time.timeScale = 1f;
            AudioListener.pause = false;

            epilogueCanvas.gameObject.SetActive(true);
            StopAllCoroutines();
            StartCoroutine(RunEpilogueRoutine(targetMenuScene));
        }

        private void EnsureBuilt(string targetMenuScene)
        {
            if (epilogueCanvas != null) return;

            epilogueCanvas = MajapahitUiHelper.CreateOverlayCanvas("EndingEpilogueCanvas", 1200);
            epilogueCanvas.transform.SetParent(transform, false);

            var bgGo = new GameObject("DarkBackdrop");
            bgGo.transform.SetParent(epilogueCanvas.transform, false);
            var bRt = bgGo.AddComponent<RectTransform>();
            bRt.anchorMin = Vector2.zero;
            bRt.anchorMax = Vector2.one;
            bRt.offsetMin = Vector2.zero;
            bRt.offsetMax = Vector2.zero;
            var bgImg = bgGo.AddComponent<UnityEngine.UI.Image>();
            bgImg.color = new Color(0.02f, 0.015f, 0.015f, 1.0f);
            bgImg.raycastTarget = true;

            var cardGo = new GameObject("Content");
            cardGo.transform.SetParent(epilogueCanvas.transform, false);
            var cRt = cardGo.AddComponent<RectTransform>();
            cRt.anchorMin = new Vector2(0.5f, 0.5f);
            cRt.anchorMax = new Vector2(0.5f, 0.5f);
            cRt.sizeDelta = new Vector2(1240f, 640f);
            contentGroup = cardGo.AddComponent<CanvasGroup>();
            contentGroup.alpha = 0f;

            TMP_FontAsset javaFont = MajapahitUiHelper.ResolveFont("Javanese");
            TMP_FontAsset cinzelFont = MajapahitUiHelper.ResolveFont("Cinzel");
            TMP_FontAsset caudexFont = MajapahitUiHelper.ResolveFont("Caudex");

            aksaraText = MajapahitUiHelper.CreateText(
                cardGo.transform, "AksaraTitle", "", javaFont, 42f, MajapahitUiHelper.GoldAccent,
                TextAlignmentOptions.Center, new Vector2(0f, 185f), new Vector2(1100f, 70f));

            headingText = MajapahitUiHelper.CreateText(
                cardGo.transform, "HeadingText", "", cinzelFont, 38f, MajapahitUiHelper.GoldAccent,
                TextAlignmentOptions.Center, new Vector2(0f, 112f), new Vector2(1100f, 60f), FontStyles.Bold);

            bodyText = MajapahitUiHelper.CreateText(
                cardGo.transform, "BodyText", "", caudexFont, 26f, MajapahitUiHelper.TextLight,
                TextAlignmentOptions.Center, new Vector2(0f, -20f), new Vector2(1020f, 220f));

            promptText = MajapahitUiHelper.CreateText(
                cardGo.transform, "PromptText", "Klik / Spasi untuk lanjut", caudexFont, 19f, MajapahitUiHelper.TextMuted,
                TextAlignmentOptions.Center, new Vector2(0f, -180f), new Vector2(700f, 36f));

            returnButton = MajapahitUiHelper.CreateButton(
                epilogueCanvas.transform, "BtnReturnMenu", "Kembali ke Main Menu", cinzelFont,
                new Vector2(0f, -365f), new Vector2(390f, 60f), () => FinishToMainMenu(targetMenuScene));
        }

        private IEnumerator RunEpilogueRoutine(string targetMenuScene)
        {
            if (LayeredSfxPlayer.Instance != null)
            {
                LayeredSfxPlayer.Instance.PlayCue("UINotify", null, 0.85f, true);
            }

            for (int i = 0; i < DefaultSlides.Length; i++)
            {
                if (finishAllRequested) yield break;
                Slide s = DefaultSlides[i];
                aksaraText.text = s.Aksara;
                headingText.text = s.Heading;
                bodyText.text = s.Body;
                promptText.text = i == DefaultSlides.Length - 1
                    ? "Klik / Spasi untuk kembali ke Main Menu"
                    : "Klik / Spasi untuk lanjut";

                yield return StartCoroutine(FadeGroup(0f, 1f, 0.5f));

                skipCurrentWait = false;
                float t = 0f;
                while (t < s.HoldSeconds && !skipCurrentWait && !finishAllRequested)
                {
                    t += Time.unscaledDeltaTime;
                    yield return null;
                }

                if (LayeredSfxPlayer.Instance != null)
                {
                    LayeredSfxPlayer.Instance.PlayCue("UIConfirm", null, 0.7f, true);
                }

                yield return StartCoroutine(FadeGroup(1f, 0f, 0.45f));
            }

            FinishToMainMenu(targetMenuScene);
        }

        public void FinishToMainMenu(string targetMenuScene = "Main Menu")
        {
            if (finishAllRequested) return;
            finishAllRequested = true;

            StoryFlowState.SetPostBossKerajaanPending(false);
            StoryFlowState.SetChapter1Completed(true);
            StoryFlowState.ResetGlobalTimeAndLocks();
            ReleaseLock();

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            SceneManager.LoadScene(string.IsNullOrEmpty(targetMenuScene) ? "Main Menu" : targetMenuScene);
        }

        private void ReleaseLock()
        {
            if (holdingCutsceneLock)
            {
                holdingCutsceneLock = false;
                CutsceneLock.End();
            }
        }

        private IEnumerator FadeGroup(float from, float to, float dur)
        {
            if (contentGroup == null) yield break;
            float t = 0f;
            while (t < dur && !finishAllRequested)
            {
                t += Time.unscaledDeltaTime;
                contentGroup.alpha = Mathf.Lerp(from, to, Mathf.Clamp01(t / dur));
                yield return null;
            }
            contentGroup.alpha = to;
        }

        private static bool WasAdvancePressed()
        {
#if ENABLE_INPUT_SYSTEM
            if (Keyboard.current != null && (Keyboard.current.spaceKey.wasPressedThisFrame || Keyboard.current.enterKey.wasPressedThisFrame))
                return true;
#endif
            return Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return);
        }
    }
}
