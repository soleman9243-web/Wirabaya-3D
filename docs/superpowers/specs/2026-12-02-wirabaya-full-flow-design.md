# Desain Lengkap Alur Gameplay, Shell UI, Save/Continue, & Penutup Babak I (Wirabaya 3D)

**Tanggal:** 2026-12-02  
**Status:** Disetujui secara garis besar untuk eksekusi bertahap (`Sub-Proyek 1–4`)  
**Engine & Target:** Unity `6000.3.17f1`, URP `17.3.0`, uGUI `2.0.0`, TextMeshPro, Input System `1.19.0` (`activeInputHandler = 2` Both), Cinemachine `2.9.7`.

---

## 1. Tujuan & Ruang Lingkup

Menutup seluruh celah mekanik, navigasi shell UI, penyimpanan progres, parity antarsene, dan penutup cerita Babak I dari awal hingga akhir tanpa *dead-end* maupun error:

```
Main Menu ──► CutsceneWirabaya ──► Tutorial ──► Alur 1 (Desa, Hutan, Tabib) ──► Boss (Raja Babi Hutan)
    ▲                                                                                   │
    └──── Epilog & Credits ◄──── Gerbang Kerajaan (Alur 1 Post-Boss: Bawa Nenek) ◄──────┘
```

Dibangun menjadi 4 sub-proyek modular yang masing-masing diverifikasi langsung di **Unity Play Mode**:

1. **Sub-Proyek 1 — Survival & Global Shell (`GameOverOverlay` + `Pause/Settings` + `RuntimeSettingsSync`)**
2. **Sub-Proyek 2 — Parity `Alur 1.unity` & Scene Hygiene**
3. **Sub-Proyek 3 — Save System, Auto-Checkpoint, & Continue/Load Functional**
4. **Sub-Proyek 4 — Pasca-Boss Babi -> Pembawaan Nenek ke Kerajaan -> Epilog & Credits**

---

## 2. Arsitektur Sub-Proyek

### 2.1 Sub-Proyek 1: Game Over Overlay, Pause Menu (`Boss`), & Sinkronisasi Settings Global

- **In-Place Game Over Overlay (`Assets/Scripts/UI/GameOverOverlay.cs`):**
  - Menggantikan ketiadaan `"LoseScene"` di `EditorBuildSettings.asset`.
  - Di `PlayerStatus.DeathSequence()`: sebelum memanggil `SceneManager.LoadSceneAsync(sceneToLoadOnDeath)`, cek `Application.CanStreamedLevelBeLoaded(sceneToLoadOnDeath)`. Jika `false` (seperti `"LoseScene"` yang tidak ada di Build Settings), tampilkan `GameOverOverlay.Show()` alih-alih fade hitam buntu.
  - `GameOverOverlay`: membangun/menampilkan panel uGUI bergaya Majapahit gelap-perunggu (`CanvasScaler 1920x1080`, `match = 0.5`, `sortingOrder = 900`) dengan font proyek (`Cinzel-Bold SDF`, `Caudex-Regular SDF`, `JavaneseText SDF`), banner *"GUGUR DI MEDAN JUANG"* (`ꦮꦶꦫꦧꦪ ꦒꦸꦒꦸꦂ`), serta 2 tombol:
    - **Ulangi:** reset `Time.timeScale = 1f`, `AudioListener.pause = false`, `CutsceneLock.Clear()`, reset flag `StoryFlowState` bila relevan, lalu reload scene aktif via `SceneManager.LoadScene`.
    - **Kembali ke Main Menu:** reset static locks & cursor (`CursorLockMode.None`, `visible = true`), load `"Main Menu"`.
  - Memastikan `EventSystem` aktif dengan `InputSystemUIInputModule` dan suara tombol memakai `LayeredSfxPlayer` (`ignoreListenerPause: true`).

- **Sinkronisasi Settings Global (`Assets/Scripts/UI/RuntimeSettingsSync.cs`):**
  - `[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]` mendaftarkan listener `SceneManager.sceneLoaded` yang menerapkan `Setting_MasterVol`, `Setting_BGMVol`, `Setting_SFXVol`, `Setting_Sensitivity` (`SettingsMenuController.MouseSensitivity`), `Setting_MotionBlur` (`SmoothMotionBlurFeature.QualityLevelOverride`), dan `Setting_ScreenMode` di awal setiap scene meskipun Play Mode dimulai langsung dari `Tutorial`, `Alur 1`, atau `Boss`.

- **Pause Menu & Quit ke Main Menu (`SettingsMenuController` di `Tutorial`, `Alur 1`, `Boss`):**
  - Menyalin hierarki `sETTINGS` dari `Tutorial.unity` / `Alur 1.unity` ke dalam `Boss.unity` (`Canvas`) dengan `SettingsMenuController` aktif, sekaligus menambahkan komponen tombol/opsi kembali ke `"Main Menu"` dan memastikan `nextSceneName = "Main Menu"` / reset state (`Time.timeScale = 1f`, `AudioListener.pause = false`, `CutsceneLock.Clear()`) ketika keluar ke Main Menu.
  - Memastikan seluruh tombol `SettingsMenuController` tetap bekerja baik lewat `InputSystem` maupun Legacy Input dan `Boss.unity` memiliki tepat 1 `EventSystem` bertipe `InputSystemUIInputModule`.

### 2.2 Sub-Proyek 2: Parity `Alur 1.unity` & Scene Hygiene

- **Parity Choice & Player di `Alur 1.unity` (`Assets/Editor/FullFlowSetupTool.cs` + pembaruan di tool terkait):**
  - Hapus duplikat `QuestManager` nonaktif di `Alur 1.unity`, sisakan 1 aktif.
  - Pastikan `PlayerArmature` tidak memiliki komponen `CinemachineVirtualCamera` dummy di root (`rootVcam = false`), dan `GroundLayers |= (1 << 0)` agar Layer 0 (`Default`) terdeteksi.
  - Atur `ChoiceWallDetector.obstacleLayer |= (1 << 0) | (1 << 12)` (`4097`) dan aktifkan reference `mainCanvas`, `frontCanvas`, `frontCamera`, `playerTransform`.
  - Terapkan koordinat `MainChoiceCanvas` (`apos=(-6.00, -0.55)`, `Panel=(-80.00, 77.50)`) dan orientasi/posisi `FrontChoiceCanvas` (`apos=(4.60, -0.55)`, `lrot=(0, 180, 0)`) agar pilihan dialog Nenek, Tabib, maupun Gerbang Kerajaan di `Alur 1` tidak menimpa karakter maupun terbalik.
- **Pembersihan Warning & Sisa Scene:**
  - `Tutorial.unity`: bersihkan child missing-script `SENSEI/Virtual Camera` (objek nonaktif peninggalan sebelum `TutorialSenseiStations`), perbaiki `TUTORIAL GORUND/wall.001 (24)` agar `BoxCollider` tidak memakai skala negatif sambil menjaga posisi/bentuk visual dinding tetap sama, dan cek sumber warning `OnAnimatorIK` di `PlayerFootIK` / `PlayerWeaponIK` / `WeaponGripIK` agar hanya memanggil API IK ketika `Animator` memiliki `Avatar` human/valid di `OnAnimatorIK`.
  - `Main Menu.unity`: nonaktifkan/hapus `MainCamera` lama (`m_IsActive: 0`) dan sisa `MainChoiceCanvas` / `FrontChoiceCanvas` lama yang tidak dipakai (sisakan `Physical Camera` utama).

### 2.3 Sub-Proyek 3: Integrasi Penuh Save System, Auto-Checkpoint, & Continue/Load

- **Bootstrap Save System (`Assets/Scripts/SaveSystem/Core/SaveSystemBootstrap.cs` & scene wiring):**
  - Buat aset `ChapterDefinition` di `Assets/ScriptableObject/SaveSystem/`:
    - `Chapter_Prolog.asset` (`chapterId = 0`, `chapterTitle = "Prolog: Pelataran Pengawal"`, scene `Tutorial`)
    - Perbarui `Chapter_Act1.asset` (`chapterId = 1`, `chapterTitle = "Babak I: Desa & Rimba Keramat"`, scenes `Alur 1`, `Boss`)
  - Pasang `SaveManager` + `PlayerSaveProvider` + `QuestSaveProvider` + `ItemSaveProvider` + `SceneSavePoint` + `AutoSaveTrigger` pada `Tutorial.unity`, `Alur 1.unity`, dan `Boss.unity` (dan dukung auto-init aman saat pindah dari `Main Menu`).
  - Lengkapi `QuestDatabase.allQuests` di `Tutorial.unity`, `Alur 1.unity`, dan `Boss.unity` agar mencakup seluruh `QuestData` valid termasuk quest Post-Boss.
- **Perbaikan Restore Pipeline Saat `LoadGame` (`SaveManager`, `QuestSaveProvider`, `QuestManager`, `Alur1IntroSequence`):**
  - Tambahkan `SaveManager.IsRestoringSave` (aktif sejak `LoadGame()` dipanggil sampai `RestoreAfterSceneLoad()` selesai).
  - Pada `QuestManager.Start()`: lewati `StartQuest(autoStartQuest)` jika `SaveManager.IsRestoringSave` bernilai `true`.
  - Pada `Alur1IntroSequence.Awake()`: lewati cutscene pembuka pintu (`playOnStart` diabaikan, langsung buka HUD & kontrol pemain) apabila `SaveManager.IsRestoringSave` atau `StoryFlowState.IsPostBossKerajaanPending` bernilai `true`.
  - Pada `QuestSaveProvider.RestoreFromSaveData()`: panggil event `qm.onQuestUpdated?.Invoke(qm.currentQuest.data)` (atau `onQuestStarted`) dan restore flag cerita (`data.gameFlagKeys`/`Values` untuk `PostBossKerajaanPending`), sehingga `QuestUI` & fase scene langsung sinkron.
- **Manual Save UI di Pause Menu (`SettingsMenuController` -> tombol `save and load`):**
  - Aktifkan tombol Save/Load di panel `sETTINGS` untuk membuka panel ringkas 3-Slot Manual Save / Load (plus menampilkan status Auto-Save terakhir) sehingga tombol **Continue** & **Load Game** di `Main Menu` (`MainMenuDirector`) langsung berfungsi penuh.

### 2.4 Sub-Proyek 4: Pasca-Boss Babi -> Pembawaan Nenek ke Kerajaan -> Epilog & Credits

- **Transisi Kemenangan Boss Babi (`Boss.unity` -> `Alur 1.unity`):**
  - Saat `BoarBossAI` kalah di `Boss.unity`:
    - `BossArenaManager` menyelesaikan `obj_BossPenjagaBunga`, menampilkan banner kemenangan + fanfare, menulis status progres `StoryFlowState.SetPostBossKerajaanPending(true)` + memicu checkpoint save, dan menetapkan `nextSceneName = "Alur 1"` (`delayBeforeNextScene = 4.5f`).
- **Fase Post-Boss di `Alur 1.unity` (`Assets/Scripts/Quest/Alur1/PostBossKerajaanDirector.cs`):**
  - Berjalan **hanya** saat `StoryFlowState.IsPostBossKerajaanPending` (atau saat me-load save dengan `questId == "alur1_quest_07_kerajaan"`). Alur Quest 1–5 awal tetap 100% utuh!
  - Menggunakan `QuestData` baru `QAlur1_Quest7_Kerajaan.asset` dengan 3 objektif berurutan:
    1. `obj_AntarBungaNenek`: **Berikan Sari Bunga Penawar ke Nenek** -> interaksi dengan `NPC_Nenek` memutar dialog `Act1_Alur1_PostBossNenek.asset` (penawar meredakan sebentar; Nenek tetap kritis dan harus segera dibawa ke Tabib/Walyan Istana Kerajaan) + efek visual/audio penyembuhan.
    2. `obj_BawaNenekKerajaan`: **Bawa Nenek menuju Gerbang Istana Kerajaan** -> mengaktifkan `NPCFollower` pada `NPC_Nenek` (dibekali `NavMeshAgent` aman + ground snapping fallback agar tidak macet bila terpisah navmesh), menyalakan penanda cahaya/beacon arah pada gerbang `candiBentarMajapahit` / `kerajaan`, dan memicu auto-save checkpoint.
    3. `obj_TibaGerbangKerajaan`: **Masuki Gerbang Istana Kerajaan** -> `KerajaanGateTrigger` di depan `candiBentarMajapahit` / `kerajaan` mendeteksi Wirabaya tiba membawa Nenek (cek jarak Nenek atau bawa Nenek ke titik gerbang), memicu dialog klimaks `Act1_Alur1_GerbangKerajaan.asset` (Penjaga Gerbang menolak Wirabaya karena status pengkhianat; Tabib/Nenek memohon; penutupan emosional Babak I), lalu memanggil **`EndingEpilogueOverlay`**!
- **Epilog & Credits (`EndingEpilogueOverlay` + tombol ke Main Menu):**
  - Slide naratif bergaya Aksara Jawa + Cinzel/Caudex *(menggenapkan penutup Babak I & credit tim/aset singkat)*, menghapus flag `PostBossKerajaanPending`, menyimpan status tamat Babak I, lalu memuat kembali `"Main Menu"` dengan transisi fade mulus.

---

## 3. Batasan & Keamanan Implementasi

- Semua file scene, prefab, dan scriptable asset yang dimodifikasi dicadangkan terlebih dahulu di `Temp/restore/` sebelum penulisan massal.
- Tidak mengubah pencahayaan artistik, posisi manual `GantunganKapak`/`PedangWirabaya`, maupun mekanik `Tutorial` yang sudah lulus verifikasi sebelumnya.
- Setiap sub-proyek memiliki pengujian terukur dan diverifikasi langsung melalui Play Mode di Unity Editor `6000.3.17f1`.
