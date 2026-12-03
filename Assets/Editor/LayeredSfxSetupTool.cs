using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Wirabaya.EditorTools
{
    public static class LayeredSfxSetupTool
    {
        public const string CatalogPath = "Assets/Resources/LayeredSfxCatalog.asset";

        public static string SetupAllLayeredSfxAndVfx()
        {
            if (EditorApplication.isPlaying)
                return "{\"status\":\"error\",\"error\":\"Stop Play Mode first.\"}";

            if (!AssetDatabase.IsValidFolder("Assets/Resources"))
                AssetDatabase.CreateFolder("Assets", "Resources");

            var catalog = BuildOrUpdateCatalog(out int missingClipRefs);

            int vfxPrefabsUpdated = UpdateAllEffectPrefabs();
            int charPrefabsUpdated = UpdateCharacterAndBossPrefabs();

            string startScene = EditorSceneManager.GetActiveScene().path;
            int scenesUpdated = 0;
            foreach (var sp in new[] { "Assets/Alur/Tutorial.unity", "Assets/Alur/Alur 1.unity", "Assets/Alur/Boss.unity" })
            {
                if (!File.Exists(sp)) continue;
                var sc = EditorSceneManager.OpenScene(sp, OpenSceneMode.Single);
                int touched = PatchAnimationSoundGroupsInActiveScene();
                touched += EnsureHitAndParryVfxInActiveScene();
                if (touched > 0)
                {
                    EditorSceneManager.MarkSceneDirty(sc);
                    EditorSceneManager.SaveScene(sc);
                    scenesUpdated++;
                }
            }

            if (!string.IsNullOrEmpty(startScene) && File.Exists(startScene))
                EditorSceneManager.OpenScene(startScene, OpenSceneMode.Single);

            AssetDatabase.SaveAssets();

            return $"{{\"status\":\"ok\",\"cueCount\":{catalog.cues.Count},\"missingClipRefs\":{missingClipRefs},\"vfxPrefabsUpdated\":{vfxPrefabsUpdated},\"charPrefabsUpdated\":{charPrefabsUpdated},\"scenesUpdated\":{scenesUpdated}}}";
        }

        public static string VerifyLayeredSfxAndVfx()
        {
            var cat = AssetDatabase.LoadAssetAtPath<LayeredSfxCatalog>(CatalogPath);
            if (cat == null) return "{\"ok\":false,\"reason\":\"missing catalog\"}";

            int emptyClipCount = 0;
            int multiLayerCues = 0;
            foreach (var c in cat.cues)
            {
                if (c.layers != null && c.layers.Length >= 2) multiLayerCues++;
                if (c.layers != null)
                {
                    foreach (var l in c.layers)
                    {
                        if (l.variants == null || l.variants.Length == 0) { emptyClipCount++; continue; }
                        foreach (var clip in l.variants)
                            if (clip == null) emptyClipCount++;
                    }
                }
            }

            int vfxWithAudio = 0;
            int vfxMissingUnscaled = 0;
            foreach (string guid in AssetDatabase.FindAssets("t:Prefab", new[] { "Assets/Prefabs/SFXEffect" }))
            {
                string p = AssetDatabase.GUIDToAssetPath(guid);
                var go = AssetDatabase.LoadAssetAtPath<GameObject>(p);
                if (go == null) continue;
                if (go.GetComponent<VfxSpawnAudio>() != null) vfxWithAudio++;
                foreach (var ps in go.GetComponentsInChildren<ParticleSystem>(true))
                {
                    if (!ps.main.useUnscaledTime) { vfxMissingUnscaled++; break; }
                }
            }

            return $"{{\"ok\":{(emptyClipCount == 0 && vfxMissingUnscaled == 0 && cat.cues.Count >= 30).ToString().ToLower()},\"cues\":{cat.cues.Count},\"multiLayerCues\":{multiLayerCues},\"emptyClipCount\":{emptyClipCount},\"vfxWithAudio\":{vfxWithAudio},\"vfxMissingUnscaled\":{vfxMissingUnscaled}}}";
        }

        private static LayeredSfxCatalog BuildOrUpdateCatalog(out int missingClipRefs)
        {
            var cat = AssetDatabase.LoadAssetAtPath<LayeredSfxCatalog>(CatalogPath);
            if (cat == null)
            {
                cat = ScriptableObject.CreateInstance<LayeredSfxCatalog>();
                AssetDatabase.CreateAsset(cat, CatalogPath);
            }

            missingClipRefs = 0;
            AudioClip C(string path)
            {
                var cl = AssetDatabase.LoadAssetAtPath<AudioClip>(path);
                if (cl == null)
                {
                    Debug.LogWarning($"[LayeredSfxSetupTool] Clip missing: {path}");
                }
                return cl;
            }

            LayeredSfxCatalog.SfxLayer Layer(float delay, float vol, float pMin, float pMax, float spatial, params string[] paths)
            {
                var clips = new List<AudioClip>();
                foreach (var p in paths)
                {
                    var cl = C(p);
                    if (cl != null) clips.Add(cl);
                }
                return new LayeredSfxCatalog.SfxLayer
                {
                    variants = clips.ToArray(),
                    delaySeconds = delay,
                    volume = vol,
                    pitchMin = pMin,
                    pitchMax = pMax,
                    spatialBlend = spatial
                };
            }

            LayeredSfxCatalog.SfxComboCue Cue(string id, float minInt, float scale, bool ui, params LayeredSfxCatalog.SfxLayer[] layers)
            {
                return new LayeredSfxCatalog.SfxComboCue
                {
                    cueId = id,
                    minInterval = minInt,
                    masterScale = scale,
                    ignoreListenerPause = ui,
                    layers = layers
                };
            }

            const string slash = "Assets/Asset/Audio/Player/playerswordslash.mp3";
            const string chop = "Assets/Asset/Audio/Player/playerchopwood.mp3";
            const string takedown = "Assets/Asset/Audio/Player/playerstealthtakedown.mp3";
            const string axeHit = "Assets/8-12-2026/sfx/kapaktebang.mp3";
            const string axeWhoosh = "Assets/8-12-2026/sfx/wooshnyakapaktebang.mp3";
            const string grassRun = "Assets/8-12-2026/sfx/laridirumput.mp3";
            const string bambooWhoosh = "Assets/96 General Library (Free Sample)/Samples/WHSH_InsJ_Whooshing_Bamboo_01-01.wav";
            const string metalChain = "Assets/96 General Library (Free Sample)/Samples/CHAINImpt_InsJ_Chains_Metal_Dropping_Close_01-01.wav";
            const string stoneBrick = "Assets/96 General Library (Free Sample)/Samples/CERMImpt_InsJ_Bricks_Impact_Single_01-02.wav";
            const string roarGrowl = "Assets/96 General Library (Free Sample)/Samples/CREAMnstr_InsJ_Monster_Growling_Male_09-01.wav";
            const string thunder = "Assets/96 General Library (Free Sample)/Samples/THUN_InsJ_Thunder_Close_Rain_01.wav";
            const string fireBurst = "Assets/96 General Library (Free Sample)/Samples/FIREBrst_InsJ_Flamethrower_Short_01-01_WET.wav";
            const string woodCreak = "Assets/96 General Library (Free Sample)/Samples/WOODFric_InsJ_Creaking_Wood-Floor_Short_01-01.wav";
            const string woodClose = "Assets/96 General Library (Free Sample)/Samples/DOORWood_InsJ_Door_Wooden_Closing_03-01.wav";
            const string alertErr = "Assets/96 General Library (Free Sample)/Samples/UIAlert_InsJ_UI_Mechanical_Error_01_FX.wav";
            const string dmg1 = "Assets/WhatSoundsNice/Adventure Music & SFX/SFX/One-Shots/damage01.wav";
            const string dmg2 = "Assets/WhatSoundsNice/Adventure Music & SFX/SFX/One-Shots/damage02.wav";
            const string dmg3 = "Assets/WhatSoundsNice/Adventure Music & SFX/SFX/One-Shots/damage03.wav";
            const string exp1 = "Assets/WhatSoundsNice/Adventure Music & SFX/SFX/One-Shots/explosion01.wav";
            const string exp2 = "Assets/WhatSoundsNice/Adventure Music & SFX/SFX/One-Shots/explosion02.wav";
            const string jmp1 = "Assets/WhatSoundsNice/Adventure Music & SFX/SFX/One-Shots/jump01.wav";
            const string jmp2 = "Assets/WhatSoundsNice/Adventure Music & SFX/SFX/One-Shots/jump02.wav";
            const string jmp3 = "Assets/WhatSoundsNice/Adventure Music & SFX/SFX/One-Shots/jump03.wav";
            const string pwr1 = "Assets/WhatSoundsNice/Adventure Music & SFX/SFX/One-Shots/powerup01.wav";
            const string holy = "Assets/SFX Packs/General RPG SFX Pack/Magic SFX/Holy Magic.wav";
            const string rockMagic = "Assets/SFX Packs/General RPG SFX Pack/Magic SFX/Rock Magic.wav";
            const string lightning = "Assets/SFX Packs/General RPG SFX Pack/Magic SFX/Lightning Magic.wav";
            const string darkMagic = "Assets/SFX Packs/General RPG SFX Pack/Magic SFX/Dark Magic.wav";
            const string resurrect = "Assets/SFX Packs/General RPG SFX Pack/Magic SFX/Resurrection.wav";
            const string doorOpen = "Assets/SFX Packs/General RPG SFX Pack/Doors SFX/Door Open.wav";
            const string doorClose = "Assets/SFX Packs/General RPG SFX Pack/Doors SFX/Door Close.wav";
            const string victory = "Assets/25 Rpg Game Tracks/Victory.wav";
            const string complete = "Assets/25 Rpg Game Tracks/Complete.wav";
            const string windBurst = "Assets/Vefects/Wind VFX URP/SFX/SFX_Vefects_Wind_VFX_Wind_On_OneShot.wav";
            const string land1 = "Assets/StarterAssets/ThirdPersonController/Character/Sfx/Player_Land.wav";
            const string land2 = "Assets/StarterAssets/ThirdPersonController/Character/Sfx/Player_Land_01.wav";
            const string step1 = "Assets/StarterAssets/ThirdPersonController/Character/Sfx/Player_Footstep_01.wav";
            const string step2 = "Assets/StarterAssets/ThirdPersonController/Character/Sfx/Player_Footstep_02.wav";
            const string step3 = "Assets/StarterAssets/ThirdPersonController/Character/Sfx/Player_Footstep_03.wav";
            const string dirt = "Assets/Essential UI SFX/Preview of the full packs/Footsteps Foley SFX/footstep_dirt.wav";
            const string notify = "Assets/Essential UI SFX/Audio/notify_01.wav";
            const string confirm = "Assets/Essential UI SFX/Audio/confirm_01.wav";
            const string unlock = "Assets/Essential UI SFX/Audio/unlock_01.wav";
            const string trans = "Assets/Essential UI SFX/Audio/transition_01.wav";
            const string lvlup = "Assets/Essential UI SFX/Audio/levelup_01.wav";
            const string uiTick = "Assets/Essential UI SFX/Audio/tick_01.wav";

            cat.cues = new List<LayeredSfxCatalog.SfxComboCue>
            {
                Cue("SwingLight", 0.06f, 0.9f, false,
                    Layer(0f, 0.85f, 0.95f, 1.07f, 0.15f, slash, axeWhoosh),
                    Layer(0.02f, 0.50f, 1.05f, 1.18f, 0.15f, bambooWhoosh)),

                Cue("SwingHeavy", 0.08f, 0.98f, false,
                    Layer(0f, 0.95f, 0.82f, 0.92f, 0.15f, slash),
                    Layer(0.02f, 0.72f, 0.88f, 0.98f, 0.15f, axeWhoosh, windBurst),
                    Layer(0.04f, 0.55f, 0.90f, 1.02f, 0.15f, bambooWhoosh)),

                Cue("Attack", 0.06f, 0.92f, false,
                    Layer(0f, 0.85f, 0.94f, 1.08f, 0.2f, slash, axeWhoosh),
                    Layer(0.02f, 0.50f, 1.00f, 1.14f, 0.2f, bambooWhoosh)),

                Cue("HitSwordLight", 0.055f, 1.0f, false,
                    Layer(0f, 0.88f, 0.96f, 1.06f, 0.2f, dmg1, dmg2),
                    Layer(0.015f, 0.82f, 0.98f, 1.08f, 0.2f, slash),
                    Layer(0.03f, 0.45f, 1.08f, 1.20f, 0.2f, bambooWhoosh)),

                Cue("HitSwordHeavy", 0.065f, 1.05f, false,
                    Layer(0f, 0.95f, 0.88f, 0.96f, 0.2f, dmg3, dmg2),
                    Layer(0.015f, 0.85f, 0.86f, 0.95f, 0.2f, slash),
                    Layer(0.035f, 0.58f, 0.88f, 0.98f, 0.25f, exp1, stoneBrick)),

                Cue("HitAwakened", 0.065f, 1.08f, false,
                    Layer(0f, 0.95f, 0.88f, 0.96f, 0.2f, dmg3),
                    Layer(0.015f, 0.80f, 0.95f, 1.06f, 0.2f, lightning, pwr1),
                    Layer(0.035f, 0.55f, 0.90f, 1.00f, 0.2f, exp1)),

                Cue("ImpactFleshSpark", 0.055f, 0.95f, false,
                    Layer(0f, 0.85f, 0.94f, 1.06f, 0.25f, dmg1, dmg2),
                    Layer(0.02f, 0.65f, 0.96f, 1.08f, 0.25f, slash, dirt)),

                Cue("ImpactArmorHeavy", 0.055f, 1.0f, false,
                    Layer(0f, 0.90f, 0.86f, 0.96f, 0.25f, dmg3, stoneBrick),
                    Layer(0.02f, 0.58f, 0.98f, 1.12f, 0.25f, metalChain)),

                Cue("ParrySwing", 0.08f, 0.85f, false,
                    Layer(0f, 0.72f, 1.10f, 1.24f, 0.15f, bambooWhoosh),
                    Layer(0.02f, 0.48f, 1.15f, 1.28f, 0.15f, metalChain)),

                Cue("ParrySuccess", 0.06f, 1.08f, false,
                    Layer(0f, 0.95f, 1.06f, 1.18f, 0.15f, metalChain),
                    Layer(0.015f, 0.85f, 0.95f, 1.05f, 0.15f, dmg2),
                    Layer(0.03f, 0.55f, 1.00f, 1.10f, 0.15f, holy, pwr1)),

                Cue("PlayerHurt", 0.10f, 0.95f, false,
                    Layer(0f, 0.90f, 0.92f, 1.04f, 0.15f, dmg2, dmg3),
                    Layer(0.02f, 0.42f, 0.80f, 0.94f, 0.15f, darkMagic, dirt)),

                Cue("BoarCharge", 0.15f, 1.05f, false,
                    Layer(0f, 0.92f, 0.98f, 1.10f, 0.35f, roarGrowl),
                    Layer(0.03f, 0.80f, 0.94f, 1.04f, 0.35f, windBurst),
                    Layer(0.06f, 0.62f, 0.80f, 0.92f, 0.35f, exp1)),

                Cue("BoarRoar", 0.20f, 1.05f, false,
                    Layer(0f, 0.98f, 0.78f, 0.88f, 0.30f, roarGrowl),
                    Layer(0.05f, 0.65f, 0.88f, 0.98f, 0.30f, thunder)),

                Cue("BoarMelee", 0.10f, 0.95f, false,
                    Layer(0f, 0.82f, 0.84f, 0.96f, 0.35f, roarGrowl, dmg1),
                    Layer(0.025f, 0.65f, 0.86f, 0.98f, 0.35f, windBurst, bambooWhoosh)),

                Cue("BoarDig", 0.15f, 0.95f, false,
                    Layer(0f, 0.88f, 0.84f, 0.95f, 0.35f, stoneBrick, dirt),
                    Layer(0.04f, 0.65f, 0.88f, 0.98f, 0.35f, rockMagic)),

                Cue("BoarRockImpact", 0.08f, 1.08f, false,
                    Layer(0f, 0.96f, 0.88f, 0.98f, 0.35f, exp2, exp1),
                    Layer(0.02f, 0.85f, 0.90f, 1.04f, 0.35f, stoneBrick),
                    Layer(0.05f, 0.60f, 0.90f, 1.02f, 0.35f, rockMagic)),

                Cue("BoarDeath", 0.25f, 1.05f, false,
                    Layer(0f, 0.95f, 0.72f, 0.80f, 0.25f, roarGrowl),
                    Layer(0.06f, 0.72f, 0.82f, 0.92f, 0.25f, exp2, thunder)),

                Cue("TakedownStart", 0.10f, 0.95f, false,
                    Layer(0f, 0.78f, 1.02f, 1.12f, 0.15f, windBurst),
                    Layer(0.02f, 0.68f, 1.04f, 1.16f, 0.15f, bambooWhoosh)),

                Cue("TakedownImpact", 0.10f, 1.05f, false,
                    Layer(0f, 0.92f, 0.95f, 1.05f, 0.2f, takedown),
                    Layer(0.02f, 0.80f, 0.90f, 1.00f, 0.2f, dmg3),
                    Layer(0.04f, 0.52f, 0.75f, 0.88f, 0.2f, dirt)),

                Cue("Takedown", 0.10f, 1.0f, false,
                    Layer(0f, 0.90f, 0.95f, 1.05f, 0.2f, takedown),
                    Layer(0.025f, 0.72f, 0.92f, 1.04f, 0.2f, dmg2)),

                Cue("TreeChopHit", 0.08f, 1.0f, false,
                    Layer(0f, 0.90f, 0.94f, 1.05f, 0.2f, axeHit, chop),
                    Layer(0.02f, 0.60f, 0.92f, 1.06f, 0.2f, woodCreak),
                    Layer(0.03f, 0.45f, 0.88f, 1.00f, 0.2f, dirt)),

                Cue("TreeChopFail", 0.10f, 0.85f, false,
                    Layer(0f, 0.78f, 0.92f, 1.05f, 0.2f, axeWhoosh),
                    Layer(0.03f, 0.40f, 0.96f, 1.04f, 0.2f, alertErr)),

                Cue("Wood", 0.08f, 0.98f, false,
                    Layer(0f, 0.88f, 0.95f, 1.06f, 0.2f, chop, axeHit),
                    Layer(0.02f, 0.55f, 0.94f, 1.08f, 0.2f, woodCreak)),

                Cue("PlayerJump", 0.08f, 0.82f, false,
                    Layer(0f, 0.65f, 0.94f, 1.08f, 0.2f, jmp1, jmp2, jmp3),
                    Layer(0.015f, 0.35f, 1.12f, 1.24f, 0.2f, bambooWhoosh)),

                Cue("PlayerLand", 0.08f, 0.88f, false,
                    Layer(0f, 0.68f, 0.94f, 1.06f, 0.2f, land1, land2),
                    Layer(0.02f, 0.48f, 0.88f, 1.02f, 0.2f, dirt)),

                Cue("Step", 0.08f, 0.72f, false,
                    Layer(0f, 0.65f, 0.92f, 1.08f, 0.35f, step1, step2, step3),
                    Layer(0.015f, 0.32f, 0.94f, 1.08f, 0.35f, dirt)),

                Cue("SprintWhoosh", 0.12f, 0.82f, false,
                    Layer(0f, 0.62f, 0.96f, 1.08f, 0.15f, windBurst),
                    Layer(0.02f, 0.42f, 0.94f, 1.08f, 0.15f, grassRun, bambooWhoosh)),

                Cue("ParkourVault", 0.10f, 0.88f, false,
                    Layer(0f, 0.55f, 1.04f, 1.16f, 0.2f, bambooWhoosh),
                    Layer(0.09f, 0.42f, 0.92f, 1.04f, 0.2f, land2, dirt)),

                Cue("CampfireBurn", 0.25f, 0.90f, false,
                    Layer(0f, 0.78f, 0.95f, 1.08f, 0.25f, fireBurst),
                    Layer(0.02f, 0.62f, 0.92f, 1.04f, 0.25f, dmg1)),

                Cue("DoorOpen", 0.10f, 0.88f, false,
                    Layer(0f, 0.72f, 0.96f, 1.04f, 0.35f, doorOpen),
                    Layer(0.04f, 0.45f, 0.95f, 1.05f, 0.35f, woodCreak)),

                Cue("DoorClose", 0.10f, 0.88f, false,
                    Layer(0f, 0.72f, 0.96f, 1.04f, 0.35f, doorClose),
                    Layer(0.04f, 0.55f, 0.94f, 1.04f, 0.35f, woodClose)),

                Cue("PortalEnter", 0.20f, 0.95f, true,
                    Layer(0f, 0.75f, 0.98f, 1.04f, 0f, holy),
                    Layer(0.04f, 0.62f, 0.96f, 1.04f, 0f, resurrect),
                    Layer(0.08f, 0.58f, 1.0f, 1.04f, 0f, trans)),

                Cue("BossVictory", 0.30f, 0.98f, true,
                    Layer(0f, 0.78f, 1.0f, 1.0f, 0f, victory),
                    Layer(0.05f, 0.55f, 1.0f, 1.0f, 0f, complete, lvlup)),

                Cue("TrapSnap", 0.10f, 0.98f, false,
                    Layer(0f, 0.85f, 0.88f, 0.98f, 0.25f, metalChain),
                    Layer(0.02f, 0.82f, 0.90f, 1.02f, 0.25f, dmg3),
                    Layer(0.04f, 0.55f, 0.90f, 1.02f, 0.25f, rockMagic)),

                Cue("UINotify", 0.05f, 0.78f, true,
                    Layer(0f, 0.62f, 0.98f, 1.03f, 0f, notify),
                    Layer(0.03f, 0.42f, 0.98f, 1.04f, 0f, unlock)),

                Cue("UIConfirm", 0.05f, 0.78f, true,
                    Layer(0f, 0.58f, 0.98f, 1.04f, 0f, confirm),
                    Layer(0.015f, 0.36f, 1.02f, 1.08f, 0f, uiTick))
            };

            foreach (var c in cat.cues)
                foreach (var l in c.layers)
                    if (l.variants == null || l.variants.Length == 0) missingClipRefs++;

            cat.RebuildLookup();
            EditorUtility.SetDirty(cat);
            AssetDatabase.SaveAssets();
            return cat;
        }

        private static int UpdateAllEffectPrefabs()
        {
            int count = 0;
            var paths = new List<string>();
            foreach (string guid in AssetDatabase.FindAssets("t:Prefab", new[] { "Assets/Prefabs/SFXEffect" }))
                paths.Add(AssetDatabase.GUIDToAssetPath(guid));
            paths.Add("Assets/Prefabs/Boar Boss/Boar_DashTrail_VFX.prefab");
            paths.Add("Assets/Prefabs/SnapTrap_VFX.prefab");

            foreach (string p in paths)
            {
                if (!File.Exists(p)) continue;
                var root = PrefabUtility.LoadPrefabContents(p);
                if (root == null) continue;

                string lower = root.name.ToLowerInvariant();
                string cueId = "ImpactFleshSpark";
                if (lower.Contains("slash")) cueId = "SwingLight";
                else if (lower.Contains("blue") || lower.Contains("yellow") || lower.Contains("outer")) cueId = "ParrySuccess";
                else if (lower.Contains("dash")) cueId = "BoarCharge";
                else if (lower.Contains("snap")) cueId = "TrapSnap";

                var va = root.GetComponent<VfxSpawnAudio>();
                if (va == null) va = root.AddComponent<VfxSpawnAudio>();
                va.cueId = cueId;
                va.forceUnscaledParticles = true;
                va.autoDestroyAfter = lower.Contains("dash") ? 0f : 3f;

                foreach (var ps in root.GetComponentsInChildren<ParticleSystem>(true))
                {
                    var main = ps.main;
                    main.useUnscaledTime = true;
                    main.playOnAwake = true;
                }

                EditorUtility.SetDirty(root);
                PrefabUtility.SaveAsPrefabAsset(root, p);
                PrefabUtility.UnloadPrefabContents(root);
                count++;
            }
            return count;
        }

        private static int UpdateCharacterAndBossPrefabs()
        {
            int count = 0;
            foreach (string p in new[] { "Assets/Prefabs/PlayerArmature.prefab", "Assets/Prefabs/Guard.prefab", "Assets/Prefabs/Enemy.prefab", "Assets/Prefabs/Boar Boss/BoarBoss.prefab" })
            {
                if (!File.Exists(p)) continue;
                var root = PrefabUtility.LoadPrefabContents(p);
                if (root == null) continue;
                bool mod = false;
                foreach (var asp in root.GetComponentsInChildren<AnimationSoundPlayer>(true))
                    mod |= UpgradeAnimationSoundPlayerGroups(asp);
                mod |= EnsureHitVfxRefsOnRoot(root);
                if (mod)
                {
                    EditorUtility.SetDirty(root);
                    PrefabUtility.SaveAsPrefabAsset(root, p);
                    count++;
                }
                PrefabUtility.UnloadPrefabContents(root);
            }
            return count;
        }

        private static int PatchAnimationSoundGroupsInActiveScene()
        {
            int count = 0;
            foreach (var asp in UnityEngine.Object.FindObjectsByType<AnimationSoundPlayer>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (UpgradeAnimationSoundPlayerGroups(asp))
                {
                    EditorUtility.SetDirty(asp);
                    count++;
                }
            }
            return count;
        }

        private static int EnsureHitAndParryVfxInActiveScene()
        {
            return EnsureHitVfxRefsOnRoot(null) ? 1 : 0;
        }

        private static bool EnsureHitVfxRefsOnRoot(GameObject rootFilter)
        {
            bool mod = false;
            var hitRed = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/SFXEffect/hit-red-1.prefab");
            var hitWhite = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/SFXEffect/hit-white-1.prefab");
            var hitYellow = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/SFXEffect/hit-yellow-1.prefab");

            IEnumerable<T> Find<T>() where T : Component =>
                rootFilter != null
                    ? rootFilter.GetComponentsInChildren<T>(true)
                    : UnityEngine.Object.FindObjectsByType<T>(FindObjectsInactive.Include, FindObjectsSortMode.None);

            foreach (var pp in Find<PlayerParry>())
            {
                var so = new SerializedObject(pp);
                var prop = so.FindProperty("parryParticlePrefab");
                if (prop != null && prop.objectReferenceValue == null && hitYellow != null)
                {
                    prop.objectReferenceValue = hitYellow;
                    so.ApplyModifiedPropertiesWithoutUndo();
                    EditorUtility.SetDirty(pp);
                    mod = true;
                }
            }
            foreach (var ps in Find<PlayerStatus>())
            {
                var so = new SerializedObject(ps);
                var prop = so.FindProperty("hitVfx");
                if (prop != null && prop.objectReferenceValue == null && hitRed != null)
                {
                    prop.objectReferenceValue = hitRed;
                    so.ApplyModifiedPropertiesWithoutUndo();
                    EditorUtility.SetDirty(ps);
                    mod = true;
                }
            }
            foreach (var e in Find<EnemyAI>())
            {
                var so = new SerializedObject(e);
                var prop = so.FindProperty("hitVfx");
                if (prop != null && prop.objectReferenceValue == null && hitWhite != null)
                {
                    prop.objectReferenceValue = hitWhite;
                    so.ApplyModifiedPropertiesWithoutUndo();
                    EditorUtility.SetDirty(e);
                    mod = true;
                }
            }
            foreach (var boar in Find<BoarBossAI>())
            {
                var so = new SerializedObject(boar);
                var prop = so.FindProperty("hitVfx");
                if (prop != null && prop.objectReferenceValue == null && hitRed != null)
                {
                    prop.objectReferenceValue = hitRed;
                    so.ApplyModifiedPropertiesWithoutUndo();
                    EditorUtility.SetDirty(boar);
                    mod = true;
                }
            }
            return mod;
        }

        private static bool UpgradeAnimationSoundPlayerGroups(AnimationSoundPlayer asp)
        {
            if (asp == null) return false;
            var so = new SerializedObject(asp);
            var groups = so.FindProperty("soundGroups");
            if (groups == null) return false;

            var defs = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase)
            {
                { "Attack", new[] { "Assets/Asset/Audio/Player/playerswordslash.mp3", "Assets/96 General Library (Free Sample)/Samples/WHSH_InsJ_Whooshing_Bamboo_01-01.wav", "Assets/8-12-2026/sfx/wooshnyakapaktebang.mp3" } },
                { "Wood", new[] { "Assets/Asset/Audio/Player/playerchopwood.mp3", "Assets/8-12-2026/sfx/kapaktebang.mp3", "Assets/96 General Library (Free Sample)/Samples/WOODFric_InsJ_Creaking_Wood-Floor_Short_01-01.wav" } },
                { "Takedown", new[] { "Assets/Asset/Audio/Player/playerstealthtakedown.mp3", "Assets/WhatSoundsNice/Adventure Music & SFX/SFX/One-Shots/damage03.wav" } },
                { "Step", new[] { "Assets/StarterAssets/ThirdPersonController/Character/Sfx/Player_Footstep_01.wav", "Assets/StarterAssets/ThirdPersonController/Character/Sfx/Player_Footstep_02.wav", "Assets/Essential UI SFX/Preview of the full packs/Footsteps Foley SFX/footstep_dirt.wav" } }
            };

            var existing = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < groups.arraySize; i++)
            {
                var el = groups.GetArrayElementAtIndex(i);
                string gn = el.FindPropertyRelative("groupName").stringValue;
                existing.Add(gn);
                var lc = el.FindPropertyRelative("layeredCueId");
                if (lc != null && string.IsNullOrEmpty(lc.stringValue)) lc.stringValue = gn;
                if (defs.TryGetValue(gn, out var clipPaths))
                {
                    AssignClipArray(el.FindPropertyRelative("clips"), clipPaths);
                }
            }

            foreach (var kv in defs)
            {
                if (existing.Contains(kv.Key)) continue;
                int idx = groups.arraySize;
                groups.InsertArrayElementAtIndex(idx);
                var el = groups.GetArrayElementAtIndex(idx);
                el.FindPropertyRelative("groupName").stringValue = kv.Key;
                var lc = el.FindPropertyRelative("layeredCueId");
                if (lc != null) lc.stringValue = kv.Key;
                AssignClipArray(el.FindPropertyRelative("clips"), kv.Value);
            }

            so.ApplyModifiedPropertiesWithoutUndo();
            return true;
        }

        private static void AssignClipArray(SerializedProperty arrProp, string[] paths)
        {
            if (arrProp == null || paths == null) return;
            var clips = new List<AudioClip>();
            foreach (var p in paths)
            {
                var c = AssetDatabase.LoadAssetAtPath<AudioClip>(p);
                if (c != null) clips.Add(c);
            }
            if (clips.Count == 0) return;
            arrProp.arraySize = clips.Count;
            for (int i = 0; i < clips.Count; i++)
            {
                arrProp.GetArrayElementAtIndex(i).objectReferenceValue = clips[i];
            }
        }
    }
}
