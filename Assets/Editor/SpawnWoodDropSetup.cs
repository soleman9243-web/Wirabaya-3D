using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Wirabaya.EditorTools
{
    public static class SpawnWoodDropSetup
    {
        private const string PrefabOutputPath = "Assets/Prefabs/Items/SpawnWood.prefab";
        private const string WoodItemDataPath = "Assets/ScriptableObject/Items/Prototype/Item_WoodPrototype.asset";
        private const string FallbackPineWoodPath = "Assets/ENV TDD/tree/pineTree.017.prefab";
        private const string DropSparkleVfxPath = "Assets/Vefects/Render Particles Always On Top/VFX/Particles/VFX_Render_Particles_Always_On_Top_01.prefab";

        [MenuItem("Wirabaya/Items/Setup SpawnWood & CuttableTrees")]
        public static void RunMenuSetup()
        {
            string report = ApplySetup();
            Debug.Log("[SpawnWoodDropSetup] " + report);
        }

        [MenuItem("Wirabaya/Items/Replace Hand Wood Visual")]
        public static void RunHandWoodMenuSetup()
        {
            string report = ApplyHandWoodSetup();
            Debug.Log("[SpawnWoodDropSetup] " + report);
        }

        public static string ApplyHandWoodSetup()
        {
            if (EditorApplication.isPlaying)
            {
                return "{\"status\":\"error\",\"error\":\"Unity sedang dalam Play Mode. Hentikan Play Mode terlebih dahulu agar perubahan tersimpan permanen.\"}";
            }

            PlayerItemController pic = Object.FindAnyObjectByType<PlayerItemController>(FindObjectsInactive.Include);
            if (pic == null || pic.rightHandItemContainer == null)
            {
                return "{\"status\":\"error\",\"error\":\"PlayerItemController atau rightHandItemContainer tidak ditemukan di scene aktif.\"}";
            }

            GameObject spawnPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabOutputPath);
            Mesh woodMesh = null;
            Material[] woodMaterials = null;

            if (spawnPrefab != null)
            {
                Transform prefabVisual = spawnPrefab.transform.Find("Visuals/Visual");
                if (prefabVisual != null)
                {
                    MeshFilter pmf = prefabVisual.GetComponent<MeshFilter>();
                    MeshRenderer pmr = prefabVisual.GetComponent<MeshRenderer>();
                    if (pmf != null) woodMesh = pmf.sharedMesh;
                    if (pmr != null) woodMaterials = pmr.sharedMaterials;
                }
            }

            if (woodMesh == null)
            {
                GameObject fallbackObj = AssetDatabase.LoadAssetAtPath<GameObject>(FallbackPineWoodPath);
                if (fallbackObj != null)
                {
                    MeshFilter fmf = fallbackObj.GetComponent<MeshFilter>();
                    MeshRenderer fmr = fallbackObj.GetComponent<MeshRenderer>();
                    if (fmf != null) woodMesh = fmf.sharedMesh;
                    if (woodMaterials == null && fmr != null) woodMaterials = fmr.sharedMaterials;
                }
            }

            if (woodMesh == null)
            {
                return "{\"status\":\"error\",\"error\":\"Mesh pineTree.017 tidak ditemukan di SpawnWood.prefab maupun fallback.\"}";
            }

            Transform handContainer = pic.rightHandItemContainer;
            var woodChildren = new List<Transform>();
            for (int i = 0; i < handContainer.childCount; i++)
            {
                Transform ch = handContainer.GetChild(i);
                if (ch.name == "Wood")
                {
                    woodChildren.Add(ch);
                }
            }

            GameObject woodRoot;
            Vector3 targetLocalPos = new Vector3(-0.419f, 0.235f, 0.058f);
            Quaternion targetLocalRot = Quaternion.Euler(0f, 71.27f, 0f);

            if (woodChildren.Count > 0)
            {
                woodRoot = woodChildren[0].gameObject;
                Undo.RecordObject(woodRoot.transform, "Update Hand Wood Root Transform");
                targetLocalPos = woodRoot.transform.localPosition;
                targetLocalRot = woodRoot.transform.localRotation;

                // Hapus duplikat objek Wood berlebih di container tangan agar Find("Wood") konsisten
                for (int i = woodChildren.Count - 1; i >= 1; i--)
                {
                    Undo.DestroyObjectImmediate(woodChildren[i].gameObject);
                }
            }
            else
            {
                woodRoot = new GameObject("Wood");
                Undo.RegisterCreatedObjectUndo(woodRoot, "Create Hand Wood Root");
                woodRoot.transform.SetParent(handContainer, false);
            }

            woodRoot.layer = handContainer.gameObject.layer;
            woodRoot.transform.localPosition = targetLocalPos;
            woodRoot.transform.localRotation = targetLocalRot;
            woodRoot.transform.localScale = Vector3.one;

            // Bersihkan komponen mesh/collider lama di root Wood dan pakai child Visual agar pivot pusat tepat di genggaman
            Collider oldCol = woodRoot.GetComponent<Collider>();
            if (oldCol != null) Undo.DestroyObjectImmediate(oldCol);
            MeshRenderer oldMr = woodRoot.GetComponent<MeshRenderer>();
            if (oldMr != null) Undo.DestroyObjectImmediate(oldMr);
            MeshFilter oldMf = woodRoot.GetComponent<MeshFilter>();
            if (oldMf != null) Undo.DestroyObjectImmediate(oldMf);

            for (int i = woodRoot.transform.childCount - 1; i >= 0; i--)
            {
                Undo.DestroyObjectImmediate(woodRoot.transform.GetChild(i).gameObject);
            }

            GameObject visualGo = new GameObject("Visual");
            Undo.RegisterCreatedObjectUndo(visualGo, "Create Hand Wood Visual");
            visualGo.layer = woodRoot.layer;
            visualGo.transform.SetParent(woodRoot.transform, false);

            // Skala 0.72 di dalam Wirabaya_Idle (0.325) -> ~39.4cm x 8.7cm x 4.4cm di dunia (pas dengan ukuran genggaman lama)
            Vector3 handMeshLocalScale = new Vector3(0.72f, 0.72f, 0.72f);
            Quaternion alignLengthToZ = Quaternion.Euler(90f, 0f, 0f);
            visualGo.transform.localScale = handMeshLocalScale;
            visualGo.transform.localRotation = alignLengthToZ;

            MeshFilter mf = visualGo.AddComponent<MeshFilter>();
            mf.sharedMesh = woodMesh;
            MeshRenderer mr = visualGo.AddComponent<MeshRenderer>();
            if (woodMaterials != null && woodMaterials.Length > 0)
            {
                mr.sharedMaterials = woodMaterials;
            }

            Bounds rawBounds = woodMesh.bounds;
            Vector3 scaledCenter = Vector3.Scale(rawBounds.center, handMeshLocalScale);
            visualGo.transform.localPosition = -(alignLengthToZ * scaledCenter);

            woodRoot.SetActive(true);
            Vector3 worldSize = mr.bounds.size;

            Undo.RecordObject(woodRoot, "Hide Hand Wood At Rest");
            woodRoot.SetActive(false);

            EditorUtility.SetDirty(woodRoot);
            EditorSceneManager.MarkSceneDirty(woodRoot.scene);
            Selection.activeGameObject = woodRoot;
            return $"{{\"status\":\"ok\",\"woodPath\":\"{EscapeJson(GetHierarchyPath(woodRoot.transform))}\",\"mesh\":\"{EscapeJson(woodMesh.name)}\",\"worldSize\":[{worldSize.x:F3},{worldSize.y:F3},{worldSize.z:F3}],\"removedDuplicates\":{Mathf.Max(0, woodChildren.Count - 1)}}}";
        }

        public static string ApplySetup()
        {
            if (EditorApplication.isPlaying)
            {
                return "{\"status\":\"error\",\"error\":\"Unity sedang dalam Play Mode. Hentikan Play Mode terlebih dahulu agar perubahan tersimpan permanen.\"}";
            }

            ItemData woodItem = AssetDatabase.LoadAssetAtPath<ItemData>(WoodItemDataPath);
            if (woodItem == null)
            {
                return "{\"status\":\"error\",\"error\":\"Item_WoodPrototype.asset tidak ditemukan.\"}";
            }

            // 1. Ambil referensi visual (mesh, material, world scale) dari SpawnWood di scene atau fallback prefab
            Mesh woodMesh = null;
            Material[] woodMaterials = null;
            Vector3 visualWorldScale = Vector3.one;

            GameObject sceneSpawnWood = FindSceneObjectByPath("ENVIRONMENT ----------------/Pohon tebang/SpawnWood")
                ?? GameObject.Find("SpawnWood");

            if (sceneSpawnWood != null)
            {
                MeshFilter mf = sceneSpawnWood.GetComponent<MeshFilter>();
                MeshRenderer mr = sceneSpawnWood.GetComponent<MeshRenderer>();
                if (mf != null) woodMesh = mf.sharedMesh;
                if (mr != null) woodMaterials = mr.sharedMaterials;
                visualWorldScale = sceneSpawnWood.transform.lossyScale;
            }

            if (woodMesh == null)
            {
                GameObject fallbackObj = AssetDatabase.LoadAssetAtPath<GameObject>(FallbackPineWoodPath);
                if (fallbackObj != null)
                {
                    MeshFilter mf = fallbackObj.GetComponent<MeshFilter>();
                    MeshRenderer mr = fallbackObj.GetComponent<MeshRenderer>();
                    if (mf != null) woodMesh = mf.sharedMesh;
                    if (woodMaterials == null && mr != null) woodMaterials = mr.sharedMaterials;
                }
            }

            if (woodMesh == null)
            {
                return "{\"status\":\"error\",\"error\":\"Mesh pineTree.017 tidak ditemukan di SpawnWood maupun prefab fallback.\"}";
            }

            // Pastikan folder tujuan prefab ada
            string prefabDir = Path.GetDirectoryName(PrefabOutputPath);
            if (!string.IsNullOrEmpty(prefabDir) && !Directory.Exists(prefabDir))
            {
                Directory.CreateDirectory(prefabDir);
            }

            // 2. Bangun struktur Prefab SpawnWood sesuai arsitektur DroppedItem
            GameObject tempRoot = new GameObject("SpawnWood");
            GameObject savedPrefab = null;
            try
            {
                tempRoot.layer = 0; // Default
                tempRoot.transform.position = Vector3.zero;
                tempRoot.transform.rotation = Quaternion.identity;
                tempRoot.transform.localScale = Vector3.one;

                Rigidbody rb = tempRoot.AddComponent<Rigidbody>();
                rb.mass = 1f;
                rb.linearDamping = 0f;
                rb.angularDamping = 0.05f;
                rb.useGravity = true;
                rb.isKinematic = false;

                BoxCollider rootBox = tempRoot.AddComponent<BoxCollider>();
                rootBox.isTrigger = true;

                // Child Visuals sebagai container rotasi & bobbing dari DroppedItem
                GameObject visualsGo = new GameObject("Visuals");
                visualsGo.layer = 0;
                visualsGo.transform.SetParent(tempRoot.transform, false);
                visualsGo.transform.localPosition = Vector3.zero;
                visualsGo.transform.localRotation = Quaternion.identity;
                visualsGo.transform.localScale = Vector3.one;

                // Grandchild Visual berisi mesh kayu yang dipusatkan tepat pada titik pivot Visuals
                GameObject visualMeshGo = new GameObject("Visual");
                visualMeshGo.layer = 0;
                visualMeshGo.transform.SetParent(visualsGo.transform, false);
                visualMeshGo.transform.localScale = SanitizeScale(visualWorldScale);
                Quaternion tiltRot = Quaternion.Euler(82f, 0f, 0f);
                visualMeshGo.transform.localRotation = tiltRot;

                MeshFilter visualMf = visualMeshGo.AddComponent<MeshFilter>();
                visualMf.sharedMesh = woodMesh;

                MeshRenderer visualMr = visualMeshGo.AddComponent<MeshRenderer>();
                if (woodMaterials != null && woodMaterials.Length > 0)
                {
                    visualMr.sharedMaterials = woodMaterials;
                }

                // Pusatkan bounds mesh ke titik nol Visuals supaya berputar simetris di tempat
                Bounds rawBounds = woodMesh.bounds;
                Vector3 scaledCenter = Vector3.Scale(rawBounds.center, visualMeshGo.transform.localScale);
                visualMeshGo.transform.localPosition = -(tiltRot * scaledCenter);

                // Hitung BoxCollider root agar membungkus visual saat melayang (y = floatHeightOffset)
                Vector3 scaledSize = Vector3.Scale(rawBounds.size, visualMeshGo.transform.localScale);
                Vector3 rotatedExtents = AbsRotate(tiltRot, scaledSize * 0.5f);
                rootBox.center = new Vector3(0f, woodItem.floatHeightOffset, 0f);
                rootBox.size = new Vector3(
                    Mathf.Max(0.35f, rotatedExtents.x * 2f + 0.08f),
                    Mathf.Max(0.35f, rotatedExtents.y * 2f + 0.12f),
                    Mathf.Max(0.35f, rotatedExtents.z * 2f + 0.08f)
                );

                // Tambahkan efek partikel glow drop jika tersedia
                GameObject vfxPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(DropSparkleVfxPath);
                if (vfxPrefab != null)
                {
                    GameObject vfxInstance = PrefabUtility.InstantiatePrefab(vfxPrefab, visualsGo.transform) as GameObject;
                    if (vfxInstance != null)
                    {
                        vfxInstance.transform.localPosition = Vector3.zero;
                        vfxInstance.transform.localRotation = Quaternion.identity;
                        vfxInstance.transform.localScale = Vector3.one;
                    }
                }

                // Pasang & isi DroppedItem
                DroppedItem dropped = tempRoot.AddComponent<DroppedItem>();
                dropped.itemData = woodItem;
                dropped.amount = 1;
                dropped.visualsContainer = visualsGo.transform;

                int groundLayerIdx = LayerMask.NameToLayer("Ground");
                int groundMask = groundLayerIdx >= 0 ? (1 << groundLayerIdx) : (1 << 11);
                dropped.groundLayer = groundMask;

                SerializedObject dropSo = new SerializedObject(dropped);
                SerializedProperty rbProp = dropSo.FindProperty("rb");
                if (rbProp != null) rbProp.objectReferenceValue = rb;
                dropSo.ApplyModifiedPropertiesWithoutUndo();

                savedPrefab = PrefabUtility.SaveAsPrefabAsset(tempRoot, PrefabOutputPath);
            }
            finally
            {
                Object.DestroyImmediate(tempRoot);
            }

            if (savedPrefab == null)
            {
                return "{\"status\":\"error\",\"error\":\"Gagal menyimpan SpawnWood.prefab\"}";
            }

            // 3. Sinkronkan Item_WoodPrototype.droppedPrefab ke SpawnWood.prefab agar drop via tombol Q juga konsisten
            if (woodItem.droppedPrefab != savedPrefab)
            {
                Undo.RecordObject(woodItem, "Update Item_WoodPrototype droppedPrefab");
                woodItem.droppedPrefab = savedPrefab;
                EditorUtility.SetDirty(woodItem);
            }
            AssetDatabase.SaveAssets();

            // 4. Hapus objek sementara SpawnWood dari dalam Pohon tebang agar tidak bisa dipungut sebelum pohon ditebang
            bool removedSceneTemplate = false;
            if (sceneSpawnWood != null && !EditorUtility.IsPersistent(sceneSpawnWood))
            {
                Undo.DestroyObjectImmediate(sceneSpawnWood);
                removedSceneTemplate = true;
            }

            // 5. Konfigurasi seluruh CuttableTree aktif di ENVIRONMENT ---------------- (Pohon tebang & Pohon tebang (2))
            List<string> configuredTrees = new List<string>();
            Scene activeScene = SceneManager.GetActiveScene();
            CuttableTree[] allTrees = Object.FindObjectsByType<CuttableTree>(FindObjectsInactive.Include, FindObjectsSortMode.None);

            GameObject primaryTree = null;
            foreach (CuttableTree tree in allTrees)
            {
                if (tree == null || !tree.gameObject.activeInHierarchy) continue;
                string path = GetHierarchyPath(tree.transform);
                if (!path.StartsWith("ENVIRONMENT ----------------/")) continue;

                ConfigureOakCuttableTree(tree, savedPrefab);
                bool groundCheck = Physics.Raycast(
                    tree.transform.position + tree.transform.forward * woodItem.spawnOffset.z + Vector3.up * 5f,
                    Vector3.down,
                    out RaycastHit hit,
                    12f,
                    LayerMask.GetMask("Ground"),
                    QueryTriggerInteraction.Ignore
                );
                configuredTrees.Add($"{path} (groundHit:{groundCheck},groundY:{(groundCheck ? hit.point.y.ToString("F2") : "none")})");

                if (tree.name == "Pohon tebang")
                {
                    primaryTree = tree.gameObject;
                }
            }

            if (primaryTree != null)
            {
                Selection.activeGameObject = primaryTree;
                EditorGUIUtility.PingObject(savedPrefab);
            }

            EditorSceneManager.MarkSceneDirty(activeScene);

            var sb = new StringBuilder();
            sb.Append("{");
            sb.Append("\"status\":\"ok\",");
            sb.Append($"\"prefabPath\":\"{EscapeJson(PrefabOutputPath)}\",");
            sb.Append($"\"itemData\":\"{EscapeJson(WoodItemDataPath)}\",");
            sb.Append($"\"removedSceneTemplate\":{removedSceneTemplate.ToString().ToLower()},");
            sb.Append($"\"mesh\":\"{EscapeJson(woodMesh.name)}\",");
            sb.Append("\"configuredTrees\":[");
            for (int i = 0; i < configuredTrees.Count; i++)
            {
                if (i > 0) sb.Append(",");
                sb.Append($"\"{EscapeJson(configuredTrees[i])}\"");
            }
            sb.Append("]}");
            return sb.ToString();
        }

        private static void ConfigureOakCuttableTree(CuttableTree tree, GameObject dropPrefabAsset)
        {
            Undo.RecordObject(tree, "Configure CuttableTree Drops & Stages");

            Transform root = tree.transform;
            Transform oakLod = root.Find("OAK LOD Variant");
            Transform tebang1 = root.Find("Tebang 1");
            Transform tebang2 = root.Find("Tebang 2");
            Transform tebang3 = root.Find("Tebang 3");
            Transform ceblok = root.Find("Ceblok");
            Transform sisa = root.Find("SISA");
            Transform playerPos = root.Find("Player Position") ?? root.Find("PlayerPosition");

            if (oakLod != null && tebang1 != null && tebang2 != null && tebang3 != null)
            {
                tree.treeStages = new[]
                {
                    oakLod.gameObject,
                    tebang1.gameObject,
                    tebang2.gameObject,
                    tebang3.gameObject
                };

                SetActiveWithUndo(oakLod.gameObject, true);
                SetActiveWithUndo(tebang1.gameObject, false);
                SetActiveWithUndo(tebang2.gameObject, false);
                SetActiveWithUndo(tebang3.gameObject, false);
            }

            if (ceblok != null)
            {
                tree.fallingTrunk = ceblok;
                SetActiveWithUndo(ceblok.gameObject, false);
            }

            if (sisa != null)
            {
                tree.cutStump = sisa.gameObject;
                SetActiveWithUndo(sisa.gameObject, false);
            }

            if (playerPos != null)
            {
                tree.choppingPoint = playerPos;
                SetActiveWithUndo(playerPos.gameObject, true);
            }

            tree.dropPrefab = dropPrefabAsset;
            tree.dropAmount = 3;
            tree.dropSpawnPoint = null;
            EditorUtility.SetDirty(tree);
        }

        private static void SetActiveWithUndo(GameObject go, bool state)
        {
            if (go == null || go.activeSelf == state) return;
            Undo.RecordObject(go, "Toggle Tree Stage State");
            go.SetActive(state);
        }

        private static Vector3 SanitizeScale(Vector3 s)
        {
            return new Vector3(
                Mathf.Abs(s.x) > 0.001f ? Mathf.Abs(s.x) : 1f,
                Mathf.Abs(s.y) > 0.001f ? Mathf.Abs(s.y) : 1f,
                Mathf.Abs(s.z) > 0.001f ? Mathf.Abs(s.z) : 1f
            );
        }

        private static Vector3 AbsRotate(Quaternion rot, Vector3 extents)
        {
            Matrix4x4 m = Matrix4x4.Rotate(rot);
            return new Vector3(
                Mathf.Abs(m.m00) * extents.x + Mathf.Abs(m.m01) * extents.y + Mathf.Abs(m.m02) * extents.z,
                Mathf.Abs(m.m10) * extents.x + Mathf.Abs(m.m11) * extents.y + Mathf.Abs(m.m12) * extents.z,
                Mathf.Abs(m.m20) * extents.x + Mathf.Abs(m.m21) * extents.y + Mathf.Abs(m.m22) * extents.z
            );
        }

        private static GameObject FindSceneObjectByPath(string targetPath)
        {
            Scene scene = SceneManager.GetActiveScene();
            if (!scene.IsValid()) return null;

            foreach (GameObject root in scene.GetRootGameObjects())
            {
                if (GetHierarchyPath(root.transform) == targetPath) return root;
                Transform found = FindPathRecursive(root.transform, targetPath);
                if (found != null) return found.gameObject;
            }
            return null;
        }

        private static Transform FindPathRecursive(Transform current, string targetPath)
        {
            foreach (Transform child in current)
            {
                if (GetHierarchyPath(child) == targetPath) return child;
                Transform nested = FindPathRecursive(child, targetPath);
                if (nested != null) return nested;
            }
            return null;
        }

        private static string GetHierarchyPath(Transform tr)
        {
            return tr.parent == null ? tr.name : GetHierarchyPath(tr.parent) + "/" + tr.name;
        }

        private static string EscapeJson(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            return s.Replace("\\", "\\\\").Replace("\"", "\\\"");
        }
    }
}
