using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Cinemachine;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Wirabaya.EditorTools
{
    public static class GuardSetupTool
    {
        public const string GuardFolder = "Assets/8-12-2026/Guard";
        public const string GuardModelPath = "Assets/8-12-2026/Guard/Male Standing Pose.fbx";
        public const string RawMeshPath = "Assets/8-12-2026/Guard/penjaga003.fbx";
        public const string EnemyMeleeFolder = "Assets/Asset/Animation/Enemy/Meele";
        public const string UpperMaskPath = "Assets/Asset/Animation/Enemy/EnemyUpper.mask";
        public const string GuardControllerPath = "Assets/Asset/Animation/Enemy/Meele/AnimatorGuard.controller";
        public const string EnemyControllerPath = "Assets/Asset/Animation/Enemy/Meele/AnimatorEnemy.controller";
        public const string EnemyPrefabPath = "Assets/Prefabs/Enemy.prefab";
        public const string GuardPrefabPath = "Assets/Prefabs/Guard.prefab";
        public const string SwordGuardPrefabPath = "Assets/8-13-2026/Sword Guard.prefab";

        [MenuItem("Wirabaya/Quests/Setup Guard Prefab + Animator + FBXs")]
        public static void MenuSetupGuardFull()
        {
            Debug.Log("[GuardSetupTool] " + SetupGuardFull());
        }

        private struct ClipSpec
        {
            public string FileName;
            public string ClipName;
            public float FirstFrame;
            public float LastFrame;
            public bool LoopTime;
            public bool LoopPose;
            public bool LockRot;
            public bool KeepOrigRot;
            public bool LockY;
            public bool KeepOrigY;
            public bool HeightFromFeet;
            public bool LockXZ;
            public bool KeepOrigXZ;
        }

        private static readonly ClipSpec[] GuardClipSpecs = new[]
        {
            new ClipSpec { FileName = "Standing Idle.fbx", ClipName = "Guard_Idle", FirstFrame = 0f, LastFrame = 110f, LoopTime = true, LoopPose = false, LockRot = false, KeepOrigRot = false, LockY = false, KeepOrigY = true, HeightFromFeet = false, LockXZ = false, KeepOrigXZ = false },
            new ClipSpec { FileName = "Unarmed Walk Forward.fbx", ClipName = "Guard_WalkForward", FirstFrame = 0f, LastFrame = 81f, LoopTime = true, LoopPose = false, LockRot = false, KeepOrigRot = false, LockY = false, KeepOrigY = true, HeightFromFeet = false, LockXZ = false, KeepOrigXZ = false },
            new ClipSpec { FileName = "Unarmed Walk Back.fbx", ClipName = "Guard_WalkBack", FirstFrame = 0f, LastFrame = 77f, LoopTime = true, LoopPose = false, LockRot = false, KeepOrigRot = false, LockY = false, KeepOrigY = true, HeightFromFeet = false, LockXZ = false, KeepOrigXZ = false },
            new ClipSpec { FileName = "Standing Walk Left.fbx", ClipName = "Guard_WalkLeft", FirstFrame = 0f, LastFrame = 73f, LoopTime = true, LoopPose = false, LockRot = false, KeepOrigRot = false, LockY = false, KeepOrigY = true, HeightFromFeet = false, LockXZ = false, KeepOrigXZ = false },
            new ClipSpec { FileName = "Standing Walk Right.fbx", ClipName = "Guard_WalkRight", FirstFrame = 0f, LastFrame = 76f, LoopTime = true, LoopPose = false, LockRot = false, KeepOrigRot = false, LockY = false, KeepOrigY = true, HeightFromFeet = false, LockXZ = false, KeepOrigXZ = false },
            new ClipSpec { FileName = "Standing Melee Attack Horizontal.fbx", ClipName = "Guard_Attack1", FirstFrame = 10f, LastFrame = 122f, LoopTime = false, LoopPose = false, LockRot = true, KeepOrigRot = true, LockY = false, KeepOrigY = true, HeightFromFeet = false, LockXZ = false, KeepOrigXZ = false },
            new ClipSpec { FileName = "Sknockedout.fbx", ClipName = "Guard_KnockedOut", FirstFrame = 0f, LastFrame = 92f, LoopTime = false, LoopPose = false, LockRot = false, KeepOrigRot = true, LockY = true, KeepOrigY = false, HeightFromFeet = true, LockXZ = false, KeepOrigXZ = true },
            new ClipSpec { FileName = "Getting Up.fbx", ClipName = "Guard_GettingUp", FirstFrame = 0f, LastFrame = 114f, LoopTime = false, LoopPose = false, LockRot = false, KeepOrigRot = true, LockY = true, KeepOrigY = false, HeightFromFeet = true, LockXZ = true, KeepOrigXZ = true },
            new ClipSpec { FileName = "Two Handed Sword Death.fbx", ClipName = "Guard_Death", FirstFrame = 0f, LastFrame = 132f, LoopTime = false, LoopPose = false, LockRot = true, KeepOrigRot = true, LockY = true, KeepOrigY = false, HeightFromFeet = true, LockXZ = true, KeepOrigXZ = true },
        };

        public static string SetupGuardFull()
        {
            if (EditorApplication.isPlaying)
                return "{\"status\":\"error\",\"error\":\"Hentikan Play Mode terlebih dahulu.\"}";

            var actions = new List<string>();

            // 1. Ensure Male Standing Pose.fbx has valid Humanoid Avatar
            Avatar guardAvatar = EnsureGuardAvatar(actions);
            if (guardAvatar == null || !guardAvatar.isValid || !guardAvatar.isHuman)
                return "{\"status\":\"error\",\"error\":\"Gagal menyiapkan Humanoid Avatar dari Male Standing Pose.fbx.\"}";

            // 2. Apply Bake Into Pose, Loop Time, & Cut Frames on all 9 Guard animation FBXs
            var clipByFile = new Dictionary<string, AnimationClip>();
            foreach (var spec in GuardClipSpecs)
            {
                string path = $"{GuardFolder}/{spec.FileName}";
                var imp = AssetImporter.GetAtPath(path) as ModelImporter;
                if (imp == null)
                    return $"{{\"status\":\"error\",\"error\":\"FBX tidak ditemukan: {Esc(path)}\"}}";

                var so = new SerializedObject(imp);
                var pAnimType = so.FindProperty("m_AnimationType");
                var pAvatarSetup = so.FindProperty("m_AvatarSetup");
                var pSrcAv = so.FindProperty("m_LastHumanDescriptionAvatarSource");
                if (pAnimType != null) pAnimType.intValue = (int)ModelImporterAnimationType.Human;
                if (pAvatarSetup != null) pAvatarSetup.intValue = (int)ModelImporterAvatarSetup.CopyFromOther;
                if (pSrcAv != null) pSrcAv.objectReferenceValue = guardAvatar;
                so.ApplyModifiedPropertiesWithoutUndo();
                imp.sourceAvatar = guardAvatar;

                var defaults = imp.defaultClipAnimations;
                var existing = imp.clipAnimations;
                ModelImporterClipAnimation baseCa = (existing != null && existing.Length > 0)
                    ? existing[0]
                    : (defaults != null && defaults.Length > 0 ? defaults[0] : new ModelImporterClipAnimation());

                float maxFrame = (defaults != null && defaults.Length > 0) ? defaults[0].lastFrame : spec.LastFrame;
                baseCa.name = spec.ClipName;
                if (defaults != null && defaults.Length > 0 && !string.IsNullOrEmpty(defaults[0].takeName))
                    baseCa.takeName = defaults[0].takeName;
                baseCa.firstFrame = Mathf.Clamp(spec.FirstFrame, 0f, maxFrame - 1f);
                baseCa.lastFrame = Mathf.Clamp(spec.LastFrame, baseCa.firstFrame + 1f, maxFrame);
                baseCa.loopTime = spec.LoopTime;
                baseCa.loopPose = spec.LoopPose;
                baseCa.lockRootRotation = spec.LockRot;
                baseCa.keepOriginalOrientation = spec.KeepOrigRot;
                baseCa.lockRootHeightY = spec.LockY;
                baseCa.keepOriginalPositionY = spec.KeepOrigY;
                baseCa.heightFromFeet = spec.HeightFromFeet;
                baseCa.lockRootPositionXZ = spec.LockXZ;
                baseCa.keepOriginalPositionXZ = spec.KeepOrigXZ;
                baseCa.wrapMode = WrapMode.Default;

                imp.clipAnimations = new[] { baseCa };
                imp.SaveAndReimport();

                AnimationClip loadedClip = null;
                foreach (var obj in AssetDatabase.LoadAllAssetsAtPath(path))
                {
                    if (obj is AnimationClip c && !c.name.StartsWith("__preview__", StringComparison.Ordinal))
                    {
                        loadedClip = c;
                        break;
                    }
                }
                if (loadedClip == null)
                    return $"{{\"status\":\"error\",\"error\":\"Clip gagal dimuat dari {Esc(path)}\"}}";

                clipByFile[spec.FileName] = loadedClip;
                actions.Add($"Configured {spec.FileName} -> {spec.ClipName} [{F(baseCa.firstFrame)}..{F(baseCa.lastFrame)}] ({F(loadedClip.length)}s, loop={loadedClip.isLooping})");
            }

            // 3. Rebuild AnimatorGuard.controller with Guard clips & Enemy-dummy parity + Die trigger + Recover->Locomotion
            string ctrlErr = PopulateAnimatorGuardController(clipByFile, actions);
            if (!string.IsNullOrEmpty(ctrlErr))
                return $"{{\"status\":\"error\",\"error\":\"{Esc(ctrlErr)}\"}}";

            // 4. Read exact Sword Guard hand offset from live scene Guard (if currently placed by user), otherwise use measured fitted pose
            Vector3 swordRelPos = new Vector3(0.0057f, 0.0690f, 0.0272f);
            Quaternion swordRelRot = Quaternion.Euler(4.3531f, 332.4085f, 64.5632f);
            Vector3 swordRelScale = new Vector3(0.7751367f, 0.7751367f, 0.7751368f);

            GameObject liveGuard = GameObject.Find("Guard");
            if (liveGuard != null)
            {
                Transform rh = FindDeepChild(liveGuard.transform, "mixamorig:RightHand");
                Transform sw = FindDeepChild(liveGuard.transform, "Sword Guard") ?? GameObject.Find("Sword Guard")?.transform;
                if (rh != null && sw != null)
                {
                    swordRelPos = rh.InverseTransformPoint(sw.position);
                    swordRelRot = Quaternion.Inverse(rh.rotation) * sw.rotation;
                    Vector3 rhLs = rh.lossyScale;
                    Vector3 swLs = sw.lossyScale;
                    swordRelScale = new Vector3(
                        Mathf.Abs(rhLs.x) > 1e-5f ? swLs.x / rhLs.x : swLs.x,
                        Mathf.Abs(rhLs.y) > 1e-5f ? swLs.y / rhLs.y : swLs.y,
                        Mathf.Abs(rhLs.z) > 1e-5f ? swLs.z / rhLs.z : swLs.z);
                    actions.Add($"Captured live Sword Guard hand offset from scene: pos={swordRelPos:F4}, euler={swordRelRot.eulerAngles:F2}, scale={swordRelScale:F4}");
                }
            }

            // 5. Assemble Assets/Prefabs/Guard.prefab matching Enemy.prefab components/scripts/UI/Takedown/Vision + Guard model + Sword Guard
            string prefabErr = AssembleGuardPrefab(guardAvatar, swordRelPos, swordRelRot, swordRelScale, actions);
            if (!string.IsNullOrEmpty(prefabErr))
                return $"{{\"status\":\"error\",\"error\":\"{Esc(prefabErr)}\"}}";

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            return "{\"status\":\"ok\",\"prefab\":\"" + Esc(GuardPrefabPath) + "\",\"controller\":\"" + Esc(GuardControllerPath) + "\",\"actions\":[\"" +
                   string.Join("\",\"", actions.ConvertAll(Esc)) + "\"]}";
        }

        private static Avatar EnsureGuardAvatar(List<string> actions)
        {
            var rawImp = AssetImporter.GetAtPath(RawMeshPath) as ModelImporter;
            if (rawImp != null && rawImp.animationType != ModelImporterAnimationType.Generic)
            {
                rawImp.animationType = ModelImporterAnimationType.Generic;
                rawImp.avatarSetup = ModelImporterAvatarSetup.NoAvatar;
                rawImp.SaveAndReimport();
            }

            Avatar existing = null;
            foreach (var asset in AssetDatabase.LoadAllAssetsAtPath(GuardModelPath))
            {
                if (asset is Avatar av && av.isValid && av.isHuman) { existing = av; break; }
            }
            if (existing != null)
            {
                actions.Add($"Using valid Humanoid Avatar: {existing.name}");
                return existing;
            }

            var modelImp = AssetImporter.GetAtPath(GuardModelPath) as ModelImporter;
            if (modelImp == null) return null;
            if (modelImp.animationType != ModelImporterAnimationType.Generic)
            {
                modelImp.animationType = ModelImporterAnimationType.Generic;
                modelImp.avatarSetup = ModelImporterAvatarSetup.NoAvatar;
                modelImp.SaveAndReimport();
            }
            var genGo = AssetDatabase.LoadAssetAtPath<GameObject>(GuardModelPath);
            if (genGo == null) return null;

            string err = ApplyMixamoHumanDescriptionSerialized(AssetImporter.GetAtPath(GuardModelPath) as ModelImporter, genGo);
            if (!string.IsNullOrEmpty(err)) return null;

            foreach (var asset in AssetDatabase.LoadAllAssetsAtPath(GuardModelPath))
            {
                if (asset is Avatar av && av.isValid && av.isHuman)
                {
                    actions.Add($"Created Humanoid Avatar: {av.name}");
                    return av;
                }
            }
            return null;
        }

        private static string PopulateAnimatorGuardController(Dictionary<string, AnimationClip> clips, List<string> actions)
        {
            var ac = AssetDatabase.LoadAssetAtPath<AnimatorController>(GuardControllerPath);
            if (ac == null)
                return $"AnimatorController tidak ditemukan: {GuardControllerPath}";

            // Clean old layers (keep Base Layer 0) and sub-assets (old BlendTrees / StateMachines) cleanly
            for (int i = ac.layers.Length - 1; i >= 1; i--)
                ac.RemoveLayer(i);
            while (ac.parameters.Length > 0)
                ac.RemoveParameter(0);

            var subAssets = AssetDatabase.LoadAllAssetsAtPath(GuardControllerPath);
            var baseSm = ac.layers[0].stateMachine;
            foreach (var st in baseSm.states) baseSm.RemoveState(st.state);
            foreach (var tr in baseSm.anyStateTransitions) baseSm.RemoveAnyStateTransition(tr);
            foreach (var obj in subAssets)
            {
                if (obj == null || obj == ac || obj == baseSm) continue;
                UnityEngine.Object.DestroyImmediate(obj, true);
            }

            // Parameters matching EnemyDummy + Die trigger
            ac.AddParameter("GetTakedown", AnimatorControllerParameterType.Trigger);
            ac.AddParameter("Die", AnimatorControllerParameterType.Trigger);
            ac.AddParameter("Attack", AnimatorControllerParameterType.Trigger);
            ac.AddParameter("Stagger", AnimatorControllerParameterType.Trigger);
            ac.AddParameter("Recover", AnimatorControllerParameterType.Trigger);
            ac.AddParameter("InputX", AnimatorControllerParameterType.Float);
            ac.AddParameter("InputY", AnimatorControllerParameterType.Float);
            ac.AddParameter("Speed", AnimatorControllerParameterType.Float);

            // Base Layer: Locomotion BlendTree + Stagger + Recover + Death
            var locoState = ac.CreateBlendTreeInController("Enemy_Locomotion", out BlendTree tree, 0);
            tree.blendType = BlendTreeType.FreeformCartesian2D;
            tree.blendParameter = "InputX";
            tree.blendParameterY = "InputY";
            tree.AddChild(clips["Standing Idle.fbx"], new Vector2(0f, 0f));
            tree.AddChild(clips["Unarmed Walk Forward.fbx"], new Vector2(0f, 1f));
            tree.AddChild(clips["Unarmed Walk Back.fbx"], new Vector2(0f, -1f));
            tree.AddChild(clips["Standing Walk Left.fbx"], new Vector2(-1f, 0f));
            tree.AddChild(clips["Standing Walk Right.fbx"], new Vector2(1f, 0f));
            baseSm.defaultState = locoState;

            var staggerState = baseSm.AddState("Enemy_Stagger", new Vector3(320, 40, 0));
            staggerState.motion = clips["Sknockedout.fbx"];

            var recoverState = baseSm.AddState("Enemy_Recover", new Vector3(320, 140, 0));
            recoverState.motion = clips["Getting Up.fbx"];

            var deathState = baseSm.AddState("Enemy_Death", new Vector3(320, -60, 0));
            deathState.motion = clips["Two Handed Sword Death.fbx"];

            var anyToStagger = baseSm.AddAnyStateTransition(staggerState);
            anyToStagger.AddCondition(AnimatorConditionMode.If, 0f, "Stagger");
            anyToStagger.hasExitTime = false;
            anyToStagger.duration = 0.1f;
            anyToStagger.canTransitionToSelf = true;

            var staggerToRecover = staggerState.AddTransition(recoverState);
            staggerToRecover.AddCondition(AnimatorConditionMode.If, 0f, "Recover");
            staggerToRecover.hasExitTime = true;
            staggerToRecover.exitTime = 0.9f;
            staggerToRecover.duration = 0.15f;

            var recoverToLoco = recoverState.AddTransition(locoState);
            recoverToLoco.hasExitTime = true;
            recoverToLoco.exitTime = 0.9f;
            recoverToLoco.duration = 0.2f;

            var anyToDeathTakedown = baseSm.AddAnyStateTransition(deathState);
            anyToDeathTakedown.AddCondition(AnimatorConditionMode.If, 0f, "GetTakedown");
            anyToDeathTakedown.hasExitTime = false;
            anyToDeathTakedown.duration = 0.1f;
            anyToDeathTakedown.canTransitionToSelf = false;

            var anyToDeathDie = baseSm.AddAnyStateTransition(deathState);
            anyToDeathDie.AddCondition(AnimatorConditionMode.If, 0f, "Die");
            anyToDeathDie.hasExitTime = false;
            anyToDeathDie.duration = 0.1f;
            anyToDeathDie.canTransitionToSelf = false;

            // Layer 1: UpperBody with EnemyUpper.mask at full weight 1.0 so horizontal sword swing isn't muted
            var upperSm = new AnimatorStateMachine { name = "UpperBody", hideFlags = HideFlags.HideInHierarchy };
            AssetDatabase.AddObjectToAsset(upperSm, ac);
            var mask = AssetDatabase.LoadAssetAtPath<AvatarMask>(UpperMaskPath);

            var upperLayer = new AnimatorControllerLayer
            {
                name = "UpperBody",
                stateMachine = upperSm,
                avatarMask = mask,
                blendingMode = AnimatorLayerBlendingMode.Override,
                defaultWeight = 1.0f
            };
            ac.AddLayer(upperLayer);

            var emptyState = upperSm.AddState("EmptyState", new Vector3(240, 120, 0));
            emptyState.motion = null;
            upperSm.defaultState = emptyState;

            var attackState = upperSm.AddState("Enemy_Attack", new Vector3(240, 220, 0));
            attackState.motion = clips["Standing Melee Attack Horizontal.fbx"];

            var emptyToAtk = emptyState.AddTransition(attackState);
            emptyToAtk.AddCondition(AnimatorConditionMode.If, 0f, "Attack");
            emptyToAtk.hasExitTime = false;
            emptyToAtk.duration = 0.1f;

            var atkToEmpty = attackState.AddTransition(emptyState);
            atkToEmpty.hasExitTime = true;
            atkToEmpty.exitTime = 0.9f;
            atkToEmpty.duration = 0.15f;

            EditorUtility.SetDirty(ac);
            actions.Add("Populated AnimatorGuard.controller (Base Layer + UpperBody Weight=1 + BlendTree 5-clip + Stagger/Recover->Locomotion + Death[GetTakedown|Die])");
            return "";
        }

        private static string AssembleGuardPrefab(
            Avatar guardAvatar, Vector3 swordRelPos, Quaternion swordRelRot, Vector3 swordRelScale, List<string> actions)
        {
            GameObject enemyPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(EnemyPrefabPath);
            GameObject guardModelPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(GuardModelPath);
            GameObject swordPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(SwordGuardPrefabPath);
            AnimatorController guardCtrl = AssetDatabase.LoadAssetAtPath<AnimatorController>(GuardControllerPath);

            if (enemyPrefab == null) return $"Enemy.prefab tidak ditemukan: {EnemyPrefabPath}";
            if (guardModelPrefab == null) return $"Model Guard tidak ditemukan: {GuardModelPath}";
            if (swordPrefab == null) return $"Sword Guard.prefab tidak ditemukan: {SwordGuardPrefabPath}";
            if (guardCtrl == null) return $"AnimatorGuard.controller tidak ditemukan: {GuardControllerPath}";

            // Unpack a working copy of Enemy.prefab to inherit all verified colliders, UI, TakedownCamera, scripts & values 1:1
            GameObject guardRoot = UnityEngine.Object.Instantiate(enemyPrefab);
            guardRoot.name = "Guard";
            guardRoot.tag = "Enemy";
            guardRoot.layer = 9;
            guardRoot.transform.position = Vector3.zero;
            guardRoot.transform.rotation = Quaternion.identity;
            guardRoot.transform.localScale = Vector3.one;

            // Remove dummy EnemyObject child
            Transform oldEnemyObj = guardRoot.transform.Find("EnemyObject");
            if (oldEnemyObj != null) UnityEngine.Object.DestroyImmediate(oldEnemyObj.gameObject);

            // Insert Guard model as GuardObject at child index 0
            GameObject guardObj = UnityEngine.Object.Instantiate(guardModelPrefab, guardRoot.transform);
            guardObj.name = "GuardObject";
            guardObj.transform.SetSiblingIndex(0);
            guardObj.transform.localPosition = Vector3.zero;
            guardObj.transform.localRotation = Quaternion.identity;
            guardObj.transform.localScale = Vector3.one;
            SetLayerRecursive(guardObj, 9);

            Animator anim = guardObj.GetComponent<Animator>();
            if (anim == null) anim = guardObj.AddComponent<Animator>();
            anim.runtimeAnimatorController = guardCtrl;
            anim.avatar = guardAvatar;
            anim.applyRootMotion = false;
            anim.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            anim.updateMode = AnimatorUpdateMode.Normal;

            // Parent Sword Guard under mixamorig:RightHand preserving user's exact fitted placement
            Transform rightHand = FindDeepChild(guardObj.transform, "mixamorig:RightHand");
            if (rightHand == null)
            {
                UnityEngine.Object.DestroyImmediate(guardRoot);
                return "Bone mixamorig:RightHand tidak ditemukan di GuardObject!";
            }

            GameObject swordGo = PrefabUtility.InstantiatePrefab(swordPrefab, rightHand) as GameObject;
            if (swordGo == null) swordGo = UnityEngine.Object.Instantiate(swordPrefab, rightHand);
            swordGo.name = "Sword Guard";
            swordGo.transform.localPosition = swordRelPos;
            swordGo.transform.localRotation = swordRelRot;
            swordGo.transform.localScale = swordRelScale;
            // Layer 0 (Default) on sword trigger prevents PlayerControl.OverlapSphere(enemyLayer) from double-hitting Guard
            SetLayerRecursive(swordGo, 0);

            BoxCollider swordCol = swordGo.GetComponent<BoxCollider>();
            if (swordCol == null) swordCol = swordGo.AddComponent<BoxCollider>();
            swordCol.isTrigger = true;
            swordCol.enabled = true; // EnemyAI.Start() disables weaponCollider until attack swing window
            swordCol.center = new Vector3(0f, 0.37f, 0f);
            swordCol.size = new Vector3(0.14f, 1.19f, 0.08f);

            EnemyWeapon weaponScript = swordGo.GetComponent<EnemyWeapon>();
            if (weaponScript == null) weaponScript = swordGo.AddComponent<EnemyWeapon>();
            weaponScript.damage = 6f;
            weaponScript.hitCooldown = 0.85f;

            // Root CapsuleCollider matching Guard ~1.76m silhouette cleanly
            var cap = guardRoot.GetComponent<CapsuleCollider>();
            if (cap != null)
            {
                cap.radius = 0.20f;
                cap.height = 1.8f;
                cap.center = new Vector3(0f, 0.91405624f, 0f);
            }

            // Wire EnemyAI references
            var enemyAI = guardRoot.GetComponent<EnemyAI>();
            if (enemyAI != null)
            {
                enemyAI.animator = anim;
                enemyAI.weaponCollider = swordCol;
            }

            // Frame TakedownCamera LookAt onto Guard chest (mixamorig:Spine1)
            Transform spine1 = FindDeepChild(guardObj.transform, "mixamorig:Spine1") ?? guardObj.transform;
            var vcam = guardRoot.GetComponentInChildren<CinemachineVirtualCamera>(true);
            if (vcam != null)
            {
                vcam.LookAt = spine1;
            }

            // Clean redundant BoxColliders on TakedownPoint / TakedownText if any, so only root CapsuleCollider is on Enemy layer 9
            foreach (string helperName in new[] { "TakedownPoint", "TakedownText" })
            {
                Transform ht = guardRoot.transform.Find(helperName);
                if (ht != null)
                {
                    var bc = ht.GetComponent<BoxCollider>();
                    if (bc != null) UnityEngine.Object.DestroyImmediate(bc);
                }
            }

            PrefabUtility.SaveAsPrefabAsset(guardRoot, GuardPrefabPath, out bool savedOk);
            UnityEngine.Object.DestroyImmediate(guardRoot);
            if (!savedOk)
                return $"Gagal menyimpan prefab {GuardPrefabPath}";

            actions.Add($"Assembled {GuardPrefabPath} (matched Enemy.prefab + GuardObject + Sword Guard under mixamorig:RightHand + EnemyWeapon + AnimatorGuard)");
            return "";
        }

        private static void SetLayerRecursive(GameObject go, int layer)
        {
            if (go == null) return;
            foreach (Transform t in go.GetComponentsInChildren<Transform>(true))
                t.gameObject.layer = layer;
        }

        public static string InspectGuardAssets()
        {
            var sb = new StringBuilder();
            sb.Append("{");

            // 1. All FBXs in Assets/8-12-2026/Guard
            sb.Append("\"guardFbxs\":[");
            string[] guids = AssetDatabase.FindAssets("t:GameObject", new[] { GuardFolder });
            var paths = new List<string>();
            foreach (var g in guids)
            {
                string p = AssetDatabase.GUIDToAssetPath(g);
                if (p.EndsWith(".fbx", StringComparison.OrdinalIgnoreCase)) paths.Add(p);
            }
            paths.Sort(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < paths.Count; i++)
            {
                if (i > 0) sb.Append(",");
                sb.Append(InspectFbxJson(paths[i]));
            }
            sb.Append("],");

            // 2. PerimeterFoliage & Courtyard Props check
            sb.Append("\"courtyardDecorChildren\":[");
            var decorGo = GameObject.Find("TutorialCourtyardDecor");
            if (decorGo != null)
            {
                var list = new List<string>();
                foreach (Transform cat in decorGo.transform)
                {
                    foreach (Transform item in cat)
                    {
                        bool hasStone = item.name.Contains("Stone") || item.Find("rock.001") != null || item.Find("rock.003") != null;
                        if (cat.name == "StonePathMarkers" || cat.name == "CourtyardBraziers" || hasStone)
                        {
                            var r3 = item.Find("rock.003") ?? item.Find("StonePlinth/rock.003");
                            string extra = r3 != null && r3.TryGetComponent<Renderer>(out var rr)
                                ? $" rock.003_center={rr.bounds.center:F2} size={rr.bounds.size:F2}"
                                : "";
                            list.Add($"{cat.name}/{item.name} pos={item.position:F2} hasRockChildren={hasStone}{extra}");
                        }
                    }
                }
                for (int i = 0; i < list.Count; i++)
                {
                    if (i > 0) sb.Append(",");
                    sb.Append($"\"{Esc(list[i])}\"");
                }
            }
            sb.Append("]}");
            return sb.ToString();
        }

        public static string InspectGuardSkeletons()
        {
            var sb = new StringBuilder();
            sb.Append("{");
            // Ensure penjaga003 is Generic if currently broken-Human so we can inspect its real bones & SerializedObject props
            var pImp = AssetImporter.GetAtPath(GuardModelPath) as ModelImporter;
            if (pImp != null && pImp.animationType == ModelImporterAnimationType.Human)
            {
                var checkGo = AssetDatabase.LoadAssetAtPath<GameObject>(GuardModelPath);
                if (checkGo == null || checkGo.GetComponentInChildren<SkinnedMeshRenderer>(true) == null)
                {
                    pImp.animationType = ModelImporterAnimationType.Generic;
                    pImp.avatarSetup = ModelImporterAvatarSetup.NoAvatar;
                    pImp.SaveAndReimport();
                }
            }

            // Inspect SerializedObject properties on a working Humanoid FBX (Warrior Idle (1).fbx)
            var refImp = AssetImporter.GetAtPath("Assets/8-12-2026/Warrior Idle (1).fbx") as ModelImporter;
            sb.Append("\"importerHumanProps\":[");
            if (refImp != null)
            {
                var rso = new SerializedObject(refImp);
                var prop = rso.GetIterator();
                bool f = true;
                int guardCount = 0;
                bool enter = true;
                while (prop.Next(enter) && guardCount++ < 150)
                {
                    enter = prop.propertyPath.Contains("Human") || prop.propertyPath == "Base";
                    if (prop.propertyPath.Contains("Human") || prop.propertyPath.Contains("AnimationType") || prop.propertyPath.Contains("Avatar"))
                    {
                        if (!f) sb.Append(",");
                        f = false;
                        sb.Append($"\"{Esc(prop.propertyPath)} ({prop.propertyType})\"");
                    }
                }
            }
            sb.Append("],");

            string[] checkPaths = new[]
            {
                GuardModelPath,
                $"{GuardFolder}/Male Standing Pose.fbx",
                $"{GuardFolder}/Standing Idle.fbx",
                $"{GuardFolder}/Unarmed Walk Forward.fbx"
            };
            sb.Append("\"fbxBones\":[");
            for (int p = 0; p < checkPaths.Length; p++)
            {
                if (p > 0) sb.Append(",");
                var go = AssetDatabase.LoadAssetAtPath<GameObject>(checkPaths[p]);
                sb.Append("{");
                sb.Append($"\"path\":\"{Esc(checkPaths[p])}\",\"loaded\":{(go != null ? "true" : "false")}");
                if (go != null)
                {
                    sb.Append(",\"keyBones\":[");
                    string[] keys = new[] { "mixamorig:Hips", "mixamorig:Spine", "mixamorig:Spine2", "mixamorig:Head", "mixamorig:LeftShoulder", "mixamorig:LeftArm", "mixamorig:LeftForeArm", "mixamorig:RightShoulder", "mixamorig:RightArm", "mixamorig:RightForeArm", "mixamorig:LeftUpLeg", "mixamorig:LeftLeg", "mixamorig:RightUpLeg", "mixamorig:RightLeg" };
                    bool fk = true;
                    foreach (var kb in keys)
                    {
                        var bt = FindDeepChild(go.transform, kb);
                        if (bt != null)
                        {
                            if (!fk) sb.Append(",");
                            fk = false;
                            sb.Append($"\"{Esc(kb)} lpos={bt.localPosition:F4} lrot={bt.localRotation:F4} leul={bt.localEulerAngles:F1}\"");
                        }
                    }
                    sb.Append("]");

                    var smr = go.GetComponentInChildren<SkinnedMeshRenderer>(true);
                    if (smr != null && smr.sharedMesh != null)
                    {
                        var bp = smr.sharedMesh.bindposes;
                        var bns = smr.bones;
                        sb.Append($",\"smrBones\":{bns.Length},\"bindposes\":{bp.Length},\"rootBone\":\"{Esc(smr.rootBone != null ? smr.rootBone.name : "null")}\"");
                        // Compute Hips, LeftArm, RightArm world pose implied by bindpose inverse!
                        sb.Append(",\"bindPosePos\":[");
                        bool fb = true;
                        for (int bi = 0; bi < bns.Length && bi < bp.Length; bi++)
                        {
                            if (bns[bi] == null) continue;
                            string bn = bns[bi].name;
                            if (bn == "mixamorig:Hips" || bn == "mixamorig:LeftArm" || bn == "mixamorig:RightArm" || bn == "mixamorig:LeftHand" || bn == "mixamorig:RightHand" || bn == "mixamorig:Head")
                            {
                                Matrix4x4 worldMat = bp[bi].inverse;
                                Vector3 wp = worldMat.GetColumn(3);
                                Quaternion wq = worldMat.rotation;
                                if (!fb) sb.Append(",");
                                fb = false;
                                sb.Append($"\"{Esc(bn)} bindWorldPos={wp:F3} bindWorldRot={wq:F4} euler={wq.eulerAngles:F1}\"");
                            }
                        }
                        sb.Append("]");
                    }
                }
                sb.Append("}");
            }
            sb.Append("]}");
            return sb.ToString();
        }

        public static string ConfigureGuardRigsAndSample()
        {
            var sb = new StringBuilder();
            sb.Append("{");

            // Step 1: Ensure raw unrigged penjaga003.fbx stays Generic, and Male Standing Pose.fbx builds the Humanoid Avatar
            var rawImp = AssetImporter.GetAtPath(RawMeshPath) as ModelImporter;
            if (rawImp != null && rawImp.animationType != ModelImporterAnimationType.Generic)
            {
                rawImp.animationType = ModelImporterAnimationType.Generic;
                rawImp.avatarSetup = ModelImporterAvatarSetup.NoAvatar;
                rawImp.SaveAndReimport();
            }

            var modelImp = AssetImporter.GetAtPath(GuardModelPath) as ModelImporter;
            if (modelImp == null)
                return "{\"status\":\"error\",\"error\":\"Model Male Standing Pose.fbx tidak ditemukan.\"}";

            if (modelImp.animationType != ModelImporterAnimationType.Generic)
            {
                modelImp.animationType = ModelImporterAnimationType.Generic;
                modelImp.avatarSetup = ModelImporterAvatarSetup.NoAvatar;
                modelImp.SaveAndReimport();
            }

            var genGo = AssetDatabase.LoadAssetAtPath<GameObject>(GuardModelPath);
            if (genGo == null)
                return "{\"status\":\"error\",\"error\":\"Gagal memuat GameObject Male Standing Pose.fbx.\"}";

            // Build Mixamo HumanBone[] + T-Pose SkeletonBone[] from bindposes and write via SerializedObject
            string applyErr = ApplyMixamoHumanDescriptionSerialized(AssetImporter.GetAtPath(GuardModelPath) as ModelImporter, genGo);
            if (!string.IsNullOrEmpty(applyErr))
                return $"{{\"status\":\"error\",\"error\":\"{Esc(applyErr)}\"}}";

            Avatar guardAvatar = null;
            foreach (var asset in AssetDatabase.LoadAllAssetsAtPath(GuardModelPath))
            {
                if (asset is Avatar av) { guardAvatar = av; break; }
            }
            if (guardAvatar == null || !guardAvatar.isValid || !guardAvatar.isHuman)
            {
                return "{\"status\":\"error\",\"error\":\"Gagal membuat Humanoid Avatar valid dari Male Standing Pose.fbx.\"}";
            }

            sb.Append($"\"guardAvatar\":\"{Esc(guardAvatar.name)} (human={guardAvatar.isHuman}, valid={guardAvatar.isValid})\",");

            // Step 2: Convert all animation FBXs in GuardFolder to Humanoid CopyFromOther(guardAvatar)
            string[] animFiles = new[]
            {
                "Standing Idle.fbx",
                "Unarmed Walk Forward.fbx",
                "Unarmed Walk Back.fbx",
                "Standing Walk Left.fbx",
                "Standing Walk Right.fbx",
                "Standing Melee Attack Horizontal.fbx",
                "Sknockedout.fbx",
                "Getting Up.fbx",
                "Two Handed Sword Death.fbx"
            };

            foreach (var fn in animFiles)
            {
                string path = $"{GuardFolder}/{fn}";
                var imp = AssetImporter.GetAtPath(path) as ModelImporter;
                if (imp == null) continue;
                var so = new SerializedObject(imp);
                so.FindProperty("m_AnimationType").intValue = (int)ModelImporterAnimationType.Human;
                so.FindProperty("m_AvatarSetup").intValue = (int)ModelImporterAvatarSetup.CopyFromOther;
                var srcProp = so.FindProperty("m_LastHumanDescriptionAvatarSource");
                if (srcProp != null) srcProp.objectReferenceValue = guardAvatar;
                so.ApplyModifiedPropertiesWithoutUndo();
                imp.sourceAvatar = guardAvatar;
                imp.SaveAndReimport();
            }

            // Step 3: Instantiate temporary penjaga003 to sample exact bone motion per clip across frames
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(GuardModelPath);
            var tempGo = UnityEngine.Object.Instantiate(prefab);
            tempGo.hideFlags = HideFlags.HideAndDontSave;
            tempGo.transform.position = Vector3.zero;
            tempGo.transform.rotation = Quaternion.identity;

            Transform hips = FindDeepChild(tempGo.transform, "mixamorig:Hips");
            Transform head = FindDeepChild(tempGo.transform, "mixamorig:Head");
            Transform rHand = FindDeepChild(tempGo.transform, "mixamorig:RightHand");

            sb.Append("\"clipProfiles\":[");
            bool first = true;
            foreach (var fn in animFiles)
            {
                string path = $"{GuardFolder}/{fn}";
                AnimationClip clip = null;
                foreach (var o in AssetDatabase.LoadAllAssetsAtPath(path))
                {
                    if (o is AnimationClip c && !c.name.StartsWith("__preview__")) { clip = c; break; }
                }
                if (clip == null) continue;

                var imp = AssetImporter.GetAtPath(path) as ModelImporter;
                float defFirst = 0f, defLast = clip.length * clip.frameRate;
                if (imp != null && imp.defaultClipAnimations != null && imp.defaultClipAnimations.Length > 0)
                {
                    defFirst = imp.defaultClipAnimations[0].firstFrame;
                    defLast = imp.defaultClipAnimations[0].lastFrame;
                }

                // Sample 0%, 25%, 50%, 75%, 100% + fine scan for minHeadY, maxHandSpeed, hipsDisplacement
                int steps = Mathf.Clamp(Mathf.RoundToInt(clip.length * 10f), 4, 40);
                Vector3 hipsStart = Vector3.zero, hipsEnd = Vector3.zero;
                float minHipsY = float.MaxValue, maxHipsY = float.MinValue;
                float minHeadY = float.MaxValue, maxHeadY = float.MinValue;
                float maxHandSpeed = 0f, maxHandSpeedTime = 0f;
                float maxFwdReachZ = -99f, maxFwdReachTime = 0f;
                Vector3 prevHand = Vector3.zero;
                var handTimeline = new List<string>();

                for (int s = 0; s <= steps; s++)
                {
                    float t = (steps == 0) ? 0f : (clip.length * s / steps);
                    clip.SampleAnimation(tempGo, t);
                    Vector3 hp = hips != null ? hips.position : Vector3.zero;
                    Vector3 hd = head != null ? head.position : Vector3.zero;
                    Vector3 rh = rHand != null ? rHand.position : Vector3.zero;

                    if (s == 0) hipsStart = hp;
                    if (s == steps) hipsEnd = hp;
                    if (hp.y < minHipsY) minHipsY = hp.y;
                    if (hp.y > maxHipsY) maxHipsY = hp.y;
                    if (hd.y < minHeadY) minHeadY = hd.y;
                    if (hd.y > maxHeadY) maxHeadY = hd.y;

                    if (rh.z > maxFwdReachZ) { maxFwdReachZ = rh.z; maxFwdReachTime = t; }
                    if (s > 0)
                    {
                        float dt = clip.length / steps;
                        float spd = dt > 0 ? Vector3.Distance(rh, prevHand) / dt : 0f;
                        if (spd > maxHandSpeed) { maxHandSpeed = spd; maxHandSpeedTime = t; }
                    }
                    prevHand = rh;

                    if (fn.Contains("Attack") || fn.Contains("Knocked") || fn.Contains("Sknock") || fn.Contains("Getting") || fn.Contains("Death"))
                    {
                        handTimeline.Add($"{F(t)}s:hy={F(hp.y)},hdy={F(hd.y)},rhz={F(rh.z)}");
                    }
                }

                if (!first) sb.Append(",");
                first = false;
                sb.Append("{");
                sb.Append($"\"file\":\"{Esc(fn)}\",");
                sb.Append($"\"len\":{F(clip.length)},\"fps\":{F(clip.frameRate)},\"defFrames\":[{F(defFirst)},{F(defLast)}],");
                sb.Append($"\"humanMotion\":{clip.humanMotion.ToString().ToLower()},\"avgSpeed\":{Vec(clip.averageSpeed)},");
                sb.Append($"\"hipsDelta\":{Vec(hipsEnd - hipsStart)},\"hipsYRange\":[{F(minHipsY)},{F(maxHipsY)}],\"headYRange\":[{F(minHeadY)},{F(maxHeadY)}],");
                sb.Append($"\"maxHandSpeed\":{F(maxHandSpeed)},\"maxHandSpeedTime\":{F(maxHandSpeedTime)},\"maxFwdReachTime\":{F(maxFwdReachTime)}");
                if (handTimeline.Count > 0)
                {
                    sb.Append($",\"samples\":[\"{string.Join("\",\"", handTimeline)}\"]");
                }
                sb.Append("}");
            }
            sb.Append("]}");

            UnityEngine.Object.DestroyImmediate(tempGo);
            return sb.ToString();
        }

        private static string ApplyMixamoHumanDescriptionSerialized(ModelImporter modelImp, GameObject rootGo)
        {
            if (modelImp == null || rootGo == null) return "Null importer/root";
            HumanDescription desc = BuildMixamoHumanDescription(rootGo);
            if (desc.human == null || desc.human.Length < 15)
                return $"Hanya {desc.human?.Length ?? 0} human bone yang cocok di {rootGo.name}";

            var parentByName = new Dictionary<string, string>();
            foreach (Transform t in rootGo.GetComponentsInChildren<Transform>(true))
            {
                parentByName[t.name] = (t == rootGo.transform || t.parent == null) ? "" : t.parent.name;
            }

            var so = new SerializedObject(modelImp);
            var pAnimType = so.FindProperty("m_AnimationType");
            var pAvatarSetup = so.FindProperty("m_AvatarSetup");
            var pAutoGen = so.FindProperty("m_AutoGenerateAvatarMappingIfUnspecified");
            if (pAnimType != null) pAnimType.intValue = (int)ModelImporterAnimationType.Human;
            if (pAvatarSetup != null) pAvatarSetup.intValue = (int)ModelImporterAvatarSetup.CreateFromThisModel;
            if (pAutoGen != null) pAutoGen.boolValue = false;

            var hd = so.FindProperty("m_HumanDescription");
            if (hd == null) return "m_HumanDescription property not found";

            var pHuman = hd.FindPropertyRelative("m_Human");
            var pSkel = hd.FindPropertyRelative("m_Skeleton");
            if (pHuman == null || pSkel == null) return "m_Human atau m_Skeleton property not found";

            pHuman.arraySize = desc.human.Length;
            for (int i = 0; i < desc.human.Length; i++)
            {
                var el = pHuman.GetArrayElementAtIndex(i);
                el.FindPropertyRelative("m_BoneName").stringValue = desc.human[i].boneName;
                el.FindPropertyRelative("m_HumanName").stringValue = desc.human[i].humanName;
                var lim = el.FindPropertyRelative("m_Limit");
                if (lim != null)
                {
                    lim.FindPropertyRelative("m_Min").vector3Value = Vector3.zero;
                    lim.FindPropertyRelative("m_Max").vector3Value = Vector3.zero;
                    lim.FindPropertyRelative("m_Value").vector3Value = Vector3.zero;
                    lim.FindPropertyRelative("m_Length").floatValue = 0f;
                    lim.FindPropertyRelative("m_Modified").boolValue = false;
                }
            }

            pSkel.arraySize = desc.skeleton.Length;
            for (int i = 0; i < desc.skeleton.Length; i++)
            {
                var el = pSkel.GetArrayElementAtIndex(i);
                var sbBone = desc.skeleton[i];
                var pName = el.FindPropertyRelative("m_Name") ?? el.FindPropertyRelative("name");
                var pPar = el.FindPropertyRelative("m_ParentName") ?? el.FindPropertyRelative("parentName");
                var pPos = el.FindPropertyRelative("m_Position") ?? el.FindPropertyRelative("position");
                var pRot = el.FindPropertyRelative("m_Rotation") ?? el.FindPropertyRelative("rotation");
                var pScl = el.FindPropertyRelative("m_Scale") ?? el.FindPropertyRelative("scale");
                if (pName != null) pName.stringValue = sbBone.name;
                if (pPar != null) pPar.stringValue = parentByName.TryGetValue(sbBone.name, out var pn) ? pn : "";
                if (pPos != null) pPos.vector3Value = sbBone.position;
                if (pRot != null) pRot.quaternionValue = sbBone.rotation;
                if (pScl != null) pScl.vector3Value = sbBone.scale;
            }

            var pHasParents = hd.FindPropertyRelative("m_SkeletonHasParents");
            if (pHasParents != null) pHasParents.boolValue = true;
            var pExtra = hd.FindPropertyRelative("m_HasExtraRoot");
            if (pExtra != null) pExtra.boolValue = true;

            so.ApplyModifiedPropertiesWithoutUndo();
            modelImp.SaveAndReimport();
            return "";
        }

        private static HumanDescription BuildMixamoHumanDescription(GameObject rootGo)
        {
            var mapPairs = new (string humanName, string boneName)[]
            {
                ("Hips", "mixamorig:Hips"),
                ("Spine", "mixamorig:Spine"),
                ("Chest", "mixamorig:Spine1"),
                ("UpperChest", "mixamorig:Spine2"),
                ("Neck", "mixamorig:Neck"),
                ("Head", "mixamorig:Head"),
                ("LeftShoulder", "mixamorig:LeftShoulder"),
                ("LeftUpperArm", "mixamorig:LeftArm"),
                ("LeftLowerArm", "mixamorig:LeftForeArm"),
                ("LeftHand", "mixamorig:LeftHand"),
                ("RightShoulder", "mixamorig:RightShoulder"),
                ("RightUpperArm", "mixamorig:RightArm"),
                ("RightLowerArm", "mixamorig:RightForeArm"),
                ("RightHand", "mixamorig:RightHand"),
                ("LeftUpperLeg", "mixamorig:LeftUpLeg"),
                ("LeftLowerLeg", "mixamorig:LeftLeg"),
                ("LeftFoot", "mixamorig:LeftFoot"),
                ("LeftToes", "mixamorig:LeftToeBase"),
                ("RightUpperLeg", "mixamorig:RightUpLeg"),
                ("RightLowerLeg", "mixamorig:RightLeg"),
                ("RightFoot", "mixamorig:RightFoot"),
                ("RightToes", "mixamorig:RightToeBase"),
                ("Left Thumb Proximal", "mixamorig:LeftHandThumb1"),
                ("Left Thumb Intermediate", "mixamorig:LeftHandThumb2"),
                ("Left Thumb Distal", "mixamorig:LeftHandThumb3"),
                ("Left Index Proximal", "mixamorig:LeftHandIndex1"),
                ("Left Index Intermediate", "mixamorig:LeftHandIndex2"),
                ("Left Index Distal", "mixamorig:LeftHandIndex3"),
                ("Left Middle Proximal", "mixamorig:LeftHandMiddle1"),
                ("Left Middle Intermediate", "mixamorig:LeftHandMiddle2"),
                ("Left Middle Distal", "mixamorig:LeftHandMiddle3"),
                ("Left Ring Proximal", "mixamorig:LeftHandRing1"),
                ("Left Ring Intermediate", "mixamorig:LeftHandRing2"),
                ("Left Ring Distal", "mixamorig:LeftHandRing3"),
                ("Left Little Proximal", "mixamorig:LeftHandPinky1"),
                ("Left Little Intermediate", "mixamorig:LeftHandPinky2"),
                ("Left Little Distal", "mixamorig:LeftHandPinky3"),
                ("Right Thumb Proximal", "mixamorig:RightHandThumb1"),
                ("Right Thumb Intermediate", "mixamorig:RightHandThumb2"),
                ("Right Thumb Distal", "mixamorig:RightHandThumb3"),
                ("Right Index Proximal", "mixamorig:RightHandIndex1"),
                ("Right Index Intermediate", "mixamorig:RightHandIndex2"),
                ("Right Index Distal", "mixamorig:RightHandIndex3"),
                ("Right Middle Proximal", "mixamorig:RightHandMiddle1"),
                ("Right Middle Intermediate", "mixamorig:RightHandMiddle2"),
                ("Right Middle Distal", "mixamorig:RightHandMiddle3"),
                ("Right Ring Proximal", "mixamorig:RightHandRing1"),
                ("Right Ring Intermediate", "mixamorig:RightHandRing2"),
                ("Right Ring Distal", "mixamorig:RightHandRing3"),
                ("Right Little Proximal", "mixamorig:RightHandPinky1"),
                ("Right Little Intermediate", "mixamorig:RightHandPinky2"),
                ("Right Little Distal", "mixamorig:RightHandPinky3"),
            };

            var humanBones = new List<HumanBone>();
            foreach (var (hn, bn) in mapPairs)
            {
                if (FindDeepChild(rootGo.transform, bn) != null)
                {
                    humanBones.Add(new HumanBone
                    {
                        humanName = hn,
                        boneName = bn,
                        limit = new HumanLimit { useDefaultValues = true }
                    });
                }
            }

            // Extract exact T-Pose world matrices from SkinnedMeshRenderer.sharedMesh.bindposes!
            var bindWorldByTransform = new Dictionary<Transform, Matrix4x4>();
            var smr = rootGo.GetComponentInChildren<SkinnedMeshRenderer>(true);
            if (smr != null && smr.sharedMesh != null)
            {
                var bones = smr.bones;
                var bps = smr.sharedMesh.bindposes;
                // Account for SMR localToWorld if SMR isn't identity (rootGo is prefab asset root)
                Matrix4x4 meshToRoot = smr.transform.localToWorldMatrix;
                for (int i = 0; i < bones.Length && i < bps.Length; i++)
                {
                    if (bones[i] != null)
                    {
                        bindWorldByTransform[bones[i]] = meshToRoot * bps[i].inverse;
                    }
                }
            }

            var skelBones = new List<SkeletonBone>();
            foreach (Transform t in rootGo.GetComponentsInChildren<Transform>(true))
            {
                Vector3 lp = t.localPosition;
                Quaternion lr = t.localRotation;
                Vector3 ls = t.localScale;

                if (bindWorldByTransform.TryGetValue(t, out Matrix4x4 worldMat))
                {
                    Matrix4x4 localMat = worldMat;
                    if (t.parent != null && bindWorldByTransform.TryGetValue(t.parent, out Matrix4x4 parWorldMat))
                    {
                        localMat = parWorldMat.inverse * worldMat;
                    }
                    else if (t.parent != null && t.parent != rootGo.transform)
                    {
                        // Direct child of root has rootMat identity if rootGo == origin
                    }
                    lp = localMat.GetColumn(3);
                    lr = localMat.rotation;
                    ls = Vector3.one;
                }
                else if (t != rootGo.transform && t.name.StartsWith("mixamorig:", StringComparison.Ordinal))
                {
                    // Leaf *_End bone: preserve bone length along parent's axis with identity local rotation
                    lr = Quaternion.identity;
                    ls = Vector3.one;
                }

                skelBones.Add(new SkeletonBone
                {
                    name = t.name,
                    position = lp,
                    rotation = lr,
                    scale = ls
                });
            }

            return new HumanDescription
            {
                human = humanBones.ToArray(),
                skeleton = skelBones.ToArray(),
                upperArmTwist = 0.5f,
                lowerArmTwist = 0.5f,
                upperLegTwist = 0.5f,
                lowerLegTwist = 0.5f,
                armStretch = 0.05f,
                legStretch = 0.05f,
                feetSpacing = 0f,
                hasTranslationDoF = false
            };
        }

        public static string VerifyGuardPrefabAndScene()
        {
            var sb = new StringBuilder();
            sb.Append("{\"status\":\"ok\",");

            // 1. Verify Guard.prefab via LoadPrefabContents
            GameObject root = null;
            try
            {
                root = PrefabUtility.LoadPrefabContents(GuardPrefabPath);
                if (root == null)
                    return "{\"status\":\"error\",\"error\":\"Guard.prefab gagal dimuat.\"}";

                var cap = root.GetComponent<CapsuleCollider>();
                var rb = root.GetComponent<Rigidbody>();
                var agent = root.GetComponent<UnityEngine.AI.NavMeshAgent>();
                var ai = root.GetComponent<EnemyAI>();
                var patrol = root.GetComponent<EnemyPatrol>();
                var vision = root.GetComponent<MannequinVisionRenderer>();
                var guardObj = root.transform.Find("GuardObject");
                var anim = guardObj != null ? guardObj.GetComponent<Animator>() : null;
                var rHand = FindDeepChild(guardObj != null ? guardObj : root.transform, "mixamorig:RightHand");
                var sword = rHand != null ? rHand.Find("Sword Guard") : null;
                var swordCol = sword != null ? sword.GetComponent<BoxCollider>() : null;
                var swordWeapon = sword != null ? sword.GetComponent<EnemyWeapon>() : null;

                int enemyLayerColliders = 0;
                foreach (var col in root.GetComponentsInChildren<Collider>(true))
                {
                    if (col.gameObject.layer == root.layer) enemyLayerColliders++;
                }

                bool hasHitVfx = false, hasActiveTarget = false, hasTdPt = false, hasTdCanvas = false, hasTdCam = false;
                if (ai != null)
                {
                    var aiSo = new SerializedObject(ai);
                    hasHitVfx = aiSo.FindProperty("hitVfx")?.objectReferenceValue != null;
                    hasActiveTarget = aiSo.FindProperty("activeTargetObject")?.objectReferenceValue != null;
                    hasTdPt = aiSo.FindProperty("takedownPoint")?.objectReferenceValue != null;
                    hasTdCanvas = aiSo.FindProperty("takedownCanvas")?.objectReferenceValue != null;
                    hasTdCam = aiSo.FindProperty("takedownCamera")?.objectReferenceValue != null;
                }

                sb.Append("\"prefab\":{");
                sb.Append($"\"tag\":\"{Esc(root.tag)}\",\"layer\":{root.layer},\"layerName\":\"{Esc(LayerMask.LayerToName(root.layer))}\",");
                sb.Append($"\"enemyLayerColliders\":{enemyLayerColliders},");
                sb.Append($"\"capsule\":{(cap != null ? $"{{\"r\":{F(cap.radius)},\"h\":{F(cap.height)},\"c\":{Vec(cap.center)},\"trig\":{cap.isTrigger.ToString().ToLower()}}}" : "null")},");
                sb.Append($"\"rb\":{(rb != null ? $"{{\"kin\":{rb.isKinematic.ToString().ToLower()},\"constraints\":\"{rb.constraints}\"}}" : "null")},");
                sb.Append($"\"agent\":{(agent != null ? $"{{\"spd\":{F(agent.speed)},\"stop\":{F(agent.stoppingDistance)},\"r\":{F(agent.radius)},\"h\":{F(agent.height)}}}" : "null")},");
                sb.Append($"\"hasVisionRenderer\":{(vision != null).ToString().ToLower()},");
                sb.Append($"\"enemyAI\":{(ai != null ? $"{{\"anim\":{(ai.animator != null).ToString().ToLower()},\"weaponCol\":{(ai.weaponCollider != null).ToString().ToLower()},\"hitVfx\":{hasHitVfx.ToString().ToLower()},\"activeTarget\":{hasActiveTarget.ToString().ToLower()},\"takedownPt\":{hasTdPt.ToString().ToLower()},\"takedownCanvas\":{hasTdCanvas.ToString().ToLower()},\"takedownCam\":{hasTdCam.ToString().ToLower()},\"atkInt\":{F(ai.attackInterval)},\"atkRng\":{F(ai.attackRange)}}}" : "null")},");
                sb.Append($"\"enemyPatrol\":{(patrol != null ? $"{{\"freeflow\":{patrol.useFreeflowCombat.ToString().ToLower()},\"patrol\":{patrol.enablePatrol.ToString().ToLower()},\"meleeDist\":{F(patrol.meleeAttackDistance)}}}" : "null")},");
                sb.Append($"\"animator\":{(anim != null ? $"{{\"ctrl\":\"{Esc(anim.runtimeAnimatorController != null ? anim.runtimeAnimatorController.name : "null")}\",\"avatar\":\"{Esc(anim.avatar != null ? anim.avatar.name : "null")}\",\"valid\":{(anim.avatar != null && anim.avatar.isValid).ToString().ToLower()},\"human\":{(anim.avatar != null && anim.avatar.isHuman).ToString().ToLower()},\"rootMotion\":{anim.applyRootMotion.ToString().ToLower()},\"culling\":\"{anim.cullingMode}\"}}" : "null")},");
                sb.Append($"\"swordGuard\":{(sword != null ? $"{{\"found\":true,\"layer\":{sword.gameObject.layer},\"lpos\":{Vec(sword.localPosition)},\"leuler\":{Vec(sword.localEulerAngles)},\"lscl\":{Vec(sword.localScale)},\"boxEnabled\":{(swordCol != null && swordCol.enabled).ToString().ToLower()},\"boxTrig\":{(swordCol != null && swordCol.isTrigger).ToString().ToLower()},\"boxSize\":{(swordCol != null ? Vec(swordCol.size) : "null")},\"hasWeapon\":{(swordWeapon != null).ToString().ToLower()},\"dmg\":{(swordWeapon != null ? F(swordWeapon.damage) : "0")}}}" : "{\"found\":false}")}");
                sb.Append("},");

                // Sample post-bake clips directly on GuardObject using Male Standing PoseAvatar
                sb.Append("\"clips\":[");
                if (anim != null && anim.runtimeAnimatorController != null)
                {
                    var sampleGo = UnityEngine.Object.Instantiate(root);
                    sampleGo.hideFlags = HideFlags.HideAndDontSave;
                    var sampleGuardObj = sampleGo.transform.Find("GuardObject")?.gameObject ?? sampleGo;
                    var sHips = FindDeepChild(sampleGuardObj.transform, "mixamorig:Hips");
                    var sHead = FindDeepChild(sampleGuardObj.transform, "mixamorig:Head");
                    var sFoot = FindDeepChild(sampleGuardObj.transform, "mixamorig:RightFoot");
                    var sHand = FindDeepChild(sampleGuardObj.transform, "mixamorig:RightHand");
                    var sSword = sHand != null ? sHand.Find("Sword Guard") : null;
                    var clips = anim.runtimeAnimatorController.animationClips;
                    for (int i = 0; i < clips.Length; i++)
                    {
                        var c = clips[i];
                        if (i > 0) sb.Append(",");
                        c.SampleAnimation(sampleGuardObj, 0f);
                        Vector3 h0 = sHips != null ? sHips.position : Vector3.zero;
                        Vector3 f0 = sFoot != null ? sFoot.position : Vector3.zero;
                        float hd0 = sHead != null ? sHead.position.y : 0f;
                        float swordDist0 = (sHand != null && sSword != null) ? Vector3.Distance(sHand.position, sSword.position) : -1f;

                        c.SampleAnimation(sampleGuardObj, c.length * 0.5f);
                        Vector3 fMid = sFoot != null ? sFoot.position : Vector3.zero;
                        float hdMid = sHead != null ? sHead.position.y : 0f;

                        c.SampleAnimation(sampleGuardObj, c.length);
                        Vector3 h1 = sHips != null ? sHips.position : Vector3.zero;
                        float hd1 = sHead != null ? sHead.position.y : 0f;
                        sb.Append($"{{\"name\":\"{Esc(c.name)}\",\"len\":{F(c.length)},\"loop\":{c.isLooping.ToString().ToLower()},\"human\":{c.humanMotion.ToString().ToLower()},\"hipsDelta\":{Vec(h1 - h0)},\"footMidDelta\":{F(Vector3.Distance(f0, fMid))},\"headY\":[{F(hd0)},{F(hdMid)},{F(hd1)}],\"swordDist\":{F(swordDist0)}}}");
                    }
                    UnityEngine.Object.DestroyImmediate(sampleGo);
                }
                sb.Append("],");

                // Runtime Animator.Update(dt) test (with applyRootMotion=false) comparing Locomotion forward walk on Guard vs Enemy.prefab
                sb.Append("\"animatorPlaybackProbe\":{");
                try
                {
                    var testGuard = UnityEngine.Object.Instantiate(root);
                    testGuard.hideFlags = HideFlags.HideAndDontSave;
                    var tGo = testGuard.transform.Find("GuardObject")?.gameObject;
                    var tAnim = tGo != null ? tGo.GetComponent<Animator>() : null;
                    var tHips = FindDeepChild(testGuard.transform, "mixamorig:Hips");
                    Vector3 maxHipsXZ = Vector3.zero;
                    if (tAnim != null)
                    {
                        tAnim.Rebind();
                        tAnim.SetFloat("InputX", 0f);
                        tAnim.SetFloat("InputY", 1f);
                        tAnim.SetFloat("Speed", 1f);
                        tAnim.Play("Enemy_Locomotion", 0, 0f);
                        tAnim.Update(0f);
                        Vector3 startPos = tHips != null ? tHips.position : Vector3.zero;
                        for (int k = 1; k <= 20; k++)
                        {
                            tAnim.Update(0.065f);
                            if (tHips != null)
                            {
                                Vector3 d = tHips.position - startPos;
                                if (Mathf.Abs(d.x) > Mathf.Abs(maxHipsXZ.x)) maxHipsXZ.x = d.x;
                                if (Mathf.Abs(d.z) > Mathf.Abs(maxHipsXZ.z)) maxHipsXZ.z = d.z;
                            }
                        }
                    }
                    sb.Append($"\"guardWalkFwdMaxHipsDriftXZ\":[{F(maxHipsXZ.x)},{F(maxHipsXZ.z)}]");
                    UnityEngine.Object.DestroyImmediate(testGuard);

                    var enemyPrefabAsset = AssetDatabase.LoadAssetAtPath<GameObject>(EnemyPrefabPath);
                    if (enemyPrefabAsset != null)
                    {
                        var testEnemy = UnityEngine.Object.Instantiate(enemyPrefabAsset);
                        testEnemy.hideFlags = HideFlags.HideAndDontSave;
                        var eAnim = testEnemy.GetComponentInChildren<Animator>();
                        var eHips = FindDeepChild(testEnemy.transform, "mixamorig:Hips");
                        Vector3 eMax = Vector3.zero;
                        if (eAnim != null)
                        {
                            eAnim.Rebind();
                            eAnim.SetFloat("InputX", 0f);
                            eAnim.SetFloat("InputY", 1f);
                            eAnim.SetFloat("Speed", 1f);
                            eAnim.Play("Enemy_Locomotion", 0, 0f);
                            eAnim.Update(0f);
                            Vector3 eStart = eHips != null ? eHips.position : Vector3.zero;
                            for (int k = 1; k <= 20; k++)
                            {
                                eAnim.Update(0.065f);
                                if (eHips != null)
                                {
                                    Vector3 d = eHips.position - eStart;
                                    if (Mathf.Abs(d.x) > Mathf.Abs(eMax.x)) eMax.x = d.x;
                                    if (Mathf.Abs(d.z) > Mathf.Abs(eMax.z)) eMax.z = d.z;
                                }
                            }
                        }
                        sb.Append($",\"enemyWalkFwdMaxHipsDriftXZ\":[{F(eMax.x)},{F(eMax.z)}]");
                        UnityEngine.Object.DestroyImmediate(testEnemy);
                    }
                }
                catch (Exception ex) { sb.Append($"\"probeErr\":\"{Esc(ex.Message)}\""); }
                sb.Append("},");
            }
            finally
            {
                if (root != null) PrefabUtility.UnloadPrefabContents(root);
            }

            // 2. Verify active Tutorial scene
            var scene = SceneManager.GetActiveScene();
            sb.Append($"\"scene\":{{\"name\":\"{Esc(scene.name)}\",\"isDirty\":{scene.isDirty.ToString().ToLower()},");

            var allEnemies = UnityEngine.Object.FindObjectsByType<EnemyAI>(FindObjectsSortMode.None);
            sb.Append("\"enemies\":[");
            for (int i = 0; i < allEnemies.Length; i++)
            {
                var e = allEnemies[i];
                var ep = e.GetComponent<EnemyPatrol>();
                var cam = e.TakedownCamera;
                if (i > 0) sb.Append(",");
                sb.Append("{");
                sb.Append($"\"name\":\"{Esc(e.gameObject.name)}\",\"tag\":\"{Esc(e.gameObject.tag)}\",\"layer\":{e.gameObject.layer},");
                sb.Append($"\"ctrl\":\"{Esc(e.animator != null && e.animator.runtimeAnimatorController != null ? e.animator.runtimeAnimatorController.name : "null")}\",");
                sb.Append($"\"avatarValid\":{(e.animator != null && e.animator.avatar != null && e.animator.avatar.isValid).ToString().ToLower()},");
                sb.Append($"\"weaponCol\":{(e.weaponCollider != null).ToString().ToLower()},");
                sb.Append($"\"patrol\":{(ep != null).ToString().ToLower()},");
                sb.Append($"\"tdLookAt\":\"{Esc(cam != null && cam.LookAt != null ? cam.LookAt.name : "null")}\"");
                sb.Append("}");
            }
            sb.Append("],");

            bool hasStrayRootGuard = false;
            bool hasStrayRootSword = false;
            GameObject rocks3 = null;
            GameObject decorRoot = null;
            foreach (var r in scene.GetRootGameObjects())
            {
                if (r.name == "Guard") hasStrayRootGuard = true;
                if (r.name == "Sword Guard") hasStrayRootSword = true;
                if (r.name == "TutorialCourtyardDecor") decorRoot = r;
                var r3 = r.transform.Find("Rocks (3)");
                if (r3 != null) rocks3 = r3.gameObject;
            }

            int courtyardStoneCount = 0;
            if (decorRoot != null)
            {
                foreach (Transform t in decorRoot.GetComponentsInChildren<Transform>(true))
                {
                    if (t.name.Contains("StonePath") || t.name.Contains("StonePlinth") || t.name.StartsWith("stones", StringComparison.OrdinalIgnoreCase))
                        courtyardStoneCount++;
                }
            }

            var courtyardRockNames = new List<string>();
            foreach (var mr in UnityEngine.Object.FindObjectsByType<MeshRenderer>(FindObjectsInactive.Exclude, FindObjectsSortMode.None))
            {
                var mf = mr.GetComponent<MeshFilter>();
                string mName = mf != null && mf.sharedMesh != null ? mf.sharedMesh.name : "";
                string goName = mr.gameObject.name;
                bool looksLikeStone = goName.IndexOf("rock", StringComparison.OrdinalIgnoreCase) >= 0
                    || goName.IndexOf("stone", StringComparison.OrdinalIgnoreCase) >= 0
                    || goName.IndexOf("batu", StringComparison.OrdinalIgnoreCase) >= 0
                    || mName.IndexOf("rock", StringComparison.OrdinalIgnoreCase) >= 0
                    || mName.IndexOf("stone", StringComparison.OrdinalIgnoreCase) >= 0;
                if (!looksLikeStone) continue;
                Vector3 c = mr.bounds.center;
                if (c.x >= -210f && c.x <= -142f && c.z >= 335f && c.z <= 412f && c.y >= 54f && c.y <= 70f)
                {
                    courtyardRockNames.Add($"{goName}@{F(c.x)},{F(c.y)},{F(c.z)}[{mName}]");
                }
            }

            var dl = GameObject.Find("Directional Light")?.GetComponent<Light>();
            var tri = UnityEngine.AI.NavMesh.CalculateTriangulation();

            sb.Append($"\"hasStrayRootGuard\":{hasStrayRootGuard.ToString().ToLower()},");
            sb.Append($"\"hasStrayRootSword\":{hasStrayRootSword.ToString().ToLower()},");
            sb.Append($"\"rocks3Active\":{(rocks3 != null && rocks3.activeSelf).ToString().ToLower()},");
            sb.Append($"\"courtyardStoneObjects\":{courtyardStoneCount},");
            sb.Append($"\"courtyardRocksFound\":[\"{string.Join("\",\"", courtyardRockNames.ConvertAll(Esc))}\"],");
            sb.Append($"\"navMeshVerts\":{(tri.vertices != null ? tri.vertices.Length : 0)},");
            sb.Append($"\"ambientMode\":\"{RenderSettings.ambientMode}\",\"fog\":{RenderSettings.fog.ToString().ToLower()},");
            sb.Append($"\"dirLight\":{(dl != null ? $"{{\"rot\":[{F(dl.transform.rotation.x)},{F(dl.transform.rotation.y)},{F(dl.transform.rotation.z)},{F(dl.transform.rotation.w)}],\"int\":{F(dl.intensity)},\"temp\":{F(dl.colorTemperature)}}}" : "null")}");
            sb.Append("}}");
            return sb.ToString();
        }

        private static Transform FindDeepChild(Transform parent, string name)
        {
            if (parent == null) return null;
            if (parent.name == name) return parent;
            foreach (Transform ch in parent)
            {
                var found = FindDeepChild(ch, name);
                if (found != null) return found;
            }
            return null;
        }

        private static string InspectFbxJson(string path)
        {
            var sb = new StringBuilder();
            sb.Append("{");
            sb.Append($"\"path\":\"{Esc(path)}\",");
            var imp = AssetImporter.GetAtPath(path) as ModelImporter;
            if (imp != null)
            {
                sb.Append($"\"animType\":\"{imp.animationType}\",\"avatarSetup\":\"{imp.avatarSetup}\",\"srcAvatar\":\"{Esc(imp.sourceAvatar != null ? imp.sourceAvatar.name : "null")}\",");
                sb.Append("\"takes\":[");
                var takes = imp.importedTakeInfos;
                for (int i = 0; i < takes.Length; i++)
                {
                    if (i > 0) sb.Append(",");
                    var tk = takes[i];
                    sb.Append($"{{\"name\":\"{Esc(tk.name)}\",\"defClip\":\"{Esc(tk.defaultClipName)}\",\"start\":{F(tk.bakeStartTime)},\"stop\":{F(tk.bakeStopTime)},\"fps\":{F(tk.sampleRate)}}}");
                }
                sb.Append("],\"clipAnimations\":[");
                var cas = imp.clipAnimations;
                for (int i = 0; i < cas.Length; i++)
                {
                    if (i > 0) sb.Append(",");
                    var ca = cas[i];
                    sb.Append($"{{\"name\":\"{Esc(ca.name)}\",\"first\":{F(ca.firstFrame)},\"last\":{F(ca.lastFrame)},\"loopTime\":{ca.loopTime.ToString().ToLower()}}}");
                }
                sb.Append("],");
            }
            sb.Append("\"clips\":[");
            var objs = AssetDatabase.LoadAllAssetsAtPath(path);
            bool firstClip = true;
            foreach (var o in objs)
            {
                if (o is AnimationClip clip && !clip.name.StartsWith("__preview__"))
                {
                    if (!firstClip) sb.Append(",");
                    firstClip = false;
                    sb.Append($"{{\"name\":\"{Esc(clip.name)}\",\"len\":{F(clip.length)},\"fps\":{F(clip.frameRate)},\"loop\":{clip.isLooping.ToString().ToLower()}}}");
                }
            }
            sb.Append("]}");
            return sb.ToString();
        }

        private static string F(float v) => v.ToString("0.###", CultureInfo.InvariantCulture);
        private static string F(string formatted) => formatted;
        private static string Vec(Vector3 v) => $"[{F(v.x)},{F(v.y)},{F(v.z)}]";

        private static string Esc(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            return s.Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\n", "\\n").Replace("\r", "");
        }
    }
}
