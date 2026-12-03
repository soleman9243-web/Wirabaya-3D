using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using Cinemachine;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace Wirabaya.UI
{
    /// <summary>
    /// Mengatur alur Main Menu 3D (Landing <-> Play <-> Settings), audio Gamelan,
    /// Save/Continue/Load, serta sekuens Mulai: Pintu terbuka -> Kamera Zoom In -> Fade Out -> Cutscene Asal Usul Wirabaya.
    /// </summary>
    public class MainMenuDirector : MonoBehaviour
    {
        public enum MenuState { Main, Play, Settings, Starting }

        [Header("Cameras & Brain")]
        [SerializeField] private Camera physicalCamera;
        [SerializeField] private CinemachineVirtualCamera mainMenuCamera;
        [SerializeField] private CinemachineVirtualCamera playCamera;
        [SerializeField] private CinemachineVirtualCamera settingsCamera;
        [SerializeField] private float defaultBlendTime = 1.05f;

        [Header("World Space Canvases")]
        [SerializeField] private CanvasGroup mainMenuCanvasGroup;
        [SerializeField] private CanvasGroup playCanvasGroup;
        [SerializeField] private CanvasGroup settingsCanvasGroup;

        [Header("Main Menu Buttons")]
        [SerializeField] private UnityEngine.UI.Button buttonPlay;
        [SerializeField] private UnityEngine.UI.Button buttonSettings;
        [SerializeField] private UnityEngine.UI.Button buttonQuit;

        [Header("Play Submenu Buttons")]
        [SerializeField] private UnityEngine.UI.Button buttonNewGame;
        [SerializeField] private UnityEngine.UI.Button buttonContinue;
        [SerializeField] private UnityEngine.UI.Button buttonLoadGame;
        [SerializeField] private UnityEngine.UI.Button buttonPlayBack;

        [Header("Settings Controller")]
        [SerializeField] private MainMenuSettingsController settingsController;

        [Header("Start Sequence (Door Open -> Zoom In -> Fade -> Cutscene)")]
        [SerializeField] private Transform doorPivot;
        [SerializeField] private float doorOpenAngle = 98f;
        [SerializeField] private float doorOpenDuration = 0.85f;
        [SerializeField] private float zoomDelayAfterDoorStart = 0.22f;
        [SerializeField] private float cameraZoomDuration = 1.05f;
        [SerializeField] private float cameraZoomForwardDistance = 2.05f;
        [SerializeField] private float cameraZoomTargetFov = 34f;
        [SerializeField] private float fadeOutStartDelay = 0.42f;
        [SerializeField] private float fadeOutDuration = 0.72f;
        [SerializeField] private string cutsceneSceneName = "CutsceneWirabaya";

        [Header("Backsound & SFX")]
        [SerializeField] private string gamelanBgmName = "BGM_1";
        [SerializeField] private AudioClip clickClip;
        [SerializeField] private AudioClip doorOpenClip;

        [Header("Overlay UI (Notice & Load Slot Modal)")]
        [SerializeField] private TextMeshProUGUI noticeText;
        [SerializeField] private CanvasGroup noticeCanvasGroup;
        [SerializeField] private GameObject loadModalRoot;
        [SerializeField] private Transform loadListContainer;
        [SerializeField] private UnityEngine.UI.Button loadModalCloseButton;

        private MenuState currentState = MenuState.Main;
        private Quaternion doorClosedRot;
        private Vector3 playCamOriginalPos;
        private float playCamOriginalFov = 60f;
        private AudioSource sfxSource;
        private Coroutine noticeCoroutine;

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

            if (doorPivot != null) doorClosedRot = doorPivot.localRotation;
            if (playCamera != null)
            {
                playCamOriginalPos = playCamera.transform.position;
                playCamOriginalFov = playCamera.m_Lens.FieldOfView;
            }

            ConfigureCameraBrain();
            BindCanvasCameras();
            BindButtons();
            if (loadModalRoot != null) loadModalRoot.SetActive(false);
            if (noticeCanvasGroup != null) noticeCanvasGroup.alpha = 0f;
        }

        private void Start()
        {
            EnsureGamelanPlaying();
            SetMenuState(MenuState.Main, immediate: true);
        }

        private void Update()
        {
            if (Cursor.lockState != CursorLockMode.None) Cursor.lockState = CursorLockMode.None;
            if (!Cursor.visible) Cursor.visible = true;

            if (WasBackPressedThisFrame())
            {
                if (loadModalRoot != null && loadModalRoot.activeSelf)
                {
                    CloseLoadModal();
                    return;
                }

                if (currentState == MenuState.Play || currentState == MenuState.Settings)
                {
                    PlayClickSfx();
                    SetMenuState(MenuState.Main);
                }
            }
        }

        private void ConfigureCameraBrain()
        {
            if (physicalCamera == null) physicalCamera = Camera.main;
            if (physicalCamera != null)
            {
                var brain = physicalCamera.GetComponent<CinemachineBrain>();
                if (brain != null)
                {
                    brain.m_DefaultBlend.m_Style = CinemachineBlendDefinition.Style.EaseInOut;
                    brain.m_DefaultBlend.m_Time = defaultBlendTime;
                }
            }

            if (mainMenuCamera != null) mainMenuCamera.gameObject.SetActive(true);
            if (playCamera != null) playCamera.gameObject.SetActive(true);
            if (settingsCamera != null) settingsCamera.gameObject.SetActive(true);
        }

        private void BindCanvasCameras()
        {
            Camera cam = physicalCamera != null ? physicalCamera : Camera.main;
            AssignWorldCamera(mainMenuCanvasGroup, cam);
            AssignWorldCamera(playCanvasGroup, cam);
            AssignWorldCamera(settingsCanvasGroup, cam);
            if (settingsController != null) settingsController.SetCanvasCamera(cam);
        }

        private static void AssignWorldCamera(CanvasGroup cg, Camera cam)
        {
            if (cg == null || cam == null) return;
            var c = cg.GetComponent<Canvas>();
            if (c != null) c.worldCamera = cam;
        }

        private void BindButtons()
        {
            BindButton(buttonPlay, () => { PlayClickSfx(); SetMenuState(MenuState.Play); });
            BindButton(buttonSettings, () =>
            {
                PlayClickSfx();
                if (settingsController != null) settingsController.RefreshFromPrefs();
                SetMenuState(MenuState.Settings);
            });
            BindButton(buttonQuit, OnQuitClicked);

            BindButton(buttonNewGame, OnNewGameClicked);
            BindButton(buttonContinue, OnContinueClicked);
            BindButton(buttonLoadGame, OnLoadGameClicked);
            BindButton(buttonPlayBack, () => { PlayClickSfx(); SetMenuState(MenuState.Main); });
            BindButton(loadModalCloseButton, CloseLoadModal);

            if (settingsController != null)
            {
                settingsController.OnBackRequested = () => SetMenuState(MenuState.Main);
            }
        }

        private static void BindButton(UnityEngine.UI.Button btn, UnityEngine.Events.UnityAction action)
        {
            if (btn == null) return;
            btn.onClick.RemoveListener(action);
            btn.onClick.AddListener(action);
        }

        public void SetMenuState(MenuState newState, bool immediate = false)
        {
            currentState = newState;

            if (settingsController != null && newState != MenuState.Settings)
            {
                settingsController.CloseAllDropdowns();
            }
            if (newState != MenuState.Play && loadModalRoot != null)
            {
                loadModalRoot.SetActive(false);
            }

            // Priority Cinemachine deterministik: kamera aktif = 30, sisanya = 10
            if (mainMenuCamera != null) mainMenuCamera.Priority = (newState == MenuState.Main) ? 30 : 10;
            if (playCamera != null) playCamera.Priority = (newState == MenuState.Play || newState == MenuState.Starting) ? 30 : 10;
            if (settingsCamera != null) settingsCamera.Priority = (newState == MenuState.Settings) ? 30 : 10;

            SetGroupInteractable(mainMenuCanvasGroup, newState == MenuState.Main, visible: true);
            SetGroupInteractable(playCanvasGroup, newState == MenuState.Play, visible: newState != MenuState.Starting);
            SetGroupInteractable(settingsCanvasGroup, newState == MenuState.Settings, visible: true);
        }

        private static void SetGroupInteractable(CanvasGroup cg, bool interactable, bool visible)
        {
            if (cg == null) return;
            cg.interactable = interactable;
            cg.blocksRaycasts = interactable;
            cg.alpha = visible ? 1f : 0f;
        }

        private void EnsureGamelanPlaying()
        {
            var am = AudioManager.Instance;
            if (am == null) return;

            float bgmVol = PlayerPrefs.GetFloat("Setting_BGMVol", 0.35f);
            float sfxVol = PlayerPrefs.GetFloat("Setting_SFXVol", 1f);
            float masterVol = PlayerPrefs.GetFloat("Setting_MasterVol", 1f);
            AudioListener.volume = masterVol;
            am.SetBGMVolume(bgmVol);
            am.SetSFXVolume(sfxVol);
            am.PlayBGM(gamelanBgmName);
        }

        private void OnNewGameClicked()
        {
            if (currentState == MenuState.Starting) return;
            StoryFlowState.ResetRunFlags();
            PlayClickSfx();
            StartCoroutine(BeginJourneySequenceRoutine());
        }

        private IEnumerator BeginJourneySequenceRoutine()
        {
            currentState = MenuState.Starting;
            SetGroupInteractable(mainMenuCanvasGroup, false, true);
            SetGroupInteractable(playCanvasGroup, false, true);
            SetGroupInteractable(settingsCanvasGroup, false, true);

            // Fade UI play canvas halus sebelum pintu terbuka penuh
            StartCoroutine(FadeCanvasGroupOut(playCanvasGroup, 0.28f));

            // 1. Putar SFX & buka pintu rumah menuju arah berlawanan kamera (selalu ke dalam)
            if (doorOpenClip != null && sfxSource != null)
            {
                float sfxVol = PlayerPrefs.GetFloat("Setting_SFXVol", 1f);
                sfxSource.PlayOneShot(doorOpenClip, Mathf.Clamp01(sfxVol) * 0.85f);
            }

            if (doorPivot != null)
            {
                float chosenAngle = ChooseInwardDoorAngle();
                Quaternion openRot = doorClosedRot * Quaternion.Euler(0f, chosenAngle, 0f);
                StartCoroutine(SwingDoorRoutine(doorClosedRot, openRot, doorOpenDuration));
            }

            yield return new WaitForSeconds(zoomDelayAfterDoorStart);

            // 2. Kamera zoom in menembus pintu terbuka sambil layar mulai fade ke hitam
            Vector3 startPos = playCamera != null ? playCamera.transform.position : Vector3.zero;
            Vector3 fwd = playCamera != null ? playCamera.transform.forward : Vector3.forward;
            Vector3 doorCenter = GetDoorWorldCenter(startPos + fwd * 1.5f);
            Vector3 targetPos = new Vector3(doorCenter.x, startPos.y - 0.08f, doorCenter.z) + fwd * (cameraZoomForwardDistance - 1.15f);
            float startFov = playCamOriginalFov;

            bool fadeStarted = false;
            var fader = ScreenFader.Instance ?? FindFirstObjectByType<ScreenFader>(FindObjectsInactive.Include);
            Coroutine fadeCoroutine = null;

            float elapsed = 0f;
            float dur = Mathf.Max(0.2f, cameraZoomDuration);
            while (elapsed < dur)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / dur);
                float smooth = t * t * (3f - 2f * t);

                if (playCamera != null)
                {
                    playCamera.transform.position = Vector3.Lerp(startPos, targetPos, smooth);
                    playCamera.m_Lens.FieldOfView = Mathf.Lerp(startFov, cameraZoomTargetFov, smooth);
                }

                if (!fadeStarted && elapsed >= fadeOutStartDelay && fader != null)
                {
                    fadeStarted = true;
                    fadeCoroutine = StartCoroutine(fader.FadeOut(fadeOutDuration));
                }

                yield return null;
            }

            if (!fadeStarted && fader != null)
            {
                yield return StartCoroutine(fader.FadeOut(fadeOutDuration));
            }
            else if (fadeCoroutine != null)
            {
                // Tunggu sisa durasi fade bila belum selesai
                float remainingFade = Mathf.Max(0f, (fadeOutStartDelay + fadeOutDuration) - dur);
                if (remainingFade > 0f) yield return new WaitForSeconds(remainingFade);
            }

            // 3. Masuk ke Cutscene Asal Usul Wirabaya (tanpa double fade dari GameSceneManager)
            AsyncOperation loadOp = SceneManager.LoadSceneAsync(cutsceneSceneName);
            if (loadOp != null)
            {
                while (!loadOp.isDone) yield return null;
            }
            else
            {
                Debug.LogError($"[MainMenuDirector] Scene '{cutsceneSceneName}' gagal dimuat! Pastikan terdaftar di Build Settings.");
            }
        }

        private float ChooseInwardDoorAngle()
        {
            if (doorPivot == null || playCamera == null) return doorOpenAngle;
            Vector3 centerOffset = Vector3.right * 0.44f;
            var mr = doorPivot.GetComponent<MeshRenderer>();
            if (mr != null) centerOffset = doorPivot.InverseTransformPoint(mr.bounds.center);

            Vector3 camFwd = playCamera.transform.forward;
            Quaternion qPos = doorPivot.parent != null ? doorPivot.parent.rotation * (doorClosedRot * Quaternion.Euler(0f, doorOpenAngle, 0f)) : (doorClosedRot * Quaternion.Euler(0f, doorOpenAngle, 0f));
            Quaternion qNeg = doorPivot.parent != null ? doorPivot.parent.rotation * (doorClosedRot * Quaternion.Euler(0f, -doorOpenAngle, 0f)) : (doorClosedRot * Quaternion.Euler(0f, -doorOpenAngle, 0f));

            Vector3 cPos = doorPivot.position + qPos * centerOffset - doorPivot.position;
            Vector3 cNeg = doorPivot.position + qNeg * centerOffset - doorPivot.position;
            return Vector3.Dot(cPos, camFwd) >= Vector3.Dot(cNeg, camFwd) ? doorOpenAngle : -doorOpenAngle;
        }

        private Vector3 GetDoorWorldCenter(Vector3 fallback)
        {
            if (doorPivot == null) return fallback;
            var mr = doorPivot.GetComponent<MeshRenderer>();
            return mr != null ? mr.bounds.center : doorPivot.position;
        }

        private IEnumerator SwingDoorRoutine(Quaternion from, Quaternion to, float duration)
        {
            float elapsed = 0f;
            float dur = Mathf.Max(0.1f, duration);
            while (elapsed < dur && doorPivot != null)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / dur);
                float smooth = 1f - Mathf.Pow(1f - t, 3f);
                doorPivot.localRotation = Quaternion.Slerp(from, to, smooth);
                yield return null;
            }
            if (doorPivot != null) doorPivot.localRotation = to;
        }

        private static IEnumerator FadeCanvasGroupOut(CanvasGroup cg, float duration)
        {
            if (cg == null) yield break;
            float start = cg.alpha;
            float t = 0f;
            while (t < duration)
            {
                t += Time.deltaTime;
                cg.alpha = Mathf.Lerp(start, 0f, Mathf.Clamp01(t / duration));
                yield return null;
            }
            cg.alpha = 0f;
        }

        private void OnContinueClicked()
        {
            PlayClickSfx();
            string[] files = SaveFileHandler.GetAllSaveFiles();
            if (files == null || files.Length == 0)
            {
                ShowNotice("Belum ada data permainan tersimpan. Pilih 'New Game' untuk memulai.");
                return;
            }

            string latestFile = FindLatestSaveFile(files);
            if (string.IsNullOrEmpty(latestFile))
            {
                ShowNotice("Data tersimpan tidak valid.");
                return;
            }

            EnsureSaveManagerAndLoad(latestFile);
        }

        private void OnLoadGameClicked()
        {
            PlayClickSfx();
            string[] files = SaveFileHandler.GetAllSaveFiles();
            if (files == null || files.Length == 0)
            {
                ShowNotice("Belum ada file save tersimpan.");
                return;
            }

            if (loadModalRoot == null || loadListContainer == null)
            {
                EnsureSaveManagerAndLoad(FindLatestSaveFile(files));
                return;
            }

            PopulateLoadSlots(files);
            loadModalRoot.SetActive(true);
        }

        private void CloseLoadModal()
        {
            PlayClickSfx();
            if (loadModalRoot != null) loadModalRoot.SetActive(false);
        }

        private void PopulateLoadSlots(string[] files)
        {
            for (int i = loadListContainer.childCount - 1; i >= 0; i--)
            {
                Destroy(loadListContainer.GetChild(i).gameObject);
            }

            var font = noticeText != null ? noticeText.font : TMP_Settings.defaultFontAsset;
            Array.Sort(files, (a, b) =>
            {
                string pa = Path.Combine(SaveFileHandler.GetSaveDirectory(), a);
                string pb = Path.Combine(SaveFileHandler.GetSaveDirectory(), b);
                return File.GetLastWriteTimeUtc(pb).CompareTo(File.GetLastWriteTimeUtc(pa));
            });

            foreach (string fileName in files)
            {
                SaveData data = SaveFileHandler.Load(fileName);
                string label = data != null
                    ? $"{data.chapterTitle} ({data.sceneName})  •  {data.timestamp}"
                    : fileName;

                var itemGo = new GameObject($"Slot_{fileName}");
                itemGo.transform.SetParent(loadListContainer, false);
                var rt = itemGo.AddComponent<RectTransform>();
                rt.sizeDelta = new Vector2(560f, 52f);

                var img = itemGo.AddComponent<UnityEngine.UI.Image>();
                img.color = new Color(0.14f, 0.11f, 0.08f, 0.92f);

                var btn = itemGo.AddComponent<UnityEngine.UI.Button>();
                var colors = btn.colors;
                colors.highlightedColor = new Color(0.32f, 0.24f, 0.12f, 1f);
                colors.pressedColor = new Color(0.45f, 0.34f, 0.15f, 1f);
                btn.colors = colors;

                string captured = fileName;
                btn.onClick.AddListener(() =>
                {
                    PlayClickSfx();
                    CloseLoadModal();
                    EnsureSaveManagerAndLoad(captured);
                });

                var txtGo = new GameObject("Label");
                txtGo.transform.SetParent(itemGo.transform, false);
                var trt = txtGo.AddComponent<RectTransform>();
                trt.anchorMin = Vector2.zero;
                trt.anchorMax = Vector2.one;
                trt.offsetMin = new Vector2(18f, 4f);
                trt.offsetMax = new Vector2(-18f, -4f);

                var tmp = txtGo.AddComponent<TextMeshProUGUI>();
                if (font != null) tmp.font = font;
                tmp.fontSize = 20;
                tmp.color = new Color(0.95f, 0.89f, 0.72f, 1f);
                tmp.alignment = TextAlignmentOptions.MidlineLeft;
                tmp.raycastTarget = false;
                tmp.text = label;
            }
        }

        private string FindLatestSaveFile(string[] files)
        {
            string latest = null;
            DateTime bestTime = DateTime.MinValue;
            string dir = SaveFileHandler.GetSaveDirectory();
            foreach (var f in files)
            {
                string full = Path.Combine(dir, f);
                DateTime t = File.Exists(full) ? File.GetLastWriteTimeUtc(full) : DateTime.MinValue;
                if (t >= bestTime)
                {
                    bestTime = t;
                    latest = f;
                }
            }
            return latest;
        }

        private void EnsureSaveManagerAndLoad(string fileName)
        {
            StartCoroutine(FadeAndLoadSaveRoutine(fileName));
        }

        private IEnumerator FadeAndLoadSaveRoutine(string fileName)
        {
            currentState = MenuState.Starting;
            var fader = ScreenFader.Instance ?? FindFirstObjectByType<ScreenFader>(FindObjectsInactive.Include);
            if (fader != null) yield return StartCoroutine(fader.FadeOut(0.55f));

            var sm = SaveManager.Instance ?? FindFirstObjectByType<SaveManager>(FindObjectsInactive.Include);
            if (sm == null)
            {
                var smGo = new GameObject("SaveManager");
                sm = smGo.AddComponent<SaveManager>();
            }
            sm.LoadGame(fileName);
        }

        private void OnQuitClicked()
        {
            PlayClickSfx();
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        private void ShowNotice(string msg)
        {
            if (noticeText == null || noticeCanvasGroup == null) return;
            noticeText.text = msg;
            if (noticeCoroutine != null) StopCoroutine(noticeCoroutine);
            noticeCoroutine = StartCoroutine(ShowNoticeRoutine());
        }

        private IEnumerator ShowNoticeRoutine()
        {
            noticeCanvasGroup.alpha = 1f;
            yield return new WaitForSeconds(2.4f);
            float t = 0f;
            while (t < 0.5f)
            {
                t += Time.deltaTime;
                noticeCanvasGroup.alpha = Mathf.Lerp(1f, 0f, t / 0.5f);
                yield return null;
            }
            noticeCanvasGroup.alpha = 0f;
        }

        private void PlayClickSfx()
        {
            if (clickClip == null || sfxSource == null) return;
            float sfxVol = PlayerPrefs.GetFloat("Setting_SFXVol", 1f);
            sfxSource.PlayOneShot(clickClip, Mathf.Clamp01(sfxVol) * 0.7f);
        }

        private static bool WasBackPressedThisFrame()
        {
#if ENABLE_INPUT_SYSTEM
            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame) return true;
#endif
            return Input.GetKeyDown(KeyCode.Escape);
        }
    }
}
