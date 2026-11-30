using System;
using System.Collections.Generic;
using Cinemachine;
using TMPro;
using Unity.AI.Navigation;
using Unity.FantasyKingdom.WeaponIK;
using UnityEditor;
using UnityEditor.Events;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Events;
using UnityEngine.TextCore.LowLevel;
using UnityEngine.UI;
using UnityEditor.U2D.Sprites;

namespace Wirabaya.EditorTools
{
    /// <summary>
    /// Wiring lanjutan Alur 1:
    /// 1. Font Cinzel-Bold (penting), Caudex-Regular (penjelasan), & JavaneseText (Aksara Jawa GoW), plus kecilkan ukuran tulisan UI
    /// 2. Pedang medievalSword nyata di tangan kanan + sarung pinggang KIRI pendekar + RuntimeFingerGripIK
    /// 3. Slice & pasang INDICATOR UI@2x.png ke ParryIndicator (PlayerParry)
    /// 4. Tiang Pembakaran + dummy daging mentah/matang di samping api unggun
    /// 5. Optimalisasi collider rumah saat di hutan + blokir kembali ke rumah tanpa membawa daging
    /// 6. Pertahankan penyesuaian user pada GantunganKapak & PedangWirabaya di Gudang
    /// 7. Penyeimbangan damage combat & pengecilan volume BGM + template Quest Tabib & Boss Scene
    /// </summary>
    public static class Alur1ExtendedWiring
    {
        private const string JavaneseTtfPath = "Assets/Fonts/javatext.ttf";
        private const string JavaneseSdfPath = "Assets/Fonts/JavaneseText SDF.asset";
        private const string CinzelTtfPath = "Assets/8-12-2026/UI/Cinzel/static/Cinzel-Bold.ttf";
        private const string CinzelSdfPath = "Assets/Fonts/Cinzel-Bold SDF.asset";
        private const string CaudexTtfPath = "Assets/8-12-2026/UI/Caudex/Caudex-Regular.ttf";
        private const string CaudexSdfPath = "Assets/Fonts/Caudex-Regular SDF.asset";
        private const string ParryIndicatorPath = "Assets/8-12-2026/INDICATOR UI@2x.png";

        private const string JavaneseCharsToBake =
            " \n\r\tabcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789.,:;!?'-_/()[]" +
            "ꦲꦤꦕꦫꦏꦢꦠꦱꦮꦭꦥꦝꦗꦪꦚꦩꦒꦧꦛꦔ" +
            "ꦀꦁꦂꦃꦄꦅꦆꦇꦈꦉꦊꦋꦌꦍꦎꦏꦐꦑꦒꦓꦔꦕꦖꦗꦘꦙꦚꦛꦜꦝꦞꦟꦠꦡꦢꦣꦤꦥꦦꦧꦨꦩꦪꦫꦬꦭꦮꦯꦰꦱꦲ" +
            "꦳ꦴꦵꦶꦷꦸꦹꦺꦻꦼꦽꦾꦿ꧀꧁꧂꧃꧄꧅꧆꧇꧈꧉꧊꧋꧌꧍ꧏ꧐꧑꧒꧓꧔꧕꧖꧗꧘꧙";

        private const string LatinCharsToBake =
            " \n\r\t!\"#$%&'()*+,-./0123456789:;<=>?@ABCDEFGHIJKLMNOPQRSTUVWXYZ[\\]^_`abcdefghijklmnopqrstuvwxyz{|}~—–…";

        public static void ApplyExtendedSetup(
            List<string> actions,
            QuestManager activeQm,
            StarterAssets.ThirdPersonController tpc,
            CinemachineVirtualCameraBase activeFollowVcam,
            Transform keptHandKapak,
            QuestData q1)
        {
            // 1. Pastikan Font SDF Aksara Jawa + Cinzel (Penting) + Caudex (Penjelasan) siap
            TMP_FontAsset javaSdf = EnsureFontAsset(JavaneseTtfPath, JavaneseSdfPath, "JavaneseText SDF", 72, JavaneseCharsToBake, actions);
            TMP_FontAsset cinzelSdf = EnsureFontAsset(CinzelTtfPath, CinzelSdfPath, "Cinzel-Bold SDF", 72, LatinCharsToBake, actions);
            TMP_FontAsset caudexSdf = EnsureFontAsset(CaudexTtfPath, CaudexSdfPath, "Caudex-Regular SDF", 64, LatinCharsToBake, actions);

            RegisterFallbackFont(cinzelSdf, javaSdf);
            RegisterFallbackFont(caudexSdf, javaSdf);
            RegisterFallbackFont(TMP_Settings.defaultFontAsset, javaSdf);
            RegisterTmpGlobalFallback(javaSdf);

            // 2. Setup ChapterBannerUI & RegionDiscoveryUI (GoW Aksara -> Alfabet)
            var chapterBanner = UnityEngine.Object.FindFirstObjectByType<ChapterBannerUI>(FindObjectsInactive.Include);
            if (chapterBanner != null)
            {
                Undo.RecordObject(chapterBanner, "Wire ChapterBannerUI GoW Aksara compile");
                chapterBanner.enableAksaraCompile = true;
                chapterBanner.defaultChapterAksara = "ꦥꦼꦫꦥꦶꦪꦤ꧀ ꦠꦼꦥꦶ ꦲꦭꦱ꧀";
                chapterBanner.defaultChapterTitle = "PERAPIAN DI TEPI HUTAN";
                if (chapterBanner.decodeTickClip == null)
                {
                    chapterBanner.decodeTickClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Essential UI SFX/Audio/click_01.wav");
                }
                EditorUtility.SetDirty(chapterBanner);
            }

            RegionDiscoveryUI regionUi = SetupRegionDiscoveryUI(chapterBanner != null ? chapterBanner.transform.parent : null, javaSdf, cinzelSdf, caudexSdf, actions);

            // 3. Terapkan Cinzel & Caudex ke SELURUH UI Scene + Choice Prefabs, sekaligus kecilkan font agar rapi
            ApplyAllUiFontsAndSizes(cinzelSdf, caudexSdf, javaSdf, actions);

            // 4. Perbaiki Pedang Wirabaya (tangan kanan real medievalSword + sarung pinggang kiri pendekar + RuntimeFingerGripIK)
            SetupPlayerSwordAndFingerIK(tpc, actions);

            // 5. Slice & Wire INDICATOR UI@2x.png ke ParryIndicator (PlayerParry)
            SetupParryIndicator(tpc, actions);

            // 6. Buat Quest 2 & template Quest Tabib / Boss + lengkapi QuestDatabase
            SetupQuestsAndTemplates(activeQm, q1, actions);

            // 7. Gudang GantunganKapak & PedangWirabaya (PERTAHANKAN perubahan posisi/skala manual user bila sudah ada!)
            SetupGudangHangerAndSwordPreserveUserEdits(keptHandKapak, actions);

            // 8. 4TH WALL Barrier + Cutscene Hutan + Optimalisasi Collider Rumah + Gate Daging
            Setup4thWallForestAndCutscene(tpc, activeFollowVcam, regionUi, actions);

            // 9. Babi Hutan + Balance Damage + Tiang Pembakaran Daging di FinalMesh
            SetupForestBoarsCookingAndCombatBalance(tpc, actions);

            // 10. Kecilkan Volume BGM di AudioManager & Loop Ambience Scene
            LowerBgmVolumes(actions);
        }

        public static void EnsureAllFontsAndApplyToScene(
            out TMP_FontAsset javaSdf,
            out TMP_FontAsset cinzelSdf,
            out TMP_FontAsset caudexSdf,
            List<string> actions)
        {
            javaSdf = EnsureFontAsset(JavaneseTtfPath, JavaneseSdfPath, "JavaneseText SDF", 72, JavaneseCharsToBake, actions);
            cinzelSdf = EnsureFontAsset(CinzelTtfPath, CinzelSdfPath, "Cinzel-Bold SDF", 72, LatinCharsToBake, actions);
            caudexSdf = EnsureFontAsset(CaudexTtfPath, CaudexSdfPath, "Caudex-Regular SDF", 64, LatinCharsToBake, actions);

            RegisterFallbackFont(cinzelSdf, javaSdf);
            RegisterFallbackFont(caudexSdf, javaSdf);
            RegisterFallbackFont(TMP_Settings.defaultFontAsset, javaSdf);
            RegisterTmpGlobalFallback(javaSdf);
            ApplyAllUiFontsAndSizes(cinzelSdf, caudexSdf, javaSdf, actions);
        }

        private static TMP_FontAsset EnsureFontAsset(string ttfPath, string sdfPath, string assetName, int ptSize, string chars, List<string> actions)
        {
            if (!AssetDatabase.LoadAssetAtPath<Font>(ttfPath))
            {
                AssetDatabase.ImportAsset(ttfPath, ImportAssetOptions.ForceSynchronousImport);
            }
            Font srcFont = AssetDatabase.LoadAssetAtPath<Font>(ttfPath);
            if (srcFont == null)
            {
                actions.Add($"WARNING: Font not found at {ttfPath}");
                return null;
            }

            TMP_FontAsset existing = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(sdfPath);
            if (existing != null && existing.atlasTexture != null && existing.material != null)
            {
                existing.TryAddCharacters(chars, out _);
                EditorUtility.SetDirty(existing);
                AssetDatabase.SaveAssets();
                return existing;
            }

            if (existing != null) AssetDatabase.DeleteAsset(sdfPath);

            TMP_FontAsset created = TMP_FontAsset.CreateFontAsset(srcFont, ptSize, 7, GlyphRenderMode.SDFAA, 1024, 1024, AtlasPopulationMode.Dynamic);
            if (created == null) return null;

            created.name = assetName;
            if (created.atlasTexture != null) created.atlasTexture.name = assetName + " Atlas";
            if (created.material != null) created.material.name = assetName + " Material";

            AssetDatabase.CreateAsset(created, sdfPath);
            if (created.atlasTexture != null) AssetDatabase.AddObjectToAsset(created.atlasTexture, sdfPath);
            if (created.material != null) AssetDatabase.AddObjectToAsset(created.material, sdfPath);

            created.TryAddCharacters(chars, out _);
            created.ReadFontAssetDefinition();
            EditorUtility.SetDirty(created);
            AssetDatabase.SaveAssets();
            AssetDatabase.ImportAsset(sdfPath, ImportAssetOptions.ForceUpdate);
            actions.Add($"Created {sdfPath}");
            return AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(sdfPath);
        }

        private static void RegisterFallbackFont(TMP_FontAsset primary, TMP_FontAsset fallback)
        {
            if (primary == null || fallback == null || primary == fallback) return;
            if (primary.fallbackFontAssetTable == null) primary.fallbackFontAssetTable = new List<TMP_FontAsset>();
            if (!primary.fallbackFontAssetTable.Contains(fallback))
            {
                primary.fallbackFontAssetTable.Add(fallback);
                EditorUtility.SetDirty(primary);
            }
        }

        private static void RegisterTmpGlobalFallback(TMP_FontAsset fallback)
        {
            if (fallback == null || TMP_Settings.instance == null) return;
            var list = TMP_Settings.fallbackFontAssets;
            if (list != null && !list.Contains(fallback))
            {
                list.Add(fallback);
                EditorUtility.SetDirty(TMP_Settings.instance);
            }
        }

        private static void ApplyAllUiFontsAndSizes(TMP_FontAsset cinzelSdf, TMP_FontAsset caudexSdf, TMP_FontAsset javaSdf, List<string> actions)
        {
            if (cinzelSdf == null || caudexSdf == null) return;

            int cinzelCount = 0;
            int caudexCount = 0;
            var allTmps = UnityEngine.Object.FindObjectsByType<TMP_Text>(FindObjectsInactive.Include, FindObjectsSortMode.None);

            foreach (var tmp in allTmps)
            {
                if (tmp == null) continue;
                string goName = tmp.gameObject.name;

                if (goName == "AksaraText" && javaSdf != null)
                {
                    Undo.RecordObject(tmp, "Keep AksaraText font");
                    tmp.font = javaSdf;
                    tmp.fontSize = 36f;
                    EditorUtility.SetDirty(tmp);
                    continue;
                }

                bool isImportant =
                    goName.IndexOf("Title", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    goName.IndexOf("Header", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    goName.IndexOf("Label", StringComparison.OrdinalIgnoreCase) >= 0 && tmp.transform.parent != null && tmp.transform.parent.name.IndexOf("Chapter", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    goName == "NameText" ||
                    goName == "LatinText" ||
                    goName == "Logo" ||
                    (tmp.transform.parent != null && (tmp.transform.parent.name == "Audio" || tmp.transform.parent.name == "controls" || tmp.transform.parent.name == "Button"));

                Undo.RecordObject(tmp, "Apply Cinzel/Caudex UI font & compact size");
                if (isImportant)
                {
                    tmp.font = cinzelSdf;
                    cinzelCount++;
                    if (goName == "TitleText") tmp.fontSize = 23f;
                    else if (goName == "ChapterLabel") tmp.fontSize = 15f;
                    else if (goName == "ChapterTitle") tmp.fontSize = 25f;
                    else if (goName == "HeaderText") tmp.fontSize = 16f;
                    else if (goName == "LatinText") tmp.fontSize = 34f;
                    else if (goName == "NameText") tmp.fontSize = 21f;
                    else if (tmp.fontSize > 24f) tmp.fontSize = Mathf.Round(tmp.fontSize * 0.82f);
                }
                else
                {
                    tmp.font = caudexSdf;
                    caudexCount++;
                    if (goName == "ObjectiveText")
                    {
                        tmp.fontSize = 17f;
                        tmp.lineSpacing = -6f;
                    }
                    else if (goName == "PressText")
                    {
                        tmp.fontSize = 19f;
                    }
                    else if (goName == "DialogueText")
                    {
                        tmp.fontSize = 18.5f;
                    }
                    else if (goName == "ChapterSubtitle")
                    {
                        tmp.fontSize = 14f;
                    }
                    else if (goName == "SubtitleText")
                    {
                        tmp.fontSize = 16f;
                    }
                    else if (tmp.transform.parent != null && tmp.transform.parent.name == "TreeMinigame")
                    {
                        tmp.fontSize = 18f;
                    }
                    else if (tmp.fontSize > 20f)
                    {
                        tmp.fontSize = Mathf.Round(tmp.fontSize * 0.80f);
                    }
                }
                EditorUtility.SetDirty(tmp);
            }

            // Update Choice Button Prefabs agar konsisten memakai Caudex ukuran ringkas
            foreach (string btnPrefabPath in new[] { "Assets/Prefabs/MainButton.prefab", "Assets/Prefabs/RightButton.prefab" })
            {
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(btnPrefabPath);
                if (prefab == null) continue;
                var contents = PrefabUtility.LoadPrefabContents(btnPrefabPath);
                if (contents != null)
                {
                    foreach (var t in contents.GetComponentsInChildren<TMP_Text>(true))
                    {
                        t.font = caudexSdf;
                        t.fontSize = 18f;
                    }
                    PrefabUtility.SaveAsPrefabAsset(contents, btnPrefabPath);
                    PrefabUtility.UnloadPrefabContents(contents);
                }
            }

            actions.Add($"Updated all UI fonts & compact sizes (Cinzel={cinzelCount}, Caudex={caudexCount}, MainButton/RightButton=Caudex 18pt)");
        }

        private static RegionDiscoveryUI SetupRegionDiscoveryUI(Transform canvasTrans, TMP_FontAsset javaFont, TMP_FontAsset cinzelFont, TMP_FontAsset caudexFont, List<string> actions)
        {
            if (canvasTrans == null)
            {
                var pm = GameObject.Find("PlayerManager");
                canvasTrans = pm != null ? pm.transform.Find("Canvas") : null;
            }
            if (canvasTrans == null) return null;

            Transform existing = canvasTrans.Find("RegionDiscoveryUI");
            GameObject rootGo;
            if (existing != null)
            {
                rootGo = existing.gameObject;
                for (int i = rootGo.transform.childCount - 1; i >= 0; i--)
                    Undo.DestroyObjectImmediate(rootGo.transform.GetChild(i).gameObject);
            }
            else
            {
                rootGo = new GameObject("RegionDiscoveryUI", typeof(RectTransform), typeof(CanvasGroup));
                Undo.RegisterCreatedObjectUndo(rootGo, "Create RegionDiscoveryUI");
                rootGo.transform.SetParent(canvasTrans, false);
            }

            var rootRt = rootGo.GetComponent<RectTransform>();
            rootRt.anchorMin = Vector2.zero;
            rootRt.anchorMax = Vector2.one;
            rootRt.offsetMin = Vector2.zero;
            rootRt.offsetMax = Vector2.zero;

            var cg = rootGo.GetComponent<CanvasGroup>();
            cg.alpha = 0f;
            cg.blocksRaycasts = false;
            cg.interactable = false;

            var vigGo = new GameObject("Vignette", typeof(RectTransform), typeof(Image));
            vigGo.transform.SetParent(rootGo.transform, false);
            var vigRt = vigGo.GetComponent<RectTransform>();
            vigRt.anchorMin = new Vector2(0f, 0.54f);
            vigRt.anchorMax = new Vector2(1f, 0.86f);
            vigRt.offsetMin = Vector2.zero;
            vigRt.offsetMax = Vector2.zero;
            var vigImg = vigGo.GetComponent<Image>();
            vigImg.color = new Color(0.03f, 0.04f, 0.05f, 0f);
            vigImg.raycastTarget = false;

            var headerTmp = CreateTmp(rootGo.transform, "HeaderText", new Vector2(0f, 212f), new Vector2(820f, 30f), 16f, new Color(0.90f, 0.75f, 0.40f, 1f), FontStyles.Bold, cinzelFont);

            var divGo = new GameObject("Divider", typeof(RectTransform), typeof(Image));
            divGo.transform.SetParent(rootGo.transform, false);
            var divRt = divGo.GetComponent<RectTransform>();
            divRt.anchorMin = new Vector2(0.5f, 0.5f);
            divRt.anchorMax = new Vector2(0.5f, 0.5f);
            divRt.anchoredPosition = new Vector2(0f, 190f);
            divRt.sizeDelta = new Vector2(440f, 2f);
            var divImg = divGo.GetComponent<Image>();
            divImg.color = new Color(0.88f, 0.72f, 0.36f, 0.85f);
            divImg.raycastTarget = false;

            var aksaraTmp = CreateTmp(rootGo.transform, "AksaraText", new Vector2(0f, 152f), new Vector2(960f, 56f), 36f, new Color(0.95f, 0.88f, 0.65f, 1f), FontStyles.Normal, javaFont != null ? javaFont : cinzelFont);
            var latinTmp = CreateTmp(rootGo.transform, "LatinText", new Vector2(0f, 152f), new Vector2(960f, 56f), 34f, Color.white, FontStyles.Bold, cinzelFont);
            var subTmp = CreateTmp(rootGo.transform, "SubtitleText", new Vector2(0f, 112f), new Vector2(820f, 30f), 16f, new Color(0.88f, 0.88f, 0.88f, 0.95f), FontStyles.Italic, caudexFont);

            var aud = rootGo.GetComponent<AudioSource>();
            if (aud == null) aud = rootGo.AddComponent<AudioSource>();
            aud.playOnAwake = false;
            aud.spatialBlend = 0f;

            var comp = rootGo.GetComponent<RegionDiscoveryUI>();
            if (comp == null) comp = rootGo.AddComponent<RegionDiscoveryUI>();

            var so = new SerializedObject(comp);
            so.FindProperty("headerText").objectReferenceValue = headerTmp;
            so.FindProperty("aksaraText").objectReferenceValue = aksaraTmp;
            so.FindProperty("latinText").objectReferenceValue = latinTmp;
            so.FindProperty("subtitleText").objectReferenceValue = subTmp;
            so.FindProperty("canvasGroup").objectReferenceValue = cg;
            so.FindProperty("vignetteOverlay").objectReferenceValue = vigImg;
            so.FindProperty("sfxSource").objectReferenceValue = aud;
            so.FindProperty("sfxReveal").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Essential UI SFX/Audio/notify_01.wav");
            so.FindProperty("sfxDecodeTick").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Essential UI SFX/Audio/click_01.wav");
            so.FindProperty("sfxDecodeComplete").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Essential UI SFX/Audio/confirm_01.wav");
            so.FindProperty("sfxSubtitle").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Essential UI SFX/Audio/alert_01.wav");
            so.ApplyModifiedPropertiesWithoutUndo();

            EditorUtility.SetDirty(rootGo);
            return comp;
        }

        private static TextMeshProUGUI CreateTmp(Transform parent, string name, Vector2 centerOffset, Vector2 size, float fontSize, Color color, FontStyles style, TMP_FontAsset font)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = centerOffset;
            rt.sizeDelta = size;
            var tmp = go.GetComponent<TextMeshProUGUI>();
            if (font != null) tmp.font = font;
            tmp.fontSize = fontSize;
            tmp.color = color;
            tmp.fontStyle = style;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.raycastTarget = false;
            tmp.alpha = 0f;
            return tmp;
        }

        public static void SetupPlayerSwordAndFingerIK(StarterAssets.ThirdPersonController tpc, List<string> actions)
        {
            if (tpc == null) return;
            var pc = tpc.GetComponent<PlayerControl>();
            if (pc == null) return;

            Transform geo = FindChildRecursive(tpc.transform, "Geometry");
            Transform rightHand = FindChildRecursive(geo != null ? geo : tpc.transform, "mixamorig:RightHand");
            Transform hips = FindChildRecursive(geo != null ? geo : tpc.transform, "mixamorig:Hips");
            GameObject swordPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/8-13-2026/medievalSword.prefab");

            // Matikan pedang dummy peninggalan rig Skeleton lama jika masih menyala
            Transform oldSkel = tpc.transform.Find("Skeleton");
            if (oldSkel != null)
            {
                var oldHandSw = FindChildRecursive(oldSkel, "SwordInHand");
                if (oldHandSw != null) oldHandSw.gameObject.SetActive(false);
                var oldHipSw = FindChildRecursive(oldSkel, "SwordInHip");
                if (oldHipSw != null) oldHipSw.gameObject.SetActive(false);
            }

            // 1. Setup SwordInHand di dalam mixamorig:RightHand dengan mesh medievalSword nyata!
            GameObject handSwordGo = null;
            TrailRenderer foundTrail = null;
            if (rightHand != null)
            {
                Transform existingHandSw = rightHand.Find("SwordInHand");
                if (existingHandSw == null)
                {
                    var hsNew = new GameObject("SwordInHand");
                    Undo.RegisterCreatedObjectUndo(hsNew, "Create RightHand SwordInHand");
                    hsNew.transform.SetParent(rightHand, false);
                    existingHandSw = hsNew.transform;
                }
                handSwordGo = existingHandSw.gameObject;

                // Simpan Trail jika sudah ada, lalu hapus MeshFilter/MeshRenderer biru dummy langsung di root SwordInHand
                Transform trailTr = existingHandSw.Find("Trail");
                var rootMf = existingHandSw.GetComponent<MeshFilter>();
                if (rootMf != null) UnityEngine.Object.DestroyImmediate(rootMf);
                var rootMr = existingHandSw.GetComponent<MeshRenderer>();
                if (rootMr != null) UnityEngine.Object.DestroyImmediate(rootMr);
                var rootCol = existingHandSw.GetComponent<Collider>();
                if (rootCol != null) UnityEngine.Object.DestroyImmediate(rootCol);

                // Bersihkan model lama kecuali Trail & MedievalSwordVisual
                for (int i = existingHandSw.childCount - 1; i >= 0; i--)
                {
                    var ch = existingHandSw.GetChild(i);
                    if (trailTr != null && ch == trailTr) continue;
                    UnityEngine.Object.DestroyImmediate(ch.gameObject);
                }

                // Orientasi telapak tangan kanan: +Y menunjuk keluar atas ibu jari-telunjuk agar bilah keluar tegak natural
                Transform middle1 = rightHand.Find("mixamorig:RightHandMiddle1");
                Transform thumb1 = rightHand.Find("mixamorig:RightHandThumb1");
                Vector3 toKnuckle = middle1 != null ? middle1.localPosition : new Vector3(0f, 0.32f, 0f);
                Vector3 toThumb = thumb1 != null ? thumb1.localPosition : new Vector3(-0.08f, 0.10f, 0f);

                // Posisi telapak tepat di tengah genggaman (antara wrist dan pangkal jari tengah)
                existingHandSw.localPosition = toKnuckle * 0.62f + new Vector3(0.01f, 0f, 0.045f);
                // Dalam medievalSword.prefab, +Y = arah bilah. Buat +Y pedang mengarah keluar antara ibu jari & depan tangan (+Z / thumb side)
                Vector3 gripOutDir = (toThumb * 0.45f + Vector3.forward * 0.85f).normalized;
                Vector3 palmNormal = Vector3.Cross(toKnuckle.normalized, gripOutDir).normalized;
                if (palmNormal.sqrMagnitude < 0.01f) palmNormal = Vector3.right;
                // LookRotation(forward, upwards): +Y = gripOutDir (bilah), +Z = palmNormal (sisi datar)
                existingHandSw.localRotation = Quaternion.LookRotation(palmNormal, gripOutDir);
                existingHandSw.localScale = Vector3.one;

                if (swordPrefab != null)
                {
                    GameObject swMesh = PrefabUtility.InstantiatePrefab(swordPrefab) as GameObject;
                    if (swMesh != null)
                    {
                        swMesh.name = "MedievalSword_HandMesh";
                        swMesh.transform.SetParent(existingHandSw, false);
                        swMesh.transform.localPosition = Vector3.zero;
                        swMesh.transform.localRotation = Quaternion.identity;
                        // Karena Wirabaya_Idle berskala 0.325, 2.35f pada local hand setara ~0.76x world
                        swMesh.transform.localScale = Vector3.one * 2.35f;
                        foreach (var c in swMesh.GetComponentsInChildren<Collider>(true)) c.enabled = false;
                    }
                }

                if (trailTr != null)
                {
                    trailTr.SetParent(existingHandSw, false);
                    trailTr.localPosition = new Vector3(0f, 1.35f, 0f);
                    trailTr.localRotation = Quaternion.identity;
                    foundTrail = trailTr.GetComponent<TrailRenderer>();
                }
                handSwordGo.SetActive(false);
            }

            // 2. Setup Sarung Pedang (swordInSheath) di PINGGANG KIRI seperti pendekar!
            GameObject sheathSwordGo = null;
            if (hips != null)
            {
                Transform existingSheath = hips.Find("medievalSword");
                if (existingSheath == null && swordPrefab != null)
                {
                    var inst = PrefabUtility.InstantiatePrefab(swordPrefab) as GameObject;
                    if (inst != null)
                    {
                        inst.name = "medievalSword";
                        inst.transform.SetParent(hips, false);
                        existingSheath = inst.transform;
                    }
                }

                if (existingSheath != null)
                {
                    // Hitung arah KIRI sejati karakter (-PlayerArmature.right), BAWAH (-up), BELAKANG (-forward) dalam koordinat lokal Hips
                    Vector3 leftWorld = -tpc.transform.right;
                    Vector3 downWorld = -tpc.transform.up;
                    Vector3 backWorld = -tpc.transform.forward;

                    Vector3 leftHipWorldPos = hips.position + leftWorld * 0.165f + downWorld * 0.05f - backWorld * 0.02f;
                    Undo.RecordObject(existingSheath, "Place sword sheath on LEFT hip like a pendekar");
                    existingSheath.position = leftHipWorldPos;

                    // +Y bilah mengarah ke bawah-belakang (sarung pendekar miring di pinggang kiri, gagang di depan siap tarik)
                    Vector3 bladeDirWorld = (downWorld * 0.72f + backWorld * 0.67f + leftWorld * 0.16f).normalized;
                    Vector3 flatNormalWorld = Vector3.Cross(bladeDirWorld, tpc.transform.right).normalized;
                    if (flatNormalWorld.sqrMagnitude < 0.01f) flatNormalWorld = leftWorld;
                    existingSheath.rotation = Quaternion.LookRotation(flatNormalWorld, bladeDirWorld);
                    existingSheath.localScale = Vector3.one * 2.35f;

                    foreach (var c in existingSheath.GetComponentsInChildren<Collider>(true)) c.enabled = false;
                    sheathSwordGo = existingSheath.gameObject;
                    sheathSwordGo.SetActive(false);
                }

                // Sembunyikan juga SwordInHip dummy jika ada di spine
                Transform legacyHip = FindChildRecursive(geo != null ? geo : tpc.transform, "SwordInHip");
                if (legacyHip != null && legacyHip.gameObject != sheathSwordGo)
                {
                    legacyHip.gameObject.SetActive(false);
                }
            }

            // Hubungkan ke PlayerControl
            var pcSo = new SerializedObject(pc);
            pcSo.Update();
            pcSo.FindProperty("swordInHand").objectReferenceValue = handSwordGo;
            pcSo.FindProperty("swordInSheath").objectReferenceValue = sheathSwordGo;
            if (foundTrail != null) pcSo.FindProperty("attackTrail").objectReferenceValue = foundTrail;
            pcSo.FindProperty("hasSwordEquipped").boolValue = false;
            pcSo.FindProperty("isSwordSheathed").boolValue = false;
            pcSo.FindProperty("requireSwordToAttack").boolValue = true;
            pcSo.ApplyModifiedProperties();

            // 3. Pasang RuntimeFingerGripIK pada PlayerArmature agar 15 jari membungkus benda apapun secara otomatis!
            var gripIk = tpc.GetComponent<RuntimeFingerGripIK>();
            if (gripIk == null) gripIk = Undo.AddComponent<RuntimeFingerGripIK>(tpc.gameObject);
            Undo.RecordObject(gripIk, "Configure RuntimeFingerGripIK");
            gripIk.rightHandBone = rightHand;
            gripIk.heldItemsContainer = rightHand;
            gripIk.playerControl = pc;
            gripIk.playerItemController = tpc.GetComponent<PlayerItemController>();
            gripIk.maxCurlDegrees = 88f;
            gripIk.fingerSurfaceOffset = 0.011f;
            EditorUtility.SetDirty(gripIk);

            actions.Add("Fixed SwordInHand with medievalSword mesh, moved Sheath to LEFT hip (-X pendekar), & attached RuntimeFingerGripIK");
        }

        public static void SetupParryIndicator(StarterAssets.ThirdPersonController tpc, List<string> actions)
        {
            if (tpc == null) return;

            // Slice Assets/8-12-2026/INDICATOR UI@2x.png menjadi 2 Sprite presisi (Parry_Exclamation & Parry_Wings)
            var importer = AssetImporter.GetAtPath(ParryIndicatorPath) as TextureImporter;
            if (importer != null)
            {
                bool importerChanged = importer.textureType != TextureImporterType.Sprite ||
                                       importer.spriteImportMode != SpriteImportMode.Multiple ||
                                       !importer.alphaIsTransparency ||
                                       importer.maxTextureSize < 4096;
                if (importerChanged)
                {
                    importer.textureType = TextureImporterType.Sprite;
                    importer.spriteImportMode = SpriteImportMode.Multiple;
                    importer.alphaIsTransparency = true;
                    importer.mipmapEnabled = false;
                    importer.maxTextureSize = 4096;
                    EditorUtility.SetDirty(importer);
                    importer.SaveAndReimport();
                    importer = AssetImporter.GetAtPath(ParryIndicatorPath) as TextureImporter;
                }

                var factory = new SpriteDataProviderFactories();
                factory.Init();
                var dataProvider = factory.GetSpriteEditorDataProviderFromObject(importer);
                if (dataProvider != null)
                {
                    dataProvider.InitSpriteEditorDataProvider();
                    var existing = dataProvider.GetSpriteRects();
                    bool hasExcl = false;
                    bool hasWings = false;
                    if (existing != null)
                    {
                        foreach (var r in existing)
                        {
                            if (r.name == "Parry_Exclamation") hasExcl = true;
                            if (r.name == "Parry_Wings") hasWings = true;
                        }
                    }

                    if (!hasExcl || !hasWings)
                    {
                        var rects = new[]
                        {
                            new SpriteRect
                            {
                                name = "Parry_Exclamation",
                                spriteID = GUID.Generate(),
                                rect = new Rect(691f, 992f, 214f, 849f),
                                alignment = SpriteAlignment.Center,
                                pivot = new Vector2(0.5f, 0.5f)
                            },
                            new SpriteRect
                            {
                                name = "Parry_Wings",
                                spriteID = GUID.Generate(),
                                rect = new Rect(1605f, 690f, 1630f, 832f),
                                alignment = SpriteAlignment.Center,
                                pivot = new Vector2(0.5f, 0.5f)
                            }
                        };
                        dataProvider.SetSpriteRects(rects);
                        dataProvider.Apply();
                        AssetDatabase.ImportAsset(ParryIndicatorPath, ImportAssetOptions.ForceUpdate);
                    }
                }
            }

            Sprite exclSprite = null;
            Sprite wingsSprite = null;
            foreach (var obj in AssetDatabase.LoadAllAssetsAtPath(ParryIndicatorPath))
            {
                if (obj is Sprite sp)
                {
                    if (sp.name == "Parry_Exclamation") exclSprite = sp;
                    else if (sp.name == "Parry_Wings") wingsSprite = sp;
                }
            }

            Transform parryTr = FindChildRecursive(tpc.transform, "ParryIndicator");
            if (parryTr == null)
            {
                var pGo = new GameObject("ParryIndicator", typeof(RectTransform), typeof(Canvas), typeof(Billboard));
                Undo.RegisterCreatedObjectUndo(pGo, "Create ParryIndicator");
                pGo.transform.SetParent(tpc.transform, false);
                parryTr = pGo.transform;
            }

            parryTr.localPosition = new Vector3(0f, 2.05f, 0f);
            parryTr.localRotation = Quaternion.identity;
            parryTr.localScale = new Vector3(0.006f, 0.006f, 0.006f);

            var cv = parryTr.GetComponent<Canvas>();
            if (cv == null) cv = parryTr.gameObject.AddComponent<Canvas>();
            cv.renderMode = RenderMode.WorldSpace;
            cv.overrideSorting = true;
            cv.sortingOrder = 50;

            var bb = parryTr.GetComponent<Billboard>();
            if (bb != null && Camera.main != null) bb.cam = Camera.main.transform;

            for (int i = parryTr.childCount - 1; i >= 0; i--)
                Undo.DestroyObjectImmediate(parryTr.GetChild(i).gameObject);

            if (wingsSprite != null)
            {
                var wGo = new GameObject("ParryWings", typeof(RectTransform), typeof(Image));
                wGo.transform.SetParent(parryTr, false);
                var wrt = wGo.GetComponent<RectTransform>();
                wrt.anchoredPosition = new Vector2(0f, -20f);
                wrt.sizeDelta = new Vector2(210f, 108f);
                var wImg = wGo.GetComponent<Image>();
                wImg.sprite = wingsSprite;
                wImg.preserveAspect = true;
                wImg.raycastTarget = false;
            }

            if (exclSprite != null)
            {
                var eGo = new GameObject("ParryExclamation", typeof(RectTransform), typeof(Image));
                eGo.transform.SetParent(parryTr, false);
                var ert = eGo.GetComponent<RectTransform>();
                ert.anchoredPosition = new Vector2(0f, 24f);
                ert.sizeDelta = new Vector2(40f, 118f);
                var eImg = eGo.GetComponent<Image>();
                eImg.sprite = exclSprite;
                eImg.preserveAspect = true;
                eImg.raycastTarget = false;
            }

            var parryComp = tpc.GetComponent<PlayerParry>();
            if (parryComp != null)
            {
                var pSo = new SerializedObject(parryComp);
                pSo.FindProperty("spiderSenseIndicator").objectReferenceValue = parryTr.gameObject;
                pSo.ApplyModifiedPropertiesWithoutUndo();
            }
            parryTr.gameObject.SetActive(false);
            actions.Add($"Sliced INDICATOR UI@2x.png & wired ParryIndicator (wings={(wingsSprite != null)}, excl={(exclSprite != null)})");
        }

        private static void SetupQuestsAndTemplates(QuestManager activeQm, QuestData q1, List<string> actions)
        {
            const string quest2Path = "Assets/ScriptableObject/Quests/Alur1/QAlur1_Quest2.asset";
            QuestData q2 = CreateOrUpdateQuest(
                quest2Path, "alur1_quest_02", "Persiapan Berburu",
                "Gantung kembali kapak di gudang, ambil pedang Wirabaya, lalu masuki hutan selatan untuk berburu babi hutan.",
                new List<ObjectiveData>
                {
                    new ObjectiveData { objectiveId = "obj_GantungKapak", description = "Gantung kembali kapak di gudang", type = ObjectiveType.Interact, targetAmount = 1 },
                    new ObjectiveData { objectiveId = "obj_AmbilPedang", description = "Ambil pedang Wirabaya di gudang", type = ObjectiveType.Collect, targetAmount = 1 },
                    new ObjectiveData { objectiveId = "obj_CariBabi", description = "Masuki hutan selatan & temukan babi hutan", type = ObjectiveType.Reach, targetAmount = 1 },
                });

            // Siapkan template Quest Tabib & Boss Penjaga Bunga Penawar agar mudah disambungkan saat NPC Tabib sudah dimasukkan user
            CreateOrUpdateQuest(
                "Assets/ScriptableObject/Quests/Alur1/QAlur1_Quest5_Tabib.asset",
                "alur1_quest_05_tabib", "Petunjuk Tabib",
                "Temui Tabib untuk menanyakan penyakit Nenek dan lokasi bunga penawar yang dijaga binatang buas.",
                new List<ObjectiveData>
                {
                    new ObjectiveData { objectiveId = "obj_TemuiTabib", description = "Temui & bicara dengan Tabib", type = ObjectiveType.Talk, targetAmount = 1 },
                    new ObjectiveData { objectiveId = "obj_MenujuBungaBoss", description = "Pergi ke tempat bunga yang dijaga binatang buas", type = ObjectiveType.Reach, targetAmount = 1 },
                });

            CreateOrUpdateQuest(
                "Assets/ScriptableObject/Quests/Alur1/QAlur1_Quest6_Boss.asset",
                "alur1_quest_06_boss", "Penjaga Bunga Penawar",
                "Hadapi binatang buas penjaga bunga langka di arena pertarungan (pindah scene boss fight).",
                new List<ObjectiveData>
                {
                    new ObjectiveData { objectiveId = "obj_BossPenjagaBunga", description = "Kalahkan binatang buas penjaga bunga", type = ObjectiveType.Kill, targetAmount = 1 },
                });

            AssetDatabase.SaveAssets();

            if (activeQm != null)
            {
                var qdb = activeQm.GetComponent<QuestDatabase>();
                if (qdb != null)
                {
                    var q3 = AssetDatabase.LoadAssetAtPath<QuestData>("Assets/ScriptableObject/Quests/QAct1Prototype/QAct1Prototype 3.asset");
                    var q4 = AssetDatabase.LoadAssetAtPath<QuestData>("Assets/ScriptableObject/Quests/QAct1Prototype/QAct1Prototype 4.asset");
                    Undo.RecordObject(qdb, "Configure QuestDatabase Alur 1");
                    qdb.allQuests = new List<QuestData> { q1, q2 };
                    if (q3 != null) qdb.allQuests.Add(q3);
                    if (q4 != null) qdb.allQuests.Add(q4);
                    EditorUtility.SetDirty(qdb);
                    actions.Add($"Updated QuestDatabase ({qdb.allQuests.Count} quests) + prepared QAlur1_Quest5_Tabib & QAlur1_Quest6_Boss templates");
                }
            }
        }

        private static QuestData CreateOrUpdateQuest(string path, string id, string title, string desc, List<ObjectiveData> objs)
        {
            QuestData q = AssetDatabase.LoadAssetAtPath<QuestData>(path);
            if (q == null)
            {
                q = ScriptableObject.CreateInstance<QuestData>();
                AssetDatabase.CreateAsset(q, path);
            }
            q.questId = id;
            q.title = title;
            q.description = desc;
            q.objectives = objs;
            EditorUtility.SetDirty(q);
            return q;
        }

        private static GudangAxeHanger SetupGudangHangerAndSwordPreserveUserEdits(Transform keptHandKapak, List<string> actions)
        {
            var gudangGo = GameObject.Find("Gudang");
            if (gudangGo == null) return null;

            int interactLayer = LayerMask.NameToLayer("Interactable");
            if (interactLayer < 0) interactLayer = 7;

            Transform floor3 = FindChildRecursive(gudangGo.transform, "floor.003");
            float deckTopY = 33.99f;
            if (Physics.Raycast(new Vector3(-436.15f, 36.0f, 23.75f), Vector3.down, out RaycastHit fHit, 5f, (1 << 11) | (1 << 13)))
            {
                deckTopY = fHit.point.y;
            }

            // 1. GantunganKapak — PERTAHANKAN jika sudah ada & disesuaikan user!
            Transform existingHanger = gudangGo.transform.Find("GantunganKapak");
            GameObject hangerGo;
            GameObject hangVisualGo = null;
            if (existingHanger != null)
            {
                hangerGo = existingHanger.gameObject;
                // Pastikan papan & kait gantungan selalu aktif, lalu pilih visual kapak sebenarnya (bukan KaitKapak!)
                Transform exactPajangan = existingHanger.Find("KapakPajangan");
                if (exactPajangan != null) hangVisualGo = exactPajangan.gameObject;

                foreach (Transform ch in existingHanger)
                {
                    string nm = ch.name;
                    bool isMountPart = nm.IndexOf("Kait", StringComparison.OrdinalIgnoreCase) >= 0 ||
                                       nm.IndexOf("Papan", StringComparison.OrdinalIgnoreCase) >= 0 ||
                                       nm.IndexOf("Hook", StringComparison.OrdinalIgnoreCase) >= 0;
                    if (isMountPart)
                    {
                        ch.gameObject.SetActive(true);
                        continue;
                    }
                    if (hangVisualGo == null &&
                        (nm.IndexOf("Pajangan", StringComparison.OrdinalIgnoreCase) >= 0 ||
                         nm.IndexOf("Kapak", StringComparison.OrdinalIgnoreCase) >= 0 ||
                         nm.IndexOf("Axe", StringComparison.OrdinalIgnoreCase) >= 0))
                    {
                        hangVisualGo = ch.gameObject;
                    }
                }
                actions.Add($"Preserved user GantunganKapak at {hangerGo.transform.position} (visual={(hangVisualGo != null ? hangVisualGo.name : "null")})");
            }
            else
            {
                hangerGo = new GameObject("GantunganKapak");
                Undo.RegisterCreatedObjectUndo(hangerGo, "Create GantunganKapak");
                hangerGo.transform.SetParent(gudangGo.transform, true);
                hangerGo.transform.position = new Vector3(-437.70f, deckTopY + 1.18f, 24.30f);

                var board = GameObject.CreatePrimitive(PrimitiveType.Cube);
                board.name = "PapanGantungan";
                board.transform.SetParent(hangerGo.transform, false);
                board.transform.localScale = new Vector3(0.45f, 0.28f, 0.06f);
                UnityEngine.Object.DestroyImmediate(board.GetComponent<Collider>());
                ApplySimpleColor(board.GetComponent<Renderer>(), new Color(0.28f, 0.16f, 0.08f));

                hangVisualGo = new GameObject("KapakPajangan");
                hangVisualGo.transform.SetParent(hangerGo.transform, false);
                hangVisualGo.transform.localPosition = new Vector3(0.03f, -0.10f, -0.11f);
                hangVisualGo.transform.localRotation = Quaternion.Euler(0f, 0f, -25f);
                if (keptHandKapak != null)
                {
                    var mfSrc = keptHandKapak.GetComponentInChildren<MeshFilter>(true);
                    var mrSrc = keptHandKapak.GetComponentInChildren<MeshRenderer>(true);
                    if (mfSrc != null)
                    {
                        hangVisualGo.AddComponent<MeshFilter>().sharedMesh = mfSrc.sharedMesh;
                        var mr = hangVisualGo.AddComponent<MeshRenderer>();
                        if (mrSrc != null) mr.sharedMaterials = mrSrc.sharedMaterials;
                        hangVisualGo.transform.localScale = new Vector3(0.26f, 0.34f, 0.26f);
                    }
                }
                actions.Add($"Created default GantunganKapak at {hangerGo.transform.position}");
            }

            hangerGo.layer = interactLayer;
            var hCol = hangerGo.GetComponent<BoxCollider>();
            if (hCol == null)
            {
                hCol = hangerGo.AddComponent<BoxCollider>();
                hCol.center = new Vector3(0f, -0.55f, -0.35f);
                hCol.size = new Vector3(2.0f, 2.2f, 2.2f);
            }
            hCol.isTrigger = true;
            hCol.enabled = true;

            var hangerIo = hangerGo.GetComponent<InteractObject>();
            if (hangerIo == null) hangerIo = hangerGo.AddComponent<InteractObject>();
            hangerIo.interactionText = "Tekan F untuk Gantung Kapak";
            hangerIo.useAreaTrigger = true;
            hangerIo.allowBothRaycastAndTrigger = true;
            hangerIo.objectiveId = "";
            hangerIo.requireCompletedObjectiveId = "obj_BuatCampfire";
            hangerIo.enabled = true;
            if (hangerIo.onInteract == null) hangerIo.onInteract = new UnityEvent();
            ClearPersistentCalls(hangerIo.onInteract);

            var hangerComp = hangerGo.GetComponent<GudangAxeHanger>();
            if (hangerComp == null) hangerComp = hangerGo.AddComponent<GudangAxeHanger>();
            if (hangVisualGo != null)
            {
                hangerComp.hangingAxeVisual = hangVisualGo;
                foreach (var r in hangVisualGo.GetComponentsInChildren<Renderer>(true))
                {
                    if (r != null) r.enabled = true;
                }
                if (!hangerComp.isAxeHung && !hangerComp.isLockedAsDisplay)
                {
                    hangVisualGo.SetActive(false);
                }
            }
            hangerComp.interactObject = hangerIo;
            UnityEventTools.AddVoidPersistentListener(hangerIo.onInteract, hangerComp.TryHangAxe);
            EditorUtility.SetDirty(hangerGo);

            // 2. PedangWirabaya — PERTAHANKAN posisi & editan user! Hanya pastikan komponen & medievalSword rapi
            Transform existingSword = gudangGo.transform.Find("PedangWirabaya");
            GameObject swordGo;
            GameObject swordVisGo = null;
            if (existingSword != null)
            {
                swordGo = existingSword.gameObject;
                Transform sv = existingSword.Find("SwordVisual");
                if (sv != null) swordVisGo = sv.gameObject;
                else
                {
                    foreach (Transform ch in existingSword)
                    {
                        if (ch.name.IndexOf("Sword", StringComparison.OrdinalIgnoreCase) >= 0) { swordVisGo = ch.gameObject; break; }
                    }
                }
                actions.Add($"Preserved user PedangWirabaya at {swordGo.transform.position}");
            }
            else
            {
                swordGo = new GameObject("PedangWirabaya");
                Undo.RegisterCreatedObjectUndo(swordGo, "Create PedangWirabaya");
                swordGo.transform.SetParent(gudangGo.transform, true);
                swordGo.transform.position = new Vector3(-435.0f, deckTopY + 0.48f, 23.94f);

                var pedestal = GameObject.CreatePrimitive(PrimitiveType.Cube);
                pedestal.name = "StandPedang";
                pedestal.transform.SetParent(swordGo.transform, false);
                pedestal.transform.localPosition = new Vector3(0f, -0.35f, 0f);
                pedestal.transform.localScale = new Vector3(0.45f, 0.42f, 0.35f);
                UnityEngine.Object.DestroyImmediate(pedestal.GetComponent<Collider>());
                ApplySimpleColor(pedestal.GetComponent<Renderer>(), new Color(0.24f, 0.14f, 0.07f));

                swordVisGo = new GameObject("SwordVisual");
                swordVisGo.transform.SetParent(swordGo.transform, false);
                swordVisGo.transform.localPosition = new Vector3(0f, 0.08f, 0f);
                swordVisGo.transform.localRotation = Quaternion.Euler(20f, 15f, -40f);

                GameObject swordPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/8-13-2026/medievalSword.prefab");
                if (swordPrefab != null)
                {
                    GameObject sInst = PrefabUtility.InstantiatePrefab(swordPrefab) as GameObject;
                    if (sInst != null)
                    {
                        sInst.transform.SetParent(swordVisGo.transform, false);
                        sInst.transform.localPosition = Vector3.zero;
                        sInst.transform.localRotation = Quaternion.identity;
                        sInst.transform.localScale = new Vector3(0.75f, 0.75f, 0.75f);
                        foreach (var c in sInst.GetComponentsInChildren<Collider>(true)) c.enabled = false;
                    }
                }
                actions.Add($"Created default PedangWirabaya at {swordGo.transform.position}");
            }

            if (swordVisGo != null) swordVisGo.SetActive(true);
            swordGo.layer = interactLayer;
            var sCol = swordGo.GetComponent<BoxCollider>();
            if (sCol == null)
            {
                sCol = swordGo.AddComponent<BoxCollider>();
                sCol.center = Vector3.zero;
                sCol.size = new Vector3(2.0f, 2.2f, 2.2f);
            }
            sCol.isTrigger = true;
            sCol.enabled = true;

            var swordIo = swordGo.GetComponent<InteractObject>();
            if (swordIo == null) swordIo = swordGo.AddComponent<InteractObject>();
            swordIo.interactionText = "Tekan F untuk Ambil Pedang";
            swordIo.useAreaTrigger = true;
            swordIo.allowBothRaycastAndTrigger = true;
            swordIo.objectiveId = "";
            swordIo.requireCompletedObjectiveId = "obj_GantungKapak";
            swordIo.enabled = true;
            if (swordIo.onInteract == null) swordIo.onInteract = new UnityEvent();
            ClearPersistentCalls(swordIo.onInteract);

            var swordComp = swordGo.GetComponent<GudangSwordPickup>();
            if (swordComp == null) swordComp = swordGo.AddComponent<GudangSwordPickup>();
            swordComp.swordVisual = swordVisGo;
            swordComp.axeHanger = hangerComp;
            swordComp.interactObject = swordIo;
            UnityEventTools.AddVoidPersistentListener(swordIo.onInteract, swordComp.TryPickupSword);
            EditorUtility.SetDirty(swordGo);

            return hangerComp;
        }

        private static void Setup4thWallForestAndCutscene(
            StarterAssets.ThirdPersonController tpc,
            CinemachineVirtualCameraBase activeFollowVcam,
            RegionDiscoveryUI regionUi,
            List<string> actions)
        {
            GameObject fourthWallRoot = GameObject.Find("4TH WALL ------------");
            if (fourthWallRoot == null) return;

            Collider solidSouthBarrier = null;
            foreach (BoxCollider bc in fourthWallRoot.GetComponentsInChildren<BoxCollider>(true))
            {
                if (bc.isTrigger) continue;
                Vector3 ctr = bc.bounds.center;
                Vector3 sz = bc.bounds.size;
                if (sz.x > 100f && ctr.z < 0f && ctr.z > -18f)
                {
                    solidSouthBarrier = bc;
                    bc.enabled = true;
                    break;
                }
            }

            var uiSysRoot = GameObject.Find("UI / SYSTEM ---------------------");
            GameObject fCamGo = GameObject.Find("ForestIntroCamera");
            if (fCamGo == null)
            {
                fCamGo = new GameObject("ForestIntroCamera");
                Undo.RegisterCreatedObjectUndo(fCamGo, "Create ForestIntroCamera");
                if (uiSysRoot != null) fCamGo.transform.SetParent(uiSysRoot.transform, true);
            }

            float forestY = SampleTerrainY(-447.0f, -16.0f, 34.4f);
            Vector3 camPos = new Vector3(-443.2f, forestY + 3.4f, -8.5f);
            Vector3 lookPos = new Vector3(-448.2f, forestY + 1.15f, -31.0f);
            fCamGo.transform.SetPositionAndRotation(camPos, Quaternion.LookRotation((lookPos - camPos).normalized));

            var fVcam = fCamGo.GetComponent<CinemachineVirtualCamera>();
            if (fVcam == null) fVcam = Undo.AddComponent<CinemachineVirtualCamera>(fCamGo);
            fVcam.Priority = 0;
            fVcam.m_Lens.FieldOfView = 52f;
            fVcam.Follow = null;
            fVcam.LookAt = null;
            EditorUtility.SetDirty(fVcam);

            Transform oldGate = fourthWallRoot.transform.Find("ForestEntryGate");
            if (oldGate != null) Undo.DestroyObjectImmediate(oldGate.gameObject);

            GameObject gateGo = new GameObject("ForestEntryGate");
            Undo.RegisterCreatedObjectUndo(gateGo, "Create ForestEntryGate");
            gateGo.transform.SetParent(fourthWallRoot.transform, true);
            gateGo.transform.position = new Vector3(-442.0f, forestY + 2.5f, -9.6f);
            gateGo.layer = 0;

            var gateCol = gateGo.AddComponent<BoxCollider>();
            gateCol.isTrigger = true;
            gateCol.center = Vector3.zero;
            gateCol.size = new Vector3(72f, 12f, 5.2f);

            var cutscene = gateGo.AddComponent<ForestEntryCutscene>();
            cutscene.solidBarrierCollider = solidSouthBarrier;
            cutscene.cutsceneTriggerCollider = gateCol;
            cutscene.forestCamera = fVcam;
            cutscene.forestCameraPriority = 115;
            cutscene.gameplayFollowCamera = activeFollowVcam;
            cutscene.forestWalkTarget = new Vector3(-447.0f, forestY, -16.2f);
            cutscene.walkSpeed = 2.15f;
            cutscene.postBannerHoldSeconds = 2.6f;
            cutscene.regionHeader = "WILAYAH: DITEMUKAN";
            cutscene.regionAksara = "ꦲꦭꦱ꧀ ꦮꦤꦒꦶꦫꦶ";
            cutscene.regionLatin = "ALAS WANAGIRI";
            cutscene.regionSubtitle = "Hutan Belantara — Sarang Babi Hutan Liar";
            cutscene.completeObjectiveId = "obj_CariBabi";
            cutscene.cookedObjectiveId = "obj_NyalakanApi";

            // Sambungkan root rumah & gudang untuk optimalisasi collider saat Wirabaya masuk hutan
            var optRoots = new List<Transform>();
            var nenekHome = GameObject.Find("whereIsNenekHome");
            if (nenekHome != null) optRoots.Add(nenekHome.transform);
            var gudang = GameObject.Find("Gudang");
            if (gudang != null) optRoots.Add(gudang.transform);
            cutscene.houseRootsToOptimize = optRoots.ToArray();

            EditorUtility.SetDirty(gateGo);
            actions.Add($"Configured ForestEntryCutscene + home optimization ({optRoots.Count} house/gudang roots disabled while fighting in forest)");
        }

        private static void SetupForestBoarsCookingAndCombatBalance(StarterAssets.ThirdPersonController tpc, List<string> actions)
        {
            // Seimbangkan damage player & musuh agar tidak terlalu sakit
            if (tpc != null)
            {
                var pStatus = tpc.GetComponent<PlayerStatus>();
                if (pStatus != null)
                {
                    Undo.RecordObject(pStatus, "Balance PlayerStatus damage");
                    pStatus.maxHealth = 100f;
                    pStatus.damage1 = 12f;
                    pStatus.damage2 = 18f;
                    EditorUtility.SetDirty(pStatus);
                }
            }

            GameObject aliveRoot = GameObject.Find("ALIVE ---------------------");
            Transform boarsParent = aliveRoot != null ? aliveRoot.transform.Find("ForestBoars") : null;
            if (boarsParent == null)
            {
                var bpGo = new GameObject("ForestBoars");
                Undo.RegisterCreatedObjectUndo(bpGo, "Create ForestBoars group");
                if (aliveRoot != null) bpGo.transform.SetParent(aliveRoot.transform, false);
                boarsParent = bpGo.transform;
            }

            GameObject boarPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/EnemyBoar.prefab");
            GameObject rawMeatPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Items/Prototype/RawMeatDropPrototype.prefab");
            Vector2[] boarXZ = new[]
            {
                new Vector2(-446.26f, -36.57f),
                new Vector2(-448.71f, -37.51f),
                new Vector2(-450.91f, -36.44f),
            };

            if (boarPrefab != null)
            {
                for (int i = 0; i < boarXZ.Length; i++)
                {
                    string bName = $"EnemyBoar_Forest_{i + 1}";
                    Transform ex = boarsParent.Find(bName);
                    if (ex != null) Undo.DestroyObjectImmediate(ex.gameObject);

                    GameObject bGo = PrefabUtility.InstantiatePrefab(boarPrefab) as GameObject;
                    if (bGo == null) continue;
                    bGo.name = bName;
                    bGo.transform.SetParent(boarsParent, true);

                    float by = SampleTerrainY(boarXZ[i].x, boarXZ[i].y, 35.3f);
                    bGo.transform.position = new Vector3(boarXZ[i].x, by + 0.05f, boarXZ[i].y);
                    bGo.transform.rotation = Quaternion.Euler(0f, 15f * i, 0f);

                    var eAi = bGo.GetComponent<EnemyAI>();
                    if (eAi != null)
                    {
                        eAi.maxHealth = 35f;
                        eAi.attackInterval = 3.8f;
                        eAi.deathObjectiveId = "obj_KalahkanBabi";
                        eAi.requireTakedownObjectiveId = "";
                        if (rawMeatPrefab != null) eAi.dropPrefab = rawMeatPrefab;
                        eAi.dropAmount = 1;
                        eAi.obstacleLayer = (1 << 12);
                        EditorUtility.SetDirty(eAi);
                    }
                    foreach (var ew in bGo.GetComponentsInChildren<EnemyWeapon>(true))
                    {
                        ew.damage = 6f;
                        ew.hitCooldown = 0.85f;
                        EditorUtility.SetDirty(ew);
                    }
                    EditorUtility.SetDirty(bGo);
                }
                actions.Add("Balanced 3 Forest EnemyBoar (HP=35, Boar damage=6/0.85s, Player damage=12/18)");
            }

            // Tiang Pembakaran + Daging Dummy pada CampfireBuilder/FinalMesh
            var cb = UnityEngine.Object.FindFirstObjectByType<CampfireBlueprint>(FindObjectsInactive.Include);
            if (cb != null && cb.finalCampfire != null)
            {
                GameObject fm = cb.finalCampfire;
                var cookAct = fm.GetComponent<CampfireAction>();
                if (cookAct == null) cookAct = Undo.AddComponent<CampfireAction>(fm);
                cookAct.requiredItemName = "dagingmentah";
                cookAct.completeObjectiveId = "obj_NyalakanApi";
                cookAct.nextSceneName = "";
                cookAct.consumeItemOnSuccess = true;
                cookAct.roastDuration = 1.4f;

                Vector3 fireWorldPos = cb.transform.position;
                var dmgTr = fm.transform.Find("FireDamageTrigger");
                if (dmgTr != null) fireWorldPos = dmgTr.position;

                // Buat TiangPembakaran di sisi api unggun
                Transform oldStand = fm.transform.Find("TiangPembakaran");
                if (oldStand != null) Undo.DestroyObjectImmediate(oldStand.gameObject);

                GameObject standRoot = new GameObject("TiangPembakaran");
                Undo.RegisterCreatedObjectUndo(standRoot, "Create TiangPembakaran");
                standRoot.transform.SetParent(fm.transform, true);
                standRoot.transform.position = fireWorldPos;
                standRoot.transform.rotation = Quaternion.identity;

                // Dua tiang penyangga kanan & kiri api + palang horizontal di atas bara
                CreateWoodenPart(standRoot.transform, "TiangKiri", new Vector3(-0.72f, 0.25f, 0f), new Vector3(0.08f, 1.05f, 0.08f), new Color(0.28f, 0.16f, 0.08f), Quaternion.Euler(0f, 0f, -8f));
                CreateWoodenPart(standRoot.transform, "TiangKanan", new Vector3(0.72f, 0.25f, 0f), new Vector3(0.08f, 1.05f, 0.08f), new Color(0.28f, 0.16f, 0.08f), Quaternion.Euler(0f, 0f, 8f));
                CreateWoodenPart(standRoot.transform, "PalangPembakaran", new Vector3(0f, 0.65f, 0f), new Vector3(1.60f, 0.055f, 0.055f), new Color(0.32f, 0.19f, 0.10f), Quaternion.identity);

                // Dummy daging mentah (merah muda daging) & dummy daging matang (cokelat panggang) menempel di palang
                GameObject rawDummy = CreateWoodenPart(standRoot.transform, "DagingMentahDummy", new Vector3(0f, 0.64f, 0f), new Vector3(0.34f, 0.20f, 0.20f), new Color(0.76f, 0.22f, 0.20f), Quaternion.Euler(10f, 25f, 0f));
                Material rawMatAsset = AssetDatabase.LoadAssetAtPath<Material>("Assets/Prefabs/Items/Prototype/RawMeatMat.mat");
                if (rawMatAsset != null && rawDummy.GetComponent<Renderer>() != null) rawDummy.GetComponent<Renderer>().sharedMaterial = rawMatAsset;
                rawDummy.SetActive(false);

                GameObject cookedDummy = CreateWoodenPart(standRoot.transform, "DagingMatangDummy", new Vector3(0f, 0.64f, 0f), new Vector3(0.34f, 0.20f, 0.20f), new Color(0.45f, 0.22f, 0.09f), Quaternion.Euler(10f, 25f, 0f));
                Material cookedMatAsset = AssetDatabase.LoadAssetAtPath<Material>("Assets/Prefabs/Items/Prototype/CookedMeatMat 1.mat");
                if (cookedMatAsset != null && cookedDummy.GetComponent<Renderer>() != null) cookedDummy.GetComponent<Renderer>().sharedMaterial = cookedMatAsset;
                cookedDummy.SetActive(false);

                cookAct.roastingStandRoot = standRoot;
                cookAct.rawMeatDummyOnSpit = rawDummy;
                cookAct.cookedMeatDummyOnSpit = cookedDummy;
                ParticleSystem smokePs = null;
                foreach (var ps in fm.GetComponentsInChildren<ParticleSystem>(true))
                {
                    if (ps.name.IndexOf("Smoke", StringComparison.OrdinalIgnoreCase) >= 0) { smokePs = ps; break; }
                }
                cookAct.roastSmokeFx = smokePs;
                EditorUtility.SetDirty(cookAct);

                int interactLayer = LayerMask.NameToLayer("Interactable");
                if (interactLayer < 0) interactLayer = 7;

                Transform cookSpotTr = fm.transform.Find("CookMeatTrigger");
                if (cookSpotTr != null) Undo.DestroyObjectImmediate(cookSpotTr.gameObject);

                GameObject cookGo = new GameObject("CookMeatTrigger");
                Undo.RegisterCreatedObjectUndo(cookGo, "Create CookMeatTrigger");
                cookGo.transform.SetParent(fm.transform, true);
                cookGo.transform.position = fireWorldPos;
                cookGo.layer = interactLayer;

                var sc = cookGo.AddComponent<SphereCollider>();
                sc.isTrigger = true;
                sc.radius = 2.4f;

                var cookIo = cookGo.AddComponent<InteractObject>();
                cookIo.interactionText = "Tekan F untuk Bakar Daging";
                cookIo.useAreaTrigger = true;
                cookIo.allowBothRaycastAndTrigger = true;
                cookIo.objectiveId = "";
                cookIo.requireCompletedObjectiveId = "obj_AmbilBabi";
                if (cookIo.onInteract == null) cookIo.onInteract = new UnityEvent();
                ClearPersistentCalls(cookIo.onInteract);
                UnityEventTools.AddVoidPersistentListener(cookIo.onInteract, cookAct.TryCookMeat);
                EditorUtility.SetDirty(cookGo);

                actions.Add($"Built TiangPembakaran + DagingMentahDummy/DagingMatangDummy on FinalMesh at {fireWorldPos}");
            }

            // Hanya bake NavMesh kalau belum punya data (menghemat ~65 detik pada re-run!)
            var surface = UnityEngine.Object.FindFirstObjectByType<NavMeshSurface>(FindObjectsInactive.Include);
            if (surface == null)
            {
                var terrain = UnityEngine.Object.FindFirstObjectByType<Terrain>(FindObjectsInactive.Exclude);
                GameObject host = terrain != null ? terrain.gameObject : GameObject.Find("ENVIRONMENT ----------------");
                if (host != null)
                {
                    surface = Undo.AddComponent<NavMeshSurface>(host);
                    surface.collectObjects = CollectObjects.All;
                    surface.layerMask = (1 << 11) | (1 << 12) | (1 << 13);
                    surface.useGeometry = NavMeshCollectGeometry.PhysicsColliders;
                }
            }
            if (surface != null && surface.navMeshData == null)
            {
                surface.BuildNavMesh();
                EditorUtility.SetDirty(surface);
                actions.Add($"Built NavMeshSurface on {surface.name}");
            }
        }

        public static void LowerBgmVolumes(List<string> actions)
        {
            var audioMgr = UnityEngine.Object.FindFirstObjectByType<AudioManager>(FindObjectsInactive.Include);
            if (audioMgr != null)
            {
                var amSo = new SerializedObject(audioMgr);
                amSo.Update();
                amSo.FindProperty("bgmMasterVolume").floatValue = 0.22f;
                amSo.FindProperty("sfxMasterVolume").floatValue = 0.90f;
                var bgmArr = amSo.FindProperty("bgmSounds");
                if (bgmArr != null && bgmArr.isArray)
                {
                    for (int i = 0; i < bgmArr.arraySize; i++)
                    {
                        var elem = bgmArr.GetArrayElementAtIndex(i);
                        var volProp = elem.FindPropertyRelative("volume");
                        if (volProp != null && volProp.floatValue > 0.45f)
                        {
                            volProp.floatValue = 0.40f;
                        }
                    }
                }
                amSo.ApplyModifiedProperties();
                EditorUtility.SetDirty(audioMgr);
            }

            // Kecilkan juga AudioSource looping lingkungan seperti suara laut/angin yang semula 1.0
            int tunedSources = 0;
            var allAudio = UnityEngine.Object.FindObjectsByType<AudioSource>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            foreach (var src in allAudio)
            {
                if (src == null) continue;
                if (src.loop && src.volume > 0.30f)
                {
                    Undo.RecordObject(src, "Lower looping ambient/BGM AudioSource volume");
                    src.volume = 0.22f;
                    EditorUtility.SetDirty(src);
                    tunedSources++;
                }
            }
            actions.Add($"Lowered BGM volume (AudioManager.bgmMasterVolume=0.22, tuned {tunedSources} looping AudioSources to 0.22)");
        }

        private static GameObject CreateWoodenPart(Transform parent, string name, Vector3 localPos, Vector3 scale, Color color, Quaternion rot)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localRotation = rot;
            go.transform.localScale = scale;
            UnityEngine.Object.DestroyImmediate(go.GetComponent<Collider>());
            ApplySimpleColor(go.GetComponent<Renderer>(), color);
            return go;
        }

        private static float SampleTerrainY(float x, float z, float fallbackY)
        {
            if (Physics.Raycast(new Vector3(x, fallbackY + 12f, z), Vector3.down, out RaycastHit hit, 30f, 1 << 11))
            {
                return hit.point.y;
            }
            if (Terrain.activeTerrain != null)
            {
                return Terrain.activeTerrain.SampleHeight(new Vector3(x, 0f, z)) + Terrain.activeTerrain.transform.position.y;
            }
            return fallbackY;
        }

        public static void ApplySimpleColor(Renderer r, Color c)
        {
            if (r == null) return;
            Shader sh = Shader.Find("Universal Render Pipeline/Lit");
            if (sh == null) sh = Shader.Find("Standard");
            if (sh == null) return;
            var mat = new Material(sh);
            mat.color = c;
            r.sharedMaterial = mat;
        }

        public static Transform FindChildRecursive(Transform root, string exactName)
        {
            if (root == null) return null;
            foreach (Transform t in root.GetComponentsInChildren<Transform>(true))
            {
                if (t.name == exactName) return t;
            }
            return null;
        }

        public static void ClearPersistentCalls(UnityEvent evt)
        {
            if (evt == null) return;
            for (int i = evt.GetPersistentEventCount() - 1; i >= 0; i--)
            {
                UnityEventTools.RemovePersistentListener(evt, i);
            }
        }
    }
}
