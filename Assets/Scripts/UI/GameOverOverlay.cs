using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Wirabaya.UI
{
    /// <summary>
    /// Overlay Game Over & Retry in-scene saat HP Wirabaya habis (0 HP).
    /// Menggantikan ketergantungan pada 'LoseScene' yang belum ada di Build Settings,
    /// sehingga pemain bisa langsung mengulang pertarungan atau kembali ke Main Menu.
    /// </summary>
    public class GameOverOverlay : MonoBehaviour
    {
        public static GameOverOverlay Instance { get; private set; }

        public Canvas overlayCanvas;
        public UnityEngine.UI.Button retryButton;
        public UnityEngine.UI.Button mainMenuButton;

        public static bool IsShowing => Instance != null && Instance.overlayCanvas != null && Instance.overlayCanvas.gameObject.activeInHierarchy;

        public static GameOverOverlay Show(string title = "GUGUR DI MEDAN JUANG", string subtitle = "Jangan menyerah, bangkitlah kembali untuk melindungi Nenek.")
        {
            if (Instance == null)
            {
                var existing = FindFirstObjectByType<GameOverOverlay>(FindObjectsInactive.Include);
                if (existing != null) Instance = existing;
            }
            if (Instance == null)
            {
                var go = new GameObject("GameOverOverlay");
                Instance = go.AddComponent<GameOverOverlay>();
            }
            Instance.BuildAndShow(title, subtitle);
            return Instance;
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        private void BuildAndShow(string title, string subtitle)
        {
            MajapahitUiHelper.EnsureEventSystemExists();

            if (overlayCanvas == null)
            {
                overlayCanvas = MajapahitUiHelper.CreateOverlayCanvas("GameOverCanvas", 920);
                overlayCanvas.transform.SetParent(transform, false);

                var scrimGo = new GameObject("Backdrop");
                scrimGo.transform.SetParent(overlayCanvas.transform, false);
                var sRt = scrimGo.AddComponent<RectTransform>();
                sRt.anchorMin = Vector2.zero;
                sRt.anchorMax = Vector2.one;
                sRt.offsetMin = Vector2.zero;
                sRt.offsetMax = Vector2.zero;
                var scrimImg = scrimGo.AddComponent<UnityEngine.UI.Image>();
                scrimImg.color = MajapahitUiHelper.ScrimDark;
                scrimImg.raycastTarget = true;

                var card = MajapahitUiHelper.CreatePanel(
                    overlayCanvas.transform,
                    "Card",
                    MajapahitUiHelper.PanelDark,
                    new Vector2(680f, 380f),
                    Vector2.zero);

                TMP_FontAsset javaFont = MajapahitUiHelper.ResolveFont("Javanese");
                TMP_FontAsset cinzelFont = MajapahitUiHelper.ResolveFont("Cinzel");
                TMP_FontAsset caudexFont = MajapahitUiHelper.ResolveFont("Caudex");

                MajapahitUiHelper.CreateText(
                    card.transform,
                    "AksaraHeader",
                    "ꦮꦶꦫꦧꦪ ꦒꦸꦒꦸꦂ",
                    javaFont,
                    32f,
                    MajapahitUiHelper.GoldAccent,
                    TextAlignmentOptions.Center,
                    new Vector2(0f, 122f),
                    new Vector2(600f, 52f));

                MajapahitUiHelper.CreateText(
                    card.transform,
                    "TitleText",
                    title,
                    cinzelFont,
                    36f,
                    MajapahitUiHelper.DangerCrimson,
                    TextAlignmentOptions.Center,
                    new Vector2(0f, 64f),
                    new Vector2(620f, 56f),
                    FontStyles.Bold);

                MajapahitUiHelper.CreateText(
                    card.transform,
                    "SubtitleText",
                    subtitle,
                    caudexFont,
                    21f,
                    MajapahitUiHelper.TextLight,
                    TextAlignmentOptions.Center,
                    new Vector2(0f, 2f),
                    new Vector2(580f, 70f));

                retryButton = MajapahitUiHelper.CreateButton(
                    card.transform,
                    "BtnRetry",
                    "Ulangi Scene",
                    cinzelFont,
                    new Vector2(-145f, -108f),
                    new Vector2(250f, 62f),
                    OnRetryClicked);

                mainMenuButton = MajapahitUiHelper.CreateButton(
                    card.transform,
                    "BtnMainMenu",
                    "Main Menu",
                    cinzelFont,
                    new Vector2(145f, -108f),
                    new Vector2(250f, 62f),
                    OnMainMenuClicked);
            }

            overlayCanvas.gameObject.SetActive(true);
            Time.timeScale = 0f;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            if (LayeredSfxPlayer.Instance != null)
            {
                LayeredSfxPlayer.Instance.PlayCue("UINotify", null, 0.85f, true);
            }
        }

        public void OnRetryClicked()
        {
            if (LayeredSfxPlayer.Instance != null)
            {
                LayeredSfxPlayer.Instance.PlayCue("UIConfirm", null, 0.9f, true);
            }
            StoryFlowState.ResetGlobalTimeAndLocks();
            string sceneName = SceneManager.GetActiveScene().name;
            SceneManager.LoadScene(sceneName);
        }

        public void OnMainMenuClicked()
        {
            if (LayeredSfxPlayer.Instance != null)
            {
                LayeredSfxPlayer.Instance.PlayCue("UIConfirm", null, 0.9f, true);
            }
            StoryFlowState.ResetGlobalTimeAndLocks();
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            SceneManager.LoadScene("Main Menu");
        }
    }
}
