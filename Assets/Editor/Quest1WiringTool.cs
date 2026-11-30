#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Cinemachine;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Wirabaya.EditorTools
{
    public static class Quest1WiringTool
    {
        public static string InspectQuest1()
        {
            var sb = new StringBuilder();
            var scene = SceneManager.GetActiveScene();

            sb.Append("{");
            sb.Append($"\"scene\":\"{Esc(scene.name)}\",");
            sb.Append($"\"scenePath\":\"{Esc(scene.path)}\",");
            sb.Append($"\"isDirty\":{scene.isDirty.ToString().ToLower()},");
            sb.Append($"\"isPlaying\":{Application.isPlaying.ToString().ToLower()},");

            sb.Append("\"questManagers\":");
            DumpAll<QuestManager>(sb, includeExtras: true);
            sb.Append(",");

            sb.Append("\"questDatabases\":");
            DumpAll<QuestDatabase>(sb);
            sb.Append(",");

            sb.Append("\"questUIs\":");
            DumpAll<QuestUI>(sb);
            sb.Append(",");

            sb.Append("\"dialogueManagers\":");
            DumpAll<DialogueManager>(sb);
            sb.Append(",");

            sb.Append("\"npcDialogueTriggers\":");
            DumpAll<NPCDialogueTrigger>(sb, includeExtras: true);
            sb.Append(",");

            sb.Append("\"campfireBlueprints\":");
            DumpAll<CampfireBlueprint>(sb, includeExtras: true);
            sb.Append(",");

            sb.Append("\"campfireActions\":");
            DumpAll<CampfireAction>(sb, includeExtras: true);
            sb.Append(",");

            sb.Append("\"droppedItems\":");
            DumpAll<DroppedItem>(sb, includeExtras: true);
            sb.Append(",");

            sb.Append("\"itemDatabases\":");
            DumpAll<ItemDatabase>(sb);
            sb.Append(",");

            sb.Append("\"questVisibilityTogglers\":");
            DumpAll<QuestVisibilityToggler>(sb);
            sb.Append(",");

            sb.Append("\"questCompletionEvents\":");
            DumpAll<QuestCompletionEvent>(sb);
            sb.Append(",");

            sb.Append("\"questTriggerAreas\":");
            DumpAll<QuestTriggerArea>(sb);
            sb.Append(",");

            sb.Append("\"storyEvents\":");
            DumpAll<StoryEvent>(sb);
            sb.Append(",");

            sb.Append("\"questSaveProviders\":");
            DumpAll<QuestSaveProvider>(sb);
            sb.Append(",");

            sb.Append("\"itemSaveProviders\":");
            DumpAll<ItemSaveProvider>(sb);
            sb.Append(",");

            sb.Append("\"playerControls\":");
            DumpAll<PlayerControl>(sb, includeExtras: true);
            sb.Append(",");

            sb.Append("\"playerInteractions\":");
            DumpAll<PlayerInteraction>(sb);
            sb.Append(",");

            sb.Append("\"playerItemControllers\":");
            DumpAll<PlayerItemController>(sb);
            sb.Append(",");

            sb.Append("\"treeCuttingMinigames\":");
            DumpAll<TreeCuttingMinigame>(sb);
            sb.Append(",");

            sb.Append("\"allInteractObjects\":");
            DumpAll<InteractObject>(sb, compact: true);
            sb.Append(",");

            sb.Append("\"cuttableTrees\":");
            var trees = UnityEngine.Object.FindObjectsByType<CuttableTree>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            sb.Append("[");
            for (int i = 0; i < trees.Length; i++)
            {
                if (i > 0) sb.Append(",");
                var t = trees[i];
                var io = t.GetComponent<InteractObject>();
                string dp = t.dropPrefab != null ? AssetDatabase.GetAssetPath(t.dropPrefab) : "null";
                sb.Append("{");
                sb.Append($"\"path\":\"{Esc(GetPath(t.transform))}\",");
                sb.Append($"\"activeSelf\":{t.gameObject.activeSelf.ToString().ToLower()},");
                sb.Append($"\"activeInH\":{t.gameObject.activeInHierarchy.ToString().ToLower()},");
                sb.Append($"\"layer\":\"{Esc(LayerMask.LayerToName(t.gameObject.layer))}\",");
                sb.Append($"\"wpos\":{Vec3Json(t.transform.position)},");
                sb.Append($"\"dropPrefab\":\"{Esc(dp)}\",");
                sb.Append($"\"dropAmount\":{t.dropAmount},");
                sb.Append($"\"stagesCount\":{(t.treeStages != null ? t.treeStages.Length : 0)},");
                sb.Append($"\"cutStump\":\"{(t.cutStump != null ? Esc(t.cutStump.name) : "null")}\",");
                sb.Append($"\"requireObj\":\"{(io != null ? Esc(io.requireCompletedObjectiveId) : "")}\"");
                sb.Append("}");
            }
            sb.Append("],");

            sb.Append("\"extra\":");
            AppendExtraQuest1Details(sb);

            sb.Append("}");
            return sb.ToString();
        }

        private static void AppendExtraQuest1Details(StringBuilder sb)
        {
            sb.Append("{");

            // 1. PlayerManager children
            var pm = GameObject.Find("ALIVE ---------------------/PlayerManager");
            sb.Append("\"playerManagerChildren\":[");
            if (pm != null)
            {
                for (int i = 0; i < pm.transform.childCount; i++)
                {
                    if (i > 0) sb.Append(",");
                    var ch = pm.transform.GetChild(i);
                    var cs = ch.GetComponents<Component>();
                    var cn = new List<string>();
                    foreach (var c in cs) cn.Add(c != null ? c.GetType().Name : "MISSING");
                    sb.Append($"{{\"name\":\"{Esc(ch.name)}\",\"active\":{ch.gameObject.activeSelf.ToString().ToLower()},\"comps\":[{string.Join(",", cn.ConvertAll(x => $"\"{Esc(x)}\""))}]}}");
                }
            }
            sb.Append("],");

            // 2. ThirdPersonController armed/axe & cameras
            var tpc = UnityEngine.Object.FindFirstObjectByType<StarterAssets.ThirdPersonController>(FindObjectsInactive.Include);
            sb.Append("\"tpcArmed\":{");
            if (tpc != null)
            {
                sb.Append($"\"armedItemKeywords\":\"{Esc(tpc.ArmedItemKeywords)}\",");
                sb.Append("\"armedHandObjects\":[");
                if (tpc.ArmedHandObjects != null)
                {
                    for (int i = 0; i < tpc.ArmedHandObjects.Length; i++)
                    {
                        if (i > 0) sb.Append(",");
                        var o = tpc.ArmedHandObjects[i];
                        sb.Append(o != null ? $"\"{Esc(GetPath(o.transform))}(active:{o.activeSelf})\"" : "null");
                    }
                }
                sb.Append("],");
                var tpcSo = new SerializedObject(tpc);
                var mainCamProp = tpcSo.FindProperty("_mainCamera");
                sb.Append($"\"mainCamera\":\"{(Camera.main != null ? Esc(GetPath(Camera.main.transform)) : "null")}\"");
            }
            sb.Append("},");

            // 3. RightHand & Hips children on PlayerArmature
            var rightHand = tpc != null ? FindChildRecursive(tpc.transform, "mixamorig:RightHand") : null;
            var hips = tpc != null ? FindChildRecursive(tpc.transform, "mixamorig:Hips") : null;
            sb.Append("\"rightHandChildren\":");
            DumpImmediateChildren(sb, rightHand);
            sb.Append(",\"hipsChildren\":");
            DumpImmediateChildren(sb, hips);
            sb.Append(",");

            // 4. AxeDropPrototype details
            var axe = FindAnyByName("AxeDropPrototype");
            sb.Append("\"axeDetails\":");
            DumpDropOrBuilderDetails(sb, axe);
            sb.Append(",");

            // 5. CampfireBuilder details
            var campfire = FindAnyByName("CampfireBuilder");
            sb.Append("\"campfireDetails\":");
            DumpDropOrBuilderDetails(sb, campfire);
            sb.Append(",");

            // 6. Dialogue & Quest assets summary + Nenek/House positions
            var nenek = FindAnyByName("NPC_Nenek");
            var house = FindAnyByName("whereIsNenekHome");
            sb.Append($"\"nenekPos\":{(nenek != null ? Vec3Json(nenek.transform.position) : "null")},");
            sb.Append($"\"housePos\":{(house != null ? Vec3Json(house.transform.position) : "null")},");
            if (nenek != null && axe != null)
                sb.Append($"\"distNenekToAxe\":{Vector3.Distance(nenek.transform.position, axe.transform.position).ToString("0.##", System.Globalization.CultureInfo.InvariantCulture)},");
            if (nenek != null && campfire != null)
                sb.Append($"\"distNenekToCampfire\":{Vector3.Distance(nenek.transform.position, campfire.transform.position).ToString("0.##", System.Globalization.CultureInfo.InvariantCulture)},");

            var dlgTrigger = nenek != null ? nenek.GetComponent<NPCDialogueTrigger>() : null;
            sb.Append("\"nenekDialogueNodes\":[");
            if (dlgTrigger != null && dlgTrigger.dialogue != null)
            {
                var dSo = new SerializedObject(dlgTrigger.dialogue);
                var nodesProp = dSo.FindProperty("nodes");
                if (nodesProp != null && nodesProp.isArray)
                {
                    for (int i = 0; i < nodesProp.arraySize; i++)
                    {
                        if (i > 0) sb.Append(",");
                        var n = nodesProp.GetArrayElementAtIndex(i);
                        string spk = n.FindPropertyRelative("speakerName")?.stringValue ?? "";
                        string txt = n.FindPropertyRelative("dialogueText")?.stringValue ?? "";
                        var chProp = n.FindPropertyRelative("choices");
                        int chCount = (chProp != null && chProp.isArray) ? chProp.arraySize : 0;
                        sb.Append($"{{\"idx\":{i},\"speaker\":\"{Esc(spk)}\",\"choices\":{chCount},\"text\":\"{Esc(txt)}\"}}");
                    }
                }
            }
            sb.Append("]");

            sb.Append("}");
        }

        private static GameObject FindAnyByName(string exactName)
        {
            var all = UnityEngine.Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            foreach (var t in all)
            {
                if (t.name == exactName) return t.gameObject;
            }
            return null;
        }

        private static Transform FindChildRecursive(Transform root, string exactName)
        {
            if (root == null) return null;
            if (root.name == exactName) return root;
            for (int i = 0; i < root.childCount; i++)
            {
                var r = FindChildRecursive(root.GetChild(i), exactName);
                if (r != null) return r;
            }
            return null;
        }

        private static void DumpImmediateChildren(StringBuilder sb, Transform parent)
        {
            sb.Append("[");
            if (parent != null)
            {
                for (int i = 0; i < parent.childCount; i++)
                {
                    if (i > 0) sb.Append(",");
                    var ch = parent.GetChild(i);
                    var cs = ch.GetComponents<Component>();
                    var cn = new List<string>();
                    foreach (var c in cs) cn.Add(c != null ? c.GetType().Name : "MISSING");
                    var mf = ch.GetComponentInChildren<MeshFilter>(true);
                    string mesh = (mf != null && mf.sharedMesh != null) ? mf.sharedMesh.name : "";
                    sb.Append($"{{\"idx\":{i},\"name\":\"{Esc(ch.name)}\",\"active\":{ch.gameObject.activeSelf.ToString().ToLower()},\"lpos\":{Vec3Json(ch.localPosition)},\"lscale\":{Vec3Json(ch.localScale)},\"mesh\":\"{Esc(mesh)}\",\"comps\":[{string.Join(",", cn.ConvertAll(x => $"\"{Esc(x)}\""))}]}}");
                }
            }
            sb.Append("]");
        }

        private static void DumpDropOrBuilderDetails(StringBuilder sb, GameObject go)
        {
            if (go == null) { sb.Append("null"); return; }
            sb.Append("{");
            sb.Append($"\"path\":\"{Esc(GetPath(go.transform))}\",");
            sb.Append($"\"active\":{go.activeSelf.ToString().ToLower()},");
            sb.Append($"\"layer\":\"{Esc(LayerMask.LayerToName(go.layer))}({go.layer})\",");
            sb.Append($"\"wpos\":{Vec3Json(go.transform.position)},");
            sb.Append($"\"scale\":{Vec3Json(go.transform.localScale)},");

            if (Physics.Raycast(go.transform.position + Vector3.up * 3f, Vector3.down, out RaycastHit hit, 20f, 1 << 11))
                sb.Append($"\"groundHitY\":{hit.point.y.ToString("0.###", System.Globalization.CultureInfo.InvariantCulture)},\"groundObj\":\"{Esc(hit.collider.name)}\",");
            else
                sb.Append("\"groundHitY\":null,");

            sb.Append("\"boxColliders\":[");
            var bcs = go.GetComponents<BoxCollider>();
            for (int i = 0; i < bcs.Length; i++)
            {
                if (i > 0) sb.Append(",");
                var bSo = new SerializedObject(bcs[i]);
                bool trig = bSo.FindProperty("m_IsTrigger")?.boolValue ?? false;
                Vector3 ctr = bSo.FindProperty("m_Center")?.vector3Value ?? Vector3.zero;
                Vector3 sz = bSo.FindProperty("m_Size")?.vector3Value ?? Vector3.zero;
                sb.Append($"{{\"enabled\":{bcs[i].enabled.ToString().ToLower()},\"isTrigger\":{trig.ToString().ToLower()},\"center\":{Vec3Json(ctr)},\"size\":{Vec3Json(sz)}}}");
            }
            sb.Append("],");

            sb.Append("\"children\":[");
            for (int i = 0; i < go.transform.childCount; i++)
            {
                if (i > 0) sb.Append(",");
                var ch = go.transform.GetChild(i);
                var mf = ch.GetComponent<MeshFilter>();
                string mesh = (mf != null && mf.sharedMesh != null) ? mf.sharedMesh.name : "";
                var mr = ch.GetComponent<MeshRenderer>();
                var mats = new List<string>();
                if (mr != null && mr.sharedMaterials != null)
                    foreach (var m in mr.sharedMaterials) mats.Add(m != null ? m.name : "null");
                bool hasPs = ch.GetComponentInChildren<ParticleSystem>(true) != null;
                bool hasLight = ch.GetComponentInChildren<Light>(true) != null;
                sb.Append($"{{\"name\":\"{Esc(ch.name)}\",\"active\":{ch.gameObject.activeSelf.ToString().ToLower()},\"subChildren\":{ch.childCount},\"wpos\":{Vec3Json(ch.position)},\"mesh\":\"{Esc(mesh)}\",\"mats\":[{string.Join(",", mats.ConvertAll(x => $"\"{Esc(x)}\""))}],\"hasPS\":{hasPs.ToString().ToLower()},\"hasLight\":{hasLight.ToString().ToLower()}}}");
            }
            sb.Append("]");

            sb.Append("}");
        }

        private static void DumpAll<T>(StringBuilder sb, bool includeExtras = false, bool compact = false) where T : Component
        {
            var items = UnityEngine.Object.FindObjectsByType<T>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            sb.Append("[");
            for (int i = 0; i < items.Length; i++)
            {
                if (i > 0) sb.Append(",");
                DumpComponent(sb, items[i], includeExtras, compact);
            }
            sb.Append("]");
        }

        private static void DumpComponent(StringBuilder sb, Component comp, bool includeExtras, bool compact)
        {
            var go = comp.gameObject;
            sb.Append("{");
            sb.Append($"\"path\":\"{Esc(GetPath(comp.transform))}\",");
            sb.Append($"\"activeSelf\":{go.activeSelf.ToString().ToLower()},");
            sb.Append($"\"activeInH\":{go.activeInHierarchy.ToString().ToLower()},");
            sb.Append($"\"layer\":\"{Esc(LayerMask.LayerToName(go.layer))}({go.layer})\",");
            sb.Append($"\"tag\":\"{Esc(go.tag)}\",");
            sb.Append($"\"wpos\":{Vec3Json(comp.transform.position)},");

            if (comp is Behaviour beh)
            {
                sb.Append($"\"enabled\":{beh.enabled.ToString().ToLower()},");
            }

            if (!compact)
            {
                sb.Append("\"fields\":{");
                var so = new SerializedObject(comp);
                var it = so.GetIterator();
                bool enterChildren = true;
                bool first = true;
                while (it.NextVisible(enterChildren))
                {
                    enterChildren = false;
                    if (it.name == "m_Script") continue;
                    if (!first) sb.Append(",");
                    first = false;
                    sb.Append($"\"{Esc(it.name)}\":");
                    AppendSerializedProperty(sb, it);
                }
                sb.Append("}");
            }
            else
            {
                if (comp is InteractObject io)
                {
                    sb.Append($"\"text\":\"{Esc(io.interactionText)}\",");
                    sb.Append($"\"useAreaTrigger\":{io.useAreaTrigger.ToString().ToLower()},");
                    sb.Append($"\"objectiveId\":\"{Esc(io.objectiveId)}\",");
                    sb.Append($"\"questAmount\":{io.questAmount},");
                    sb.Append($"\"requireObj\":\"{Esc(io.requireCompletedObjectiveId)}\",");
                    sb.Append($"\"useMinigame\":{io.useMinigame.ToString().ToLower()},");
                    var so = new SerializedObject(io);
                    sb.Append("\"onInteract\":");
                    AppendUnityEvent(sb, so.FindProperty("onInteract"));
                }
            }

            if (includeExtras)
            {
                var comps = go.GetComponents<Component>();
                var cnames = new List<string>();
                foreach (var c in comps)
                {
                    cnames.Add(c != null ? c.GetType().Name : "MISSING_SCRIPT");
                }
                sb.Append($",\"components\":[{string.Join(",", cnames.ConvertAll(x => $"\"{Esc(x)}\""))}]");

                var cols = go.GetComponents<Collider>();
                if (cols != null && cols.Length > 0)
                {
                    sb.Append(",\"colliders\":[");
                    for (int c = 0; c < cols.Length; c++)
                    {
                        if (c > 0) sb.Append(",");
                        var col = cols[c];
                        sb.Append($"{{\"type\":\"{Esc(col.GetType().Name)}\",\"enabled\":{col.enabled.ToString().ToLower()},\"isTrigger\":{col.isTrigger.ToString().ToLower()},\"boundsCenter\":{Vec3Json(col.bounds.center)},\"boundsSize\":{Vec3Json(col.bounds.size)}}}");
                    }
                    sb.Append("]");
                }

                var sibIo = go.GetComponent<InteractObject>();
                if (sibIo != null && !(comp is InteractObject))
                {
                    sb.Append(",\"siblingInteract\":");
                    DumpComponent(sb, sibIo, includeExtras: false, compact: true);
                }
            }

            sb.Append("}");
        }

        private static void AppendSerializedProperty(StringBuilder sb, SerializedProperty prop)
        {
            if (prop == null) { sb.Append("null"); return; }

            // UnityEvent special handling
            if (prop.FindPropertyRelative("m_PersistentCalls.m_Calls") != null)
            {
                AppendUnityEvent(sb, prop);
                return;
            }

            if (prop.isArray && prop.propertyType != SerializedPropertyType.String)
            {
                sb.Append("[");
                for (int i = 0; i < prop.arraySize; i++)
                {
                    if (i > 0) sb.Append(",");
                    AppendSerializedProperty(sb, prop.GetArrayElementAtIndex(i));
                }
                sb.Append("]");
                return;
            }

            switch (prop.propertyType)
            {
                case SerializedPropertyType.Integer:
                    sb.Append(prop.intValue);
                    break;
                case SerializedPropertyType.Boolean:
                    sb.Append(prop.boolValue.ToString().ToLower());
                    break;
                case SerializedPropertyType.Float:
                    sb.Append(prop.floatValue.ToString("0.###", System.Globalization.CultureInfo.InvariantCulture));
                    break;
                case SerializedPropertyType.String:
                    sb.Append($"\"{Esc(prop.stringValue)}\"");
                    break;
                case SerializedPropertyType.Enum:
                    if (prop.enumDisplayNames != null && prop.enumValueIndex >= 0 && prop.enumValueIndex < prop.enumDisplayNames.Length)
                        sb.Append($"\"{Esc(prop.enumDisplayNames[prop.enumValueIndex])}\"");
                    else
                        sb.Append(prop.intValue);
                    break;
                case SerializedPropertyType.LayerMask:
                    sb.Append(prop.intValue);
                    break;
                case SerializedPropertyType.Vector2:
                    sb.Append($"[{prop.vector2Value.x:0.###},{prop.vector2Value.y:0.###}]");
                    break;
                case SerializedPropertyType.Vector3:
                    sb.Append(Vec3Json(prop.vector3Value));
                    break;
                case SerializedPropertyType.ObjectReference:
                    var obj = prop.objectReferenceValue;
                    if (obj == null)
                    {
                        sb.Append("null");
                    }
                    else
                    {
                        string assetPath = AssetDatabase.GetAssetPath(obj);
                        string desc = obj.name;
                        if (obj is Component oc)
                            desc = $"{GetPath(oc.transform)} ({oc.GetType().Name})";
                        else if (obj is GameObject ogo)
                            desc = !string.IsNullOrEmpty(assetPath) ? $"{ogo.name} [{assetPath}]" : $"{GetPath(ogo.transform)} (GO,active:{ogo.activeSelf})";
                        else if (!string.IsNullOrEmpty(assetPath))
                            desc = $"{obj.name} ({obj.GetType().Name}) [{assetPath}]";
                        sb.Append($"\"{Esc(desc)}\"");
                    }
                    break;
                case SerializedPropertyType.Generic:
                    sb.Append("{");
                    var copy = prop.Copy();
                    var end = copy.GetEndProperty();
                    bool first = true;
                    if (copy.NextVisible(true))
                    {
                        while (!SerializedProperty.EqualContents(copy, end))
                        {
                            if (!first) sb.Append(",");
                            first = false;
                            sb.Append($"\"{Esc(copy.name)}\":");
                            AppendSerializedProperty(sb, copy);
                            if (!copy.NextVisible(false)) break;
                        }
                    }
                    sb.Append("}");
                    break;
                default:
                    sb.Append($"\"{Esc(prop.propertyType.ToString())}\"");
                    break;
            }
        }

        private static void AppendUnityEvent(StringBuilder sb, SerializedProperty evtProp)
        {
            if (evtProp == null) { sb.Append("[]"); return; }
            var calls = evtProp.FindPropertyRelative("m_PersistentCalls.m_Calls");
            if (calls == null || !calls.isArray) { sb.Append("[]"); return; }

            sb.Append("[");
            for (int i = 0; i < calls.arraySize; i++)
            {
                if (i > 0) sb.Append(",");
                var c = calls.GetArrayElementAtIndex(i);
                var target = c.FindPropertyRelative("m_Target")?.objectReferenceValue;
                string method = c.FindPropertyRelative("m_MethodName")?.stringValue ?? "";
                int mode = c.FindPropertyRelative("m_Mode")?.intValue ?? 0;
                var args = c.FindPropertyRelative("m_Arguments");
                string argStr = "";
                if (args != null)
                {
                    if (mode == 2) argStr = args.FindPropertyRelative("m_ObjectArgument")?.objectReferenceValue?.name ?? "null";
                    else if (mode == 3) argStr = args.FindPropertyRelative("m_IntArgument")?.intValue.ToString();
                    else if (mode == 4) argStr = args.FindPropertyRelative("m_FloatArgument")?.floatValue.ToString();
                    else if (mode == 5) argStr = args.FindPropertyRelative("m_StringArgument")?.stringValue;
                    else if (mode == 6) argStr = args.FindPropertyRelative("m_BoolArgument")?.boolValue.ToString();
                }
                string targetDesc = "null";
                if (target != null)
                {
                    if (target is Component tc) targetDesc = $"{GetPath(tc.transform)}.{tc.GetType().Name}";
                    else if (target is GameObject tgo) targetDesc = $"{GetPath(tgo.transform)}";
                    else targetDesc = $"{target.name}({target.GetType().Name})";
                }
                sb.Append($"\"{Esc($"{targetDesc}.{method}({argStr})")}\"");
            }
            sb.Append("]");
        }

        private static string Vec3Json(Vector3 v)
        {
            return $"[{v.x.ToString("0.###", System.Globalization.CultureInfo.InvariantCulture)},{v.y.ToString("0.###", System.Globalization.CultureInfo.InvariantCulture)},{v.z.ToString("0.###", System.Globalization.CultureInfo.InvariantCulture)}]";
        }

        private static string GetPath(Transform t)
        {
            if (t == null) return "";
            var stack = new Stack<string>();
            while (t != null)
            {
                stack.Push(t.name);
                t = t.parent;
            }
            return string.Join("/", stack);
        }

        private static string Esc(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            return s.Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\n", "\\n").Replace("\r", "\\r");
        }

        [MenuItem("Wirabaya/Quests/Setup Alur 1 Quest 1")]
        public static void MenuSetupQuest1()
        {
            Debug.Log("[Quest1WiringTool] " + ApplyQuest1Setup());
        }

        public static string ApplyQuest1Setup()
        {
            var scene = SceneManager.GetActiveScene();
            if (!scene.IsValid())
                return "{\"error\":\"Scene aktif tidak valid\"}";

            var actions = new List<string>();
            int undoGroup = Undo.GetCurrentGroup();
            Undo.SetCurrentGroupName("Setup Alur 1 Quest 1");

            // 1. PlayerArmature: clean duplicate kapaks (1), wire PlayerControl & PlayerInteraction
            var tpc = UnityEngine.Object.FindFirstObjectByType<StarterAssets.ThirdPersonController>(FindObjectsInactive.Include);
            GameObject chosenKapak = null;
            if (tpc != null)
            {
                var rightHand = FindChildRecursive(tpc.transform, "mixamorig:RightHand");
                if (rightHand != null)
                {
                    var kapakList = new List<Transform>();
                    for (int i = 0; i < rightHand.childCount; i++)
                    {
                        var ch = rightHand.GetChild(i);
                        if (ch.name.StartsWith("kapaks", StringComparison.OrdinalIgnoreCase))
                        {
                            kapakList.Add(ch);
                        }
                    }

                    if (kapakList.Count > 0)
                    {
                        // Pilih yang pas di telapak tangan (x dekat 0.036, bukan yg -0.284 melayang)
                        Transform best = kapakList[kapakList.Count - 1];
                        foreach (var k in kapakList)
                        {
                            if (Mathf.Abs(k.localPosition.x) < 0.15f)
                            {
                                best = k;
                                break;
                            }
                        }

                        chosenKapak = best.gameObject;
                        foreach (var k in kapakList)
                        {
                            if (k != best)
                            {
                                Undo.DestroyObjectImmediate(k.gameObject);
                                actions.Add($"Removed duplicate '{k.name}' at {k.localPosition}");
                            }
                        }

                        if (chosenKapak.activeSelf)
                        {
                            Undo.RecordObject(chosenKapak, "Disable initial kapak");
                            chosenKapak.SetActive(false);
                        }
                        actions.Add($"Kept single '{chosenKapak.name}' active=false (lpos={chosenKapak.transform.localPosition})");
                    }
                }

                var pc = tpc.GetComponent<PlayerControl>();
                if (pc != null && chosenKapak != null)
                {
                    var pcSo = new SerializedObject(pc);
                    pcSo.Update();
                    pcSo.FindProperty("swordInHand").objectReferenceValue = chosenKapak;
                    pcSo.FindProperty("swordInSheath").objectReferenceValue = null;
                    pcSo.FindProperty("hasSwordEquipped").boolValue = false;
                    pcSo.FindProperty("isSwordSheathed").boolValue = false;
                    pcSo.ApplyModifiedProperties();
                    actions.Add("PlayerControl wired: swordInHand=kapaks (1), swordInSheath=null, unlocked=false");
                }

                var pi = tpc.GetComponent<PlayerInteraction>();
                if (pi != null && pi.playerCamera == null)
                {
                    Camera mainCam = Camera.main;
                    if (mainCam == null)
                    {
                        var mcGo = FindAnyByName("MainCamera");
                        if (mcGo != null) mainCam = mcGo.GetComponent<Camera>();
                    }
                    if (mainCam != null)
                    {
                        Undo.RecordObject(pi, "Assign PlayerInteraction Camera");
                        pi.playerCamera = mainCam;
                        EditorUtility.SetDirty(pi);
                        actions.Add($"PlayerInteraction.playerCamera -> {mainCam.name}");
                    }
                }
            }

            // 2. NPC_Nenek: wire DialogueCam + MainChoiceCam, move obj_BicaraNenek1 to completeObjectiveIdOnEnd
            var nenek = FindAnyByName("NPC_Nenek");
            if (nenek != null)
            {
                var dlg = nenek.GetComponent<NPCDialogueTrigger>();
                if (dlg != null)
                {
                    Undo.RecordObject(dlg, "Wire NPC_Nenek Dialogue");
                    if (tpc != null)
                    {
                        var dCam = FindChildRecursive(tpc.transform, "DialogueCam")?.GetComponent<CinemachineVirtualCameraBase>();
                        var cCam = FindChildRecursive(tpc.transform, "MainChoiceCam")?.GetComponent<CinemachineVirtualCameraBase>();
                        if (dCam != null) dlg.playerCamera = dCam;
                        if (cCam != null) dlg.choiceCamera = cCam;
                    }
                    dlg.completeObjectiveIdOnEnd = "obj_BicaraNenek1";
                    EditorUtility.SetDirty(dlg);
                    actions.Add($"NPC_Nenek NPCDialogueTrigger: playerCam={dlg.playerCamera?.name}, choiceCam={dlg.choiceCamera?.name}, completeObjectiveIdOnEnd=obj_BicaraNenek1");
                }

                var nenekIo = nenek.GetComponent<InteractObject>();
                if (nenekIo != null && !string.IsNullOrEmpty(nenekIo.objectiveId))
                {
                    Undo.RecordObject(nenekIo, "Clear NPC_Nenek InteractObject objectiveId");
                    nenekIo.objectiveId = "";
                    EditorUtility.SetDirty(nenekIo);
                    actions.Add("NPC_Nenek InteractObject.objectiveId cleared (completed at dialogue end)");
                }
            }

            // 3. AxeDropPrototype: ensure inactive at start
            var axe = FindAnyByName("AxeDropPrototype");
            if (axe != null && axe.activeSelf)
            {
                Undo.RecordObject(axe, "Disable AxeDropPrototype initially");
                axe.SetActive(false);
                actions.Add("AxeDropPrototype set active=false");
            }

            // 4. CampfireBuilder: trim to 5 logs, recenter root/BoxCollider onto visual logs, enable consumption & per-piece quest progress
            var campfireGo = FindAnyByName("CampfireBuilder");
            if (campfireGo != null)
            {
                var cb = campfireGo.GetComponent<CampfireBlueprint>();
                if (cb != null)
                {
                    Undo.RecordObject(cb, "Configure CampfireBlueprint 5 pieces");

                    // Compute world center of first 5 hologram pieces before trimming/recentering
                    Vector3 sum = Vector3.zero;
                    int cnt = 0;
                    if (cb.hologramPieces != null)
                    {
                        int limit = Mathf.Min(5, cb.hologramPieces.Length);
                        for (int i = 0; i < limit; i++)
                        {
                            if (cb.hologramPieces[i] == null) continue;
                            var mr = cb.hologramPieces[i].GetComponent<Renderer>();
                            sum += mr != null ? mr.bounds.center : cb.hologramPieces[i].transform.position;
                            cnt++;
                        }
                    }

                    if (cnt > 0)
                    {
                        Vector3 visualCenter = sum / cnt;
                        if (Physics.Raycast(visualCenter + Vector3.up * 4f, Vector3.down, out RaycastHit groundHit, 20f, 1 << 11))
                        {
                            visualCenter.y = groundHit.point.y;
                        }
                        else
                        {
                            visualCenter.y = campfireGo.transform.position.y;
                        }

                        if (Vector2.Distance(new Vector2(campfireGo.transform.position.x, campfireGo.transform.position.z), new Vector2(visualCenter.x, visualCenter.z)) > 0.25f)
                        {
                            // Preserve exact world positions & rotations of all direct children
                            int chCount = campfireGo.transform.childCount;
                            var savedWorldPos = new Vector3[chCount];
                            var savedWorldRot = new Quaternion[chCount];
                            var childTransforms = new Transform[chCount];
                            for (int i = 0; i < chCount; i++)
                            {
                                childTransforms[i] = campfireGo.transform.GetChild(i);
                                savedWorldPos[i] = childTransforms[i].position;
                                savedWorldRot[i] = childTransforms[i].rotation;
                                Undo.RecordObject(childTransforms[i], "Preserve Campfire Child Transform");
                            }

                            Undo.RecordObject(campfireGo.transform, "Recenter CampfireBuilder to Visuals");
                            campfireGo.transform.position = visualCenter;

                            for (int i = 0; i < chCount; i++)
                            {
                                childTransforms[i].position = savedWorldPos[i];
                                childTransforms[i].rotation = savedWorldRot[i];
                            }

                            actions.Add($"Recentered CampfireBuilder root to {visualCenter} while preserving {chCount} children");
                        }
                    }

                    // Trim hologramPieces & woodPieces from 8 to 5 matching targetAmount = 5
                    if (cb.hologramPieces != null && cb.hologramPieces.Length > 5)
                    {
                        for (int i = 5; i < cb.hologramPieces.Length; i++)
                        {
                            if (cb.hologramPieces[i] != null)
                            {
                                Undo.RecordObject(cb.hologramPieces[i], "Disable extra hologram piece");
                                cb.hologramPieces[i].SetActive(false);
                            }
                        }
                        Array.Resize(ref cb.hologramPieces, 5);
                    }
                    if (cb.woodPieces != null && cb.woodPieces.Length > 5)
                    {
                        for (int i = 5; i < cb.woodPieces.Length; i++)
                        {
                            if (cb.woodPieces[i] != null)
                            {
                                Undo.RecordObject(cb.woodPieces[i], "Disable extra wood piece");
                                cb.woodPieces[i].SetActive(false);
                            }
                        }
                        Array.Resize(ref cb.woodPieces, 5);
                    }

                    cb.requireObjectiveId = "obj_KumpulKayu";
                    cb.completeObjectiveId = "obj_BuatCampfire";
                    cb.progressPerPiece = true;
                    cb.requireAndConsumeHeldWood = true;
                    cb.requiredWoodKeyword = "kayu";
                    EditorUtility.SetDirty(cb);
                    actions.Add("CampfireBlueprint set to 5 pieces, progressPerPiece=true, requireAndConsumeHeldWood=true");
                }

                var boxCol = campfireGo.GetComponent<BoxCollider>();
                if (boxCol != null)
                {
                    Undo.RecordObject(boxCol, "Center CampfireBuilder BoxCollider");
                    boxCol.isTrigger = false;
                    boxCol.center = new Vector3(0f, 0.12f, 0f);
                    boxCol.size = new Vector3(0.45f, 0.35f, 0.45f);
                    EditorUtility.SetDirty(boxCol);
                    actions.Add("CampfireBuilder BoxCollider centered at local (0,0.12,0) size (0.45,0.35,0.45) [world ~2.25x1.75x2.25]");
                }

                var cfIo = campfireGo.GetComponent<InteractObject>();
                if (cfIo != null)
                {
                    Undo.RecordObject(cfIo, "Update CampfireBuilder InteractObject");
                    cfIo.objectiveId = "";
                    cfIo.requireCompletedObjectiveId = "obj_KumpulKayu";
                    EditorUtility.SetDirty(cfIo);
                    actions.Add("CampfireBuilder InteractObject: objectiveId='', requireCompletedObjectiveId='obj_KumpulKayu'");
                }
            }

            Undo.CollapseUndoOperations(undoGroup);
            EditorSceneManager.MarkSceneDirty(scene);

            var sb = new StringBuilder();
            sb.Append("{\"status\":\"ok\",");
            sb.Append($"\"scene\":\"{Esc(scene.name)}\",");
            sb.Append("\"actions\":[");
            for (int i = 0; i < actions.Count; i++)
            {
                if (i > 0) sb.Append(",");
                sb.Append($"\"{Esc(actions[i])}\"");
            }
            sb.Append("]}");
            return sb.ToString();
        }

        public static string InspectDoorAndHouse()
        {
            var sb = new StringBuilder();
            var scene = SceneManager.GetActiveScene();
            sb.Append("{");
            sb.Append($"\"scene\":\"{Esc(scene.name)}\",");

            var house = FindAnyByName("whereIsNenekHome");
            sb.Append("\"houseParts\":[");
            if (house != null)
            {
                bool first = true;
                for (int i = 0; i < house.transform.childCount; i++)
                {
                    var ch = house.transform.GetChild(i);
                    string n = ch.name.ToLowerInvariant();
                    if (!(n.Contains("door") || n.Contains("floor") || n.Contains("wall") || n.Contains("pillar") || n.Contains("bed")))
                        continue;

                    if (!first) sb.Append(",");
                    first = false;
                    var mf = ch.GetComponent<MeshFilter>();
                    var mr = ch.GetComponent<MeshRenderer>();
                    string meshB = (mf != null && mf.sharedMesh != null)
                        ? $"center:{Vec3Json(mf.sharedMesh.bounds.center)},size:{Vec3Json(mf.sharedMesh.bounds.size)}"
                        : "null";
                    string wrldB = mr != null
                        ? $"center:{Vec3Json(mr.bounds.center)},size:{Vec3Json(mr.bounds.size)}"
                        : "null";
                    var cols = ch.GetComponents<Collider>();
                    var colList = new List<string>();
                    foreach (var c in cols)
                        colList.Add($"{{\"type\":\"{Esc(c.GetType().Name)}\",\"enabled\":{c.enabled.ToString().ToLower()},\"trig\":{c.isTrigger.ToString().ToLower()},\"bCenter\":{Vec3Json(c.bounds.center)},\"bSize\":{Vec3Json(c.bounds.size)}}}");

                    sb.Append("{");
                    sb.Append($"\"name\":\"{Esc(ch.name)}\",\"active\":{ch.gameObject.activeSelf.ToString().ToLower()},\"layer\":\"{Esc(LayerMask.LayerToName(ch.gameObject.layer))}({ch.gameObject.layer})\",");
                    sb.Append($"\"wpos\":{Vec3Json(ch.position)},\"lpos\":{Vec3Json(ch.localPosition)},\"leuler\":{Vec3Json(ch.localEulerAngles)},");
                    sb.Append($"\"fwd\":{Vec3Json(ch.forward)},\"right\":{Vec3Json(ch.right)},");
                    sb.Append($"\"meshBounds\":\"{Esc(meshB)}\",\"worldBounds\":\"{Esc(wrldB)}\",");
                    sb.Append($"\"colliders\":[{string.Join(",", colList)}]");
                    sb.Append("}");
                }
            }
            sb.Append("],");

            // Probes around active door.001
            Transform activeDoor = null;
            if (house != null)
            {
                for (int i = 0; i < house.transform.childCount; i++)
                {
                    var ch = house.transform.GetChild(i);
                    if (ch.name == "door.001" && ch.gameObject.activeSelf)
                    {
                        activeDoor = ch;
                        break;
                    }
                }
            }

            sb.Append("\"doorProbes\":{");
            if (activeDoor != null)
            {
                var mr = activeDoor.GetComponent<MeshRenderer>();
                Vector3 center = mr != null ? mr.bounds.center : activeDoor.position;
                sb.Append($"\"doorWorldCenter\":{Vec3Json(center)},");
                // Probe forward, -forward, right, -right for floor heights & obstacle hits
                var probeDirs = new (string label, Vector3 dir)[] {
                    ("fwd1_5", activeDoor.forward * 1.5f),
                    ("fwd3_0", activeDoor.forward * 3.0f),
                    ("back1_5", -activeDoor.forward * 1.5f),
                    ("back3_0", -activeDoor.forward * 3.0f),
                    ("right1_5", activeDoor.right * 1.5f),
                    ("left1_5", -activeDoor.right * 1.5f)
                };
                sb.Append("\"probes\":[");
                for (int p = 0; p < probeDirs.Length; p++)
                {
                    if (p > 0) sb.Append(",");
                    var pd = probeDirs[p];
                    Vector3 pt = center + pd.dir;
                    bool gHit = Physics.Raycast(new Vector3(pt.x, center.y + 2f, pt.z), Vector3.down, out RaycastHit gh, 10f);
                    bool hHit = Physics.Raycast(center, pd.dir.normalized, out RaycastHit hh, pd.dir.magnitude);
                    sb.Append($"{{\"dir\":\"{pd.label}\",\"pt\":{Vec3Json(pt)},\"downHit\":{gHit.ToString().ToLower()},\"downY\":{(gHit ? gh.point.y.ToString("0.###", System.Globalization.CultureInfo.InvariantCulture) : "null")},\"downObj\":\"{(gHit ? Esc(gh.collider.name) : "")}\",\"horizHit\":{hHit.ToString().ToLower()},\"horizObj\":\"{(hHit ? Esc(hh.collider.name) : "")}\"}}");
                }
                sb.Append("]");
            }
            sb.Append("},");

            // Skills & Inputs check on PlayerArmature
            var snap = UnityEngine.Object.FindFirstObjectByType<SnapTrapSkill>(FindObjectsInactive.Include);
            var skillMgr = UnityEngine.Object.FindFirstObjectByType<SkillManager>(FindObjectsInactive.Include);
            sb.Append("\"skills\":{");
            if (snap != null)
                sb.Append($"\"snapTrapEnabled\":{snap.enabled.ToString().ToLower()},\"snapKey\":\"{snap.skillKey}\",");
            if (skillMgr != null)
                sb.Append($"\"skillManagerEnabled\":{skillMgr.enabled.ToString().ToLower()},\"canUseSkills\":{skillMgr.canUseSkills.ToString().ToLower()},\"skillCount\":{(skillMgr.skills != null ? skillMgr.skills.Count : 0)}");
            sb.Append("},");

            // UI Font & Canvas NonDialogue inspection
            var questUI = UnityEngine.Object.FindFirstObjectByType<QuestUI>(FindObjectsInactive.Include);
            string fontName = (questUI != null && questUI.titleText != null && questUI.titleText.font != null) ? AssetDatabase.GetAssetPath(questUI.titleText.font) : "";
            var nonDlg = FindAnyByName("NonDialogue");
            sb.Append($"\"questTitleFont\":\"{Esc(fontName)}\",");
            sb.Append($"\"nonDialogueFound\":{(nonDlg != null).ToString().ToLower()},");
            var axeDrop = FindAnyByName("AxeDropPrototype");
            sb.Append("\"axeDropDetails\":");
            DumpDropOrBuilderDetails(sb, axeDrop);

            sb.Append("}");
            return sb.ToString();
        }

        public static string InspectCamerasAndNenek()
        {
            var sb = new StringBuilder();
            sb.Append("{");
            var scene = SceneManager.GetActiveScene();
            sb.Append($"\"scene\":\"{Esc(scene.name)}\",");

            var brain = UnityEngine.Object.FindFirstObjectByType<CinemachineBrain>(FindObjectsInactive.Include);
            if (brain != null)
            {
                sb.Append($"\"brain\":{{\"blendStyle\":\"{brain.m_DefaultBlend.m_Style}\",\"blendTime\":{brain.m_DefaultBlend.m_Time.ToString("0.###", System.Globalization.CultureInfo.InvariantCulture)}}},");
            }
            else
            {
                sb.Append("\"brain\":null,");
            }

            var vcams = UnityEngine.Object.FindObjectsByType<CinemachineVirtualCameraBase>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            sb.Append("\"vcams\":[");
            for (int i = 0; i < vcams.Length; i++)
            {
                if (i > 0) sb.Append(",");
                var v = vcams[i];
                sb.Append($"{{\"path\":\"{Esc(GetPath(v.transform))}\",\"activeSelf\":{v.gameObject.activeSelf.ToString().ToLower()},\"activeInH\":{v.gameObject.activeInHierarchy.ToString().ToLower()},\"enabled\":{v.enabled.ToString().ToLower()},\"priority\":{v.Priority},\"wpos\":{Vec3Json(v.transform.position)},\"fwd\":{Vec3Json(v.transform.forward)},\"follow\":\"{(v.Follow != null ? Esc(v.Follow.name) : "null")}\",\"lookAt\":\"{(v.LookAt != null ? Esc(v.LookAt.name) : "null")}\"}}");
            }
            sb.Append("],");

            var pcc = UnityEngine.Object.FindFirstObjectByType<Unity.FantasyKingdom.PlayerCameraController>(FindObjectsInactive.Include);
            sb.Append($"\"playerCamCtrl\":{(pcc != null ? $"{{\"path\":\"{Esc(GetPath(pcc.transform))}\",\"vcamRef\":\"{(pcc.virtualCamera != null ? Esc(GetPath(pcc.virtualCamera.transform)) : "null")}\"}}" : "null")},");

            var cwd = UnityEngine.Object.FindFirstObjectByType<ChoiceWallDetector>(FindObjectsInactive.Include);
            if (cwd != null)
            {
                sb.Append($"\"choiceWallDetector\":{{\"path\":\"{Esc(GetPath(cwd.transform))}\",\"activeInH\":{cwd.gameObject.activeInHierarchy.ToString().ToLower()},\"obstacleMask\":{cwd.obstacleLayer.value},\"frontCam\":\"{(cwd.frontCamera != null ? Esc(cwd.frontCamera.name) : "null")}\",\"playerTf\":\"{(cwd.playerTransform != null ? Esc(cwd.playerTransform.name) : "null")}\",\"mainCanvas\":\"{(cwd.mainCanvas != null ? Esc(GetPath(cwd.mainCanvas.transform)) : "null")}\",\"frontCanvas\":\"{(cwd.frontCanvas != null ? Esc(GetPath(cwd.frontCanvas.transform)) : "null")}\"}},");
            }
            else
            {
                sb.Append("\"choiceWallDetector\":null,");
            }

            // Cek raycast & obstacle di sekitar NPC_Nenek dan IntroDoorCamera
            var nenek = FindAnyByName("NPC_Nenek");
            var houseRootForInspect = FindAnyByName("whereIsNenekHome");
            var blockerInspect = houseRootForInspect != null ? houseRootForInspect.transform.Find("NenekRoomBlocker") : null;
            sb.Append("\"nenekCheck\":{");
            sb.Append($"\"blockerExists\":{(blockerInspect != null).ToString().ToLower()},\"blockerActive\":{(blockerInspect != null && blockerInspect.gameObject.activeInHierarchy).ToString().ToLower()},");
            if (nenek != null)
            {
                Vector3 nPos = nenek.transform.position;
                Vector3 nHead = nPos + Vector3.up * 1.45f;
                var nIoInspect = nenek.GetComponent<InteractObject>();
                var nDlgInspect = nenek.GetComponent<NPCDialogueTrigger>();
                bool hasTrigCol = false;
                foreach (var c in nenek.GetComponents<Collider>())
                {
                    if (c.isTrigger && c.enabled) { hasTrigCol = true; break; }
                }
                sb.Append($"\"interactEnabled\":{(nIoInspect != null && nIoInspect.enabled).ToString().ToLower()},\"requireObj\":\"{(nIoInspect != null ? Esc(nIoInspect.requireCompletedObjectiveId) : "")}\",\"triggerColEnabled\":{hasTrigCol.ToString().ToLower()},\"dialogueAsset\":\"{(nDlgInspect != null && nDlgInspect.dialogue != null ? Esc(nDlgInspect.dialogue.name) : "null")}\",\"stageOverrideCount\":{(nDlgInspect != null && nDlgInspect.stageOverrides != null ? nDlgInspect.stageOverrides.Length : 0)},");
                var nCamTr = FindChildRecursive(nenek.transform, "NpcDialogueCam");
                sb.Append($"\"wpos\":{Vec3Json(nPos)},\"euler\":{Vec3Json(nenek.transform.eulerAngles)},\"fwd\":{Vec3Json(nenek.transform.forward)},");
                if (nCamTr != null)
                {
                    Vector3 camPos = nCamTr.position;
                    Vector3 toHead = nHead - camPos;
                    var hits = Physics.RaycastAll(camPos, toHead.normalized, toHead.magnitude);
                    var hitNames = new List<string>();
                    foreach (var h in hits)
                        hitNames.Add($"\"{Esc(h.collider.name)}(layer:{LayerMask.LayerToName(h.collider.gameObject.layer)},dist:{h.distance:F2},trig:{h.collider.isTrigger})\"");
                    sb.Append($"\"npcCamWPos\":{Vec3Json(camPos)},\"npcCamHits\":[{string.Join(",", hitNames)}],");
                }
                // Test standing spot 1.6m in front of Nenek & behind Nenek's forward
                Vector3[] testOffsets = new[] {
                    nenek.transform.forward * 1.8f,
                    nenek.transform.forward * 2.2f + Vector3.up * 1.5f,
                    nenek.transform.forward * 1.8f - nenek.transform.right * 1.2f + Vector3.up * 1.6f,
                    nenek.transform.forward * 1.8f + nenek.transform.right * 1.2f + Vector3.up * 1.6f
                };
                var cols = Physics.OverlapSphere(nPos + Vector3.up * 1.0f, 3.8f);
                var nearList = new List<string>();
                foreach (var c in cols)
                {
                    if (c.transform.IsChildOf(nenek.transform) || c.transform == nenek.transform) continue;
                    nearList.Add($"\"{Esc(GetPath(c.transform))}(layer:{LayerMask.LayerToName(c.gameObject.layer)}/{c.gameObject.layer},trig:{c.isTrigger},bCtr:{Vec3Json(c.bounds.center)},bSz:{Vec3Json(c.bounds.size)})\"");
                }
                sb.Append($"\"nearbyColliders\":[{string.Join(",", nearList)}]");
            }
            sb.Append("},");

            // Check IntroDoorCamera & post-cutscene PlayerFollowCamera clear sightlines
            var introSeq = UnityEngine.Object.FindFirstObjectByType<Alur1IntroSequence>(FindObjectsInactive.Include);
            var introCam = FindAnyByName("IntroDoorCamera");
            sb.Append("\"introCheck\":{");
            if (introSeq != null && introCam != null)
            {
                Vector3 camPos = introCam.transform.position;
                Vector3 endPos = introSeq.finishOutsidePosition;
                Vector3 endHead = endPos + Vector3.up * 1.4f;
                Vector3 camToEnd = endHead - camPos;
                var introHits = Physics.RaycastAll(camPos, camToEnd.normalized, camToEnd.magnitude);
                var ihNames = new List<string>();
                foreach (var h in introHits)
                    ihNames.Add($"\"{Esc(h.collider.name)}(dist:{h.distance:F2})\"");

                Vector3 outDir = (endPos - introSeq.walkOutWaypoint);
                outDir.y = 0f;
                if (outDir.sqrMagnitude < 0.001f) outDir = -Vector3.forward;
                outDir.Normalize();
                Vector3 followPosEst = endPos - outDir * 3.8f + Vector3.up * 1.75f;
                Vector3 toEndFromFollow = endHead - followPosEst;
                var fHits = Physics.RaycastAll(followPosEst, toEndFromFollow.normalized, toEndFromFollow.magnitude);
                var fhNames = new List<string>();
                foreach (var h in fHits)
                    fhNames.Add($"\"{Esc(h.collider.name)}(dist:{h.distance:F2})\"");

                sb.Append($"\"introCamPos\":{Vec3Json(camPos)},\"finishPos\":{Vec3Json(endPos)},\"introCamHitsToPlayer\":[{string.Join(",", ihNames)}],\"followCamEstPos\":{Vec3Json(followPosEst)},\"followCamHitsToPlayer\":[{string.Join(",", fhNames)}]");
            }
            sb.Append("},");

            // Extended checks: Choice cameras, Javanese SDF, Gudang hanger/sword, 4TH WALL gate, Boars, CookTrigger, Stray UI
            var javaSdf = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/Fonts/JavaneseText SDF.asset");
            var hanger = UnityEngine.Object.FindFirstObjectByType<GudangAxeHanger>(FindObjectsInactive.Include);
            var swordP = UnityEngine.Object.FindFirstObjectByType<GudangSwordPickup>(FindObjectsInactive.Include);
            var forestGate = UnityEngine.Object.FindFirstObjectByType<ForestEntryCutscene>(FindObjectsInactive.Include);
            var cookAct = UnityEngine.Object.FindFirstObjectByType<CampfireAction>(FindObjectsInactive.Include);
            var navSurf = UnityEngine.Object.FindFirstObjectByType<Unity.AI.Navigation.NavMeshSurface>(FindObjectsInactive.Include);
            var subPanel = FindAnyByName("SubtitlePanel");
            var pressTxt = FindAnyByName("PressText");
            var treeMini = FindAnyByName("TreeMinigame");
            var regUi = UnityEngine.Object.FindFirstObjectByType<RegionDiscoveryUI>(FindObjectsInactive.Include);

            string choiceFrameMsg = "null";
            var mc = FindAnyByName("MainChoiceCam")?.GetComponent<CinemachineVirtualCamera>();
            var fc = FindAnyByName("FrontChoiceCam")?.GetComponent<CinemachineVirtualCamera>();
            var dm = UnityEngine.Object.FindFirstObjectByType<DialogueManager>(FindObjectsInactive.Include);
            if (mc != null && fc != null && dm != null && dm.choicePanels != null && dm.choicePanels.Length >= 2)
            {
                bool mainHasCol = mc.GetComponent<CinemachineCollider>() != null && mc.GetComponent<CinemachineCollider>().enabled;
                bool frontHasCol = fc.GetComponent<CinemachineCollider>() != null && fc.GetComponent<CinemachineCollider>().enabled;
                choiceFrameMsg = $"mainFov:{mc.m_Lens.FieldOfView},frontFov:{fc.m_Lens.FieldOfView},mainCol:{mainHasCol.ToString().ToLower()},frontCol:{frontHasCol.ToString().ToLower()}";
            }

            sb.Append("\"extendedCheck\":{");
            var cinzelSdf = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/Fonts/Cinzel-Bold SDF.asset");
            var caudexSdf = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/Fonts/Caudex-Regular SDF.asset");
            var tpcInspect = UnityEngine.Object.FindFirstObjectByType<StarterAssets.ThirdPersonController>(FindObjectsInactive.Include);
            var pcInspect = tpcInspect != null ? tpcInspect.GetComponent<PlayerControl>() : null;
            var gripIk = tpcInspect != null ? tpcInspect.GetComponent<Unity.FantasyKingdom.WeaponIK.RuntimeFingerGripIK>() : null;
            var parryComp = tpcInspect != null ? tpcInspect.GetComponent<PlayerParry>() : null;
            var amInspect = UnityEngine.Object.FindFirstObjectByType<AudioManager>(FindObjectsInactive.Include);
            var ewInspect = UnityEngine.Object.FindFirstObjectByType<EnemyWeapon>(FindObjectsInactive.Include);
            float bgmMaster = -1f;
            if (amInspect != null)
            {
                var amSo = new SerializedObject(amInspect);
                bgmMaster = amSo.FindProperty("bgmMasterVolume").floatValue;
            }
            string sheathSide = "unknown";
            if (pcInspect != null && pcInspect.transform != null)
            {
                var pcSoI = new SerializedObject(pcInspect);
                var sheathGo = pcSoI.FindProperty("swordInSheath").objectReferenceValue as GameObject;
                if (sheathGo != null)
                {
                    float dotRight = Vector3.Dot((sheathGo.transform.position - pcInspect.transform.position), pcInspect.transform.right);
                    sheathSide = dotRight < 0f ? $"LEFT({dotRight:F2})" : $"RIGHT({dotRight:F2})";
                }
            }
            sb.Append($"\"javaSdfOk\":{(javaSdf != null && javaSdf.atlasTexture != null).ToString().ToLower()},");
            sb.Append($"\"cinzelOk\":{(cinzelSdf != null && caudexSdf != null).ToString().ToLower()},");
            sb.Append($"\"regionUiOk\":{(regUi != null).ToString().ToLower()},");
            sb.Append($"\"choiceCamInfo\":\"{Esc(choiceFrameMsg)}\",");
            sb.Append($"\"swordHandName\":\"{(pcInspect != null && pcInspect.SwordInHand != null ? Esc(pcInspect.SwordInHand.name) : "null")}\",");
            sb.Append($"\"sheathSide\":\"{Esc(sheathSide)}\",");
            sb.Append($"\"fingerGripIkOk\":{(gripIk != null).ToString().ToLower()},");
            sb.Append($"\"parryIndicatorOk\":{(parryComp != null).ToString().ToLower()},");
            sb.Append($"\"bgmMasterVol\":{bgmMaster.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture)},");
            sb.Append($"\"boarDamage\":{(ewInspect != null ? ewInspect.damage.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture) : "-1")},");
            sb.Append($"\"hangerOk\":{(hanger != null).ToString().ToLower()},\"swordPickupOk\":{(swordP != null).ToString().ToLower()},");
            sb.Append($"\"roastStandOk\":{(cookAct != null && cookAct.roastingStandRoot != null).ToString().ToLower()},");
            sb.Append($"\"forestGateOk\":{(forestGate != null && forestGate.solidBarrierCollider != null).ToString().ToLower()},");
            sb.Append($"\"homeOptRoots\":{(forestGate != null && forestGate.houseRootsToOptimize != null ? forestGate.houseRootsToOptimize.Length : 0)},");
            sb.Append($"\"cookOk\":{(cookAct != null).ToString().ToLower()},\"navMeshOk\":{(navSurf != null && navSurf.navMeshData != null).ToString().ToLower()},");
            sb.Append($"\"straySubActive\":{(subPanel != null && subPanel.activeInHierarchy).ToString().ToLower()},");
            sb.Append($"\"strayPressActive\":{(pressTxt != null && pressTxt.activeInHierarchy).ToString().ToLower()},");
            sb.Append($"\"strayTreeMiniActive\":{(treeMini != null && treeMini.activeInHierarchy).ToString().ToLower()}");
            sb.Append("}");

            sb.Append("}");
            return sb.ToString();
        }

        public static string InspectGudangAndCampfire()
        {
            var sb = new StringBuilder();
            sb.Append("{");
            sb.Append($"\"scene\":\"{Esc(SceneManager.GetActiveScene().name)}\",");

            // 1. Gudang children & bounds
            var gudang = FindAnyByName("Gudang");
            sb.Append("\"gudangChildren\":[");
            if (gudang != null)
            {
                bool first = true;
                foreach (Transform ch in gudang.GetComponentsInChildren<Transform>(true))
                {
                    if (ch == gudang.transform) continue;
                    var mr = ch.GetComponent<Renderer>();
                    var col = ch.GetComponent<Collider>();
                    if (mr == null && col == null) continue;
                    if (!first) sb.Append(",");
                    first = false;
                    string rb = mr != null ? $"ctr:{Vec3Json(mr.bounds.center)},sz:{Vec3Json(mr.bounds.size)}" : "null";
                    string cb = col != null ? $"ctr:{Vec3Json(col.bounds.center)},sz:{Vec3Json(col.bounds.size)}" : "null";
                    sb.Append($"{{\"name\":\"{Esc(ch.name)}\",\"layer\":{ch.gameObject.layer},\"wpos\":{Vec3Json(ch.position)},\"rBounds\":\"{Esc(rb)}\",\"cBounds\":\"{Esc(cb)}\"}}");
                }
            }
            sb.Append("],");

            // 2. Nenek room blockers & perimeter raycasts outward from floor.002 center
            var house = FindAnyByName("whereIsNenekHome");
            Transform floor2 = house != null ? FindChildRecursive(house.transform, "floor.002") : null;
            sb.Append("\"nenekRoomCheck\":{");
            if (floor2 != null)
            {
                var fCol = floor2.GetComponent<Collider>();
                Vector3 roomCtr = fCol != null ? fCol.bounds.center : floor2.position;
                Vector3 probeOrigin = new Vector3(roomCtr.x, roomCtr.y + 1.1f, roomCtr.z);
                sb.Append($"\"floor2Center\":{Vec3Json(roomCtr)},\"floor2Size\":{Vec3Json(fCol != null ? fCol.bounds.size : Vector3.zero)},");
                var dirs = new (string lbl, Vector3 d)[] {
                    ("east_+X", Vector3.right),
                    ("west_-X", Vector3.left),
                    ("north_+Z", Vector3.forward),
                    ("south_-Z", Vector3.back),
                    ("NE", (Vector3.right + Vector3.forward).normalized),
                    ("SE", (Vector3.right + Vector3.back).normalized),
                    ("NW", (Vector3.left + Vector3.forward).normalized),
                    ("SW", (Vector3.left + Vector3.back).normalized)
                };
                sb.Append("\"exitProbes\":[");
                for (int i = 0; i < dirs.Length; i++)
                {
                    if (i > 0) sb.Append(",");
                    bool hit = Physics.Raycast(probeOrigin, dirs[i].d, out RaycastHit rh, 6f);
                    sb.Append($"{{\"dir\":\"{dirs[i].lbl}\",\"blocked\":{hit.ToString().ToLower()},\"obj\":\"{(hit ? Esc(rh.collider.name) : "")}\",\"dist\":{(hit ? rh.distance.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture) : "null")}}}");
                }
                sb.Append("]");
            }
            sb.Append("},");

            // 3. Campfire FinalMesh & Particle & DamageZone
            var cbComp = UnityEngine.Object.FindFirstObjectByType<CampfireBlueprint>(FindObjectsInactive.Include);
            sb.Append("\"campfireFinal\":{");
            if (cbComp != null && cbComp.finalCampfire != null)
            {
                var pss = cbComp.finalCampfire.GetComponentsInChildren<ParticleSystem>(true);
                var psList = new List<string>();
                foreach (var ps in pss)
                    psList.Add($"\"{Esc(ps.name)}@{Vec3Json(ps.transform.position)}\"");
                var dmgZone = cbComp.GetComponentInChildren<CampfireDamageZone>(true);
                sb.Append($"\"builderPos\":{Vec3Json(cbComp.transform.position)},\"finalMeshPos\":{Vec3Json(cbComp.finalCampfire.transform.position)},\"particles\":[{string.Join(",", psList)}],\"damageZone\":\"{(dmgZone != null ? $"{Esc(dmgZone.name)}@{Vec3Json(dmgZone.transform.position)}(r={dmgZone.damageRadius})" : "null")}\"");
            }
            sb.Append("},");

            // 4. SpawnKapak & SpawnWood VFX check
            var kapak = FindAnyByName("SpawnKapak");
            var woodPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Items/SpawnWood.prefab");
            sb.Append($"\"spawnKapak\":{(kapak != null ? $"{{\"wpos\":{Vec3Json(kapak.transform.position)},\"layer\":{kapak.layer},\"hasVfxAlwaysOnTop\":{(FindChildRecursive(kapak.transform, "VFX_Render_Particles_Always_On_Top_01") != null).ToString().ToLower()}}}" : "null")},");
            bool woodHasVfx = false;
            if (woodPrefab != null)
            {
                foreach (var tr in woodPrefab.GetComponentsInChildren<Transform>(true))
                    if (tr.name.IndexOf("VFX_Render_Particles", StringComparison.OrdinalIgnoreCase) >= 0) { woodHasVfx = true; break; }
            }
            sb.Append($"\"spawnWoodHasAlwaysOnTopVfx\":{woodHasVfx.ToString().ToLower()},");
            var hangerComp = UnityEngine.Object.FindFirstObjectByType<GudangAxeHanger>(FindObjectsInactive.Include);
            var swordComp = UnityEngine.Object.FindFirstObjectByType<GudangSwordPickup>(FindObjectsInactive.Include);
            sb.Append("\"gudangDetail\":{");
            if (hangerComp != null)
            {
                var hKids = new List<string>();
                foreach (Transform ch in hangerComp.transform)
                {
                    var r = ch.GetComponentInChildren<Renderer>(true);
                    hKids.Add($"{{\"name\":\"{Esc(ch.name)}\",\"activeSelf\":{ch.gameObject.activeSelf.ToString().ToLower()},\"hasRenderer\":{(r != null && r.enabled).ToString().ToLower()}}}");
                }
                sb.Append($"\"hangingAxeVisual\":\"{(hangerComp.hangingAxeVisual != null ? Esc(hangerComp.hangingAxeVisual.name) : "null")}\",\"hangerChildren\":[{string.Join(",", hKids)}],");
            }
            if (swordComp != null)
            {
                sb.Append($"\"swordVisual\":\"{(swordComp.swordVisual != null ? Esc(swordComp.swordVisual.name) : "null")}\",\"swordVisualActive\":{(swordComp.swordVisual != null && swordComp.swordVisual.activeSelf).ToString().ToLower()}");
            }
            sb.Append("}}");
            return sb.ToString();
        }

        [MenuItem("Wirabaya/Quests/Setup Alur 1 Full Flow (Door + Intro + Quest 1)")]
        public static void MenuSetupAlur1Full()
        {
            Debug.Log("[Quest1WiringTool] " + ApplyAlur1FullSetup());
        }

        public static string ApplyAlur1FullSetup()
        {
            if (EditorApplication.isPlaying)
                return "{\"status\":\"error\",\"error\":\"Hentikan Play Mode terlebih dahulu.\"}";

            var scene = SceneManager.GetActiveScene();
            if (!scene.IsValid())
                return "{\"status\":\"error\",\"error\":\"Scene aktif tidak valid.\"}";

            const string targetScenePath = "Assets/Alur/Alur 1.unity";
            if (!string.Equals(scene.path, targetScenePath, StringComparison.OrdinalIgnoreCase))
            {
                if (scene.isDirty)
                    return "{\"status\":\"error\",\"error\":\"Scene aktif (" + Esc(scene.name) + ") belum disimpan. Simpan atau buka Assets/Alur/Alur 1.unity terlebih dahulu.\"}";
                scene = EditorSceneManager.OpenScene(targetScenePath, OpenSceneMode.Single);
                if (!scene.IsValid())
                    return "{\"status\":\"error\",\"error\":\"Gagal membuka Assets/Alur/Alur 1.unity.\"}";
            }

            var actions = new List<string>();
            int undoGroup = Undo.GetCurrentGroup();
            Undo.SetCurrentGroupName("Setup Alur 1 Full Flow");

            // Pastikan folder asset Alur1 tersedia
            EnsureFolder("Assets/Prefabs/Items");
            EnsureFolder("Assets/ScriptableObject/Items/Alur1");
            EnsureFolder("Assets/ScriptableObject/Quests/Alur1");

            // ------------------------------------------------------------------
            // 1. Matikan skill tombol E (SnapTrapSkill) & bersihkan state PlayerArmature
            // ------------------------------------------------------------------
            var tpc = UnityEngine.Object.FindFirstObjectByType<StarterAssets.ThirdPersonController>(FindObjectsInactive.Include);
            Transform keptKapak = null;
            if (tpc != null)
            {
                var snap = tpc.GetComponent<SnapTrapSkill>();
                if (snap != null && snap.enabled)
                {
                    Undo.RecordObject(snap, "Disable SnapTrapSkill (Key E)");
                    snap.enabled = false;
                    EditorUtility.SetDirty(snap);
                    actions.Add("Disabled SnapTrapSkill (Key E) on PlayerArmature");
                }

                var rightHand = FindChildRecursive(tpc.transform, "mixamorig:RightHand");
                if (rightHand != null)
                {
                    var kapakList = new List<Transform>();
                    for (int i = 0; i < rightHand.childCount; i++)
                    {
                        var ch = rightHand.GetChild(i);
                        if (ch.name.StartsWith("kapaks", StringComparison.OrdinalIgnoreCase))
                            kapakList.Add(ch);
                    }

                    if (kapakList.Count > 0)
                    {
                        keptKapak = kapakList[kapakList.Count - 1];
                        foreach (var k in kapakList)
                        {
                            if (Mathf.Abs(k.localPosition.x) < 0.15f) { keptKapak = k; break; }
                        }
                        foreach (var k in kapakList)
                        {
                            if (k != keptKapak) Undo.DestroyObjectImmediate(k.gameObject);
                        }
                        if (keptKapak.gameObject.activeSelf)
                        {
                            Undo.RecordObject(keptKapak.gameObject, "Hide Player kapaks initially");
                            keptKapak.gameObject.SetActive(false);
                        }
                    }
                }

                // Sword setup ditangani presisi di Alur1ExtendedWiring (genggaman medievalSword + sarung pinggang kiri pendekar + RuntimeFingerGripIK)
                var pc = tpc.GetComponent<PlayerControl>();
                if (pc != null)
                {
                    var pcSo = new SerializedObject(pc);
                    pcSo.Update();
                    pcSo.FindProperty("hasSwordEquipped").boolValue = false;
                    pcSo.FindProperty("isSwordSheathed").boolValue = false;
                    pcSo.FindProperty("requireSwordToAttack").boolValue = true;
                    var enemyLayerProp = pcSo.FindProperty("enemyLayer");
                    if (enemyLayerProp != null && enemyLayerProp.intValue == 0)
                    {
                        enemyLayerProp.intValue = (1 << 9) | (1 << 10);
                    }
                    pcSo.ApplyModifiedProperties();
                }

                var pi = tpc.GetComponent<PlayerInteraction>();
                if (pi != null && pi.playerCamera == null && Camera.main != null)
                {
                    Undo.RecordObject(pi, "Assign PlayerInteraction camera");
                    pi.playerCamera = Camera.main;
                    EditorUtility.SetDirty(pi);
                }

                // Pastikan PlayerArmature TIDAK punya VCam aktif sendiri yang menenggelamkan child VCam (DialogueCam/MainChoiceCam)
                var armatureVcam = tpc.GetComponent<CinemachineVirtualCameraBase>();
                if (armatureVcam != null)
                {
                    Undo.RecordObject(armatureVcam, "Disable duplicate VCam on PlayerArmature");
                    armatureVcam.Priority = 0;
                    armatureVcam.enabled = false;
                    EditorUtility.SetDirty(armatureVcam);
                    actions.Add("Disabled duplicate CinemachineVirtualCamera on PlayerArmature (prevents child VCam slave lock)");
                }

                // Matikan LeftParryCam & RightParryCam secara default (sesuai PlayerParry.Start & Prototype)
                foreach (string parryName in new[] { "LeftParryCam", "RightParryCam" })
                {
                    var pCam = FindChildRecursive(tpc.transform, parryName);
                    if (pCam != null && pCam.gameObject.activeSelf)
                    {
                        Undo.RecordObject(pCam.gameObject, $"Disable {parryName} by default");
                        pCam.gameObject.SetActive(false);
                        actions.Add($"Set {parryName} inactive by default");
                    }
                }

                // Matikan DeathCamera saat awal agar tidak seri Priority=10 dengan PlayerFollowCamera (PlayerStatus.Die() yang menyalakannya ke 999)
                var deathCamTr = FindChildRecursive(tpc.transform, "DeathCamera");
                if (deathCamTr != null)
                {
                    var dVcam = deathCamTr.GetComponent<CinemachineVirtualCameraBase>();
                    if (dVcam != null && dVcam.Priority != 0)
                    {
                        Undo.RecordObject(dVcam, "Reset DeathCamera initial Priority=0");
                        dVcam.Priority = 0;
                        EditorUtility.SetDirty(dVcam);
                    }
                    if (deathCamTr.gameObject.activeSelf)
                    {
                        Undo.RecordObject(deathCamTr.gameObject, "Disable DeathCamera initially");
                        deathCamTr.gameObject.SetActive(false);
                    }
                    actions.Add("DeathCamera disabled & Priority=0 by default (enabled on Die())");
                }

                // DialogueCam memakai CinemachineCollider anti-tembok; sedangkan MainChoiceCam & FrontChoiceCam TIDAK memakai CinemachineCollider
                // agar ChoiceWallDetector yang memindahkannya ke FrontChoiceCam (tanpa zoom paksa yang memotong tombol pilihan di kamar Nenek).
                var dlgCamTr = FindChildRecursive(tpc.transform, "DialogueCam");
                if (dlgCamTr != null)
                {
                    var col = dlgCamTr.GetComponent<CinemachineCollider>();
                    if (col == null) col = Undo.AddComponent<CinemachineCollider>(dlgCamTr.gameObject);
                    Undo.RecordObject(col, "Enable CinemachineCollider on DialogueCam");
                    col.enabled = true;
                    col.m_CollideAgainst = (1 << 12);
                    col.m_IgnoreTag = "Player";
                    col.m_MinimumDistanceFromTarget = 0.45f;
                    col.m_Strategy = CinemachineCollider.ResolutionStrategy.PullCameraForward;
                    col.m_AvoidObstacles = true;
                    EditorUtility.SetDirty(col);
                }

                // Rapikan FOV, jarak, & posisi target MainChoiceCam / FrontChoiceCam + Canvas pilihan agar seluruh tombol muat di layar
                foreach (string chCamName in new[] { "MainChoiceCam", "FrontChoiceCam" })
                {
                    var chTr = FindChildRecursive(tpc.transform, chCamName);
                    if (chTr == null) continue;
                    var col = chTr.GetComponent<CinemachineCollider>();
                    if (col != null)
                    {
                        Undo.RecordObject(col, $"Disable CinemachineCollider on {chCamName}");
                        col.enabled = false;
                        EditorUtility.SetDirty(col);
                    }
                    bool isFront = chCamName == "FrontChoiceCam";
                    Undo.RecordObject(chTr, $"Frame {chCamName} cleanly");
                    chTr.localPosition = isFront ? new Vector3(0.32f, 1.56f, 1.88f) : new Vector3(-0.32f, 1.56f, -1.88f);
                    var chVcam = chTr.GetComponent<CinemachineVirtualCamera>();
                    if (chVcam != null)
                    {
                        Undo.RecordObject(chVcam, $"Widen FOV on {chCamName}");
                        chVcam.m_Lens.FieldOfView = 72f;
                        EditorUtility.SetDirty(chVcam);
                    }
                }
                var backTarget = FindChildRecursive(tpc.transform, "BackChoiceTarget");
                if (backTarget != null)
                {
                    Undo.RecordObject(backTarget, "Center BackChoiceTarget for full choice framing");
                    backTarget.localPosition = new Vector3(-0.85f, 1.12f, 0f);
                }
                var frontTarget = FindChildRecursive(tpc.transform, "FrontChoiceTarget");
                if (frontTarget != null)
                {
                    Undo.RecordObject(frontTarget, "Center FrontChoiceTarget for full choice framing");
                    frontTarget.localPosition = new Vector3(0.85f, 1.12f, 0f);
                }
                var dlgMgr = UnityEngine.Object.FindFirstObjectByType<DialogueManager>(FindObjectsInactive.Include);
                if (dlgMgr != null && dlgMgr.choicePanels != null)
                {
                    for (int piIdx = 0; piIdx < dlgMgr.choicePanels.Length; piIdx++)
                    {
                        var cp = dlgMgr.choicePanels[piIdx];
                        if (cp == null) continue;
                        var rt = cp.GetComponent<RectTransform>();
                        if (rt != null)
                        {
                            Undo.RecordObject(rt, $"Center choice canvas {cp.name}");
                            bool isFrontCanvas = cp.name.IndexOf("Front", StringComparison.OrdinalIgnoreCase) >= 0;
                            rt.anchoredPosition = isFrontCanvas ? new Vector2(2.15f, -0.75f) : new Vector2(-2.15f, -0.75f);
                            EditorUtility.SetDirty(rt);
                        }
                    }
                }
                actions.Add("Fixed MainChoiceCam/FrontChoiceCam framing (FOV=72, disabled CinemachineCollider crop, centered targets & choice canvases)");
            }

            // Pastikan PlayerFollowCamera (yang aktif) punya Priority = 10 agar IntroCamera(100) & Dialogue/ChoiceCam(20) bisa mengalahkannya!
            CinemachineVirtualCameraBase activeFollowVcam = null;
            var allVcams = UnityEngine.Object.FindObjectsByType<CinemachineVirtualCameraBase>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            foreach (var vc in allVcams)
            {
                if (vc.name == "PlayerFollowCamera" && vc.gameObject.activeInHierarchy)
                {
                    activeFollowVcam = vc;
                    if (vc.Priority != 10)
                    {
                        int oldPrio = vc.Priority;
                        Undo.RecordObject(vc, "Reset PlayerFollowCamera Priority to 10");
                        vc.Priority = 10;
                        EditorUtility.SetDirty(vc);
                        actions.Add($"FIXED PlayerFollowCamera Priority: {oldPrio} -> 10 (was overriding Dialogue/Choice/Intro cameras!)");
                    }
                }
            }
            var camCtrl = UnityEngine.Object.FindFirstObjectByType<Unity.FantasyKingdom.PlayerCameraController>(FindObjectsInactive.Include);
            if (camCtrl != null && activeFollowVcam is CinemachineVirtualCamera followAsVcam && camCtrl.virtualCamera != followAsVcam)
            {
                Undo.RecordObject(camCtrl, "Assign PlayerFollowCamera to PlayerCameraController");
                camCtrl.virtualCamera = followAsVcam;
                EditorUtility.SetDirty(camCtrl);
            }

            // ------------------------------------------------------------------
            // 2. Setup Pintu Rumah (door.001 yang aktif) agar interact F buka/tutup + Audio
            // ------------------------------------------------------------------
            var house = FindAnyByName("whereIsNenekHome");
            Transform activeDoor = null;
            if (house != null)
            {
                for (int i = 0; i < house.transform.childCount; i++)
                {
                    var ch = house.transform.GetChild(i);
                    if (ch.name == "door.001" && ch.gameObject.activeSelf)
                    {
                        activeDoor = ch;
                        break;
                    }
                }
            }

            InteractDoor doorComp = null;
            if (activeDoor != null)
            {
                int interactLayer = LayerMask.NameToLayer("Interactable");
                if (interactLayer < 0) interactLayer = 7;

                Undo.RecordObject(activeDoor.gameObject, "Set door.001 Interactable layer");
                activeDoor.gameObject.layer = interactLayer;

                var doorMf = activeDoor.GetComponent<MeshFilter>();
                Bounds meshB = (doorMf != null && doorMf.sharedMesh != null)
                    ? doorMf.sharedMesh.bounds
                    : new Bounds(new Vector3(-0.402f, 0f, 0f), new Vector3(0.853f, 1.959f, 0.173f));

                var boxCol = activeDoor.GetComponent<BoxCollider>();
                if (boxCol == null) boxCol = Undo.AddComponent<BoxCollider>(activeDoor.gameObject);
                Undo.RecordObject(boxCol, "Configure door.001 BoxCollider");
                boxCol.isTrigger = false;
                boxCol.center = meshB.center;
                boxCol.size = meshB.size;

                var doorAudio = activeDoor.GetComponent<AudioSource>();
                if (doorAudio == null) doorAudio = Undo.AddComponent<AudioSource>(activeDoor.gameObject);
                Undo.RecordObject(doorAudio, "Configure door.001 AudioSource");
                doorAudio.playOnAwake = false;
                doorAudio.spatialBlend = 1f;
                doorAudio.minDistance = 1f;
                doorAudio.maxDistance = 15f;

                doorComp = activeDoor.GetComponent<InteractDoor>();
                if (doorComp == null) doorComp = Undo.AddComponent<InteractDoor>(activeDoor.gameObject);

                var doorIo = activeDoor.GetComponent<InteractObject>();
                if (doorIo == null) doorIo = Undo.AddComponent<InteractObject>(activeDoor.gameObject);

                Undo.RecordObject(doorComp, "Configure InteractDoor");
                doorComp.doorPivot = activeDoor;
                doorComp.openAngle = 90f;
                doorComp.openSpeed = 2.8f;
                doorComp.isOpen = false;
                doorComp.isOneWay = false;
                doorComp.linkedInteract = doorIo;
                doorComp.closedInteractionText = "Tekan F untuk Buka Pintu";
                doorComp.openInteractionText = "Tekan F untuk Tutup Pintu";
                doorComp.audioSource = doorAudio;
                doorComp.openClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/SFX Packs/General RPG SFX Pack/Doors SFX/Door Open.wav");
                doorComp.closeClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/SFX Packs/General RPG SFX Pack/Doors SFX/Door Close.wav");
                EditorUtility.SetDirty(doorComp);

                Undo.RecordObject(doorIo, "Configure door.001 InteractObject");
                doorIo.interactionText = "Tekan F untuk Buka Pintu";
                doorIo.useAreaTrigger = false;
                doorIo.objectiveId = "";
                doorIo.requireCompletedObjectiveId = "";
                doorIo.requireAxe = false;
                doorIo.useMinigame = false;
                ClearPersistentCalls(doorIo.onInteract);
                UnityEventTools.AddVoidPersistentListener(doorIo.onInteract, doorComp.ToggleOpenClose);
                EditorUtility.SetDirty(doorIo);

                actions.Add($"Configured door.001 (InteractDoor + InteractObject [F] + BoxCollider {meshB.size} + SFX)");
            }

            // ------------------------------------------------------------------
            // 3. Buat Item_AxeAlur1, Prefab SpawnKapak.prefab (duplikat dari player), & Spawn di rumah
            // ------------------------------------------------------------------
            const string axeDataPath = "Assets/ScriptableObject/Items/Alur1/Item_AxeAlur1.asset";
            const string axePrefabPath = "Assets/Prefabs/Items/SpawnKapak.prefab";

            ItemData axeData = AssetDatabase.LoadAssetAtPath<ItemData>(axeDataPath);
            if (axeData == null)
            {
                axeData = ScriptableObject.CreateInstance<ItemData>();
                AssetDatabase.CreateAsset(axeData, axeDataPath);
            }
            axeData.itemName = "kapak";
            axeData.questObjectiveId = "obj_AmbilKapak";
            axeData.itemType = ItemType.Resource;
            axeData.maxStackSize = 1;
            axeData.heldModelName = "kapaks (1)";
            axeData.holdingAnimatorParameter = "";
            axeData.rotationSpeed = 45f;
            axeData.worldDropBounceForce = 1.5f;
            axeData.playerDropBounceForce = 3.5f;
            axeData.floatAmplitude = 0.12f;
            axeData.floatSpeed = 2f;
            axeData.floatHeightOffset = 0.42f;
            axeData.enableVisualStacking = false;
            axeData.maxVisualStack = 1;
            axeData.pickupRadius = 2.2f;
            axeData.pickupDelay = 0.2f;
            axeData.spawnOffset = Vector3.zero;
            axeData.autoBounceOnStart = false;
            EditorUtility.SetDirty(axeData);

            GameObject savedKapakPrefab = BuildSpawnKapakPrefab(keptKapak, axeData, axePrefabPath);
            if (savedKapakPrefab != null)
            {
                axeData.droppedPrefab = savedKapakPrefab;
                EditorUtility.SetDirty(axeData);
                actions.Add($"Created/Updated {axePrefabPath} & {axeDataPath} (duplikat model kapaks player, ItemType=Resource)");
            }

            // Tambah Item_AxeAlur1 ke ItemDatabase
            var itemDb = UnityEngine.Object.FindFirstObjectByType<ItemDatabase>(FindObjectsInactive.Include);
            if (itemDb != null)
            {
                if (itemDb.allItems == null) itemDb.allItems = new List<ItemData>();
                if (!itemDb.allItems.Contains(axeData))
                {
                    Undo.RecordObject(itemDb, "Add Item_AxeAlur1 to ItemDatabase");
                    itemDb.allItems.Add(axeData);
                    EditorUtility.SetDirty(itemDb);
                    actions.Add("Added Item_AxeAlur1 to ItemDatabase");
                }
            }

            // Nonaktifkan AxeDropPrototype lama dan taruh 1 instance SpawnKapak di dalam rumah Nenek
            var oldAxeDrop = FindAnyByName("AxeDropPrototype");
            if (oldAxeDrop != null && oldAxeDrop.activeSelf)
            {
                Undo.RecordObject(oldAxeDrop, "Disable old AxeDropPrototype");
                oldAxeDrop.SetActive(false);
            }

            var uiSysRoot = GameObject.Find("UI / SYSTEM ---------------------");
            GameObject existingSceneKapak = FindAnyByName("SpawnKapak");
            if (savedKapakPrefab != null)
            {
                if (existingSceneKapak == null)
                {
                    existingSceneKapak = PrefabUtility.InstantiatePrefab(savedKapakPrefab) as GameObject;
                    if (existingSceneKapak != null)
                    {
                        existingSceneKapak.name = "SpawnKapak";
                        Undo.RegisterCreatedObjectUndo(existingSceneKapak, "Place SpawnKapak in House");
                    }
                }
                if (existingSceneKapak != null)
                {
                    Vector3 savedKapakPos = existingSceneKapak.transform.position;
                    Quaternion savedKapakRot = existingSceneKapak.transform.rotation;
                    if (PrefabUtility.IsPartOfPrefabInstance(existingSceneKapak))
                    {
                        PrefabUtility.RevertPrefabInstance(existingSceneKapak, InteractionMode.AutomatedAction);
                    }
                    if (uiSysRoot != null && existingSceneKapak.transform.parent != uiSysRoot.transform)
                    {
                        Undo.SetTransformParent(existingSceneKapak.transform, uiSysRoot.transform, "Parent SpawnKapak");
                    }

                    // Tempatkan kapak di dek kayu terbuka Gudang (kecuali user sudah menggeser posisinya di area Gudang)
                    Vector3 gudangSpot = ComputeGudangKapakSpot();
                    bool alreadyInGudang = Vector3.Distance(savedKapakPos, gudangSpot) <= 3.5f && savedKapakPos.y > 30f;
                    Vector3 targetPos = alreadyInGudang ? savedKapakPos : gudangSpot;

                    Undo.RecordObject(existingSceneKapak.transform, "Position SpawnKapak in Gudang");
                    existingSceneKapak.transform.SetPositionAndRotation(targetPos, savedKapakRot);
                    existingSceneKapak.SetActive(true);
                    EditorUtility.SetDirty(existingSceneKapak);
                    actions.Add($"Updated active SpawnKapak in Gudang at {targetPos} (interact [F], no auto-collect, no always-on-top VFX)");
                }
            }

            // Update SpawnWood.prefab: groundLayer rumah+terrain & hapus VFX_Render_Particles_Always_On_Top agar cahaya tak tembus dinding
            const string woodPrefabPath = "Assets/Prefabs/Items/SpawnWood.prefab";
            if (AssetDatabase.LoadAssetAtPath<GameObject>(woodPrefabPath) != null)
            {
                var woodContents = PrefabUtility.LoadPrefabContents(woodPrefabPath);
                if (woodContents != null)
                {
                    bool woodChanged = false;
                    var wpDrop = woodContents.GetComponent<DroppedItem>();
                    if (wpDrop != null && wpDrop.groundLayer.value != ((1 << 11) | (1 << 13)))
                    {
                        wpDrop.groundLayer = (1 << 11) | (1 << 13);
                        woodChanged = true;
                    }
                    var vfxToRemove = new List<GameObject>();
                    foreach (Transform tr in woodContents.GetComponentsInChildren<Transform>(true))
                    {
                        if (tr != woodContents.transform && (tr.name.IndexOf("VFX_Render_Particles", StringComparison.OrdinalIgnoreCase) >= 0
                            || tr.name.IndexOf("Always_On_Top", StringComparison.OrdinalIgnoreCase) >= 0))
                        {
                            vfxToRemove.Add(tr.gameObject);
                        }
                    }
                    foreach (var vgo in vfxToRemove)
                    {
                        if (vgo != null)
                        {
                            UnityEngine.Object.DestroyImmediate(vgo);
                            woodChanged = true;
                        }
                    }
                    if (woodChanged)
                    {
                        PrefabUtility.SaveAsPrefabAsset(woodContents, woodPrefabPath);
                        actions.Add("Cleaned SpawnWood.prefab (removed AlwaysOnTop wall-clipping VFX & ensured groundLayer=10240)");
                    }
                    PrefabUtility.UnloadPrefabContents(woodContents);
                }
            }

            // ------------------------------------------------------------------
            // 4. Buat Quest 1 Baru (QAlur1_Quest1): Bicara Nenek Awal (minta api + makan) -> Gudang Kapak -> Tebang Pohon (unlock hologram) -> Kumpul 5 Kayu -> Campfire
            // ------------------------------------------------------------------
            const string quest1AssetPath = "Assets/ScriptableObject/Quests/Alur1/QAlur1_Quest1.asset";
            QuestData q1 = AssetDatabase.LoadAssetAtPath<QuestData>(quest1AssetPath);
            if (q1 == null)
            {
                q1 = ScriptableObject.CreateInstance<QuestData>();
                AssetDatabase.CreateAsset(q1, quest1AssetPath);
            }
            q1.questId = "alur1_quest_01";
            q1.title = "Api Unggun untuk Nenek";
            q1.description = "Masuk ke rumah untuk berbicara dengan Nenek, lalu ambil kapak di gudang, tebang pohon kayu manis, kumpulkan 5 kayu, dan nyalakan api unggun untuk memasak.";
            q1.objectives = new List<ObjectiveData>
            {
                new ObjectiveData { objectiveId = "obj_BicaraNenek1", description = "Masuk ke rumah & bicara dengan Nenek", type = ObjectiveType.Talk, targetAmount = 1 },
                new ObjectiveData { objectiveId = "obj_AmbilKapak", description = "Ambil kapak di gudang", type = ObjectiveType.Collect, targetAmount = 1 },
                new ObjectiveData { objectiveId = "obj_TebangPohon", description = "Tebang pohon kayu manis", type = ObjectiveType.Interact, targetAmount = 1 },
                new ObjectiveData { objectiveId = "obj_KumpulKayu", description = "Lepas kapak [Q], kumpul & taruh kayu ke api unggun", type = ObjectiveType.Collect, targetAmount = 5 },
                new ObjectiveData { objectiveId = "obj_BuatCampfire", description = "Taruh kayu ke hologram & nyalakan api unggun", type = ObjectiveType.Interact, targetAmount = 5 },
            };
            EditorUtility.SetDirty(q1);

            const string nenekDlgPath = "Assets/ScriptableObject/Quests/Alur1/Act1_Alur1_NenekAwal.asset";
            DialogueData nenekDlg = AssetDatabase.LoadAssetAtPath<DialogueData>(nenekDlgPath);
            if (nenekDlg == null)
            {
                nenekDlg = ScriptableObject.CreateInstance<DialogueData>();
                AssetDatabase.CreateAsset(nenekDlg, nenekDlgPath);
            }
            nenekDlg.nodes = new List<DialogueNode>
            {
                new DialogueNode
                {
                    speakerName = "Nenek",
                    dialogueText = "Wirabaya... uhuk. Kamu sudah bangun, cucuku?",
                    cameraType = DialogueCameraType.NPC
                },
                new DialogueNode
                {
                    speakerName = "Wirabaya",
                    dialogueText = "Iya, Nek. Wajah Nenek terlihat pucat, apa Nenek merasa tidak enak badan?",
                    cameraType = DialogueCameraType.Player
                },
                new DialogueNode
                {
                    speakerName = "Nenek",
                    dialogueText = "Hanya masuk angin, cu. Udara pagi ini dingin sekali dan perut Nenek juga kosong. Bisakah kamu menyalakan api unggun dan mencarikan daging untuk makan kita hari ini?",
                    cameraType = DialogueCameraType.NPC,
                    hasChoices = true,
                    choices = new DialogueChoice[]
                    {
                        new DialogueChoice
                        {
                            choiceText = "Nenek tidak apa-apa? Biar aku urus semuanya.",
                            branchNodes = new List<DialogueNode>
                            {
                                new DialogueNode
                                {
                                    speakerName = "Wirabaya",
                                    dialogueText = "Nenek istirahat saja di dalam. Aku akan menyalakan api unggun di depan rumah, lalu mencari daging untuk makan kita.",
                                    cameraType = DialogueCameraType.Player
                                },
                                new DialogueNode
                                {
                                    speakerName = "Nenek",
                                    dialogueText = "Nenek masih kuat, cu. Kapak tua kita Nenek simpan di gudang samping rumah. Hati-hatilah saat di luar nanti...",
                                    cameraType = DialogueCameraType.NPC
                                },
                                new DialogueNode
                                {
                                    speakerName = "Wirabaya",
                                    dialogueText = "Baik Nek, aku ambil kapaknya di gudang sekarang.",
                                    cameraType = DialogueCameraType.Player,
                                    endDialogueAfterThis = true
                                }
                            }
                        },
                        new DialogueChoice
                        {
                            choiceText = "Tentu saja, Nek! Tunggu sebentar ya.",
                            branchNodes = new List<DialogueNode>
                            {
                                new DialogueNode
                                {
                                    speakerName = "Nenek",
                                    dialogueText = "Terima kasih, cucuku. Ambil kapak di gudang samping rumah untuk menebang kayu manis, lalu siapkan api unggun agar kita bisa memasak daging.",
                                    cameraType = DialogueCameraType.NPC
                                },
                                new DialogueNode
                                {
                                    speakerName = "Wirabaya",
                                    dialogueText = "Siap, Nek! Aku segera ambil kapaknya di gudang.",
                                    cameraType = DialogueCameraType.Player,
                                    endDialogueAfterThis = true
                                }
                            }
                        }
                    }
                }
            };
            EditorUtility.SetDirty(nenekDlg);
            DialogueData nenekSetelahMakanDlg = AssetDatabase.LoadAssetAtPath<DialogueData>("Assets/ScriptableObject/Quests/QAct1Prototype/Act1Prototype 2.asset");
            AssetDatabase.SaveAssets();

            // Update active QuestManager & QuestDatabase (Quest 1 -> Cari Babi -> Makan Hari ini -> Obat Penawar / Dialog Nenek ke-2)
            var questManagers = UnityEngine.Object.FindObjectsByType<QuestManager>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            QuestManager activeQm = null;
            foreach (var qm in questManagers)
            {
                if (qm.gameObject.activeInHierarchy) { activeQm = qm; break; }
            }
            if (activeQm != null)
            {
                Undo.RecordObject(activeQm, "Configure QuestManager for Intro start");
                activeQm.autoStartQuest = null; // Dimulai oleh Alur1IntroSequence setelah cutscene & Chapter 1 banner
                EditorUtility.SetDirty(activeQm);

                var qdb = activeQm.GetComponent<QuestDatabase>();
                if (qdb != null)
                {
                    var q2 = AssetDatabase.LoadAssetAtPath<QuestData>("Assets/ScriptableObject/Quests/QAct1Prototype/QAct1Prototype 2.asset");
                    var q3 = AssetDatabase.LoadAssetAtPath<QuestData>("Assets/ScriptableObject/Quests/QAct1Prototype/QAct1Prototype 3.asset");
                    var q4 = AssetDatabase.LoadAssetAtPath<QuestData>("Assets/ScriptableObject/Quests/QAct1Prototype/QAct1Prototype 4.asset");
                    Undo.RecordObject(qdb, "Assign QAlur1_Quest1 and Act1 quests to QuestDatabase");
                    qdb.allQuests = new List<QuestData> { q1 };
                    if (q2 != null) qdb.allQuests.Add(q2);
                    if (q3 != null) qdb.allQuests.Add(q3);
                    if (q4 != null) qdb.allQuests.Add(q4);
                    EditorUtility.SetDirty(qdb);
                }
                actions.Add($"QuestManager autoStartQuest=null (delegated to Alur1IntroSequence), QuestDatabase count={activeQm.GetComponent<QuestDatabase>()?.allQuests?.Count}");
            }

            // Configure CuttableTree aktif: Pohon tebang (3 kayu) & Pohon tebang (2) (2 kayu) => total 5 kayu
            var allTrees = UnityEngine.Object.FindObjectsByType<CuttableTree>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            int treeUpdated = 0;
            foreach (var tr in allTrees)
            {
                if (!tr.gameObject.activeInHierarchy) continue;
                if (tr.name == "Pohon tebang")
                {
                    Undo.RecordObject(tr, "Set Pohon tebang drop=3 & objectiveIdOnFell");
                    tr.dropAmount = 3;
                    tr.objectiveIdOnFell = "obj_TebangPohon";
                    EditorUtility.SetDirty(tr);
                    treeUpdated++;
                }
                else if (tr.name == "Pohon tebang (2)")
                {
                    Undo.RecordObject(tr, "Set Pohon tebang (2) drop=2 & objectiveIdOnFell");
                    tr.dropAmount = 2;
                    tr.objectiveIdOnFell = "obj_TebangPohon";
                    EditorUtility.SetDirty(tr);
                    treeUpdated++;
                }
            }
            actions.Add($"Updated {treeUpdated} active CuttableTrees (Pohon tebang=3, Pohon tebang (2)=2 => total 5 wood, objectiveIdOnFell=obj_TebangPohon)");

            // Configure CampfireBuilder: hologram langsung muncul setelah tebang 1 pohon & pasang kayu bertahap + zona damage api final!
            var campfireGo = FindAnyByName("CampfireBuilder");
            if (campfireGo != null)
            {
                var cb = campfireGo.GetComponent<CampfireBlueprint>();
                if (cb != null)
                {
                    Undo.RecordObject(cb, "Campfire appear after 1 tree & partial build");
                    cb.requireObjectiveId = "obj_TebangPohon";
                    cb.requireObjectiveMinProgress = 1;
                    cb.completeObjectiveId = "obj_BuatCampfire";
                    cb.progressPerPiece = true;
                    cb.requireAndConsumeHeldWood = true;
                    cb.requiredWoodKeyword = "kayu";
                    EditorUtility.SetDirty(cb);

                    // Pasang CampfireDamageZone di titik pusat api pada FinalMesh agar player terkena damage jika terlalu dekat api
                    if (cb.finalCampfire != null)
                    {
                        // Tentukan titik pusat api dunia (dari child ParticleSystem nyala api, fallback ke posisi CampfireBuilder)
                        Vector3 fireCenterWorld = campfireGo.transform.position;
                        var pss = cb.finalCampfire.GetComponentsInChildren<ParticleSystem>(true);
                        if (pss != null && pss.Length > 0)
                        {
                            Vector3 sum = Vector3.zero;
                            int cnt = 0;
                            foreach (var ps in pss)
                            {
                                if (ps.name.IndexOf("Fire", StringComparison.OrdinalIgnoreCase) >= 0)
                                {
                                    sum += ps.transform.position;
                                    cnt++;
                                }
                            }
                            if (cnt > 0) fireCenterWorld = sum / cnt;
                        }

                        var existingDmg = cb.finalCampfire.GetComponent<CampfireDamageZone>();
                        if (existingDmg != null) Undo.DestroyObjectImmediate(existingDmg);

                        Transform dmgTr = cb.finalCampfire.transform.Find("FireDamageTrigger");
                        GameObject dmgGo;
                        if (dmgTr == null)
                        {
                            dmgGo = new GameObject("FireDamageTrigger");
                            Undo.RegisterCreatedObjectUndo(dmgGo, "Create FireDamageTrigger");
                            dmgGo.transform.SetParent(cb.finalCampfire.transform, true);
                        }
                        else
                        {
                            dmgGo = dmgTr.gameObject;
                        }
                        Undo.RecordObject(dmgGo.transform, "Position FireDamageTrigger on flames");
                        dmgGo.transform.position = fireCenterWorld;

                        var dmgZone = dmgGo.GetComponent<CampfireDamageZone>();
                        if (dmgZone == null) dmgZone = Undo.AddComponent<CampfireDamageZone>(dmgGo);
                        Undo.RecordObject(dmgZone, "Configure CampfireDamageZone");
                        dmgZone.damageRadius = 1.35f;
                        dmgZone.maxHeightOffset = 2.0f;
                        dmgZone.damagePerTick = 10f;
                        dmgZone.damageInterval = 0.85f;
                        dmgZone.burnWarningText = "Terlalu dekat api unggun!";
                        EditorUtility.SetDirty(dmgZone);
                        actions.Add($"Configured CampfireDamageZone at {fireCenterWorld} (radius=1.35m, dmg=10/0.85s when lit)");
                    }
                }
                var cfIo = campfireGo.GetComponent<InteractObject>();
                if (cfIo != null)
                {
                    Undo.RecordObject(cfIo, "Campfire InteractObject require >= 1 obj_TebangPohon");
                    cfIo.objectiveId = "";
                    cfIo.requireCompletedObjectiveId = "obj_TebangPohon";
                    cfIo.requireMinObjectiveProgress = 1;
                    EditorUtility.SetDirty(cfIo);
                }
                actions.Add("CampfireBuilder hologram unlocks right after 1 tree fell (partial wood placement active)");
            }

            // Kunci interaksi NPC_Nenek & sekat ruangan Nenek (floor.002) dengan Collider sementara ("tunggu nanti")
            var nenek = FindAnyByName("NPC_Nenek");
            if (nenek != null)
            {
                Vector3 nPos = nenek.transform.position;
                if (nPos.z > 25.25f)
                {
                    Vector3 clearPos = new Vector3(-449.35f, nPos.y, 24.75f);
                    if (Physics.Raycast(new Vector3(clearPos.x, 36.5f, clearPos.z), Vector3.down, out RaycastHit nfHit, 6f, (1 << 11) | (1 << 13)))
                    {
                        clearPos.y = nfHit.point.y + 0.02f;
                    }
                    Undo.RecordObject(nenek.transform, "Move NPC_Nenek slightly off back wall");
                    nenek.transform.position = clearPos;
                    actions.Add($"Moved NPC_Nenek off back wall walls.005: {nPos} -> {clearPos}");
                }

                var nCamTr = FindChildRecursive(nenek.transform, "NpcDialogueCam");
                if (nCamTr != null)
                {
                    var nCol = nCamTr.GetComponent<CinemachineCollider>();
                    if (nCol == null) nCol = Undo.AddComponent<CinemachineCollider>(nCamTr.gameObject);
                    Undo.RecordObject(nCol, "Enable CinemachineCollider on NpcDialogueCam");
                    nCol.enabled = true;
                    nCol.m_CollideAgainst = (1 << 12);
                    nCol.m_IgnoreTag = "Player";
                    nCol.m_MinimumDistanceFromTarget = 0.45f;
                    nCol.m_Strategy = CinemachineCollider.ResolutionStrategy.PullCameraForward;
                    nCol.m_AvoidObstacles = true;
                    EditorUtility.SetDirty(nCol);
                }

                var nDlg = nenek.GetComponent<NPCDialogueTrigger>();
                if (nDlg != null)
                {
                    Undo.RecordObject(nDlg, "Wire NPC_Nenek Opening & Meat Followup Dialogues");
                    nDlg.dialogue = nenekDlg;
                    nDlg.completeObjectiveIdOnEnd = "obj_BicaraNenek1";
                    nDlg.savedPath = new List<int>();
                    ClearPersistentCalls(nDlg.onDialogueEnd);
                    if (nenekSetelahMakanDlg != null)
                    {
                        nDlg.stageOverrides = new[]
                        {
                            new NPCDialogueTrigger.QuestDialogueOverride
                            {
                                requiredActiveObjectiveId = "obj_BicaraNenek2",
                                dialogue = nenekSetelahMakanDlg,
                                completeObjectiveIdOnEnd = "obj_BicaraNenek2"
                            }
                        };
                    }
                    if (tpc != null)
                    {
                        var dCam = FindChildRecursive(tpc.transform, "DialogueCam")?.GetComponent<CinemachineVirtualCameraBase>();
                        var cCam = FindChildRecursive(tpc.transform, "MainChoiceCam")?.GetComponent<CinemachineVirtualCameraBase>();
                        if (dCam != null) nDlg.playerCamera = dCam;
                        if (cCam != null) nDlg.choiceCamera = cCam;
                    }
                    EditorUtility.SetDirty(nDlg);
                }
                var nIo = nenek.GetComponent<InteractObject>();
                if (nIo != null)
                {
                    Undo.RecordObject(nIo, "Unlock NPC_Nenek interaction for Quest 1 & Quest 4");
                    nIo.interactionText = "Bicara dengan Nenek";
                    nIo.objectiveId = "";
                    nIo.requireCompletedObjectiveId = "";
                    nIo.requireMinObjectiveProgress = 0;
                    nIo.enabled = true;
                    EditorUtility.SetDirty(nIo);
                }
                foreach (var c in nenek.GetComponents<Collider>())
                {
                    if (c.isTrigger && !c.enabled)
                    {
                        Undo.RecordObject(c, "Enable NPC_Nenek interact trigger");
                        c.enabled = true;
                        EditorUtility.SetDirty(c);
                    }
                }
                actions.Add("Unlocked NPC_Nenek interaction (Act1_Alur1_NenekAwal -> obj_BicaraNenek1, Act1Prototype 2 -> obj_BicaraNenek2)");
            }

            if (house != null)
            {
                SetupNenekRoomBlocker(house.transform, actions);
            }

            // ------------------------------------------------------------------
            // 5. Build ChapterBannerUI, IntroDoorCamera, & Alur1IntroManager
            // ------------------------------------------------------------------
            ChapterBannerUI bannerComp = SetupChapterBannerUI(actions);

            Vector3 doorCenter = new Vector3(-446.203f, 34.967f, 18.564f);
            Vector3 doorFwd = new Vector3(0.165f, 0f, -0.986f).normalized;
            Vector3 doorRight = new Vector3(-0.986f, 0f, -0.165f).normalized;
            if (activeDoor != null)
            {
                var dmr = activeDoor.GetComponent<MeshRenderer>();
                doorCenter = dmr != null ? dmr.bounds.center : activeDoor.position;
                doorFwd = new Vector3(activeDoor.forward.x, 0f, activeDoor.forward.z).normalized;
                doorRight = new Vector3(activeDoor.right.x, 0f, activeDoor.right.z).normalized;
            }

            // Hitung waypoint ground nyata dengan raycast ke lantai rumah & Terrain
            // finishOutsidePosition = 5.2m di luar pintu agar kamera follow (~3.8m di belakang player) benar-benar bebas dari pintu & tembok
            int groundAndFloorMask = (1 << 11) | (1 << 13);
            Vector3 pStart = SnapToGround(doorCenter - doorFwd * 1.15f, groundAndFloorMask, 34.00f);
            Vector3 pMid = SnapToGround(doorCenter + doorFwd * 1.10f, groundAndFloorMask, 33.97f);
            Vector3 pEnd = SnapToGround(doorCenter + doorFwd * 5.20f, groundAndFloorMask, 33.85f);

            // Buat IntroDoorCamera
            CinemachineVirtualCamera introVcam = SetupIntroCamera(uiSysRoot != null ? uiSysRoot.transform : null, doorCenter, doorFwd, doorRight, actions);

            // Buat/Update Alur1IntroManager di GameManager
            var activeGm = activeQm != null ? activeQm.transform.parent : null;
            GameObject introMgrGo = FindAnyByName("Alur1IntroManager");
            if (introMgrGo == null)
            {
                introMgrGo = new GameObject("Alur1IntroManager");
                Undo.RegisterCreatedObjectUndo(introMgrGo, "Create Alur1IntroManager");
                if (activeGm != null) introMgrGo.transform.SetParent(activeGm, false);
            }

            var introSeq = introMgrGo.GetComponent<Alur1IntroSequence>();
            if (introSeq == null) introSeq = Undo.AddComponent<Alur1IntroSequence>(introMgrGo);
            Undo.RecordObject(introSeq, "Configure Alur1IntroSequence");
            introSeq.playerTransform = tpc != null ? tpc.transform : null;
            introSeq.houseDoor = doorComp;
            introSeq.introCamera = introVcam;
            introSeq.introCameraPriority = 100;
            introSeq.gameplayFollowCamera = activeFollowVcam;
            introSeq.fadeOutDuration = 0.45f;
            introSeq.fadeInDuration = 0.45f;
            introSeq.postCutsceneCameraPitch = 12f;
            introSeq.startInsidePosition = pStart;
            introSeq.walkOutWaypoint = pMid;
            introSeq.finishOutsidePosition = pEnd;
            introSeq.walkSpeed = 1.95f;
            introSeq.preOpenDelay = 0.45f;
            introSeq.afterOpenWait = 0.45f;
            introSeq.closeDoorAfterExit = true;
            introSeq.chapterBanner = bannerComp;
            introSeq.questManager = activeQm;
            introSeq.questUI = activeQm != null ? activeQm.GetComponent<QuestUI>() : null;
            introSeq.firstQuest = q1;
            introSeq.questDelayAfterChapterBanner = 0.55f;
            introSeq.playOnStart = true;

            // Sembunyikan teks Objective placeholder di Editor & Frame 0 juga
            var activeQuestUi = activeQm != null ? activeQm.GetComponent<QuestUI>() : null;
            if (activeQuestUi != null)
            {
                if (activeQuestUi.titleText != null)
                {
                    Undo.RecordObject(activeQuestUi.titleText.gameObject, "Hide TitleText initially");
                    activeQuestUi.titleText.gameObject.SetActive(false);
                }
                if (activeQuestUi.objectiveText != null)
                {
                    Undo.RecordObject(activeQuestUi.objectiveText.gameObject, "Hide ObjectiveText initially");
                    activeQuestUi.objectiveText.gameObject.SetActive(false);
                }
            }

            var hudList = new List<GameObject>();
            var nonDlg = FindAnyByName("NonDialogue");
            if (nonDlg != null)
            {
                foreach (string hudName in new[] { "BloodOverlay", "Stamina", "Crosshair" })
                {
                    var ch = nonDlg.transform.Find(hudName);
                    if (ch != null) hudList.Add(ch.gameObject);
                }
                var pressChild = nonDlg.transform.Find("PressText");
                if (pressChild != null && pressChild.gameObject.activeSelf)
                {
                    Undo.RecordObject(pressChild.gameObject, "Hide PressText initially");
                    pressChild.gameObject.SetActive(false);
                }
            }
            var subPanelGo = FindAnyByName("SubtitlePanel");
            if (subPanelGo != null && subPanelGo.activeSelf)
            {
                Undo.RecordObject(subPanelGo, "Hide SubtitlePanel initially");
                subPanelGo.SetActive(false);
            }
            var treeMiniGo = FindAnyByName("TreeMinigame");
            if (treeMiniGo != null && treeMiniGo.activeSelf)
            {
                Undo.RecordObject(treeMiniGo, "Hide TreeMinigame initially");
                treeMiniGo.SetActive(false);
            }
            introSeq.gameplayHudElements = hudList.ToArray();
            EditorUtility.SetDirty(introSeq);
            actions.Add($"Configured Alur1IntroSequence (start={pStart} -> mid={pMid} -> end={pEnd}, HUD count={hudList.Count}, stray UI hidden)");

            // Jalankan ekstensi setup Alur 1: Font Aksara Jawa SDF, RegionDiscoveryUI GoW, Gantungan Kapak & Pedang Gudang, 4TH WALL Cutscene Hutan, Babi Hutan & Masak Api Unggun
            Alur1ExtendedWiring.ApplyExtendedSetup(actions, activeQm, tpc, activeFollowVcam, keptKapak, q1);

            Undo.CollapseUndoOperations(undoGroup);
            EditorSceneManager.MarkSceneDirty(scene);
            if (!string.IsNullOrEmpty(scene.path) && scene.path.EndsWith("Alur 1.unity", StringComparison.OrdinalIgnoreCase))
            {
                EditorSceneManager.SaveScene(scene);
                actions.Add($"Saved {scene.path}");
            }

            var sb = new StringBuilder();
            sb.Append("{\"status\":\"ok\",");
            sb.Append($"\"scene\":\"{Esc(scene.name)}\",");
            sb.Append("\"actions\":[");
            for (int i = 0; i < actions.Count; i++)
            {
                if (i > 0) sb.Append(",");
                sb.Append($"\"{Esc(actions[i])}\"");
            }
            sb.Append("]}");
            return sb.ToString();
        }

        private static GameObject BuildSpawnKapakPrefab(Transform sourceHandKapak, ItemData axeData, string outputPath)
        {
            Mesh kapakMesh = null;
            Material[] kapakMats = null;
            Vector3 worldScale = new Vector3(0.22f, 0.30f, 0.22f);

            if (sourceHandKapak != null)
            {
                var mf = sourceHandKapak.GetComponentInChildren<MeshFilter>(true);
                var mr = sourceHandKapak.GetComponentInChildren<MeshRenderer>(true);
                if (mf != null) kapakMesh = mf.sharedMesh;
                if (mr != null) kapakMats = mr.sharedMaterials;
                Vector3 ls = sourceHandKapak.lossyScale;
                if (ls.x > 0.05f && ls.y > 0.05f && ls.z > 0.05f) worldScale = ls;
            }

            if (kapakMesh == null)
            {
                var fallback = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/8-13-2026/kapaks (1).prefab");
                if (fallback != null)
                {
                    var mf = fallback.GetComponentInChildren<MeshFilter>(true);
                    var mr = fallback.GetComponentInChildren<MeshRenderer>(true);
                    if (mf != null) kapakMesh = mf.sharedMesh;
                    if (mr != null) kapakMats = mr.sharedMaterials;
                }
            }

            if (kapakMesh == null) return null;

            GameObject tempRoot = new GameObject("SpawnKapak");
            try
            {
                int interactLayer = LayerMask.NameToLayer("Interactable");
                if (interactLayer < 0) interactLayer = 7;
                tempRoot.layer = interactLayer;
                var rb = tempRoot.AddComponent<Rigidbody>();
                rb.mass = 1f;
                rb.useGravity = true;
                rb.isKinematic = false;

                var rootBox = tempRoot.AddComponent<BoxCollider>();
                rootBox.isTrigger = true;

                var visualsGo = new GameObject("Visuals");
                visualsGo.layer = 0;
                visualsGo.transform.SetParent(tempRoot.transform, false);

                var visualMeshGo = new GameObject("Visual");
                visualMeshGo.layer = 0;
                visualMeshGo.transform.SetParent(visualsGo.transform, false);

                // Sedikit diperjelas (1.35x ukuran tangan) agar mudah dilihat di lantai rumah saat pencarian Quest 1
                Vector3 dropScale = worldScale * 1.35f;
                Quaternion tiltRot = Quaternion.Euler(15f, 0f, -35f);
                visualMeshGo.transform.localScale = dropScale;
                visualMeshGo.transform.localRotation = tiltRot;

                var vmf = visualMeshGo.AddComponent<MeshFilter>();
                vmf.sharedMesh = kapakMesh;
                var vmr = visualMeshGo.AddComponent<MeshRenderer>();
                if (kapakMats != null && kapakMats.Length > 0) vmr.sharedMaterials = kapakMats;

                Bounds rawB = kapakMesh.bounds;
                Vector3 scaledCenter = Vector3.Scale(rawB.center, dropScale);
                visualMeshGo.transform.localPosition = -(tiltRot * scaledCenter);

                Vector3 scaledSize = Vector3.Scale(rawB.size, dropScale);
                rootBox.center = new Vector3(0f, axeData.floatHeightOffset, 0f);
                rootBox.size = new Vector3(2.2f, 1.6f, 2.2f);

                // Tanpa VFX_Render_Particles_Always_On_Top agar tidak memancarkan cahaya menembus tembok
                var dropped = tempRoot.AddComponent<DroppedItem>();
                dropped.itemData = axeData;
                dropped.amount = 1;
                dropped.visualsContainer = visualsGo.transform;
                dropped.groundLayer = (1 << 11) | (1 << 13);
                dropped.requireInteractToPickup = true;

                var dropSo = new SerializedObject(dropped);
                dropSo.FindProperty("rb").objectReferenceValue = rb;
                dropSo.ApplyModifiedPropertiesWithoutUndo();

                var axeIo = tempRoot.AddComponent<InteractObject>();
                axeIo.interactionText = "Tekan F untuk Ambil Kapak";
                axeIo.useAreaTrigger = true;
                axeIo.allowBothRaycastAndTrigger = true;
                axeIo.objectiveId = "";
                axeIo.requireCompletedObjectiveId = "";
                axeIo.requireAxe = false;
                axeIo.useMinigame = false;
                if (axeIo.onInteract == null) axeIo.onInteract = new UnityEvent();
                ClearPersistentCalls(axeIo.onInteract);
                UnityEventTools.AddVoidPersistentListener(axeIo.onInteract, dropped.TryInteractPickup);

                return PrefabUtility.SaveAsPrefabAsset(tempRoot, outputPath);
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(tempRoot);
            }
        }

        private static Vector3 ComputeGudangKapakSpot()
        {
            var gudang = FindAnyByName("Gudang");
            if (gudang != null)
            {
                Transform floor3 = FindChildRecursive(gudang.transform, "floor.003");
                if (floor3 != null)
                {
                    var mr = floor3.GetComponent<Renderer>();
                    var col = floor3.GetComponent<Collider>();
                    Bounds b = col != null ? col.bounds : (mr != null ? mr.bounds : new Bounds(new Vector3(-436.62f, 33.90f, 25.21f), new Vector3(4f, 0.2f, 4f)));
                    Vector3[] candidates = new[]
                    {
                        new Vector3(-436.85f, b.center.y + 1.5f, 23.85f),
                        new Vector3(-436.25f, b.center.y + 1.5f, 23.60f),
                        new Vector3(b.center.x - 0.6f, b.center.y + 1.5f, b.center.z - 1.1f),
                        new Vector3(b.center.x, b.center.y + 1.5f, b.center.z)
                    };
                    foreach (var cand in candidates)
                    {
                        if (Physics.Raycast(cand, Vector3.down, out RaycastHit hit, 4f))
                        {
                            if (hit.collider.transform == floor3 || hit.collider.transform.IsChildOf(gudang.transform))
                            {
                                Vector3 spot = hit.point + Vector3.up * 0.08f;
                                bool blocked = false;
                                foreach (var c in Physics.OverlapSphere(spot + Vector3.up * 0.45f, 0.35f))
                                {
                                    if (c.transform == floor3 || c.isTrigger) continue;
                                    blocked = true;
                                    break;
                                }
                                if (!blocked) return spot;
                            }
                        }
                    }
                }
            }
            Vector3 fallback = new Vector3(-436.85f, 34.0f, 23.85f);
            if (Physics.Raycast(new Vector3(fallback.x, 36.5f, fallback.z), Vector3.down, out RaycastHit fbHit, 6f, (1 << 11) | (1 << 13)))
            {
                fallback.y = fbHit.point.y + 0.08f;
            }
            return fallback;
        }

        private static void SetupNenekRoomBlocker(Transform houseRoot, List<string> actions)
        {
            if (houseRoot == null) return;
            Transform existing = houseRoot.Find("NenekRoomBlocker");
            if (existing != null && existing.gameObject.activeSelf)
            {
                Undo.RecordObject(existing.gameObject, "Disable NenekRoomBlocker");
                existing.gameObject.SetActive(false);
                EditorUtility.SetDirty(existing.gameObject);
                actions.Add("Disabled NenekRoomBlocker so player can enter Nenek's room for Quest 1 dialogue");
            }
            else
            {
                actions.Add("Nenek's room open (NenekRoomBlocker absent or already disabled)");
            }
        }

        private static ChapterBannerUI SetupChapterBannerUI(List<string> actions)
        {
            var questUi = UnityEngine.Object.FindFirstObjectByType<QuestUI>(FindObjectsInactive.Include);
            Transform canvasTrans = (questUi != null && questUi.titleText != null)
                ? questUi.titleText.canvas?.transform
                : FindAnyByName("Canvas")?.transform;
            if (canvasTrans == null) return null;

            TMP_FontAsset gameFont = (questUi != null && questUi.titleText != null) ? questUi.titleText.font : null;

            Transform existing = canvasTrans.Find("ChapterBannerUI");
            GameObject bannerGo;
            if (existing != null)
            {
                bannerGo = existing.gameObject;
                for (int i = bannerGo.transform.childCount - 1; i >= 0; i--)
                    Undo.DestroyObjectImmediate(bannerGo.transform.GetChild(i).gameObject);
            }
            else
            {
                bannerGo = new GameObject("ChapterBannerUI", typeof(RectTransform), typeof(CanvasGroup));
                Undo.RegisterCreatedObjectUndo(bannerGo, "Create ChapterBannerUI");
                bannerGo.transform.SetParent(canvasTrans, false);
            }

            var rt = bannerGo.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 1f);
            rt.anchorMax = new Vector2(0.5f, 1f);
            rt.pivot = new Vector2(0.5f, 1f);
            rt.anchoredPosition = new Vector2(0f, -55f);
            rt.sizeDelta = new Vector2(720f, 132f);

            var cg = bannerGo.GetComponent<CanvasGroup>();
            if (cg == null) cg = bannerGo.AddComponent<CanvasGroup>();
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

            TextMeshProUGUI lblTmp = CreateBannerText(bannerGo.transform, "ChapterLabel", new Vector2(0f, -12f), new Vector2(640f, 26f), 17f, new Color(0.92f, 0.76f, 0.42f, 1f), FontStyles.Bold, gameFont);
            TextMeshProUGUI titleTmp = CreateBannerText(bannerGo.transform, "ChapterTitle", new Vector2(0f, -52f), new Vector2(680f, 42f), 31f, Color.white, FontStyles.Bold, gameFont);
            TextMeshProUGUI subTmp = CreateBannerText(bannerGo.transform, "ChapterSubtitle", new Vector2(0f, -96f), new Vector2(680f, 24f), 16f, new Color(0.86f, 0.86f, 0.86f, 0.92f), FontStyles.Normal, gameFont);

            var aud = bannerGo.GetComponent<AudioSource>();
            if (aud == null) aud = bannerGo.AddComponent<AudioSource>();
            aud.playOnAwake = false;
            aud.spatialBlend = 0f;

            var uiComp = bannerGo.GetComponent<ChapterBannerUI>();
            if (uiComp == null) uiComp = bannerGo.AddComponent<ChapterBannerUI>();
            uiComp.canvasGroup = cg;
            uiComp.chapterLabelText = lblTmp;
            uiComp.chapterTitleText = titleTmp;
            uiComp.chapterSubtitleText = subTmp;
            uiComp.dividerLine = lineImg;
            uiComp.audioSource = aud;
            uiComp.notifyClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Essential UI SFX/Audio/notify_01.wav");
            uiComp.defaultChapterLabel = "CHAPTER 1";
            uiComp.defaultChapterTitle = "PERAPIAN DI TEPI HUTAN";
            uiComp.defaultChapterSubtitle = "Mulai petualangan dari rumah Nenek";

            EditorUtility.SetDirty(bannerGo);
            actions.Add("Created ChapterBannerUI inside Canvas");
            return uiComp;
        }

        private static TextMeshProUGUI CreateBannerText(Transform parent, string name, Vector2 topOffset, Vector2 size, float fontSize, Color color, FontStyles style, TMP_FontAsset font)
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

        private static CinemachineVirtualCamera SetupIntroCamera(Transform parent, Vector3 doorCenter, Vector3 doorFwd, Vector3 doorRight, List<string> actions)
        {
            GameObject camGo = FindAnyByName("IntroDoorCamera");
            if (camGo == null)
            {
                camGo = new GameObject("IntroDoorCamera");
                Undo.RegisterCreatedObjectUndo(camGo, "Create IntroDoorCamera");
                if (parent != null) camGo.transform.SetParent(parent, true);
            }

            Vector3 camPos = doorCenter + doorFwd * 6.2f + doorRight * 2.0f + Vector3.up * 1.15f;
            Vector3 lookTarget = doorCenter + doorFwd * 1.8f + Vector3.up * 0.70f;
            Undo.RecordObject(camGo.transform, "Position IntroDoorCamera");
            camGo.transform.position = camPos;
            camGo.transform.rotation = Quaternion.LookRotation((lookTarget - camPos).normalized);

            var vcam = camGo.GetComponent<CinemachineVirtualCamera>();
            if (vcam == null) vcam = Undo.AddComponent<CinemachineVirtualCamera>(camGo);
            Undo.RecordObject(vcam, "Configure IntroDoorCamera");
            vcam.m_Priority = 100;
            vcam.m_Lens.FieldOfView = 46f;
            vcam.Follow = null;
            vcam.LookAt = null;
            EditorUtility.SetDirty(vcam);
            actions.Add($"Configured IntroDoorCamera (Priority=100) at {camPos} looking at porch/doorway");
            return vcam;
        }

        private static Vector3 SnapToGround(Vector3 pos, int layerMask, float fallbackY)
        {
            if (Physics.Raycast(new Vector3(pos.x, fallbackY + 3f, pos.z), Vector3.down, out RaycastHit hit, 8f, layerMask))
            {
                return new Vector3(pos.x, hit.point.y, pos.z);
            }
            return new Vector3(pos.x, fallbackY, pos.z);
        }

        private static void ClearPersistentCalls(UnityEvent evt)
        {
            if (evt == null) return;
            for (int i = evt.GetPersistentEventCount() - 1; i >= 0; i--)
            {
                UnityEventTools.RemovePersistentListener(evt, i);
            }
        }

        private static void EnsureFolder(string assetFolderPath)
        {
            string[] parts = assetFolderPath.Split('/');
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
    }
}
#endif
