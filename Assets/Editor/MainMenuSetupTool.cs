using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using Cinemachine;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Wirabaya.UI;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem.UI;
#endif

namespace Wirabaya.EditorTools
{
    public static class MainMenuSetupTool
    {
        public const string MainMenuScenePath = "Assets/Alur/Main Menu.unity";
        public const string CutsceneScenePath = "Assets/Alur/CutsceneWirabaya.unity";
        public const string TutorialScenePath = "Assets/Alur/Tutorial.unity";
        public const string Alur1ScenePath = "Assets/Alur/Alur 1.unity";

        public const string CinzelSdfPath = "Assets/Fonts/Cinzel-Bold SDF.asset";
        public const string CaudexSdfPath = "Assets/Fonts/Caudex-Regular SDF.asset";
        public const string JavaneseSdfPath = "Assets/Fonts/JavaneseText SDF.asset";

        public const string AudioManagerPrefabPath = "Assets/Resources/AudioManager.prefab";
        public const string GamelanClipPath = "Assets/8-12-2026/sfx/YTSave.to_YouTube_Media_xeAb_MoPaXw_BACKSOUND-GAMELAN-JAWA-LAGGAM-BACKGROUND-MUSIC-NO-COPYRIGHT_007_vbr (1).mp3";
        public const string ClickSfxPath = "Assets/Essential UI SFX/Audio/click_01.wav";
        public const string DoorCreakSfxPath = "Assets/SFX Packs/General RPG SFX Pack/Doors SFX/Door Open.wav";
        public const string DoorFallbackSfxPath = "Assets/96 General Library (Free Sample)/Samples/WOODFric_InsJ_Creaking_Wood-Floor_Short_01-01.wav";

        [MenuItem("Wirabaya/UI/Setup Main Menu + Cutscene + Settings + Gamelan")]
        public static void MenuSetupMainMenuFull()
        {
            Debug.Log("[MainMenuSetupTool] " + SetupMainMenuAndCutsceneFull());
        }

        public static string SetupMainMenuAndCutsceneFull()
        {
            if (EditorApplication.isPlaying)
                return "{\"status\":\"error\",\"error\":\"Hentikan Play Mode terlebih dahulu.\"}";

            var actions = new List<string>();

            // 1. Pastikan AudioManager.prefab di Resources memakai lagu Gamelan Jawa pada BGM_1
            EnsureGamelanInAudioManagerPrefab(actions);

            // 2. Bangun / perbarui scene CutsceneWirabaya.unity (Cutscene tulisan Asal Usul Wirabaya -> Tutorial)
            string cutErr = BuildOrUpdateCutsceneScene(actions);
            if (!string.IsNullOrEmpty(cutErr))
                return $"{{\"status\":\"error\",\"error\":\"{Esc(cutErr)}\"}}";

            // 3. Buka kembali Main Menu.unity dan wiring menyeluruh
            var mainScene = EditorSceneManager.OpenScene(MainMenuScenePath, OpenSceneMode.Single);
            if (!mainScene.IsValid())
                return $"{{\"status\":\"error\",\"error\":\"Gagal membuka {MainMenuScenePath}\"}}";

            string mmErr = WireMainMenuScene(actions);
            if (!string.IsNullOrEmpty(mmErr))
                return $"{{\"status\":\"error\",\"error\":\"{Esc(mmErr)}\"}}";

            // 4. Daftarkan urutan Build Settings: Main Menu -> CutsceneWirabaya -> Tutorial -> Alur 1
            EnsureBuildSettingsOrder(actions);

            EditorSceneManager.MarkSceneDirty(mainScene);
            EditorSceneManager.SaveScene(mainScene, MainMenuScenePath);
            AssetDatabase.SaveAssets();
            actions.Add($"Saved {MainMenuScenePath}");

            return BuildActionsJson("ok", MainMenuScenePath, actions);
        }

        private static void EnsureGamelanInAudioManagerPrefab(List<string> actions)
        {
            AudioClip gamelanClip = AssetDatabase.LoadAssetAtPath<AudioClip>(GamelanClipPath);
            if (gamelanClip == null) return;

            GameObject root = PrefabUtility.LoadPrefabContents(AudioManagerPrefabPath);
            if (root == null) return;
            try
            {
                var am = root.GetComponent<AudioManager>();
                if (am != null)
                {
                    var so = new SerializedObject(am);
                    var bgmSounds = so.FindProperty("bgmSounds");
                    if (bgmSounds != null && bgmSounds.arraySize > 0)
                    {
                        var el0 = bgmSounds.GetArrayElementAtIndex(0);
                        el0.FindPropertyRelative("name").stringValue = "BGM_1";
                        el0.FindPropertyRelative("clip").objectReferenceValue = gamelanClip;
                        el0.FindPropertyRelative("volume").floatValue = 1f;
                        el0.FindPropertyRelative("pitch").floatValue = 1f;
                        el0.FindPropertyRelative("loop").boolValue = true;
                    }
                    var pVol = so.FindProperty("bgmMasterVolume");
                    if (pVol != null && pVol.floatValue > 0.45f) pVol.floatValue = 0.35f;
                    so.ApplyModifiedPropertiesWithoutUndo();
                    PrefabUtility.SaveAsPrefabAsset(root, AudioManagerPrefabPath);
                    actions.Add($"Verified AudioManager.prefab BGM_1 -> {gamelanClip.name}");
                }
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }

        private static string BuildOrUpdateCutsceneScene(List<string> actions)
        {
            Scene cutScene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            TMP_FontAsset cinzel = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(CinzelSdfPath) ?? TMP_Settings.defaultFontAsset;
            TMP_FontAsset caudex = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(CaudexSdfPath) ?? cinzel;
            TMP_FontAsset javanese = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(JavaneseSdfPath) ?? cinzel;
            AudioClip clickClip = AssetDatabase.LoadAssetAtPath<AudioClip>(ClickSfxPath);

            // Camera
            var camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            var cam = camGo.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.03f, 0.024f, 0.02f, 1f);
            camGo.AddComponent<AudioListener>();
            camGo.AddComponent<UniversalAdditionalCameraData>();

            // EventSystem
            EnsureEventSystemInScene();

            // Canvas
            var canvasGo = new GameObject("CutsceneCanvas");
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 10;
            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            canvasGo.AddComponent<GraphicRaycaster>();

            // Backdrop dark obsidian
            var bgGo = CreateStretchChild(canvasGo.transform, "Backdrop");
            var bgImg = bgGo.AddComponent<UnityEngine.UI.Image>();
            bgImg.color = new Color(0.035f, 0.028f, 0.024f, 1f);
            bgImg.raycastTarget = false;

            // Hairline Majapahit Top & Bottom Rules
            CreateHorizontalRule(canvasGo.transform, "TopGoldRule", new Vector2(0f, 410f), new Vector2(1380f, 2f), new Color(0.84f, 0.68f, 0.32f, 0.35f));
            CreateHorizontalRule(canvasGo.transform, "BottomGoldRule", new Vector2(0f, -410f), new Vector2(1380f, 2f), new Color(0.84f, 0.68f, 0.32f, 0.35f));

            // Corner subtitle label (small editorial tag)
            var tagTmp = CreateTmp(canvasGo.transform, "PrologueTag", cinzel, 18, new Color(0.75f, 0.62f, 0.34f, 0.72f),
                new Vector2(0f, 445f), new Vector2(800f, 36f), TextAlignmentOptions.Center, "KISAH ASAL USUL");
            tagTmp.characterSpacing = 8f;

            // Content Group for slide fades
            var contentGo = new GameObject("ContentGroup");
            contentGo.transform.SetParent(canvasGo.transform, false);
            var crt = contentGo.AddComponent<RectTransform>();
            crt.anchorMin = Vector2.zero;
            crt.anchorMax = Vector2.one;
            crt.offsetMin = Vector2.zero;
            crt.offsetMax = Vector2.zero;
            var contentCg = contentGo.AddComponent<CanvasGroup>();

            var aksaraTmp = CreateTmp(contentGo.transform, "AksaraTitle", javanese, 40, new Color(0.88f, 0.72f, 0.38f, 0.85f),
                new Vector2(0f, 225f), new Vector2(1300f, 68f), TextAlignmentOptions.Center, "ꦏꦭ ꦩꦗꦥꦲꦶꦠ꧀");
            var headingTmp = CreateTmp(contentGo.transform, "ChapterHeading", cinzel, 48, new Color(0.98f, 0.90f, 0.64f, 1f),
                new Vector2(0f, 152f), new Vector2(1360f, 76f), TextAlignmentOptions.Center, "KALA SENJA MAJAPAHIT");
            headingTmp.characterSpacing = 6f;

            CreateHorizontalRule(contentGo.transform, "CenterDivider", new Vector2(0f, 96f), new Vector2(240f, 2f), new Color(0.86f, 0.71f, 0.35f, 0.78f));

            var bodyTmp = CreateTmp(contentGo.transform, "NarrativeBody", caudex, 31, new Color(0.94f, 0.91f, 0.85f, 1f),
                new Vector2(0f, -38f), new Vector2(1260f, 260f), TextAlignmentOptions.Center, "");
            bodyTmp.lineSpacing = 22f;
            bodyTmp.textWrappingMode = TextWrappingModes.Normal;

            var promptTmp = CreateTmp(contentGo.transform, "PromptText", caudex, 20, new Color(0.76f, 0.70f, 0.56f, 0.88f),
                new Vector2(0f, -345f), new Vector2(960f, 44f), TextAlignmentOptions.Center, "Klik / Spasi untuk lanjut");

            // Skip Button bottom-right
            var skipGo = new GameObject("SkipButton");
            skipGo.transform.SetParent(canvasGo.transform, false);
            var skipRt = skipGo.AddComponent<RectTransform>();
            skipRt.anchorMin = new Vector2(1f, 0f);
            skipRt.anchorMax = new Vector2(1f, 0f);
            skipRt.pivot = new Vector2(1f, 0f);
            skipRt.anchoredPosition = new Vector2(-68f, 46f);
            skipRt.sizeDelta = new Vector2(170f, 46f);
            var skipImg = skipGo.AddComponent<UnityEngine.UI.Image>();
            skipImg.color = new Color(0.14f, 0.11f, 0.08f, 0.8f);
            var skipBtn = skipGo.AddComponent<UnityEngine.UI.Button>();
            var sc = skipBtn.colors;
            sc.highlightedColor = new Color(0.32f, 0.25f, 0.12f, 0.95f);
            skipBtn.colors = sc;
            var skipTxt = CreateTmp(skipGo.transform, "Label", cinzel, 18, new Color(0.95f, 0.87f, 0.64f, 1f),
                Vector2.zero, Vector2.zero, TextAlignmentOptions.Center, "LEWATI");
            skipTxt.rectTransform.anchorMin = Vector2.zero;
            skipTxt.rectTransform.anchorMax = Vector2.one;
            skipTxt.rectTransform.offsetMin = Vector2.zero;
            skipTxt.rectTransform.offsetMax = Vector2.zero;

            // FadePanel for ScreenFader (topmost child of CutsceneCanvas)
            ScreenFader fader = EnsureScreenFaderOnCanvas(canvasGo.transform, fadeInOnStart: false, duration: 0.75f);

            // SceneBGMStarter ensures Gamelan keeps playing even if tested directly in Editor
            var bgmGo = new GameObject("CutsceneBGMStarter");
            var bgmStarter = bgmGo.AddComponent<SceneBGMStarter>();
            var bgmSo = new SerializedObject(bgmStarter);
            bgmSo.FindProperty("bgmName").stringValue = "BGM_1";
            bgmSo.FindProperty("stopBGMOnDestroy").boolValue = false;
            bgmSo.ApplyModifiedPropertiesWithoutUndo();

            // Cutscene Controller
            var ctrlGo = new GameObject("WirabayaOriginCutscene");
            var ctrl = ctrlGo.AddComponent<WirabayaOriginCutscene>();
            var cso = new SerializedObject(ctrl);
            cso.FindProperty("contentCanvasGroup").objectReferenceValue = contentCg;
            cso.FindProperty("aksaraText").objectReferenceValue = aksaraTmp;
            cso.FindProperty("headingText").objectReferenceValue = headingTmp;
            cso.FindProperty("bodyText").objectReferenceValue = bodyTmp;
            cso.FindProperty("promptText").objectReferenceValue = promptTmp;
            cso.FindProperty("skipButton").objectReferenceValue = skipBtn;
            cso.FindProperty("nextSceneName").stringValue = "Tutorial";
            cso.FindProperty("gamelanBgmName").stringValue = "BGM_1";
            if (clickClip != null) cso.FindProperty("advanceClip").objectReferenceValue = clickClip;

            WirabayaStorySlide[] defaultSlides = WirabayaOriginCutscene.BuildDefaultOriginSlides();
            var slidesProp = cso.FindProperty("slides");
            slidesProp.arraySize = defaultSlides.Length;
            for (int i = 0; i < defaultSlides.Length; i++)
            {
                var sp = slidesProp.GetArrayElementAtIndex(i);
                sp.FindPropertyRelative("aksaraTitle").stringValue = defaultSlides[i].aksaraTitle;
                sp.FindPropertyRelative("chapterHeading").stringValue = defaultSlides[i].chapterHeading;
                sp.FindPropertyRelative("narrativeText").stringValue = defaultSlides[i].narrativeText;
                sp.FindPropertyRelative("autoAdvanceAfterSeconds").floatValue = defaultSlides[i].autoAdvanceAfterSeconds;
            }
            cso.ApplyModifiedPropertiesWithoutUndo();

            bool saved = EditorSceneManager.SaveScene(cutScene, CutsceneScenePath);
            if (!saved) return $"Gagal menyimpan {CutsceneScenePath}";
            actions.Add($"Built & saved {CutsceneScenePath} ({defaultSlides.Length} story slides Asal Usul Wirabaya -> Tutorial)");
            return "";
        }

        private static string WireMainMenuScene(List<string> actions)
        {
            TMP_FontAsset cinzel = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(CinzelSdfPath) ?? TMP_Settings.defaultFontAsset;
            TMP_FontAsset caudex = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(CaudexSdfPath) ?? cinzel;
            AudioClip clickClip = AssetDatabase.LoadAssetAtPath<AudioClip>(ClickSfxPath);
            AudioClip doorClip = AssetDatabase.LoadAssetAtPath<AudioClip>(DoorCreakSfxPath) ?? AssetDatabase.LoadAssetAtPath<AudioClip>(DoorFallbackSfxPath);

            EnsureEventSystemInScene();

            // 1. Cameras & Virtual Cameras
            var rootMainCam = GameObject.Find("MainCamera");
            if (rootMainCam != null) rootMainCam.tag = "Untagged";

            var physCamGo = GameObject.Find("SceneSetup/Physical Camera");
            if (physCamGo == null) return "SceneSetup/Physical Camera tidak ditemukan di Main Menu.unity";
            physCamGo.tag = "MainCamera";
            Camera physCam = physCamGo.GetComponent<Camera>();
            var brain = physCamGo.GetComponent<CinemachineBrain>();
            if (brain != null)
            {
                brain.m_DefaultBlend.m_Style = CinemachineBlendDefinition.Style.EaseInOut;
                brain.m_DefaultBlend.m_Time = 1.05f;
            }

            var mainMenuVcam = GameObject.Find("PlayerManager/PlayerFollowCamera")?.GetComponent<CinemachineVirtualCamera>();
            var playVcam = GameObject.Find("PLAY CAMERA")?.GetComponent<CinemachineVirtualCamera>();
            var settingsVcam = FindByPathIncludingInactive("settings camera")?.GetComponent<CinemachineVirtualCamera>();
            if (mainMenuVcam == null || playVcam == null || settingsVcam == null)
                return "Salah satu Virtual Camera (PlayerFollowCamera / PLAY CAMERA / settings camera) tidak ditemukan!";

            settingsVcam.gameObject.SetActive(true);
            mainMenuVcam.Priority = 20;
            playVcam.Priority = 10;
            settingsVcam.Priority = 10;
            actions.Add("Configured Cinemachine cameras (Physical Camera=MainCamera, Landing=20, PLAY=10, Settings=10)");

            // 2. Canvases
            var mainCanvasGo = GameObject.Find("main menu canvas");
            var playCanvasGo = GameObject.Find("play");
            var settingsCanvasGo = GameObject.Find("settings canvas");
            if (mainCanvasGo == null || playCanvasGo == null || settingsCanvasGo == null)
                return "Canvas Main Menu (main menu canvas / play / settings canvas) tidak lengkap!";

            mainCanvasGo.GetComponent<Canvas>().worldCamera = physCam;
            playCanvasGo.GetComponent<Canvas>().worldCamera = physCam;
            settingsCanvasGo.GetComponent<Canvas>().worldCamera = physCam;

            var mainCg = EnsureCanvasGroup(mainCanvasGo);
            var playCg = EnsureCanvasGroup(playCanvasGo);
            var settingsCg = EnsureCanvasGroup(settingsCanvasGo);

            // 3. Main Menu Buttons (PLaY, settings, Quit) + disable loose TMP raycastTarget + hover glow
            Transform mainPanel = mainCanvasGo.transform.Find("main menu ");
            var btnPlay = mainPanel.Find("Button")?.GetComponent<UnityEngine.UI.Button>();
            var btnSettings = mainPanel.Find("Button (1)")?.GetComponent<UnityEngine.UI.Button>();
            var btnQuit = mainPanel.Find("Button (2)")?.GetComponent<UnityEngine.UI.Button>();

            TMP_Text playLabel = null, settingsLabel = null, quitLabel = null;
            foreach (var tmp in mainPanel.GetComponentsInChildren<TextMeshProUGUI>(true))
            {
                tmp.raycastTarget = false;
                if (tmp.text.Trim().Equals("PLaY", StringComparison.OrdinalIgnoreCase)) playLabel = tmp;
                else if (tmp.text.Trim().Equals("settings", StringComparison.OrdinalIgnoreCase)) settingsLabel = tmp;
                else if (tmp.text.Trim().Equals("Quit", StringComparison.OrdinalIgnoreCase)) quitLabel = tmp;
            }
            if (btnSettings != null)
            {
                var bsRt = btnSettings.GetComponent<RectTransform>();
                if (bsRt != null && settingsLabel != null)
                {
                    bsRt.anchoredPosition = settingsLabel.rectTransform.anchoredPosition;
                    bsRt.sizeDelta = new Vector2(360f, 84f);
                }
            }
            ConfigureButtonJuice(btnPlay, playLabel as TextMeshProUGUI);
            ConfigureButtonJuice(btnSettings, settingsLabel as TextMeshProUGUI);
            ConfigureButtonJuice(btnQuit, quitLabel as TextMeshProUGUI);

            // 4. Play Canvas Buttons (New Game, Continue, Load game + Back)
            Transform playset = playCanvasGo.transform.Find("playset");
            var btnNewGame = playset.Find("Button")?.GetComponent<UnityEngine.UI.Button>();
            var btnContinue = playset.Find("Button (1)")?.GetComponent<UnityEngine.UI.Button>();
            var btnLoadGame = playset.Find("Button (2)")?.GetComponent<UnityEngine.UI.Button>();

            foreach (var tmp in playset.GetComponentsInChildren<TextMeshProUGUI>(true))
            {
                tmp.raycastTarget = false;
                tmp.textWrappingMode = TextWrappingModes.NoWrap;
                if (cinzel != null) tmp.font = cinzel;
                tmp.fontSize = 62f;
                tmp.alignment = TextAlignmentOptions.Center;
            }
            if (btnNewGame != null)
            {
                var nRt = btnNewGame.GetComponent<RectTransform>();
                if (nRt != null) { nRt.anchoredPosition = new Vector2(-760f, 330f); nRt.sizeDelta = new Vector2(640f, 80f); }
            }
            if (btnContinue != null)
            {
                var cTmp = btnContinue.GetComponentInChildren<TextMeshProUGUI>(true);
                if (cTmp != null) cTmp.rectTransform.anchoredPosition = Vector2.zero;
                var cRt = btnContinue.GetComponent<RectTransform>();
                if (cRt != null) { cRt.anchoredPosition = new Vector2(-760f, 185f); cRt.sizeDelta = new Vector2(640f, 80f); }
            }
            if (btnLoadGame != null)
            {
                var lRt = btnLoadGame.GetComponent<RectTransform>();
                if (lRt != null) { lRt.anchoredPosition = new Vector2(-760f, 40f); lRt.sizeDelta = new Vector2(640f, 80f); }
            }

            var btnPlayBack = EnsureWorldBackButton(playset, "BackButton", cinzel, new Vector2(-760f, -120f), new Vector2(360f, 70f), "Back", 52);
            ConfigureButtonJuice(btnNewGame, btnNewGame?.GetComponentInChildren<TextMeshProUGUI>(true));
            ConfigureButtonJuice(btnContinue, btnContinue?.GetComponentInChildren<TextMeshProUGUI>(true));
            ConfigureButtonJuice(btnLoadGame, btnLoadGame?.GetComponentInChildren<TextMeshProUGUI>(true));
            ConfigureButtonJuice(btnPlayBack, btnPlayBack?.GetComponentInChildren<TextMeshProUGUI>(true));

            // 5. Settings Canvas (disamakan fiturnya dengan Settings scene Alur!)
            var settingsCtrl = WireMainMenuSettingsCanvas(settingsCanvasGo, cinzel, caudex, clickClip, actions);

            // 6. Overlay HUD Canvas (FadePanel + Notice + Load Game Modal)
            var overlayGo = FindOrCreateGo("MainMenuOverlayCanvas");
            var overlayCanvas = GetOrAdd<Canvas>(overlayGo);
            overlayCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            overlayCanvas.sortingOrder = 500;
            var ovScaler = GetOrAdd<CanvasScaler>(overlayGo);
            ovScaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            ovScaler.referenceResolution = new Vector2(1920f, 1080f);
            ovScaler.matchWidthOrHeight = 0.5f;
            GetOrAdd<GraphicRaycaster>(overlayGo);

            BuildOverlayNoticeAndLoadModal(overlayGo.transform, cinzel, caudex,
                out var noticeTmp, out var noticeCg, out var loadModalRoot, out var loadContainer, out var loadCloseBtn);
            EnsureScreenFaderOnCanvas(overlayGo.transform, fadeInOnStart: true, duration: 0.6f);

            // 7. AudioManager + Gamelan SceneBGMStarter
            var existingAm = UnityEngine.Object.FindFirstObjectByType<AudioManager>(FindObjectsInactive.Include);
            if (existingAm == null)
            {
                var amAsset = AssetDatabase.LoadAssetAtPath<GameObject>(AudioManagerPrefabPath);
                if (amAsset != null)
                {
                    PrefabUtility.InstantiatePrefab(amAsset);
                    actions.Add("Instantiated AudioManager prefab (Gamelan BGM_1)");
                }
            }
            var bgmStarterGo = FindOrCreateGo("MainMenuAudio");
            var bgmStarter = GetOrAdd<SceneBGMStarter>(bgmStarterGo);
            var bgmSo = new SerializedObject(bgmStarter);
            bgmSo.FindProperty("bgmName").stringValue = "BGM_1";
            bgmSo.FindProperty("stopBGMOnDestroy").boolValue = false;
            bgmSo.ApplyModifiedPropertiesWithoutUndo();

            // 8. Door Nenek Home (door.001 aktif)
            Transform doorTr = GameObject.Find("ENVIRONMENT ----------------/LINGKUNGAN RUMAH/whereIsNenekHome/door.001")?.transform;
            if (doorTr == null) return "door.001 aktif di whereIsNenekHome tidak ditemukan!";

            // 9. MainMenuDirector
            var dirGo = FindOrCreateGo("MainMenuDirector");
            var director = GetOrAdd<MainMenuDirector>(dirGo);
            var dso = new SerializedObject(director);
            dso.FindProperty("physicalCamera").objectReferenceValue = physCam;
            dso.FindProperty("mainMenuCamera").objectReferenceValue = mainMenuVcam;
            dso.FindProperty("playCamera").objectReferenceValue = playVcam;
            dso.FindProperty("settingsCamera").objectReferenceValue = settingsVcam;
            dso.FindProperty("defaultBlendTime").floatValue = 1.05f;
            dso.FindProperty("mainMenuCanvasGroup").objectReferenceValue = mainCg;
            dso.FindProperty("playCanvasGroup").objectReferenceValue = playCg;
            dso.FindProperty("settingsCanvasGroup").objectReferenceValue = settingsCg;
            dso.FindProperty("buttonPlay").objectReferenceValue = btnPlay;
            dso.FindProperty("buttonSettings").objectReferenceValue = btnSettings;
            dso.FindProperty("buttonQuit").objectReferenceValue = btnQuit;
            dso.FindProperty("buttonNewGame").objectReferenceValue = btnNewGame;
            dso.FindProperty("buttonContinue").objectReferenceValue = btnContinue;
            dso.FindProperty("buttonLoadGame").objectReferenceValue = btnLoadGame;
            dso.FindProperty("buttonPlayBack").objectReferenceValue = btnPlayBack;
            dso.FindProperty("settingsController").objectReferenceValue = settingsCtrl;
            dso.FindProperty("doorPivot").objectReferenceValue = doorTr;
            dso.FindProperty("doorOpenAngle").floatValue = 98f;
            dso.FindProperty("doorOpenDuration").floatValue = 0.85f;
            dso.FindProperty("zoomDelayAfterDoorStart").floatValue = 0.22f;
            dso.FindProperty("cameraZoomDuration").floatValue = 1.05f;
            dso.FindProperty("cameraZoomForwardDistance").floatValue = 2.05f;
            dso.FindProperty("cameraZoomTargetFov").floatValue = 34f;
            dso.FindProperty("fadeOutStartDelay").floatValue = 0.42f;
            dso.FindProperty("fadeOutDuration").floatValue = 0.72f;
            dso.FindProperty("cutsceneSceneName").stringValue = "CutsceneWirabaya";
            dso.FindProperty("gamelanBgmName").stringValue = "BGM_1";
            if (clickClip != null) dso.FindProperty("clickClip").objectReferenceValue = clickClip;
            if (doorClip != null) dso.FindProperty("doorOpenClip").objectReferenceValue = doorClip;
            dso.FindProperty("noticeText").objectReferenceValue = noticeTmp;
            dso.FindProperty("noticeCanvasGroup").objectReferenceValue = noticeCg;
            dso.FindProperty("loadModalRoot").objectReferenceValue = loadModalRoot;
            dso.FindProperty("loadListContainer").objectReferenceValue = loadContainer;
            dso.FindProperty("loadModalCloseButton").objectReferenceValue = loadCloseBtn;
            dso.ApplyModifiedPropertiesWithoutUndo();

            actions.Add("Wired MainMenuDirector (Play/Settings/Quit, Door->Zoom->Fade->CutsceneWirabaya, Save/Load, & Gamelan BGM)");
            return "";
        }

        private static MainMenuSettingsController WireMainMenuSettingsCanvas(
            GameObject settingsCanvasGo, TMP_FontAsset cinzel, TMP_FontAsset caudex, AudioClip clickClip, List<string> actions)
        {
            Transform root = settingsCanvasGo.transform;

            var mbDd = root.Find("MOTION BLUR/Dropdown")?.GetComponent<TMP_Dropdown>();
            var smDd = root.Find("Screen Mode/Dropdown")?.GetComponent<TMP_Dropdown>();
            var sensSlider = root.Find("Sensivity/Sensivity")?.GetComponent<UnityEngine.UI.Slider>();
            TMP_InputField sensInput = null;
            var sensRoot = root.Find("Sensivity");
            if (sensRoot != null)
            {
                foreach (Transform ch in sensRoot)
                {
                    if (ch.TryGetComponent<TMP_InputField>(out var inp)) { sensInput = inp; break; }
                }
            }
            var masterSlider = root.Find("Master Volume/Master Volume")?.GetComponent<UnityEngine.UI.Slider>();
            var bgmSlider = root.Find("Background Music/Background Music")?.GetComponent<UnityEngine.UI.Slider>();
            var sfxSlider = root.Find("Sound Effects/Sound Effects")?.GetComponent<UnityEngine.UI.Slider>();

            // Rapikan tipografi & ukuran label agar sejajar rapi tanpa bertumpuk/terpotong
            foreach (var tmp in settingsCanvasGo.GetComponentsInChildren<TextMeshProUGUI>(true))
            {
                bool isRowLabel = tmp.transform.parent == root &&
                    (tmp.gameObject.name == "MOTION BLUR" || tmp.gameObject.name == "Screen Mode" ||
                     tmp.gameObject.name == "Sensivity" || tmp.gameObject.name == "Master Volume" ||
                     tmp.gameObject.name == "Background Music" || tmp.gameObject.name == "Sound Effects");
                if (isRowLabel)
                {
                    if (cinzel != null) tmp.font = cinzel;
                    tmp.textWrappingMode = TextWrappingModes.NoWrap;
                    tmp.alignment = TextAlignmentOptions.MidlineLeft;
                    tmp.fontSize = 21f;
                    tmp.rectTransform.sizeDelta = new Vector2(310f, 50f);
                }
                else
                {
                    if (caudex != null) tmp.font = caudex;
                }
                tmp.raycastTarget = false;
            }

            // Rapikan jarak dropdown agar tidak memotong huruf akhir label Motion Blur / Screen Mode
            if (mbDd != null)
            {
                var mrt = mbDd.GetComponent<RectTransform>();
                mrt.anchoredPosition = new Vector2(215f, 2f);
                mbDd.ClearOptions();
                mbDd.AddOptions(new List<string> { "Off", "Low", "Medium", "High" });
                mbDd.value = 2;
                mbDd.RefreshShownValue();
            }
            if (smDd != null)
            {
                var srt = smDd.GetComponent<RectTransform>();
                srt.anchoredPosition = new Vector2(215f, 2f);
                smDd.ClearOptions();
                smDd.AddOptions(new List<string> { "Fullscreen", "Borderless Window", "Windowed" });
                smDd.value = 0;
                smDd.RefreshShownValue();
            }
            if (sensSlider != null)
            {
                sensSlider.minValue = 1f;
                sensSlider.maxValue = 100f;
                sensSlider.wholeNumbers = true;
                sensSlider.value = 50f;
            }
            if (sensInput != null) sensInput.text = "50%";

            // Rapikan posisi vertikal Master Volume, Background Music, & Sound Effects agar sejajar simetris & menyisakan ruang untuk tombol Back
            Transform masterRow = root.Find("Master Volume");
            Transform bgmRow = root.Find("Background Music");
            Transform sfRow = root.Find("Sound Effects");
            if (masterRow is RectTransform mRowRt && bgmRow is RectTransform bRowRt && sfRow is RectTransform sRowRt)
            {
                mRowRt.anchoredPosition = new Vector2(-1000f, -150f);
                bRowRt.anchoredPosition = new Vector2(-1000f, -385f);
                sRowRt.anchoredPosition = new Vector2(-1000f, -620f);
                if (masterSlider != null) masterSlider.GetComponent<RectTransform>().anchoredPosition = new Vector2(355f, 2f);
                if (bgmSlider != null) bgmSlider.GetComponent<RectTransform>().anchoredPosition = new Vector2(355f, 2f);
                if (sfxSlider != null) sfxSlider.GetComponent<RectTransform>().anchoredPosition = new Vector2(355f, 2f);
            }

            // Tambahkan persentase volume di sisi kanan setiap slider
            var mPct = EnsureSettingsSliderPercentText(masterSlider, "Master_PercentText", caudex);
            var bPct = EnsureSettingsSliderPercentText(bgmSlider, "BGM_PercentText", caudex);
            var sPct = EnsureSettingsSliderPercentText(sfxSlider, "SFX_PercentText", caudex);
            if (mPct != null) { mPct.rectTransform.anchoredPosition = new Vector2(580f, 2f); mPct.text = "100%"; }
            if (bPct != null) { bPct.rectTransform.anchoredPosition = new Vector2(580f, 2f); bPct.text = "35%"; }
            if (sPct != null) { sPct.rectTransform.anchoredPosition = new Vector2(580f, 2f); sPct.text = "100%"; }

            // Tambahkan tombol Back yang tampak jelas tepat di bawah baris Sound Effects
            var btnBack = EnsureWorldBackButton(root, "BackButton", cinzel, new Vector2(-680f, -840f), new Vector2(220f, 54f), "BACK", 28);
            if (btnBack != null && sfRow != null)
            {
                var brt = btnBack.GetComponent<RectTransform>();
                brt.localPosition = sfRow.localPosition + new Vector3(160f, -185f, 0f);
                brt.localRotation = sfRow.localRotation;
                brt.localScale = new Vector3(4.5f, 6.2f, 4.5f);
                brt.sizeDelta = new Vector2(220f, 54f);
            }
            ConfigureButtonJuice(btnBack, btnBack?.GetComponentInChildren<TextMeshProUGUI>(true));

            var ctrl = GetOrAdd<MainMenuSettingsController>(settingsCanvasGo);
            var so = new SerializedObject(ctrl);
            so.FindProperty("motionBlurDropdown").objectReferenceValue = mbDd;
            so.FindProperty("screenModeDropdown").objectReferenceValue = smDd;
            so.FindProperty("sensitivitySlider").objectReferenceValue = sensSlider;
            so.FindProperty("sensitivityInputField").objectReferenceValue = sensInput;
            so.FindProperty("masterVolumeSlider").objectReferenceValue = masterSlider;
            so.FindProperty("bgmVolumeSlider").objectReferenceValue = bgmSlider;
            so.FindProperty("sfxVolumeSlider").objectReferenceValue = sfxSlider;
            so.FindProperty("masterPercentText").objectReferenceValue = mPct;
            so.FindProperty("bgmPercentText").objectReferenceValue = bPct;
            so.FindProperty("sfxPercentText").objectReferenceValue = sPct;
            so.FindProperty("backButton").objectReferenceValue = btnBack;
            if (clickClip != null) so.FindProperty("clickClip").objectReferenceValue = clickClip;
            so.ApplyModifiedPropertiesWithoutUndo();

            actions.Add("Configured settings canvas (Motion Blur, Screen Mode, Sensitivity + %, Master/BGM/SFX Volumes + %, & Back button)");
            return ctrl;
        }

        private static TextMeshProUGUI EnsureSettingsSliderPercentText(UnityEngine.UI.Slider slider, string objName, TMP_FontAsset font)
        {
            if (slider == null || slider.transform.parent == null) return null;
            Transform parent = slider.transform.parent;
            Transform existing = parent.Find(objName);
            if (existing != null) return existing.GetComponent<TextMeshProUGUI>();

            var go = new GameObject(objName);
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            var srt = slider.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0f, 0.5f);
            rt.anchoredPosition = new Vector2(srt.anchoredPosition.x + (srt.sizeDelta.x * 0.5f) + 18f, srt.anchoredPosition.y);
            rt.sizeDelta = new Vector2(88f, 36f);

            var tmp = go.AddComponent<TextMeshProUGUI>();
            if (font != null) tmp.font = font;
            tmp.fontSize = 22;
            tmp.color = Color.white;
            tmp.alignment = TextAlignmentOptions.MidlineLeft;
            tmp.raycastTarget = false;
            return tmp;
        }

        private static UnityEngine.UI.Button EnsureWorldBackButton(Transform parent, string name, TMP_FontAsset font, Vector2 anchoredPos, Vector2 size, string label, float fontSize)
        {
            Transform existing = parent.Find(name);
            GameObject go = existing != null ? existing.gameObject : new GameObject(name);
            if (existing == null) go.transform.SetParent(parent, false);

            var rt = GetOrAdd<RectTransform>(go);
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = size;

            var img = GetOrAdd<UnityEngine.UI.Image>(go);
            img.color = new Color(0f, 0f, 0f, 0f);
            img.raycastTarget = true;

            var btn = GetOrAdd<UnityEngine.UI.Button>(go);

            Transform txtTr = go.transform.Find("Text (TMP)");
            GameObject txtGo = txtTr != null ? txtTr.gameObject : new GameObject("Text (TMP)");
            if (txtTr == null) txtGo.transform.SetParent(go.transform, false);
            var trt = GetOrAdd<RectTransform>(txtGo);
            trt.anchorMin = Vector2.zero;
            trt.anchorMax = Vector2.one;
            trt.offsetMin = Vector2.zero;
            trt.offsetMax = Vector2.zero;

            var tmp = GetOrAdd<TextMeshProUGUI>(txtGo);
            if (font != null) tmp.font = font;
            tmp.fontSize = fontSize;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color = new Color(0.92f, 0.89f, 0.82f, 1f);
            tmp.raycastTarget = false;
            tmp.text = label;
            return btn;
        }

        private static void ConfigureButtonJuice(UnityEngine.UI.Button btn, TextMeshProUGUI label)
        {
            if (btn == null) return;
            var anim = GetOrAdd<PremiumButtonAnim>(btn.gameObject);
            if (label != null) anim.buttonText = label;
            anim.normalColor = new Color(0.92f, 0.90f, 0.84f, 1f);
            anim.hoverColor = new Color(1f, 0.87f, 0.45f, 1f);
            anim.hoverScale = 1.07f;
        }

        private static void BuildOverlayNoticeAndLoadModal(
            Transform canvasTr, TMP_FontAsset cinzel, TMP_FontAsset caudex,
            out TextMeshProUGUI noticeTmp, out CanvasGroup noticeCg,
            out GameObject modalRoot, out Transform listContainer, out UnityEngine.UI.Button closeBtn)
        {
            // Notice Toast at bottom center
            Transform nTr = canvasTr.Find("NoticeToast");
            GameObject nGo = nTr != null ? nTr.gameObject : new GameObject("NoticeToast");
            if (nTr == null) nGo.transform.SetParent(canvasTr, false);
            var nRt = GetOrAdd<RectTransform>(nGo);
            nRt.anchorMin = new Vector2(0.5f, 0f);
            nRt.anchorMax = new Vector2(0.5f, 0f);
            nRt.pivot = new Vector2(0.5f, 0f);
            nRt.anchoredPosition = new Vector2(0f, 54f);
            nRt.sizeDelta = new Vector2(760f, 58f);
            var nImg = GetOrAdd<UnityEngine.UI.Image>(nGo);
            nImg.color = new Color(0.06f, 0.05f, 0.04f, 0.86f);
            nImg.raycastTarget = false;
            noticeCg = EnsureCanvasGroup(nGo);
            noticeCg.alpha = 0f;
            noticeCg.blocksRaycasts = false;
            noticeCg.interactable = false;

            Transform nTxtTr = nGo.transform.Find("Text");
            noticeTmp = nTxtTr != null ? nTxtTr.GetComponent<TextMeshProUGUI>() : CreateTmp(nGo.transform, "Text", caudex, 22,
                new Color(0.96f, 0.88f, 0.66f, 1f), Vector2.zero, Vector2.zero, TextAlignmentOptions.Center, "");
            noticeTmp.rectTransform.anchorMin = Vector2.zero;
            noticeTmp.rectTransform.anchorMax = Vector2.one;
            noticeTmp.rectTransform.offsetMin = new Vector2(20f, 6f);
            noticeTmp.rectTransform.offsetMax = new Vector2(-20f, -6f);

            // Load Game Modal
            Transform mTr = canvasTr.Find("LoadGameModal");
            if (mTr != null) UnityEngine.Object.DestroyImmediate(mTr.gameObject);

            modalRoot = CreateStretchChild(canvasTr, "LoadGameModal");
            var dimImg = modalRoot.AddComponent<UnityEngine.UI.Image>();
            dimImg.color = new Color(0f, 0f, 0f, 0.72f);

            var box = new GameObject("Panel");
            box.transform.SetParent(modalRoot.transform, false);
            var brt = box.AddComponent<RectTransform>();
            brt.sizeDelta = new Vector2(640f, 460f);
            var bImg = box.AddComponent<UnityEngine.UI.Image>();
            bImg.color = new Color(0.08f, 0.065f, 0.05f, 0.96f);

            var title = CreateTmp(box.transform, "Title", cinzel, 28, new Color(0.98f, 0.88f, 0.56f, 1f),
                new Vector2(0f, 185f), new Vector2(560f, 48f), TextAlignmentOptions.Center, "MUAT PERMAINAN");
            CreateHorizontalRule(box.transform, "Rule", new Vector2(0f, 152f), new Vector2(520f, 2f), new Color(0.84f, 0.68f, 0.32f, 0.55f));

            var listGo = new GameObject("SlotsContainer");
            listGo.transform.SetParent(box.transform, false);
            var lrt = listGo.AddComponent<RectTransform>();
            lrt.anchoredPosition = new Vector2(0f, -5f);
            lrt.sizeDelta = new Vector2(580f, 270f);
            var vlg = listGo.AddComponent<VerticalLayoutGroup>();
            vlg.spacing = 10f;
            vlg.childAlignment = TextAnchor.UpperCenter;
            vlg.childControlWidth = true;
            vlg.childControlHeight = false;
            listContainer = listGo.transform;

            var cGo = new GameObject("CloseButton");
            cGo.transform.SetParent(box.transform, false);
            var crt = cGo.AddComponent<RectTransform>();
            crt.anchoredPosition = new Vector2(0f, -185f);
            crt.sizeDelta = new Vector2(200f, 46f);
            var cImg = cGo.AddComponent<UnityEngine.UI.Image>();
            cImg.color = new Color(0.22f, 0.17f, 0.11f, 0.95f);
            closeBtn = cGo.AddComponent<UnityEngine.UI.Button>();
            var cTxt = CreateTmp(cGo.transform, "Label", cinzel, 18, new Color(0.96f, 0.90f, 0.72f, 1f),
                Vector2.zero, Vector2.zero, TextAlignmentOptions.Center, "TUTUP");
            cTxt.rectTransform.anchorMin = Vector2.zero;
            cTxt.rectTransform.anchorMax = Vector2.one;
            cTxt.rectTransform.offsetMin = Vector2.zero;
            cTxt.rectTransform.offsetMax = Vector2.zero;

            modalRoot.SetActive(false);
        }

        private static ScreenFader EnsureScreenFaderOnCanvas(Transform canvasTr, bool fadeInOnStart, float duration)
        {
            Transform fTr = canvasTr.Find("FadePanel");
            GameObject fGo = fTr != null ? fTr.gameObject : new GameObject("FadePanel");
            if (fTr == null) fGo.transform.SetParent(canvasTr, false);
            fGo.transform.SetAsLastSibling();

            var rt = GetOrAdd<RectTransform>(fGo);
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;

            var img = GetOrAdd<UnityEngine.UI.Image>(fGo);
            img.color = fadeInOnStart ? Color.black : new Color(0f, 0f, 0f, 1f);
            img.raycastTarget = false;

            var fader = UnityEngine.Object.FindFirstObjectByType<ScreenFader>(FindObjectsInactive.Include);
            if (fader == null) fader = fGo.AddComponent<ScreenFader>();
            var fso = new SerializedObject(fader);
            fso.FindProperty("fadeImage").objectReferenceValue = img;
            fso.FindProperty("fadeDuration").floatValue = duration;
            fso.FindProperty("fadeInOnStart").boolValue = fadeInOnStart;
            fso.ApplyModifiedPropertiesWithoutUndo();
            return fader;
        }

        private static GameObject FindOrCreateGo(string name)
        {
            var go = GameObject.Find(name);
            return go != null ? go : new GameObject(name);
        }

        private static T GetOrAdd<T>(GameObject go) where T : Component
        {
            T comp = go.GetComponent<T>();
            if (comp == null) comp = go.AddComponent<T>();
            return comp;
        }

        private static void EnsureBuildSettingsOrder(List<string> actions)
        {
            string[] priorityPaths = new[]
            {
                MainMenuScenePath,
                CutsceneScenePath,
                TutorialScenePath,
                Alur1ScenePath
            };

            var result = new List<EditorBuildSettingsScene>();
            var added = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (string p in priorityPaths)
            {
                if (File.Exists(p))
                {
                    result.Add(new EditorBuildSettingsScene(p, true));
                    added.Add(p);
                }
            }

            foreach (var existing in EditorBuildSettings.scenes)
            {
                if (!string.IsNullOrEmpty(existing.path) && !added.Contains(existing.path))
                {
                    result.Add(existing);
                    added.Add(existing.path);
                }
            }

            EditorBuildSettings.scenes = result.ToArray();
            actions.Add($"Updated EditorBuildSettings ({result[0].path} -> {result[1].path} -> {result[2].path} -> {result[3].path})");
        }

        private static void EnsureEventSystemInScene()
        {
            var es = UnityEngine.Object.FindFirstObjectByType<EventSystem>(FindObjectsInactive.Include);
            if (es == null)
            {
                var esGo = new GameObject("EventSystem");
                esGo.AddComponent<EventSystem>();
#if ENABLE_INPUT_SYSTEM
                esGo.AddComponent<InputSystemUIInputModule>();
#else
                esGo.AddComponent<StandaloneInputModule>();
#endif
            }
            else
            {
                es.gameObject.SetActive(true);
            }
        }

        private static CanvasGroup EnsureCanvasGroup(GameObject go)
        {
            return GetOrAdd<CanvasGroup>(go);
        }

        private static GameObject CreateStretchChild(Transform parent, string name)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            return go;
        }

        private static void CreateHorizontalRule(Transform parent, string name, Vector2 pos, Vector2 size, Color color)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            var img = go.AddComponent<UnityEngine.UI.Image>();
            img.color = color;
            img.raycastTarget = false;
        }

        private static TextMeshProUGUI CreateTmp(
            Transform parent, string name, TMP_FontAsset font, float fontSize, Color color,
            Vector2 anchoredPos, Vector2 size, TextAlignmentOptions align, string text)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = size;
            var tmp = go.AddComponent<TextMeshProUGUI>();
            if (font != null) tmp.font = font;
            tmp.fontSize = fontSize;
            tmp.color = color;
            tmp.alignment = align;
            tmp.raycastTarget = false;
            tmp.text = text;
            return tmp;
        }

        private static GameObject FindByPathIncludingInactive(string name)
        {
            foreach (var r in SceneManager.GetActiveScene().GetRootGameObjects())
            {
                if (r.name == name) return r;
            }
            return null;
        }

        public static string CaptureMainMenuPreviews()
        {
            string outDir = Path.Combine(Directory.GetCurrentDirectory(), "..", "Temp", "MainMenuPreview");
            outDir = Path.GetFullPath(outDir);
            Directory.CreateDirectory(outDir);

            var physCam = GameObject.Find("SceneSetup/Physical Camera")?.GetComponent<Camera>();
            var mainVc = GameObject.Find("PlayerManager/PlayerFollowCamera")?.GetComponent<CinemachineVirtualCamera>();
            var playVc = GameObject.Find("PLAY CAMERA")?.GetComponent<CinemachineVirtualCamera>();
            var setVc = FindByPathIncludingInactive("settings camera")?.GetComponent<CinemachineVirtualCamera>();

            if (physCam == null || mainVc == null || playVc == null || setVc == null)
                return "{\"status\":\"error\",\"error\":\"Kamera Main Menu tidak lengkap untuk preview render.\"}";

            Vector3 origPos = physCam.transform.position;
            Quaternion origRot = physCam.transform.rotation;
            float origFov = physCam.fieldOfView;
            var brain = physCam.GetComponent<CinemachineBrain>();
            bool origBrain = brain != null && brain.enabled;
            if (brain != null) brain.enabled = false;

            var files = new List<string>();
            try
            {
                RenderCamPose(physCam, mainVc.transform.position, mainVc.transform.rotation, mainVc.m_Lens.FieldOfView, Path.Combine(outDir, "01_MainMenu.png"), files);
                RenderCamPose(physCam, playVc.transform.position, playVc.transform.rotation, playVc.m_Lens.FieldOfView, Path.Combine(outDir, "02_PlayMenu.png"), files);
                RenderCamPose(physCam, setVc.transform.position, setVc.transform.rotation, setVc.m_Lens.FieldOfView, Path.Combine(outDir, "03_SettingsMenu.png"), files);
            }
            finally
            {
                physCam.transform.position = origPos;
                physCam.transform.rotation = origRot;
                physCam.fieldOfView = origFov;
                if (brain != null) brain.enabled = origBrain;
            }

            return BuildActionsJson("ok", outDir, files);
        }

        private static void RenderCamPose(Camera cam, Vector3 pos, Quaternion rot, float fov, string filePath, List<string> outFiles)
        {
            cam.transform.position = pos;
            cam.transform.rotation = rot;
            cam.fieldOfView = fov;

            var rt = new RenderTexture(1280, 720, 24);
            var prevTarget = cam.targetTexture;
            var prevActive = RenderTexture.active;
            try
            {
                cam.targetTexture = rt;
                cam.Render();
                RenderTexture.active = rt;
                var tex = new Texture2D(1280, 720, TextureFormat.RGB24, false);
                tex.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0);
                tex.Apply();
                File.WriteAllBytes(filePath, tex.EncodeToPNG());
                UnityEngine.Object.DestroyImmediate(tex);
                outFiles.Add(filePath);
            }
            finally
            {
                cam.targetTexture = prevTarget;
                RenderTexture.active = prevActive;
                UnityEngine.Object.DestroyImmediate(rt);
            }
        }

        public static string VerifyMainMenuSetup()
        {
            var sb = new StringBuilder();
            var scene = SceneManager.GetActiveScene();
            sb.Append($"{{\"status\":\"ok\",\"scene\":\"{Esc(scene.path)}\",\"isDirty\":{scene.isDirty.ToString().ToLower()},");

            var dir = UnityEngine.Object.FindFirstObjectByType<MainMenuDirector>(FindObjectsInactive.Include);
            var setCtrl = UnityEngine.Object.FindFirstObjectByType<MainMenuSettingsController>(FindObjectsInactive.Include);
            var am = UnityEngine.Object.FindFirstObjectByType<AudioManager>(FindObjectsInactive.Include);
            var starter = UnityEngine.Object.FindFirstObjectByType<SceneBGMStarter>(FindObjectsInactive.Include);
            var fader = UnityEngine.Object.FindFirstObjectByType<ScreenFader>(FindObjectsInactive.Include);

            bool hasAllDirRefs = false;
            if (dir != null)
            {
                var dso = new SerializedObject(dir);
                hasAllDirRefs =
                    dso.FindProperty("physicalCamera").objectReferenceValue != null &&
                    dso.FindProperty("mainMenuCamera").objectReferenceValue != null &&
                    dso.FindProperty("playCamera").objectReferenceValue != null &&
                    dso.FindProperty("settingsCamera").objectReferenceValue != null &&
                    dso.FindProperty("buttonPlay").objectReferenceValue != null &&
                    dso.FindProperty("buttonSettings").objectReferenceValue != null &&
                    dso.FindProperty("buttonQuit").objectReferenceValue != null &&
                    dso.FindProperty("buttonNewGame").objectReferenceValue != null &&
                    dso.FindProperty("buttonContinue").objectReferenceValue != null &&
                    dso.FindProperty("buttonLoadGame").objectReferenceValue != null &&
                    dso.FindProperty("buttonPlayBack").objectReferenceValue != null &&
                    dso.FindProperty("doorPivot").objectReferenceValue != null;
            }

            bool hasAllSetRefs = false;
            if (setCtrl != null)
            {
                var sso = new SerializedObject(setCtrl);
                hasAllSetRefs =
                    sso.FindProperty("motionBlurDropdown").objectReferenceValue != null &&
                    sso.FindProperty("screenModeDropdown").objectReferenceValue != null &&
                    sso.FindProperty("sensitivitySlider").objectReferenceValue != null &&
                    sso.FindProperty("sensitivityInputField").objectReferenceValue != null &&
                    sso.FindProperty("masterVolumeSlider").objectReferenceValue != null &&
                    sso.FindProperty("bgmVolumeSlider").objectReferenceValue != null &&
                    sso.FindProperty("sfxVolumeSlider").objectReferenceValue != null &&
                    sso.FindProperty("backButton").objectReferenceValue != null;
            }

            sb.Append($"\"director\":{(dir != null).ToString().ToLower()},\"dirAllRefs\":{hasAllDirRefs.ToString().ToLower()},");
            sb.Append($"\"settingsCtrl\":{(setCtrl != null).ToString().ToLower()},\"setAllRefs\":{hasAllSetRefs.ToString().ToLower()},");
            sb.Append($"\"audioManager\":{(am != null).ToString().ToLower()},\"bgmStarter\":{(starter != null).ToString().ToLower()},");
            sb.Append($"\"screenFader\":{(fader != null).ToString().ToLower()},");
            sb.Append($"\"cutsceneFileExists\":{File.Exists(CutsceneScenePath).ToString().ToLower()},");

            sb.Append("\"buildOrder\":[");
            for (int i = 0; i < Mathf.Min(5, EditorBuildSettings.scenes.Length); i++)
            {
                if (i > 0) sb.Append(",");
                sb.Append($"\"{Esc(EditorBuildSettings.scenes[i].path)}\"");
            }
            sb.Append("]}");
            return sb.ToString();
        }

        public static string InspectMainMenu()
        {
            var scene = SceneManager.GetActiveScene();
            var sb = new StringBuilder();
            sb.Append("{");
            sb.Append($"\"scene\":\"{Esc(scene.path)}\",\"isDirty\":{scene.isDirty.ToString().ToLower()},");

            sb.Append("\"buildSettings\":[");
            for (int i = 0; i < EditorBuildSettings.scenes.Length; i++)
            {
                if (i > 0) sb.Append(",");
                var bs = EditorBuildSettings.scenes[i];
                sb.Append($"{{\"idx\":{i},\"enabled\":{bs.enabled.ToString().ToLower()},\"path\":\"{Esc(bs.path)}\"}}");
            }
            sb.Append("],");

            sb.Append("\"cameras\":[");
            bool firstCam = true;
            foreach (var cam in UnityEngine.Object.FindObjectsByType<Camera>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (!firstCam) sb.Append(",");
                firstCam = false;
                var brain = cam.GetComponent<CinemachineBrain>();
                sb.Append($"{{\"path\":\"{Esc(GetPath(cam.transform))}\",\"act\":{cam.gameObject.activeInHierarchy.ToString().ToLower()},\"tag\":\"{Esc(cam.tag)}\",\"pos\":{Vec(cam.transform.position)},\"fwd\":{Vec(cam.transform.forward)},\"fov\":{F(cam.fieldOfView)},\"brain\":{(brain != null).ToString().ToLower()}}}");
            }
            sb.Append("],");

            sb.Append("\"vcams\":[");
            bool firstVc = true;
            foreach (var vc in UnityEngine.Object.FindObjectsByType<CinemachineVirtualCameraBase>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (!firstVc) sb.Append(",");
                firstVc = false;
                float fov = -1f;
                if (vc is CinemachineVirtualCamera cvc) fov = cvc.m_Lens.FieldOfView;
                sb.Append($"{{\"path\":\"{Esc(GetPath(vc.transform))}\",\"act\":{vc.gameObject.activeInHierarchy.ToString().ToLower()},\"prio\":{vc.Priority},\"pos\":{Vec(vc.transform.position)},\"fwd\":{Vec(vc.transform.forward)},\"fov\":{F(fov)}}}");
            }
            sb.Append("]}");
            return sb.ToString();
        }

        private static string BuildActionsJson(string status, string target, List<string> actions)
        {
            var sb = new StringBuilder();
            sb.Append($"{{\"status\":\"{Esc(status)}\",\"target\":\"{Esc(target)}\",\"actions\":[");
            for (int i = 0; i < actions.Count; i++)
            {
                if (i > 0) sb.Append(",");
                sb.Append($"\"{Esc(actions[i])}\"");
            }
            sb.Append("]}");
            return sb.ToString();
        }

        private static string GetPath(Transform t)
        {
            var p = new List<string>();
            while (t != null) { p.Add(t.name); t = t.parent; }
            p.Reverse();
            return string.Join("/", p);
        }

        private static string F(float v) => v.ToString("0.###", CultureInfo.InvariantCulture);
        private static string Vec(Vector3 v) => $"[{F(v.x)},{F(v.y)},{F(v.z)}]";
        private static string Esc(string s) => string.IsNullOrEmpty(s) ? "" : s.Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\n", "\\n").Replace("\r", "");
    }
}
