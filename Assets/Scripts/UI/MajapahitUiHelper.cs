using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem.UI;
#endif

namespace Wirabaya.UI
{
    /// <summary>
    /// Helper bersama untuk komponen uGUI bertema Majapahit (palet warna, pencarian font SDF,
    /// CanvasScaler 1920x1080, EventSystem, tombol, & teks) tanpa duplikasi kode.
    /// </summary>
    public static class MajapahitUiHelper
    {
        public static readonly Color ScrimDark = new Color(0.04f, 0.03f, 0.02f, 0.84f);
        public static readonly Color PanelDark = new Color(0.11f, 0.08f, 0.06f, 0.96f);
        public static readonly Color PanelBorder = new Color(0.72f, 0.54f, 0.22f, 0.92f);
        public static readonly Color ButtonNormal = new Color(0.20f, 0.14f, 0.09f, 0.96f);
        public static readonly Color ButtonHighlight = new Color(0.36f, 0.25f, 0.13f, 1f);
        public static readonly Color ButtonPressed = new Color(0.48f, 0.34f, 0.16f, 1f);
        public static readonly Color GoldAccent = new Color(0.95f, 0.80f, 0.42f, 1f);
        public static readonly Color TextLight = new Color(0.96f, 0.92f, 0.84f, 1f);
        public static readonly Color TextMuted = new Color(0.75f, 0.70f, 0.62f, 1f);
        public static readonly Color DangerCrimson = new Color(0.86f, 0.28f, 0.22f, 1f);

        public static TMP_FontAsset ResolveFont(params string[] keywords)
        {
            if (keywords != null && keywords.Length > 0)
            {
                var sceneTexts = Object.FindObjectsByType<TMP_Text>(FindObjectsInactive.Include, FindObjectsSortMode.None);
                foreach (string kw in keywords)
                {
                    foreach (var t in sceneTexts)
                    {
                        if (t != null && t.font != null &&
                            t.font.name.IndexOf(kw, System.StringComparison.OrdinalIgnoreCase) >= 0)
                        {
                            return t.font;
                        }
                    }
                    var loadedFonts = Resources.FindObjectsOfTypeAll<TMP_FontAsset>();
                    foreach (var f in loadedFonts)
                    {
                        if (f != null && f.name.IndexOf(kw, System.StringComparison.OrdinalIgnoreCase) >= 0)
                        {
                            return f;
                        }
                    }
                }
            }
            return TMP_Settings.defaultFontAsset;
        }

        public static Canvas CreateOverlayCanvas(string name, int sortingOrder)
        {
            var go = new GameObject(name);
            var canvas = go.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = sortingOrder;

            var scaler = go.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            go.AddComponent<GraphicRaycaster>();
            return canvas;
        }

        public static EventSystem EnsureEventSystemExists()
        {
            var existing = EventSystem.current ?? Object.FindFirstObjectByType<EventSystem>();
            if (existing != null)
            {
                if (!existing.gameObject.activeInHierarchy) existing.gameObject.SetActive(true);
                return existing;
            }

            var esGo = new GameObject("RuntimeEventSystem");
            var es = esGo.AddComponent<EventSystem>();
#if ENABLE_INPUT_SYSTEM
            esGo.AddComponent<InputSystemUIInputModule>();
#else
            esGo.AddComponent<StandaloneInputModule>();
#endif
            return es;
        }

        public static UnityEngine.UI.Image CreatePanel(Transform parent, string name, Color bgColor, Vector2 size, Vector2 anchoredPos)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = size;
            rt.anchoredPosition = anchoredPos;

            var img = go.AddComponent<UnityEngine.UI.Image>();
            img.color = bgColor;
            img.raycastTarget = true;

            var outline = go.AddComponent<UnityEngine.UI.Outline>();
            outline.effectColor = PanelBorder;
            outline.effectDistance = new Vector2(2f, -2f);
            return img;
        }

        public static TextMeshProUGUI CreateText(
            Transform parent,
            string name,
            string text,
            TMP_FontAsset font,
            float fontSize,
            Color color,
            TextAlignmentOptions alignment,
            Vector2 anchoredPos,
            Vector2 size,
            FontStyles style = FontStyles.Normal)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = size;

            var tmp = go.AddComponent<TextMeshProUGUI>();
            if (font != null) tmp.font = font;
            tmp.text = text;
            tmp.fontSize = fontSize;
            tmp.fontStyle = style;
            tmp.color = color;
            tmp.alignment = alignment;
            tmp.textWrappingMode = TextWrappingModes.Normal;
            tmp.raycastTarget = false;
            return tmp;
        }

        public static UnityEngine.UI.Button CreateButton(
            Transform parent,
            string name,
            string label,
            TMP_FontAsset font,
            Vector2 anchoredPos,
            Vector2 size,
            UnityEngine.Events.UnityAction onClick)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = size;

            var img = go.AddComponent<UnityEngine.UI.Image>();
            img.color = ButtonNormal;
            img.raycastTarget = true;

            var outline = go.AddComponent<UnityEngine.UI.Outline>();
            outline.effectColor = PanelBorder;
            outline.effectDistance = new Vector2(1.5f, -1.5f);

            var btn = go.AddComponent<UnityEngine.UI.Button>();
            var cb = btn.colors;
            cb.normalColor = Color.white;
            cb.highlightedColor = new Color(1.25f, 1.15f, 0.95f, 1f);
            cb.pressedColor = new Color(0.95f, 0.82f, 0.58f, 1f);
            cb.selectedColor = cb.highlightedColor;
            btn.colors = cb;
            if (onClick != null) btn.onClick.AddListener(onClick);

            var lbl = CreateText(go.transform, "Label", label, font, 20f, GoldAccent, TextAlignmentOptions.Center, Vector2.zero, size - new Vector2(20f, 8f), FontStyles.Bold);
            lbl.textWrappingMode = TextWrappingModes.NoWrap;
            lbl.enableAutoSizing = true;
            lbl.fontSizeMin = 13f;
            lbl.fontSizeMax = 21f;
            lbl.raycastTarget = false;
            return btn;
        }
    }
}
