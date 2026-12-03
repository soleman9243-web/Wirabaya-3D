# Wirabaya 3D Full-Flow, Shell UI, Save System & Post-Boss Kerajaan Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:executing-plans or subagent-driven-development to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Melengkapi seluruh celah alur game Wirabaya 3D (`GameOverOverlay`, `Pause/Settings` di `Boss` & sinkronisasi global, parity `Alur 1`, hygiene scene, `SaveManager/Continue/Load`, serta alur pasca-Boss Babi -> membawa Nenek ke Gerbang Kerajaan -> Epilog & Credits) hingga lulus uji kompilasi dan Play Mode lintas scene.

**Architecture:** Bangun komponen runtime terpisah yang bersih (`StoryFlowState`, `RuntimeSettingsSync`, `GameOverOverlay`, `PauseSavePanel`, `PostBossKerajaanDirector`, `KerajaanGateTrigger`, `EndingEpilogueOverlay`), perbaiki *restore hook* di `SaveManager`/`QuestSaveProvider`/`QuestManager`/`Alur1IntroSequence`/`PlayerStatus`/`SettingsMenuController`, lalu satukan wiring scene secara idempoten di `Assets/Editor/FullFlowSetupTool.cs` dengan rute HTTP verifikasi di `LiveSocketBridge.cs` dan backup `Temp/restore/` sebelum mengubah scene/prefab/asset.

**Tech Stack:** Unity `6000.3.17f1`, URP `17.3.0`, uGUI `2.0.0`, TextMeshPro, Cinemachine `2.9.7`, Input System `1.19.0` (`activeInputHandler = 2`).

**Spec:** `docs/superpowers/specs/2026-12-02-wirabaya-full-flow-design.md`

## Global Constraints
- Cadangkan seluruh scene/prefab yang dimodifikasi ke `Temp/restore/` sebelum modifikasi scene (hapus folder backup sementara bila seluruh verifikasi akhir lolos).
- Jangan mengubah lighting artistik, posisi manual `GantunganKapak`/`PedangWirabaya`, maupun behavior choice Tutorial yang sudah lulus.
- Semua perubahan uGUI wajib memakai qualified type (`UnityEngine.UI.Button`, `UnityEngine.UI.Image`, `CanvasScaler` 1920x1080 match 0.5, single `EventSystem` + `InputSystemUIInputModule`).
- Seluruh UI audio feedback menggunakan `LayeredSfxPlayer` dengan `ignoreListenerPause: true`.
- Wajib verifikasi 0 error kompilasi CS + live Play Mode probe setelah setiap task selesai.

---

### Task 1: Runtime Survival & Settings Foundation (`StoryFlowState`, `RuntimeSettingsSync`, `GameOverOverlay`, `PlayerStatus` Hook)

**Files:**
- Create: `Assets/Scripts/Managers/StoryFlowState.cs`
- Create: `Assets/Scripts/UI/RuntimeSettingsSync.cs`
- Create: `Assets/Scripts/UI/GameOverOverlay.cs`
- Modify: `Assets/Scripts/Player/PlayerStatus.cs` (bagian `DeathSequence`)
- Modify: `Assets/Scripts/UI/MainMenuDirector.cs` (`OnNewGameClicked` & `EnsureSaveManagerAndLoad`)
- Modify: `Assets/Scripts/UI/SettingsMenuController.cs` (`OnQuitClicked` agar reset `CutsceneLock.Clear()` & `AudioListener.pause = false`)

**Interfaces:**
- Produces: `StoryFlowState.IsPostBossKerajaanPending`, `StoryFlowState.SetPostBossKerajaanPending(bool)`, `StoryFlowState.ResetRunFlags()`, `RuntimeSettingsSync.ApplyAllFromPrefs()`, `GameOverOverlay.ShowOrGet()`.

- [ ] **Step 1:** Buat `Assets/Scripts/Managers/StoryFlowState.cs` yang membungkus flag status cerita lintas scene (`PlayerPrefs` key `"Wirabaya_PostBossKerajaan"` & `"Wirabaya_Chapter1Completed"`, plus `ResetRunFlags()` dengan `[RuntimeInitializeOnLoadMethod(SubsystemRegistration)]` atau reset eksplisit saat New Game / Quit to Main Menu — ingat flag `PostBossKerajaan` harus bertahan lintas `LoadScene("Alur 1")` saat menang Boss!).
- [ ] **Step 2:** Buat `Assets/Scripts/UI/RuntimeSettingsSync.cs` (`[RuntimeInitializeOnLoadMethod(AfterSceneLoad)]` + subscriber `SceneManager.sceneLoaded`) untuk menerapkan `Setting_MasterVol`, `Setting_BGMVol`, `Setting_SFXVol`, `Setting_Sensitivity` -> `SettingsMenuController.MouseSensitivity`, `Setting_MotionBlur` -> `SmoothMotionBlurFeature.QualityLevelOverride`, dan `Setting_ScreenMode` setiap scene terbuka.
- [ ] **Step 3:** Buat `Assets/Scripts/UI/GameOverOverlay.cs` dengan API statis `Show()` / `Show(string reasonTitle)` (uGUI `CanvasScaler 1920x1080`, panel gelap-perunggu Majapahit, judul `"GUGUR DI MEDAN JUANG"` / Aksara `"ꦮꦶꦫꦧꦪ ꦒꦸꦒꦸꦂ"`, tombol `Ulangi` reload scene aktif, tombol `Main Menu` reset `Time.timeScale = 1f`, `AudioListener.pause = false`, `CutsceneLock.Clear()`, load `"Main Menu"`).
- [ ] **Step 4:** Perbarui `PlayerStatus.DeathSequence()` agar mengecek `!string.IsNullOrEmpty(sceneToLoadOnDeath) && Application.CanStreamedLevelBeLoaded(sceneToLoadOnDeath)` sebelum memanggil `SceneManager.LoadSceneAsync(sceneToLoadOnDeath)`, dan memanggil `GameOverOverlay.Show()` ketika scene kematian (`"LoseScene"`) tidak tersedia di Build Settings.
- [ ] **Step 5:** Perbarui `SettingsMenuController.OnQuitClicked()` untuk membersihkan `AudioListener.pause = false` dan `CutsceneLock.Clear()`, serta `MainMenuDirector.OnNewGameClicked()` untuk memanggil `StoryFlowState.ResetRunFlags()`.
- [ ] **Step 6:** Verifikasi kompilasi di Unity Editor (`0` error CS) dan jalankan uji Play Mode cepat di `Boss.unity` / `Tutorial.unity` untuk memicu `PlayerStatus.TestDie()` -> pastikan `GameOverOverlay` tampil aktif, `Cursor.visible == true`, tombol `Ulangi` & `Main Menu` lolos `EventSystem.RaycastAll`, dan `CutsceneLock.IsPlaying == false` saat kembali ke menu.

---

### Task 2: Pause/Settings UI di `Boss.unity` + Perbaikan Save/Restore Pipeline (`SaveManager`, `QuestSaveProvider`, `QuestManager`, `Alur1IntroSequence`, Pause Save Modal)

**Files:**
- Modify: `Assets/Scripts/SaveSystem/Core/SaveManager.cs` (`IsRestoringSave` property & restore game flags)
- Create: `Assets/Scripts/SaveSystem/Providers/StoryFlagSaveProvider.cs`
- Modify: `Assets/Scripts/SaveSystem/Providers/QuestSaveProvider.cs` (memicu `onQuestUpdated`/`onQuestStarted` setelah restore)
- Modify: `Assets/Scripts/Quest/QuestManager.cs` (lewati `autoStartQuest` bila `SaveManager.IsRestoringSave`)
- Modify: `Assets/Scripts/Cutscenes/Alur1IntroSequence.cs` (lewati intro pintu jika `SaveManager.IsRestoringSave` atau `StoryFlowState.IsPostBossKerajaanPending`)
- Create: `Assets/Scripts/SaveSystem/UI/PauseSavePanel.cs` (panel slot Save/Load ringkas yang dipanggil dari tombol `save and load` di `sETTINGS`)

**Interfaces:**
- Produces: `SaveManager.IsRestoringSave`, `PauseSavePanel.AttachToSettings(SettingsMenuController)` yang membuka/menutup panel 3 slot manual + info Auto-Save.

- [ ] **Step 1:** Perbarui `SaveManager.cs` dengan `public bool IsRestoringSave => pendingLoadData != null;` (juga set sebelum `SceneManager.LoadScene` pada `LoadGame()`), lalu pastikan `LoadGame` mereset `Time.timeScale = 1f`, `AudioListener.pause = false`, dan `CutsceneLock.Clear()`.
- [ ] **Step 2:** Buat `StoryFlagSaveProvider.cs` untuk menyimpan/memulihkan `StoryFlowState` (`PostBossKerajaanPending`, `Chapter1Completed`) ke `SaveData.gameFlagKeys`/`gameFlagValues`.
- [ ] **Step 3:** Perbarui `QuestSaveProvider.cs` agar sesudah mengisi `qm.currentQuest`, memanggil `qm.onQuestStarted?.Invoke(qm.currentQuest.data)` dan `qm.onQuestUpdated?.Invoke(qm.currentQuest.data)` sehingga HUD `QuestUI` langsung memperbarui tampilan objektif; sekaligus lindungi `QuestManager.Start()` terhadap `SaveManager.Instance != null && SaveManager.Instance.IsRestoringSave`.
- [ ] **Step 4:** Perbarui `Alur1IntroSequence.Awake()` dan `Start()`: apabila `(SaveManager.Instance != null && SaveManager.Instance.IsRestoringSave) || StoryFlowState.IsPostBossKerajaanPending`, matikan `playOnStart`, jangan jalankan `BeginCutsceneLock()`, pastikan HUD gameplay aktif, dan biarkan `SaveManager` / `PostBossKerajaanDirector` yang memegang kendali.
- [ ] **Step 5:** Buat `PauseSavePanel.cs` dan hubungkan ke tombol `save and load` pada `SettingsMenuController` (uGUI overlay modal di atas `sETTINGS` untuk tombol Save Slot 1–3, Load Slot 1–3, Muat Auto-Save, dan Tutup).
- [ ] **Step 6:** Verifikasi kompilasi (`0` error CS).

---

### Task 3: Misi Pasca-Boss ("Pembawaan Nenek ke Kerajaan") & Epilog/Credits (`EndingEpilogueOverlay`, `PostBossKerajaanDirector`, `KerajaanGateTrigger`)

**Files:**
- Create: `Assets/Scripts/UI/EndingEpilogueOverlay.cs`
- Create: `Assets/Scripts/Quest/Alur1/PostBossKerajaanDirector.cs`
- Create: `Assets/Scripts/Quest/Alur1/KerajaanGateTrigger.cs`
- Modify: `Assets/Scripts/Enemy/Boss/BossArenaManager.cs` (`HandleBossDeath()` menandai `StoryFlowState.SetPostBossKerajaanPending(true)`, memicu `AutoSave` bila `SaveManager` ada, dan transisi ke `nextSceneName = "Alur 1"`)

**Interfaces:**
- Produces: `PostBossKerajaanDirector.ActivatePostBossPhase()`, `KerajaanGateTrigger.Configure(...)`, `EndingEpilogueOverlay.ShowAndReturnToMainMenu(...)`.

- [ ] **Step 1:** Perbarui `BossArenaManager.cs` agar sebelum pindah scene kemenangan (`nextSceneName`), apabila tujuan berisi `"Alur 1"` atau `setPostBossKerajaanFlag == true`, otomatis memanggil `StoryFlowState.SetPostBossKerajaanPending(true)` + mereset `Time.timeScale = 1f` & `AudioListener.pause = false`.
- [ ] **Step 2:** Buat `Assets/Scripts/UI/EndingEpilogueOverlay.cs`: menonaktifkan kontrol pemain secara aman (`CutsceneLock`), menampilkan sekuens slide teks penutup Babak I bergaya Aksara Jawa/Cinzel/Caudex (*Penawar meredakan sementara, pengusiran di gerbang istana sebagai pengkhianat, Putri Sari menyaksikan, Credits ringkas*), mereset `StoryFlowState.SetPostBossKerajaanPending(false)` & menandai `Chapter1Completed`, kemudian memuat `"Main Menu"`.
- [ ] **Step 3:** Buat `Assets/Scripts/Quest/Alur1/KerajaanGateTrigger.cs`: trigger di depan `candiBentarMajapahit` / `kerajaan` (`SphereCollider` isTrigger + penanda pilar cahaya/ikon interaktif). Saat objektif `obj_BawaNenekKerajaan` / `obj_TibaGerbangKerajaan` aktif dan pemain (serta Nenek berada cukup dekat atau otomatis diikutkan mendekat jika sudah di objective Kerajaan) masuk/berinteraksi, selesaikan `obj_TibaGerbangKerajaan`, putar dialog klimaks gerbang istana `Act1_Alur1_GerbangKerajaan`, lalu panggil `EndingEpilogueOverlay.Show()`.
- [ ] **Step 4:** Buat `Assets/Scripts/Quest/Alur1/PostBossKerajaanDirector.cs`: aktif di `Alur 1.unity` hanya bila `StoryFlowState.IsPostBossKerajaanPending` (atau `QuestManager.currentQuest.data.questId == "alur1_quest_07_kerajaan"`). Mengondisikan posisi Wirabaya menghadap `NPC_Nenek` yang sudah berdiri di luar rumah, memulai `QAlur1_Quest7_Kerajaan`, setelah dialog `obj_AntarBungaNenek` selesai (efek partikel & SFX penyembuhan), mengaktifkan `NPCFollower` pada `NPC_Nenek` (dengan `NavMeshAgent` / fallback jalan halus menyusul di belakang pemain bila area NavMesh terputus), dan mengaktifkan `KerajaanGateTrigger` + beacon penunjuk arah menuju `candiBentarMajapahit` / `kerajaan`.
- [ ] **Step 5:** Verifikasi kompilasi (`0` error CS).

---

### Task 4: Editor Hygiene, Scene Wiring Tool (`FullFlowSetupTool.cs`), & Wiring 4 Scene (`Main Menu`, `Tutorial`, `Alur 1`, `Boss`)

**Files:**
- Modify: `Assets/Scripts/Player/PlayerFootIK.cs` / `PlayerWeaponIK.cs` / `WeaponGripIK.cs` (hanya script yang terbukti memicu warning `OnAnimatorIK` di Play Mode Tutorial!)
- Create: `Assets/Editor/FullFlowSetupTool.cs`
- Modify: `Assets/Editor/LiveSocketBridge.cs` (tambah endpoint `/setup_full_flow`, `/verify_full_flow`, `/play_full_flow_audit`, `/inspect_alur1_full`)
- Modify scenes & assets via tool (setelah backup `Temp/restore/`):
  - `Assets/Alur/Main Menu.unity` (hapus objek sisa nonaktif `MainCamera`/`MainChoiceCanvas`/`FrontChoiceCanvas`)
  - `Assets/Alur/Tutorial.unity` (hapus `SENSEI/Virtual Camera` missing-script, perbaiki skala negatif `wall.001 (24)`, pasang `SaveManager` + `Chapter_Prolog` + `SceneSavePoint` + `AutoSaveTrigger` + providers, aktifkan tombol `save and load` + set `nextSceneName = "Main Menu"` di `sETTINGS`)
  - `Assets/Alur/Alur 1.unity` (parity `FrontChoiceCanvas` `lrot=(0,180,0)`, `MainChoiceCanvas (-6.0,-0.55)`, `ChoiceWallDetector` `mask=4097`, hapus duplikat `QuestManager` nonaktif, `GroundLayers |= 1`, pasang `SaveManager` + `Chapter_Act1` + providers + `StoryFlagSaveProvider` + `QAlur1_Quest7_Kerajaan` + `Act1_Alur1_NenekObat` + `Act1_Alur1_GerbangKerajaan` + `PostBossKerajaanDirector` + `KerajaanGateTrigger` pada `kerajaan`/`candiBentarMajapahit`, aktifkan `save and load` + set `nextSceneName = "Main Menu"` di `sETTINGS`)
  - `Assets/Alur/Boss.unity` (klon/pasang UI `sETTINGS` + `SettingsMenuController` + `PauseSavePanel` & `nextSceneName = "Main Menu"` ke `Boss/Canvas`, bersihkan duplikat `QuestManager` nonaktif & nonaktifkan `NPC_NenekLaying` sisa prototipe bila bertabrakan, arahkan `BossArenaManager.nextSceneName = "Alur 1"`, pasang `SaveManager` + providers)

- [ ] **Step 1:** Cek & perbaiki penyebab 10 baris warning `"Setting and getting Body Position/Rotation... should only be done in OnAnimatorIK"` di `PlayerFootIK.cs` / `PlayerWeaponIK.cs` / `WeaponGripIK.cs` dengan membaca baris yang tepat sebelum mengedit.
- [ ] **Step 2:** Buat `Assets/Editor/FullFlowSetupTool.cs` untuk melakukan:
  1. Backup file target ke `Temp/restore/`.
  2. Inspeksi `Alur 1` (mencatat posisi exact `NPC_Nenek`, `kerajaan`, `candiBentarMajapahit`, `kediamanTabib`, `Warrior Idle (1)`, `BossPortal`, `sETTINGS`, NavMesh) via `/inspect_alur1_full`.
  3. Buat `Chapter_Prolog.asset`, perbarui `Chapter_Act1.asset`, buat dialog `Act1_Alur1_NenekObat.asset` & `Act1_Alur1_GerbangKerajaan.asset`, buat `QAlur1_Quest7_Kerajaan.asset`.
  4. Jalankan perbaikan & wiring lengkap `Main Menu.unity`, `Tutorial.unity`, `Alur 1.unity`, dan `Boss.unity`.
- [ ] **Step 3:** Daftarkan endpoint `/setup_full_flow`, `/verify_full_flow`, `/play_full_flow_audit`, dan `/inspect_alur1_full` di `Assets/Editor/LiveSocketBridge.cs`.
- [ ] **Step 4:** Kompilasi (`0` error CS), jalankan `/inspect_alur1_full` terlebih dahulu untuk memverifikasi posisi `kerajaan` / `candiBentarMajapahit` / `NPC_Nenek`, sesuaikan offset trigger bila perlu, lalu jalankan `/setup_full_flow` dan `/verify_full_flow`.

---

### Task 5: End-to-End Play Mode Verification (`PlayFullFlowAudit`) & Capture Review

**Files:**
- Modify: `Assets/Editor/FullFlowSetupTool.cs` (metode `PlayFullFlowAudit()` yang menguji fitur baru di Play Mode nyata pada `Tutorial.unity`, `Alur 1.unity`, `Boss.unity` + capture PNG sementara ke `Temp/flow_audit_*.png`)

- [ ] **Step 1:** Implementasikan automated Play Mode test suite di `FullFlowSetupTool`:
  - **Boss Play Test:** Verifikasi `Esc` membuka `sETTINGS` (`Time.timeScale == 0`), Save Slot 1 via `PauseSavePanel`, klik `PlayerStatus.TestDie()` -> verifikasi `GameOverOverlay` tampil (`LoseScene` fallback!), lalu simulasi `BoarBoss` death -> verifikasi `StoryFlowState.IsPostBossKerajaanPending == true` dan target transisi `"Alur 1"`.
  - **Alur 1 Post-Boss Test:** Masuk Play Mode dengan `StoryFlowState.SetPostBossKerajaanPending(true)` -> pastikan `Alur1IntroSequence` ter-skip otomatis, `QAlur1_Quest7_Kerajaan` aktif (`obj_AntarBungaNenek`), selesaikan dialog Nenek -> `NPCFollower` aktif (`obj_BawaNenekKerajaan`) -> gerakkan ke `KerajaanGateTrigger` -> dialog Gerbang Kerajaan & choice `MainChoiceCanvas` & `FrontChoiceCanvas` (validasi parity `Alur 1`) -> `EndingEpilogueOverlay` aktif + bersih kembali!
  - **Tutorial & Save Continue Test:** Verifikasi `PauseSavePanel` menyimpan file save & `MainMenuDirector` membaca `SaveFileHandler.GetAllSaveFiles().Length > 0` serta `PlaySmokeTest` di `Tutorial`, `Alur 1`, `Boss`, `Main Menu` semua `errorCount == 0` dan `Tutorial` bebas warning `OnAnimatorIK` / missing-script / negative scale.
- [ ] **Step 2:** Tinjau screenshot UI baru (`GameOverOverlay`, `Boss sETTINGS`, `PauseSavePanel`, `EndingEpilogueOverlay`, `Alur 1 Choice`) via `read_file` berdasarkan checklist `ui-visual-design.md` (hierarki, kontras, margin, bebas potong/tumpang-tindih), perbaiki bila ada cacat visual, lalu re-capture.

---

### Task 6: Pembersihan `Temp/` & Update `Assets/Dokumentasi.md`

**Files:**
- Modify: `Assets/Dokumentasi.md` (Entri `## 182.`)

- [ ] **Step 1:** Hapus file audit sementara & backup `Temp/restore/` / `Temp/flow_audit_*` setelah semua test pasca-edit terakhir dinyatakan lulus.
- [ ] **Step 2:** Jalankan ulang verifikasi akhir (`/verify_full_flow`, `/audit_tutorial_choices`, `/verify_layered_sfx`, `/play_smoke`, serta cek `0` `error CS` di `Editor.log`).
- [ ] **Step 3:** Tambahkan Entri `## 182.` di `Assets/Dokumentasi.md` merangkum implementasi & hasil verifikasi persis sesuai keluaran tool.
