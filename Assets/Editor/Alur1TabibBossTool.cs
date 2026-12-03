using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using Cinemachine;
using Unity.FantasyKingdom;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using Wirabaya.UI;

namespace Wirabaya.EditorTools
{
    [InitializeOnLoad]
    public static class Alur1TabibBossTool
    {
        public const string MainMenuScenePath = "Assets/Alur/Main Menu.unity";
        public const string CutsceneScenePath = "Assets/Alur/CutsceneWirabaya.unity";
        public const string TutorialScenePath = "Assets/Alur/Tutorial.unity";
        public const string Alur1ScenePath = "Assets/Alur/Alur 1.unity";
        public const string AlurBossScenePath = "Assets/Alur/Boss.unity";
        public const string BossScenePath = "Assets/Scenes/BossScene.unity";
        public const string NpcControllerPath = "Assets/8-12-2026/Npc_Animator 1.controller";

        public static string InspectAllPresentationTargets()
        {
            if (EditorApplication.isPlaying)
                return "{\"status\":\"error\",\"error\":\"Stop Play Mode first.\"}";

            string startScene = EditorSceneManager.GetActiveScene().path;
            var sb = new StringBuilder();
            sb.Append("{");

            // 1. Inspect Main Menu + Cutscene
            var mm = EditorSceneManager.OpenScene(MainMenuScenePath, OpenSceneMode.Single);
            var mmDir = UnityEngine.Object.FindFirstObjectByType<MainMenuDirector>(FindObjectsInactive.Include);
            var mmSet = UnityEngine.Object.FindFirstObjectByType<MainMenuSettingsController>(FindObjectsInactive.Include);
            sb.Append($"\"mainMenu\":{{\"loaded\":{mm.IsValid().ToString().ToLower()},\"dir\":{(mmDir != null).ToString().ToLower()},\"set\":{(mmSet != null).ToString().ToLower()}}},");

            // 2. Inspect Assets/Alur/Boss.unity thoroughly
            sb.Append("\"alurBoss\":");
            sb.Append(InspectBossSceneLike(AlurBossScenePath));
            sb.Append(",");

            // 3. Inspect Assets/Scenes/BossScene.unity for comparison
            sb.Append("\"scenesBoss\":");
            sb.Append(InspectBossSceneLike(BossScenePath));
            sb.Append(",");

            // 4. Inspect Alur 1 current state (Tabib, Nenek, Quests, Empty Audio count)
            var a1 = EditorSceneManager.OpenScene(Alur1ScenePath, OpenSceneMode.Single);
            var tabibGo = GameObject.Find("Warrior Idle (1)");
            var tabibAnim = tabibGo != null ? tabibGo.GetComponentInChildren<Animator>(true) : null;
            var tabibDlg = tabibGo != null ? tabibGo.GetComponent<NPCDialogueTrigger>() : null;
            var tabibIo = tabibGo != null ? tabibGo.GetComponent<InteractObject>() : null;
            var portalGo = GameObject.Find("GerbangArenaBoss");
            var qdb = UnityEngine.Object.FindFirstObjectByType<QuestDatabase>(FindObjectsInactive.Include);
            var qm = UnityEngine.Object.FindFirstObjectByType<QuestManager>(FindObjectsInactive.Include);

            int emptyClipFields = 0, emptySrcFields = 0, emptyAudioSources = 0;
            CountEmptyAudio(out emptyClipFields, out emptySrcFields, out emptyAudioSources);

            var qList = new List<string>();
            if (qdb != null && qdb.allQuests != null)
            {
                foreach (var q in qdb.allQuests)
                {
                    if (q != null) qList.Add($"{q.name}({q.questId})");
                }
            }

            // Check AudioClip availability of key SFX packs
            string[] checkClips = new[]
            {
                "Assets/8-12-2026/sfx/YTSave.to_YouTube_Media_xeAb_MoPaXw_BACKSOUND-GAMELAN-JAWA-LAGGAM-BACKGROUND-MUSIC-NO-COPYRIGHT_007_vbr (1).mp3",
                "Assets/25 Rpg Game Tracks/Action 1 (Loop).wav",
                "Assets/25 Rpg Game Tracks/Victory.wav",
                "Assets/WhatSoundsNice/Adventure Music & SFX/SFX/One-Shots/jump01.wav",
                "Assets/StarterAssets/ThirdPersonController/Character/Sfx/Player_Land.wav",
                "Assets/Vefects/Wind VFX URP/SFX/SFX_Vefects_Wind_VFX_Wind_On_OneShot.wav",
                "Assets/Asset/Audio/Player/playerstealthtakedown.mp3",
                "Assets/WhatSoundsNice/Adventure Music & SFX/SFX/One-Shots/damage02.wav",
                "Assets/Vefects/Free Fire VFX URP/Audio/SFX_FireMedium_L.wav",
                "Assets/SFX Packs/General RPG SFX Pack/Doors SFX/Door Open.wav",
                "Assets/SFX Packs/General RPG SFX Pack/Doors SFX/Door Close.wav",
                "Assets/SFX Packs/General RPG SFX Pack/Magic SFX/Holy Magic.wav"
            };
            var missingClips = new List<string>();
            foreach (var cp in checkClips)
                if (AssetDatabase.LoadAssetAtPath<AudioClip>(cp) == null) missingClips.Add(cp);

            sb.Append($"\"alur1\":{{\"loaded\":{a1.IsValid().ToString().ToLower()},\"tabibFound\":{(tabibGo != null).ToString().ToLower()},\"tabibHasCtrl\":{(tabibAnim != null && tabibAnim.runtimeAnimatorController != null).ToString().ToLower()},\"tabibHasDlg\":{(tabibDlg != null).ToString().ToLower()},\"tabibHasIo\":{(tabibIo != null).ToString().ToLower()},\"portalFound\":{(portalGo != null).ToString().ToLower()},\"quests\":[\"{string.Join("\",\"", qList.ConvertAll(Esc))}\"],\"qmCompleteListeners\":{(qm != null ? qm.onAllQuestsCompleted.GetPersistentEventCount() : -1)},\"emptyClipFields\":{emptyClipFields},\"emptySrcFields\":{emptySrcFields},\"emptyAudioSources\":{emptyAudioSources},\"missingCheckClips\":[\"{string.Join("\",\"", missingClips.ConvertAll(Esc))}\"]}},");

            // 5. BuildSettings
            sb.Append("\"buildSettings\":[");
            for (int i = 0; i < EditorBuildSettings.scenes.Length; i++)
            {
                if (i > 0) sb.Append(",");
                sb.Append($"{{\"p\":\"{Esc(EditorBuildSettings.scenes[i].path)}\",\"e\":{EditorBuildSettings.scenes[i].enabled.ToString().ToLower()}}}");
            }
            sb.Append("]}");

            if (!string.IsNullOrEmpty(startScene))
                EditorSceneManager.OpenScene(startScene, OpenSceneMode.Single);

            return sb.ToString();
        }

        public static string InspectBossUnityDetail()
        {
            if (EditorApplication.isPlaying)
                return "{\"status\":\"error\",\"error\":\"Stop Play Mode first.\"}";

            EditorSceneManager.OpenScene(AlurBossScenePath, OpenSceneMode.Single);
            var sb = new StringBuilder();
            sb.Append("{");

            var qdb = UnityEngine.Object.FindFirstObjectByType<QuestDatabase>(FindObjectsInactive.Include);
            var qm = UnityEngine.Object.FindFirstObjectByType<QuestManager>(FindObjectsInactive.Include);
            sb.Append($"\"autoStartQuest\":\"{Esc(qm != null && qm.autoStartQuest != null ? qm.autoStartQuest.name + ":" + qm.autoStartQuest.questId : "null")}\",");
            sb.Append($"\"qmListeners\":{(qm != null ? qm.onAllQuestsCompleted.GetPersistentEventCount() : -1)},");
            sb.Append("\"quests\":[");
            if (qdb != null && qdb.allQuests != null)
            {
                for (int i = 0; i < qdb.allQuests.Count; i++)
                {
                    var q = qdb.allQuests[i];
                    if (i > 0) sb.Append(",");
                    if (q == null) { sb.Append("null"); continue; }
                    var objs = new List<string>();
                    if (q.objectives != null) foreach (var o in q.objectives) objs.Add($"{o.objectiveId}({o.type}:{o.targetAmount})");
                    sb.Append($"{{\"name\":\"{Esc(q.name)}\",\"id\":\"{Esc(q.questId)}\",\"objs\":[\"{string.Join("\",\"", objs.ConvertAll(Esc))}\"]}}");
                }
            }
            sb.Append("],");

            var plant = GameObject.Find("MagicalPlantDropPrototype");
            var plantDi = plant != null ? plant.GetComponent<DroppedItem>() : null;
            sb.Append($"\"plant\":{(plant != null ? $"{{\"act\":{plant.activeSelf.ToString().ToLower()},\"item\":\"{Esc(plantDi != null && plantDi.itemData != null ? plantDi.itemData.name : "null")}\"}}" : "null")},");

            var nenekLay = GameObject.Find("NPC_NenekLaying");
            var nenekDlg = nenekLay != null ? nenekLay.GetComponent<NPCDialogueTrigger>() : null;
            var nenekIo = nenekLay != null ? nenekLay.GetComponent<InteractObject>() : null;
            sb.Append($"\"nenekLaying\":{(nenekLay != null ? $"{{\"act\":{nenekLay.activeSelf.ToString().ToLower()},\"reqObj\":\"{Esc(nenekIo != null ? nenekIo.requireCompletedObjectiveId : "")}\",\"compEnd\":\"{Esc(nenekDlg != null ? nenekDlg.completeObjectiveIdOnEnd : "")}\",\"dlg\":\"{Esc(nenekDlg != null && nenekDlg.dialogue != null ? nenekDlg.dialogue.name : "null")}\"}}" : "null")},");

            var boar = UnityEngine.Object.FindFirstObjectByType<BoarBossAI>(FindObjectsInactive.Include);
            if (boar != null)
            {
                var colCount = boar.GetComponentsInChildren<Collider>(true).Length;
                var nma = boar.GetComponent<NavMeshAgent>();
                var rb = boar.GetComponent<Rigidbody>();
                var bAnim = boar.GetComponentInChildren<Animator>(true);
                sb.Append($"\"boarDetail\":{{\"colCount\":{colCount},\"hasAgent\":{(nma != null).ToString().ToLower()},\"hasRb\":{(rb != null).ToString().ToLower()},\"avatar\":\"{Esc(bAnim != null && bAnim.avatar != null ? bAnim.avatar.name : "null")}\",\"tag\":\"{Esc(boar.tag)}\",\"wallLayer\":{boar.wallLayer.value},\"rockPrefab\":{(boar.rockPrefab != null).ToString().ToLower()},\"telegraphPrefab\":{(boar.telegraphPrefab != null).ToString().ToLower()}}}");
            }
            else sb.Append("\"boarDetail\":null");

            sb.Append("}");
            return sb.ToString();
        }

        private static string InspectBossSceneLike(string path)
        {
            if (!System.IO.File.Exists(path)) return "{\"exists\":false}";
            var s = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
            var sb = new StringBuilder();
            sb.Append("{");
            sb.Append($"\"exists\":true,\"path\":\"{Esc(path)}\",");

            var tpc = UnityEngine.Object.FindFirstObjectByType<StarterAssets.ThirdPersonController>(FindObjectsInactive.Include);
            var boar = UnityEngine.Object.FindFirstObjectByType<BoarBossAI>(FindObjectsInactive.Include);
            var bear = UnityEngine.Object.FindFirstObjectByType<BossAI>(FindObjectsInactive.Include);
            var mgr = UnityEngine.Object.FindFirstObjectByType<BossArenaManager>(FindObjectsInactive.Include);
            var bUI = UnityEngine.Object.FindFirstObjectByType<BossUI>(FindObjectsInactive.Include);
            var fader = UnityEngine.Object.FindFirstObjectByType<ScreenFader>(FindObjectsInactive.Include);
            var gsm = UnityEngine.Object.FindFirstObjectByType<GameSceneManager>(FindObjectsInactive.Include);
            var am = UnityEngine.Object.FindFirstObjectByType<AudioManager>(FindObjectsInactive.Include);
            var bgm = UnityEngine.Object.FindFirstObjectByType<SceneBGMStarter>(FindObjectsInactive.Include);
            var qm = UnityEngine.Object.FindFirstObjectByType<QuestManager>(FindObjectsInactive.Include);
            var cam = Camera.main;

            // Check NavMesh
            var tri = NavMesh.CalculateTriangulation();

            int cF, sF, aS;
            CountEmptyAudio(out cF, out sF, out aS);

            // Check key unique objects in Boss.unity like BoarBoss, BossPrototype, MagicalPlantDropPrototype, NPC_NenekLaying
            var keyObjs = new List<string>();
            foreach (var name in new[] { "BoarBoss", "BossPrototype", "MagicalPlantDropPrototype", "NPC_NenekLaying", "BossManager", "AudioManager" })
            {
                var go = GameObject.Find(name);
                if (go != null)
                {
                    var comps = new List<string>();
                    foreach (var c in go.GetComponents<Component>()) if (c != null) comps.Add(c.GetType().Name);
                    keyObjs.Add($"{name}(act={go.activeSelf},pos={Vec(go.transform.position)},layer={go.layer},comps=[{string.Join(",", comps)}])");
                }
            }

            // Canvas children if present
            var canvasGo = GameObject.Find("Canvas");
            var canvasChildren = new List<string>();
            if (canvasGo != null)
                foreach (Transform ch in canvasGo.transform)
                    canvasChildren.Add($"{ch.name}(act={ch.gameObject.activeSelf})");

            sb.Append($"\"tpc\":{(tpc != null).ToString().ToLower()},\"playerPos\":{(tpc != null ? Vec(tpc.transform.position) : "null")},\"cam\":{(cam != null ? "\"" + Esc(cam.name) + "\"" : "null")},");
            if (boar != null)
            {
                var bAnim = boar.GetComponentInChildren<Animator>(true);
                sb.Append($"\"boar\":{{\"act\":{boar.gameObject.activeSelf.ToString().ToLower()},\"pos\":{Vec(boar.transform.position)},\"layer\":{boar.gameObject.layer},\"autoStart\":{boar.autoStart.ToString().ToLower()},\"data\":\"{Esc(boar.data != null ? boar.data.name : "null")}\",\"ctrl\":\"{Esc(bAnim != null && bAnim.runtimeAnimatorController != null ? bAnim.runtimeAnimatorController.name : "null")}\",\"playerRef\":\"{Esc(boar.player != null ? boar.player.name : "null")}\",\"uiRef\":\"{Esc(boar.bossUI != null ? boar.bossUI.name : "null")}\"}},");
            }
            else sb.Append("\"boar\":null,");

            sb.Append($"\"bear\":{(bear != null && bear.gameObject.activeInHierarchy).ToString().ToLower()},");
            sb.Append($"\"mgr\":{(mgr != null ? $"{{\"boarRef\":{(mgr.boarBossAI != null).ToString().ToLower()},\"bearRef\":{(mgr.bossAI != null).ToString().ToLower()},\"uiRef\":{(mgr.bossUI != null).ToString().ToLower()},\"next\":\"{Esc(mgr.nextSceneName)}\",\"obj\":\"{Esc(mgr.objectiveToComplete)}\",\"delay\":{F(mgr.delayBeforeNextScene)}}}" : "null")},");
            sb.Append($"\"hasUI\":{(bUI != null).ToString().ToLower()},\"hasFader\":{(fader != null).ToString().ToLower()},\"hasGSM\":{(gsm != null).ToString().ToLower()},\"hasAM\":{(am != null).ToString().ToLower()},\"hasBGM\":{(bgm != null).ToString().ToLower()},\"hasQM\":{(qm != null).ToString().ToLower()},");
            sb.Append($"\"navVerts\":{(tri.vertices != null ? tri.vertices.Length : 0)},");
            sb.Append($"\"emptyClipFields\":{cF},\"emptySrcFields\":{sF},\"emptyAudioSources\":{aS},");
            sb.Append($"\"keyObjs\":[\"{string.Join("\",\"", keyObjs.ConvertAll(Esc))}\"],");
            sb.Append($"\"canvasChildren\":[\"{string.Join("\",\"", canvasChildren.ConvertAll(Esc))}\"]");
            sb.Append("}");
            return sb.ToString();
        }

        public static string SetupAlur1TabibBossAndAudioFull()
        {
            if (EditorApplication.isPlaying)
                return "{\"status\":\"error\",\"error\":\"Hentikan Play Mode terlebih dahulu.\"}";

            const string dirAlur1So = "Assets/ScriptableObject/Quests/Alur1";
            if (!AssetDatabase.IsValidFolder(dirAlur1So))
            {
                AssetDatabase.CreateFolder("Assets/ScriptableObject/Quests", "Alur1");
            }

            // 1. Buat / Update DialogueData Nenek -> Tabib (setelah berburu, Nenek suruh temui Tabib)
            var dlgNenekKeTabib = CreateOrUpdateDialogueAsset(
                $"{dirAlur1So}/Act1_Alur1_NenekKeTabib.asset",
                new List<DialogueNode>
                {
                    Node("Nenek", "Uhuk... uhuk... Napas Nenek makin sesak dan badan terasa dingin sekali, cu...", DialogueCameraType.NPC),
                    Node("Wirabaya", "Wajah Nenek pucat sekali! Ini bukan sekadar masuk angin biasa. Aku harus segera mencari pengobatan!", DialogueCameraType.Player),
                    NodeChoice("Nenek", "Pergilah menemui Tabib di kediamannya di selatan desa... Hanya beliau yang tahu penawar sakit tua ini.", DialogueCameraType.NPC, new[]
                    {
                        Choice("Baik Nek, aku langsung menemui Tabib sekarang!", new List<DialogueNode>
                        {
                            Node("Wirabaya", "Bertahanlah di dalam rumah yang hangat, Nek. Aku akan segera menemui Tabib!", DialogueCameraType.Player, true)
                        }),
                        Choice("Apakah Tabib tahu letak obatnya?", new List<DialogueNode>
                        {
                            Node("Nenek", "Beliau pernah menyebut Bunga Penawar di rimba keramat. Temui beliau agar dijelaskan petunjuk dan bahayanya.", DialogueCameraType.NPC),
                            Node("Wirabaya", "Mengerti, Nek. Tunggu di rumah, aku segera ke kediaman Tabib!", DialogueCameraType.Player, true)
                        })
                    })
                });

            // 2. Buat / Update DialogueData Tabib -> Arena Boss
            var dlgTabib = CreateOrUpdateDialogueAsset(
                $"{dirAlur1So}/Act1_Alur1_Tabib.asset",
                new List<DialogueNode>
                {
                    Node("Tabib", "Syukurlah kamu datang, Wirabaya. Kabar memburuknya kondisi Nenekmu sudah sampai kepadaku.", DialogueCameraType.NPC),
                    Node("Wirabaya", "Tabib, kumohon bantuannya! Obat apa yang bisa menyembuhkan Nenek secepatnya?", DialogueCameraType.Player),
                    NodeChoice("Tabib", "Hanya sari Bunga Penawar Rimba yang dapat menolongnya. Namun bunga keramat itu kini dijaga seekor Raja Babi Hutan buas di arena hutan sebelah sana!", DialogueCameraType.NPC, new[]
                    {
                        Choice("Di mana gerbang arena itu? Aku siap menghadapinya!", new List<DialogueNode>
                        {
                            Node("Tabib", "Gerbang cahaya menuju Arena Penjaga Bunga sudah terbuka di jalur depan kediamanku ini. Siapkan nyali, tangkisan, dan jurusmu!", DialogueCameraType.NPC),
                            Node("Wirabaya", "Demi kesembuhan Nenek, Raja Babi Hutan sekalipun akan aku hadapi!", DialogueCameraType.Player, true)
                        }),
                        Choice("Bagaimana cara menghadapi Raja Babi Hutan itu?", new List<DialogueNode>
                        {
                            Node("Tabib", "Waspadai serudukannya saat ia membidik dan lemparan batu besar ketika ia mengamuk. Menghindarlah tepat waktu lalu serang balik!", DialogueCameraType.NPC),
                            Node("Wirabaya", "Terima kasih petunjuknya, Tabib. Aku menuju gerbang arena sekarang!", DialogueCameraType.Player, true)
                        })
                    })
                });

            // 3. Quest 4 (hanya obj_BicaraNenek2), Quest 5 (Tabib -> Trigger Boss), & Quest 6 (Boss Fight)
            var q4NenekTabib = CreateOrUpdateQuestAsset(
                $"{dirAlur1So}/QAlur1_Quest4_NenekTabib.asset",
                "alur1_quest_04_nenek_tabib",
                "Kondisi Nenek Memburuk",
                "Segera kembali ke rumah dan periksa kondisi Nenek setelah berburu.",
                new List<ObjectiveData>
                {
                    new ObjectiveData
                    {
                        objectiveId = "obj_BicaraNenek2",
                        description = "Kembali dan bicara dengan Nenek",
                        type = ObjectiveType.Talk,
                        targetAmount = 1
                    }
                });

            var q5Tabib = CreateOrUpdateQuestAsset(
                $"{dirAlur1So}/QAlur1_Quest5_Tabib.asset",
                "alur1_quest_05_tabib",
                "Petunjuk Tabib",
                "Temui Tabib di selatan desa, lalu masuki Gerbang Arena Penjaga Bunga Penawar.",
                new List<ObjectiveData>
                {
                    new ObjectiveData
                    {
                        objectiveId = "obj_TemuiTabib",
                        description = "Temui & bicara dengan Tabib di selatan desa",
                        type = ObjectiveType.Talk,
                        targetAmount = 1
                    },
                    new ObjectiveData
                    {
                        objectiveId = "obj_MenujuBungaBoss",
                        description = "Masuki Gerbang Arena Penjaga Bunga (Boss Fight)",
                        type = ObjectiveType.Reach,
                        targetAmount = 1
                    }
                });

            var q6Boss = CreateOrUpdateQuestAsset(
                $"{dirAlur1So}/QAlur1_Quest6_Boss.asset",
                "alur1_quest_06_boss",
                "Penjaga Bunga Penawar",
                "Kalahkan Raja Babi Hutan penjaga Bunga Penawar Rimba untuk menyelamatkan Nenek!",
                new List<ObjectiveData>
                {
                    new ObjectiveData
                    {
                        objectiveId = "obj_BossPenjagaBunga",
                        description = "Kalahkan Raja Babi Hutan penjaga bunga",
                        type = ObjectiveType.Kill,
                        targetAmount = 1
                    }
                });

            // 4. Isi ParkourAction SFX yang masih kosong
            AssignParkourClip("Assets/ScriptableObject/Parkour/ClimbUp.asset", "Assets/Essential UI SFX/Preview of the full packs/Footsteps Foley SFX/footstep_wood.wav");
            AssignParkourClip("Assets/ScriptableObject/Parkour/JumpUp.asset", "Assets/WhatSoundsNice/Adventure Music & SFX/SFX/One-Shots/jump02.wav");
            AssignParkourClip("Assets/ScriptableObject/Parkour/VaultBox.asset", "Assets/Essential UI SFX/Preview of the full packs/Footsteps Foley SFX/footstep_dirt.wav");
            AssignParkourClip("Assets/ScriptableObject/Parkour/VaultFence.asset", "Assets/WhatSoundsNice/Adventure Music & SFX/SFX/One-Shots/jump01.wav");
            AssignParkourClip("Assets/ScriptableObject/Parkour/VaultLongFence.asset", "Assets/WhatSoundsNice/Adventure Music & SFX/SFX/One-Shots/jump03.wav");

            // 5. Rapikan AudioManager.prefab (Gamelan BGM_1 + SFX tanpa slot kosong)
            UpdateAudioManagerPrefab();

            // 6. Konfigurasi Alur 1.unity (Nenek -> Tabib -> GerbangArenaBoss -> SFX)
            var alur1 = EditorSceneManager.OpenScene(Alur1ScenePath, OpenSceneMode.Single);

            NPCDialogueTrigger nenekDlg = null;
            foreach (var d in UnityEngine.Object.FindObjectsByType<NPCDialogueTrigger>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (d.name.IndexOf("nenek", StringComparison.OrdinalIgnoreCase) >= 0) { nenekDlg = d; break; }
            }
            CinemachineVirtualCameraBase sharedPlayerCam = nenekDlg != null ? nenekDlg.playerCamera : FindVCam("DialogueCam");
            CinemachineVirtualCameraBase sharedChoiceCam = nenekDlg != null ? nenekDlg.choiceCamera : FindVCam("MainChoiceCam");
            if (nenekDlg != null)
            {
                nenekDlg.stageOverrides = new[]
                {
                    new NPCDialogueTrigger.QuestDialogueOverride
                    {
                        requiredActiveObjectiveId = "obj_BicaraNenek2",
                        dialogue = dlgNenekKeTabib,
                        completeObjectiveIdOnEnd = "obj_BicaraNenek2"
                    }
                };
                EditorUtility.SetDirty(nenekDlg);
            }

            // Tabib: Warrior Idle (1)
            var tabibGo = GameObject.Find("Warrior Idle (1)");
            if (tabibGo == null)
                return "{\"status\":\"error\",\"error\":\"Objek 'Warrior Idle (1)' tidak ditemukan di Alur 1.unity!\"}";

            int interactLayer = LayerMask.NameToLayer("Interactable");
            if (interactLayer >= 0) tabibGo.layer = interactLayer;

            var npcCtrl = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(NpcControllerPath);
            Avatar tabibAvatar = null;
            foreach (var o in AssetDatabase.LoadAllAssetsAtPath("Assets/8-12-2026/Warrior Idle (1).fbx"))
                if (o is Avatar a && a.isValid && a.isHuman) { tabibAvatar = a; break; }

            var tabibAnim = GetOrAdd<Animator>(tabibGo);
            tabibAnim.runtimeAnimatorController = npcCtrl;
            if (tabibAvatar != null) tabibAnim.avatar = tabibAvatar;
            tabibAnim.applyRootMotion = false;
            tabibAnim.updateMode = AnimatorUpdateMode.Normal;
            tabibAnim.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            EditorUtility.SetDirty(tabibAnim);

            var tabibCap = GetOrAdd<CapsuleCollider>(tabibGo);
            tabibCap.isTrigger = false;
            tabibCap.center = new Vector3(0f, 2.75f, 0f);
            tabibCap.radius = 1.0f;
            tabibCap.height = 5.5f;

            var tabibBox = GetOrAdd<BoxCollider>(tabibGo);
            tabibBox.isTrigger = true;
            tabibBox.center = new Vector3(0f, 2.5f, 0f);
            tabibBox.size = new Vector3(8.5f, 5.5f, 8.5f);

            Transform lookTf = tabibGo.transform.Find("TabibLookTarget");
            if (lookTf == null)
            {
                var lookGo = new GameObject("TabibLookTarget");
                lookTf = lookGo.transform;
                lookTf.SetParent(tabibGo.transform, false);
            }
            lookTf.position = tabibGo.transform.position + Vector3.up * 1.42f;

            var camGo = GameObject.Find("TabibDialogueCam");
            if (camGo == null) camGo = new GameObject("TabibDialogueCam");
            camGo.transform.SetParent(null, true);
            Vector3 tPos = tabibGo.transform.position;
            Vector3 tFwd = tabibGo.transform.forward.normalized;
            Vector3 tRight = tabibGo.transform.right.normalized;
            Vector3 camPos = tPos + tFwd * 2.15f + tRight * 0.35f + Vector3.up * 1.50f;
            if (Terrain.activeTerrain != null)
            {
                float minY = Terrain.activeTerrain.SampleHeight(camPos) + Terrain.activeTerrain.transform.position.y + 1.15f;
                if (camPos.y < minY) camPos.y = minY;
            }
            camGo.transform.position = camPos;
            camGo.transform.LookAt(lookTf.position);
            var tabibCam = GetOrAdd<CinemachineVirtualCamera>(camGo);
            tabibCam.Priority = 10;
            tabibCam.m_LookAt = lookTf;
            var lens = tabibCam.m_Lens;
            lens.FieldOfView = 45f;
            tabibCam.m_Lens = lens;
            EditorUtility.SetDirty(tabibCam);

            var tabibDlg = GetOrAdd<NPCDialogueTrigger>(tabibGo);
            tabibDlg.dialogue = dlgTabib;
            tabibDlg.npcCamera = tabibCam;
            tabibDlg.playerCamera = sharedPlayerCam;
            tabibDlg.choiceCamera = sharedChoiceCam;
            tabibDlg.npcAnimator = tabibAnim;
            tabibDlg.facePlayer = true;
            tabibDlg.completeObjectiveIdOnEnd = "obj_TemuiTabib";
            tabibDlg.stageOverrides = Array.Empty<NPCDialogueTrigger.QuestDialogueOverride>();
            EditorUtility.SetDirty(tabibDlg);

            var tabibIO = GetOrAdd<InteractObject>(tabibGo);
            tabibIO.interactionText = "Bicara dengan Tabib";
            tabibIO.useAreaTrigger = true;
            tabibIO.allowBothRaycastAndTrigger = true;
            tabibIO.requireCompletedObjectiveId = "obj_BicaraNenek2";
            tabibIO.objectiveId = "";
            if (tabibIO.onInteract == null) tabibIO.onInteract = new UnityEngine.Events.UnityEvent();
            ClearPersistentListeners(tabibIO.onInteract);
            UnityEventTools.AddVoidPersistentListener(tabibIO.onInteract, tabibDlg.StartDialogue);
            EditorUtility.SetDirty(tabibIO);

            // QuestDatabase Alur 1 -> [Q1, Q2, Q3, Q4(Nenek->Tabib), Q5(Tabib->BossPortal)]
            var q1 = AssetDatabase.LoadAssetAtPath<QuestData>($"{dirAlur1So}/QAlur1_Quest1.asset");
            var q2 = AssetDatabase.LoadAssetAtPath<QuestData>($"{dirAlur1So}/QAlur1_Quest2.asset");
            var q3 = AssetDatabase.LoadAssetAtPath<QuestData>("Assets/ScriptableObject/Quests/QAct1Prototype/QAct1Prototype 3.asset");
            var qdb = UnityEngine.Object.FindFirstObjectByType<QuestDatabase>(FindObjectsInactive.Include);
            if (qdb != null)
            {
                var list = new List<QuestData>();
                if (q1 != null) list.Add(q1);
                if (q2 != null) list.Add(q2);
                if (q3 != null) list.Add(q3);
                list.Add(q4NenekTabib);
                list.Add(q5Tabib);
                qdb.allQuests = list;
                EditorUtility.SetDirty(qdb);
            }
            var qm = UnityEngine.Object.FindFirstObjectByType<QuestManager>(FindObjectsInactive.Include);
            if (qm != null)
            {
                ClearUnityEventProp(qm, "onAllQuestsCompleted");
            }

            // GerbangArenaBoss mengarah ke "Boss" (Assets/Alur/Boss.unity)
            CreateOrUpdateBossPortal(tabibGo.transform.position, "Boss");

            foreach (var localAm in UnityEngine.Object.FindObjectsByType<AudioManager>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                ConfigureAudioManagerComponent(localAm);

            int alur1Filled = FillEmptyAudioInActiveScene();
            EditorSceneManager.MarkSceneDirty(alur1);
            EditorSceneManager.SaveScene(alur1);

            // 7. Konfigurasi Assets/Alur/Boss.unity!
            var bossScene = EditorSceneManager.OpenScene(AlurBossScenePath, OpenSceneMode.Single);
            var bMgr = UnityEngine.Object.FindFirstObjectByType<BossArenaManager>(FindObjectsInactive.Include);
            var boar = UnityEngine.Object.FindFirstObjectByType<BoarBossAI>(FindObjectsInactive.Include);
            var bUI = UnityEngine.Object.FindFirstObjectByType<BossUI>(FindObjectsInactive.Include);
            var bPlayer = UnityEngine.Object.FindFirstObjectByType<StarterAssets.ThirdPersonController>(FindObjectsInactive.Include);
            var bQdb = UnityEngine.Object.FindFirstObjectByType<QuestDatabase>(FindObjectsInactive.Include);
            var bQm = UnityEngine.Object.FindFirstObjectByType<QuestManager>(FindObjectsInactive.Include);

            if (boar != null)
            {
                if (bPlayer != null) boar.player = bPlayer.transform;
                if (bUI != null) boar.bossUI = bUI;
                boar.autoStart = true;
                EditorUtility.SetDirty(boar);
            }

            if (bMgr != null)
            {
                bMgr.boarBossAI = boar;
                bMgr.bossAI = null;
                bMgr.bossUI = bUI;
                bMgr.nextSceneName = "Main Menu";
                bMgr.delayBeforeNextScene = 5f;
                bMgr.objectiveToComplete = "obj_BossPenjagaBunga";
                EditorUtility.SetDirty(bMgr);
            }

            foreach (var bQdbItem in UnityEngine.Object.FindObjectsByType<QuestDatabase>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                bQdbItem.allQuests = new List<QuestData> { q6Boss };
                EditorUtility.SetDirty(bQdbItem);
            }
            foreach (var bQmItem in UnityEngine.Object.FindObjectsByType<QuestManager>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                bQmItem.gameObject.SetActive(true);
                bQmItem.enabled = true;
                bQmItem.autoStartQuest = q6Boss;
                ClearUnityEventProp(bQmItem, "onAllQuestsCompleted");
                EditorUtility.SetDirty(bQmItem);
            }

            // Pastikan PlayerControl & TargetDetectionControl bisa menyerang Layer BoarBoss (Layer 10)
            bool layerPatched = EnsureBossLayerInCombat(boar != null ? boar.gameObject.layer : 10);

            var flowGo = GameObject.Find("BossSceneFlow");
            if (flowGo == null) flowGo = new GameObject("BossSceneFlow");
            var flowHelper = GetOrAdd<BossSceneFlowHelper>(flowGo);
            flowHelper.bossBgmClip = LoadClip("Assets/25 Rpg Game Tracks/Action 1 (Loop).wav");
            flowHelper.bossBgmVolume = 0.55f;
            flowHelper.victoryClip = LoadClip("Assets/25 Rpg Game Tracks/Victory.wav");
            flowHelper.boarBoss = boar;
            EditorUtility.SetDirty(flowHelper);

            foreach (var localAm in UnityEngine.Object.FindObjectsByType<AudioManager>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                ConfigureAudioManagerComponent(localAm);

            int bossFilled = FillEmptyAudioInActiveScene();
            EditorSceneManager.MarkSceneDirty(bossScene);
            EditorSceneManager.SaveScene(bossScene);

            // 8. Pastikan BuildSettings urut rapi (Main Menu -> CutsceneWirabaya -> Tutorial -> Alur 1 -> Boss)
            EnsureBuildSettingsScenes();

            // Kembali buka Alur 1.unity
            EditorSceneManager.OpenScene(Alur1ScenePath, OpenSceneMode.Single);

            return $"{{\"status\":\"ok\",\"alur1AudioFilled\":{alur1Filled},\"bossAudioFilled\":{bossFilled},\"bossCombatLayerPatched\":{layerPatched.ToString().ToLower()},\"targetBossScene\":\"Boss\"}}";
        }

        public static string VerifyAllFlowAndAudio()
        {
            var sb = new StringBuilder();
            sb.Append("{");

            // Check Main Menu
            EditorSceneManager.OpenScene(MainMenuScenePath, OpenSceneMode.Single);
            var mmDir = UnityEngine.Object.FindFirstObjectByType<MainMenuDirector>(FindObjectsInactive.Include);
            var mmSet = UnityEngine.Object.FindFirstObjectByType<MainMenuSettingsController>(FindObjectsInactive.Include);
            sb.Append($"\"mainMenu\":{{\"ok\":{(mmDir != null && mmSet != null).ToString().ToLower()}}},");

            // Check CutsceneWirabaya
            bool cutExists = File.Exists(CutsceneScenePath);
            sb.Append($"\"cutscene\":{{\"exists\":{cutExists.ToString().ToLower()}}},");

            // Check Alur 1
            EditorSceneManager.OpenScene(Alur1ScenePath, OpenSceneMode.Single);
            var tabibGo = GameObject.Find("Warrior Idle (1)");
            var tAnim = tabibGo != null ? tabibGo.GetComponent<Animator>() : null;
            var tDlg = tabibGo != null ? tabibGo.GetComponent<NPCDialogueTrigger>() : null;
            var tIo = tabibGo != null ? tabibGo.GetComponent<InteractObject>() : null;
            var portalGo = GameObject.Find("GerbangArenaBoss");
            var portal = portalGo != null ? portalGo.GetComponent<BossPortalTrigger>() : null;
            var qdb1 = UnityEngine.Object.FindFirstObjectByType<QuestDatabase>(FindObjectsInactive.Include);
            var qm1 = UnityEngine.Object.FindFirstObjectByType<QuestManager>(FindObjectsInactive.Include);
            int a1cF, a1sF, a1aS;
            var emptySrcNames = new List<string>();
            CountEmptyAudio(out a1cF, out a1sF, out a1aS, emptySrcNames);

            bool tabibOk = tabibGo != null && tAnim != null && tAnim.runtimeAnimatorController != null && tAnim.avatar != null && tAnim.avatar.isHuman &&
                           tDlg != null && tDlg.dialogue != null && tDlg.npcCamera != null && tDlg.npcAnimator == tAnim &&
                           tIo != null && tIo.onInteract.GetPersistentEventCount() > 0 &&
                           tabibGo.layer == LayerMask.NameToLayer("Interactable");
            bool quest1Ok = qdb1 != null && qdb1.allQuests != null && qdb1.allQuests.Count == 5 &&
                            qdb1.allQuests[3] != null && qdb1.allQuests[3].objectives.Count == 1 &&
                            qdb1.allQuests[4] != null && qdb1.allQuests[4].questId == "alur1_quest_05_tabib" &&
                            qm1 != null && qm1.onAllQuestsCompleted.GetPersistentEventCount() == 0;
            bool portalOk = portal != null && portal.targetSceneName == "Boss";
            int qCnt = qdb1 != null && qdb1.allQuests != null ? qdb1.allQuests.Count : -1;
            int qmLis = qm1 != null ? qm1.onAllQuestsCompleted.GetPersistentEventCount() : -1;

            sb.Append($"\"alur1\":{{\"tabibOk\":{tabibOk.ToString().ToLower()},\"questOk\":{quest1Ok.ToString().ToLower()},\"qCount\":{qCnt},\"qmListeners\":{qmLis},\"portalOk\":{portalOk.ToString().ToLower()},\"emptyClipFields\":{a1cF},\"emptySrcFields\":{a1sF},\"emptyAudioSources\":{a1aS},\"emptySrcNames\":[\"{string.Join("\",\"", emptySrcNames.ConvertAll(Esc))}\"]}},");

            // Check Boss.unity
            EditorSceneManager.OpenScene(AlurBossScenePath, OpenSceneMode.Single);
            var bMgr = UnityEngine.Object.FindFirstObjectByType<BossArenaManager>(FindObjectsInactive.Include);
            var boar = UnityEngine.Object.FindFirstObjectByType<BoarBossAI>(FindObjectsInactive.Include);
            var flow = UnityEngine.Object.FindFirstObjectByType<BossSceneFlowHelper>(FindObjectsInactive.Include);
            var bQdb = UnityEngine.Object.FindFirstObjectByType<QuestDatabase>(FindObjectsInactive.Include);
            var bQm = UnityEngine.Object.FindFirstObjectByType<QuestManager>(FindObjectsInactive.Include);
            var pc = UnityEngine.Object.FindFirstObjectByType<PlayerControl>(FindObjectsInactive.Include);
            int pcMask = pc != null ? (int)new SerializedObject(pc).FindProperty("enemyLayer").intValue : -1;
            int boarLayerBit = boar != null ? (1 << boar.gameObject.layer) : 0;
            bool boarHittable = pcMask >= 0 && (pcMask & boarLayerBit) != 0;

            int bcF, bsF, baS;
            CountEmptyAudio(out bcF, out bsF, out baS);

            bool bMgrOk = bMgr != null && bMgr.boarBossAI == boar && bMgr.bossAI == null && bMgr.nextSceneName == "Main Menu";
            bool boarRefsOk = boar != null && boar.player != null && boar.bossUI != null && boarHittable;
            bool flowOk = flow != null && flow.bossBgmClip != null && flow.victoryClip != null;
            bool bQuestOk = bQdb != null && bQdb.allQuests != null && bQdb.allQuests.Count == 1 &&
                            bQm != null && bQm.autoStartQuest == bQdb.allQuests[0];
            bool bossOk = bMgrOk && boarRefsOk && flowOk && bQuestOk;
            sb.Append($"\"boss\":{{\"ok\":{bossOk.ToString().ToLower()},\"bMgrOk\":{bMgrOk.ToString().ToLower()},\"boarRefsOk\":{boarRefsOk.ToString().ToLower()},\"flowOk\":{flowOk.ToString().ToLower()},\"bQuestOk\":{bQuestOk.ToString().ToLower()},\"boarHittable\":{boarHittable.ToString().ToLower()},\"enemyLayerMask\":{pcMask},\"boarLayer\":{(boar != null ? boar.gameObject.layer : -1)},\"emptyClipFields\":{bcF},\"emptySrcFields\":{bsF},\"emptyAudioSources\":{baS}}},");

            // Check Parkour assets
            int parkourEmpty = 0;
            foreach (string guid in AssetDatabase.FindAssets("t:ParkourAction", new[] { "Assets/ScriptableObject/Parkour" }))
            {
                var pa = AssetDatabase.LoadAssetAtPath<ParkourAction>(AssetDatabase.GUIDToAssetPath(guid));
                if (pa != null && pa.ActionAudioClip == null) parkourEmpty++;
            }
            sb.Append($"\"parkourEmpty\":{parkourEmpty}");
            sb.Append("}");

            EditorSceneManager.OpenScene(Alur1ScenePath, OpenSceneMode.Single);
            return sb.ToString();
        }

        public static string CaptureTabibBossPreviews()
        {
            string outDir = Path.Combine(Directory.GetCurrentDirectory(), "Temp/TabibBossPreview");
            Directory.CreateDirectory(outDir);
            var files = new List<string>();

            EditorSceneManager.OpenScene(Alur1ScenePath, OpenSceneMode.Single);
            var tabibGo = GameObject.Find("Warrior Idle (1)");
            var tabibCam = GameObject.Find("TabibDialogueCam");
            var portalGo = GameObject.Find("GerbangArenaBoss");

            if (tabibGo != null && tabibCam != null)
            {
                string p1 = Path.Combine(outDir, "01_Tabib.png");
                RenderViewToPng(tabibCam.transform.position, tabibGo.transform.position + Vector3.up * 1.3f, p1);
                files.Add(p1);
            }
            if (portalGo != null)
            {
                string p2 = Path.Combine(outDir, "02_BossPortal.png");
                Vector3 camPos = portalGo.transform.position + portalGo.transform.forward * 9.5f + Vector3.up * 3.8f;
                RenderViewToPng(camPos, portalGo.transform.position + Vector3.up * 1.8f, p2);
                files.Add(p2);
            }

            EditorSceneManager.OpenScene(AlurBossScenePath, OpenSceneMode.Single);
            var boar = UnityEngine.Object.FindFirstObjectByType<BoarBossAI>(FindObjectsInactive.Include);
            var player = UnityEngine.Object.FindFirstObjectByType<StarterAssets.ThirdPersonController>(FindObjectsInactive.Include);
            if (boar != null && player != null)
            {
                string p3 = Path.Combine(outDir, "03_BossArena.png");
                Vector3 camPos = player.transform.position + Vector3.up * 3.0f - (boar.transform.position - player.transform.position).normalized * 4.5f;
                RenderViewToPng(camPos, boar.transform.position + Vector3.up * 1.1f, p3);
                files.Add(p3);
            }

            EditorSceneManager.OpenScene(Alur1ScenePath, OpenSceneMode.Single);
            return $"{{\"status\":\"ok\",\"files\":[\"{string.Join("\",\"", files.ConvertAll(Esc))}\"]}}";
        }

        private static bool EnsureBossLayerInCombat(int bossLayer)
        {
            if (bossLayer < 0 || bossLayer > 31) return false;
            bool modified = false;
            int bit = 1 << bossLayer;

            var pc = UnityEngine.Object.FindFirstObjectByType<PlayerControl>(FindObjectsInactive.Include);
            if (pc != null)
            {
                var so = new SerializedObject(pc);
                var p = so.FindProperty("enemyLayer");
                if (p != null && (p.intValue & bit) == 0)
                {
                    p.intValue |= bit;
                    so.ApplyModifiedPropertiesWithoutUndo();
                    EditorUtility.SetDirty(pc);
                    modified = true;
                }
            }

            var tdc = UnityEngine.Object.FindFirstObjectByType<TargetDetectionControl>(FindObjectsInactive.Include);
            if (tdc != null)
            {
                var so = new SerializedObject(tdc);
                var it = so.GetIterator();
                while (it.NextVisible(true))
                {
                    if (it.propertyType == SerializedPropertyType.LayerMask || it.name.ToLowerInvariant().Contains("layer"))
                    {
                        if ((it.intValue & bit) == 0 && (it.intValue & (1 << 9)) != 0)
                        {
                            it.intValue |= bit;
                            so.ApplyModifiedPropertiesWithoutUndo();
                            EditorUtility.SetDirty(tdc);
                            modified = true;
                        }
                    }
                }
            }

            return modified;
        }

        private static void CreateOrUpdateBossPortal(Vector3 tabibPos, string targetScene)
        {
            var old = GameObject.Find("GerbangArenaBoss");
            if (old != null) UnityEngine.Object.DestroyImmediate(old);

            Vector3 gatePos = new Vector3(-384.0f, tabibPos.y, -108.0f);
            if (Terrain.activeTerrain != null)
            {
                gatePos.y = Terrain.activeTerrain.SampleHeight(gatePos) + Terrain.activeTerrain.transform.position.y;
            }

            var root = new GameObject("GerbangArenaBoss");
            root.transform.position = gatePos;
            Vector3 toTabib = tabibPos - gatePos;
            toTabib.y = 0f;
            if (toTabib.sqrMagnitude > 0.01f)
            {
                root.transform.rotation = Quaternion.LookRotation(toTabib.normalized);
            }

            int interactLayer = LayerMask.NameToLayer("Interactable");
            if (interactLayer >= 0) root.layer = interactLayer;

            var stoneMat = LoadOrCreateMaterial(
                "Assets/ScriptableObject/Quests/Alur1/Mat_GerbangBatu.mat",
                new Color(0.28f, 0.24f, 0.21f, 1f),
                Color.black);
            var goldMat = LoadOrCreateMaterial(
                "Assets/ScriptableObject/Quests/Alur1/Mat_GerbangEmas.mat",
                new Color(1.0f, 0.72f, 0.2f, 1f),
                new Color(1.4f, 0.85f, 0.22f, 1f));

            foreach (float xOff in new[] { -2.1f, 2.1f })
            {
                var pillar = GameObject.CreatePrimitive(PrimitiveType.Cube);
                pillar.name = xOff < 0 ? "PilarKiri" : "PilarKanan";
                pillar.transform.SetParent(root.transform, false);
                pillar.transform.localPosition = new Vector3(xOff, 2.0f, 0f);
                pillar.transform.localScale = new Vector3(0.65f, 4.0f, 0.65f);
                pillar.GetComponent<Renderer>().sharedMaterial = stoneMat;

                var orb = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                orb.name = "LenteraRune";
                orb.transform.SetParent(pillar.transform, false);
                orb.transform.localPosition = new Vector3(0f, 0.56f, 0f);
                orb.transform.localScale = new Vector3(0.65f, 0.16f, 0.65f);
                UnityEngine.Object.DestroyImmediate(orb.GetComponent<Collider>());
                orb.GetComponent<Renderer>().sharedMaterial = goldMat;
            }

            var arch = GameObject.CreatePrimitive(PrimitiveType.Cube);
            arch.name = "PalangGerbang";
            arch.transform.SetParent(root.transform, false);
            arch.transform.localPosition = new Vector3(0f, 4.15f, 0f);
            arch.transform.localScale = new Vector3(5.0f, 0.45f, 0.8f);
            arch.GetComponent<Renderer>().sharedMaterial = stoneMat;

            var portalGlow = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            portalGlow.name = "LingkaranPortal";
            portalGlow.transform.SetParent(root.transform, false);
            portalGlow.transform.localPosition = new Vector3(0f, 0.05f, 0f);
            portalGlow.transform.localScale = new Vector3(3.2f, 0.03f, 3.2f);
            UnityEngine.Object.DestroyImmediate(portalGlow.GetComponent<Collider>());
            portalGlow.GetComponent<Renderer>().sharedMaterial = goldMat;

            var beaconGo = new GameObject("CahayaGerbang");
            beaconGo.transform.SetParent(root.transform, false);
            beaconGo.transform.localPosition = new Vector3(0f, 2.2f, 0f);
            var light = beaconGo.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = new Color(1.0f, 0.72f, 0.25f, 1f);
            light.range = 12f;
            light.intensity = 4.5f;

            var box = root.AddComponent<BoxCollider>();
            box.isTrigger = true;
            box.center = new Vector3(0f, 1.8f, 0f);
            box.size = new Vector3(3.8f, 3.8f, 3.8f);

            var aud = root.AddComponent<AudioSource>();
            aud.playOnAwake = false;
            aud.spatialBlend = 0f;
            var portalClip = LoadClip("Assets/SFX Packs/General RPG SFX Pack/Magic SFX/Holy Magic.wav");
            aud.clip = portalClip;

            var portal = root.AddComponent<BossPortalTrigger>();
            portal.requiredActiveObjectiveId = "obj_MenujuBungaBoss";
            portal.fallbackCompletedObjectiveId = "obj_TemuiTabib";
            portal.completeObjectiveId = "obj_MenujuBungaBoss";
            portal.targetSceneName = targetScene;
            portal.audioSource = aud;
            portal.portalEnterClip = portalClip;

            var io = root.AddComponent<InteractObject>();
            io.interactionText = "Masuki Arena Penjaga Bunga [F]";
            io.useAreaTrigger = true;
            io.allowBothRaycastAndTrigger = true;
            io.requireCompletedObjectiveId = "obj_TemuiTabib";
            io.onInteract = new UnityEngine.Events.UnityEvent();
            UnityEventTools.AddVoidPersistentListener(io.onInteract, portal.TryEnterBossScene);

            EditorUtility.SetDirty(root);
        }

        private static Material LoadOrCreateMaterial(string path, Color baseColor, Color emission)
        {
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                var shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
                mat = new Material(shader);
                AssetDatabase.CreateAsset(mat, path);
            }
            mat.color = baseColor;
            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", baseColor);
            if (emission != Color.black)
            {
                mat.EnableKeyword("_EMISSION");
                if (mat.HasProperty("_EmissionColor")) mat.SetColor("_EmissionColor", emission);
            }
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static int FillEmptyAudioInActiveScene()
        {
            int filled = 0;

            var jumpClip = LoadClip("Assets/WhatSoundsNice/Adventure Music & SFX/SFX/One-Shots/jump01.wav");
            var landClip = LoadClip("Assets/StarterAssets/ThirdPersonController/Character/Sfx/Player_Land.wav");
            var windDashClip = LoadClip("Assets/Vefects/Wind VFX URP/SFX/SFX_Vefects_Wind_VFX_Wind_On_OneShot.wav");
            var takedownStartClip = LoadClip("Assets/Asset/Audio/Player/playerstealthtakedown.mp3");
            var takedownImpactClip = LoadClip("Assets/WhatSoundsNice/Adventure Music & SFX/SFX/One-Shots/damage02.wav");
            var fireClip = LoadClip("Assets/Vefects/Free Fire VFX URP/Audio/SFX_FireMedium_L.wav");
            var doorOpenClip = LoadClip("Assets/SFX Packs/General RPG SFX Pack/Doors SFX/Door Open.wav");
            var doorCloseClip = LoadClip("Assets/SFX Packs/General RPG SFX Pack/Doors SFX/Door Close.wav");
            var uiNotify = LoadClip("Assets/Essential UI SFX/Audio/notify_01.wav");
            var uiTick = LoadClip("Assets/Essential UI SFX/Audio/tick_01.wav");
            var uiUnlock = LoadClip("Assets/Essential UI SFX/Audio/unlock_01.wav");
            var uiConfirm = LoadClip("Assets/Essential UI SFX/Audio/confirm_02.wav");
            var uiDlg = LoadClip("Assets/Essential UI SFX/Audio/dialogue_01.wav");
            var grassRustle1 = LoadClip("Assets/8-12-2026/sfx/YTSave.to_YouTube_Media_nh747_COKzs_Footsteps-Walking-through-Tall-Grass-HQ-Sound-Effects_007_vbr.mp3");
            var grassRustle2 = LoadClip("Assets/Essential UI SFX/Preview of the full packs/Footsteps Foley SFX/footstep_leaves.wav");

            var tpc = UnityEngine.Object.FindFirstObjectByType<StarterAssets.ThirdPersonController>(FindObjectsInactive.Include);
            AudioSource playerAud = tpc != null ? GetOrAdd<AudioSource>(tpc.gameObject) : null;
            if (tpc != null)
            {
                if (tpc.JumpAudioClip == null && jumpClip != null) { tpc.JumpAudioClip = jumpClip; filled++; }
                if (tpc.LandingAudioClip == null && landClip != null) { tpc.LandingAudioClip = landClip; filled++; }
                if (tpc.BushRustleAudioClips == null || tpc.BushRustleAudioClips.Length == 0)
                {
                    var list = new List<AudioClip>();
                    if (grassRustle1 != null) list.Add(grassRustle1);
                    if (grassRustle2 != null) list.Add(grassRustle2);
                    if (list.Count > 0) { tpc.BushRustleAudioClips = list.ToArray(); filled++; }
                }
                EditorUtility.SetDirty(tpc);
            }

            if (playerAud != null)
            {
                playerAud.playOnAwake = false;
                if (playerAud.clip == null && landClip != null) { playerAud.clip = landClip; filled++; }
                EditorUtility.SetDirty(playerAud);
            }

            var pcc = UnityEngine.Object.FindFirstObjectByType<PlayerCameraController>(FindObjectsInactive.Include);
            if (pcc != null)
            {
                if (pcc.audioSource == null) { pcc.audioSource = GetOrAdd<AudioSource>(pcc.gameObject); pcc.audioSource.playOnAwake = false; filled++; }
                if (pcc.sprintAudioClip == null && windDashClip != null) { pcc.sprintAudioClip = windDashClip; filled++; }
                EditorUtility.SetDirty(pcc);
            }

            var takedown = UnityEngine.Object.FindFirstObjectByType<PlayerTakedown>(FindObjectsInactive.Include);
            if (takedown != null)
            {
                if (takedown.audioSource == null) { takedown.audioSource = playerAud != null ? playerAud : GetOrAdd<AudioSource>(takedown.gameObject); filled++; }
                if (takedown.takedownStartAudioClip == null && takedownStartClip != null) { takedown.takedownStartAudioClip = takedownStartClip; filled++; }
                if (takedown.takedownImpactAudioClip == null && takedownImpactClip != null) { takedown.takedownImpactAudioClip = takedownImpactClip; filled++; }
                EditorUtility.SetDirty(takedown);
            }

            var parkour = UnityEngine.Object.FindFirstObjectByType<ParkourController>(FindObjectsInactive.Include);
            if (parkour != null)
            {
                if (parkour.audioSource == null) { parkour.audioSource = playerAud != null ? playerAud : GetOrAdd<AudioSource>(parkour.gameObject); filled++; }
                EditorUtility.SetDirty(parkour);
            }

            foreach (var fireZone in UnityEngine.Object.FindObjectsByType<CampfireDamageZone>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (fireZone.audioSource == null)
                {
                    var fa = GetOrAdd<AudioSource>(fireZone.gameObject);
                    fa.playOnAwake = false;
                    fa.loop = false;
                    fa.spatialBlend = 1f;
                    fa.maxDistance = 14f;
                    fireZone.audioSource = fa;
                    filled++;
                }
                if (fireZone.burnClip == null && fireClip != null) { fireZone.burnClip = fireClip; filled++; }
                if (fireZone.audioSource != null && fireZone.audioSource.clip == null && fireZone.burnClip != null)
                {
                    fireZone.audioSource.playOnAwake = false;
                    fireZone.audioSource.clip = fireZone.burnClip;
                    EditorUtility.SetDirty(fireZone.audioSource);
                    filled++;
                }
                EditorUtility.SetDirty(fireZone);
            }

            foreach (var door in UnityEngine.Object.FindObjectsByType<InteractDoor>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (door.audioSource == null)
                {
                    var da = GetOrAdd<AudioSource>(door.gameObject);
                    da.playOnAwake = false;
                    da.spatialBlend = 1f;
                    door.audioSource = da;
                    filled++;
                }
                if (door.openClip == null && doorOpenClip != null) { door.openClip = doorOpenClip; filled++; }
                if (door.closeClip == null && doorCloseClip != null) { door.closeClip = doorCloseClip; filled++; }
                EditorUtility.SetDirty(door);
            }

            foreach (var cb in UnityEngine.Object.FindObjectsByType<ChapterBannerUI>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (cb.audioSource == null)
                {
                    var ca = GetOrAdd<AudioSource>(cb.gameObject);
                    ca.playOnAwake = false;
                    ca.spatialBlend = 0f;
                    cb.audioSource = ca;
                    filled++;
                }
                if (cb.notifyClip == null && uiNotify != null) { cb.notifyClip = uiNotify; filled++; }
                if (cb.decodeTickClip == null && uiTick != null) { cb.decodeTickClip = uiTick; filled++; }
                EditorUtility.SetDirty(cb);
            }

            foreach (var rui in UnityEngine.Object.FindObjectsByType<RegionDiscoveryUI>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                var so = new SerializedObject(rui);
                bool mod = false;
                var pSrc = so.FindProperty("sfxSource");
                if (pSrc != null && pSrc.objectReferenceValue == null)
                {
                    var ra = GetOrAdd<AudioSource>(rui.gameObject);
                    ra.playOnAwake = false;
                    ra.spatialBlend = 0f;
                    pSrc.objectReferenceValue = ra;
                    mod = true; filled++;
                }
                mod |= SetClipIfNull(so, "sfxReveal", uiUnlock, ref filled);
                mod |= SetClipIfNull(so, "sfxDecodeTick", uiTick, ref filled);
                mod |= SetClipIfNull(so, "sfxDecodeComplete", uiConfirm, ref filled);
                mod |= SetClipIfNull(so, "sfxSubtitle", uiDlg, ref filled);
                if (mod) so.ApplyModifiedPropertiesWithoutUndo();
            }

            var ambWaterfall = LoadClip("Assets/Asset/Audio/AudioTerrain/AudioFiles/08_water/wasserfall.wav");
            var ambWatershore = LoadClip("Assets/Asset/Audio/AudioTerrain/AudioFiles/03_amb/watershore_amb.wav");
            var ambBirds = LoadClip("Assets/Asset/Audio/AudioTerrain/AudioFiles/06_birds/birds1_temp.wav");
            var ambTree = LoadClip("Assets/Asset/Audio/AudioTerrain/AudioFiles/04_ambfx/treecrown.wav");
            var ambCicadas = LoadClip("Assets/Asset/Audio/AudioTerrain/AudioFiles/04_ambfx/cicadas_1.wav");
            var ambForest = LoadClip("Assets/8-12-2026/sfx/ambience hutan.mp3");

            foreach (var src in UnityEngine.Object.FindObjectsByType<AudioSource>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (src.clip != null) continue;
                string lower = src.gameObject.name.ToLowerInvariant();
                string parentLower = src.transform.parent != null ? src.transform.parent.name.ToLowerInvariant() : "";
                string full = parentLower + "/" + lower;

                if (full.Contains("wasserfall") && ambWaterfall != null)
                {
                    src.clip = ambWaterfall; src.loop = true; src.volume = 0.08f; src.spatialBlend = 1f; filled++;
                }
                else if (full.Contains("watershore") && ambWatershore != null)
                {
                    src.clip = ambWatershore; src.loop = true; src.volume = 0.08f; src.spatialBlend = 1f; filled++;
                }
                else if (full.Contains("bird") && ambBirds != null)
                {
                    src.clip = ambBirds; src.loop = true; src.volume = 0.07f; src.spatialBlend = 1f; filled++;
                }
                else if ((full.Contains("treeleaves") || full.Contains("treecrown")) && ambTree != null)
                {
                    src.clip = ambTree; src.loop = true; src.volume = 0.06f; src.spatialBlend = 1f; filled++;
                }
                else if (full.Contains("cicada") && ambCicadas != null)
                {
                    src.clip = ambCicadas; src.loop = true; src.volume = 0.05f; src.spatialBlend = 1f; filled++;
                }
                else if (full.Contains("village") && ambForest != null)
                {
                    src.clip = ambForest; src.loop = true; src.volume = 0.08f; filled++;
                }
                else if (src.gameObject.GetComponent<InteractDoor>() != null && doorOpenClip != null)
                {
                    src.clip = doorOpenClip; src.playOnAwake = false; filled++;
                }
                else if ((src.gameObject.GetComponent<ChapterBannerUI>() != null || src.gameObject.GetComponent<RegionDiscoveryUI>() != null) && uiNotify != null)
                {
                    src.clip = uiNotify; src.playOnAwake = false; filled++;
                }
                EditorUtility.SetDirty(src);
            }

            return filled;
        }

        private static void RenderViewToPng(Vector3 pos, Vector3 lookTarget, string filePath)
        {
            var camGo = new GameObject("__PreviewCam");
            var cam = camGo.AddComponent<Camera>();
            cam.fieldOfView = 52f;
            cam.transform.position = pos;
            cam.transform.LookAt(lookTarget);

            var rt = new RenderTexture(1280, 720, 24);
            cam.targetTexture = rt;
            cam.Render();

            RenderTexture prev = RenderTexture.active;
            RenderTexture.active = rt;
            var tex = new Texture2D(1280, 720, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0);
            tex.Apply();
            RenderTexture.active = prev;

            File.WriteAllBytes(filePath, tex.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(tex);
            rt.Release();
            UnityEngine.Object.DestroyImmediate(rt);
            UnityEngine.Object.DestroyImmediate(camGo);
        }

        private static void UpdateAudioManagerPrefab()
        {
            const string path = "Assets/Resources/AudioManager.prefab";
            var root = PrefabUtility.LoadPrefabContents(path);
            if (root == null) return;
            var am = root.GetComponent<AudioManager>();
            if (am != null) ConfigureAudioManagerComponent(am);
            PrefabUtility.SaveAsPrefabAsset(root, path);
            PrefabUtility.UnloadPrefabContents(root);
        }

        private static void ConfigureAudioManagerComponent(AudioManager am)
        {
            if (am == null) return;
            var so = new SerializedObject(am);
            var pBgm = so.FindProperty("bgmSounds");
            var gamelan = LoadClip("Assets/8-12-2026/sfx/YTSave.to_YouTube_Media_xeAb_MoPaXw_BACKSOUND-GAMELAN-JAWA-LAGGAM-BACKGROUND-MUSIC-NO-COPYRIGHT_007_vbr (1).mp3");
            if (pBgm != null && gamelan != null)
            {
                pBgm.arraySize = 1;
                var el = pBgm.GetArrayElementAtIndex(0);
                el.FindPropertyRelative("name").stringValue = "BGM_1";
                el.FindPropertyRelative("clip").objectReferenceValue = gamelan;
                el.FindPropertyRelative("volume").floatValue = 0.65f;
                el.FindPropertyRelative("pitch").floatValue = 1f;
                el.FindPropertyRelative("loop").boolValue = true;
            }

            var pSfx = so.FindProperty("sfxSounds");
            if (pSfx != null)
            {
                var entries = new (string name, string clipPath, float vol)[]
                {
                    ("ButtonClick", "Assets/Essential UI SFX/Audio/click_01.wav", 0.75f),
                    ("QuestUpdate", "Assets/Essential UI SFX/Audio/notify_02.wav", 0.85f),
                    ("PortalEnter", "Assets/SFX Packs/General RPG SFX Pack/Magic SFX/Holy Magic.wav", 0.9f),
                    ("BossVictory", "Assets/25 Rpg Game Tracks/Victory.wav", 0.9f)
                };
                pSfx.arraySize = entries.Length;
                for (int i = 0; i < entries.Length; i++)
                {
                    var el = pSfx.GetArrayElementAtIndex(i);
                    el.FindPropertyRelative("name").stringValue = entries[i].name;
                    el.FindPropertyRelative("clip").objectReferenceValue = LoadClip(entries[i].clipPath);
                    el.FindPropertyRelative("volume").floatValue = entries[i].vol;
                    el.FindPropertyRelative("pitch").floatValue = 1f;
                    el.FindPropertyRelative("loop").boolValue = false;
                }
            }
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(am);
        }

        private static void EnsureBuildSettingsScenes()
        {
            var required = new[]
            {
                MainMenuScenePath,
                CutsceneScenePath,
                TutorialScenePath,
                Alur1ScenePath,
                AlurBossScenePath
            };
            var list = new List<EditorBuildSettingsScene>();
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var p in required)
            {
                if (File.Exists(p) && seen.Add(p))
                    list.Add(new EditorBuildSettingsScene(p, true));
            }
            foreach (var existing in EditorBuildSettings.scenes)
            {
                if (seen.Add(existing.path))
                    list.Add(new EditorBuildSettingsScene(existing.path, false));
            }
            EditorBuildSettings.scenes = list.ToArray();
        }

        private static DialogueData CreateOrUpdateDialogueAsset(string path, List<DialogueNode> nodes)
        {
            var asset = AssetDatabase.LoadAssetAtPath<DialogueData>(path);
            if (asset == null)
            {
                asset = ScriptableObject.CreateInstance<DialogueData>();
                AssetDatabase.CreateAsset(asset, path);
            }
            asset.nodes = nodes;
            EditorUtility.SetDirty(asset);
            AssetDatabase.SaveAssets();
            return asset;
        }

        private static QuestData CreateOrUpdateQuestAsset(string path, string questId, string title, string desc, List<ObjectiveData> objs)
        {
            var asset = AssetDatabase.LoadAssetAtPath<QuestData>(path);
            if (asset == null)
            {
                asset = ScriptableObject.CreateInstance<QuestData>();
                AssetDatabase.CreateAsset(asset, path);
            }
            asset.questId = questId;
            asset.title = title;
            asset.description = desc;
            asset.objectives = objs;
            EditorUtility.SetDirty(asset);
            AssetDatabase.SaveAssets();
            return asset;
        }

        private static DialogueNode Node(string speaker, string text, DialogueCameraType cam, bool end = false)
        {
            return new DialogueNode
            {
                speakerName = speaker,
                dialogueText = text,
                hasChoices = false,
                choices = Array.Empty<DialogueChoice>(),
                cameraType = cam,
                endDialogueAfterThis = end
            };
        }

        private static DialogueNode NodeChoice(string speaker, string text, DialogueCameraType cam, DialogueChoice[] choices)
        {
            return new DialogueNode
            {
                speakerName = speaker,
                dialogueText = text,
                hasChoices = true,
                choices = choices,
                cameraType = cam,
                endDialogueAfterThis = false
            };
        }

        private static DialogueChoice Choice(string text, List<DialogueNode> branch)
        {
            return new DialogueChoice
            {
                choiceText = text,
                branchNodes = branch,
                nextNodeId = -1
            };
        }

        private static void AssignParkourClip(string assetPath, string clipPath)
        {
            var pa = AssetDatabase.LoadAssetAtPath<ParkourAction>(assetPath);
            var clip = LoadClip(clipPath);
            if (pa == null || clip == null) return;
            var so = new SerializedObject(pa);
            var p = so.FindProperty("actionAudioClip");
            if (p != null && p.objectReferenceValue == null)
            {
                p.objectReferenceValue = clip;
                so.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(pa);
            }
        }

        private static bool SetClipIfNull(SerializedObject so, string propName, AudioClip clip, ref int count)
        {
            var p = so.FindProperty(propName);
            if (p != null && p.objectReferenceValue == null && clip != null)
            {
                p.objectReferenceValue = clip;
                count++;
                return true;
            }
            return false;
        }

        private static AudioClip LoadClip(string path) => AssetDatabase.LoadAssetAtPath<AudioClip>(path);

        private static CinemachineVirtualCamera FindVCam(string name)
        {
            foreach (var c in UnityEngine.Object.FindObjectsByType<CinemachineVirtualCamera>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (c.name == name) return c;
            }
            return null;
        }

        private static void ClearPersistentListeners(UnityEngine.Events.UnityEvent ev)
        {
            if (ev == null) return;
            for (int i = ev.GetPersistentEventCount() - 1; i >= 0; i--)
            {
                UnityEventTools.RemovePersistentListener(ev, i);
            }
        }

        private static void ClearUnityEventProp(UnityEngine.Object target, string fieldName)
        {
            if (target == null) return;
            var so = new SerializedObject(target);
            var calls = so.FindProperty(fieldName + ".m_PersistentCalls.m_Calls");
            if (calls != null)
            {
                calls.ClearArray();
                so.ApplyModifiedPropertiesWithoutUndo();
            }
            EditorUtility.SetDirty(target);
        }

        private static T GetOrAdd<T>(GameObject go) where T : Component
        {
            var c = go.GetComponent<T>();
            if (c == null) c = go.AddComponent<T>();
            return c;
        }

        private static void CountEmptyAudio(out int emptyClipFields, out int emptySrcFields, out int emptyAudioSources, List<string> srcNames = null)
        {
            emptyClipFields = 0; emptySrcFields = 0; emptyAudioSources = 0;
            foreach (var mb in UnityEngine.Object.FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (mb == null) continue;
                var so = new SerializedObject(mb);
                var it = so.GetIterator();
                while (it.NextVisible(true))
                {
                    if (it.propertyType == SerializedPropertyType.ObjectReference && it.objectReferenceValue == null)
                    {
                        if (it.type.Contains("AudioClip")) emptyClipFields++;
                        else if (it.type.Contains("AudioSource")) emptySrcFields++;
                    }
                }
            }
            foreach (var src in UnityEngine.Object.FindObjectsByType<AudioSource>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (src.clip == null)
                {
                    emptyAudioSources++;
                    if (srcNames != null) srcNames.Add(src.gameObject.name);
                }
            }
        }

        private static string F(float v) => v.ToString("0.###", CultureInfo.InvariantCulture);
        private static string Vec(Vector3 v) => $"[{F(v.x)},{F(v.y)},{F(v.z)}]";
        private static string Esc(string s) => string.IsNullOrEmpty(s) ? "" : s.Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\n", "\\n").Replace("\r", "");

        private const string PlaySmokeReqFile = "Temp/play_smoke_req.txt";
        private const string PlaySmokeResFile = "Temp/play_smoke_res.json";
        private static bool smokeHooked = false;
        private static double smokeStartTime = 0;
        private static readonly List<string> smokeErrors = new List<string>();
        private static readonly List<string> smokeWarnings = new List<string>();

        static Alur1TabibBossTool()
        {
            if (File.Exists(PlaySmokeReqFile))
            {
                HookPlaySmoke();
            }
        }

        public static string StartPlaySmokeTest(string jsonBody)
        {
            if (EditorApplication.isPlaying)
                return "{\"status\":\"error\",\"error\":\"Already playing.\"}";

            string scenePath = Alur1ScenePath;
            if (!string.IsNullOrEmpty(jsonBody))
            {
                if (jsonBody.Contains("Boss")) scenePath = AlurBossScenePath;
                else if (jsonBody.Contains("Main Menu")) scenePath = MainMenuScenePath;
                else if (jsonBody.Contains("Cutscene")) scenePath = CutsceneScenePath;
                else if (jsonBody.Contains("Tutorial")) scenePath = TutorialScenePath;
            }

            if (File.Exists(PlaySmokeResFile)) File.Delete(PlaySmokeResFile);
            Directory.CreateDirectory("Temp");
            File.WriteAllText(PlaySmokeReqFile, scenePath);

            if (EditorSceneManager.GetActiveScene().path != scenePath)
            {
                EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
                HookPlaySmoke();
                EditorApplication.delayCall += () =>
                {
                    if (!EditorApplication.isPlaying) EditorApplication.isPlaying = true;
                };
            }
            else
            {
                HookPlaySmoke();
                EditorApplication.isPlaying = true;
            }
            return $"{{\"status\":\"started\",\"scene\":\"{Esc(scenePath)}\"}}";
        }

        private static void HookPlaySmoke()
        {
            if (smokeHooked) return;
            smokeHooked = true;
            smokeStartTime = 0;
            smokeErrors.Clear();
            smokeWarnings.Clear();
            Application.logMessageReceived -= OnSmokeLog;
            Application.logMessageReceived += OnSmokeLog;
            EditorApplication.update -= OnSmokeUpdate;
            EditorApplication.update += OnSmokeUpdate;
        }

        private static void OnSmokeLog(string condition, string stackTrace, LogType type)
        {
            if (type == LogType.Error || type == LogType.Exception || type == LogType.Assert)
                smokeErrors.Add($"[{type}] {condition}");
            else if (type == LogType.Warning && smokeWarnings.Count < 15)
                smokeWarnings.Add(condition);
        }

        private static void OnSmokeUpdate()
        {
            if (!File.Exists(PlaySmokeReqFile)) return;
            if (!EditorApplication.isPlaying) return;

            if (smokeStartTime <= 0)
            {
                smokeStartTime = EditorApplication.timeSinceStartup;
                return;
            }

            if (EditorApplication.timeSinceStartup - smokeStartTime < 2.6) return;

            var sb = new StringBuilder();
            string sceneName = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
            var am = UnityEngine.Object.FindFirstObjectByType<AudioManager>(FindObjectsInactive.Include);
            int playingAudios = 0;
            foreach (var a in UnityEngine.Object.FindObjectsByType<AudioSource>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                if (a.isPlaying) playingAudios++;

            sb.Append("{");
            sb.Append($"\"scene\":\"{Esc(sceneName)}\",\"playingAudios\":{playingAudios},\"hasAM\":{(am != null).ToString().ToLower()},");

            if (sceneName == "Alur 1")
            {
                var tabibGo = GameObject.Find("Warrior Idle (1)");
                var anim = tabibGo != null ? tabibGo.GetComponent<Animator>() : null;
                var dlg = tabibGo != null ? tabibGo.GetComponent<NPCDialogueTrigger>() : null;
                var qm = UnityEngine.Object.FindFirstObjectByType<QuestManager>(FindObjectsInactive.Include);
                string curQ = qm != null && qm.currentQuest != null && qm.currentQuest.data != null ? qm.currentQuest.data.questId : "null";
                bool tabibPlaying = anim != null && anim.enabled && anim.GetCurrentAnimatorStateInfo(0).shortNameHash != 0;
                sb.Append($"\"curQuest\":\"{Esc(curQ)}\",\"tabibPlaying\":{tabibPlaying.ToString().ToLower()},\"tabibDlgOk\":{(dlg != null && dlg.npcCamera != null).ToString().ToLower()},");
                AppendHitstopSfxVfxProbe(sb);
            }
            else if (sceneName == "Boss")
            {
                var bMgr = UnityEngine.Object.FindFirstObjectByType<BossArenaManager>(FindObjectsInactive.Include);
                var boar = UnityEngine.Object.FindFirstObjectByType<BoarBossAI>(FindObjectsInactive.Include);
                var qm = QuestManager.Instance != null ? QuestManager.Instance : UnityEngine.Object.FindFirstObjectByType<QuestManager>(FindObjectsInactive.Include);
                string curQ = qm != null && qm.currentQuest != null && qm.currentQuest.data != null ? qm.currentQuest.data.questId : "null";
                string qmAuto = qm != null && qm.autoStartQuest != null ? qm.autoStartQuest.questId : "null";
                bool qmAct = qm != null && qm.gameObject.activeInHierarchy;
                float hp = boar != null ? boar.CurrentHealth : -1f;
                sb.Append($"\"curQuest\":\"{Esc(curQ)}\",\"qmAuto\":\"{Esc(qmAuto)}\",\"qmAct\":{qmAct.ToString().ToLower()},\"qmName\":\"{Esc(qm != null ? qm.gameObject.name : "null")}\",\"boarHp\":{F(hp)},\"mgrOk\":{(bMgr != null && bMgr.boarBossAI == boar).ToString().ToLower()},");
                AppendHitstopSfxVfxProbe(sb);
            }
            else if (sceneName == "Main Menu")
            {
                var dir = UnityEngine.Object.FindFirstObjectByType<MainMenuDirector>(FindObjectsInactive.Include);
                sb.Append($"\"dirOk\":{(dir != null).ToString().ToLower()},\"cursorFree\":{(Cursor.lockState == CursorLockMode.None && Cursor.visible).ToString().ToLower()},");
            }
            else if (sceneName == "CutsceneWirabaya")
            {
                var cut = UnityEngine.Object.FindFirstObjectByType<MonoBehaviour>(FindObjectsInactive.Include);
                sb.Append($"\"cutsceneLoaded\":{(cut != null).ToString().ToLower()},");
            }

            sb.Append($"\"errorCount\":{smokeErrors.Count},\"errors\":[\"{string.Join("\",\"", smokeErrors.ConvertAll(Esc))}\"],");
            sb.Append($"\"warnCount\":{smokeWarnings.Count},\"warnings\":[\"{string.Join("\",\"", smokeWarnings.ConvertAll(Esc))}\"]");
            sb.Append("}");

            File.WriteAllText(PlaySmokeResFile, sb.ToString());
            File.Delete(PlaySmokeReqFile);
            Application.logMessageReceived -= OnSmokeLog;
            EditorApplication.update -= OnSmokeUpdate;
            smokeHooked = false;
            EditorApplication.isPlaying = false;
        }

        private static void AppendHitstopSfxVfxProbe(StringBuilder sb)
        {
            float prevTs = Time.timeScale;
            Time.timeScale = 0f;
            LayeredSfxPlayer.Instance.PlayCue("HitSwordHeavy", Vector3.zero);
            LayeredSfxPlayer.Instance.PlayCue("ParrySuccess", Vector3.zero);
            LayeredSfxPlayer.Instance.PlayCue("BoarRockImpact", Vector3.zero);
            LayeredSfxPlayer.Instance.PlayCue("TreeChopHit", Vector3.zero);
            var hitPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/SFXEffect/hit-red-1.prefab");
            var spawned = LayeredSfxPlayer.SpawnImpactVfx(hitPrefab, Vector3.zero, Quaternion.identity, "ImpactArmorHeavy", 0f);
            int pooledActive = 0;
            foreach (var src in LayeredSfxPlayer.Instance.GetComponentsInChildren<AudioSource>(true))
                if (src.isPlaying) pooledActive++;
            bool vfxUnscaled = true;
            bool vfxPlaying = false;
            if (spawned != null)
            {
                foreach (var ps in spawned.GetComponentsInChildren<ParticleSystem>(true))
                {
                    if (!ps.main.useUnscaledTime) vfxUnscaled = false;
                    if (ps.isPlaying) vfxPlaying = true;
                }
                UnityEngine.Object.Destroy(spawned);
            }
            Time.timeScale = prevTs;
            sb.Append($"\"pooledVoicesActive\":{pooledActive},\"vfxUnscaledOk\":{vfxUnscaled.ToString().ToLower()},\"vfxPlaying\":{vfxPlaying.ToString().ToLower()},");
        }
    }
}
