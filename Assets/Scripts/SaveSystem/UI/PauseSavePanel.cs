using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Wirabaya.UI
{
    /// <summary>
    /// Panel Save & Load slot manual (3 slot + Auto-Save) yang dapat dibuka dari
    /// tombol "Save & Load" pada Pause/Settings menu (SettingsMenuController).
    /// </summary>
    public class PauseSavePanel : MonoBehaviour
    {
        public static PauseSavePanel Instance { get; private set; }

        private Canvas modalCanvas;
        private TextMeshProUGUI statusText;
        private readonly TextMeshProUGUI[] slotLabels = new TextMeshProUGUI[3];
        private readonly UnityEngine.UI.Button[] loadSlotButtons = new UnityEngine.UI.Button[3];
        private UnityEngine.UI.Button loadAutoButton;
        private TextMeshProUGUI autoLabelText;

        private void Awake()
        {
            if (Instance == null) Instance = this;
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        public static void OpenPanel()
        {
            if (Instance == null)
            {
                var existing = FindFirstObjectByType<PauseSavePanel>(FindObjectsInactive.Include);
                if (existing != null) Instance = existing;
            }
            if (Instance == null)
            {
                var host = SettingsMenuController.Instance != null
                    ? SettingsMenuController.Instance.gameObject
                    : new GameObject("PauseSavePanel");
                Instance = host.AddComponent<PauseSavePanel>();
            }
            Instance.Show();
        }

        public static void ClosePanel()
        {
            if (Instance != null && Instance.modalCanvas != null)
            {
                Instance.modalCanvas.gameObject.SetActive(false);
            }
        }

        public bool IsOpen => modalCanvas != null && modalCanvas.gameObject.activeInHierarchy;

        public void Show()
        {
            MajapahitUiHelper.EnsureEventSystemExists();
            EnsureBuilt();
            RefreshSlots();
            modalCanvas.gameObject.SetActive(true);
            if (LayeredSfxPlayer.Instance != null)
            {
                LayeredSfxPlayer.Instance.PlayCue("UIConfirm", null, 0.85f, true);
            }
        }

        private void EnsureBuilt()
        {
            if (modalCanvas != null) return;

            modalCanvas = MajapahitUiHelper.CreateOverlayCanvas("PauseSaveCanvas", 950);
            modalCanvas.transform.SetParent(transform, false);

            var scrimGo = new GameObject("Backdrop");
            scrimGo.transform.SetParent(modalCanvas.transform, false);
            var sRt = scrimGo.AddComponent<RectTransform>();
            sRt.anchorMin = Vector2.zero;
            sRt.anchorMax = Vector2.one;
            sRt.offsetMin = Vector2.zero;
            sRt.offsetMax = Vector2.zero;
            var scrimImg = scrimGo.AddComponent<UnityEngine.UI.Image>();
            scrimImg.color = new Color(0.03f, 0.02f, 0.02f, 0.80f);
            scrimImg.raycastTarget = true;

            var card = MajapahitUiHelper.CreatePanel(
                modalCanvas.transform,
                "Card",
                MajapahitUiHelper.PanelDark,
                new Vector2(820f, 540f),
                Vector2.zero);

            TMP_FontAsset cinzelFont = MajapahitUiHelper.ResolveFont("Cinzel");
            TMP_FontAsset caudexFont = MajapahitUiHelper.ResolveFont("Caudex");

            MajapahitUiHelper.CreateText(
                card.transform,
                "Header",
                "SIMPAN & MUAT PERMAINAN",
                cinzelFont,
                30f,
                MajapahitUiHelper.GoldAccent,
                TextAlignmentOptions.Center,
                new Vector2(0f, 220f),
                new Vector2(740f, 46f),
                FontStyles.Bold);

            // Auto-save row
            var autoPanel = MajapahitUiHelper.CreatePanel(
                card.transform,
                "AutoRow",
                new Color(0.15f, 0.11f, 0.08f, 0.92f),
                new Vector2(740f, 76f),
                new Vector2(0f, 138f));

            autoLabelText = MajapahitUiHelper.CreateText(
                autoPanel.transform,
                "AutoLabel",
                "Auto-Save: Belum tersedia",
                caudexFont,
                19f,
                MajapahitUiHelper.TextLight,
                TextAlignmentOptions.MidlineLeft,
                new Vector2(-95f, 0f),
                new Vector2(510f, 60f));

            loadAutoButton = MajapahitUiHelper.CreateButton(
                autoPanel.transform,
                "BtnLoadAuto",
                "Muat Auto",
                cinzelFont,
                new Vector2(265f, 0f),
                new Vector2(170f, 48f),
                OnLoadLatestAutoClicked);

            // 3 Manual Slots
            for (int i = 0; i < 3; i++)
            {
                int slotIdx = i;
                float y = 44f - i * 90f;
                var row = MajapahitUiHelper.CreatePanel(
                    card.transform,
                    $"SlotRow_{i}",
                    new Color(0.15f, 0.11f, 0.08f, 0.92f),
                    new Vector2(740f, 76f),
                    new Vector2(0f, y));

                slotLabels[i] = MajapahitUiHelper.CreateText(
                    row.transform,
                    "SlotText",
                    $"Slot {i + 1}: Kosong",
                    caudexFont,
                    19f,
                    MajapahitUiHelper.TextLight,
                    TextAlignmentOptions.MidlineLeft,
                    new Vector2(-135f, 0f),
                    new Vector2(430f, 60f));

                MajapahitUiHelper.CreateButton(
                    row.transform,
                    "BtnSave",
                    "Simpan",
                    cinzelFont,
                    new Vector2(165f, 0f),
                    new Vector2(130f, 46f),
                    () => OnSaveSlotClicked(slotIdx));

                loadSlotButtons[i] = MajapahitUiHelper.CreateButton(
                    row.transform,
                    "BtnLoad",
                    "Muat",
                    cinzelFont,
                    new Vector2(305f, 0f),
                    new Vector2(120f, 46f),
                    () => OnLoadSlotClicked(slotIdx));
            }

            statusText = MajapahitUiHelper.CreateText(
                card.transform,
                "StatusText",
                "",
                caudexFont,
                18f,
                MajapahitUiHelper.GoldAccent,
                TextAlignmentOptions.Center,
                new Vector2(0f, -182f),
                new Vector2(740f, 34f));

            MajapahitUiHelper.CreateButton(
                card.transform,
                "BtnClose",
                "Tutup",
                cinzelFont,
                new Vector2(0f, -228f),
                new Vector2(220f, 52f),
                ClosePanel);

            modalCanvas.gameObject.SetActive(false);
        }

        public void RefreshSlots()
        {
            if (modalCanvas == null) return;

            // Find latest auto-save
            string latestAutoFile = FindLatestAutoSaveFile();
            if (!string.IsNullOrEmpty(latestAutoFile))
            {
                var autoData = SaveFileHandler.Load(latestAutoFile);
                autoLabelText.text = autoData != null
                    ? $"Auto-Save: {autoData.chapterTitle} ({autoData.sceneName}) • {autoData.timestamp}"
                    : "Auto-Save tersedia";
                if (loadAutoButton != null) loadAutoButton.interactable = true;
            }
            else
            {
                autoLabelText.text = "Auto-Save: Belum tersedia";
                if (loadAutoButton != null) loadAutoButton.interactable = false;
            }

            for (int i = 0; i < 3; i++)
            {
                string fileName = SaveFileHandler.GetManualSaveFileName(i);
                SaveData data = SaveFileHandler.Exists(fileName) ? SaveFileHandler.Load(fileName) : null;
                if (data != null)
                {
                    slotLabels[i].text = $"Slot {i + 1}: {data.chapterTitle} ({data.sceneName}) • {data.timestamp}";
                    if (loadSlotButtons[i] != null) loadSlotButtons[i].interactable = true;
                }
                else
                {
                    slotLabels[i].text = $"Slot {i + 1}: Kosong";
                    if (loadSlotButtons[i] != null) loadSlotButtons[i].interactable = false;
                }
            }
        }

        private void OnSaveSlotClicked(int slotIndex)
        {
            var sm = SaveManager.Instance ?? FindFirstObjectByType<SaveManager>(FindObjectsInactive.Include);
            if (sm == null)
            {
                var smGo = new GameObject("SaveManager");
                sm = smGo.AddComponent<SaveManager>();
            }
            bool ok = sm.ManualSave(slotIndex);
            if (statusText != null)
            {
                statusText.text = ok
                    ? $"Progres berhasil disimpan ke Slot {slotIndex + 1}."
                    : "Penyimpanan gagal.";
            }
            if (LayeredSfxPlayer.Instance != null)
            {
                LayeredSfxPlayer.Instance.PlayCue("UIConfirm", null, 0.9f, true);
            }
            RefreshSlots();
        }

        private void OnLoadSlotClicked(int slotIndex)
        {
            string fileName = SaveFileHandler.GetManualSaveFileName(slotIndex);
            LoadSaveFile(fileName);
        }

        private void OnLoadLatestAutoClicked()
        {
            string latestAuto = FindLatestAutoSaveFile();
            if (!string.IsNullOrEmpty(latestAuto))
            {
                LoadSaveFile(latestAuto);
            }
        }

        private void LoadSaveFile(string fileName)
        {
            if (string.IsNullOrEmpty(fileName) || !SaveFileHandler.Exists(fileName)) return;
            var sm = SaveManager.Instance ?? FindFirstObjectByType<SaveManager>(FindObjectsInactive.Include);
            if (sm == null)
            {
                var smGo = new GameObject("SaveManager");
                sm = smGo.AddComponent<SaveManager>();
            }
            if (LayeredSfxPlayer.Instance != null)
            {
                LayeredSfxPlayer.Instance.PlayCue("UIConfirm", null, 0.9f, true);
            }
            ClosePanel();
            sm.LoadGame(fileName);
        }

        private static string FindLatestAutoSaveFile()
        {
            string[] files = SaveFileHandler.GetAllSaveFiles();
            string latest = null;
            System.DateTime best = System.DateTime.MinValue;
            string dir = SaveFileHandler.GetSaveDirectory();
            foreach (var f in files)
            {
                if (!f.StartsWith("autosave_")) continue;
                string p = System.IO.Path.Combine(dir, f);
                var dt = System.IO.File.Exists(p) ? System.IO.File.GetLastWriteTimeUtc(p) : System.DateTime.MinValue;
                if (dt >= best)
                {
                    best = dt;
                    latest = f;
                }
            }
            return latest;
        }
    }
}
