using UnityEngine;
using UnityEngine.SceneManagement;
using Wirabaya.Rendering;

namespace Wirabaya.UI
{
    /// <summary>
    /// Memastikan seluruh preferensi PlayerPrefs (Master/BGM/SFX Volume, MouseSensitivity,
    /// MotionBlur, ScreenMode) langsung sinkron pada setiap scene yang dimuat,
    /// bahkan saat Play Mode dijalankan langsung dari Tutorial, Alur 1, atau Boss.
    /// </summary>
    public static class RuntimeSettingsSync
    {
        private static bool initialized = false;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetRegistration()
        {
            if (initialized)
            {
                SceneManager.sceneLoaded -= OnSceneLoaded;
                initialized = false;
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Initialize()
        {
            if (!initialized)
            {
                SceneManager.sceneLoaded += OnSceneLoaded;
                initialized = true;
            }
            ApplyAllFromPrefs();
        }

        private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            ApplyAllFromPrefs();
        }

        public static void ApplyAllFromPrefs()
        {
            if (!PlayerPrefs.HasKey("Setting_Default100Initialized_v2"))
            {
                PlayerPrefs.SetFloat("Setting_MasterVol", 1f);
                PlayerPrefs.SetFloat("Setting_BGMVol", 0.35f);
                PlayerPrefs.SetFloat("Setting_SFXVol", 1f);
                PlayerPrefs.SetInt("Setting_Default100Initialized_v2", 1);
                PlayerPrefs.SetInt("Setting_BgmLowered_v3", 1);
                PlayerPrefs.Save();
            }

            float master = Mathf.Clamp01(PlayerPrefs.GetFloat("Setting_MasterVol", 1f));
            float bgm = Mathf.Clamp01(PlayerPrefs.GetFloat("Setting_BGMVol", 0.35f));
            float sfx = Mathf.Clamp01(PlayerPrefs.GetFloat("Setting_SFXVol", 1f));

            AudioListener.volume = master;
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.SetBGMVolume(bgm);
                AudioManager.Instance.SetSFXVolume(sfx);
            }

            float sens = PlayerPrefs.GetFloat("Setting_Sensitivity", 50f);
            if (sens <= 1f && sens > 0f) sens = 50f;
            sens = Mathf.Clamp(sens, 1f, 100f);
            SettingsMenuController.MouseSensitivity = Mathf.Max(0.05f, sens / 50f);

            int motionBlur = PlayerPrefs.GetInt("Setting_MotionBlur", 2);
            SmoothMotionBlurFeature.QualityLevelOverride = motionBlur;

            int screenMode = PlayerPrefs.GetInt("Setting_ScreenMode", 0);
            switch (screenMode)
            {
                case 0: Screen.fullScreenMode = FullScreenMode.ExclusiveFullScreen; break;
                case 1: Screen.fullScreenMode = FullScreenMode.FullScreenWindow; break;
                case 2: Screen.fullScreenMode = FullScreenMode.Windowed; break;
            }
        }
    }
}
