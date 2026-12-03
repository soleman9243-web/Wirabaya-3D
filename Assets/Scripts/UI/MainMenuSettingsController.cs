using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace Wirabaya.UI
{
    /// <summary>
    /// Pengontrol Settings di World Space Canvas Main Menu.
    /// Berbagi PlayerPrefs dan state global yang sama persis dengan SettingsMenuController di scene Alur/Tutorial
    /// tanpa menghentikan Time.timeScale atau AudioListener.pause agar animasi kamera & BGM Gamelan tetap berjalan.
    /// </summary>
    public class MainMenuSettingsController : MonoBehaviour
    {
        [Header("Controls & Screen")]
        [SerializeField] private TMP_Dropdown motionBlurDropdown;
        [SerializeField] private TMP_Dropdown screenModeDropdown;
        [SerializeField] private UnityEngine.UI.Slider sensitivitySlider;
        [SerializeField] private TMP_InputField sensitivityInputField;

        [Header("Audio")]
        [SerializeField] private UnityEngine.UI.Slider masterVolumeSlider;
        [SerializeField] private UnityEngine.UI.Slider bgmVolumeSlider;
        [SerializeField] private UnityEngine.UI.Slider sfxVolumeSlider;

        [Header("Percentage Texts (Auto-Created if Null)")]
        [SerializeField] private TextMeshProUGUI masterPercentText;
        [SerializeField] private TextMeshProUGUI bgmPercentText;
        [SerializeField] private TextMeshProUGUI sfxPercentText;

        [Header("Navigation")]
        [SerializeField] private UnityEngine.UI.Button backButton;

        [Header("SFX")]
        [SerializeField] private AudioClip clickClip;

        // PlayerPrefs keys identical to SettingsMenuController
        private const string KEY_MASTER_VOL = "Setting_MasterVol";
        private const string KEY_BGM_VOL = "Setting_BGMVol";
        private const string KEY_SFX_VOL = "Setting_SFXVol";
        private const string KEY_SENSITIVITY = "Setting_Sensitivity";
        private const string KEY_SCREEN_MODE = "Setting_ScreenMode";
        private const string KEY_MOTION_BLUR = "Setting_MotionBlur";

        private bool isUpdatingSensitivityUI;
        private AudioSource localAudioSource;
        private Canvas selfCanvas;

        public System.Action OnBackRequested;

        private void Awake()
        {
            selfCanvas = GetComponent<Canvas>();
            localAudioSource = GetComponent<AudioSource>();
            if (localAudioSource == null)
            {
                localAudioSource = gameObject.AddComponent<AudioSource>();
                localAudioSource.playOnAwake = false;
                localAudioSource.spatialBlend = 0f;
            }

            SetupDropdownOptions();
            ConfigureDropdownTemplates();
            EnsurePercentTexts();
            LoadSavedSettings();
        }

        private void Start()
        {
            BindListeners();
            // Pastikan AudioManager yang baru lahir dari Main Menu langsung sinkron dengan BGM/SFX PlayerPrefs
            ApplyAudioVolumesFromPrefs();
        }

        private void Update()
        {
            if (!IsCanvasInteractable()) return;

            if (IsAnyDropdownOpen())
            {
                EnforceDropdownSorting(screenModeDropdown);
                EnforceDropdownSorting(motionBlurDropdown);
                if (WasLeftMousePressedThisFrame() && IsClickOutsideDropdowns())
                {
                    CloseAllDropdowns();
                }
            }
        }

        public void SetCanvasCamera(Camera cam)
        {
            if (selfCanvas == null) selfCanvas = GetComponent<Canvas>();
            if (selfCanvas != null && cam != null)
            {
                selfCanvas.worldCamera = cam;
            }
        }

        public void RefreshFromPrefs()
        {
            LoadSavedSettings();
        }

        public void CloseAllDropdowns()
        {
            if (screenModeDropdown != null) screenModeDropdown.Hide();
            if (motionBlurDropdown != null) motionBlurDropdown.Hide();
        }

        private void BindListeners()
        {
            if (masterVolumeSlider != null)
            {
                masterVolumeSlider.minValue = 0f;
                masterVolumeSlider.maxValue = 1f;
                masterVolumeSlider.onValueChanged.RemoveListener(SetMasterVolume);
                masterVolumeSlider.onValueChanged.AddListener(SetMasterVolume);
            }

            if (bgmVolumeSlider != null)
            {
                bgmVolumeSlider.minValue = 0f;
                bgmVolumeSlider.maxValue = 1f;
                bgmVolumeSlider.onValueChanged.RemoveListener(SetBGMVolume);
                bgmVolumeSlider.onValueChanged.AddListener(SetBGMVolume);
            }

            if (sfxVolumeSlider != null)
            {
                sfxVolumeSlider.minValue = 0f;
                sfxVolumeSlider.maxValue = 1f;
                sfxVolumeSlider.onValueChanged.RemoveListener(SetSFXVolume);
                sfxVolumeSlider.onValueChanged.AddListener(SetSFXVolume);
            }

            if (sensitivitySlider != null)
            {
                sensitivitySlider.minValue = 1f;
                sensitivitySlider.maxValue = 100f;
                sensitivitySlider.wholeNumbers = true;
                sensitivitySlider.onValueChanged.RemoveListener(OnSensitivitySliderChanged);
                sensitivitySlider.onValueChanged.AddListener(OnSensitivitySliderChanged);
            }

            if (sensitivityInputField != null)
            {
                sensitivityInputField.onEndEdit.RemoveListener(OnSensitivityInputEndEdit);
                sensitivityInputField.onEndEdit.AddListener(OnSensitivityInputEndEdit);
            }

            if (screenModeDropdown != null)
            {
                screenModeDropdown.onValueChanged.RemoveListener(SetScreenMode);
                screenModeDropdown.onValueChanged.AddListener(SetScreenMode);
            }

            if (motionBlurDropdown != null)
            {
                motionBlurDropdown.onValueChanged.RemoveListener(SetMotionBlurQuality);
                motionBlurDropdown.onValueChanged.AddListener(SetMotionBlurQuality);
            }

            if (backButton != null)
            {
                backButton.onClick.RemoveListener(HandleBackClicked);
                backButton.onClick.AddListener(HandleBackClicked);
            }
        }

        private void HandleBackClicked()
        {
            PlayClickSound();
            CloseAllDropdowns();
            OnBackRequested?.Invoke();
        }

        private void SetupDropdownOptions()
        {
            if (screenModeDropdown != null)
            {
                screenModeDropdown.ClearOptions();
                screenModeDropdown.AddOptions(new List<string> { "Fullscreen", "Borderless Window", "Windowed" });
                screenModeDropdown.RefreshShownValue();
            }

            if (motionBlurDropdown != null)
            {
                motionBlurDropdown.ClearOptions();
                motionBlurDropdown.AddOptions(new List<string> { "Off", "Low", "Medium", "High" });
                motionBlurDropdown.RefreshShownValue();
            }
        }

        private void ConfigureDropdownTemplates()
        {
            ConfigureSingleDropdown(screenModeDropdown);
            ConfigureSingleDropdown(motionBlurDropdown);
        }

        private void ConfigureSingleDropdown(TMP_Dropdown dropdown)
        {
            if (dropdown == null) return;

            if (dropdown.template != null)
            {
                Canvas tc = dropdown.template.GetComponent<Canvas>();
                if (tc == null) tc = dropdown.template.gameObject.AddComponent<Canvas>();
                tc.overrideSorting = true;
                tc.sortingOrder = 32000;
                if (dropdown.template.GetComponent<UnityEngine.UI.GraphicRaycaster>() == null)
                {
                    dropdown.template.gameObject.AddComponent<UnityEngine.UI.GraphicRaycaster>();
                }
            }

            EventTrigger trigger = dropdown.GetComponent<EventTrigger>();
            if (trigger == null) trigger = dropdown.gameObject.AddComponent<EventTrigger>();
            var entry = new EventTrigger.Entry { eventID = EventTriggerType.PointerDown };
            entry.callback.AddListener(_ =>
            {
                PlayClickSound();
                if (dropdown == screenModeDropdown && motionBlurDropdown != null) motionBlurDropdown.Hide();
                if (dropdown == motionBlurDropdown && screenModeDropdown != null) screenModeDropdown.Hide();
                EnforceDropdownSorting(dropdown);
            });
            trigger.triggers.Add(entry);
        }

        private void EnforceDropdownSorting(TMP_Dropdown dropdown)
        {
            if (dropdown == null) return;
            Transform list = dropdown.transform.Find("Dropdown List");
            if (list == null && dropdown.transform.parent != null) list = dropdown.transform.parent.Find("Dropdown List");
            if (list == null) return;
            Canvas c = list.GetComponent<Canvas>();
            if (c == null) c = list.gameObject.AddComponent<Canvas>();
            c.overrideSorting = true;
            c.sortingOrder = 32000;
            if (selfCanvas != null && selfCanvas.worldCamera != null) c.worldCamera = selfCanvas.worldCamera;
        }

        private void EnsurePercentTexts()
        {
            if (masterPercentText == null) masterPercentText = FindOrCreatePercentText(masterVolumeSlider, "Master_PercentText");
            if (bgmPercentText == null) bgmPercentText = FindOrCreatePercentText(bgmVolumeSlider, "BGM_PercentText");
            if (sfxPercentText == null) sfxPercentText = FindOrCreatePercentText(sfxVolumeSlider, "SFX_PercentText");
        }

        private TextMeshProUGUI FindOrCreatePercentText(UnityEngine.UI.Slider slider, string objName)
        {
            if (slider == null || slider.transform.parent == null) return null;
            Transform parent = slider.transform.parent;
            Transform existing = parent.Find(objName);
            if (existing != null) return existing.GetComponent<TextMeshProUGUI>();

            var go = new GameObject(objName);
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            var sliderRt = slider.GetComponent<RectTransform>();
            Vector2 sPos = sliderRt != null ? sliderRt.anchoredPosition : Vector2.zero;
            float sWidth = sliderRt != null ? sliderRt.rect.width : 408f;
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0f, 0.5f);
            rt.anchoredPosition = new Vector2(sPos.x + (sWidth * 0.5f) + 18f, sPos.y);
            rt.sizeDelta = new Vector2(88f, 36f);

            var tmp = go.AddComponent<TextMeshProUGUI>();
            var parentLabel = parent.GetComponent<TextMeshProUGUI>();
            if (parentLabel != null && parentLabel.font != null) tmp.font = parentLabel.font;
            tmp.fontSize = 24;
            tmp.alignment = TextAlignmentOptions.MidlineLeft;
            tmp.color = Color.white;
            tmp.raycastTarget = false;
            tmp.text = "100%";
            return tmp;
        }

        private void LoadSavedSettings()
        {
            if (!PlayerPrefs.HasKey("Setting_Default100Initialized_v2"))
            {
                PlayerPrefs.SetFloat(KEY_MASTER_VOL, 1f);
                PlayerPrefs.SetFloat(KEY_BGM_VOL, 0.35f);
                PlayerPrefs.SetFloat(KEY_SFX_VOL, 1f);
                PlayerPrefs.SetInt("Setting_Default100Initialized_v2", 1);
                PlayerPrefs.SetInt("Setting_BgmLowered_v3", 1);
                PlayerPrefs.Save();
            }
            else if (!PlayerPrefs.HasKey("Setting_BgmLowered_v3"))
            {
                PlayerPrefs.SetFloat(KEY_BGM_VOL, 0.35f);
                PlayerPrefs.SetInt("Setting_BgmLowered_v3", 1);
                PlayerPrefs.Save();
            }

            float masterVol = PlayerPrefs.GetFloat(KEY_MASTER_VOL, 1f);
            float bgmVol = PlayerPrefs.GetFloat(KEY_BGM_VOL, 0.35f);
            float sfxVol = PlayerPrefs.GetFloat(KEY_SFX_VOL, 1f);
            float sensitivity = PlayerPrefs.GetFloat(KEY_SENSITIVITY, 50f);
            if (sensitivity <= 1f && sensitivity > 0f) sensitivity = 50f;
            sensitivity = Mathf.Clamp(sensitivity, 1f, 100f);

            int screenMode = PlayerPrefs.GetInt(KEY_SCREEN_MODE, 0);
            int motionBlur = PlayerPrefs.GetInt(KEY_MOTION_BLUR, 2);

            AudioListener.volume = masterVol;
            ApplySensitivity(sensitivity);
            ApplyScreenMode(screenMode);
            ApplyMotionBlur(motionBlur);

            if (masterVolumeSlider != null) masterVolumeSlider.SetValueWithoutNotify(masterVol);
            if (bgmVolumeSlider != null) bgmVolumeSlider.SetValueWithoutNotify(bgmVol);
            if (sfxVolumeSlider != null) sfxVolumeSlider.SetValueWithoutNotify(sfxVol);
            UpdatePercentText(masterPercentText, masterVol);
            UpdatePercentText(bgmPercentText, bgmVol);
            UpdatePercentText(sfxPercentText, sfxVol);

            isUpdatingSensitivityUI = true;
            if (sensitivitySlider != null) sensitivitySlider.SetValueWithoutNotify(sensitivity);
            if (sensitivityInputField != null) sensitivityInputField.text = $"{Mathf.RoundToInt(sensitivity)}%";
            isUpdatingSensitivityUI = false;

            if (screenModeDropdown != null)
            {
                screenModeDropdown.SetValueWithoutNotify(Mathf.Clamp(screenMode, 0, Mathf.Max(0, screenModeDropdown.options.Count - 1)));
                screenModeDropdown.RefreshShownValue();
            }

            if (motionBlurDropdown != null)
            {
                motionBlurDropdown.SetValueWithoutNotify(Mathf.Clamp(motionBlur, 0, Mathf.Max(0, motionBlurDropdown.options.Count - 1)));
                motionBlurDropdown.RefreshShownValue();
            }
        }

        private void ApplyAudioVolumesFromPrefs()
        {
            float masterVol = PlayerPrefs.GetFloat(KEY_MASTER_VOL, 1f);
            float bgmVol = PlayerPrefs.GetFloat(KEY_BGM_VOL, 0.35f);
            float sfxVol = PlayerPrefs.GetFloat(KEY_SFX_VOL, 1f);
            AudioListener.volume = masterVol;
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.SetBGMVolume(bgmVol);
                AudioManager.Instance.SetSFXVolume(sfxVol);
            }
        }

        public void SetMasterVolume(float value)
        {
            value = Mathf.Clamp01(value);
            AudioListener.volume = value;
            PlayerPrefs.SetFloat(KEY_MASTER_VOL, value);
            PlayerPrefs.Save();
            UpdatePercentText(masterPercentText, value);
        }

        public void SetBGMVolume(float value)
        {
            value = Mathf.Clamp01(value);
            if (AudioManager.Instance != null) AudioManager.Instance.SetBGMVolume(value);
            PlayerPrefs.SetFloat(KEY_BGM_VOL, value);
            PlayerPrefs.Save();
            UpdatePercentText(bgmPercentText, value);
        }

        public void SetSFXVolume(float value)
        {
            value = Mathf.Clamp01(value);
            if (AudioManager.Instance != null) AudioManager.Instance.SetSFXVolume(value);
            PlayerPrefs.SetFloat(KEY_SFX_VOL, value);
            PlayerPrefs.Save();
            UpdatePercentText(sfxPercentText, value);
        }

        private void OnSensitivitySliderChanged(float value)
        {
            if (isUpdatingSensitivityUI) return;
            isUpdatingSensitivityUI = true;
            float clamped = Mathf.Clamp(value, 1f, 100f);
            ApplySensitivity(clamped);
            PlayerPrefs.SetFloat(KEY_SENSITIVITY, clamped);
            PlayerPrefs.Save();
            if (sensitivityInputField != null) sensitivityInputField.text = $"{Mathf.RoundToInt(clamped)}%";
            isUpdatingSensitivityUI = false;
        }

        private void OnSensitivityInputEndEdit(string text)
        {
            if (isUpdatingSensitivityUI) return;
            float current = sensitivitySlider != null ? sensitivitySlider.value : 50f;
            if (!string.IsNullOrEmpty(text) && float.TryParse(text.Replace("%", "").Trim(), out float parsed))
            {
                current = Mathf.Clamp(parsed, 1f, 100f);
                ApplySensitivity(current);
                PlayerPrefs.SetFloat(KEY_SENSITIVITY, current);
                PlayerPrefs.Save();
            }

            isUpdatingSensitivityUI = true;
            if (sensitivitySlider != null) sensitivitySlider.SetValueWithoutNotify(current);
            if (sensitivityInputField != null) sensitivityInputField.text = $"{Mathf.RoundToInt(current)}%";
            isUpdatingSensitivityUI = false;
        }

        public void SetScreenMode(int index)
        {
            ApplyScreenMode(index);
            PlayerPrefs.SetInt(KEY_SCREEN_MODE, index);
            PlayerPrefs.Save();
            PlayClickSound();
        }

        public void SetMotionBlurQuality(int index)
        {
            ApplyMotionBlur(index);
            PlayerPrefs.SetInt(KEY_MOTION_BLUR, index);
            PlayerPrefs.Save();
            PlayClickSound();
        }

        private static void ApplySensitivity(float percent)
        {
            SettingsMenuController.MouseSensitivity = Mathf.Max(0.05f, Mathf.Clamp(percent, 1f, 100f) / 50f);
        }

        private static void ApplyScreenMode(int index)
        {
            switch (index)
            {
                case 0: Screen.fullScreenMode = FullScreenMode.ExclusiveFullScreen; break;
                case 1: Screen.fullScreenMode = FullScreenMode.FullScreenWindow; break;
                case 2: Screen.fullScreenMode = FullScreenMode.Windowed; break;
            }
        }

        private static void ApplyMotionBlur(int index)
        {
            Wirabaya.Rendering.SmoothMotionBlurFeature.QualityLevelOverride = index;
        }

        private static void UpdatePercentText(TextMeshProUGUI tmp, float val)
        {
            if (tmp != null) tmp.text = $"{Mathf.RoundToInt(Mathf.Clamp01(val) * 100f)}%";
        }

        private void PlayClickSound()
        {
            if (clickClip == null || localAudioSource == null) return;
            float sfxVol = PlayerPrefs.GetFloat(KEY_SFX_VOL, 1f);
            localAudioSource.PlayOneShot(clickClip, Mathf.Clamp01(sfxVol) * 0.7f);
        }

        private bool IsCanvasInteractable()
        {
            var cg = GetComponent<CanvasGroup>();
            return cg == null || cg.interactable;
        }

        private bool IsAnyDropdownOpen() => IsDropdownOpen(screenModeDropdown) || IsDropdownOpen(motionBlurDropdown);

        private static bool IsDropdownOpen(TMP_Dropdown dropdown)
        {
            if (dropdown == null) return false;
            Transform list = dropdown.transform.Find("Dropdown List");
            if (list != null && list.gameObject.activeInHierarchy) return true;
            if (dropdown.transform.parent != null)
            {
                Transform pList = dropdown.transform.parent.Find("Dropdown List");
                if (pList != null && pList.gameObject.activeInHierarchy) return true;
            }
            return false;
        }

        private static bool WasLeftMousePressedThisFrame()
        {
#if ENABLE_INPUT_SYSTEM
            if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame) return true;
#endif
            return Input.GetMouseButtonDown(0);
        }

        private bool IsClickOutsideDropdowns()
        {
            var es = EventSystem.current;
            if (es == null) return true;
            Vector2 mousePos = Input.mousePosition;
#if ENABLE_INPUT_SYSTEM
            if (Mouse.current != null) mousePos = Mouse.current.position.ReadValue();
#endif
            var pe = new PointerEventData(es) { position = mousePos };
            var results = new List<RaycastResult>();
            es.RaycastAll(pe, results);
            foreach (var r in results)
            {
                if (r.gameObject == null) continue;
                if (r.gameObject.name == "Blocker") return true;
                if (r.gameObject.name.Contains("Item") || r.gameObject.name == "Dropdown List" ||
                    r.gameObject.name == "Viewport" || r.gameObject.name == "Content" || r.gameObject.name == "Scrollbar")
                    return false;
            }
            return true;
        }
    }
}
