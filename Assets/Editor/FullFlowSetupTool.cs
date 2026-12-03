using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using Cinemachine;
using TMPro;
using Unity.AI.Navigation;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Wirabaya.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem.UI;
#endif

namespace Wirabaya.EditorTools
{
    [InitializeOnLoad]
    public static class FullFlowSetupTool
    {
        public const string MainMenuScenePath = "Assets/Alur/Main Menu.unity";
        public const string CutsceneScenePath = "Assets/Alur/CutsceneWirabaya.unity";
        public const string TutorialScenePath = "Assets/Alur/Tutorial.unity";
        public const string Alur1ScenePath = "Assets/Alur/Alur 1.unity";
        public const string BossScenePath = "Assets/Alur/Boss.unity";

        public const string SaveSoFolder = "Assets/ScriptableObject/SaveSystem";
        public const string Alur1SoFolder = "Assets/ScriptableObject/Quests/Alur1";
        public const string PauseSettingsPrefabFolder = "Assets/Prefabs/UI";
        public const string PauseSettingsPrefabPath = "Assets/Prefabs/UI/PauseSettingsPanel.prefab";

        private static string Esc(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            return s.Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\n", "\\n").Replace("\r", "\\r");
        }

        private static string Vec(Vector3 v) =>
            $"[{v.x.ToString("0.##", CultureInfo.InvariantCulture)},{v.y.ToString("0.##", CultureInfo.InvariantCulture)},{v.z.ToString("0.##", CultureInfo.InvariantCulture)}]";

        private static string GetPath(Transform t)
        {
            if (t == null) return "null";
            var stack = new Stack<string>();
            while (t != null) { stack.Push(t.name); t = t.parent; }
            return string.Join("/", stack);
        }

        private static T FindPreferredActive<T>() where T : Component
        {
            var all = UnityEngine.Object.FindObjectsByType<T>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            T fallback = null;
            foreach (var item in all)
            {
                if (item == null) continue;
                if (item.gameObject.activeInHierarchy) return item;
                if (fallback == null) fallback = item;
            }
            return fallback;
        }

        private static T GetOrAdd<T>(GameObject go) where T : Component
        {
            var c = go.GetComponent<T>();
            return c != null ? c : go.AddComponent<T>();
        }

        private static GameObject FindAnyByName(string exactName)
        {
            foreach (var go in Resources.FindObjectsOfTypeAll<GameObject>())
            {
                if (go != null && go.scene.IsValid() && go.name == exactName)
                    return go;
            }
            return null;
        }

        private static float SampleGroundY(float x, float z, float fallbackY)
        {
            float bestY = fallbackY;
            bool hitAny = false;
            if (Physics.Raycast(new Vector3(x, fallbackY + 40f, z), Vector3.down, out RaycastHit hit, 120f))
            {
                bestY = hit.point.y;
                hitAny = true;
            }
            if (!hitAny && Terrain.activeTerrain != null)
            {
                bestY = Terrain.activeTerrain.SampleHeight(new Vector3(x, 0f, z)) + Terrain.activeTerrain.transform.position.y;
            }
            return bestY;
        }

        private static void EnsureFolder(string assetPath)
        {
            string[] parts = assetPath.Split('/');
            string cur = parts[0];
            for (int i = 1; i < parts.Length; i++)
            {
                string next = cur + "/" + parts[i];
                if (!AssetDatabase.IsValidFolder(next))
                    AssetDatabase.CreateFolder(cur, parts[i]);
                cur = next;
            }
        }

        // =========================================================================
        // 1. READ-ONLY INSPECTION OF ALUR 1 & IK WARNINGS
        // =========================================================================
        [MenuItem("Wirabaya/Full Flow/Inspect Alur 1 Kerajaan & Settings")]
        public static string InspectAlur1FullLayout()
        {
            if (EditorApplication.isPlaying)
                return "{\"status\":\"error\",\"error\":\"Stop Play Mode first.\"}";

            string startScene = EditorSceneManager.GetActiveScene().path;
            EditorSceneManager.OpenScene(Alur1ScenePath, OpenSceneMode.Single);

            var sb = new StringBuilder();
            sb.Append("{");
            sb.Append("\"objects\":{");
            string[] names = { "NPC_Nenek", "whereIsNenekHome", "kerajaan", "candiBentarMajapahit", "kediamanTabib", "Warrior Idle (1)", "GerbangArenaBoss", "sETTINGS" };
            for (int i = 0; i < names.Length; i++)
            {
                if (i > 0) sb.Append(",");
                var go = FindAnyByName(names[i]);
                if (go == null)
                {
                    sb.Append($"\"{Esc(names[i])}\":null");
                    continue;
                }
                Bounds b = new Bounds(go.transform.position, Vector3.zero);
                bool hasB = false;
                foreach (var r in go.GetComponentsInChildren<Renderer>(true))
                {
                    if (!hasB) { b = r.bounds; hasB = true; }
                    else b.Encapsulate(r.bounds);
                }
                bool onNav = NavMesh.SamplePosition(go.transform.position, out NavMeshHit nh, 8f, NavMesh.AllAreas);
                sb.Append($"\"{Esc(names[i])}\":{{\"path\":\"{Esc(GetPath(go.transform))}\",\"act\":{go.activeInHierarchy.ToString().ToLower()},\"pos\":{Vec(go.transform.position)},\"fwd\":{Vec(go.transform.forward)},\"bCenter\":{Vec(b.center)},\"bSize\":{Vec(b.size)},\"navHit\":{onNav.ToString().ToLower()},\"navPos\":{Vec(nh.position)}}}");
            }
            sb.Append("},");

            var tpc = FindPreferredActive<StarterAssets.ThirdPersonController>();
            sb.Append($"\"player\":{(tpc != null ? $"{{\"path\":\"{Esc(GetPath(tpc.transform))}\",\"pos\":{Vec(tpc.transform.position)},\"gnd\":{tpc.GroundLayers.value}}}" : "null")},");

            var settings = UnityEngine.Object.FindFirstObjectByType<SettingsMenuController>(FindObjectsInactive.Include);
            if (settings != null)
            {
                var so = new SerializedObject(settings);
                var nextSc = so.FindProperty("nextSceneName")?.stringValue ?? "";
                var quitOnly = so.FindProperty("quitOnlyClosesMenu")?.boolValue ?? false;
                var btnQuit = so.FindProperty("buttonQuit")?.objectReferenceValue as UnityEngine.UI.Button;
                string btnLbl = btnQuit != null ? (btnQuit.GetComponentInChildren<TMP_Text>(true)?.text ?? "") : "null";
                var saveTr = settings.transform.Find("save and load");
                sb.Append($"\"settings\":{{\"path\":\"{Esc(GetPath(settings.transform))}\",\"next\":\"{Esc(nextSc)}\",\"quitOnly\":{quitOnly.ToString().ToLower()},\"quitLbl\":\"{Esc(btnLbl)}\",\"saveAct\":{(saveTr != null && saveTr.gameObject.activeSelf).ToString().ToLower()}}}");
            }
            else sb.Append("\"settings\":null");

            var intro = UnityEngine.Object.FindFirstObjectByType<Alur1IntroSequence>(FindObjectsInactive.Include);
            Vector3 yard = intro != null ? intro.finishOutsidePosition : (tpc != null ? tpc.transform.position : Vector3.zero);
            var candi = FindAnyByName("candiBentarMajapahit");
            Vector3 candiPos = candi != null ? candi.transform.position : Vector3.zero;
            NavMeshPath nmp = new NavMeshPath();
            bool pathFound = NavMesh.CalculatePath(yard, candiPos, NavMesh.AllAreas, nmp);
            sb.Append($",\"yard\":{Vec(yard)},\"navToCandi\":{{\"ok\":{pathFound.ToString().ToLower()},\"status\":\"{nmp.status}\",\"corners\":{nmp.corners.Length}}}");

            var fw = FindAnyByName("4TH WALL ------------");
            sb.Append(",\"fourthWalls\":[");
            if (fw != null)
            {
                bool f = true;
                foreach (var bc in fw.GetComponentsInChildren<BoxCollider>(true))
                {
                    if (!f) sb.Append(",");
                    f = false;
                    sb.Append($"{{\"name\":\"{Esc(bc.name)}\",\"act\":{bc.gameObject.activeInHierarchy.ToString().ToLower()},\"trig\":{bc.isTrigger.ToString().ToLower()},\"ctr\":{Vec(bc.bounds.center)},\"sz\":{Vec(bc.bounds.size)}}}");
                }
            }
            sb.Append("]");

            sb.Append("}");

            if (!string.IsNullOrEmpty(startScene) && File.Exists(startScene))
                EditorSceneManager.OpenScene(startScene, OpenSceneMode.Single);

            return sb.ToString();
        }

        public static string InspectBossScenePhysics()
        {
            if (EditorApplication.isPlaying)
                return "{\"status\":\"error\",\"error\":\"Stop Play Mode first.\"}";

            string startScene = EditorSceneManager.GetActiveScene().path;
            EditorSceneManager.OpenScene(BossScenePath, OpenSceneMode.Single);

            var sb = new StringBuilder();
            sb.Append("{");
            sb.Append("\"terrains\":[");
            bool firstT = true;
            foreach (var tc in UnityEngine.Object.FindObjectsByType<TerrainCollider>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (!firstT) sb.Append(",");
                firstT = false;
                var td = tc.terrainData;
                bool treeCols = new SerializedObject(tc).FindProperty("m_EnableTreeColliders")?.boolValue ?? false;
                sb.Append($"{{\"name\":\"{Esc(tc.name)}\",\"act\":{tc.gameObject.activeInHierarchy.ToString().ToLower()},\"treeCols\":{treeCols.ToString().ToLower()},\"hasTd\":{(td != null).ToString().ToLower()}");
                if (td != null)
                {
                    sb.Append($",\"tdName\":\"{Esc(td.name)}\",\"protCount\":{td.treePrototypes.Length},\"instCount\":{td.treeInstances.Length},\"prots\":[");
                    for (int i = 0; i < td.treePrototypes.Length; i++)
                    {
                        if (i > 0) sb.Append(",");
                        var pr = td.treePrototypes[i].prefab;
                        int boxes = pr != null ? pr.GetComponentsInChildren<BoxCollider>(true).Length : -1;
                        int caps = pr != null ? pr.GetComponentsInChildren<CapsuleCollider>(true).Length : -1;
                        int meshes = pr != null ? pr.GetComponentsInChildren<MeshCollider>(true).Length : -1;
                        string sc = pr != null ? Vec(pr.transform.localScale) : "null";
                        sb.Append($"{{\"idx\":{i},\"prefab\":\"{Esc(pr != null ? pr.name : "NULL")}\",\"scale\":{sc},\"box\":{boxes},\"cap\":{caps},\"mesh\":{meshes}}}");
                    }
                    sb.Append("]");
                }
                sb.Append("}");
            }
            sb.Append("],");

            sb.Append("\"missingScripts\":[");
            bool firstM = true;
            foreach (var go in Resources.FindObjectsOfTypeAll<GameObject>())
            {
                if (go == null || !go.scene.IsValid()) continue;
                int mc = GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(go);
                if (mc > 0)
                {
                    if (!firstM) sb.Append(",");
                    firstM = false;
                    sb.Append($"{{\"path\":\"{Esc(GetPath(go.transform))}\",\"count\":{mc}}}");
                }
            }
            sb.Append("],");

            sb.Append("\"oddBoxes\":[");
            bool firstB = true;
            foreach (var bc in UnityEngine.Object.FindObjectsByType<BoxCollider>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                Vector3 ls = bc.transform.lossyScale;
                if (ls.x <= 0.001f || ls.y <= 0.001f || ls.z <= 0.001f || bc.size.x <= 0.001f || bc.size.y <= 0.001f || bc.size.z <= 0.001f)
                {
                    if (!firstB) sb.Append(",");
                    firstB = false;
                    sb.Append($"{{\"path\":\"{Esc(GetPath(bc.transform))}\",\"enabled\":{bc.enabled.ToString().ToLower()},\"lossyScale\":{Vec(ls)},\"size\":{Vec(bc.size)}}}");
                }
            }
            sb.Append("]}");

            if (!string.IsNullOrEmpty(startScene) && File.Exists(startScene))
                EditorSceneManager.OpenScene(startScene, OpenSceneMode.Single);
            return sb.ToString();
        }

        // =========================================================================
        // 2. BACKUP & ASSET CREATION
        // =========================================================================
        private static void BackupFilesToTempRestore()
        {
            string restoreDir = Path.Combine("Temp", "restore", DateTime.Now.ToString("yyyyMMdd_HHmmss"));
            Directory.CreateDirectory(restoreDir);
            string[] files =
            {
                MainMenuScenePath,
                TutorialScenePath,
                Alur1ScenePath,
                BossScenePath,
                "Assets/ScriptableObject/SaveSystem/Chapter_Act1.asset"
            };
            foreach (string f in files)
            {
                if (File.Exists(f))
                {
                    string dst = Path.Combine(restoreDir, f);
                    Directory.CreateDirectory(Path.GetDirectoryName(dst));
                    File.Copy(f, dst, true);
                }
            }
        }

        private static ChapterDefinition CreateOrUpdateChapter(string path, int id, string title, params (string sceneName, bool isCutscene)[] sceneSpecs)
        {
            EnsureFolder(SaveSoFolder);
            var ch = AssetDatabase.LoadAssetAtPath<ChapterDefinition>(path);
            if (ch == null)
            {
                ch = ScriptableObject.CreateInstance<ChapterDefinition>();
                AssetDatabase.CreateAsset(ch, path);
            }
            ch.chapterId = id;
            ch.chapterTitle = title;
            ch.scenes = new List<ChapterDefinition.SceneEntry>();
            foreach (var sp in sceneSpecs)
            {
                ch.scenes.Add(new ChapterDefinition.SceneEntry
                {
                    sceneName = sp.sceneName,
                    isCutscene = sp.isCutscene,
                    description = title
                });
            }
            EditorUtility.SetDirty(ch);
            return ch;
        }

        private static DialogueData CreateOrUpdateDialogue(string path, List<DialogueNode> nodes)
        {
            EnsureFolder(Alur1SoFolder);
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

        private static DialogueNode MkNode(string spk, string txt, DialogueCameraType cam, bool endAfter = false) =>
            new DialogueNode { speakerName = spk, dialogueText = txt, cameraType = cam, hasChoices = false, endDialogueAfterThis = endAfter };

        private static DialogueNode MkChoiceNode(string spk, string txt, DialogueCameraType cam, DialogueChoice[] choices) =>
            new DialogueNode { speakerName = spk, dialogueText = txt, cameraType = cam, hasChoices = true, choices = choices };

        private static DialogueChoice MkChoice(string txt, params DialogueNode[] branch) =>
            new DialogueChoice { choiceText = txt, branchNodes = new List<DialogueNode>(branch), nextNodeId = -1 };

        private static QuestData CreateOrUpdateQuest(string path, string id, string title, string desc, List<ObjectiveData> objs)
        {
            EnsureFolder(Alur1SoFolder);
            var q = AssetDatabase.LoadAssetAtPath<QuestData>(path);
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

        // =========================================================================
        // 3. SHARED HELPERS FOR SAVE SYSTEM & SETTINGS WIRING
        // =========================================================================
        private static void EnsureSingleInputSystemEventSystem()
        {
            var allEs = UnityEngine.Object.FindObjectsByType<EventSystem>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            EventSystem keeper = null;
            foreach (var es in allEs)
            {
                if (es == null) continue;
                if (es.gameObject.activeInHierarchy && keeper == null) keeper = es;
            }
            if (keeper == null && allEs.Length > 0) keeper = allEs[0];
            if (keeper == null)
            {
                var go = new GameObject("EventSystem");
                keeper = go.AddComponent<EventSystem>();
                Undo.RegisterCreatedObjectUndo(go, "Create EventSystem");
            }
            if (!keeper.gameObject.activeSelf) keeper.gameObject.SetActive(true);
#if ENABLE_INPUT_SYSTEM
            if (keeper.GetComponent<InputSystemUIInputModule>() == null)
                keeper.gameObject.AddComponent<InputSystemUIInputModule>();
            var oldMod = keeper.GetComponent<StandaloneInputModule>();
            if (oldMod != null) Undo.DestroyObjectImmediate(oldMod);
#endif
        }

        private static void WireSaveSystemInScene(ChapterDefinition chapter, bool allowManualSave, bool addAutoSaveTrigger, StarterAssets.ThirdPersonController tpc, QuestManager qm)
        {
            // Destroy stray duplicate inactive SaveManagers cleanly
            var existingSms = UnityEngine.Object.FindObjectsByType<SaveManager>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            SaveManager sm = null;
            foreach (var item in existingSms)
            {
                if (item != null && item.transform.parent == null && sm == null) sm = item;
                else if (item != null) Undo.DestroyObjectImmediate(item.gameObject);
            }
            if (sm == null)
            {
                var smGo = new GameObject("SaveManager");
                Undo.RegisterCreatedObjectUndo(smGo, "Create SaveManager");
                sm = smGo.AddComponent<SaveManager>();
            }
            sm.saveSystemEnabled = true;
            sm.maxManualSlots = 5;
            GetOrAdd<StoryFlagSaveProvider>(sm.gameObject);
            EditorUtility.SetDirty(sm);

            var sp = UnityEngine.Object.FindFirstObjectByType<SceneSavePoint>(FindObjectsInactive.Include);
            if (sp == null)
            {
                var spGo = GameObject.Find("SaveSystemPoint") ?? new GameObject("SaveSystemPoint");
                if (spGo.transform.parent != null) spGo.transform.SetParent(null, false);
                sp = GetOrAdd<SceneSavePoint>(spGo);
            }
            sp.chapter = chapter;
            sp.allowManualSave = allowManualSave;
            EditorUtility.SetDirty(sp);

            if (addAutoSaveTrigger)
            {
                var autoTrig = UnityEngine.Object.FindFirstObjectByType<AutoSaveTrigger>(FindObjectsInactive.Include);
                if (autoTrig == null) autoTrig = GetOrAdd<AutoSaveTrigger>(sp.gameObject);
                autoTrig.chapter = chapter;
                autoTrig.autoSaveDelay = 1.6f;
                EditorUtility.SetDirty(autoTrig);
            }

            if (tpc != null)
            {
                GetOrAdd<PlayerSaveProvider>(tpc.gameObject);
                GetOrAdd<ItemSaveProvider>(tpc.gameObject);
            }
            if (qm != null)
            {
                GetOrAdd<QuestSaveProvider>(qm.gameObject);
            }
        }

        private static void ConfigureSettingsMenu(SettingsMenuController settings, List<string> actions, string labelPrefix)
        {
            if (settings == null) return;
            // SettingsMenuController hides itself visually in Awake() via CanvasGroup; GameObject MUST stay active so Esc Update() runs!
            if (!settings.gameObject.activeSelf)
            {
                settings.gameObject.SetActive(true);
            }
            var so = new SerializedObject(settings);
            so.FindProperty("nextSceneName").stringValue = "Main Menu";
            so.FindProperty("quitOnlyClosesMenu").boolValue = false;
            so.ApplyModifiedProperties();

            var btnQuit = so.FindProperty("buttonQuit")?.objectReferenceValue as UnityEngine.UI.Button;
            if (btnQuit != null)
            {
                var txt = btnQuit.GetComponentInChildren<TMP_Text>(true);
                if (txt != null)
                {
                    txt.text = "MAIN MENU";
                    EditorUtility.SetDirty(txt);
                }
            }

            // Keep "save and load" as direct child of settings (SettingsMenuController.Start uses transform.Find("save and load"))
            // while matching buttonQuit's Majapahit bronze+gold styling and stacking cleanly above MAIN MENU.
            Transform saveLoadTr = settings.transform.Find("save and load");
            if (saveLoadTr != null)
            {
                Canvas.ForceUpdateCanvases();
                saveLoadTr.gameObject.SetActive(true);
                if (btnQuit != null)
                {
                    var qRt = btnQuit.GetComponent<RectTransform>();
                    var slRt = saveLoadTr.GetComponent<RectTransform>();
                    if (qRt != null && slRt != null)
                    {
                        slRt.anchorMin = new Vector2(0.5f, 0.5f);
                        slRt.anchorMax = new Vector2(0.5f, 0.5f);
                        slRt.pivot = new Vector2(0.5f, 0.5f);
                        Vector2 qWorldSize = qRt.rect.size;
                        if (qWorldSize.x > 40f && qWorldSize.y > 20f) slRt.sizeDelta = qWorldSize;
                        slRt.localScale = Vector3.one;
                        slRt.position = qRt.position;
                        float stepY = Mathf.Max(58f, (qWorldSize.y > 20f ? qWorldSize.y : 46f) + 14f);
                        slRt.anchoredPosition += new Vector2(0f, stepY);
                    }

                    var qImg = btnQuit.GetComponent<UnityEngine.UI.Image>();
                    var slImg = saveLoadTr.GetComponent<UnityEngine.UI.Image>();
                    if (qImg != null && slImg != null)
                    {
                        slImg.sprite = qImg.sprite;
                        slImg.type = qImg.type;
                        slImg.color = qImg.color;
                        slImg.material = qImg.material;
                        slImg.pixelsPerUnitMultiplier = qImg.pixelsPerUnitMultiplier;
                    }

                    var slBtn = saveLoadTr.GetComponent<UnityEngine.UI.Button>();
                    if (slBtn != null)
                    {
                        slBtn.transition = btnQuit.transition;
                        slBtn.colors = btnQuit.colors;
                    }

                    foreach (var slOldOut in saveLoadTr.GetComponents<UnityEngine.UI.Outline>())
                    {
                        Undo.DestroyObjectImmediate(slOldOut);
                    }
                    foreach (var qOut in btnQuit.GetComponents<UnityEngine.UI.Outline>())
                    {
                        var slOut = saveLoadTr.gameObject.AddComponent<UnityEngine.UI.Outline>();
                        slOut.effectColor = qOut.effectColor;
                        slOut.effectDistance = qOut.effectDistance;
                    }
                }

                var qTxt = btnQuit != null ? btnQuit.GetComponentInChildren<TMP_Text>(true) : null;
                var slTxt = saveLoadTr.GetComponentInChildren<TMP_Text>(true);
                if (slTxt != null)
                {
                    slTxt.text = "SAVE / LOAD";
                    if (qTxt != null)
                    {
                        slTxt.font = qTxt.font;
                        slTxt.fontSize = qTxt.fontSize;
                        slTxt.fontStyle = qTxt.fontStyle;
                        slTxt.color = qTxt.color;
                        slTxt.alignment = qTxt.alignment;
                    }
                    EditorUtility.SetDirty(slTxt);
                }
                EditorUtility.SetDirty(saveLoadTr.gameObject);
            }
            GetOrAdd<PauseSavePanel>(settings.gameObject);
            EditorUtility.SetDirty(settings);
            actions.Add($"{labelPrefix}: SettingsMenuController wired (MAIN MENU + SAVE / LOAD + PauseSavePanel)");
        }

        private static void CleanMissingScriptsInNamedRoots(List<string> actions, string sceneLabel, params string[] rootNames)
        {
            foreach (var rName in rootNames)
            {
                var root = FindAnyByName(rName);
                if (root == null) continue;
                foreach (var t in root.GetComponentsInChildren<Transform>(true))
                {
                    if (t != null && GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject) > 0)
                    {
                        GameObjectUtility.RemoveMonoBehavioursWithMissingScript(t.gameObject);
                        EditorUtility.SetDirty(t.gameObject);
                        actions.Add($"{sceneLabel}: Removed missing scripts on {GetPath(t)}");
                    }
                }
            }
            foreach (var go in Resources.FindObjectsOfTypeAll<GameObject>())
            {
                if (go == null || !go.scene.IsValid() || go.name != "Virtual Camera") continue;
                if (!go.activeInHierarchy && GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(go) > 0)
                {
                    GameObjectUtility.RemoveMonoBehavioursWithMissingScript(go);
                    EditorUtility.SetDirty(go);
                    actions.Add($"{sceneLabel}: Removed missing scripts on inactive Virtual Camera ({GetPath(go.transform)})");
                }
            }
        }

        private static void FixNegativeScaleBoxCollider(GameObject go, List<string> actions, string sceneLabel)
        {
            if (go == null) return;
            Vector3 ls = go.transform.localScale;
            var bc = go.GetComponent<BoxCollider>();
            if (bc == null) return;
            if (ls.x >= 0f && ls.y >= 0f && ls.z >= 0f && bc.size.x >= 0f && bc.size.y >= 0f && bc.size.z >= 0f) return;

            GameObject colChild = go.transform.Find("PositiveBoxCollider")?.gameObject ?? new GameObject("PositiveBoxCollider");
            colChild.transform.SetParent(go.transform, false);
            colChild.layer = go.layer;
            colChild.transform.localPosition = bc.center;
            colChild.transform.localRotation = Quaternion.identity;
            colChild.transform.localScale = new Vector3(
                ls.x < 0f ? -1f : 1f,
                ls.y < 0f ? -1f : 1f,
                ls.z < 0f ? -1f : 1f);
            var cbc = GetOrAdd<BoxCollider>(colChild);
            cbc.center = Vector3.zero;
            cbc.size = new Vector3(Mathf.Abs(bc.size.x), Mathf.Abs(bc.size.y), Mathf.Abs(bc.size.z));
            cbc.isTrigger = bc.isTrigger;
            cbc.sharedMaterial = bc.sharedMaterial;
            Undo.DestroyObjectImmediate(bc);
            EditorUtility.SetDirty(go);
            actions.Add($"{sceneLabel}: Replaced negative-scale BoxCollider on {GetPath(go.transform)} with PositiveBoxCollider child");
        }

        private static void StripInvalidSceneCalls(UnityEngine.Object target, string eventPropName, List<string> actions, string sceneLabel)
        {
            if (target == null) return;
            var so = new SerializedObject(target);
            var calls = so.FindProperty($"{eventPropName}.m_PersistentCalls.m_Calls");
            if (calls == null || !calls.isArray) return;
            bool dirty = false;
            for (int i = calls.arraySize - 1; i >= 0; i--)
            {
                var call = calls.GetArrayElementAtIndex(i);
                string method = call.FindPropertyRelative("m_MethodName")?.stringValue ?? "";
                string strArg = call.FindPropertyRelative("m_Arguments.m_StringArgument")?.stringValue ?? "";
                if (method == "ChangeScene" && !string.IsNullOrEmpty(strArg) && !Application.CanStreamedLevelBeLoaded(strArg))
                {
                    calls.DeleteArrayElementAtIndex(i);
                    dirty = true;
                    actions.Add($"{sceneLabel}: Removed stale {eventPropName}.ChangeScene('{strArg}') persistent listener");
                }
            }
            if (dirty) so.ApplyModifiedProperties();
        }

        // =========================================================================
        // 4. FULL SETUP ACROSS MAIN MENU, TUTORIAL, ALUR 1, & BOSS
        // =========================================================================
        [MenuItem("Wirabaya/Full Flow/Setup All Sub-Projects (1-4)")]
        public static string SetupFullFlowAllScenes()
        {
            if (EditorApplication.isPlaying)
                return "{\"status\":\"error\",\"error\":\"Stop Play Mode first.\"}";

            BackupFilesToTempRestore();
            var actions = new List<string>();
            string startScene = EditorSceneManager.GetActiveScene().path;

            // --- Build ScriptableObjects ---
            ChapterDefinition chProlog = CreateOrUpdateChapter(
                $"{SaveSoFolder}/Chapter_Prolog.asset", 0, "Prolog: Pelataran Pengawal", ("Tutorial", false));
            ChapterDefinition chAct1 = CreateOrUpdateChapter(
                $"{SaveSoFolder}/Chapter_Act1.asset", 1, "Babak I: Desa & Rimba Keramat", ("Alur 1", false), ("Boss", false));

            DialogueData dlgNenekObat = CreateOrUpdateDialogue(
                $"{Alur1SoFolder}/Act1_Alur1_NenekObat.asset",
                new List<DialogueNode>
                {
                    MkNode("Wirabaya", "Nenek! Aku sudah merebut Sari Bunga Penawar dari sarang Raja Babi Hutan. Minumlah dahulu agar panasmu mereda!", DialogueCameraType.Player),
                    MkNode("Nenek", "Terima kasih, cu... Napas Nenek sedikit lebih lega... tetapi racun tua di dada ini masih terasa menggigit...", DialogueCameraType.NPC),
                    MkNode("Wirabaya", "Tabib sudah memperingatkan—jika sari bunga pun hanya meredakan sesaat, hanya Walyan Kerajaan di Istana yang bisa menyembuhkan Nenek sepenuhnya!", DialogueCameraType.Player),
                    MkChoiceNode(
                        "Nenek",
                        "Istana Kerajaan terlalu berisiko untukmu, cu... Bukankah para prajurit gerbang masih menuduhmu sebagai pengkhianat?",
                        DialogueCameraType.NPC,
                        new[]
                        {
                            MkChoice("Bawa Nenek ke Istana sekarang",
                                MkNode("Wirabaya", "Pegangan erat pada lenganku, Nek. Kita melangkah pelan-pelan menuju Candi Bentar Kerajaan!", DialogueCameraType.Player, true)),
                            MkChoice("Keselamatan Nenek yang utama!",
                                MkNode("Nenek", "Baiklah, cu... Nenek percaya padamu. Mari kita hadapi apa pun yang menunggu di gerbang istana.", DialogueCameraType.NPC, true))
                        })
                });

            DialogueData dlgGerbangKerajaan = CreateOrUpdateDialogue(
                $"{Alur1SoFolder}/Act1_Alur1_GerbangKerajaan.asset",
                new List<DialogueNode>
                {
                    MkNode("Penjaga Istana", "Berhenti! Kalian tidak diizinkan melangkah melewati Candi Bentar Istana Majapahit!", DialogueCameraType.NPC),
                    MkNode("Wirabaya", "Kumohon, Tuan Pengawal! Nenekku sedang sekarat, beliau membutuhkan pengobatan Walyan Istana secepatnya!", DialogueCameraType.Player),
                    MkChoiceNode(
                        "Penjaga Istana",
                        "Wajahmu tidak asing... Engkau pengawal yang diusir dengan tuduhan pengkhianat! Pengkhianat dilarang keras menginjak pelataran kerajaan!",
                        DialogueCameraType.NPC,
                        new[]
                        {
                            MkChoice("Tolong panggilkan Tabib Istana!",
                                MkNode("Penjaga Istana", "Peraturan kerajaan tidak mengenal pengecualian! ...Namun lihat di atas sana, Putri Sari tampaknya menyaksikan keributan ini...", DialogueCameraType.NPC, true)),
                            MkChoice("Aku bukan pengkhianat, lihat Nenek!",
                                MkNode("Penjaga Istana", "Pergilah sebelum tombak kami terangkat! ...Walau dari balik gapura, Putri Sari tampak memperhatikan ketulusanmu.", DialogueCameraType.NPC, true))
                        })
                });

            QuestData q7Kerajaan = CreateOrUpdateQuest(
                $"{Alur1SoFolder}/QAlur1_Quest7_Kerajaan.asset",
                "alur1_quest_07_kerajaan",
                "Menuju Istana Kerajaan",
                "Berikan Sari Bunga Penawar kepada Nenek, lalu tuntun Nenek menuju Gerbang Istana Kerajaan.",
                new List<ObjectiveData>
                {
                    new ObjectiveData { objectiveId = "obj_AntarBungaNenek", description = "Berikan Sari Bunga Penawar kepada Nenek di halaman rumah", type = ObjectiveType.Talk, targetAmount = 1 },
                    new ObjectiveData { objectiveId = "obj_BawaNenekKerajaan", description = "Bawa Nenek berjalan menuju Gerbang Kerajaan (Candi Bentar)", type = ObjectiveType.Reach, targetAmount = 1 },
                    new ObjectiveData { objectiveId = "obj_TibaGerbangKerajaan", description = "Masuki & hadapi Penjaga di Gerbang Istana Kerajaan", type = ObjectiveType.Reach, targetAmount = 1 }
                });
            AssetDatabase.SaveAssets();
            actions.Add("Created/Updated Chapter_Prolog, Chapter_Act1, Act1_Alur1_NenekObat, Act1_Alur1_GerbangKerajaan, & QAlur1_Quest7_Kerajaan");

            // --- A. Main Menu.unity hygiene + SaveManager ---
            var mm = EditorSceneManager.OpenScene(MainMenuScenePath, OpenSceneMode.Single);
            var mmPhysicalCam = FindAnyByName("Physical Camera");
            var mmOldCam = FindAnyByName("MainCamera");
            if (mmOldCam != null && mmOldCam != mmPhysicalCam && !mmOldCam.activeSelf)
            {
                Undo.DestroyObjectImmediate(mmOldCam);
                actions.Add("MainMenu: Removed inactive stray MainCamera");
            }
            foreach (string strayName in new[] { "MainChoiceCanvas", "FrontChoiceCanvas" })
            {
                var stray = FindAnyByName(strayName);
                if (stray != null)
                {
                    Undo.DestroyObjectImmediate(stray);
                    actions.Add($"MainMenu: Removed unused stray {strayName}");
                }
            }
            EnsureSingleInputSystemEventSystem();
            WireSaveSystemInScene(null, allowManualSave: false, addAutoSaveTrigger: false, null, null);
            EditorSceneManager.MarkSceneDirty(mm);
            EditorSceneManager.SaveScene(mm);

            // --- B. Tutorial.unity Save System + Pause Save Button + Hygiene + Export sETTINGS Prefab ---
            var tut = EditorSceneManager.OpenScene(TutorialScenePath, OpenSceneMode.Single);
            CleanMissingScriptsInNamedRoots(actions, "Tutorial", "SENSEI", "RTSCameraController");
            FixNegativeScaleBoxCollider(GameObject.Find("TUTORIAL GORUND/wall.001 (24)"), actions, "Tutorial");

            var tutTpc = FindPreferredActive<StarterAssets.ThirdPersonController>();
            var tutQm = FindPreferredActive<QuestManager>();
            var tutQdb = tutQm != null ? GetOrAdd<QuestDatabase>(tutQm.gameObject) : FindPreferredActive<QuestDatabase>();
            var tutQ = AssetDatabase.LoadAssetAtPath<QuestData>("Assets/ScriptableObject/Quests/Tutorial/Q_Tutorial_Prolog.asset");
            if (tutQdb != null && tutQ != null)
            {
                if (tutQdb.allQuests == null) tutQdb.allQuests = new List<QuestData>();
                if (!tutQdb.allQuests.Contains(tutQ)) tutQdb.allQuests.Add(tutQ);
                EditorUtility.SetDirty(tutQdb);
            }
            EnsureSingleInputSystemEventSystem();
            WireSaveSystemInScene(chProlog, allowManualSave: true, addAutoSaveTrigger: true, tutTpc, tutQm);
            var tutSettings = FindPreferredActive<SettingsMenuController>();
            ConfigureSettingsMenu(tutSettings, actions, "Tutorial");
            // Save sETTINGS as reusable prefab template for Boss.unity (keep activeSelf=true so Esc listener stays alive)
            if (tutSettings != null)
            {
                EnsureFolder(PauseSettingsPrefabFolder);
                tutSettings.gameObject.SetActive(true);
                PrefabUtility.SaveAsPrefabAsset(tutSettings.gameObject, PauseSettingsPrefabPath);
                actions.Add($"Saved reusable PauseSettings prefab at {PauseSettingsPrefabPath}");
            }
            EditorSceneManager.MarkSceneDirty(tut);
            EditorSceneManager.SaveScene(tut);

            // --- C. Alur 1.unity Parity + Save System + Post-Boss Kerajaan ---
            var a1 = EditorSceneManager.OpenScene(Alur1ScenePath, OpenSceneMode.Single);
            CleanMissingScriptsInNamedRoots(actions, "Alur 1", "SENSEI", "RTSCameraController");
            var fourthWallsRoot = FindAnyByName("4TH WALL ------------");
            if (fourthWallsRoot != null)
            {
                foreach (var bc in fourthWallsRoot.GetComponentsInChildren<BoxCollider>(true))
                {
                    if (bc != null) FixNegativeScaleBoxCollider(bc.gameObject, actions, "Alur 1");
                }
            }
            var a1Tpc = FindPreferredActive<StarterAssets.ThirdPersonController>();
            // Remove inactive duplicate QuestManager & dummy PlayerArmature VCam
            var allQmsA1 = UnityEngine.Object.FindObjectsByType<QuestManager>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            QuestManager a1Qm = FindPreferredActive<QuestManager>();
            foreach (var q in allQmsA1)
            {
                if (q != null && q != a1Qm && !q.gameObject.activeInHierarchy)
                {
                    Undo.DestroyObjectImmediate(q.gameObject);
                    actions.Add("Alur 1: Removed inactive duplicate QuestManager");
                }
            }
            if (a1Tpc != null)
            {
                var dummyVcam = a1Tpc.GetComponent<CinemachineVirtualCameraBase>();
                if (dummyVcam != null)
                {
                    Undo.DestroyObjectImmediate(dummyVcam);
                    actions.Add("Alur 1: Removed dummy VCam from PlayerArmature root");
                }
                if ((a1Tpc.GroundLayers.value & (1 << 0)) == 0)
                {
                    a1Tpc.GroundLayers |= (1 << 0);
                    EditorUtility.SetDirty(a1Tpc);
                    actions.Add($"Alur 1: Added Layer 0 to PlayerArmature GroundLayers -> {a1Tpc.GroundLayers.value}");
                }
                var backTgt = a1Tpc.transform.Find("BackChoiceTarget");
                if (backTgt != null) backTgt.localPosition = new Vector3(-0.85f, 1.12f, 0f);
                var frontTgt = a1Tpc.transform.Find("FrontChoiceTarget");
                if (frontTgt != null) frontTgt.localPosition = new Vector3(0.85f, 1.12f, 0f);
            }

            // ChoiceWallDetector & Choice Canvases parity in Alur 1
            var a1Dm = FindPreferredActive<DialogueManager>();
            CinemachineVirtualCameraBase a1MainChoiceCam = null;
            CinemachineVirtualCameraBase a1FrontChoiceCam = null;
            CinemachineVirtualCameraBase a1DlgCam = null;
            if (a1Tpc != null)
            {
                foreach (var vc in a1Tpc.GetComponentsInChildren<CinemachineVirtualCameraBase>(true))
                {
                    if (vc == null) continue;
                    if (vc.name == "MainChoiceCam") a1MainChoiceCam = vc;
                    else if (vc.name == "FrontChoiceCam") a1FrontChoiceCam = vc;
                    else if (vc.name == "DialogueCam") a1DlgCam = vc;
                }
            }
            foreach (var chCam in new[] { a1MainChoiceCam, a1FrontChoiceCam })
            {
                if (chCam == null) continue;
                chCam.Priority = 0;
                if (chCam is CinemachineVirtualCamera cvc) cvc.m_Lens.FieldOfView = 72f;
                var col = chCam.GetComponent<CinemachineCollider>();
                if (col != null) col.enabled = false;
                EditorUtility.SetDirty(chCam);
            }
            var a1Cwd = a1MainChoiceCam != null ? a1MainChoiceCam.GetComponent<ChoiceWallDetector>() : null;
            if (a1Cwd != null)
            {
                a1Cwd.obstacleLayer |= (1 << 0) | (1 << 12);
                a1Cwd.frontCamera = a1FrontChoiceCam;
                a1Cwd.playerTransform = a1Tpc != null ? a1Tpc.transform : null;
                if (a1Dm != null && a1Dm.choicePanels != null && a1Dm.choicePanels.Length >= 2)
                {
                    a1Cwd.mainCanvas = a1Dm.choicePanels[0];
                    a1Cwd.frontCanvas = a1Dm.choicePanels[1];
                }
                EditorUtility.SetDirty(a1Cwd);
                actions.Add($"Alur 1: Updated ChoiceWallDetector mask={a1Cwd.obstacleLayer.value}");
            }
            if (a1Dm != null && a1Dm.choicePanels != null)
            {
                foreach (var cp in a1Dm.choicePanels)
                {
                    if (cp == null) continue;
                    bool isFront = cp.name.IndexOf("Front", StringComparison.OrdinalIgnoreCase) >= 0;
                    var rt = cp.GetComponent<RectTransform>();
                    if (rt != null)
                    {
                        rt.anchoredPosition = isFront ? new Vector2(4.6f, -0.55f) : new Vector2(-6.0f, -0.55f);
                        rt.localEulerAngles = isFront ? new Vector3(0f, 180f, 0f) : Vector3.zero;
                        EditorUtility.SetDirty(rt);
                    }
                    var pRt = cp.transform.Find("Panel") as RectTransform;
                    if (pRt != null)
                    {
                        pRt.anchoredPosition = isFront ? new Vector2(0f, -35f) : new Vector2(15f, -35f);
                        EditorUtility.SetDirty(pRt);
                    }
                }
                actions.Add("Alur 1: Fixed MainChoiceCanvas & FrontChoiceCanvas parity");
            }

            // Add QAlur1_Quest7_Kerajaan to QuestDatabase.extraQuests (so normal Q1..Q5 chain never auto-jumps prematurely!)
            var a1Qdb = a1Qm != null ? GetOrAdd<QuestDatabase>(a1Qm.gameObject) : FindPreferredActive<QuestDatabase>();
            if (a1Qdb != null)
            {
                if (a1Qdb.extraQuests == null) a1Qdb.extraQuests = new List<QuestData>();
                if (!a1Qdb.extraQuests.Contains(q7Kerajaan)) a1Qdb.extraQuests.Add(q7Kerajaan);
                EditorUtility.SetDirty(a1Qdb);
            }

            EnsureSingleInputSystemEventSystem();
            WireSaveSystemInScene(chAct1, allowManualSave: true, addAutoSaveTrigger: false, a1Tpc, a1Qm);
            ConfigureSettingsMenu(FindPreferredActive<SettingsMenuController>(), actions, "Alur 1");

            // Post-Boss Kerajaan Gate + Director setup in Alur 1
            SetupAlur1PostBossKerajaan(a1Tpc, a1Qm, a1DlgCam, a1MainChoiceCam, chAct1, q7Kerajaan, dlgNenekObat, dlgGerbangKerajaan, actions);

            EditorSceneManager.MarkSceneDirty(a1);
            EditorSceneManager.SaveScene(a1);

            // --- D. Boss.unity Pause/Settings + Save System + NextScene="Alur 1" ---
            var boss = EditorSceneManager.OpenScene(BossScenePath, OpenSceneMode.Single);
            CleanMissingScriptsInNamedRoots(actions, "Boss", "RTSCameraController", "SENSEI");
            var bTpc = FindPreferredActive<StarterAssets.ThirdPersonController>();
            var allBossQms = UnityEngine.Object.FindObjectsByType<QuestManager>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            QuestManager bQm = FindPreferredActive<QuestManager>();
            foreach (var q in allBossQms)
            {
                if (q != null && q != bQm && !q.gameObject.activeInHierarchy)
                {
                    Undo.DestroyObjectImmediate(q.gameObject);
                    actions.Add("Boss: Removed inactive duplicate QuestManager");
                }
            }
            if (bQm != null)
            {
                StripInvalidSceneCalls(bQm, "onQuestCompleted", actions, "Boss");
                StripInvalidSceneCalls(bQm, "onAllQuestsCompleted", actions, "Boss");
            }

            var bMgr = FindPreferredActive<BossArenaManager>();
            if (bMgr != null)
            {
                bMgr.nextSceneName = "Alur 1";
                bMgr.triggerPostBossKerajaanFlow = true;
                bMgr.delayBeforeNextScene = 4.5f;
                bMgr.objectiveToComplete = "obj_BossPenjagaBunga";
                EditorUtility.SetDirty(bMgr);
                actions.Add("Boss: Set BossArenaManager.nextSceneName='Alur 1' & triggerPostBossKerajaanFlow=true");
            }

            // Disable prototype NPC_NenekLaying inside Boss arena so she stays cleanly in Alur 1 village
            var bossNenek = FindAnyByName("NPC_NenekLaying");
            if (bossNenek != null && bossNenek.activeSelf)
            {
                bossNenek.SetActive(false);
                EditorUtility.SetDirty(bossNenek);
                actions.Add("Boss: Disabled leftover prototype NPC_NenekLaying");
            }

            // Install Pause Settings UI prefab into Boss ScreenSpace HUD Canvas (NEVER WorldSpace ParryIndicator!)
            var bossExistingSettings = UnityEngine.Object.FindFirstObjectByType<SettingsMenuController>(FindObjectsInactive.Include);
            if (bossExistingSettings != null)
            {
                var pCanvas = bossExistingSettings.transform.parent != null
                    ? bossExistingSettings.transform.parent.GetComponentInParent<Canvas>()
                    : null;
                if (pCanvas != null && pCanvas.renderMode == RenderMode.WorldSpace)
                {
                    Undo.DestroyObjectImmediate(bossExistingSettings.gameObject);
                    bossExistingSettings = null;
                    actions.Add("Boss: Removed misplaced sETTINGS from WorldSpace Canvas");
                }
            }
            if (bossExistingSettings == null)
            {
                GameObject settingsPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(PauseSettingsPrefabPath);
                Canvas targetCanvas = null;
                int bestScore = int.MinValue;
                foreach (var cv in UnityEngine.Object.FindObjectsByType<Canvas>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                {
                    if (cv == null || cv.renderMode == RenderMode.WorldSpace) continue;
                    int score = 0;
                    if (cv.renderMode == RenderMode.ScreenSpaceOverlay) score += 50;
                    if (cv.isRootCanvas) score += 30;
                    if (cv.gameObject.activeInHierarchy) score += 20;
                    if (cv.GetComponentInChildren<QuestUI>(true) != null || cv.transform.Find("FadePanel") != null) score += 100;
                    if (cv.name == "Canvas" || cv.name == "PauseCanvas") score += 15;
                    if (score > bestScore)
                    {
                        bestScore = score;
                        targetCanvas = cv;
                    }
                }
                if (targetCanvas == null)
                {
                    var cvGo = new GameObject("PauseCanvas");
                    targetCanvas = cvGo.AddComponent<Canvas>();
                    targetCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
                    targetCanvas.sortingOrder = 50;
                    var scaler = cvGo.AddComponent<CanvasScaler>();
                    scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                    scaler.referenceResolution = new Vector2(1920f, 1080f);
                    scaler.matchWidthOrHeight = 0.5f;
                    cvGo.AddComponent<GraphicRaycaster>();
                    actions.Add("Boss: Created dedicated ScreenSpaceOverlay PauseCanvas");
                }
                if (settingsPrefab != null && targetCanvas != null)
                {
                    GameObject inst = PrefabUtility.InstantiatePrefab(settingsPrefab, targetCanvas.transform) as GameObject;
                    if (inst != null)
                    {
                        inst.name = "sETTINGS";
                        inst.SetActive(true);
                        var instRt = inst.GetComponent<RectTransform>();
                        if (instRt != null)
                        {
                            instRt.anchorMin = Vector2.zero;
                            instRt.anchorMax = Vector2.one;
                            instRt.offsetMin = Vector2.zero;
                            instRt.offsetMax = Vector2.zero;
                            instRt.localScale = Vector3.one;
                        }
                        // Keep behind FadePanel if FadePanel exists
                        Transform fp = targetCanvas.transform.Find("FadePanel");
                        if (fp != null) fp.SetAsLastSibling();
                        bossExistingSettings = inst.GetComponent<SettingsMenuController>();
                        actions.Add($"Boss: Installed sETTINGS Pause UI under {GetPath(targetCanvas.transform)}");
                    }
                }
            }
            ConfigureSettingsMenu(bossExistingSettings, actions, "Boss");
            EnsureSingleInputSystemEventSystem();
            WireSaveSystemInScene(chAct1, allowManualSave: true, addAutoSaveTrigger: true, bTpc, bQm);

            EditorSceneManager.MarkSceneDirty(boss);
            EditorSceneManager.SaveScene(boss);
            AssetDatabase.SaveAssets();

            if (!string.IsNullOrEmpty(startScene) && File.Exists(startScene))
                EditorSceneManager.OpenScene(startScene, OpenSceneMode.Single);

            return "{\"status\":\"ok\",\"actions\":[\"" + string.Join("\",\"", actions.ConvertAll(Esc)) + "\"]}";
        }

        private static void SetupAlur1PostBossKerajaan(
            StarterAssets.ThirdPersonController tpc,
            QuestManager qm,
            CinemachineVirtualCameraBase playerDlgCam,
            CinemachineVirtualCameraBase mainChoiceCam,
            ChapterDefinition chAct1,
            QuestData q7Kerajaan,
            DialogueData dlgNenekObat,
            DialogueData dlgGerbangKerajaan,
            List<string> actions)
        {
            GameObject nenekGo = FindAnyByName("NPC_Nenek");
            GameObject houseGo = FindAnyByName("whereIsNenekHome");
            GameObject gerbangRef = FindAnyByName("candiBentarMajapahit") ?? FindAnyByName("kerajaan");
            GameObject kerajaanGo = FindAnyByName("kerajaan");

            // Anchor gate position at candiBentarMajapahit (sampled cleanly onto NavMesh if near)
            Vector3 gateWorld = gerbangRef != null
                ? gerbangRef.transform.position
                : (houseGo != null ? houseGo.transform.position + new Vector3(45f, 0f, 35f) : Vector3.zero);
            if (NavMesh.SamplePosition(gateWorld, out NavMeshHit gateNavHit, 4f, NavMesh.AllAreas))
            {
                gateWorld = gateNavHit.position;
            }
            else
            {
                gateWorld.y = SampleGroundY(gateWorld.x, gateWorld.z, gateWorld.y);
            }

            // Pick approach plaza on the clear front side of candiBentarMajapahit (valid NavMesh & outside palace body bounds)
            Vector3 gateFwd = gerbangRef != null ? gerbangRef.transform.forward : Vector3.forward;
            gateFwd.y = 0f;
            if (gateFwd.sqrMagnitude < 0.01f) gateFwd = Vector3.forward;
            gateFwd.Normalize();

            Bounds kerajaanBounds = default;
            bool hasKerajaanBounds = false;
            if (kerajaanGo != null)
            {
                foreach (var r in kerajaanGo.GetComponentsInChildren<Renderer>(true))
                {
                    if (!hasKerajaanBounds) { kerajaanBounds = r.bounds; hasKerajaanBounds = true; }
                    else kerajaanBounds.Encapsulate(r.bounds);
                }
            }

            Vector3 approachPos = gateWorld - gateFwd * 10.5f;
            float bestScore = float.MinValue;
            foreach (Vector3 dirSign in new[] { -gateFwd, gateFwd, new Vector3(-gateFwd.z, 0f, gateFwd.x), new Vector3(gateFwd.z, 0f, -gateFwd.x) })
            {
                Vector3 cand = gateWorld + dirSign * 10.5f;
                bool hasNav = NavMesh.SamplePosition(cand, out NavMeshHit candHit, 6f, NavMesh.AllAreas);
                Vector3 evalPos = hasNav ? candHit.position : cand;
                if (!hasNav) evalPos.y = SampleGroundY(evalPos.x, evalPos.z, gateWorld.y);

                float score = 0f;
                if (hasNav) score += 100f;
                var pathCheck = new NavMeshPath();
                if (hasNav && NavMesh.CalculatePath(evalPos, gateWorld, NavMesh.AllAreas, pathCheck) && pathCheck.status == NavMeshPathStatus.PathComplete)
                    score += 120f;
                if (hasKerajaanBounds)
                {
                    Bounds flatB = new Bounds(new Vector3(kerajaanBounds.center.x, evalPos.y, kerajaanBounds.center.z),
                        new Vector3(kerajaanBounds.size.x, 40f, kerajaanBounds.size.z));
                    if (!flatB.Contains(evalPos)) score += 60f;
                }
                // Prefer south side (-Z, facing palace from village direction) slightly on ties
                score -= evalPos.z * 0.02f;
                if (score > bestScore)
                {
                    bestScore = score;
                    approachPos = evalPos;
                }
            }

            Vector3 approachToGate = gateWorld - approachPos;
            approachToGate.y = 0f;
            if (approachToGate.sqrMagnitude < 0.01f) approachToGate = gateFwd;
            approachToGate.Normalize();
            Quaternion approachRot = Quaternion.LookRotation(approachToGate);

            GameObject gateGo = FindAnyByName("GerbangKerajaanTrigger") ?? new GameObject("GerbangKerajaanTrigger");
            if (gateGo.transform.parent != null) gateGo.transform.SetParent(null, false);
            gateGo.transform.position = gateWorld + Vector3.up * 1.1f;
            gateGo.transform.rotation = Quaternion.LookRotation(-approachToGate);

            var trigCol = GetOrAdd<SphereCollider>(gateGo);
            trigCol.isTrigger = true;
            trigCol.radius = 6.5f;

            // Golden vertical beacon visible from approach courtyard
            Transform beaconTr = gateGo.transform.Find("KerajaanBeacon");
            if (beaconTr == null)
            {
                var beaconGo = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                beaconGo.name = "KerajaanBeacon";
                beaconGo.transform.SetParent(gateGo.transform, false);
                UnityEngine.Object.DestroyImmediate(beaconGo.GetComponent<Collider>());
                beaconTr = beaconGo.transform;
            }
            beaconTr.localPosition = new Vector3(0f, 7.5f, 0f);
            beaconTr.localScale = new Vector3(0.45f, 9.0f, 0.45f);
            var mr = beaconTr.GetComponent<MeshRenderer>();
            if (mr != null)
            {
                var goldMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/ScriptableObject/Quests/Alur1/Mat_GerbangEmas.mat");
                if (goldMat != null) mr.sharedMaterial = goldMat;
            }
            beaconTr.gameObject.SetActive(false);

            Transform camTr = gateGo.transform.Find("KerajaanGateCam");
            if (camTr == null)
            {
                var cGo = new GameObject("KerajaanGateCam", typeof(CinemachineVirtualCamera));
                cGo.transform.SetParent(gateGo.transform, false);
                camTr = cGo.transform;
            }
            Vector3 rightPerp = Vector3.Cross(Vector3.up, approachToGate);
            camTr.position = gateWorld - approachToGate * 6.8f + rightPerp * 2.2f + Vector3.up * 2.4f;
            camTr.LookAt(gateWorld + Vector3.up * 1.7f);
            var gateVcam = camTr.GetComponent<CinemachineVirtualCamera>();
            gateVcam.Priority = 0;
            gateVcam.m_Lens.FieldOfView = 55f;

            var gateTrig = GetOrAdd<KerajaanGateTrigger>(gateGo);
            gateTrig.gateDialogue = dlgGerbangKerajaan;
            gateTrig.gateCamera = gateVcam;
            gateTrig.playerCamera = playerDlgCam;
            gateTrig.choiceCamera = mainChoiceCam;
            gateTrig.nenekTransform = nenekGo != null ? nenekGo.transform : null;
            gateTrig.beaconMarker = beaconTr.gameObject;
            gateTrig.gateCueClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/SFX Packs/General RPG SFX Pack/Magic SFX/Holy Magic.wav");

            var io = GetOrAdd<InteractObject>(gateGo);
            io.interactionText = "Temui Penjaga Gerbang Kerajaan [F]";
            io.requireCompletedObjectiveId = "obj_AntarBungaNenek";
            if (io.onInteract == null) io.onInteract = new UnityEngine.Events.UnityEvent();
            UnityEventTools.RemovePersistentListener(io.onInteract, gateTrig.TryTriggerRoyalGate);
            UnityEventTools.AddVoidPersistentListener(io.onInteract, gateTrig.TryTriggerRoyalGate);

            // Compute safe outdoor courtyard position outside Nenek's door (using Alur1IntroSequence's finishOutsidePosition)
            var intro = UnityEngine.Object.FindFirstObjectByType<Alur1IntroSequence>(FindObjectsInactive.Include);
            Vector3 yardBase = intro != null && intro.finishOutsidePosition.sqrMagnitude > 1f
                ? intro.finishOutsidePosition
                : (houseGo != null ? houseGo.transform.position + houseGo.transform.forward * 7f : (nenekGo != null ? nenekGo.transform.position : Vector3.zero));
            yardBase.y = SampleGroundY(yardBase.x, yardBase.z, yardBase.y);

            // Place Village Road Departure beacon safely inside 4TH WALL village bounds (North Cube (4) z=31.06, East Cube (1) x=-403.14)
            Vector3 roadDepWorld = yardBase + new Vector3(18.5f, 0f, 8.0f);
            roadDepWorld.x = Mathf.Min(roadDepWorld.x, -411f);
            roadDepWorld.z = Mathf.Min(roadDepWorld.z, 25.0f);
            if (NavMesh.SamplePosition(roadDepWorld, out NavMeshHit roadNavHit, 4f, NavMesh.AllAreas))
                roadDepWorld = roadNavHit.position;
            else
                roadDepWorld.y = SampleGroundY(roadDepWorld.x, roadDepWorld.z, yardBase.y);

            GameObject roadDepGo = FindAnyByName("KerajaanRoadDeparture") ?? new GameObject("KerajaanRoadDeparture");
            if (roadDepGo.transform.parent != null) roadDepGo.transform.SetParent(null, false);
            roadDepGo.transform.position = roadDepWorld;
            var roadCol = GetOrAdd<SphereCollider>(roadDepGo);
            roadCol.isTrigger = true;
            roadCol.radius = 5.0f;

            Transform roadBeaconTr = roadDepGo.transform.Find("RoadBeacon");
            if (roadBeaconTr == null)
            {
                var bGo = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                bGo.name = "RoadBeacon";
                bGo.transform.SetParent(roadDepGo.transform, false);
                UnityEngine.Object.DestroyImmediate(bGo.GetComponent<Collider>());
                roadBeaconTr = bGo.transform;
            }
            roadBeaconTr.localPosition = new Vector3(0f, 6.0f, 0f);
            roadBeaconTr.localScale = new Vector3(0.45f, 7.0f, 0.45f);
            var rmr = roadBeaconTr.GetComponent<MeshRenderer>();
            if (rmr != null)
            {
                var goldMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/ScriptableObject/Quests/Alur1/Mat_GerbangEmas.mat");
                if (goldMat != null) rmr.sharedMaterial = goldMat;
            }
            roadBeaconTr.gameObject.SetActive(false);

            // Place Director on active GameManager
            GameObject hostGo = qm != null ? qm.gameObject : (GameObject.Find("GameManager") ?? new GameObject("PostBossDirector"));
            var dir = GetOrAdd<PostBossKerajaanDirector>(hostGo);
            dir.postBossQuest = q7Kerajaan;
            dir.nenekObatDialogue = dlgNenekObat;
            dir.gerbangKerajaanDialogue = dlgGerbangKerajaan;
            dir.act1Chapter = chAct1;
            dir.nenekObject = nenekGo;
            dir.kerajaanGateTrigger = gateTrig;
            dir.roadDeparturePoint = roadDepGo.transform;
            dir.roadDepartureBeacon = roadBeaconTr.gameObject;
            dir.roadDepartureRadius = 5.5f;
            dir.royalApproachPos = approachPos;
            dir.royalApproachRot = approachRot;
            dir.nenekStandAnimator = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>("Assets/Scenes/Act1Prototype/Nenek/NPCNenekStand_Animator.controller");
            dir.healVfxPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/SFXEffect/hit-yellow-1.prefab");
            dir.healClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/SFX Packs/General RPG SFX Pack/Magic SFX/Holy Magic.wav");

            Vector3 toRoad = (roadDepWorld - yardBase);
            toRoad.y = 0f;
            if (toRoad.sqrMagnitude < 0.01f) toRoad = Vector3.forward;
            toRoad.Normalize();

            Vector3 nenekOut = yardBase + toRoad * 2.5f + Vector3.Cross(Vector3.up, toRoad) * 0.9f;
            if (NavMesh.SamplePosition(nenekOut, out NavMeshHit nOutHit, 3f, NavMesh.AllAreas))
                nenekOut = nOutHit.position;
            else
                nenekOut.y = SampleGroundY(nenekOut.x, nenekOut.z, yardBase.y);

            dir.playerSpawnPos = yardBase;
            dir.playerSpawnRot = Quaternion.LookRotation((nenekOut - yardBase).normalized);
            dir.nenekOutsidePos = nenekOut;
            dir.nenekOutsideRot = Quaternion.LookRotation((yardBase - nenekOut).normalized);

            EditorUtility.SetDirty(roadDepGo);
            EditorUtility.SetDirty(gateGo);
            EditorUtility.SetDirty(dir);
            actions.Add($"Alur 1: Wired PostBossKerajaanDirector (yard={Vec(yardBase)}, roadDep={Vec(roadDepWorld)}, approach={Vec(approachPos)}, gate={Vec(gateWorld)})");
        }

        // =========================================================================
        // 5. STATIC FLOW VERIFICATION + AUTOMATED PLAY MODE AUDIT
        // =========================================================================
        public static string VerifyFullFlow()
        {
            if (EditorApplication.isPlaying)
                return "{\"status\":\"error\",\"error\":\"Stop Play Mode first.\"}";

            string startScene = EditorSceneManager.GetActiveScene().path;
            var sb = new StringBuilder();
            sb.Append("{");

            // Main Menu
            EditorSceneManager.OpenScene(MainMenuScenePath, OpenSceneMode.Single);
            var mmSm = UnityEngine.Object.FindFirstObjectByType<SaveManager>(FindObjectsInactive.Include);
            var mmStray = FindAnyByName("MainChoiceCanvas");
            sb.Append($"\"mainMenu\":{{\"hasSaveMgr\":{(mmSm != null).ToString().ToLower()},\"strayChoiceRemoved\":{(mmStray == null).ToString().ToLower()}}},");

            // Tutorial
            EditorSceneManager.OpenScene(TutorialScenePath, OpenSceneMode.Single);
            var tSm = UnityEngine.Object.FindFirstObjectByType<SaveManager>(FindObjectsInactive.Include);
            var tSet = FindPreferredActive<SettingsMenuController>();
            bool tSaveBtn = tSet != null && tSet.transform.Find("save and load") != null && tSet.transform.Find("save and load").gameObject.activeSelf;
            var tSensei = FindAnyByName("SENSEI");
            int senseiMissing = 0;
            if (tSensei != null)
            {
                foreach (var t in tSensei.GetComponentsInChildren<Transform>(true))
                    if (t != null) senseiMissing += GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject);
            }
            var tWall24 = GameObject.Find("TUTORIAL GORUND/wall.001 (24)");
            bool wall24Neg = tWall24 != null && tWall24.GetComponent<BoxCollider>() != null && tWall24.GetComponent<BoxCollider>().enabled &&
                (tWall24.transform.localScale.x < 0f || tWall24.transform.localScale.y < 0f || tWall24.transform.localScale.z < 0f);
            sb.Append($"\"tutorial\":{{\"hasSaveMgr\":{(tSm != null).ToString().ToLower()},\"settingsActive\":{(tSet != null && tSet.gameObject.activeSelf).ToString().ToLower()},\"hasPauseSavePanel\":{(tSet != null && tSet.GetComponent<PauseSavePanel>() != null).ToString().ToLower()},\"saveBtnAct\":{tSaveBtn.ToString().ToLower()},\"senseiMissing\":{senseiMissing},\"wall24NegActive\":{wall24Neg.ToString().ToLower()}}},");

            // Alur 1
            EditorSceneManager.OpenScene(Alur1ScenePath, OpenSceneMode.Single);
            int a1QmCount = UnityEngine.Object.FindObjectsByType<QuestManager>(FindObjectsInactive.Include, FindObjectsSortMode.None).Length;
            var a1Cwd = FindPreferredActive<ChoiceWallDetector>();
            var a1Set = FindPreferredActive<SettingsMenuController>();
            var a1Dir = FindPreferredActive<PostBossKerajaanDirector>();
            var a1Gate = FindPreferredActive<KerajaanGateTrigger>();
            var a1Dm = FindPreferredActive<DialogueManager>();
            float frontYRot = a1Dm != null && a1Dm.choicePanels != null && a1Dm.choicePanels.Length >= 2 && a1Dm.choicePanels[1] != null
                ? a1Dm.choicePanels[1].transform.localEulerAngles.y
                : -1f;
            float appDist = a1Dir != null && a1Gate != null ? Vector3.Distance(a1Dir.royalApproachPos, a1Gate.transform.position) : -1f;
            sb.Append($"\"alur1\":{{\"qmCount\":{a1QmCount},\"cwdMask\":{(a1Cwd != null ? a1Cwd.obstacleLayer.value : -1)},\"frontRotY\":{frontYRot.ToString("0.#", CultureInfo.InvariantCulture)},\"hasSaveMgr\":{(UnityEngine.Object.FindFirstObjectByType<SaveManager>(FindObjectsInactive.Include) != null).ToString().ToLower()},\"settingsActive\":{(a1Set != null && a1Set.gameObject.activeSelf).ToString().ToLower()},\"hasPauseSave\":{(a1Set != null && a1Set.GetComponent<PauseSavePanel>() != null).ToString().ToLower()},\"hasPostBossDir\":{(a1Dir != null && a1Dir.postBossQuest != null && a1Dir.roadDeparturePoint != null).ToString().ToLower()},\"hasKerajaanGate\":{(a1Gate != null && a1Gate.gateDialogue != null).ToString().ToLower()},\"approachGateDist\":{appDist.ToString("0.##", CultureInfo.InvariantCulture)}}},");

            // Boss
            EditorSceneManager.OpenScene(BossScenePath, OpenSceneMode.Single);
            var bMgr = FindPreferredActive<BossArenaManager>();
            var bSet = UnityEngine.Object.FindFirstObjectByType<SettingsMenuController>(FindObjectsInactive.Include);
            var bSm = UnityEngine.Object.FindFirstObjectByType<SaveManager>(FindObjectsInactive.Include);
            var bNenek = FindAnyByName("NPC_NenekLaying");
            int bEsCount = UnityEngine.Object.FindObjectsByType<EventSystem>(FindObjectsInactive.Include, FindObjectsSortMode.None).Length;
            var bSetParentCv = bSet != null && bSet.transform.parent != null ? bSet.transform.parent.GetComponentInParent<Canvas>() : null;
            bool bSetWorldSpace = bSetParentCv != null && bSetParentCv.renderMode == RenderMode.WorldSpace;
            sb.Append($"\"boss\":{{\"next\":\"{Esc(bMgr != null ? bMgr.nextSceneName : "null")}\",\"postBossFlag\":{(bMgr != null && bMgr.triggerPostBossKerajaanFlow).ToString().ToLower()},\"hasSettings\":{(bSet != null).ToString().ToLower()},\"settingsActive\":{(bSet != null && bSet.gameObject.activeSelf).ToString().ToLower()},\"settingsPath\":\"{Esc(bSet != null ? GetPath(bSet.transform) : "null")}\",\"settingsInWorldSpace\":{bSetWorldSpace.ToString().ToLower()},\"hasPauseSave\":{(bSet != null && bSet.GetComponent<PauseSavePanel>() != null).ToString().ToLower()},\"hasSaveMgr\":{(bSm != null).ToString().ToLower()},\"nenekDisabled\":{(bNenek == null || !bNenek.activeSelf).ToString().ToLower()},\"eventSystemCount\":{bEsCount}}}");

            sb.Append("}");

            if (!string.IsNullOrEmpty(startScene) && File.Exists(startScene))
                EditorSceneManager.OpenScene(startScene, OpenSceneMode.Single);

            StoryFlowState.ResetRunFlags();
            return sb.ToString();
        }

        // =========================================================================
        // 6. AUTOMATED PLAY MODE FLOW & VISUAL CAPTURE AUDIT
        // =========================================================================
        private const string FlowAuditReqFile = "Temp/full_flow_audit_req.txt";
        private const string FlowAuditResFile = "Temp/full_flow_audit_res.json";
        private static bool flowAuditHooked;
        private static bool pendingEnterPlayMode = false;
        private static bool pendingFinishCleanup = false;
        private static string pendingTargetScene = "";
        private static string pendingCapturePath = "";
        private static int postCaptureNextStep = -1;
        private static double captureStartedAt = 0;
        private static string flowAuditStage = "";
        private static int flowAuditStep = 0;
        private static double flowAuditTimer = 0;
        private static bool savedPostBossFlagBeforeAudit = false;
        private static string savedStartSceneBeforeAudit = "";
        private static readonly List<string> auditErrors = new List<string>();
        private static readonly List<string> auditWarnings = new List<string>();
        private static readonly List<string> auditNotes = new List<string>();

        static FullFlowSetupTool()
        {
            if (File.Exists(FlowAuditReqFile))
            {
                HookFlowAudit(resetState: false);
            }
        }

        public static string StartPlayFullFlowAudit(string jsonBody)
        {
            if (EditorApplication.isPlaying || EditorApplication.isPlayingOrWillChangePlaymode)
                return "{\"status\":\"error\",\"error\":\"Stop Play Mode first.\"}";

            string stage = "boss";
            if (!string.IsNullOrEmpty(jsonBody))
            {
                if (jsonBody.Contains("alur1_postboss")) stage = "alur1_postboss";
                else if (jsonBody.Contains("tutorial_save")) stage = "tutorial_save";
            }

            savedStartSceneBeforeAudit = EditorSceneManager.GetActiveScene().path;
            savedPostBossFlagBeforeAudit = StoryFlowState.IsPostBossKerajaanPending;

            string targetScene = BossScenePath;
            if (stage == "alur1_postboss")
            {
                targetScene = Alur1ScenePath;
                StoryFlowState.SetPostBossKerajaanPending(true);
            }
            else if (stage == "tutorial_save")
            {
                targetScene = TutorialScenePath;
            }
            else
            {
                StoryFlowState.ResetRunFlags();
            }

            Directory.CreateDirectory("Temp");
            if (File.Exists(FlowAuditResFile)) File.Delete(FlowAuditResFile);
            File.WriteAllText(FlowAuditReqFile, $"{stage}|{savedStartSceneBeforeAudit}|{(savedPostBossFlagBeforeAudit ? "1" : "0")}");

            HookFlowAudit(resetState: true);
            flowAuditStage = stage;
            pendingTargetScene = targetScene;
            pendingEnterPlayMode = true;
            pendingFinishCleanup = false;

            if (SceneManager.GetActiveScene().path != targetScene)
            {
                EditorSceneManager.OpenScene(targetScene, OpenSceneMode.Single);
            }

            return $"{{\"status\":\"started\",\"stage\":\"{Esc(stage)}\",\"scene\":\"{Esc(targetScene)}\"}}";
        }

        public static string GetPlayFullFlowAuditStatus()
        {
            if (File.Exists(FlowAuditResFile))
            {
                return File.ReadAllText(FlowAuditResFile);
            }
            return $"{{\"status\":\"{(File.Exists(FlowAuditReqFile) ? "running" : "idle")}\",\"stage\":\"{Esc(flowAuditStage)}\",\"step\":{flowAuditStep}}}";
        }

        private static void HookFlowAudit(bool resetState)
        {
            if (resetState)
            {
                flowAuditStage = "";
                flowAuditStep = 0;
                flowAuditTimer = 0;
                pendingEnterPlayMode = false;
                pendingFinishCleanup = false;
                pendingCapturePath = "";
                postCaptureNextStep = -1;
                auditErrors.Clear();
                auditWarnings.Clear();
                auditNotes.Clear();
            }
            if (flowAuditHooked) return;
            flowAuditHooked = true;
            Application.logMessageReceived -= OnFlowAuditLog;
            Application.logMessageReceived += OnFlowAuditLog;
            EditorApplication.update -= OnFlowAuditUpdate;
            EditorApplication.update += OnFlowAuditUpdate;
        }

        private static void OnFlowAuditLog(string condition, string stackTrace, LogType type)
        {
            if (type == LogType.Error || type == LogType.Exception || type == LogType.Assert)
                auditErrors.Add($"[{type}] {condition}");
            else if (type == LogType.Warning && auditWarnings.Count < 30)
                auditWarnings.Add(condition);
        }

        private static void BeginScreenCapture(string path, int nextStep)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            if (File.Exists(path)) File.Delete(path);

            var gvType = typeof(UnityEditor.Editor).Assembly.GetType("UnityEditor.GameView");
            if (gvType != null)
            {
                var gv = EditorWindow.GetWindow(gvType, false, null, false);
                if (gv != null)
                {
                    gv.Focus();
                    gv.Repaint();
                }
            }

            pendingCapturePath = path;
            postCaptureNextStep = nextStep;
            captureStartedAt = EditorApplication.timeSinceStartup;
            ScreenCapture.CaptureScreenshot(path);
        }

        private static void OnFlowAuditUpdate()
        {
            if (pendingFinishCleanup)
            {
                if (!EditorApplication.isPlaying && !EditorApplication.isPlayingOrWillChangePlaymode)
                {
                    pendingFinishCleanup = false;
                    StoryFlowState.ResetGlobalTimeAndLocks();
                    StoryFlowState.ResetRunFlags();
                    if (!string.IsNullOrEmpty(savedStartSceneBeforeAudit) && File.Exists(savedStartSceneBeforeAudit) &&
                        SceneManager.GetActiveScene().path != savedStartSceneBeforeAudit)
                    {
                        EditorSceneManager.OpenScene(savedStartSceneBeforeAudit, OpenSceneMode.Single);
                    }
                    string readyJson = pendingResultJson;
                    pendingResultJson = "";
                    if (!string.IsNullOrEmpty(readyJson)) File.WriteAllText(FlowAuditResFile, readyJson);
                }
                return;
            }

            if (!File.Exists(FlowAuditReqFile)) return;

            if (!EditorApplication.isPlaying)
            {
                if (pendingEnterPlayMode && !EditorApplication.isPlayingOrWillChangePlaymode &&
                    (string.IsNullOrEmpty(pendingTargetScene) || SceneManager.GetActiveScene().path == pendingTargetScene))
                {
                    pendingEnterPlayMode = false;
                    EditorApplication.isPlaying = true;
                }
                return;
            }

            if (!string.IsNullOrEmpty(pendingCapturePath))
            {
                bool ready = File.Exists(pendingCapturePath) && new FileInfo(pendingCapturePath).Length > 0;
                if (ready || (EditorApplication.timeSinceStartup - captureStartedAt) > 2.2)
                {
                    if (!ready) CaptureCameraAndOverlayToPng(pendingCapturePath);
                    pendingCapturePath = "";
                    flowAuditStep = postCaptureNextStep;
                    flowAuditTimer = EditorApplication.timeSinceStartup;
                }
                else
                {
                    var gvType = typeof(UnityEditor.Editor).Assembly.GetType("UnityEditor.GameView");
                    if (gvType != null) EditorWindow.GetWindow(gvType, false, null, false)?.Repaint();
                }
                return;
            }

            if (string.IsNullOrEmpty(flowAuditStage))
            {
                string[] parts = File.ReadAllText(FlowAuditReqFile).Split('|');
                flowAuditStage = parts.Length > 0 ? parts[0] : "boss";
                savedStartSceneBeforeAudit = parts.Length > 1 ? parts[1] : "";
                savedPostBossFlagBeforeAudit = parts.Length > 2 && parts[2] == "1";
            }

            if (flowAuditTimer <= 0)
            {
                flowAuditTimer = EditorApplication.timeSinceStartup;
                return;
            }

            double elapsed = EditorApplication.timeSinceStartup - flowAuditTimer;

            try
            {
                if (flowAuditStage == "boss") RunBossAuditStep(elapsed);
                else if (flowAuditStage == "alur1_postboss") RunAlur1PostBossAuditStep(elapsed);
                else if (flowAuditStage == "tutorial_save") RunTutorialSaveAuditStep(elapsed);
            }
            catch (Exception ex)
            {
                auditErrors.Add($"[AuditException] {ex.Message}");
                FinishFlowAudit("error");
            }
        }

        private static string pendingResultJson = "";

        private static void RunBossAuditStep(double elapsed)
        {
            if (flowAuditStep == 0 && elapsed > 1.2)
            {
                var settings = UnityEngine.Object.FindFirstObjectByType<SettingsMenuController>(FindObjectsInactive.Include);
                if (settings == null) throw new Exception("Boss missing SettingsMenuController");
                settings.OpenMenu();
                auditNotes.Add($"openSettings_timeScale={Time.timeScale}");
                flowAuditStep = 1;
                flowAuditTimer = EditorApplication.timeSinceStartup;
                return;
            }
            if (flowAuditStep == 1 && elapsed > 0.95)
            {
                BeginScreenCapture("Temp/flow_audit_boss_pause.png", 2);
                return;
            }
            if (flowAuditStep == 2)
            {
                var settings = UnityEngine.Object.FindFirstObjectByType<SettingsMenuController>(FindObjectsInactive.Include);
                settings.OnSaveAndLoadClicked();
                flowAuditStep = 3;
                flowAuditTimer = EditorApplication.timeSinceStartup;
                return;
            }
            if (flowAuditStep == 3 && elapsed > 0.35)
            {
                bool saveModalOpen = PauseSavePanel.Instance != null && PauseSavePanel.Instance.IsOpen;
                auditNotes.Add($"saveModalOpen={saveModalOpen}");
                BeginScreenCapture("Temp/flow_audit_boss_save_panel.png", 4);
                return;
            }
            if (flowAuditStep == 4)
            {
                PauseSavePanel.ClosePanel();
                var settings = UnityEngine.Object.FindFirstObjectByType<SettingsMenuController>(FindObjectsInactive.Include);
                if (settings != null && settings.IsMenuOpen) settings.CloseMenu();
                flowAuditStep = 5;
                flowAuditTimer = EditorApplication.timeSinceStartup;
                return;
            }
            if (flowAuditStep == 5 && elapsed > 0.55)
            {
                var ps = UnityEngine.Object.FindFirstObjectByType<PlayerStatus>();
                if (ps == null) throw new Exception("Boss missing PlayerStatus");
                ps.TestDie();
                flowAuditStep = 6;
                flowAuditTimer = EditorApplication.timeSinceStartup;
                return;
            }
            if (flowAuditStep == 6 && (GameOverOverlay.IsShowing || elapsed > 3.6))
            {
                bool goShowing = GameOverOverlay.IsShowing;
                auditNotes.Add($"gameOverShowing={goShowing}");
                if (goShowing && GameOverOverlay.Instance != null)
                {
                    int btnHits = CountRaycastableButtons(GameOverOverlay.Instance.gameObject);
                    auditNotes.Add($"gameOverRaycastButtons={btnHits}");
                    BeginScreenCapture("Temp/flow_audit_gameover.png", 7);
                    return;
                }
                flowAuditStep = 7;
                flowAuditTimer = EditorApplication.timeSinceStartup;
                return;
            }
            if (flowAuditStep == 7)
            {
                if (GameOverOverlay.Instance != null) GameOverOverlay.Instance.gameObject.SetActive(false);
                StoryFlowState.ResetGlobalTimeAndLocks();
                flowAuditStep = 8;
                flowAuditTimer = EditorApplication.timeSinceStartup;
                return;
            }
            if (flowAuditStep == 8)
            {
                var boar = UnityEngine.Object.FindFirstObjectByType<BoarBossAI>(FindObjectsInactive.Include);
                if (boar != null && !boar.CanTakeDamage && elapsed < 5.5) return;
                if (boar != null) boar.TakeDamage(999999f);
                flowAuditStep = 9;
                flowAuditTimer = EditorApplication.timeSinceStartup;
                return;
            }
            if (flowAuditStep == 9 && elapsed > 0.6)
            {
                auditNotes.Add($"postBossPendingAfterBoar={StoryFlowState.IsPostBossKerajaanPending}");
                FinishFlowAudit("ok");
            }
        }

        private static void RunAlur1PostBossAuditStep(double elapsed)
        {
            if (flowAuditStep == 0 && elapsed > 1.8)
            {
                var dir = UnityEngine.Object.FindFirstObjectByType<PostBossKerajaanDirector>(FindObjectsInactive.Include);
                var qm = QuestManager.Instance ?? UnityEngine.Object.FindFirstObjectByType<QuestManager>(FindObjectsInactive.Include);
                string curQ = qm != null && qm.currentQuest != null && qm.currentQuest.data != null ? qm.currentQuest.data.questId : "null";
                auditNotes.Add($"dirActivated={dir != null && dir.IsActivated}");
                auditNotes.Add($"curQuest={curQ}");
                auditNotes.Add($"nenekInteractActive={dir != null && dir.nenekObject != null && dir.nenekObject.activeInHierarchy}");
                BeginScreenCapture("Temp/flow_audit_alur1_yard.png", 1);
                return;
            }
            if (flowAuditStep == 1)
            {
                var dir = UnityEngine.Object.FindFirstObjectByType<PostBossKerajaanDirector>(FindObjectsInactive.Include);
                if (dir != null && dir.nenekObject != null)
                {
                    var dlg = dir.nenekObject.GetComponent<NPCDialogueTrigger>();
                    dlg?.StartDialogue();
                }
                flowAuditStep = 2;
                flowAuditTimer = EditorApplication.timeSinceStartup;
                return;
            }
            if (flowAuditStep == 2 && elapsed > 0.35)
            {
                var dm = DialogueManager.Instance;
                if (dm == null) throw new Exception("DialogueManager missing");
                if (dm.IsDialogueActive && !dm.IsShowingChoices)
                {
                    dm.AdvanceOrSkipDialogue();
                    dm.AdvanceOrSkipDialogue();
                    flowAuditTimer = EditorApplication.timeSinceStartup;
                    return;
                }
                if (dm.IsShowingChoices)
                {
                    bool mainMirrored = HasMirroredTextInCanvas(dm.choicePanels != null && dm.choicePanels.Length > 0 ? dm.choicePanels[0] : null);
                    bool frontMirrored = HasMirroredTextInCanvas(dm.choicePanels != null && dm.choicePanels.Length > 1 ? dm.choicePanels[1] : null);
                    auditNotes.Add($"nenekChoiceMirrored_main={mainMirrored}_front={frontMirrored}");
                    BeginScreenCapture("Temp/flow_audit_alur1_choice.png", 3);
                    return;
                }
                flowAuditStep = 3;
                flowAuditTimer = EditorApplication.timeSinceStartup;
                return;
            }
            if (flowAuditStep == 3)
            {
                var dm = DialogueManager.Instance;
                if (dm != null && dm.IsShowingChoices) ClickFirstVisibleChoiceButton(dm);
                flowAuditStep = 4;
                flowAuditTimer = EditorApplication.timeSinceStartup;
                return;
            }
            if (flowAuditStep == 4 && elapsed > 0.35)
            {
                var dm = DialogueManager.Instance;
                if (dm != null && dm.IsDialogueActive)
                {
                    dm.AdvanceOrSkipDialogue();
                    dm.AdvanceOrSkipDialogue();
                    flowAuditTimer = EditorApplication.timeSinceStartup;
                    return;
                }
                flowAuditStep = 5;
                flowAuditTimer = EditorApplication.timeSinceStartup;
                return;
            }
            if (flowAuditStep == 5 && elapsed > 0.85)
            {
                var dir = UnityEngine.Object.FindFirstObjectByType<PostBossKerajaanDirector>(FindObjectsInactive.Include);
                var qm = QuestManager.Instance;
                bool objBawaActive = qm != null && qm.IsObjectiveActive("obj_BawaNenekKerajaan");
                var fol = dir != null && dir.nenekObject != null ? dir.nenekObject.GetComponent<NPCFollower>() : null;
                auditNotes.Add($"objBawaNenekActive={objBawaActive}");
                auditNotes.Add($"nenekFollowing={fol != null && fol.isFollowing}");
                auditNotes.Add($"roadBeaconActive={dir != null && dir.roadDepartureBeacon != null && dir.roadDepartureBeacon.activeSelf}");

                var tpc = UnityEngine.Object.FindFirstObjectByType<StarterAssets.ThirdPersonController>();
                if (tpc != null && dir != null && dir.roadDeparturePoint != null)
                {
                    var cc = tpc.GetComponent<CharacterController>();
                    if (cc != null) cc.enabled = false;
                    tpc.transform.position = dir.roadDeparturePoint.position;
                    if (cc != null) cc.enabled = true;
                }
                flowAuditStep = 6;
                flowAuditTimer = EditorApplication.timeSinceStartup;
                return;
            }
            if (flowAuditStep == 6 && elapsed > 2.1)
            {
                var dir = UnityEngine.Object.FindFirstObjectByType<PostBossKerajaanDirector>(FindObjectsInactive.Include);
                var gate = dir != null ? dir.kerajaanGateTrigger : UnityEngine.Object.FindFirstObjectByType<KerajaanGateTrigger>(FindObjectsInactive.Include);
                auditNotes.Add($"departedToRoyalGate={dir != null && dir.HasDepartedToRoyalGate}");
                auditNotes.Add($"gateBeaconActive={gate != null && gate.beaconMarker != null && gate.beaconMarker.activeSelf}");
                BeginScreenCapture("Temp/flow_audit_royal_approach.png", 7);
                return;
            }
            if (flowAuditStep == 7)
            {
                var gate = UnityEngine.Object.FindFirstObjectByType<KerajaanGateTrigger>(FindObjectsInactive.Include);
                var tpc = UnityEngine.Object.FindFirstObjectByType<StarterAssets.ThirdPersonController>();
                if (tpc != null && gate != null)
                {
                    var cc = tpc.GetComponent<CharacterController>();
                    if (cc != null) cc.enabled = false;
                    tpc.transform.position = gate.transform.position;
                    if (cc != null) cc.enabled = true;
                    gate.TryTriggerRoyalGate();
                }
                flowAuditStep = 8;
                flowAuditTimer = EditorApplication.timeSinceStartup;
                return;
            }
            if (flowAuditStep == 8 && elapsed > 0.35)
            {
                var dm = DialogueManager.Instance;
                if (dm != null && dm.IsDialogueActive)
                {
                    if (dm.IsShowingChoices) ClickFirstVisibleChoiceButton(dm);
                    else { dm.AdvanceOrSkipDialogue(); dm.AdvanceOrSkipDialogue(); }
                    flowAuditTimer = EditorApplication.timeSinceStartup;
                    return;
                }
                flowAuditStep = 9;
                flowAuditTimer = EditorApplication.timeSinceStartup;
                return;
            }
            if (flowAuditStep == 9 && (EndingEpilogueOverlay.IsShowing || elapsed > 1.2))
            {
                bool epi = EndingEpilogueOverlay.IsShowing;
                auditNotes.Add($"epilogueShowing={epi}");
                if (epi && EndingEpilogueOverlay.Instance != null)
                {
                    auditNotes.Add($"epilogueButtons={CountRaycastableButtons(EndingEpilogueOverlay.Instance.gameObject)}");
                    BeginScreenCapture("Temp/flow_audit_epilogue.png", 10);
                    return;
                }
                FinishFlowAudit("ok");
            }
            if (flowAuditStep == 10)
            {
                FinishFlowAudit("ok");
            }
        }

        private static void RunTutorialSaveAuditStep(double elapsed)
        {
            if (flowAuditStep == 0 && elapsed > 2.2)
            {
                var ikWarnings = auditWarnings.FindAll(w => w.IndexOf("OnAnimatorIK", StringComparison.OrdinalIgnoreCase) >= 0).Count;
                auditNotes.Add($"tutorialOnAnimatorIKWarnings={ikWarnings}");

                var settings = UnityEngine.Object.FindFirstObjectByType<SettingsMenuController>(FindObjectsInactive.Include);
                settings?.OpenMenu();
                flowAuditStep = 1;
                flowAuditTimer = EditorApplication.timeSinceStartup;
                return;
            }
            if (flowAuditStep == 1 && elapsed > 0.95)
            {
                var settings = UnityEngine.Object.FindFirstObjectByType<SettingsMenuController>(FindObjectsInactive.Include);
                settings?.OnSaveAndLoadClicked();
                flowAuditStep = 2;
                flowAuditTimer = EditorApplication.timeSinceStartup;
                return;
            }
            if (flowAuditStep == 2 && elapsed > 0.35)
            {
                BeginScreenCapture("Temp/flow_audit_tutorial_pause_save.png", 3);
                return;
            }
            if (flowAuditStep == 3)
            {
                string slotFile = SaveFileHandler.GetManualSaveFileName(4);
                bool slot4ExistedBefore = SaveFileHandler.Exists(slotFile);
                SaveData prevSlot4Data = slot4ExistedBefore ? SaveFileHandler.Load(slotFile) : null;

                bool saved = SaveManager.Instance != null && SaveManager.Instance.ManualSave(4);
                SaveData loaded = SaveFileHandler.Load(slotFile);
                auditNotes.Add($"manualSaveSlot4={saved}");
                auditNotes.Add($"loadedSceneName={(loaded != null ? loaded.sceneName : "null")}");
                auditNotes.Add($"saveFilesCount={SaveFileHandler.GetAllSaveFiles().Length}");

                if (slot4ExistedBefore && prevSlot4Data != null) SaveFileHandler.Save(slotFile, prevSlot4Data);
                else SaveFileHandler.Delete(slotFile);

                PauseSavePanel.ClosePanel();
                var settings = UnityEngine.Object.FindFirstObjectByType<SettingsMenuController>(FindObjectsInactive.Include);
                if (settings != null && settings.IsMenuOpen) settings.CloseMenu();
                FinishFlowAudit("ok");
            }
        }

        private static void FinishFlowAudit(string status)
        {
            var sb = new StringBuilder();
            sb.Append("{");
            sb.Append($"\"status\":\"{Esc(status)}\",");
            sb.Append($"\"stage\":\"{Esc(flowAuditStage)}\",");
            sb.Append($"\"errorCount\":{auditErrors.Count},");
            sb.Append($"\"warningCount\":{auditWarnings.Count},");
            sb.Append($"\"notes\":[\"{string.Join("\",\"", auditNotes.ConvertAll(Esc))}\"],");
            sb.Append($"\"errors\":[\"{string.Join("\",\"", auditErrors.ConvertAll(Esc))}\"],");
            sb.Append($"\"warnings\":[\"{string.Join("\",\"", auditWarnings.GetRange(0, Math.Min(8, auditWarnings.Count)).ConvertAll(Esc))}\"]");
            sb.Append("}");
            pendingResultJson = sb.ToString();

            if (File.Exists(FlowAuditReqFile)) File.Delete(FlowAuditReqFile);
            flowAuditStage = "";
            flowAuditStep = 0;
            pendingCapturePath = "";
            pendingEnterPlayMode = false;
            pendingFinishCleanup = true;

            if (EditorApplication.isPlaying) EditorApplication.isPlaying = false;
        }

        private static void CaptureCameraAndOverlayToPng(string outPath)
        {
            Camera cam = Camera.main;
            if (cam == null)
            {
                foreach (var c in UnityEngine.Object.FindObjectsByType<Camera>(FindObjectsInactive.Exclude, FindObjectsSortMode.None))
                    if (c != null && c.isActiveAndEnabled) { cam = c; break; }
            }
            if (cam == null) return;

            var flipped = new List<Canvas>();
            foreach (var cv in UnityEngine.Object.FindObjectsByType<Canvas>(FindObjectsInactive.Exclude, FindObjectsSortMode.None))
            {
                if (cv != null && cv.isActiveAndEnabled && cv.renderMode == RenderMode.ScreenSpaceOverlay)
                {
                    flipped.Add(cv);
                    cv.renderMode = RenderMode.ScreenSpaceCamera;
                    cv.worldCamera = cam;
                    cv.planeDistance = Mathf.Max(1.0f, cam.nearClipPlane + 0.5f);
                }
            }
            Canvas.ForceUpdateCanvases();

            int prevMask = cam.cullingMask;
            cam.cullingMask |= (1 << 5);
            var prevTarget = cam.targetTexture;
            var prevActive = RenderTexture.active;

            var rt = new RenderTexture(1280, 720, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
            cam.targetTexture = rt;
            cam.Render();
            RenderTexture.active = rt;
            var tex = new Texture2D(1280, 720, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0);
            tex.Apply();

            cam.targetTexture = prevTarget;
            cam.cullingMask = prevMask;
            RenderTexture.active = prevActive;
            rt.Release();
            UnityEngine.Object.DestroyImmediate(rt);

            foreach (var cv in flipped)
            {
                if (cv == null) continue;
                cv.renderMode = RenderMode.ScreenSpaceOverlay;
                cv.worldCamera = null;
            }
            Canvas.ForceUpdateCanvases();

            Directory.CreateDirectory(Path.GetDirectoryName(outPath));
            File.WriteAllBytes(outPath, tex.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(tex);
        }

        private static int CountRaycastableButtons(GameObject root)
        {
            if (root == null || EventSystem.current == null) return 0;
            int hits = 0;
            foreach (var btn in root.GetComponentsInChildren<Button>(false))
            {
                if (btn == null || !btn.IsInteractable()) continue;
                var rt = btn.GetComponent<RectTransform>();
                Vector3[] corners = new Vector3[4];
                rt.GetWorldCorners(corners);
                Vector2 center = (corners[0] + corners[2]) * 0.5f;
                var ped = new PointerEventData(EventSystem.current) { position = center };
                var results = new List<RaycastResult>();
                EventSystem.current.RaycastAll(ped, results);
                foreach (var r in results)
                {
                    if (r.gameObject == btn.gameObject || r.gameObject.transform.IsChildOf(btn.transform))
                    {
                        hits++;
                        break;
                    }
                }
            }
            return hits;
        }

        private static bool HasMirroredTextInCanvas(GameObject canvasGo)
        {
            if (canvasGo == null) return false;
            foreach (var txt in canvasGo.GetComponentsInChildren<TMP_Text>(true))
            {
                if (txt != null && txt.transform.lossyScale.x < -0.001f) return true;
            }
            return false;
        }

        private static void ClickFirstVisibleChoiceButton(DialogueManager dm)
        {
            if (dm == null || dm.choiceContainers == null) return;
            foreach (var cont in dm.choiceContainers)
            {
                if (cont == null || !cont.gameObject.activeInHierarchy) continue;
                var btn = cont.GetComponentInChildren<Button>(false);
                if (btn != null && btn.IsInteractable())
                {
                    btn.onClick.Invoke();
                    return;
                }
            }
        }
    }
}
