using System;
using System.Collections.Generic;
using Cinemachine;
using TMPro;
using Unity.AI.Navigation;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Wirabaya.EditorTools
{
    /// <summary>
    /// Builder otomatis untuk Assets/Alur/Tutorial.unity:
    /// - Mengikuti struktur Tutorial_Playground.unity & disesuaikan ke alur Prolog Sensei:
    ///   Bicara Sensei 1 -> Tes WASD -> Tes Sprint -> Tes Jump -> Parkour 5 Tahapan (Obstacle1..5)
    ///   -> Nyusun Api Unggun (dengan Guard Pengganggu) -> Bicara Sensei 2 -> Stealth Takedown [E]
    ///   -> Bicara Sensei 3 -> Tarik Pedang [R] & Parry [Klik Kanan] -> Bicara Sensei 4
    ///   -> Battle 3 Guard Samsak (Quick/Heavy/Parry/Lock/Charge/Skill B & V) -> Bicara Sensei 5 -> Transisi ke Alur 1.
    /// </summary>
    public static class TutorialSceneWiringTool
    {
        public const string TutorialScenePath = "Assets/Alur/Tutorial.unity";
        public const string Alur1ScenePath = "Assets/Alur/Alur 1.unity";
        private const string SenseiPrefabPath = "Assets/8-12-2026/Warrior Idle (1).fbx";
        private const string SenseiFallbackPrefabPath = "Assets/8-12-2026/SENSEI.prefab";
        private const string GuardPrefabPath = "Assets/Prefabs/Guard.prefab";
        private const string EnemyPrefabPath = "Assets/Prefabs/Enemy.prefab";
        private const string WoodPrefabPath = "Assets/Prefabs/Items/SpawnWood.prefab";

        private static GameObject ResolveTutorialEnemyPrefab()
        {
            var g = AssetDatabase.LoadAssetAtPath<GameObject>(GuardPrefabPath);
            if (g != null) return g;
            return AssetDatabase.LoadAssetAtPath<GameObject>(EnemyPrefabPath);
        }

        [MenuItem("Wirabaya/Quests/Setup Tutorial Full Flow (Sensei + All Features + 3 Guard)")]
        public static void MenuSetupTutorialFull()
        {
            Debug.Log("[TutorialSceneWiringTool] " + ApplyTutorialFullSetup());
        }

        [MenuItem("Wirabaya/Quests/Restore Original Tutorial Lighting")]
        public static void MenuRestoreOriginalTutorialLighting()
        {
            Debug.Log("[TutorialSceneWiringTool] " + RestoreOriginalLightingOnly());
        }

        public static string RestoreOriginalLightingOnly()
        {
            if (EditorApplication.isPlaying)
                return "{\"status\":\"error\",\"error\":\"Hentikan Play Mode terlebih dahulu.\"}";

            var scene = SceneManager.GetActiveScene();
            if (!scene.IsValid())
                return "{\"status\":\"error\",\"error\":\"Scene aktif tidak valid.\"}";

            if (!string.Equals(scene.path, TutorialScenePath, StringComparison.OrdinalIgnoreCase))
            {
                if (scene.isDirty)
                {
                    return "{\"status\":\"error\",\"error\":\"Scene aktif (" + Esc(scene.name) + ") masih memiliki perubahan belum tersimpan. Simpan atau tutup terlebih dahulu.\"}";
                }
                scene = EditorSceneManager.OpenScene(TutorialScenePath, OpenSceneMode.Single);
                if (!scene.IsValid())
                    return "{\"status\":\"error\",\"error\":\"Gagal membuka Assets/Alur/Tutorial.unity.\"}";
            }

            bool wasDirtyBefore = scene.isDirty;
            var actions = new List<string>();
            int undoGroup = Undo.GetCurrentGroup();
            Undo.SetCurrentGroupName("Restore Original Tutorial Lighting");

            RestoreOriginalTutorialLighting(actions);
            RemoveExtraTutorialLightingObjects(actions);

            Undo.CollapseUndoOperations(undoGroup);
            EditorSceneManager.MarkSceneDirty(scene);
            if (!wasDirtyBefore)
            {
                EditorSceneManager.SaveScene(scene);
                AssetDatabase.SaveAssets();
                actions.Add($"Saved {TutorialScenePath}");
            }
            else
            {
                actions.Add("Scene had unsaved edits (e.g. Guard/Sword Guard); left dirty so Ctrl+S stays under your control");
            }

            return "{\"status\":\"ok\",\"scene\":\"" + Esc(scene.name) + "\",\"wasDirtyBefore\":" + (wasDirtyBefore ? "true" : "false") +
                   ",\"actions\":[\"" + string.Join("\",\"", actions.ConvertAll(Esc)) + "\"]}";
        }

        public static string ApplyTutorialFullSetup()
        {
            if (EditorApplication.isPlaying)
                return "{\"status\":\"error\",\"error\":\"Hentikan Play Mode terlebih dahulu.\"}";

            var scene = SceneManager.GetActiveScene();
            if (!scene.IsValid())
                return "{\"status\":\"error\",\"error\":\"Scene aktif tidak valid.\"}";

            if (!string.Equals(scene.path, TutorialScenePath, StringComparison.OrdinalIgnoreCase))
            {
                if (scene.isDirty)
                {
                    return "{\"status\":\"error\",\"error\":\"Scene aktif (" + Esc(scene.name) + ") masih memiliki perubahan belum tersimpan. Simpan atau tutup perubahan scene aktif terlebih dahulu agar tidak hilang.\"}";
                }
                scene = EditorSceneManager.OpenScene(TutorialScenePath, OpenSceneMode.Single);
                if (!scene.IsValid())
                    return "{\"status\":\"error\",\"error\":\"Gagal membuka Assets/Alur/Tutorial.unity.\"}";
            }

            var actions = new List<string>();
            int undoGroup = Undo.GetCurrentGroup();
            Undo.SetCurrentGroupName("Setup Tutorial Full Flow");

            EnsureBuildSettingsScenes(actions);
            EnsureFolder("Assets/ScriptableObject/Quests/Tutorial");
            EnsureFolder("Assets/ScriptableObject/Dialogue/Tutorial");
            EnsureFolder("Assets/ScriptableObject/Items/Tutorial");

            // 1. Rapikan GameManager/DialogueManager duplikat, hapus dummy VCam di root PlayerArmature, nonaktifkan SnapTrapSkill (R), & pastikan GroundLayers valid
            var tpc = FindPreferredActive<StarterAssets.ThirdPersonController>();
            var qm = CleanAndGetActiveQuestManager(tpc, actions);
            tpc = FindPreferredActive<StarterAssets.ThirdPersonController>();
            ConfigurePlayerForTutorial(tpc, actions);

            // 2. Aktifkan PlayerManager/Canvas, rapikan Font Cinzel + Caudex + Aksara Jawa, ScreenFader, & Alur-1 Banners
            Alur1ExtendedWiring.EnsureAllFontsAndApplyToScene(out var javaFont, out var cinzelFont, out var caudexFont, actions);
            Canvas playerCanvas = EnsurePlayerCanvasAndUiIntegrity(tpc, qm, actions);
            EnsureScreenFader(playerCanvas, actions);
            Alur1ExtendedWiring.SetupPlayerSwordAndFingerIK(tpc, actions);
            Alur1ExtendedWiring.SetupParryIndicator(tpc, actions);
            EnsureSwordStartsLocked(tpc);

            // 3. Buat Quest & 5 DialogueData Sensei (samakan jumlah kayu dengan woodPieces CampfireBuilder!)
            var tutCampfire = UnityEngine.Object.FindFirstObjectByType<CampfireBlueprint>(FindObjectsInactive.Include);
            int woodTarget = tutCampfire != null && tutCampfire.woodPieces != null && tutCampfire.woodPieces.Length > 0
                ? tutCampfire.woodPieces.Length
                : 5;

            QuestData tutQuest = BuildTutorialQuestAndDialogues(
                woodTarget,
                out DialogueData d1, out DialogueData d2, out DialogueData d3, out DialogueData d4, out DialogueData d5,
                actions);

            WireQuestManagerAndSceneExit(qm, tutQuest, actions);

            // 4. Attach TutorialFeatureCoach + bangun Hint Card + Alur-1 ChapterBannerUI, RegionDiscoveryUI, & Stage Toast
            AttachTutorialFeatureCoach(qm, playerCanvas, javaFont, cinzelFont, caudexFont, actions);

            // 5. Setup 5 Pos SENSEI berpindah-pindah + Animator + nonaktifkan NPC lama (Ch36) & sisa trigger Alur 1
            SetupMovingSenseiStations(tpc, d1, d2, d3, d4, d5, actions);
            DisableAlur1Leftovers(actions);

            // 6. Setup Parkour 5 Tahapan pada Obstacle1..Obstacle5
            SetupParkourObstacles(actions);

            // 7. Setup Nyusun Api Unggun + Kayu sesuai jumlah woodPieces + Guard Pengganggu
            SetupNyusunWithDisruptor(woodTarget, actions);

            // 8. Setup Guard Stealth [E], Guard Parry [R + Klik Kanan], & 3 Guard Samsak Battle
            SetupStealthParryAndThreeBattleGuards(actions);

            // 9. Sempurnakan Pelataran Tutorial (Lighting Toon, Cliff Backdrop, Obor Api, Pepohonan, Rumput, Jalan Batu, & VFX)
            DecorateTutorialCourtyard(actions);

            // 10. Bake NavMeshSurface di area TUTORIAL GORUND & atur Audio/BGM Tutorial
            EnsureAndBakeTutorialNavMesh(actions);
            Alur1ExtendedWiring.LowerBgmVolumes(actions);
            TuneTutorialAmbienceAudio(actions);

            // Pastikan FadePanel selalu berada di sibling paling akhir PlayerManager/Canvas agar menutupi seluruh UI saat fade
            if (playerCanvas != null)
            {
                Transform fp = playerCanvas.transform.Find("FadePanel");
                if (fp != null) fp.SetAsLastSibling();
            }

            Undo.CollapseUndoOperations(undoGroup);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            actions.Add($"Saved {TutorialScenePath}");

            return "{\"status\":\"ok\",\"scene\":\"" + Esc(scene.name) + "\",\"actions\":[\"" +
                   string.Join("\",\"", actions.ConvertAll(Esc)) + "\"]}";
        }

        public static string InspectTutorialScene()
        {
            var sb = new System.Text.StringBuilder();
            var scene = SceneManager.GetActiveScene();
            sb.Append("{\"scene\":\"").Append(Esc(scene.path)).Append("\",");

            sb.Append("\"canvases\":[");
            var canvases = UnityEngine.Object.FindObjectsByType<Canvas>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            for (int i = 0; i < canvases.Length; i++)
            {
                var c = canvases[i];
                if (i > 0) sb.Append(",");
                var sc = c.GetComponent<CanvasScaler>();
                sb.Append("{");
                sb.Append("\"path\":\"").Append(Esc(GetPath(c.transform))).Append("\",");
                sb.Append("\"active\":").Append(c.gameObject.activeInHierarchy ? "true" : "false").Append(",");
                sb.Append("\"enabled\":").Append(c.enabled ? "true" : "false").Append(",");
                sb.Append("\"mode\":\"").Append(c.renderMode.ToString()).Append("\",");
                sb.Append("\"sortOrder\":").Append(c.sortingOrder).Append(",");
                sb.Append("\"lscale\":[").Append(c.transform.localScale.x.ToString("0.###")).Append(",").Append(c.transform.localScale.y.ToString("0.###")).Append(",").Append(c.transform.localScale.z.ToString("0.###")).Append("],");
                sb.Append("\"scaler\":\"").Append(sc != null ? sc.uiScaleMode.ToString() + " ref=" + sc.referenceResolution : "none").Append("\"");
                sb.Append("}");
            }
            sb.Append("],");

            sb.Append("\"mainCanvasTree\":[");
            var pm = GameObject.Find("PlayerManager");
            Transform mainCv = pm != null ? pm.transform.Find("Canvas") : null;
            if (mainCv != null)
            {
                var lines = new List<string>();
                DumpUiNode(mainCv, 0, lines);
                for (int i = 0; i < lines.Count; i++)
                {
                    if (i > 0) sb.Append(",");
                    sb.Append("\"").Append(Esc(lines[i])).Append("\"");
                }
            }
            sb.Append("],");

            sb.Append("\"uiSysCanvasAndManagers\":[");
            var miscLines = new List<string>();
            var uiSysCv = GameObject.Find("UI / SYSTEM ---------------------/Canvas");
            if (uiSysCv != null)
            {
                miscLines.Add("UI_SYS_CANVAS:");
                foreach (Transform ch in uiSysCv.transform)
                    miscLines.Add($"  - {ch.name} act={ch.gameObject.activeSelf}");
            }
            var dmAll = UnityEngine.Object.FindObjectsByType<DialogueManager>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            foreach (var d in dmAll)
                miscLines.Add($"DM: {GetPath(d.transform)} act={d.gameObject.activeSelf} inH={d.gameObject.activeInHierarchy} en={d.enabled}");
            var vcamOnRoot = GameObject.Find("PlayerArmature")?.GetComponent<CinemachineVirtualCameraBase>();
            miscLines.Add($"PlayerArmature root VCam={(vcamOnRoot != null ? vcamOnRoot.GetType().Name : "none")}");
            var gm = GameObject.Find("Sword Guard");
            if (gm != null)
            {
                miscLines.Add($"SCENE_SWORD_GUARD root active={gm.activeSelf} pos={gm.transform.position.ToString("F2")} rot={gm.transform.eulerAngles.ToString("F1")} scale={gm.transform.localScale.ToString("F2")}");
                DumpUiNode(gm.transform, 1, miscLines);
            }
            var am = UnityEngine.Object.FindFirstObjectByType<AudioManager>(FindObjectsInactive.Include);
            if (am != null)
            {
                var amSo = new SerializedObject(am);
                var bgmA = amSo.FindProperty("bgmSounds");
                if (bgmA != null && bgmA.isArray)
                    for (int i = 0; i < bgmA.arraySize; i++)
                    {
                        var el = bgmA.GetArrayElementAtIndex(i);
                        miscLines.Add($"AudioBGM[{i}]: name={el.FindPropertyRelative("name")?.stringValue} clip={(el.FindPropertyRelative("clip")?.objectReferenceValue != null ? el.FindPropertyRelative("clip").objectReferenceValue.name : "null")}");
                    }
            }
            var tg = GameObject.Find("TUTORIAL GORUND");
            if (tg != null)
            {
                foreach (Transform ch in tg.transform)
                {
                    if (ch.name.Contains("wall") || ch.name.Contains("Cube")) continue;
                    var r = ch.GetComponentInChildren<Renderer>(true);
                    miscLines.Add($"TG: {ch.name} pos={ch.position.ToString("F1")} b={(r != null ? r.bounds.center.ToString("F1") + "/" + r.bounds.size.ToString("F1") : "no-ren")} ch={ch.childCount}");
                }
            }
            var compC = GameObject.Find("ENVIRONMENT ----------------")?.transform.Find("Composition_C");
            if (compC != null)
            {
                miscLines.Add($"Composition_C ch={compC.childCount} pos={compC.position.ToString("F1")}");
                foreach (Transform ch in compC) miscLines.Add($"  CompC: {ch.name} act={ch.gameObject.activeSelf} pos={ch.position.ToString("F1")}");
            }
            for (int i = 0; i < miscLines.Count; i++)
            {
                if (i > 0) sb.Append(",");
                sb.Append("\"").Append(Esc(miscLines[i])).Append("\"");
            }
            sb.Append("],");

            sb.Append("\"senseiAnimators\":[");
            var animList = new List<string>();
            foreach (string nm in new[] { "SENSEI", "SENSEI_Pos1", "NPC" })
            {
                var allTr = Resources.FindObjectsOfTypeAll<Transform>();
                foreach (var tr in allTr)
                {
                    if (!tr.gameObject.scene.IsValid() || tr.name != nm) continue;
                    var a = tr.GetComponentInChildren<Animator>(true);
                    string ctrl = a != null && a.runtimeAnimatorController != null ? a.runtimeAnimatorController.name : "null";
                    int clips = a != null && a.runtimeAnimatorController != null ? a.runtimeAnimatorController.animationClips.Length : -1;
                    string av = a != null && a.avatar != null ? (a.avatar.name + "(human=" + a.avatar.isHuman + ",valid=" + a.avatar.isValid + ")") : "null";
                    animList.Add($"{GetPath(tr)} active={tr.gameObject.activeInHierarchy} hasAnim={(a != null)} ctrl={ctrl} clips={clips} av={av} hasRootMotion={(a != null && a.applyRootMotion)} culling={(a != null ? a.cullingMode.ToString() : "-")}");
                }
            }
            for (int i = 0; i < animList.Count; i++)
            {
                if (i > 0) sb.Append(",");
                sb.Append("\"").Append(Esc(animList[i])).Append("\"");
            }
            sb.Append("],");

            sb.Append("\"sceneEnv\":[");
            var envList = new List<string>();
            foreach (var r in scene.GetRootGameObjects())
            {
                envList.Add($"ROOT: {r.name} (active={r.activeSelf}, children={r.transform.childCount})");
                if (r.name.Contains("ENVIRONMENT") || r.name.Contains("TUTORIAL") || r.name.Contains("UI") || r.name == "AudioManager" || r.name == "ALIVE ---------------------")
                {
                    foreach (Transform ch in r.transform)
                    {
                        var ren = ch.GetComponentInChildren<Renderer>(true);
                        string bStr = ren != null ? $"bounds={ren.bounds.center.ToString("F1")}/{ren.bounds.size.ToString("F1")}" : "";
                        envList.Add($"  - {ch.name} (active={ch.gameObject.activeSelf}, ch={ch.childCount}) {bStr}");
                    }
                }
            }
            for (int i = 0; i < envList.Count; i++)
            {
                if (i > 0) sb.Append(",");
                sb.Append("\"").Append(Esc(envList[i])).Append("\"");
            }
            sb.Append("],");

            sb.Append("\"lighting\":{");
            sb.Append("\"isDirty\":").Append(scene.isDirty ? "true" : "false").Append(",");
            sb.Append("\"ambientMode\":\"").Append(RenderSettings.ambientMode.ToString()).Append("\",");
            sb.Append("\"ambientSky\":\"").Append(RenderSettings.ambientSkyColor.ToString("F3")).Append("\",");
            sb.Append("\"ambientEquator\":\"").Append(RenderSettings.ambientEquatorColor.ToString("F3")).Append("\",");
            sb.Append("\"ambientGround\":\"").Append(RenderSettings.ambientGroundColor.ToString("F3")).Append("\",");
            sb.Append("\"subtractiveShadow\":\"").Append(RenderSettings.subtractiveShadowColor.ToString("F3")).Append("\",");
            sb.Append("\"fog\":").Append(RenderSettings.fog ? "true" : "false").Append(",");
            sb.Append("\"skybox\":\"").Append(Esc(RenderSettings.skybox != null ? RenderSettings.skybox.name : "null")).Append("\",");
            sb.Append("\"lightingData\":\"").Append(Esc(Lightmapping.lightingDataAsset != null ? Lightmapping.lightingDataAsset.name : "null")).Append("\",");
            sb.Append("\"lightingSettings\":\"").Append(Esc(Lightmapping.lightingSettings != null ? Lightmapping.lightingSettings.name : "null")).Append("\",");
            sb.Append("\"lights\":[");
            var allLights = UnityEngine.Object.FindObjectsByType<Light>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            for (int i = 0; i < allLights.Length; i++)
            {
                var l = allLights[i];
                if (i > 0) sb.Append(",");
                sb.Append("\"")
                  .Append(Esc($"{GetPath(l.transform)} type={l.type} act={l.gameObject.activeInHierarchy} en={l.enabled} int={l.intensity:0.##} temp={(l.useColorTemperature ? l.colorTemperature.ToString("0") : "off")} col={l.color.ToString("F2")} lrot={l.transform.localRotation.ToString("F4")} leuler={l.transform.localEulerAngles.ToString("F2")}"))
                  .Append("\"");
            }
            sb.Append("],\"volumes\":[");
            var allVols = UnityEngine.Object.FindObjectsByType<UnityEngine.Rendering.Volume>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            for (int i = 0; i < allVols.Length; i++)
            {
                var v = allVols[i];
                if (i > 0) sb.Append(",");
                sb.Append("\"")
                  .Append(Esc($"{GetPath(v.transform)} act={v.gameObject.activeInHierarchy} en={v.enabled} prio={v.priority} w={v.weight:0.##} prof={(v.sharedProfile != null ? v.sharedProfile.name : "null")}"))
                  .Append("\"");
            }
            sb.Append("]}}");
            return sb.ToString();
        }

        private static string GetPath(Transform t)
        {
            var stack = new Stack<string>();
            while (t != null) { stack.Push(t.name); t = t.parent; }
            return string.Join("/", stack);
        }

        private static void DumpUiNode(Transform tr, int depth, List<string> lines)
        {
            var rt = tr as RectTransform;
            var img = tr.GetComponent<Image>();
            var tmp = tr.GetComponent<TMP_Text>();
            var cg = tr.GetComponent<CanvasGroup>();
            string extra = "";
            if (rt != null) extra += $" pos={rt.anchoredPosition.ToString("F1")} size={rt.sizeDelta.ToString("F1")} aMin={rt.anchorMin.ToString("F2")} aMax={rt.anchorMax.ToString("F2")}";
            if (img != null) extra += $" img(en={img.enabled},col={img.color.ToString("F2")},sp={(img.sprite != null ? img.sprite.name : "null")})";
            if (tmp != null) extra += $" tmp(en={tmp.enabled},sz={tmp.fontSize:0.#},col={tmp.color.ToString("F2")},fnt={(tmp.font != null ? tmp.font.name : "null")},txt='{tmp.text?.Replace("\n", "\\n")}')";
            if (cg != null) extra += $" cg(a={cg.alpha:0.##},blk={cg.blocksRaycasts})";
            lines.Add($"{new string(' ', depth * 2)}{tr.name} [act={tr.gameObject.activeSelf},sc={tr.localScale.ToString("F2")}]{extra}");
            for (int i = 0; i < tr.childCount; i++) DumpUiNode(tr.GetChild(i), depth + 1, lines);
        }

        private static string Esc(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            return s.Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\n", "\\n").Replace("\r", "");
        }

        private static void EnsureBuildSettingsScenes(List<string> actions)
        {
            var list = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            bool hasTut = false;
            bool hasAlur1 = false;
            foreach (var s in list)
            {
                if (string.Equals(s.path, TutorialScenePath, StringComparison.OrdinalIgnoreCase)) { s.enabled = true; hasTut = true; }
                if (string.Equals(s.path, Alur1ScenePath, StringComparison.OrdinalIgnoreCase)) { s.enabled = true; hasAlur1 = true; }
            }
            if (!hasTut) list.Insert(0, new EditorBuildSettingsScene(TutorialScenePath, true));
            if (!hasAlur1) list.Add(new EditorBuildSettingsScene(Alur1ScenePath, true));
            EditorBuildSettings.scenes = list.ToArray();
            actions.Add("Registered Tutorial & Alur 1 in EditorBuildSettings");
        }

        private static QuestManager CleanAndGetActiveQuestManager(StarterAssets.ThirdPersonController tpc, List<string> actions)
        {
            var allQm = UnityEngine.Object.FindObjectsByType<QuestManager>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            QuestManager chosen = null;
            foreach (var q in allQm)
            {
                if (q.gameObject.activeInHierarchy) { chosen = q; break; }
            }
            if (chosen == null && allQm.Length > 0) chosen = allQm[0];

            // Hapus PlayerManager nonaktif duplikat (misal sisa ALIVE ---------------------/PlayerManager saat root PlayerManager aktif)
            if (tpc != null)
            {
                var allTpcs = UnityEngine.Object.FindObjectsByType<StarterAssets.ThirdPersonController>(FindObjectsInactive.Include, FindObjectsSortMode.None);
                foreach (var otherTpc in allTpcs)
                {
                    if (otherTpc == null || otherTpc == tpc) continue;
                    if (!otherTpc.gameObject.activeInHierarchy && otherTpc.transform.parent != null && otherTpc.transform.parent.name == "PlayerManager")
                    {
                        string pName = GetPath(otherTpc.transform.parent);
                        Undo.DestroyObjectImmediate(otherTpc.transform.parent.gameObject);
                        actions.Add($"Removed duplicate inactive PlayerManager ({pName})");
                    }
                }
            }

            allQm = UnityEngine.Object.FindObjectsByType<QuestManager>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            chosen = null;
            foreach (var q in allQm)
            {
                if (q != null && q.gameObject.activeInHierarchy) { chosen = q; break; }
            }
            if (chosen == null && allQm.Length > 0) chosen = allQm[0];

            foreach (var q in allQm)
            {
                if (q != null && q != chosen)
                {
                    string qName = GetPath(q.transform);
                    if (chosen != null && (q.gameObject == chosen.gameObject || chosen.transform.IsChildOf(q.transform)))
                        Undo.DestroyObjectImmediate(q);
                    else
                        Undo.DestroyObjectImmediate(q.gameObject);
                    actions.Add($"Removed duplicate GameManager/QuestManager ({qName})");
                }
            }

            if (chosen != null) chosen.gameObject.SetActive(true);

            // Bersihkan duplikat DialogueManager nonaktif yang mengganggu Inspector & Instance
            var allDm = UnityEngine.Object.FindObjectsByType<DialogueManager>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            DialogueManager activeDm = null;
            foreach (var d in allDm)
            {
                if (d != null && d.gameObject.activeInHierarchy) { activeDm = d; break; }
            }
            if (activeDm == null && allDm.Length > 0) activeDm = allDm[0];
            foreach (var d in allDm)
            {
                if (d != null && d != activeDm)
                {
                    GameObject killTarget = d.gameObject;
                    if (killTarget.transform.parent != null && !killTarget.transform.parent.gameObject.activeSelf && killTarget.transform.parent.name.StartsWith("GameManager"))
                    {
                        killTarget = killTarget.transform.parent.gameObject;
                    }
                    string kName = GetPath(killTarget.transform);
                    if (activeDm != null && (killTarget == activeDm.gameObject || activeDm.transform.IsChildOf(killTarget.transform)))
                        Undo.DestroyObjectImmediate(d);
                    else
                        Undo.DestroyObjectImmediate(killTarget);
                    actions.Add($"Removed duplicate inactive DialogueManager/GameManager ({kName})");
                }
            }

            return chosen;
        }

        private static T FindPreferredActive<T>() where T : Component
        {
            T fallback = null;
            foreach (var item in UnityEngine.Object.FindObjectsByType<T>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (item == null) continue;
                if (fallback == null) fallback = item;
                if (item.gameObject.activeInHierarchy) return item;
            }
            return fallback;
        }

        private static void ConfigurePlayerForTutorial(StarterAssets.ThirdPersonController tpc, List<string> actions)
        {
            if (tpc == null) return;

            // Hapus dummy CinemachineVirtualCamera di root PlayerArmature jika ada agar DialogueCam & ChoiceCam langsung blend dari Frame 0
            var rootVcams = tpc.GetComponents<CinemachineVirtualCameraBase>();
            foreach (var rv in rootVcams)
            {
                if (rv != null)
                {
                    Undo.DestroyObjectImmediate(rv);
                    actions.Add($"Removed dummy root {rv.GetType().Name} from {tpc.gameObject.name}");
                }
            }

            Undo.RecordObject(tpc, "Configure Tutorial ThirdPersonController");
            // Pastikan layer Default (0) + Ground (11) terbaca sebagai pijakan pada TUTORIAL GORUND
            tpc.GroundLayers |= (1 << 0) | (1 << 11);
            EditorUtility.SetDirty(tpc);

            var snap = tpc.GetComponent<SnapTrapSkill>();
            if (snap != null && snap.enabled)
            {
                Undo.RecordObject(snap, "Disable SnapTrapSkill so R is dedicated to Draw Sword");
                snap.enabled = false;
                EditorUtility.SetDirty(snap);
            }

            var pc = tpc.GetComponent<PlayerControl>();
            if (pc != null)
            {
                var so = new SerializedObject(pc);
                so.Update();
                int enemyMask = LayerMask.GetMask("Enemy", "EnemyLayer");
                if (enemyMask == 0) enemyMask = (1 << 9);
                var propMask = so.FindProperty("enemyLayer");
                if (propMask != null) propMask.intValue |= enemyMask;
                so.ApplyModifiedProperties();
            }

            actions.Add("Configured Player GroundLayers, disabled SnapTrapSkill (R), & verified PlayerControl enemyLayer");
        }

        private static Canvas ResolvePlayerCanvas(StarterAssets.ThirdPersonController tpc, QuestManager qm)
        {
            if (tpc != null && tpc.transform.parent != null)
            {
                Transform cTr = tpc.transform.parent.Find("Canvas");
                if (cTr != null && cTr.GetComponent<Canvas>() != null)
                    return cTr.GetComponent<Canvas>();
            }
            var pm = GameObject.Find("PlayerManager");
            if (pm != null)
            {
                Transform cTr = pm.transform.Find("Canvas");
                if (cTr != null && cTr.GetComponent<Canvas>() != null)
                    return cTr.GetComponent<Canvas>();
            }
            if (qm != null)
            {
                var qui = qm.GetComponent<QuestUI>();
                if (qui != null && qui.titleText != null && qui.titleText.canvas != null)
                    return qui.titleText.canvas;
            }
            return null;
        }

        private static Canvas EnsurePlayerCanvasAndUiIntegrity(StarterAssets.ThirdPersonController tpc, QuestManager qm, List<string> actions)
        {
            // Bersihkan elemen Tutorial/FadePanel yang sempat nyasar ke UI / SYSTEM Canvas
            GameObject uiSysCv = GameObject.Find("UI / SYSTEM ---------------------/Canvas");
            if (uiSysCv != null)
            {
                foreach (string strayName in new[] { "TutorialHintCard", "TutorialToastBanner", "ChapterBannerUI", "RegionDiscoveryUI", "FadePanel" })
                {
                    Transform stray = Alur1ExtendedWiring.FindChildRecursive(uiSysCv.transform, strayName);
                    if (stray != null)
                    {
                        Undo.DestroyObjectImmediate(stray.gameObject);
                        actions.Add($"Removed misplaced {strayName} from UI/SYSTEM Canvas");
                    }
                }
            }

            Canvas playerCanvas = ResolvePlayerCanvas(tpc, qm);
            if (playerCanvas == null)
            {
                actions.Add("WARNING: ALIVE/PlayerManager/Canvas not found!");
                return null;
            }

            Undo.RecordObject(playerCanvas.gameObject, "Activate PlayerManager Canvas");
            playerCanvas.gameObject.SetActive(true);
            playerCanvas.enabled = true;
            if (playerCanvas.transform.localScale.sqrMagnitude < 0.001f)
            {
                playerCanvas.transform.localScale = Vector3.one;
            }
            EditorUtility.SetDirty(playerCanvas.gameObject);

            // Rapikan NonDialogue HUD
            Transform nonDlg = playerCanvas.transform.Find("NonDialogue");
            if (nonDlg != null)
            {
                nonDlg.gameObject.SetActive(true);

                Transform pressT = nonDlg.Find("PressText");
                if (pressT != null) pressT.gameObject.SetActive(false);

                Transform blood = nonDlg.Find("BloodOverlay");
                if (blood != null && blood.TryGetComponent<Image>(out var bloodImg))
                {
                    Color bc = bloodImg.color;
                    bc.a = 0f;
                    bloodImg.color = bc;
                    bloodImg.raycastTarget = false;
                }

                Transform mana = nonDlg.Find("Mana");
                if (mana != null) mana.gameObject.SetActive(true);

                Transform stamina = nonDlg.Find("Stamina");
                if (stamina != null)
                {
                    stamina.gameObject.SetActive(true);
                    Transform easeSt = stamina.Find("EaseStaminaBar");
                    if (easeSt != null) easeSt.gameObject.SetActive(true);
                }

                Transform blink = nonDlg.Find("Blink");
                if (blink != null && blink.TryGetComponent<Image>(out var blinkImg))
                {
                    Color blc = blinkImg.color;
                    blc.a = 0f;
                    blinkImg.color = blc;
                    blinkImg.raycastTarget = false;
                }
            }

            // Rapikan SubtitlePanel agar punya backdrop gelap tipis yang terbaca, terhubung ke DialogueManager, & sembunyi di awal Edit Mode
            Transform subTr = playerCanvas.transform.Find("SubtitlePanel");
            if (subTr != null)
            {
                var subBgImg = subTr.GetComponent<Image>();
                if (subBgImg == null) subBgImg = subTr.gameObject.AddComponent<Image>();
                subBgImg.color = new Color(0.04f, 0.05f, 0.07f, 0.72f);
                subBgImg.raycastTarget = false;

                Transform oldSep = subTr.Find("GoldTopBorder");
                if (oldSep == null)
                {
                    var sep = new GameObject("GoldTopBorder", typeof(RectTransform), typeof(Image));
                    sep.transform.SetParent(subTr, false);
                    sep.transform.SetAsFirstSibling();
                    var srt = sep.GetComponent<RectTransform>();
                    srt.anchorMin = new Vector2(0.5f, 1f);
                    srt.anchorMax = new Vector2(0.5f, 1f);
                    srt.pivot = new Vector2(0.5f, 1f);
                    srt.anchoredPosition = Vector2.zero;
                    srt.sizeDelta = new Vector2(820f, 2f);
                    var simg = sep.GetComponent<Image>();
                    simg.color = new Color(0.88f, 0.70f, 0.35f, 0.85f);
                    simg.raycastTarget = false;
                }

                Transform nameTr = subTr.Find("NameText");
                if (nameTr != null && nameTr.TryGetComponent<TMP_Text>(out var nTmp))
                {
                    nTmp.color = new Color(0.95f, 0.80f, 0.40f, 1f);
                }
                Transform dlgTxtTr = subTr.Find("DialogueText");
                if (dlgTxtTr != null && dlgTxtTr.TryGetComponent<TMP_Text>(out var dTmp))
                {
                    dTmp.color = Color.white;
                }

                // Sambungkan ulang DialogueManager & aktifkan panel choice
                var dm = FindPreferredActive<DialogueManager>();
                if (dm != null)
                {
                    Undo.RecordObject(dm, "Wire DialogueManager to PlayerManager/Canvas");
                    dm.subtitlePanel = subTr.gameObject;
                    if (nameTr != null) dm.speakerNameText = nameTr.GetComponent<TextMeshProUGUI>();
                    if (dlgTxtTr != null) dm.dialogueText = dlgTxtTr.GetComponent<TextMeshProUGUI>();
                    if (nonDlg != null) dm.uiElementsToHide = new[] { nonDlg.gameObject };
                    EditorUtility.SetDirty(dm);
                }

                subTr.gameObject.SetActive(false);
            }

            if (qm != null && qm.TryGetComponent<QuestUI>(out var qUi))
            {
                Transform titleT = nonDlg != null ? nonDlg.Find("TitleText") : null;
                Transform objT = nonDlg != null ? nonDlg.Find("ObjectiveText") : null;
                if (titleT != null)
                {
                    qUi.titleText = titleT.GetComponent<TMP_Text>();
                    titleT.gameObject.SetActive(false);
                }
                if (objT != null)
                {
                    qUi.objectiveText = objT.GetComponent<TMP_Text>();
                    objT.gameObject.SetActive(false);
                }
                EditorUtility.SetDirty(qUi);
            }

            actions.Add("Activated PlayerManager/Canvas (scale=1), styled SubtitlePanel & fixed HUD visibility");
            return playerCanvas;
        }

        private static void EnsureSwordStartsLocked(StarterAssets.ThirdPersonController tpc)
        {
            if (tpc == null) return;
            var pc = tpc.GetComponent<PlayerControl>();
            if (pc == null) return;
            var so = new SerializedObject(pc);
            so.Update();
            so.FindProperty("hasSwordEquipped").boolValue = false;
            so.FindProperty("isSwordSheathed").boolValue = true;
            so.FindProperty("requireSwordToAttack").boolValue = true;
            so.ApplyModifiedProperties();
            if (pc.SwordInHand != null) pc.SwordInHand.SetActive(false);

            // Sembunyikan kapaks bawaan di tangan agar Wirabaya mulai dengan tangan kosong di Tutorial
            Transform rh = Alur1ExtendedWiring.FindChildRecursive(tpc.transform, "mixamorig:RightHand");
            if (rh != null)
            {
                foreach (Transform ch in rh)
                {
                    if (ch.name.IndexOf("kapak", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        ch.gameObject.SetActive(false);
                    }
                }
            }
        }

        private static void EnsureScreenFader(Canvas canvas, List<string> actions)
        {
            if (canvas == null) return;

            // Hapus FadePanel ganda jika sebelumnya bersarang di dalam NonDialogue
            var oldFades = new List<Transform>();
            foreach (Transform t in canvas.GetComponentsInChildren<Transform>(true))
            {
                if (t != canvas.transform && t.name == "FadePanel") oldFades.Add(t);
            }
            Image fadeImg = null;
            if (oldFades.Count > 0)
            {
                Transform keep = oldFades[0];
                keep.SetParent(canvas.transform, false);
                var rtKeep = keep.GetComponent<RectTransform>();
                if (rtKeep != null)
                {
                    rtKeep.anchorMin = Vector2.zero;
                    rtKeep.anchorMax = Vector2.one;
                    rtKeep.offsetMin = new Vector2(-100f, -100f);
                    rtKeep.offsetMax = new Vector2(100f, 100f);
                }
                fadeImg = keep.GetComponent<Image>();
                for (int i = 1; i < oldFades.Count; i++)
                {
                    if (oldFades[i] != null) Undo.DestroyObjectImmediate(oldFades[i].gameObject);
                }
            }
            else
            {
                var go = new GameObject("FadePanel", typeof(RectTransform), typeof(Image));
                Undo.RegisterCreatedObjectUndo(go, "Create FadePanel");
                go.transform.SetParent(canvas.transform, false);
                var rt = go.GetComponent<RectTransform>();
                rt.anchorMin = Vector2.zero;
                rt.anchorMax = Vector2.one;
                rt.offsetMin = new Vector2(-100f, -100f);
                rt.offsetMax = new Vector2(100f, 100f);
                fadeImg = go.GetComponent<Image>();
            }
            if (fadeImg != null)
            {
                fadeImg.color = new Color(0f, 0f, 0f, 0f);
                fadeImg.raycastTarget = false;
                fadeImg.gameObject.SetActive(true);
                fadeImg.transform.SetAsLastSibling();
            }

            var fader = FindPreferredActive<ScreenFader>();
            if (fader == null)
            {
                fader = Undo.AddComponent<ScreenFader>(canvas.gameObject);
            }
            var fSo = new SerializedObject(fader);
            fSo.Update();
            fSo.FindProperty("fadeImage").objectReferenceValue = fadeImg;
            fSo.FindProperty("fadeDuration").floatValue = 0.65f;
            fSo.FindProperty("fadeInOnStart").boolValue = true;
            fSo.ApplyModifiedProperties();
            EditorUtility.SetDirty(fader);

            actions.Add("Configured ScreenFader & FadePanel at PlayerManager/Canvas top sibling");
        }

        private static QuestData BuildTutorialQuestAndDialogues(
            int woodTarget,
            out DialogueData d1, out DialogueData d2, out DialogueData d3, out DialogueData d4, out DialogueData d5,
            List<string> actions)
        {
            const string qPath = "Assets/ScriptableObject/Quests/Tutorial/Q_Tutorial_Prolog.asset";
            QuestData q = AssetDatabase.LoadAssetAtPath<QuestData>(qPath);
            if (q == null)
            {
                q = ScriptableObject.CreateInstance<QuestData>();
                AssetDatabase.CreateAsset(q, qPath);
            }
            q.questId = "q_tutorial_prolog";
            q.title = "Prolog: Latihan Pengawal";
            q.description = "Ikuti bimbingan Sensei menguasai gerak dasar, parkour 5 tahapan, menyusun api unggun di bawah tekanan pengganggu, stealth, parry, dan bertarung melawan 3 Guard.";
            q.objectives = new List<ObjectiveData>
            {
                new ObjectiveData { objectiveId = "obj_Tut_Bicara1", description = "Temui sosok pengawal di depan", type = ObjectiveType.Interact, targetAmount = 1 },
                new ObjectiveData { objectiveId = "obj_Tut_Wasd", description = "Tes Gerak Dasar: Jalan dengan [W][A][S][D]", type = ObjectiveType.Reach, targetAmount = 1 },
                new ObjectiveData { objectiveId = "obj_Tut_Sprint", description = "Tes Berlari: Tahan [Left Shift] + [WASD]", type = ObjectiveType.Reach, targetAmount = 1 },
                new ObjectiveData { objectiveId = "obj_Tut_Jump", description = "Tes Melompat: Tekan [Space]", type = ObjectiveType.Reach, targetAmount = 1 },
                new ObjectiveData { objectiveId = "obj_Tut_Parkour", description = "Lewati 5 rintangan Parkour [Space]", type = ObjectiveType.Reach, targetAmount = 5 },
                new ObjectiveData { objectiveId = "obj_Tut_KumpulKayu", description = $"Ambil {woodTarget} kayu [F] (waspada Guard pengganggu!)", type = ObjectiveType.Collect, targetAmount = woodTarget },
                new ObjectiveData { objectiveId = "obj_Tut_TaruhKayu", description = $"Susun {woodTarget} kayu ke Api Unggun [F]", type = ObjectiveType.Interact, targetAmount = woodTarget },
                new ObjectiveData { objectiveId = "obj_Tut_Bicara2", description = "Temui Sensei di pos Api Unggun [F]", type = ObjectiveType.Interact, targetAmount = 1 },
                new ObjectiveData { objectiveId = "obj_Tut_Parry", description = "Tarik pedang [R] & Tangkis serangan Guard [Klik Kanan]", type = ObjectiveType.Interact, targetAmount = 1 },
                new ObjectiveData { objectiveId = "obj_Tut_Bicara3", description = "Temui Sensei untuk uji kesenyapan [F]", type = ObjectiveType.Interact, targetAmount = 1 },
                new ObjectiveData { objectiveId = "obj_Tut_Stealth", description = "Sergap Guard dari belakang tanpa ketahuan [E]", type = ObjectiveType.Kill, targetAmount = 1 },
                new ObjectiveData { objectiveId = "obj_Tut_Bicara4", description = "Temui Sensei sebelum ujian tempur [F]", type = ObjectiveType.Interact, targetAmount = 1 },
                new ObjectiveData { objectiveId = "obj_Tut_Battle3Guard", description = "Kalahkan 3 Guard Samsak (Attack, Heavy, Parry, & Skill)", type = ObjectiveType.Kill, targetAmount = 3 },
                new ObjectiveData { objectiveId = "obj_Tut_Bicara5", description = "Laporan akhir kepada Sensei [F]", type = ObjectiveType.Interact, targetAmount = 1 },
            };
            EditorUtility.SetDirty(q);

            d1 = CreateDialogue("Assets/ScriptableObject/Dialogue/Tutorial/D_Sensei_1.asset", new List<DialogueNode>
            {
                Node("Sensei", "Selamat datang di pelataran ujian pengawal, Wirabaya.", "NPC"),
                Node("Wirabaya", "Saya siap menjalani seluruh pengujian hari ini, Sensei.", "Player"),
                NodeChoice("Sensei", "Kita mulai dari uji gerak dasar (jalan, lari, lompat), 5 rintangan Parkour, lalu menyusun api unggun di bawah gangguan Guard. Sudah siap?", "Choice",
                    ("Siap, Sensei!", "Sensei", "Bagus! Mulailah dari langkah dasar, taklukkan kelima rintangan parkour, lalu susun api unggun meski ada Guard mengganggu!"),
                    ("Apa ada pengganggu?", "Sensei", "Ya. Saat nanti menyusun kayu api unggun, akan ada Guard yang berpatroli mengganggumu. Bergeraklah cerdik!"))
            });

            d2 = CreateDialogue("Assets/ScriptableObject/Dialogue/Tutorial/D_Sensei_2.asset", new List<DialogueNode>
            {
                Node("Sensei", "Bagus! Api unggun tetap menyala meski tadi ada pengganggu.", "NPC"),
                Node("Sensei", "Sekarang prajurit sejati juga harus tangguh menangkis serangan. Tekan [R] untuk menghunus pedangmu.", "NPC"),
                EndNode("Sensei", "Hadapi Guard agresif di depan! Tunggu ikon Parry menyala di atas kepalamu lalu tekan [Klik Kanan] tepat waktu untuk menangkis!", "NPC")
            });

            d3 = CreateDialogue("Assets/ScriptableObject/Dialogue/Tutorial/D_Sensei_3.asset", new List<DialogueNode>
            {
                Node("Sensei", "Tangkisan yang bersih! Kini giliran menguji kesenyapan.", "NPC"),
                Node("Sensei", "Di depan ada Guard penjaga dengan area pandang merah.", "NPC"),
                Node("Wirabaya", "Saya harus menyelinap di luar pandangannya?", "Player"),
                EndNode("Sensei", "Tepat! Endap dari belakang luar garis merah, lalu tekan [E] saat indikator penyergapan muncul!", "NPC")
            });

            d4 = CreateDialogue("Assets/ScriptableObject/Dialogue/Tutorial/D_Sensei_4.asset", new List<DialogueNode>
            {
                Node("Sensei", "Refleksmu tajam, Wirabaya! Sekarang tiba ujian akhir.", "NPC"),
                Node("Sensei", "Kalahkan 3 Guard sekaligus menggunakan seluruh teknikmu: [Klik Kiri] Serang Cepat, [Tahan Klik Kiri] Heavy Attack, [Klik Kanan] Parry, dan [Tab] Lock Target.", "NPC"),
                EndNode("Sensei", "Jangan lupa tahan [C] mengisi Mana untuk melepas Skill [B] Spawn Buaya atau [V] Awakening! Buktikan kelayakanmu!", "NPC")
            });

            d5 = CreateDialogue("Assets/ScriptableObject/Dialogue/Tutorial/D_Sensei_5.asset", new List<DialogueNode>
            {
                Node("Sensei", "Luar biasa! Ketiga Guard tumbang tanpa sisa.", "NPC"),
                Node("Wirabaya", "Terima kasih atas bimbingannya, Sensei.", "Player"),
                EndNode("Sensei", "Ingat semua kemampuan itu baik-baik. Tugas yang sesungguhnya menantimu di desa — bersiaplah!", "NPC")
            });

            actions.Add("Created Q_Tutorial_Prolog (14 sequential objectives) & D_Sensei_1..5");
            return q;
        }

        private static DialogueNode Node(string speaker, string text, string camId)
        {
            DialogueCameraType camType = DialogueCameraType.NPC;
            if (!string.IsNullOrEmpty(camId))
            {
                string low = camId.ToLowerInvariant();
                if (low.Contains("player")) camType = DialogueCameraType.Player;
                else if (low.Contains("choice")) camType = DialogueCameraType.Choice;
                else if (low.Contains("none")) camType = DialogueCameraType.None;
            }
            return new DialogueNode
            {
                speakerName = speaker,
                dialogueText = text,
                hasChoices = false,
                choices = System.Array.Empty<DialogueChoice>(),
                cameraType = camType,
                cameraID = "",
                endDialogueAfterThis = false
            };
        }

        private static DialogueNode EndNode(string speaker, string text, string camId)
        {
            var n = Node(speaker, text, camId);
            n.endDialogueAfterThis = true;
            return n;
        }

        private static DialogueNode NodeChoice(string speaker, string text, string camId, (string choice, string replySpeaker, string replyText) c1, (string choice, string replySpeaker, string replyText) c2)
        {
            var n = Node(speaker, text, camId);
            n.hasChoices = true;
            n.choices = new[]
            {
                new DialogueChoice { choiceText = c1.choice, branchNodes = new List<DialogueNode> { EndNode(c1.replySpeaker, c1.replyText, "NPC") } },
                new DialogueChoice { choiceText = c2.choice, branchNodes = new List<DialogueNode> { EndNode(c2.replySpeaker, c2.replyText, "NPC") } }
            };
            return n;
        }

        private static DialogueData CreateDialogue(string path, List<DialogueNode> nodes)
        {
            var d = AssetDatabase.LoadAssetAtPath<DialogueData>(path);
            if (d == null)
            {
                d = ScriptableObject.CreateInstance<DialogueData>();
                AssetDatabase.CreateAsset(d, path);
            }
            d.nodes = nodes;
            EditorUtility.SetDirty(d);
            return d;
        }

        private static void WireQuestManagerAndSceneExit(QuestManager qm, QuestData tutQuest, List<string> actions)
        {
            if (qm == null) return;
            Undo.RecordObject(qm, "Wire Tutorial QuestManager");
            qm.autoStartQuest = tutQuest;

            var qdb = qm.GetComponent<QuestDatabase>();
            if (qdb == null) qdb = Undo.AddComponent<QuestDatabase>(qm.gameObject);
            qdb.allQuests = new List<QuestData> { tutQuest };
            EditorUtility.SetDirty(qdb);

            var gsm = qm.GetComponentInChildren<GameSceneManager>(true);
            if (gsm == null) gsm = FindPreferredActive<GameSceneManager>();
            if (gsm == null)
            {
                var gsmGo = new GameObject("GameSceneManager");
                gsmGo.transform.SetParent(qm.transform, false);
                gsm = gsmGo.AddComponent<GameSceneManager>();
            }

            if (qm.onAllQuestsCompleted == null) qm.onAllQuestsCompleted = new UnityEvent();
            Alur1ExtendedWiring.ClearPersistentCalls(qm.onAllQuestsCompleted);
            UnityEventTools.AddStringPersistentListener(qm.onAllQuestsCompleted, gsm.ChangeScene, "Alur 1");
            EditorUtility.SetDirty(qm);

            actions.Add("Wired QuestManager.autoStartQuest=Q_Tutorial_Prolog & onAllQuestsCompleted -> GameSceneManager.ChangeScene('Alur 1')");
        }

        private static void AttachTutorialFeatureCoach(
            QuestManager qm,
            Canvas cv,
            TMP_FontAsset javaFont,
            TMP_FontAsset cinzel,
            TMP_FontAsset caudex,
            List<string> actions)
        {
            GameObject host = qm != null ? qm.gameObject : GameObject.Find("PlayerManager");
            if (host == null) return;

            var coach = host.GetComponent<TutorialFeatureCoach>();
            if (coach == null) coach = Undo.AddComponent<TutorialFeatureCoach>(host);

            if (cv != null)
            {
                // 1. Alur-1 ChapterBannerUI (Prolog Aksara Jawa -> Pelataran Pengawal)
                ChapterBannerUI banner = SetupTutorialChapterBannerUI(cv.transform, cinzel, caudex);
                coach.chapterBanner = banner;

                // 2. Alur-1 RegionDiscoveryUI (Pelataran Majapahit)
                RegionDiscoveryUI regionUi = SetupTutorialRegionDiscoveryUI(cv.transform, javaFont, cinzel, caudex);
                coach.regionDiscovery = regionUi;

                // 3. Stage Notification Toast (Gaya Alur-1 top-center)
                Transform oldToast = cv.transform.Find("TutorialToastBanner");
                if (oldToast != null) Undo.DestroyObjectImmediate(oldToast.gameObject);

                var toast = new GameObject("TutorialToastBanner", typeof(RectTransform), typeof(CanvasGroup));
                Undo.RegisterCreatedObjectUndo(toast, "Create TutorialToastBanner");
                toast.transform.SetParent(cv.transform, false);
                var trt = toast.GetComponent<RectTransform>();
                trt.anchorMin = new Vector2(0.5f, 1f);
                trt.anchorMax = new Vector2(0.5f, 1f);
                trt.pivot = new Vector2(0.5f, 1f);
                trt.anchoredPosition = new Vector2(0f, -38f);
                trt.sizeDelta = new Vector2(640f, 106f);
                var tcg = toast.GetComponent<CanvasGroup>();
                tcg.alpha = 0f;
                tcg.blocksRaycasts = false;
                tcg.interactable = false;

                var tBgGo = new GameObject("Background", typeof(RectTransform), typeof(Image));
                tBgGo.transform.SetParent(toast.transform, false);
                var tBgRt = tBgGo.GetComponent<RectTransform>();
                tBgRt.anchorMin = Vector2.zero;
                tBgRt.anchorMax = Vector2.one;
                tBgRt.offsetMin = Vector2.zero;
                tBgRt.offsetMax = Vector2.zero;
                var tBgImg = tBgGo.GetComponent<Image>();
                tBgImg.color = new Color(0.05f, 0.06f, 0.08f, 0.80f);
                tBgImg.raycastTarget = false;

                var tDivGo = new GameObject("GoldDivider", typeof(RectTransform), typeof(Image));
                tDivGo.transform.SetParent(toast.transform, false);
                var tDivRt = tDivGo.GetComponent<RectTransform>();
                tDivRt.anchorMin = new Vector2(0.5f, 1f);
                tDivRt.anchorMax = new Vector2(0.5f, 1f);
                tDivRt.pivot = new Vector2(0.5f, 0.5f);
                tDivRt.anchoredPosition = new Vector2(0f, -33f);
                tDivRt.sizeDelta = new Vector2(400f, 2f);
                var tDivImg = tDivGo.GetComponent<Image>();
                tDivImg.color = new Color(0.88f, 0.70f, 0.35f, 0.92f);
                tDivImg.raycastTarget = false;

                var toastBadge = CreateBannerTmp(toast.transform, "Badge", new Vector2(0f, -8f), new Vector2(600f, 22f), 13.5f, new Color(0.92f, 0.76f, 0.42f, 1f), FontStyles.Bold, cinzel);
                var toastTitle = CreateBannerTmp(toast.transform, "Title", new Vector2(0f, -38f), new Vector2(600f, 34f), 22f, Color.white, FontStyles.Bold, cinzel);
                var toastSub = CreateBannerTmp(toast.transform, "Subtitle", new Vector2(0f, -74f), new Vector2(600f, 22f), 14f, new Color(0.88f, 0.88f, 0.88f, 0.95f), FontStyles.Normal, caudex);

                var toastAud = toast.AddComponent<AudioSource>();
                toastAud.playOnAwake = false;
                toastAud.spatialBlend = 0f;

                coach.toastRoot = toast;
                coach.toastCanvasGroup = tcg;
                coach.toastBadgeText = toastBadge;
                coach.toastTitleText = toastTitle;
                coach.toastSubtitleText = toastSub;
                coach.sfxSource = toastAud;
                coach.notifyClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Essential UI SFX/Audio/notify_01.wav");
                coach.confirmClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Essential UI SFX/Audio/confirm_01.wav");
                toast.SetActive(false);

                // 4. TutorialHintCard di bagian bawah (atas Stamina/Mana, tidak bertabrakan dengan SubtitlePanel)
                Transform existingCard = cv.transform.Find("TutorialHintCard");
                if (existingCard != null) Undo.DestroyObjectImmediate(existingCard.gameObject);

                var card = new GameObject("TutorialHintCard", typeof(RectTransform), typeof(Image));
                Undo.RegisterCreatedObjectUndo(card, "Create TutorialHintCard");
                card.transform.SetParent(cv.transform, false);
                var rt = card.GetComponent<RectTransform>();
                rt.anchorMin = new Vector2(0.5f, 0f);
                rt.anchorMax = new Vector2(0.5f, 0f);
                rt.pivot = new Vector2(0.5f, 0f);
                rt.anchoredPosition = new Vector2(0f, 140f);
                rt.sizeDelta = new Vector2(780f, 78f);

                var bg = card.GetComponent<Image>();
                bg.color = new Color(0.05f, 0.06f, 0.09f, 0.84f);
                bg.raycastTarget = false;

                var cardLine = new GameObject("GoldDivider", typeof(RectTransform), typeof(Image));
                cardLine.transform.SetParent(card.transform, false);
                var clrt = cardLine.GetComponent<RectTransform>();
                clrt.anchorMin = new Vector2(0.5f, 1f);
                clrt.anchorMax = new Vector2(0.5f, 1f);
                clrt.pivot = new Vector2(0.5f, 1f);
                clrt.anchoredPosition = Vector2.zero;
                clrt.sizeDelta = new Vector2(620f, 2f);
                var clImg = cardLine.GetComponent<Image>();
                clImg.color = new Color(0.88f, 0.70f, 0.35f, 0.90f);
                clImg.raycastTarget = false;

                var titleGo = new GameObject("Title", typeof(RectTransform), typeof(TextMeshProUGUI));
                titleGo.transform.SetParent(card.transform, false);
                var ctRt = titleGo.GetComponent<RectTransform>();
                ctRt.anchorMin = new Vector2(0f, 0.52f);
                ctRt.anchorMax = new Vector2(1f, 0.96f);
                ctRt.offsetMin = new Vector2(16f, 0f);
                ctRt.offsetMax = new Vector2(-16f, -3f);
                var tTmp = titleGo.GetComponent<TextMeshProUGUI>();
                if (cinzel != null) tTmp.font = cinzel;
                tTmp.fontSize = 17f;
                tTmp.alignment = TextAlignmentOptions.Center;
                tTmp.color = new Color(0.95f, 0.80f, 0.38f, 1f);
                tTmp.fontStyle = FontStyles.Bold;
                tTmp.raycastTarget = false;

                var bodyGo = new GameObject("Body", typeof(RectTransform), typeof(TextMeshProUGUI));
                bodyGo.transform.SetParent(card.transform, false);
                var brt = bodyGo.GetComponent<RectTransform>();
                brt.anchorMin = new Vector2(0f, 0.04f);
                brt.anchorMax = new Vector2(1f, 0.54f);
                brt.offsetMin = new Vector2(16f, 4f);
                brt.offsetMax = new Vector2(-16f, 0f);
                var bTmp = bodyGo.GetComponent<TextMeshProUGUI>();
                if (caudex != null) bTmp.font = caudex;
                bTmp.fontSize = 14.5f;
                bTmp.alignment = TextAlignmentOptions.Center;
                bTmp.color = new Color(0.95f, 0.95f, 0.95f, 1f);
                bTmp.textWrappingMode = TextWrappingModes.Normal;
                bTmp.raycastTarget = false;

                coach.hintCardRoot = card;
                coach.hintTitleText = tTmp;
                coach.hintBodyText = bTmp;
                card.SetActive(false);
            }
            EditorUtility.SetDirty(coach);
            actions.Add("Attached TutorialFeatureCoach + Alur-1 ChapterBannerUI, RegionDiscoveryUI, StageToast, & HintCard inside PlayerManager/Canvas");
        }

        private static ChapterBannerUI SetupTutorialChapterBannerUI(Transform canvasTrans, TMP_FontAsset cinzel, TMP_FontAsset caudex)
        {
            Transform existing = canvasTrans.Find("ChapterBannerUI");
            if (existing != null) Undo.DestroyObjectImmediate(existing.gameObject);

            var bannerGo = new GameObject("ChapterBannerUI", typeof(RectTransform), typeof(CanvasGroup));
            Undo.RegisterCreatedObjectUndo(bannerGo, "Create ChapterBannerUI");
            bannerGo.transform.SetParent(canvasTrans, false);

            var rt = bannerGo.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 1f);
            rt.anchorMax = new Vector2(0.5f, 1f);
            rt.pivot = new Vector2(0.5f, 1f);
            rt.anchoredPosition = new Vector2(0f, -48f);
            rt.sizeDelta = new Vector2(740f, 132f);

            var cg = bannerGo.GetComponent<CanvasGroup>();
            cg.alpha = 0f;
            cg.blocksRaycasts = false;
            cg.interactable = false;

            var bgGo = new GameObject("Background", typeof(RectTransform), typeof(Image));
            bgGo.transform.SetParent(bannerGo.transform, false);
            var bgRt = bgGo.GetComponent<RectTransform>();
            bgRt.anchorMin = Vector2.zero;
            bgRt.anchorMax = Vector2.one;
            bgRt.offsetMin = Vector2.zero;
            bgRt.offsetMax = Vector2.zero;
            var bgImg = bgGo.GetComponent<Image>();
            bgImg.color = new Color(0.05f, 0.06f, 0.08f, 0.72f);
            bgImg.raycastTarget = false;

            var lineGo = new GameObject("GoldDivider", typeof(RectTransform), typeof(Image));
            lineGo.transform.SetParent(bannerGo.transform, false);
            var lineRt = lineGo.GetComponent<RectTransform>();
            lineRt.anchorMin = new Vector2(0.5f, 1f);
            lineRt.anchorMax = new Vector2(0.5f, 1f);
            lineRt.pivot = new Vector2(0.5f, 0.5f);
            lineRt.anchoredPosition = new Vector2(0f, -44f);
            lineRt.sizeDelta = new Vector2(460f, 2f);
            var lineImg = lineGo.GetComponent<Image>();
            lineImg.color = new Color(0.86f, 0.69f, 0.35f, 0.9f);
            lineImg.raycastTarget = false;

            var lblTmp = CreateBannerTmp(bannerGo.transform, "ChapterLabel", new Vector2(0f, -12f), new Vector2(640f, 26f), 15f, new Color(0.92f, 0.76f, 0.42f, 1f), FontStyles.Bold, cinzel);
            var titleTmp = CreateBannerTmp(bannerGo.transform, "ChapterTitle", new Vector2(0f, -52f), new Vector2(680f, 42f), 26f, Color.white, FontStyles.Bold, cinzel);
            var subTmp = CreateBannerTmp(bannerGo.transform, "ChapterSubtitle", new Vector2(0f, -96f), new Vector2(680f, 24f), 15f, new Color(0.86f, 0.86f, 0.86f, 0.94f), FontStyles.Normal, caudex);

            var aud = bannerGo.AddComponent<AudioSource>();
            aud.playOnAwake = false;
            aud.spatialBlend = 0f;

            var uiComp = bannerGo.AddComponent<ChapterBannerUI>();
            uiComp.canvasGroup = cg;
            uiComp.chapterLabelText = lblTmp;
            uiComp.chapterTitleText = titleTmp;
            uiComp.chapterSubtitleText = subTmp;
            uiComp.dividerLine = lineImg;
            uiComp.audioSource = aud;
            uiComp.notifyClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Essential UI SFX/Audio/notify_01.wav");
            uiComp.decodeTickClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Essential UI SFX/Audio/click_01.wav");
            uiComp.enableAksaraCompile = true;
            uiComp.defaultChapterLabel = "PROLOG";
            uiComp.defaultChapterAksara = "ꦥꦼꦭꦠꦫꦤ꧀ ꦥꦼꦔꦮꦭ꧀";
            uiComp.defaultChapterTitle = "PELATARAN PENGAWAL";
            uiComp.defaultChapterSubtitle = "Temui sosok pengawal di pelataran ujian";
            EditorUtility.SetDirty(bannerGo);
            return uiComp;
        }

        private static RegionDiscoveryUI SetupTutorialRegionDiscoveryUI(Transform canvasTrans, TMP_FontAsset javaFont, TMP_FontAsset cinzel, TMP_FontAsset caudex)
        {
            Transform existing = canvasTrans.Find("RegionDiscoveryUI");
            if (existing != null) Undo.DestroyObjectImmediate(existing.gameObject);

            var rootGo = new GameObject("RegionDiscoveryUI", typeof(RectTransform), typeof(CanvasGroup));
            Undo.RegisterCreatedObjectUndo(rootGo, "Create RegionDiscoveryUI");
            rootGo.transform.SetParent(canvasTrans, false);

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

            var headerTmp = CreateCenterTmp(rootGo.transform, "HeaderText", new Vector2(0f, 212f), new Vector2(820f, 30f), 16f, new Color(0.90f, 0.75f, 0.40f, 1f), FontStyles.Bold, cinzel);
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

            var aksaraTmp = CreateCenterTmp(rootGo.transform, "AksaraText", new Vector2(0f, 152f), new Vector2(960f, 56f), 36f, new Color(0.95f, 0.88f, 0.65f, 1f), FontStyles.Normal, javaFont != null ? javaFont : cinzel);
            var latinTmp = CreateCenterTmp(rootGo.transform, "LatinText", new Vector2(0f, 152f), new Vector2(960f, 56f), 34f, Color.white, FontStyles.Bold, cinzel);
            var subTmp = CreateCenterTmp(rootGo.transform, "SubtitleText", new Vector2(0f, 112f), new Vector2(820f, 30f), 16f, new Color(0.88f, 0.88f, 0.88f, 0.95f), FontStyles.Italic, caudex);

            var aud = rootGo.AddComponent<AudioSource>();
            aud.playOnAwake = false;
            aud.spatialBlend = 0f;

            var comp = rootGo.AddComponent<RegionDiscoveryUI>();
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

        private static TextMeshProUGUI CreateBannerTmp(Transform parent, string name, Vector2 topOffset, Vector2 size, float fontSize, Color color, FontStyles style, TMP_FontAsset font)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 1f);
            rt.anchorMax = new Vector2(0.5f, 1f);
            rt.pivot = new Vector2(0.5f, 1f);
            rt.anchoredPosition = topOffset;
            rt.sizeDelta = size;
            var tmp = go.GetComponent<TextMeshProUGUI>();
            if (font != null) tmp.font = font;
            tmp.fontSize = fontSize;
            tmp.color = color;
            tmp.fontStyle = style;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.raycastTarget = false;
            return tmp;
        }

        private static TextMeshProUGUI CreateCenterTmp(Transform parent, string name, Vector2 centerOffset, Vector2 size, float fontSize, Color color, FontStyles style, TMP_FontAsset font)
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

        private static GameObject FindSceneObjectIncludingInactive(string name)
        {
            foreach (var go in Resources.FindObjectsOfTypeAll<GameObject>())
            {
                if (go.scene.IsValid() && go.name == name) return go;
            }
            return null;
        }

        private static Avatar LoadSenseiAvatarFromAssets()
        {
            foreach (var obj in AssetDatabase.LoadAllAssetsAtPath("Assets/8-12-2026/Warrior Idle (1).fbx"))
            {
                if (obj is Avatar av) return av;
            }
            return null;
        }

        private static void SetupMovingSenseiStations(
            StarterAssets.ThirdPersonController tpc,
            DialogueData d1, DialogueData d2, DialogueData d3, DialogueData d4, DialogueData d5,
            List<string> actions)
        {
            // Nonaktifkan NPC placeholder Ch36 lama jika ada
            GameObject oldNpc = FindSceneObjectIncludingInactive("NPC");
            if (oldNpc != null)
            {
                Undo.RecordObject(oldNpc, "Disable legacy NPC Ch36");
                oldNpc.SetActive(false);
            }

            // Hapus grup SenseiStations lama jika re-run (tetap pertahankan SENSEI user asli jika belum dipindahkan ke Pos1)
            GameObject groupRoot = GameObject.Find("TutorialSenseiStations");
            Vector3 pos1World = new Vector3(-163.02f, SampleGroundY(-163.02f, 364.8f, 57.2f), 364.8f);
            Quaternion rot1World = Quaternion.Euler(0f, 92.04f, 0f);
            Vector3 senseiScale = new Vector3(0.3832389f, 0.3832389f, 0.3832389f);
            RuntimeAnimatorController senseiAnimCtrl = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>("Assets/Asset/Animation/Npc/Npc_Animator.controller");
            if (senseiAnimCtrl == null)
                senseiAnimCtrl = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>("Assets/8-12-2026/Npc_Animator 1.controller");
            Avatar senseiAvatar = LoadSenseiAvatarFromAssets();
            Material[] senseiMats = null;

            GameObject userSensei = FindSceneObjectIncludingInactive("SENSEI");
            if (userSensei != null)
            {
                pos1World = userSensei.transform.position;
                rot1World = userSensei.transform.rotation;
                senseiScale = userSensei.transform.localScale;
                var uSmr = userSensei.GetComponentInChildren<SkinnedMeshRenderer>(true);
                if (uSmr != null) senseiMats = uSmr.sharedMaterials;
            }
            else if (groupRoot != null)
            {
                Transform existingP1 = groupRoot.transform.Find("SENSEI_Pos1");
                if (existingP1 != null)
                {
                    pos1World = existingP1.position;
                    rot1World = existingP1.rotation;
                    senseiScale = existingP1.localScale;
                    var pSmr = existingP1.GetComponentInChildren<SkinnedMeshRenderer>(true);
                    if (pSmr != null) senseiMats = pSmr.sharedMaterials;
                }
            }

            if (groupRoot != null) Undo.DestroyObjectImmediate(groupRoot);
            groupRoot = new GameObject("TutorialSenseiStations");
            Undo.RegisterCreatedObjectUndo(groupRoot, "Create TutorialSenseiStations");

            GameObject senseiPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(SenseiPrefabPath);
            if (senseiPrefab == null) senseiPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(SenseiFallbackPrefabPath);
            if (senseiPrefab == null)
            {
                actions.Add("WARNING: Sensei model/prefab not found!");
                return;
            }

            // Disable user root SENSEI jika masih terpisah supaya tidak ganda di Pos1 (posisinya sudah disalin persis ke SENSEI_Pos1)
            if (userSensei != null) userSensei.SetActive(false);

            CinemachineVirtualCameraBase playerDlgCam = null;
            CinemachineVirtualCameraBase mainChoiceCam = null;
            if (tpc != null)
            {
                Transform pcTr = Alur1ExtendedWiring.FindChildRecursive(tpc.transform, "DialogueCam");
                if (pcTr != null) playerDlgCam = pcTr.GetComponent<CinemachineVirtualCameraBase>();
                Transform mcTr = Alur1ExtendedWiring.FindChildRecursive(tpc.transform, "MainChoiceCam");
                if (mcTr != null) mainChoiceCam = mcTr.GetComponent<CinemachineVirtualCameraBase>();
            }

            var specs = new[]
            {
                new { name = "SENSEI_Pos1", pos = pos1World, rot = rot1World, dlg = d1, completeObj = "obj_Tut_Bicara1", reqCompleted = "", showAfter = new string[0], hideAfter = new[] { "obj_Tut_Bicara1" } },
                new { name = "SENSEI_Pos2", pos = GroundAt(-192.2f, 382.5f), rot = Quaternion.LookRotation(new Vector3(1f, 0f, 0.3f)), dlg = d2, completeObj = "obj_Tut_Bicara2", reqCompleted = "obj_Tut_TaruhKayu", showAfter = new[] { "obj_Tut_TaruhKayu" }, hideAfter = new[] { "obj_Tut_Bicara2" } },
                new { name = "SENSEI_Pos3", pos = GroundAt(-188.0f, 366.0f), rot = Quaternion.LookRotation(new Vector3(-1f, 0f, 0f)), dlg = d3, completeObj = "obj_Tut_Bicara3", reqCompleted = "obj_Tut_Parry", showAfter = new[] { "obj_Tut_Parry" }, hideAfter = new[] { "obj_Tut_Bicara3" } },
                new { name = "SENSEI_Pos4", pos = GroundAt(-179.0f, 357.5f), rot = Quaternion.LookRotation(new Vector3(0.4f, 0f, -1f)), dlg = d4, completeObj = "obj_Tut_Bicara4", reqCompleted = "obj_Tut_Stealth", showAfter = new[] { "obj_Tut_Stealth" }, hideAfter = new[] { "obj_Tut_Bicara4" } },
                new { name = "SENSEI_Pos5", pos = GroundAt(-167.5f, 351.0f), rot = Quaternion.LookRotation(new Vector3(-1f, 0f, 0.4f)), dlg = d5, completeObj = "obj_Tut_Bicara5", reqCompleted = "obj_Tut_Battle3Guard", showAfter = new[] { "obj_Tut_Battle3Guard" }, hideAfter = new string[0] },
            };

            int interactLayer = LayerMask.NameToLayer("Interactable");
            if (interactLayer < 0) interactLayer = 7;

            foreach (var sp in specs)
            {
                GameObject sGo = PrefabUtility.InstantiatePrefab(senseiPrefab, groupRoot.transform) as GameObject;
                if (sGo == null) continue;
                sGo.name = sp.name;
                sGo.transform.SetPositionAndRotation(sp.pos, sp.rot);
                sGo.transform.localScale = senseiScale;
                SetLayerRecursive(sGo, interactLayer);

                // SENSEI.prefab tidak memiliki komponen Animator di prefab-nya; wajib ditambahkan agar Npc_Idle & Npc_Talking berjalan!
                var sAnim = sGo.GetComponentInChildren<Animator>(true);
                if (sAnim == null) sAnim = sGo.AddComponent<Animator>();
                if (sAnim != null)
                {
                    sAnim.enabled = true;
                    if (senseiAnimCtrl != null) sAnim.runtimeAnimatorController = senseiAnimCtrl;
                    if (senseiAvatar != null) sAnim.avatar = senseiAvatar;
                    sAnim.applyRootMotion = false;
                    sAnim.cullingMode = AnimatorCullingMode.AlwaysAnimate;
                }
                if (senseiMats != null && senseiMats.Length > 0)
                {
                    var smr = sGo.GetComponentInChildren<SkinnedMeshRenderer>(true);
                    if (smr != null) smr.sharedMaterials = senseiMats;
                }

                float invScale = Mathf.Max(0.1f, senseiScale.y) > 0f ? (1f / Mathf.Max(0.1f, senseiScale.y)) : 1f;
                var col = sGo.GetComponent<CapsuleCollider>();
                if (col == null) col = sGo.AddComponent<CapsuleCollider>();
                col.center = new Vector3(0f, 1.0f * invScale, 0f);
                col.radius = 0.55f * invScale;
                col.height = 1.95f * invScale;
                col.isTrigger = false;

                var trigCol = sGo.AddComponent<SphereCollider>();
                trigCol.isTrigger = true;
                trigCol.center = new Vector3(0f, 1.0f * invScale, 0f);
                trigCol.radius = 2.3f * invScale;

                // NpcDialogueCam ditempatkan dalam koordinat dunia agar tidak mengecil ikut localScale SENSEI
                var camGo = new GameObject("NpcDialogueCam", typeof(CinemachineVirtualCamera));
                camGo.transform.SetParent(sGo.transform, false);
                camGo.transform.position = sp.pos + (sp.rot * new Vector3(-0.9f, 1.55f, 1.85f));
                camGo.transform.LookAt(sp.pos + Vector3.up * 1.45f);
                var vcam = camGo.GetComponent<CinemachineVirtualCamera>();
                vcam.Priority = 9;
                vcam.m_Lens.FieldOfView = 55f;

                var dlgTrig = sGo.AddComponent<NPCDialogueTrigger>();
                dlgTrig.dialogue = sp.dlg;
                dlgTrig.npcCamera = vcam;
                dlgTrig.playerCamera = playerDlgCam;
                dlgTrig.choiceCamera = mainChoiceCam;
                dlgTrig.npcAnimator = sAnim;
                dlgTrig.completeObjectiveIdOnEnd = sp.completeObj;

                var io = sGo.AddComponent<InteractObject>();
                io.interactionText = "Tekan F untuk Bicara dengan Sensei";
                io.useAreaTrigger = true;
                io.allowBothRaycastAndTrigger = true;
                io.objectiveId = "";
                io.requireCompletedObjectiveId = sp.reqCompleted;
                if (io.onInteract == null) io.onInteract = new UnityEvent();
                Alur1ExtendedWiring.ClearPersistentCalls(io.onInteract);
                UnityEventTools.AddVoidPersistentListener(io.onInteract, dlgTrig.StartDialogue);

                var vis = sGo.AddComponent<QuestVisibilityToggler>();
                vis.showAfterObjectivesCompleted = sp.showAfter;
                vis.hideAfterObjectivesCompleted = sp.hideAfter;

                EditorUtility.SetDirty(sGo);
            }

            actions.Add($"Configured 5 moving SENSEI stations (Pos1 preserved at {pos1World})");
        }

        private static void SetupParkourObstacles(List<string> actions)
        {
            GameObject groundRoot = GameObject.Find("TUTORIAL GORUND");
            if (groundRoot == null) return;

            GameObject trigRoot = GameObject.Find("TutorialParkourTriggers");
            if (trigRoot != null) Undo.DestroyObjectImmediate(trigRoot);
            trigRoot = new GameObject("TutorialParkourTriggers");
            Undo.RegisterCreatedObjectUndo(trigRoot, "Create TutorialParkourTriggers");

            int rigged = 0;
            for (int i = 1; i <= 5; i++)
            {
                Transform obs = Alur1ExtendedWiring.FindChildRecursive(groundRoot.transform, $"Obstacle{i}");
                if (obs == null) continue;

                var tGo = new GameObject($"Obstacle{i}Trig", typeof(BoxCollider), typeof(QuestTriggerArea));
                tGo.transform.SetParent(trigRoot.transform, false);
                Renderer obsR = obs.GetComponentInChildren<Renderer>(true);
                Vector3 ctr = obsR != null ? obsR.bounds.center : obs.position;
                Vector3 sz = obsR != null ? obsR.bounds.size : new Vector3(3f, 1.5f, 1.5f);
                tGo.transform.position = new Vector3(ctr.x, ctr.y + sz.y * 0.45f, ctr.z);

                var bc = tGo.GetComponent<BoxCollider>();
                bc.isTrigger = true;
                bc.size = new Vector3(Mathf.Max(sz.x + 1.2f, 2.8f), Mathf.Max(sz.y + 1.6f, 2.4f), Mathf.Max(sz.z + 1.6f, 2.6f));

                var qta = tGo.GetComponent<QuestTriggerArea>();
                qta.objectiveId = "obj_Tut_Parkour";
                qta.progressAmount = 1;
                qta.destroyOnTrigger = true;

                rigged++;
            }
            actions.Add($"Wired {rigged} Parkour Obstacle triggers (obj_Tut_Parkour)");
        }

        private static void DisableAlur1Leftovers(List<string> actions)
        {
            GameObject axeProto = GameObject.Find("AxeDropPrototype");
            if (axeProto != null) axeProto.SetActive(false);

            GameObject wall4 = GameObject.Find("4TH WALL ------------");
            if (wall4 != null)
            {
                foreach (var qta in wall4.GetComponentsInChildren<QuestTriggerArea>(true))
                {
                    qta.enabled = false;
                }
            }
            actions.Add("Disabled leftover AxeDropPrototype & 4TH WALL Alur-1 triggers");
        }

        private static void SetupNyusunWithDisruptor(int woodTarget, List<string> actions)
        {
            // Pastikan Item_WoodTutorial siap
            const string itemPath = "Assets/ScriptableObject/Items/Tutorial/Item_WoodTutorial.asset";
            ItemData woodItem = AssetDatabase.LoadAssetAtPath<ItemData>(itemPath);
            if (woodItem == null)
            {
                woodItem = ScriptableObject.CreateInstance<ItemData>();
                AssetDatabase.CreateAsset(woodItem, itemPath);
            }
            woodItem.itemName = "kayu";
            woodItem.questObjectiveId = "obj_Tut_KumpulKayu";
            woodItem.itemType = ItemType.Resource;
            woodItem.maxStackSize = woodTarget;
            woodItem.maxVisualStack = woodTarget;
            woodItem.heldModelName = "Wood";
            woodItem.holdingAnimatorParameter = "IsHoldingWood";
            woodItem.droppedPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(WoodPrefabPath);
            woodItem.pickupDelay = 0.25f;
            woodItem.autoBounceOnStart = false;
            EditorUtility.SetDirty(woodItem);

            // Pindahkan CampfireBuilder ke area TUTORIAL GORUND setelah Obstacle5
            Vector3 campPos = GroundAt(-189.0f, 386.5f);
            var cb = UnityEngine.Object.FindFirstObjectByType<CampfireBlueprint>(FindObjectsInactive.Include);
            if (cb != null)
            {
                Undo.RecordObject(cb.transform, "Move Tutorial CampfireBuilder to plateau");
                cb.transform.position = campPos;
                cb.gameObject.SetActive(true);
                cb.requireObjectiveId = "obj_Tut_KumpulKayu";
                cb.requireObjectiveMinProgress = 1;
                cb.completeObjectiveId = "obj_Tut_TaruhKayu";
                cb.progressPerPiece = true;
                cb.requireAndConsumeHeldWood = true;
                cb.requiredWoodKeyword = "kayu";

                int interactLayer = LayerMask.NameToLayer("Interactable");
                if (interactLayer >= 0) cb.gameObject.layer = interactLayer;

                bool hasTrig = false;
                foreach (var c in cb.GetComponents<Collider>())
                {
                    if (c.isTrigger) { hasTrig = true; break; }
                }
                if (!hasTrig)
                {
                    var trigSc = cb.gameObject.AddComponent<SphereCollider>();
                    trigSc.isTrigger = true;
                    trigSc.center = new Vector3(0f, 0.2f, 0f);
                    trigSc.radius = 0.65f;
                }

                var io = cb.GetComponent<InteractObject>();
                if (io == null) io = cb.gameObject.AddComponent<InteractObject>();
                io.interactionText = "Tekan F untuk Susun Kayu ke Api Unggun";
                io.useAreaTrigger = true;
                io.allowBothRaycastAndTrigger = true;
                io.objectiveId = "";
                io.requireCompletedObjectiveId = "obj_Tut_KumpulKayu";
                io.requireMinObjectiveProgress = 1;
                if (io.onInteract == null) io.onInteract = new UnityEvent();
                Alur1ExtendedWiring.ClearPersistentCalls(io.onInteract);
                UnityEventTools.AddVoidPersistentListener(io.onInteract, cb.PlaceWoodVisual);

                EditorUtility.SetDirty(cb.gameObject);
            }

            // Hapus kayu lama lalu buat SpawnWood sesuai jumlah woodPieces CampfireBuilder di sekitar api unggun
            GameObject woodGroup = GameObject.Find("TutorialWoodGroup");
            if (woodGroup != null) Undo.DestroyObjectImmediate(woodGroup);
            woodGroup = new GameObject("TutorialWoodGroup");
            Undo.RegisterCreatedObjectUndo(woodGroup, "Create TutorialWoodGroup");

            GameObject woodPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(WoodPrefabPath);
            int interactLayerWood = LayerMask.NameToLayer("Interactable");
            if (interactLayerWood < 0) interactLayerWood = 7;

            if (woodPrefab != null)
            {
                for (int i = 0; i < woodTarget; i++)
                {
                    float ang = (i / (float)woodTarget) * Mathf.PI * 2f;
                    float rad = 3.2f + (i % 2) * 0.9f;
                    Vector3 wp = GroundAt(campPos.x + Mathf.Cos(ang) * rad, campPos.z + Mathf.Sin(ang) * rad);
                    GameObject wGo = PrefabUtility.InstantiatePrefab(woodPrefab, woodGroup.transform) as GameObject;
                    wGo.name = $"TutorialWood_{i + 1}";
                    wGo.transform.position = wp + Vector3.up * 0.22f;
                    wGo.layer = interactLayerWood;

                    var di = wGo.GetComponent<DroppedItem>();
                    if (di != null)
                    {
                        di.itemData = woodItem;
                        di.amount = 1;
                        di.groundLayer |= (1 << 0) | (1 << 11) | (1 << 13);
                        di.requireInteractToPickup = true;
                    }
                    var wIo = wGo.GetComponent<InteractObject>();
                    if (wIo == null) wIo = wGo.AddComponent<InteractObject>();
                    wIo.interactionText = "Tekan F untuk Ambil Kayu";
                    wIo.useAreaTrigger = true;
                    wIo.allowBothRaycastAndTrigger = true;
                    if (di != null)
                    {
                        if (wIo.onInteract == null) wIo.onInteract = new UnityEvent();
                        Alur1ExtendedWiring.ClearPersistentCalls(wIo.onInteract);
                        UnityEventTools.AddVoidPersistentListener(wIo.onInteract, di.TryInteractPickup);
                    }

                    // Pastikan tidak memakai VFX Always On Top tembus tembok
                    Transform vfx = Alur1ExtendedWiring.FindChildRecursive(wGo.transform, "VFX_Render_Particles_Always_On_Top_01");
                    if (vfx != null) vfx.gameObject.SetActive(false);

                    var vis = wGo.AddComponent<QuestVisibilityToggler>();
                    vis.showAfterObjectivesCompleted = new[] { "obj_Tut_Parkour" };
                    vis.hideAfterObjectivesCompleted = new[] { "obj_Tut_TaruhKayu" };
                }
            }

            // Spawn Guard Pengganggu saat Nyusun!
            GameObject disRoot = GameObject.Find("TutorialNyusunGuard");
            if (disRoot != null) Undo.DestroyObjectImmediate(disRoot);
            disRoot = new GameObject("TutorialNyusunGuard");
            Undo.RegisterCreatedObjectUndo(disRoot, "Create TutorialNyusunGuard");

            GameObject enemyPrefab = ResolveTutorialEnemyPrefab();
            if (enemyPrefab != null)
            {
                Vector3 gPos = GroundAt(campPos.x + 2.5f, campPos.z + 1.0f);
                GameObject gGo = PrefabUtility.InstantiatePrefab(enemyPrefab, disRoot.transform) as GameObject;
                gGo.name = "Guard_Pengganggu";
                gGo.tag = "Enemy";
                gGo.transform.position = gPos;

                // Buat 3 titik patroli mengelilingi area kayu & api unggun
                var p1 = new GameObject("Patrol_1").transform;
                var p2 = new GameObject("Patrol_2").transform;
                var p3 = new GameObject("Patrol_3").transform;
                p1.SetParent(disRoot.transform, false); p1.position = GroundAt(campPos.x + 2.8f, campPos.z + 1.8f);
                p2.SetParent(disRoot.transform, false); p2.position = GroundAt(campPos.x - 2.8f, campPos.z + 1.8f);
                p3.SetParent(disRoot.transform, false); p3.position = GroundAt(campPos.x, campPos.z - 2.8f);

                var eAi = gGo.GetComponent<EnemyAI>();
                if (eAi != null)
                {
                    eAi.maxHealth = 100f;
                    eAi.deathObjectiveId = "";
                    eAi.requireTakedownObjectiveId = "";
                    eAi.visionRange = 5.5f;
                    eAi.visionAngle = 95f;
                    eAi.isAlerted = false;
                    eAi.attackInterval = 3.2f;
                    eAi.attackRange = 2.6f;
                }
                var patrol = gGo.GetComponent<EnemyPatrol>();
                if (patrol != null)
                {
                    patrol.useFreeflowCombat = false;
                    patrol.enablePatrol = true;
                    patrol.patrolPoints = new[] { p1, p2, p3 };
                    patrol.patrolSpeed = 2.0f;
                    patrol.chaseSpeed = 3.8f;
                }
                var mvr = gGo.GetComponentInChildren<MannequinVisionRenderer>(true);
                if (mvr != null) { mvr.showVision = true; mvr.visionColor = new Color(1f, 0.25f, 0.1f, 0.45f); }

                gGo.AddComponent<TutorialNyusunDisruptor>();
                var vis = gGo.AddComponent<QuestVisibilityToggler>();
                vis.showAfterObjectivesCompleted = new[] { "obj_Tut_Parkour" };
                vis.hideAfterObjectivesCompleted = new[] { "obj_Tut_TaruhKayu" };
            }

            actions.Add($"Moved CampfireBuilder to {campPos}, spawned {woodTarget} TutorialWood & patrolling Guard_Pengganggu");
        }

        private static void SetupStealthParryAndThreeBattleGuards(List<string> actions)
        {
            GameObject guardsRoot = GameObject.Find("TutorialGuards");
            if (guardsRoot != null) Undo.DestroyObjectImmediate(guardsRoot);
            guardsRoot = new GameObject("TutorialGuards");
            Undo.RegisterCreatedObjectUndo(guardsRoot, "Create TutorialGuards");

            GameObject enemyPrefab = ResolveTutorialEnemyPrefab();
            if (enemyPrefab == null) return;

            // 1. Guard Parry (muncul setelah Nyusun / Bicara 2 — Parry BEFORE Stealth!)
            GameObject gParry = PrefabUtility.InstantiatePrefab(enemyPrefab, guardsRoot.transform) as GameObject;
            gParry.name = "Guard_Parry";
            gParry.tag = "Enemy";
            gParry.transform.position = GroundAt(-194.5f, 365.0f);
            gParry.transform.rotation = Quaternion.LookRotation(new Vector3(1f, 0f, 0.2f));
            if (gParry.TryGetComponent<EnemyAI>(out var aiPa))
            {
                aiPa.maxHealth = 120f;
                aiPa.deathObjectiveId = "";
                aiPa.requireTakedownObjectiveId = "";
                aiPa.isAlerted = true;
                aiPa.attackInterval = 2.6f;
                aiPa.attackRange = 3.2f;
            }
            if (gParry.TryGetComponent<EnemyPatrol>(out var patPa))
            {
                patPa.enablePatrol = false;
                patPa.useFreeflowCombat = false;
            }
            var wpPa = gParry.GetComponentInChildren<EnemyWeapon>(true);
            if (wpPa != null) wpPa.damage = 5f;
            var visPa = gParry.AddComponent<QuestVisibilityToggler>();
            visPa.showAfterObjectivesCompleted = new[] { "obj_Tut_Bicara2" };
            visPa.hideAfterObjectivesCompleted = new[] { "obj_Tut_Parry" };

            // 2. Guard Stealth (muncul setelah Parry / Bicara 3, membelakangi pemain, wajib Takedown [E])
            GameObject gStealth = PrefabUtility.InstantiatePrefab(enemyPrefab, guardsRoot.transform) as GameObject;
            gStealth.name = "Guard_Stealth";
            gStealth.tag = "Enemy";
            gStealth.transform.position = GroundAt(-200.0f, 372.0f);
            gStealth.transform.rotation = Quaternion.LookRotation(new Vector3(0f, 0f, -1f));
            if (gStealth.TryGetComponent<EnemyAI>(out var aiSt))
            {
                aiSt.maxHealth = 100f;
                aiSt.deathObjectiveId = "obj_Tut_Stealth";
                aiSt.requireTakedownObjectiveId = "obj_Tut_Stealth";
                aiSt.visionRange = 4.5f;
                aiSt.visionAngle = 90f;
                aiSt.isAlerted = false;
                aiSt.attackInterval = 9999f;
            }
            if (gStealth.TryGetComponent<EnemyPatrol>(out var patSt))
            {
                patSt.enablePatrol = false;
                patSt.useFreeflowCombat = false;
            }
            var mvrSt = gStealth.GetComponentInChildren<MannequinVisionRenderer>(true);
            if (mvrSt != null) { mvrSt.showVision = true; mvrSt.visionColor = new Color(1f, 0f, 0f, 0.5f); }
            var visSt = gStealth.AddComponent<QuestVisibilityToggler>();
            visSt.showAfterObjectivesCompleted = new[] { "obj_Tut_Bicara3" };
            visSt.hideAfterObjectivesCompleted = new[] { "obj_Tut_Stealth" };

            // 3. Battle Samsak: HANYA 3 Guard!
            Vector3[] battleSpots = new[]
            {
                GroundAt(-174.0f, 353.5f),
                GroundAt(-171.5f, 358.0f),
                GroundAt(-177.5f, 352.0f)
            };
            for (int i = 0; i < 3; i++)
            {
                GameObject gb = PrefabUtility.InstantiatePrefab(enemyPrefab, guardsRoot.transform) as GameObject;
                gb.name = $"Guard_Battle_{i + 1}";
                gb.tag = "Enemy";
                gb.transform.position = battleSpots[i];
                gb.transform.rotation = Quaternion.LookRotation(new Vector3(-0.7f, 0f, 0.7f));
                if (gb.TryGetComponent<EnemyAI>(out var aiB))
                {
                    aiB.maxHealth = 28f;
                    aiB.deathObjectiveId = "obj_Tut_Battle3Guard";
                    aiB.requireTakedownObjectiveId = "";
                    aiB.isAlerted = true;
                    aiB.attackInterval = 9999f; // dikontrol Freeflow EnemyCombatManager!
                    aiB.attackRange = 3.0f;
                }
                if (gb.TryGetComponent<EnemyPatrol>(out var patB))
                {
                    patB.useFreeflowCombat = true;
                    patB.movementStyle = EnemyPatrol.CombatMovementStyle.CircleStrafe;
                    patB.enablePatrol = false;
                    patB.chaseSpeed = 4.2f;
                }
                var wpB = gb.GetComponentInChildren<EnemyWeapon>(true);
                if (wpB != null) wpB.damage = 5f;

                var visB = gb.AddComponent<QuestVisibilityToggler>();
                visB.showAfterObjectivesCompleted = new[] { "obj_Tut_Bicara4" };
                visB.hideAfterObjectivesCompleted = new[] { "obj_Tut_Battle3Guard" };
            }

            // Bersihkan objek WIP Guard / Sword Guard liar di root scene (sudah dibungkus ke Guard.prefab & dipasang di TutorialGuards/TutorialNyusunGuard)
            foreach (var root in SceneManager.GetActiveScene().GetRootGameObjects())
            {
                if (root != null && (root.name == "Guard" || root.name == "Sword Guard"))
                {
                    string rName = root.name;
                    Undo.DestroyObjectImmediate(root);
                    actions.Add($"Removed temporary root WIP object ({rName}) after replacing scene guards with {enemyPrefab.name}");
                }
            }

            actions.Add($"Spawned Guard_Stealth, Guard_Parry, & 3 Guard_Battle samsak ({enemyPrefab.name})");
        }

        private static void DecorateTutorialCourtyard(List<string> actions)
        {
            // 1. Pertahankan pencahayaan asli scene Tutorial & pastikan batu tebing Rocks (3) tetap nonaktif
            RestoreOriginalTutorialLighting(actions);

            GameObject envRoot = GameObject.Find("ENVIRONMENT ----------------");
            if (envRoot != null)
            {
                Transform eastRocks = envRoot.transform.Find("Rocks (3)");
                if (eastRocks != null)
                {
                    Undo.RecordObject(eastRocks.gameObject, "Disable Tutorial cliff backdrop Rocks (3)");
                    eastRocks.gameObject.SetActive(false);
                }
            }

            // 2. Bangun root TutorialCourtyardDecor secara bersih (idempoten setiap re-run, tanpa batu/boulder pengganggu)
            GameObject decorRoot = GameObject.Find("TutorialCourtyardDecor");
            if (decorRoot != null) Undo.DestroyObjectImmediate(decorRoot);
            decorRoot = new GameObject("TutorialCourtyardDecor");
            Undo.RegisterCreatedObjectUndo(decorRoot, "Create TutorialCourtyardDecor");

            var treesRoot = new GameObject("PerimeterTrees").transform; treesRoot.SetParent(decorRoot.transform, false);
            var foilageRoot = new GameObject("PerimeterFoliage").transform; foilageRoot.SetParent(decorRoot.transform, false);
            var brazierRoot = new GameObject("CourtyardBraziers").transform; brazierRoot.SetParent(decorRoot.transform, false);
            var campPropsRoot = new GameObject("TrainingStallsAndProps").transform; campPropsRoot.SetParent(decorRoot.transform, false);
            var vfxRoot = new GameObject("CourtyardAtmosphereVFX").transform; vfxRoot.SetParent(decorRoot.transform, false);

            int propCount = 0;

            // Load prefab bawaan proyek yang terverifikasi URP-compatible
            GameObject oakPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/ENV TDD/tree/oakTree.prefab");
            GameObject pinePrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/ENV TDD/tree/pineTree.005.prefab");
            GameObject bushPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/ENV TDD/bush-20260625T013808Z-3-001/bush/bush.prefab");
            GameObject fernPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/ENV TDD/Wildflower/giantFern.prefab");
            GameObject daisyPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/ENV TDD/Wildflower/daisy.prefab");
            GameObject cosmosPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/ENV TDD/Wildflower/cosmos.prefab");
            GameObject grass1 = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/8-13-2026/Grass/Materials/Procegrass/Grass_Clump01GRP.prefab");
            GameObject grass2 = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/8-13-2026/Grass/Materials/Procegrass/Grass_Ckump02GRP.prefab");
            GameObject grass3 = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/8-13-2026/Grass/Materials/Procegrass/Grass_Ckump03GRP.prefab");
            GameObject stallPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/ENV TDD/jajan/tempatJajanan 1.prefab");
            GameObject storePrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/ENV TDD/oldStore/oldStore.prefab");
            GameObject woodPropPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Wood.prefab");
            GameObject swordPropPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/8-13-2026/medievalSword.prefab");
            GameObject leafFallPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/LeavesFallEffect/Prefabs/GreenLeafFall.prefab");
            GameObject yellowLeafPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/LeavesFallEffect/Prefabs/YellowLeafFall.prefab");
            GameObject fallbackFirePrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Hovl Studio/Procedural fire/Prefabs/Magic fire 0.prefab");

            // A. Pohon di sudut-sudut & pinggir tembok pelataran (tidak menghalangi rute gameplay & NavMesh tengah)
            var treeSpots = new (float x, float z, float scale, float rotY, bool usePine)[]
            {
                (-221.5f, 396.5f, 0.92f, 25f, false),
                (-219.5f, 372.5f, 0.88f, 110f, true),
                (-209.5f, 344.5f, 0.90f, 45f, false),
                (-154.0f, 382.5f, 0.86f, 195f, false),
                (-157.5f, 401.5f, 0.95f, 310f, true),
                (-166.5f, 412.5f, 0.92f, 140f, false),
                (-198.0f, 414.5f, 0.94f, 65f, true),
                (-154.5f, 354.5f, 0.85f, 250f, false),
            };
            foreach (var ts in treeSpots)
            {
                GameObject src = ts.usePine && pinePrefab != null ? pinePrefab : oakPrefab;
                if (src == null) continue;
                var go = InstantiateDecorProp(src, treesRoot, $"CourtyardTree_{propCount++}", GroundAt(ts.x, ts.z), ts.rotY, ts.scale, keepColliders: true);
                if (go != null) SetLayerRecursive(go, 12); // Obstacle layer
            }

            // B. Rumpun semak, paku, bunga liar, & rumput tepi pelataran (tanpa batu agar lantai & NavMesh bersih)
            var foliageCenters = new (float x, float z, float spread, int count)[]
            {
                (-218f, 394f, 4.2f, 6),
                (-216f, 375f, 3.8f, 5),
                (-212f, 355f, 4.2f, 6),
                (-204f, 344f, 3.2f, 5),
                (-163f, 348f, 3.0f, 5),
                (-155f, 360f, 3.5f, 5),
                (-155f, 378f, 3.8f, 6),
                (-161f, 396f, 4.0f, 6),
                (-175f, 397f, 2.5f, 4),
                (-199f, 396f, 3.0f, 5),
                (-186f, 346f, 2.8f, 5),
                (-170f, 346f, 2.8f, 5),
            };
            GameObject[] foliagePool = new[] { bushPrefab, fernPrefab, daisyPrefab, cosmosPrefab, grass1, grass2, grass3 };
            System.Random rng = new System.Random(175);
            foreach (var fc in foliageCenters)
            {
                for (int i = 0; i < fc.count; i++)
                {
                    float ang = (float)(rng.NextDouble() * Math.PI * 2.0);
                    float dist = 0.6f + (float)(rng.NextDouble() * fc.spread);
                    float px = fc.x + Mathf.Cos(ang) * dist;
                    float pz = fc.z + Mathf.Sin(ang) * dist;
                    GameObject pick = foliagePool[(propCount + i) % foliagePool.Length];
                    if (pick == null) continue;
                    float sc = (pick == bushPrefab) ? (0.75f + (float)rng.NextDouble() * 0.45f)
                             : (pick == grass1 || pick == grass2 || pick == grass3) ? (1.15f + (float)rng.NextDouble() * 0.55f)
                             : (0.85f + (float)rng.NextDouble() * 0.5f);
                    InstantiateDecorProp(pick, foilageRoot, $"DecorFoliage_{propCount++}", GroundAt(px, pz), (float)rng.NextDouble() * 360f, sc, keepColliders: false);
                }
            }

            // C. 4 Obor api kayu menyala di tangga Keraton & Gerbang Candi Bentar (tanpa StonePlinth batu)
            GameObject campfireFireTemplate = null;
            var cb = UnityEngine.Object.FindFirstObjectByType<CampfireBlueprint>(FindObjectsInactive.Include);
            if (cb != null)
            {
                Transform fTr = Alur1ExtendedWiring.FindChildRecursive(cb.transform, "VFX_Fire_01_Big_Smoke");
                if (fTr != null) campfireFireTemplate = fTr.gameObject;
            }
            var brazierSpots = new (string name, float x, float z)[]
            {
                ("DecorBrazier_KeratonL", -179.4f, 392.4f),
                ("DecorBrazier_KeratonR", -196.2f, 392.4f),
                ("DecorBrazier_CandiL", -183.8f, 349.6f),
                ("DecorBrazier_CandiR", -171.6f, 349.6f),
            };
            foreach (var bz in brazierSpots)
            {
                Vector3 basePos = GroundAt(bz.x, bz.z);
                var host = new GameObject(bz.name);
                host.transform.SetParent(brazierRoot, false);
                host.transform.position = basePos;

                if (woodPropPrefab != null)
                {
                    for (int l = 0; l < 2; l++)
                    {
                        var logBase = InstantiateDecorProp(woodPropPrefab, host.transform, $"FirewoodBase_{l}", basePos + Vector3.up * 0.08f, 35f + l * 90f, 0.30f, keepColliders: false);
                        if (logBase != null) logBase.transform.localScale = new Vector3(0.30f, 0.30f, 0.30f);
                    }
                }
                GameObject flameSrc = campfireFireTemplate != null ? campfireFireTemplate : fallbackFirePrefab;
                if (flameSrc != null)
                {
                    GameObject fire = flameSrc.scene.IsValid()
                        ? UnityEngine.Object.Instantiate(flameSrc, host.transform)
                        : PrefabUtility.InstantiatePrefab(flameSrc, host.transform) as GameObject;
                    if (fire != null)
                    {
                        fire.name = "BrazierFireVFX";
                        fire.SetActive(true);
                        fire.transform.position = basePos + Vector3.up * 0.25f;
                        fire.transform.localScale = Vector3.one * 0.52f;
                        foreach (var col in fire.GetComponentsInChildren<Collider>(true)) col.enabled = false;
                    }
                }
                propCount++;
            }

            // E. Paviliun / Stand Perbekalan & Rak Latihan Prajurit di sisi Barat pelataran (bebas dari jalur tarung)
            if (stallPrefab != null)
            {
                Vector3 stPos = GroundAt(-214.0f, 361.5f);
                var stall = InstantiateDecorProp(stallPrefab, campPropsRoot, "DecorStall_TrainingSupplies", stPos, 85f, 0.92f, keepColliders: true);
                if (stall != null) SetLayerRecursive(stall, 12);

                if (woodPropPrefab != null)
                {
                    for (int w = 0; w < 3; w++)
                    {
                        Vector3 lw = GroundAt(-211.6f, 359.5f + w * 0.42f);
                        var log = InstantiateDecorProp(woodPropPrefab, campPropsRoot, $"DecorLogStack_{w}", lw + Vector3.up * 0.14f, 15f + w * 8f, 0.95f, keepColliders: false);
                        if (log != null) log.transform.localScale = new Vector3(0.45f, 0.45f, 0.45f);
                    }
                }
                if (swordPropPrefab != null)
                {
                    Vector3 swPos = GroundAt(-212.2f, 363.2f);
                    var sw = InstantiateDecorProp(swordPropPrefab, campPropsRoot, "DecorPracticeSword", swPos + Vector3.up * 0.45f, 20f, 1.0f, keepColliders: false);
                    if (sw != null) sw.transform.rotation = Quaternion.Euler(22f, 80f, 12f);
                }
            }
            if (storePrefab != null)
            {
                Vector3 oldStPos = GroundAt(-215.5f, 391.0f);
                var st2 = InstantiateDecorProp(storePrefab, campPropsRoot, "DecorStall_WestPavilion", oldStPos, 115f, 0.95f, keepColliders: true);
                if (st2 != null) SetLayerRecursive(st2, 12);
            }

            // F. Falling Leaves di tengah pelataran Tutorial (tanpa menambah SunShafts/lighting baru agar pencahayaan mengikuti scene asli)
            if (leafFallPrefab != null)
            {
                var lf = PrefabUtility.InstantiatePrefab(leafFallPrefab, vfxRoot) as GameObject;
                if (lf != null)
                {
                    lf.name = "DecorGreenLeafFall_Courtyard";
                    lf.transform.position = new Vector3(-182f, 66.0f, 376f);
                }
            }
            if (yellowLeafPrefab != null)
            {
                var ylf = PrefabUtility.InstantiatePrefab(yellowLeafPrefab, vfxRoot) as GameObject;
                if (ylf != null)
                {
                    ylf.name = "DecorYellowLeafFall_Courtyard";
                    ylf.transform.position = new Vector3(-174f, 65.0f, 358f);
                }
            }

            actions.Add($"Enriched Tutorial courtyard with original scene lighting, Rocks(3) disabled, stone-free braziers, stalls, & foliage ({propCount} props)");
        }

        private static void RestoreOriginalTutorialLighting(List<string> actions)
        {
            Light sun = GameObject.Find("UI / SYSTEM ---------------------/LightSetup/Directional Light")?.GetComponent<Light>();
            if (sun == null)
            {
                foreach (var l in UnityEngine.Object.FindObjectsByType<Light>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                {
                    if (l.type == LightType.Directional && l.gameObject.activeInHierarchy)
                    {
                        sun = l;
                        break;
                    }
                }
            }

            if (sun != null)
            {
                Undo.RecordObject(sun.transform, "Restore Original Tutorial Sun Transform");
                Undo.RecordObject(sun, "Restore Original Tutorial Sun Light");
                if (sun.transform.parent != null && sun.transform.parent.name == "LightSetup")
                {
                    sun.transform.localPosition = new Vector3(18.73306f, 39.521683f, -17.352291f);
                }
                sun.transform.localRotation = new Quaternion(0.22632211f, -0.29748902f, -0.07377763f, 0.9245731f);
                sun.enabled = true;
                sun.color = new Color(1f, 1f, 1f, 0f);
                sun.intensity = 5f;
                sun.useColorTemperature = true;
                sun.colorTemperature = 4000f;
                sun.shadows = LightShadows.Soft;
                sun.bounceIntensity = 1f;
                EditorUtility.SetDirty(sun.gameObject);
            }

            RenderSettings.fog = false;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = new Color(0.8602941f, 0.8602941f, 0.8602941f, 1f);
            RenderSettings.fogDensity = 0.011f;
            RenderSettings.fogStartDistance = 200f;
            RenderSettings.fogEndDistance = 1800f;

            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Skybox;
            RenderSettings.ambientSkyColor = new Color(0.212f, 0.227f, 0.259f, 1f);
            RenderSettings.ambientEquatorColor = new Color(0.114f, 0.125f, 0.133f, 1f);
            RenderSettings.ambientGroundColor = new Color(0.047f, 0.043f, 0.035f, 1f);
            RenderSettings.ambientIntensity = 1f;
            RenderSettings.subtractiveShadowColor = new Color(0.42f, 0.478f, 0.627f, 1f);
            RenderSettings.defaultReflectionMode = UnityEngine.Rendering.DefaultReflectionMode.Skybox;
            RenderSettings.reflectionIntensity = 1f;
            RenderSettings.sun = null;

            Material origSky = AssetDatabase.LoadAssetAtPath<Material>("Assets/LaFinca/Midgard Skybox Prime/Skyboxs/4K/Midgard Prime 07 - Sunlit Cumulus Isles - High Cloud Bloom 4K.mat");
            if (origSky != null)
            {
                RenderSettings.skybox = origSky;
            }

            DynamicGI.UpdateEnvironment();
            actions.Add("Restored original Tutorial Directional Light (HEAD quat & intensity=5 temp=4000) and Skybox RenderSettings");
        }

        private static void RemoveExtraTutorialLightingObjects(List<string> actions)
        {
            int removed = 0;
            GameObject decor = GameObject.Find("TutorialCourtyardDecor");
            if (decor != null)
            {
                var toRemove = new List<GameObject>();
                foreach (var l in decor.GetComponentsInChildren<Light>(true))
                {
                    if (l != null && l.name == "WarmGlow")
                        toRemove.Add(l.gameObject);
                }
                Transform extraShaft = decor.transform.Find("CourtyardAtmosphereVFX/DecorSunShaft_Courtyard");
                if (extraShaft != null) toRemove.Add(extraShaft.gameObject);

                foreach (var go in toRemove)
                {
                    if (go != null)
                    {
                        Undo.DestroyObjectImmediate(go);
                        removed++;
                    }
                }
            }
            if (removed > 0)
            {
                actions.Add($"Removed {removed} added WarmGlow/DecorSunShaft_Courtyard light objects");
            }
        }

        private static GameObject InstantiateDecorProp(GameObject prefab, Transform parent, string name, Vector3 pos, float rotY, float uniformScale, bool keepColliders)
        {
            if (prefab == null) return null;
            GameObject go = PrefabUtility.InstantiatePrefab(prefab, parent) as GameObject;
            if (go == null) go = UnityEngine.Object.Instantiate(prefab, parent);
            if (go == null) return null;
            go.name = name;
            go.transform.SetPositionAndRotation(pos, Quaternion.Euler(0f, rotY, 0f));
            go.transform.localScale = Vector3.one * uniformScale;
            if (!keepColliders)
            {
                foreach (var c in go.GetComponentsInChildren<Collider>(true)) c.enabled = false;
                foreach (var rb in go.GetComponentsInChildren<Rigidbody>(true)) UnityEngine.Object.DestroyImmediate(rb);
                foreach (var di in go.GetComponentsInChildren<DroppedItem>(true)) UnityEngine.Object.DestroyImmediate(di);
                foreach (var io in go.GetComponentsInChildren<InteractObject>(true)) UnityEngine.Object.DestroyImmediate(io);
            }
            return go;
        }

        private static void TuneTutorialAmbienceAudio(List<string> actions)
        {
            // Pelankan audio gelombang laut ("Laut") di tengah pelataran daratan agar Gamelan & suasana latihan terdengar seimbang
            int oceanTuned = 0;
            foreach (var src in UnityEngine.Object.FindObjectsByType<AudioSource>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (src == null) continue;
                string nm = src.gameObject.name;
                string clipNm = src.clip != null ? src.clip.name.ToLowerInvariant() : "";
                if (nm.IndexOf("Laut", StringComparison.OrdinalIgnoreCase) >= 0 || clipNm.Contains("laut"))
                {
                    Undo.RecordObject(src, "Subdue ocean audio in Tutorial courtyard");
                    src.volume = 0.04f;
                    EditorUtility.SetDirty(src);
                    oceanTuned++;
                }
            }
            if (oceanTuned > 0)
            {
                actions.Add($"Subdued {oceanTuned} ocean AudioSources ('Laut') to 0.04 in Tutorial");
            }
        }

        private static void EnsureAndBakeTutorialNavMesh(List<string> actions)
        {
            GameObject groundRoot = GameObject.Find("TUTORIAL GORUND");
            GameObject host = groundRoot != null ? groundRoot : GameObject.Find("ENVIRONMENT ----------------");
            if (host == null) return;

            var surface = UnityEngine.Object.FindFirstObjectByType<NavMeshSurface>(FindObjectsInactive.Include);
            if (surface == null)
            {
                surface = Undo.AddComponent<NavMeshSurface>(host);
            }
            surface.collectObjects = CollectObjects.Volume;
            surface.center = surface.transform.InverseTransformPoint(new Vector3(-184f, 60f, 368f));
            surface.size = new Vector3(115f, 35f, 115f);
            surface.layerMask = (1 << 0) | (1 << 11) | (1 << 12) | (1 << 13);
            surface.useGeometry = NavMeshCollectGeometry.PhysicsColliders;
            surface.BuildNavMesh();
            EditorUtility.SetDirty(surface);
            actions.Add($"Baked Volume NavMeshSurface for Tutorial plateau on {surface.name}");
        }

        private static Vector3 GroundAt(float x, float z)
        {
            return new Vector3(x, SampleGroundY(x, z, 57.166f), z);
        }

        private static float SampleGroundY(float x, float z, float fallbackY)
        {
            int mask = (1 << 0) | (1 << 11) | (1 << 13);
            var hits = Physics.RaycastAll(new Vector3(x, fallbackY + 2.4f, z), Vector3.down, 12f, mask);
            float bestY = fallbackY;
            float bestDiff = float.MaxValue;
            foreach (var h in hits)
            {
                if (h.collider == null || h.collider.isTrigger) continue;
                string nm = h.collider.name.ToLowerInvariant();
                if (nm.Contains("tree") || nm.Contains("pine") || nm.Contains("oak") || nm.Contains("roof")
                    || nm.Contains("kerj") || nm.Contains("kerajaan") || nm.Contains("wall") || nm.Contains("obstacle")
                    || nm.Contains("bush") || nm.Contains("wood") || nm.Contains("campfire") || nm.Contains("sensei") || nm.Contains("guard")
                    || nm.Contains("decor") || nm.Contains("brazier") || nm.Contains("stone") || nm.Contains("grass")
                    || nm.Contains("fern") || nm.Contains("daisy") || nm.Contains("cosmos") || nm.Contains("stall") || nm.Contains("sword"))
                    continue;
                float diff = Mathf.Abs(h.point.y - fallbackY);
                if (diff < bestDiff)
                {
                    bestDiff = diff;
                    bestY = h.point.y;
                }
            }
            if (bestDiff < 6f) return bestY;
            if (Terrain.activeTerrain != null)
            {
                return Terrain.activeTerrain.SampleHeight(new Vector3(x, 0f, z)) + Terrain.activeTerrain.transform.position.y;
            }
            return fallbackY;
        }

        private static void SetLayerRecursive(GameObject go, int layer)
        {
            if (go == null) return;
            foreach (Transform t in go.GetComponentsInChildren<Transform>(true))
            {
                t.gameObject.layer = layer;
            }
        }

        private static void EnsureFolder(string assetPath)
        {
            string[] parts = assetPath.Split('/');
            string cur = parts[0];
            for (int i = 1; i < parts.Length; i++)
            {
                string next = cur + "/" + parts[i];
                if (!AssetDatabase.IsValidFolder(next))
                {
                    AssetDatabase.CreateFolder(cur, parts[i]);
                }
                cur = next;
            }
        }

        public static string AuditTutorialChoicesComparison()
        {
            if (EditorApplication.isPlaying)
                return "{\"status\":\"error\",\"error\":\"Stop Play Mode first.\"}";

            string startScene = EditorSceneManager.GetActiveScene().path;
            var sb = new System.Text.StringBuilder();
            sb.Append("{");
            sb.Append("\"tutorial\":").Append(AuditSceneChoicesReadOnly(TutorialScenePath)).Append(",");
            sb.Append("\"alur1\":").Append(AuditSceneChoicesReadOnly(Alur1ScenePath));
            sb.Append("}");

            if (!string.IsNullOrEmpty(startScene) && System.IO.File.Exists(startScene))
                EditorSceneManager.OpenScene(startScene, OpenSceneMode.Single);

            return sb.ToString();
        }

        private static string AuditSceneChoicesReadOnly(string scenePath)
        {
            EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
            var sb = new System.Text.StringBuilder();
            sb.Append("{");
            sb.Append("\"scene\":\"").Append(Esc(scenePath)).Append("\",");

            // 1. DialogueManager audit
            var dms = UnityEngine.Object.FindObjectsByType<DialogueManager>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            sb.Append("\"dialogueManagers\":[");
            for (int i = 0; i < dms.Length; i++)
            {
                var d = dms[i];
                if (i > 0) sb.Append(",");
                sb.Append("{");
                sb.Append("\"path\":\"").Append(Esc(GetPath(d.transform))).Append("\",");
                sb.Append("\"actInH\":").Append(d.gameObject.activeInHierarchy ? "true" : "false").Append(",");
                sb.Append("\"en\":").Append(d.enabled ? "true" : "false").Append(",");
                sb.Append("\"subPanel\":\"").Append(d.subtitlePanel != null ? Esc(GetPath(d.subtitlePanel.transform)) : "null").Append("\",");
                sb.Append("\"panels\":[");
                if (d.choicePanels != null)
                {
                    for (int p = 0; p < d.choicePanels.Length; p++)
                    {
                        if (p > 0) sb.Append(",");
                        var gp = d.choicePanels[p];
                        if (gp == null) { sb.Append("\"null\""); continue; }
                        var cv = gp.GetComponent<Canvas>();
                        var ray = gp.GetComponent<UnityEngine.UI.GraphicRaycaster>();
                        var cg = gp.GetComponent<CanvasGroup>();
                        var rt = gp.GetComponent<RectTransform>();
                        string camStr = cv != null && cv.worldCamera != null ? cv.worldCamera.name : "null";
                        string extra = $"mode={(cv != null ? cv.renderMode.ToString() : "-")},cam={camStr},sort={(cv != null ? cv.sortingOrder : -1)},lrot={gp.transform.localEulerAngles.ToString("F1")},sc={gp.transform.localScale.ToString("F3")},lsc={gp.transform.lossyScale.ToString("F4")},apos={(rt != null ? rt.anchoredPosition.ToString("F2") : "-")},sz={(rt != null ? rt.sizeDelta.ToString("F1") : "-")},ray={(ray != null && ray.enabled)},blk={ray != null && ray.blockingObjects != UnityEngine.UI.GraphicRaycaster.BlockingObjects.None},cg={(cg != null ? $"a:{cg.alpha:0.##},int:{cg.interactable},blk:{cg.blocksRaycasts}" : "none")},actSelf={gp.activeSelf}";
                        sb.Append("\"").Append(Esc(GetPath(gp.transform) + " [" + extra + "]")).Append("\"");
                    }
                }
                sb.Append("],\"containers\":[");
                if (d.choiceContainers != null)
                {
                    for (int c = 0; c < d.choiceContainers.Length; c++)
                    {
                        if (c > 0) sb.Append(",");
                        var tr = d.choiceContainers[c];
                        if (tr == null) { sb.Append("\"null\""); continue; }
                        var vlg = tr.GetComponent<VerticalLayoutGroup>();
                        var csf = tr.GetComponent<ContentSizeFitter>();
                        var rt = tr as RectTransform;
                        string ex = $"ch={tr.childCount},sc={tr.localScale.ToString("F3")},apos={(rt != null ? rt.anchoredPosition.ToString("F2") : "-")},sz={(rt != null ? rt.sizeDelta.ToString("F1") : "-")},vlg={(vlg != null && vlg.enabled ? $"spc={vlg.spacing},al={vlg.childAlignment}" : "none")},csf={(csf != null ? $"{csf.horizontalFit}/{csf.verticalFit}" : "none")}";
                        sb.Append("\"").Append(Esc(GetPath(tr) + " [" + ex + "]")).Append("\"");
                    }
                }
                sb.Append("],\"prefabs\":[");
                if (d.choiceButtonPrefabs != null)
                {
                    for (int p = 0; p < d.choiceButtonPrefabs.Length; p++)
                    {
                        if (p > 0) sb.Append(",");
                        var pf = d.choiceButtonPrefabs[p];
                        if (pf == null) { sb.Append("\"null\""); continue; }
                        string assetPath = AssetDatabase.GetAssetPath(pf);
                        var btn = pf.GetComponent<Button>();
                        var img = pf.GetComponent<Image>();
                        var tmp = pf.GetComponentInChildren<TMP_Text>(true);
                        var cg = pf.GetComponent<CanvasGroup>();
                        var le = pf.GetComponent<LayoutElement>();
                        var csf = pf.GetComponent<ContentSizeFitter>();
                        var rt = pf.GetComponent<RectTransform>();
                        string ex = $"path={assetPath},btn={(btn != null ? btn.interactable.ToString() : "none")},imgRay={(img != null ? img.raycastTarget.ToString() : "-")},tmpRay={(tmp != null ? tmp.raycastTarget.ToString() : "-")},fnt={(tmp != null && tmp.font != null ? tmp.font.name : "-")},sz={(rt != null ? rt.sizeDelta.ToString("F1") : "-")},le={(le != null ? $"{le.preferredWidth}x{le.preferredHeight}" : "-")},csf={(csf != null ? $"{csf.horizontalFit}/{csf.verticalFit}" : "-")},cg={(cg != null ? $"blk:{cg.blocksRaycasts}" : "none")}";
                        sb.Append("\"").Append(Esc(pf.name + " [" + ex + "]")).Append("\"");
                    }
                }
                sb.Append("]}");
            }
            sb.Append("],");

            // 2. ChoiceWallDetector & Cameras
            var cwds = UnityEngine.Object.FindObjectsByType<ChoiceWallDetector>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            sb.Append("\"wallDetectors\":[");
            for (int i = 0; i < cwds.Length; i++)
            {
                var w = cwds[i];
                if (i > 0) sb.Append(",");
                string info = $"{GetPath(w.transform)} actInH={w.gameObject.activeInHierarchy} en={w.enabled} mask={w.obstacleLayer.value} frontCam={(w.frontCamera != null ? w.frontCamera.name : "null")} player={(w.playerTransform != null ? w.playerTransform.name : "null")} mainCv={(w.mainCanvas != null ? GetPath(w.mainCanvas.transform) : "null")} frontCv={(w.frontCanvas != null ? GetPath(w.frontCanvas.transform) : "null")}";
                sb.Append("\"").Append(Esc(info)).Append("\"");
            }
            sb.Append("],");

            sb.Append("\"choiceCams\":[");
            var vcams = UnityEngine.Object.FindObjectsByType<CinemachineVirtualCameraBase>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            bool firstCam = true;
            foreach (var v in vcams)
            {
                if (!v.name.Contains("Choice") && !v.name.Contains("Dialogue") && !v.name.Contains("Follow") && v.GetComponent<CinemachineVirtualCamera>() == null) continue;
                if (!v.name.Contains("Choice") && !v.name.Contains("Dialogue") && !v.name.Contains("Follow") && v.name != "PlayerArmature") continue;
                if (!firstCam) sb.Append(",");
                firstCam = false;
                var cvc = v as CinemachineVirtualCamera;
                var col = v.GetComponent<CinemachineCollider>();
                string fov = cvc != null ? cvc.m_Lens.FieldOfView.ToString("0.#") : "-";
                string info = $"{GetPath(v.transform)} actInH={v.gameObject.activeInHierarchy} en={v.enabled} prio={v.Priority} fov={fov} col={(col != null && col.enabled)} lpos={v.transform.localPosition.ToString("F2")} follow={(v.Follow != null ? v.Follow.name : "null")} look={(v.LookAt != null ? v.LookAt.name : "null")}";
                sb.Append("\"").Append(Esc(info)).Append("\"");
            }
            sb.Append("],");

            // 3. EventSystems & Blocking Screen Canvases
            var evs = UnityEngine.Object.FindObjectsByType<UnityEngine.EventSystems.EventSystem>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            sb.Append("\"eventSystems\":[");
            for (int i = 0; i < evs.Length; i++)
            {
                if (i > 0) sb.Append(",");
                var es = evs[i];
                var mods = es.GetComponents<UnityEngine.EventSystems.BaseInputModule>();
                var mNames = new List<string>();
                foreach (var m in mods) mNames.Add($"{m.GetType().Name}(en={m.enabled})");
                sb.Append("\"").Append(Esc($"{GetPath(es.transform)} actInH={es.gameObject.activeInHierarchy} mods=[{string.Join(",", mNames)}]")).Append("\"");
            }
            sb.Append("],");

            // 4. All Canvases & potential raycast blockers
            var canvases = UnityEngine.Object.FindObjectsByType<Canvas>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            sb.Append("\"allCanvases\":[");
            for (int i = 0; i < canvases.Length; i++)
            {
                if (i > 0) sb.Append(",");
                var cv = canvases[i];
                var ray = cv.GetComponent<UnityEngine.UI.GraphicRaycaster>();
                var cg = cv.GetComponent<CanvasGroup>();
                sb.Append("\"").Append(Esc($"{GetPath(cv.transform)} actSelf={cv.gameObject.activeSelf} actInH={cv.gameObject.activeInHierarchy} mode={cv.renderMode} sort={cv.sortingOrder} ray={(ray != null && ray.enabled)} cg={(cg != null ? $"a:{cg.alpha:0.##},blk:{cg.blocksRaycasts}" : "none")} lsc={cv.transform.localScale.ToString("F3")}")).Append("\"");
            }
            sb.Append("],");

            // 5. All NPCDialogueTriggers
            var trigs = UnityEngine.Object.FindObjectsByType<NPCDialogueTrigger>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            sb.Append("\"npcTriggers\":[");
            for (int i = 0; i < trigs.Length; i++)
            {
                if (i > 0) sb.Append(",");
                var t = trigs[i];
                int choiceNodes = 0;
                if (t.dialogue != null && t.dialogue.nodes != null)
                    foreach (var n in t.dialogue.nodes) if (n != null && n.hasChoices) choiceNodes++;
                string info = $"{GetPath(t.transform)} actInH={t.gameObject.activeInHierarchy} dlg={(t.dialogue != null ? t.dialogue.name : "null")} chNodes={choiceNodes} savedPath={(t.savedPath != null ? t.savedPath.Count : 0)} npcCam={(t.npcCamera != null ? t.npcCamera.name : "null")} plCam={(t.playerCamera != null ? t.playerCamera.name : "null")} chCam={(t.choiceCamera != null ? t.choiceCamera.name : "null")} obj={t.completeObjectiveIdOnEnd}";
                sb.Append("\"").Append(Esc(info)).Append("\"");
            }
            sb.Append("],");

            // 6. All ThirdPersonControllers & MainChoiceCanvas / Wall layers
            var tpcs = UnityEngine.Object.FindObjectsByType<StarterAssets.ThirdPersonController>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            sb.Append("\"tpcs\":[");
            for (int i = 0; i < tpcs.Length; i++)
            {
                if (i > 0) sb.Append(",");
                var t = tpcs[i];
                var snap = t.GetComponent<SnapTrapSkill>();
                var rootVc = t.GetComponent<CinemachineVirtualCameraBase>();
                var gmSib = t.transform.parent != null ? t.transform.parent.childCount : 0;
                sb.Append("\"").Append(Esc($"{GetPath(t.transform)} actInH={t.gameObject.activeInHierarchy} gnd={t.GroundLayers.value} snap={(snap != null && snap.enabled)} rootVcam={(rootVc != null)} parCh={gmSib}")).Append("\"");
            }
            sb.Append("],");

            var qms = UnityEngine.Object.FindObjectsByType<QuestManager>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            sb.Append("\"questManagers\":[");
            for (int i = 0; i < qms.Length; i++)
            {
                if (i > 0) sb.Append(",");
                sb.Append("\"").Append(Esc($"{GetPath(qms[i].transform)} actInH={qms[i].gameObject.activeInHierarchy} auto={(qms[i].autoStartQuest != null ? qms[i].autoStartQuest.name : "null")}")).Append("\"");
            }
            sb.Append("],");

            var sampleWall = GameObject.Find("TUTORIAL GORUND/wall.001 (1)");
            sb.Append("\"wallLayer\":\"").Append(sampleWall != null ? $"{sampleWall.layer}({LayerMask.LayerToName(sampleWall.layer)})" : "none").Append("\",");

            sb.Append("\"playerMgrDetails\":[");
            bool firstPm = true;
            foreach (var r in SceneManager.GetActiveScene().GetRootGameObjects())
            {
                if (r.name == "PlayerManager" || r.name == "ALIVE ---------------------")
                {
                    if (!firstPm) sb.Append(",");
                    firstPm = false;
                    var children = new List<string>();
                    foreach (Transform ch in r.transform)
                    {
                        var qmC = ch.GetComponentInChildren<QuestManager>(true);
                        var coachC = ch.GetComponentInChildren<TutorialFeatureCoach>(true);
                        var dmC = ch.GetComponentInChildren<DialogueManager>(true);
                        var sfC = ch.GetComponentInChildren<ScreenFader>(true);
                        var pcC = ch.GetComponentInChildren<PlayerControl>(true);
                        string extra = $"act={ch.gameObject.activeSelf} ch={ch.childCount}";
                        if (qmC != null) extra += $" qmAct={qmC.gameObject.activeSelf} auto={(qmC.autoStartQuest != null ? qmC.autoStartQuest.name : "null")} onAll={qmC.onAllQuestsCompleted.GetPersistentEventCount()}";
                        if (coachC != null) extra += $" coach=true";
                        if (dmC != null) extra += $" dm=true";
                        if (sfC != null) extra += $" sf=true";
                        if (pcC != null) extra += $" hasSword={pcC.hasSwordEquipped} reqSword={pcC.requireSwordToAttack}";
                        children.Add($"{ch.name}({extra})");
                    }
                    sb.Append("\"").Append(Esc($"{r.name} [act={r.activeSelf}]: " + string.Join("; ", children))).Append("\"");
                }
            }
            sb.Append("]}");
            return sb.ToString();
        }

        private const string ChoiceAuditReqFile = "Temp/choice_audit_req.txt";
        private const string ChoiceAuditResFile = "Temp/choice_audit_res.json";
        private const string ChoiceAuditShotFile = "Temp/choice_audit_screen.png";
        private const string ChoiceAuditShotFrontFile = "Temp/choice_audit_front.png";
        private static int choiceAuditStage = 0;
        private static double choiceAuditTimer = 0;
        private static System.Text.StringBuilder choiceAuditSb;
        private static GameObject choiceAuditWallBlocker;

        private static void CaptureMainCamShot(Camera cam, string filePath)
        {
            if (cam == null) return;
            var rtTex = new RenderTexture(1280, 720, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
            var prevTarget = cam.targetTexture;
            cam.targetTexture = rtTex;
            cam.Render();
            RenderTexture.active = rtTex;
            var tex = new Texture2D(1280, 720, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0);
            tex.Apply();
            System.IO.File.WriteAllBytes(filePath, tex.EncodeToPNG());
            cam.targetTexture = prevTarget;
            RenderTexture.active = null;
            UnityEngine.Object.Destroy(tex);
            UnityEngine.Object.Destroy(rtTex);
        }

        private static UnityEngine.UI.Button AppendChoiceButtonsAndDiag(
            System.Text.StringBuilder sb,
            string prefix,
            DialogueManager dm,
            Camera mainCam,
            UnityEngine.EventSystems.EventSystem es,
            int targetContIdx)
        {
            var brain = UnityEngine.Object.FindFirstObjectByType<CinemachineBrain>();
            sb.Append($"\"{prefix}LiveVcam\":\"").Append(brain != null && brain.ActiveVirtualCamera != null ? Esc(brain.ActiveVirtualCamera.Name) : "null").Append("\",");
            sb.Append($"\"{prefix}MainCam\":\"").Append(mainCam != null ? Esc($"{mainCam.name} pos={mainCam.transform.position.ToString("F2")} fwd={mainCam.transform.forward.ToString("F2")}") : "null").Append("\",");

            var cwd = UnityEngine.Object.FindFirstObjectByType<ChoiceWallDetector>(FindObjectsInactive.Include);
            if (cwd != null)
            {
                var mcV = cwd.GetComponent<CinemachineVirtualCameraBase>();
                sb.Append($"\"{prefix}Cwd\":{{\"path\":\"").Append(Esc(GetPath(cwd.transform)))
                    .Append("\",\"mainPrio\":").Append(mcV != null ? mcV.Priority : -1)
                    .Append(",\"frontPrio\":").Append(cwd.frontCamera != null ? cwd.frontCamera.Priority : -1)
                    .Append(",\"mainCvAct\":").Append(cwd.mainCanvas != null && cwd.mainCanvas.activeInHierarchy ? "true" : "false")
                    .Append(",\"frontCvAct\":").Append(cwd.frontCanvas != null && cwd.frontCanvas.activeInHierarchy ? "true" : "false").Append("},");
            }

            sb.Append($"\"{prefix}Buttons\":[");
            UnityEngine.UI.Button targetActiveBtn = null;
            if (dm != null && dm.choiceContainers != null)
            {
                bool firstB = true;
                for (int c = 0; c < dm.choiceContainers.Length; c++)
                {
                    var cont = dm.choiceContainers[c];
                    if (cont == null) continue;
                    foreach (Transform ch in cont)
                    {
                        var btn = ch.GetComponent<UnityEngine.UI.Button>();
                        var txt = ch.GetComponentInChildren<TMP_Text>(true);
                        var img = ch.GetComponent<UnityEngine.UI.Image>();
                        var rt = ch as RectTransform;
                        Vector3[] wc = new Vector3[4];
                        rt.GetWorldCorners(wc);
                        Vector2 sMin = new Vector2(float.MaxValue, float.MaxValue);
                        Vector2 sMax = new Vector2(float.MinValue, float.MinValue);
                        if (mainCam != null)
                        {
                            for (int k = 0; k < 4; k++)
                            {
                                Vector3 sp = mainCam.WorldToScreenPoint(wc[k]);
                                if (sp.x < sMin.x) sMin.x = sp.x;
                                if (sp.y < sMin.y) sMin.y = sp.y;
                                if (sp.x > sMax.x) sMax.x = sp.x;
                                if (sp.y > sMax.y) sMax.y = sp.y;
                            }
                        }
                        Vector2 centerScr = (sMin + sMax) * 0.5f;
                        var rayHits = new System.Collections.Generic.List<string>();
                        if (es != null)
                        {
                            var ped = new UnityEngine.EventSystems.PointerEventData(es) { position = centerScr };
                            var results = new System.Collections.Generic.List<UnityEngine.EventSystems.RaycastResult>();
                            es.RaycastAll(ped, results);
                            foreach (var r in results)
                                rayHits.Add(r.gameObject != null ? GetPath(r.gameObject.transform) : "null");
                        }
                        if (c == targetContIdx && ch.gameObject.activeInHierarchy && btn != null) targetActiveBtn = btn;
                        if (!firstB) sb.Append(",");
                        firstB = false;
                        sb.Append("{");
                        sb.Append("\"contIdx\":").Append(c).Append(",");
                        sb.Append("\"actInH\":").Append(ch.gameObject.activeInHierarchy ? "true" : "false").Append(",");
                        sb.Append("\"text\":\"").Append(Esc(txt != null ? txt.text : "")).Append("\",");
                        sb.Append("\"imgAlpha\":").Append(img != null ? img.color.a.ToString("0.###", System.Globalization.CultureInfo.InvariantCulture) : "-1").Append(",");
                        sb.Append("\"rectSize\":\"").Append(rt.rect.size.ToString("F1")).Append("\",");
                        sb.Append("\"lossyScale\":\"").Append(ch.lossyScale.ToString("F4")).Append("\",");
                        sb.Append("\"screenRect\":\"").Append($"({sMin.x:0},{sMin.y:0})..({sMax.x:0},{sMax.y:0})").Append("\",");
                        sb.Append("\"rayHits\":[\"").Append(string.Join("\",\"", rayHits.ConvertAll(Esc))).Append("\"]");
                        sb.Append("}");
                    }
                }
            }
            sb.Append("],");

            string canvasCamDiag = "";
            if (mainCam != null && dm != null && dm.choicePanels != null)
            {
                for (int pi = 0; pi < dm.choicePanels.Length; pi++)
                {
                    var cp = dm.choicePanels[pi];
                    if (cp == null) continue;
                    Vector3 rel = cp.transform.position - mainCam.transform.position;
                    float sideDot = Vector3.Dot(rel, mainCam.transform.right);
                    float fwdDot = Vector3.Dot(cp.transform.forward, mainCam.transform.forward);
                    Vector3 scp = mainCam.WorldToScreenPoint(cp.transform.position);
                    canvasCamDiag += $"[{pi}:{cp.name} act={cp.activeInHierarchy} apos={cp.GetComponent<RectTransform>().anchoredPosition.ToString("F2")} scp=({scp.x:0},{scp.y:0},{scp.z:F2}) sideDot={sideDot:F2} fwdDot={fwdDot:F2}] ";
                }
            }
            sb.Append($"\"{prefix}CanvasCamDiag\":\"").Append(Esc(canvasCamDiag)).Append("\",");
            return targetActiveBtn;
        }

        public static string StartPlayChoiceAudit()
        {
            if (EditorApplication.isPlaying)
                return "{\"status\":\"error\",\"error\":\"Stop Play Mode first.\"}";

            if (EditorSceneManager.GetActiveScene().path != TutorialScenePath)
            {
                EditorSceneManager.OpenScene(TutorialScenePath, OpenSceneMode.Single);
                return "{\"status\":\"opened\",\"scene\":\"" + Esc(TutorialScenePath) + "\"}";
            }

            if (System.IO.File.Exists(ChoiceAuditResFile)) System.IO.File.Delete(ChoiceAuditResFile);
            if (System.IO.File.Exists(ChoiceAuditShotFile)) System.IO.File.Delete(ChoiceAuditShotFile);
            if (System.IO.File.Exists(ChoiceAuditShotFrontFile)) System.IO.File.Delete(ChoiceAuditShotFrontFile);
            System.IO.Directory.CreateDirectory("Temp");
            System.IO.File.WriteAllText(ChoiceAuditReqFile, "run");
            choiceAuditStage = 0;
            choiceAuditTimer = 0;
            choiceAuditWallBlocker = null;
            choiceAuditSb = new System.Text.StringBuilder();
            EditorApplication.update -= OnChoiceAuditUpdate;
            EditorApplication.update += OnChoiceAuditUpdate;
            EditorApplication.isPlaying = true;
            return "{\"status\":\"started\"}";
        }

        private static void OnChoiceAuditUpdate()
        {
            if (!System.IO.File.Exists(ChoiceAuditReqFile))
            {
                EditorApplication.update -= OnChoiceAuditUpdate;
                return;
            }
            if (!EditorApplication.isPlaying) return;

            double now = EditorApplication.timeSinceStartup;
            var dm = DialogueManager.Instance != null ? DialogueManager.Instance : UnityEngine.Object.FindFirstObjectByType<DialogueManager>(FindObjectsInactive.Include);

            if (choiceAuditStage == 0)
            {
                choiceAuditTimer = now;
                choiceAuditStage = 1;
                return;
            }
            if (choiceAuditStage == 1)
            {
                if (now - choiceAuditTimer < 1.2) return;
                choiceAuditSb.Append("{");
                var sensei = GameObject.Find("TutorialSenseiStations/SENSEI_Pos1");
                var tpc = UnityEngine.Object.FindFirstObjectByType<StarterAssets.ThirdPersonController>();
                choiceAuditSb.Append("\"dmFound\":").Append(dm != null ? "true" : "false").Append(",");
                choiceAuditSb.Append("\"dmPath\":\"").Append(dm != null ? Esc(GetPath(dm.transform)) : "null").Append("\",");
                choiceAuditSb.Append("\"senseiFound\":").Append(sensei != null ? "true" : "false").Append(",");
                if (tpc != null && sensei != null)
                {
                    var cc = tpc.GetComponent<CharacterController>();
                    if (cc != null) cc.enabled = false;
                    tpc.transform.position = sensei.transform.position + sensei.transform.forward * 1.9f;
                    tpc.transform.LookAt(sensei.transform.position);
                    if (cc != null) cc.enabled = true;
                }
                if (dm != null && sensei != null)
                {
                    dm.typeSpeed = 0f;
                    var trig = sensei.GetComponent<NPCDialogueTrigger>();
                    choiceAuditSb.Append("\"trigChoiceCam\":\"").Append(trig.choiceCamera != null ? Esc(GetPath(trig.choiceCamera.transform)) : "null").Append("\",");
                    choiceAuditSb.Append("\"trigNpcCam\":\"").Append(trig.npcCamera != null ? Esc(GetPath(trig.npcCamera.transform)) : "null").Append("\",");
                    choiceAuditSb.Append("\"trigPlCam\":\"").Append(trig.playerCamera != null ? Esc(GetPath(trig.playerCamera.transform)) : "null").Append("\",");
                    trig.StartDialogue();
                    var playNodeMi = typeof(DialogueManager).GetMethod("PlayNode", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
                    playNodeMi?.Invoke(dm, new object[] { 2 });
                }
                choiceAuditTimer = now;
                choiceAuditStage = 2;
                return;
            }
            if (choiceAuditStage == 2)
            {
                var isShowFi = typeof(DialogueManager).GetField("isShowingChoices", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
                var isTypeFi = typeof(DialogueManager).GetField("isTyping", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
                bool isShowNow = dm != null && isShowFi != null && (bool)isShowFi.GetValue(dm);
                bool isTypeNow = dm != null && isTypeFi != null && (bool)isTypeFi.GetValue(dm);
                if ((!isShowNow || isTypeNow) && (now - choiceAuditTimer < 8.0)) return;
                choiceAuditTimer = now;
                choiceAuditStage = 25;
                return;
            }
            if (choiceAuditStage == 25)
            {
                if (now - choiceAuditTimer < 1.2) return;
                var isShowFi = typeof(DialogueManager).GetField("isShowingChoices", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
                bool isShow = dm != null && isShowFi != null && (bool)isShowFi.GetValue(dm);
                choiceAuditSb.Append("\"isShowingChoices\":").Append(isShow ? "true" : "false").Append(",");
                choiceAuditSb.Append("\"cursorLock\":\"").Append(Cursor.lockState.ToString()).Append("\",\"cursorVis\":").Append(Cursor.visible ? "true" : "false").Append(",");
                choiceAuditSb.Append("\"screen\":\"").Append(Screen.width).Append("x").Append(Screen.height).Append("\",");
                var mainCam = Camera.main;

                choiceAuditSb.Append("\"nonZeroVcams\":[");
                bool fVc = true;
                foreach (var vc in UnityEngine.Object.FindObjectsByType<CinemachineVirtualCameraBase>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                {
                    if (vc.Priority <= 0) continue;
                    if (!fVc) choiceAuditSb.Append(",");
                    fVc = false;
                    choiceAuditSb.Append("\"").Append(Esc($"{GetPath(vc.transform)} p={vc.Priority} act={vc.gameObject.activeInHierarchy} en={vc.enabled}")).Append("\"");
                }
                choiceAuditSb.Append("],");

                choiceAuditSb.Append("\"activeScreenGraphics\":[");
                bool fgFirst = true;
                foreach (var cv in UnityEngine.Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None))
                {
                    if (cv.renderMode != RenderMode.ScreenSpaceOverlay) continue;
                    foreach (var gr in cv.GetComponentsInChildren<UnityEngine.UI.Graphic>(false))
                    {
                        if (!gr.raycastTarget) continue;
                        var rt = gr.rectTransform;
                        if (rt.rect.width < 100f || rt.rect.height < 50f) continue;
                        if (!fgFirst) choiceAuditSb.Append(",");
                        fgFirst = false;
                        choiceAuditSb.Append("\"").Append(Esc($"{GetPath(gr.transform)} size={rt.rect.size} col={gr.color.ToString("F2")}")).Append("\"");
                    }
                }
                choiceAuditSb.Append("],");

                var es = UnityEngine.EventSystems.EventSystem.current;
                choiceAuditSb.Append("\"eventSystem\":\"").Append(es != null ? Esc($"{GetPath(es.transform)} mod={es.currentInputModule?.GetType().Name}") : "null").Append("\",");

                AppendChoiceButtonsAndDiag(choiceAuditSb, "main", dm, mainCam, es, 0);
                CaptureMainCamShot(mainCam, ChoiceAuditShotFile);

                // Diagnose Sensei Animator + Pose
                var senseiGo = GameObject.Find("TutorialSenseiStations/SENSEI_Pos1");
                var sAnim = senseiGo != null ? senseiGo.GetComponentInChildren<Animator>() : null;
                string animDiag = "null";
                if (sAnim != null)
                {
                    var st = sAnim.GetCurrentAnimatorStateInfo(0);
                    var lua = sAnim.GetBoneTransform(HumanBodyBones.LeftUpperArm);
                    animDiag = $"init={sAnim.isInitialized},human={sAnim.isHuman},bound={sAnim.hasBoundPlayables},ctrl={(sAnim.runtimeAnimatorController!=null?sAnim.runtimeAnimatorController.name:"null")},av={(sAnim.avatar!=null?sAnim.avatar.name+"(v="+sAnim.avatar.isValid+",h="+sAnim.avatar.isHuman+")":"null")},isIdle={st.IsName("Npc_Idle")},isTalkSt={st.IsName("Npc_Talking")},normT={st.normalizedTime:F2},isTalkPrm={sAnim.GetBool("IsTalking")},lArmRot={(lua!=null?lua.localEulerAngles.ToString("F1"):"null")}";
                }
                choiceAuditSb.Append("\"senseiAnimDiag\":\"").Append(Esc(animDiag)).Append("\",");

                // Case B: Spawn Layer-0 wall blocker between MainChoiceCam and Player chest to verify FrontChoiceCam + FrontChoiceCanvas
                var cwdObj = UnityEngine.Object.FindFirstObjectByType<ChoiceWallDetector>(FindObjectsInactive.Include);
                var tpcObj = UnityEngine.Object.FindFirstObjectByType<StarterAssets.ThirdPersonController>();
                if (cwdObj != null && tpcObj != null)
                {
                    Vector3 chest = tpcObj.transform.position + Vector3.up * 1.2f;
                    choiceAuditWallBlocker = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    choiceAuditWallBlocker.name = "ChoiceAuditWallBlocker";
                    choiceAuditWallBlocker.layer = 0; // Layer 0 Default (same as wall.001)
                    choiceAuditWallBlocker.transform.position = Vector3.Lerp(chest, cwdObj.transform.position, 0.45f);
                    choiceAuditWallBlocker.transform.localScale = new Vector3(4f, 4f, 0.35f);
                    choiceAuditWallBlocker.transform.LookAt(chest);
                }

                choiceAuditTimer = now;
                choiceAuditStage = 26;
                return;
            }
            if (choiceAuditStage == 26)
            {
                if (now - choiceAuditTimer < 1.5) return;
                var mainCam = Camera.main;
                var es = UnityEngine.EventSystems.EventSystem.current;
                var frontBtn = AppendChoiceButtonsAndDiag(choiceAuditSb, "front", dm, mainCam, es, 1);
                CaptureMainCamShot(mainCam, ChoiceAuditShotFrontFile);

                if (frontBtn != null && es != null)
                {
                    var ped = new UnityEngine.EventSystems.PointerEventData(es);
                    UnityEngine.EventSystems.ExecuteEvents.Execute(frontBtn.gameObject, ped, UnityEngine.EventSystems.ExecuteEvents.pointerClickHandler);
                    choiceAuditSb.Append("\"frontClickedChoice\":true,");
                }
                else
                {
                    choiceAuditSb.Append("\"frontClickedChoice\":false,");
                }

                if (choiceAuditWallBlocker != null)
                {
                    UnityEngine.Object.Destroy(choiceAuditWallBlocker);
                    choiceAuditWallBlocker = null;
                }

                choiceAuditTimer = now;
                choiceAuditStage = 3;
                return;
            }
            if (choiceAuditStage == 3)
            {
                if (now - choiceAuditTimer < 0.55) return;
                choiceAuditSb.Append("\"afterClickSpeaker\":\"").Append(dm != null && dm.speakerNameText != null ? Esc(dm.speakerNameText.text) : "null").Append("\",");
                choiceAuditSb.Append("\"afterClickText\":\"").Append(dm != null && dm.dialogueText != null ? Esc(dm.dialogueText.text) : "null").Append("\",");

                if (dm != null)
                {
                    var endMi = typeof(DialogueManager).GetMethod("EndDialogue", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
                    endMi?.Invoke(dm, null);
                }
                var qm = QuestManager.Instance != null ? QuestManager.Instance : UnityEngine.Object.FindFirstObjectByType<QuestManager>();
                string qProg = "null";
                if (qm != null && qm.currentQuest != null)
                {
                    string curObj = "done";
                    foreach (var o in qm.currentQuest.objectives)
                    {
                        if (!o.isCompleted) { curObj = o.objectiveId; break; }
                    }
                    qProg = $"completed={string.Join(",", qm.allCompletedObjectives)} active={curObj}";
                }
                choiceAuditSb.Append("\"questAfterDialogue\":\"").Append(Esc(qProg)).Append("\"}");

                System.IO.File.WriteAllText(ChoiceAuditResFile, choiceAuditSb.ToString());
                System.IO.File.Delete(ChoiceAuditReqFile);
                EditorApplication.update -= OnChoiceAuditUpdate;
                EditorApplication.isPlaying = false;
            }
        }

        [MenuItem("Wirabaya/Quests/Fix Tutorial Choices & Active Player")]
        public static string FixTutorialChoicesAndActiveWiring()
        {
            if (EditorApplication.isPlaying)
                return "{\"status\":\"error\",\"error\":\"Stop Play Mode first.\"}";

            var scene = SceneManager.GetActiveScene();
            if (!string.Equals(scene.path, TutorialScenePath, StringComparison.OrdinalIgnoreCase))
            {
                if (scene.isDirty)
                    return "{\"status\":\"error\",\"error\":\"Active scene has unsaved changes.\"}";
                scene = EditorSceneManager.OpenScene(TutorialScenePath, OpenSceneMode.Single);
                if (!scene.IsValid())
                    return "{\"status\":\"error\",\"error\":\"Failed to open Tutorial.unity.\"}";
            }

            var actions = new List<string>();
            int undoGroup = Undo.GetCurrentGroup();
            Undo.SetCurrentGroupName("Fix Tutorial Choices & Active Wiring");

            // 1. Resolve strictly ACTIVE PlayerArmature & clean duplicate inactive PlayerManager/GameManager/DialogueManager
            var tpc = FindPreferredActive<StarterAssets.ThirdPersonController>();
            var qm = CleanAndGetActiveQuestManager(tpc, actions);
            tpc = FindPreferredActive<StarterAssets.ThirdPersonController>();
            ConfigurePlayerForTutorial(tpc, actions);

            // Clean any remaining inactive duplicate GameManager inside active PlayerManager
            if (tpc != null && tpc.transform.parent != null)
            {
                Transform pmRoot = tpc.transform.parent;
                var killChildren = new List<GameObject>();
                foreach (Transform ch in pmRoot)
                {
                    if (ch != null && ch.name.StartsWith("GameManager") && !ch.gameObject.activeSelf)
                    {
                        killChildren.Add(ch.gameObject);
                    }
                }
                foreach (var k in killChildren)
                {
                    Undo.DestroyObjectImmediate(k);
                    actions.Add($"Removed inactive duplicate child {k.name} under active PlayerManager");
                }
            }

            // 2. Ensure fonts, active PlayerManager/Canvas UI, SubtitlePanel, Active DialogueManager & ScreenFader
            Alur1ExtendedWiring.EnsureAllFontsAndApplyToScene(out var javaFont, out var cinzelFont, out var caudexFont, actions);
            Canvas playerCanvas = EnsurePlayerCanvasAndUiIntegrity(tpc, qm, actions);
            EnsureScreenFader(playerCanvas, actions);
            Alur1ExtendedWiring.SetupPlayerSwordAndFingerIK(tpc, actions);
            Alur1ExtendedWiring.SetupParryIndicator(tpc, actions);
            EnsureSwordStartsLocked(tpc);

            // Ensure Tutorial Q_Tutorial_Prolog & D_Sensei_1..5 assets match woodPieces count & wire to ACTIVE QuestManager
            var tutCampfire = FindPreferredActive<CampfireBlueprint>();
            int woodTarget = tutCampfire != null && tutCampfire.woodPieces != null && tutCampfire.woodPieces.Length > 0
                ? tutCampfire.woodPieces.Length
                : 5;
            QuestData tutQuest = BuildTutorialQuestAndDialogues(
                woodTarget,
                out DialogueData d1, out DialogueData d2, out DialogueData d3, out DialogueData d4, out DialogueData d5,
                actions);
            WireQuestManagerAndSceneExit(qm, tutQuest, actions);
            AttachTutorialFeatureCoach(qm, playerCanvas, javaFont, cinzelFont, caudexFont, actions);

            // 3. Configure active PlayerFollowCamera, DialogueCam, MainChoiceCam, FrontChoiceCam, ChoiceWallDetector, & Choice Canvases
            CinemachineVirtualCameraBase playerDlgCam = null;
            CinemachineVirtualCameraBase mainChoiceCam = null;
            CinemachineVirtualCameraBase frontChoiceCam = null;
            if (tpc != null)
            {
                Transform pcTr = Alur1ExtendedWiring.FindChildRecursive(tpc.transform, "DialogueCam");
                if (pcTr != null) playerDlgCam = pcTr.GetComponent<CinemachineVirtualCameraBase>();
                Transform mcTr = Alur1ExtendedWiring.FindChildRecursive(tpc.transform, "MainChoiceCam");
                if (mcTr != null) mainChoiceCam = mcTr.GetComponent<CinemachineVirtualCameraBase>();
                Transform fcTr = Alur1ExtendedWiring.FindChildRecursive(tpc.transform, "FrontChoiceCam");
                if (fcTr != null) frontChoiceCam = fcTr.GetComponent<CinemachineVirtualCameraBase>();

                if (tpc.transform.parent != null)
                {
                    foreach (var vc in tpc.transform.parent.GetComponentsInChildren<CinemachineVirtualCameraBase>(true))
                    {
                        if (vc != null && vc.name == "PlayerFollowCamera" && vc.Priority != 10)
                        {
                            Undo.RecordObject(vc, "Set PlayerFollowCamera Priority=10");
                            vc.Priority = 10;
                            EditorUtility.SetDirty(vc);
                        }
                    }
                }

                foreach (var chCam in new[] { mainChoiceCam, frontChoiceCam })
                {
                    if (chCam == null) continue;
                    Undo.RecordObject(chCam, $"Reset {chCam.name} Priority & FOV");
                    chCam.Priority = 0;
                    if (chCam is CinemachineVirtualCamera cvc)
                    {
                        cvc.m_Lens.FieldOfView = 72f;
                    }
                    var col = chCam.GetComponent<CinemachineCollider>();
                    if (col != null)
                    {
                        Undo.RecordObject(col, $"Disable CinemachineCollider on {chCam.name}");
                        col.enabled = false;
                        EditorUtility.SetDirty(col);
                    }
                    EditorUtility.SetDirty(chCam);
                }

                // Clear CinemachineCamera Offset / Framing targets & ensure ChoiceWallDetector sees Layer 0 walls too
                var backTarget = Alur1ExtendedWiring.FindChildRecursive(tpc.transform, "BackChoiceTarget");
                if (backTarget != null)
                {
                    Undo.RecordObject(backTarget, "Center BackChoiceTarget");
                    backTarget.localPosition = new Vector3(-0.85f, 1.12f, 0f);
                }
                var frontTarget = Alur1ExtendedWiring.FindChildRecursive(tpc.transform, "FrontChoiceTarget");
                if (frontTarget != null)
                {
                    Undo.RecordObject(frontTarget, "Center FrontChoiceTarget");
                    frontTarget.localPosition = new Vector3(0.85f, 1.12f, 0f);
                }

                if (mainChoiceCam != null)
                {
                    var cwd = mainChoiceCam.GetComponent<ChoiceWallDetector>();
                    if (cwd != null)
                    {
                        Undo.RecordObject(cwd, "Wire ChoiceWallDetector active targets & Default+Obstacle mask");
                        cwd.frontCamera = frontChoiceCam;
                        cwd.playerTransform = tpc.transform;
                        cwd.obstacleLayer |= (1 << 0) | (1 << 12);
                        var activeDm = FindPreferredActive<DialogueManager>();
                        if (activeDm != null && activeDm.choicePanels != null && activeDm.choicePanels.Length >= 2)
                        {
                            cwd.mainCanvas = activeDm.choicePanels[0];
                            cwd.frontCanvas = activeDm.choicePanels[1];
                        }
                        EditorUtility.SetDirty(cwd);
                        actions.Add($"Updated ChoiceWallDetector on {GetPath(cwd.transform)} mask={cwd.obstacleLayer.value}");
                    }
                }

                // Frame MainChoiceCanvas & FrontChoiceCanvas cleanly in open screen half without overlapping characters or flipping text
                var dmForPanels = FindPreferredActive<DialogueManager>();
                if (dmForPanels != null && dmForPanels.choicePanels != null)
                {
                    foreach (var cp in dmForPanels.choicePanels)
                    {
                        if (cp == null) continue;
                        var rt = cp.GetComponent<RectTransform>();
                        bool isFrontCanvas = cp.name.IndexOf("Front", StringComparison.OrdinalIgnoreCase) >= 0;
                        if (rt != null)
                        {
                            Undo.RecordObject(rt, $"Position {cp.name} in open choice zone");
                            rt.anchoredPosition = isFrontCanvas ? new Vector2(4.6f, -0.55f) : new Vector2(-6.0f, -0.55f);
                            rt.localEulerAngles = isFrontCanvas ? new Vector3(0f, 180f, 0f) : Vector3.zero;
                            EditorUtility.SetDirty(rt);
                        }
                        var panelTr = cp.transform.Find("Panel") as RectTransform;
                        if (panelTr != null)
                        {
                            Undo.RecordObject(panelTr, $"Offset {cp.name}/Panel");
                            panelTr.anchoredPosition = isFrontCanvas ? new Vector2(0f, 77.5f) : new Vector2(-80f, 77.5f);
                            EditorUtility.SetDirty(panelTr);
                        }
                    }
                    actions.Add("Positioned MainChoiceCanvas (-6.0, -0.55) & rotated FrontChoiceCanvas (0,180,0) for readable non-overlapping choices");
                }
            }

            // 4. Rebuild 5 moving SENSEI stations using Warrior Idle (1).fbx rig (no T-pose) & active DialogueCam/MainChoiceCam
            SetupMovingSenseiStations(tpc, d1, d2, d3, d4, d5, actions);

            // Keep FadePanel on top
            if (playerCanvas != null)
            {
                Transform fp = playerCanvas.transform.Find("FadePanel");
                if (fp != null) fp.SetAsLastSibling();
            }

            Undo.CollapseUndoOperations(undoGroup);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            actions.Add($"Saved {TutorialScenePath}");

            return "{\"status\":\"ok\",\"scene\":\"" + Esc(scene.name) + "\",\"actions\":[\"" +
                   string.Join("\",\"", actions.ConvertAll(Esc)) + "\"]}";
        }
    }
}
