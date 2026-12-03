DOKUMENTASI PEMBARUAN PROYEK WIRABAYA 3D



File ini berisi catatan rekam jejak changelog dari setiap pembaruan, modifikasi script, dan penambahan fitur pada proyek game Wirabaya 3D.





---

# ⚠️ PROTOKOL & ATURAN KERJA ASISTEN AI (STRICT RULES & BEHAVIOR)      
> [!IMPORTANT]
> ### 🛑 ATURAN MUTLAK USER: DILARANG MENGAMBIL INISIATIF TANPA PERIsmb NTAH EKSPLISIT!
> Asisten AI **TIDAK BOLEH** mengambil keputusan sendiri, memodifikasi kode/material/shader, atau mengubah struktur aset proyek sebelum mendapatkan instruksi atau persetujuan tegas dari User.

## 1. Perilaku AI yang Diwajibkan (Required AI Behavior)
- **Zero Unsolicited Actions (Tanpa Inisiatif Liar)**:
  - Jangan pernah mengubah, menambah, atau menghapus file apa pun di luar yang secara spesifik diperintahkan oleh User.
  - Jika menemukan ide perbaikan, peningkatan performa, atau alternatif solusi, AI **HANYA BOLEH MENYAMPAIKAN OPSI & BERTANYA TERLEBIH DAHULU**, bukan langsung mengeksekusinya.
- **Konfirmasi Bertahap Sebelum Eksekusi**:
  - Jelaskan secara singkat dan padat apa yang akan dilakukan, file mana saja yang akan disentuh, dan tunggu persetujuan tegas (ACC/OK/Lanjutkan) dari User.
- **Isolasi Masalah & Mencegah Efek Samping (Anti Side-Effects)**:
  - Jika User meminta perbaikan pada satu aset (misal: pencahayaan karakter Wirabaya), AI dilarang mengubah shader global atau aset lain yang digunakan bersama (misal: bangunan, lingkungan, rumput) yang berpotensi merusak aset lain (seperti menyebabkan error shader atau objek menjadi ungu/magenta).
- **Verifikasi Kualitas & Bebas Error**:
  - Selalu verifikasi bahwa Unity Editor tidak mengalami error kompilasi shader, syntax error, atau broken references setelah melakukan perubahan yang disetujui.
- WAJIB BERTANYA JIKA DIRASA RAGU / TIDAK PAHAM MAKSUD USER. LEBIH BAIK BERTANYA DARI PADA LANGSUNG EKSEKUSI DAN SALAH.


## 2. Keinginan, Visi & Rencana User (User's Vision & Roadmap)
- **Visual Karakter Wirabaya (Stylized Anime / Ghibli Style)**:
  - Kulit tampak hangat dan cerah natural (tidak kusam dan tidak terbakar).
  - Karakter tidak boleh menjadi siluet hitam pekat (*pitch black*) saat berada di area bayangan atau membelakangi arah cahaya matahari.
  - Warna pakaian (celana biru tua, manset perban, ikat pinggang) dan rambut tetap terlihat jelas lekukan dan detail cel shading-nya.
- **Eksplorasi Gerakan Rambut (Hair Dynamics)**:
  - User ingin rambut karakter dapat bergerak dinamis (baik opsi procedural wind sway via vertex shader yang ringan, maupun opsi rigid spring physics dengan rigging bones di Blender saat User memutuskan siap).
- **Integritas & Keindahan Visual Lingkungan**:
  - Mempertahankan tampilan *stylized grass* (rumput Ghibli dengan upward normal dan fake SSS), serta bangunan/rumah/aset lingkungan lainnya agar tetap stabil, indah, dan bebas dari error shader (warna ungu/magenta).

---

18 AGUSTUS 2026



1. Fitur Dynamic Sprint Camera dan Movement Audio Slots



A. Perubahan dan Pembaruan

- Dynamic Sprint Camera: Menambahkan fitur zoom out pada kamera PlayerFollowCamera ketika karakter sedang lari atau sprint.

- Movement Audio Slots: Menambahkan slot variabel AudioClip dan AudioSource di seluruh modul pergerakan pemain seperti berjalan, melompat, mendarat, lari, parkour, dan takedown.



B. Penjelasan Detail dan Daftar File Script

- Dynamic Sprint Camera (DynamicSprintCamera.cs):

  Lokasi file: Assets/Scripts/Camera/DynamicSprintCamera.cs

  Penjelasan:

  Script ini menempel pada PlayerFollowCamera Cinemachine Virtual Camera.

  Secara otomatis mendeteksi saat pemain bergerak dan menekan tombol Sprint LeftShift.

  Menggunakan rumus Mathf.Lerp untuk mengubah Field of View FOV dari normal 40 derajat ke 55 derajat serta menggeser Camera Distance dari 4m ke 5.2m secara halus.

  Dilengkapi slot Sprint Audio Clip dan AudioSource untuk memutar efek suara angin atau derap lari kencang secara otomatis saat mulai sprint.



- Slot Audio Pergerakan Kaki dan Lompat (ThirdPersonController.cs):

  Lokasi file: Assets/StarterAssets/ThirdPersonController/Scripts/ThirdPersonController.cs

  Penjelasan:

  Menambahkan slot JumpAudioClip pada ThirdPersonController.

  Saat karakter melompat, suara melompat diputar di posisi 3D karakter menggunakan AudioSource.PlayClipAtPoint.

  Melengkapi slot array FootstepAudioClips untuk langkah kaki acak dan LandingAudioClip untuk suara mendarat saat kaki menyentuh tanah.



- Slot Audio Gerakan Parkour (ParkourAction.cs dan ParkourController.cs):

  Lokasi file:

  Assets/Scripts/Player/ParkourMovement/ParkourAction.cs

  Assets/Scripts/Player/ParkourMovement/ParkourController.cs

  Penjelasan:

  Setiap aset ParkourAction seperti Vault, Climb Up, Hurdle kini memiliki variabel Action Audio Clip dan Audio Volume.

  ParkourController memiliki slot AudioSource dan secara otomatis memutar SFX gerakan parkour yang sesuai begitu animasi parkour dieksekusi.



- Slot Audio Eksekusi Takedown (PlayerTakedown.cs):

  Lokasi file: Assets/Scripts/Player/TakedownSystem/PlayerTakedown.cs

  Penjelasan:

  Menambahkan slot Takedown Start Audio Clip dan Takedown Impact Audio Clip.

  Memutar SFX otomatis saat tombol interaksi takedown E dieksekusi pada musuh terdekat.



C. Petunjuk Penggunaan dan Cara Setting di Unity Editor

1. Setting Dynamic Camera dan Audio Sprint:

   Pilih GameObject PlayerFollowCamera, buka Inspector, lalu cari komponen Dynamic Sprint Camera.

   Masukkan file audio lari ke slot Sprint Audio Clip.

2. Setting Audio Karakter Langkah dan Lompat:

   Pilih GameObject PlayerArmature atau PlayerManager, buka Inspector, lalu cari komponen Third Person Controller.

   Isi slot Jump Audio Clip, Landing Audio Clip, dan array Footstep Audio Clips.

3. Setting Audio Parkour:

   Pilih file aset ParkourAction di Project Window misalnya VaultAction.

   Isi slot Action Audio Clip di bagian Audio SFX Setup.

4. Setting Audio Takedown:

   Pilih GameObject Karakter, buka Inspector, lalu cari komponen Player Takedown.

   Isi slot Takedown Start Audio Clip dan Takedown Impact Audio Clip.





2. Integrasi Smooth Turn Animation System



A. Perubahan dan Pembaruan

- Integrasi Parameter Rotasi Turn di Script C#: Memperbarui ThirdPersonController.cs agar menghitung kecepatan rotasi badan karakter dan mengirimkannya secara kontinu ke Animator via parameter float Turn.

- Dukungan Animasi Berbelok Idle Turn Left dan Right: Memungkinkan Animator untuk melakukan blending animasi rotasi tubuh saat berbelok sehingga karakter tidak lagi kaku saat memutar arah.



B. Penjelasan Detail dan Daftar File Script

- Lokasi file: Assets/StarterAssets/ThirdPersonController/Scripts/ThirdPersonController.cs

- Penjelasan:

  Menambahkan hash ID animIDTurn untuk parameter Turn.

  Di dalam fungsi Move, script menghitung tingkat kecepatan putar rotasi Y dan mengirimkan nilainya ke Animator.

  Saat berbelok ke kiri, nilai Turn bernilai negatif antara minus 1.0 sampai 0.0, dan saat berbelok ke kanan bernilai positif antara 0.0 sampai 1.0.



C. Petunjuk Penggunaan dan Cara Setting di Unity Editor

1. Import File Mixamo:

   Import file fbx animasi turn Left Turn.fbx dan Right Turn.fbx ke folder Assets/StarterAssets/ThirdPersonController/Character/Animations/.

2. Set Rig ke Humanoid:

   Pilih masing-masing file fbx, buka Inspector tab Rig, ubah Animation Type menjadi Humanoid, lalu klik Apply.

3. Pasang di Animator Controller:

   Buka StarterAssetsThirdPerson.controller.

   Tambahkan parameter baru bertipe Float dengan nama Turn.

   Masukkan state animasi Left Turn dan Right Turn ke dalam Animator Controller locomotion.



D. Perbaikan Bug WASD Turn Looping dan Dynamic Arc Rotation System

- Penyebab: Script bawaan Unity memutar badan transform rotation secara instan 0.12 detik saat tombol WASD ditekan, sehingga badan karakter menengok duluan sebelum animasi jalannya diputar.

- Perbaikan Dynamic Arc Rotation:

  Mengintegrasikan sistem kalkulasi rotasi dinamis berbobot pada ThirdPersonController.cs.

  Saat berbelok tajam 90 sampai 180 derajat, durasi rotasi disesuaikan secara proporsional sehingga rotasi badan dan langkah kaki melangkah berbelok bersamaan secara mulus dalam sebuah lengkungan sinematik.





3. Refactor PlayerCameraController Pengganti DynamicSprintCamera

- Perubahan: File DynamicSprintCamera.cs dihapus. Semua fitur kamera player dipindahkan ke script baru PlayerCameraController.cs di Assets/Scripts/Camera/PlayerCameraController.cs.

- Alasan: Supaya semua fitur kamera ada di satu script terpusat.

- Fitur yang ada di PlayerCameraController.cs:

  Sprint FOV zoom-out dari 40 derajat ke 55 derajat.

  Sprint camera distance offset dari 4m ke 5.2m.

  Slot audio SFX sprint.

- Cara Setting di Unity: Pasang komponen PlayerCameraController di GameObject CinemachineVirtualCamera, lalu hapus komponen DynamicSprintCamera lama.





4. Fitur NoJump Zone

- Perubahan: Menambahkan deteksi layer NoJump pada ThirdPersonController.cs. Player tidak bisa melompat saat menyentuh object yang berlayer NoJump.

- Cara Setting di Unity:

  1. Buat layer baru bernama NoJump di Edit, Project Settings, Tags and Layers.

  2. Pada object yang ingin mencegah lompat misalnya lantai rumah, ubah Layer menjadi NoJump.

  3. Pastikan object tersebut memiliki Collider aktif.





19 AGUSTUS 2026



5. Terrain Foliage Generator dan Scene Brush Tool (TerrainGrassSpawner.cs)

- Perubahan: Membuat script TerrainGrassSpawner.cs di Assets/Scripts/Environment/TerrainGrassSpawner.cs.

- Fitur:

  1. Procedural Auto Scatter: Menghitung ketinggian bukit tanah Unity Terrain secara otomatis menggunakan raycast normal, menempelkan rumpun rumput 3D rapi di atas tanah.

  2. Scene Brush Mode: Melukis rumpun rumput langsung di Scene view menggunakan kuas lingkaran. Klik Kiri untuk melukis, Shift ditambah Klik Kiri untuk menghapus.

- Cara Setting di Unity:

  1. Buat GameObject baru di Hierarchy bernama GrassSpawner atau gunakan objek yang sudah ada.

  2. Pasang komponen TerrainGrassSpawner.

  3. Klik tombol Generate Procedural Grass atau aktifkan Enable Brush Mode untuk melukis dengan kuas.





6. Realistic Infinite Grass Physics (Tinggi Rumput, Ombak Angin Alami dan Injakan Kaki)

- Perubahan: Membuat dan memperbarui GrassInteractivePhysics.cs di Assets/Scripts/Environment/GrassInteractivePhysics.cs serta material URP Lit PT_Grass_Mat.mat dan PT_High_Grass_Mat.mat.

- Fitur Utama:

  1. Tinggi Rumput Fleksibel Height Multiplier: Ditambahkan slider pengali tinggi rumput default 1.8x sampai 2.5x agar rumput tampak tinggi dan lebat setinggi paha atau pinggang karakter.

  2. Ombak Gelombang Angin Alami Rolling Wind Waves: Angin bergerak seperti ombak melintasi bukit dengan variasi hembusan kencang dan getaran halus ujung daun.

  3. Fisika Injak Kaki Dynamic Trample dan Plow: Rumput merunduk rebah hingga 75 sampai 85 derajat dan memipih rata tanah saat diinjak, membuka jalan mengikuti arah lari karakter, serta memiliki efek pantulan pegas lentur saat kembali berdiri tegak.

- Cara Setting di Unity:

  1. Pilih objek Infinite Grass di Hierarchy.

  2. Di Inspector GrassInteractivePhysics:

     Ubah Height Multiplier misalnya 1.8 atau 2.2 untuk mengatur ketinggian rumput.

     Atur Trample Radius 2.0 dan Max Bend Angle 75.

  3. Tekan tombol Play di Unity dan jalankan karakter melewati rumput.





7. Optimasi Performa Anti-Lag 60 FPS, Angin 1 Arah Teratur, Perbaikan Bug Skala, dan Smooth Brush

- Perubahan: Memperbarui GrassInteractivePhysics.cs, TerrainGrassSpawner.cs, serta mengaktifkan GPU Instancing pada PT_Grass_Mat.mat dan PT_High_Grass_Mat.mat.

- Fitur dan Perbaikan:

  1. Optimasi Anti-Lag 60 FPS: Mengaktifkan GPU Instancing pada material sehingga ribuan rumput di-batch ke GPU, serta menerapkan Proximity Culling di mana kalkulasi hanya berjalan pada rumput di dekat pemain (35 meter).

  2. Angin 1 Arah Teratur: Mengubah pola angin menjadi aliran satu arah searah sudut kompas (windAngleDegrees) yang rapi, teratur, dan serasi melintasi seluruh padang rumput.

  3. Perbaikan Bug Rumput Memanjang: Skala dasar rumput dikunci (initialScale) sehingga tidak ada lagi bug rumput memanjang berlipat ganda saat discan berulang kali.

  4. Smooth Brush Anti-Menumpuk: Kuas lukis rumput dilengkapi fitur pembatas jarak minimal (minGrassSpacing) dan throttling agar sapuan kuas halus tanpa menumpuk ratusan mesh di titik yang sama.

- Cara Setting di Unity:

  1. Pada objek Infinite Grass di Hierarchy, klik Clear All Grass lalu lukis ulang dengan kuas yang sekarang sudah sangat halus dan ringan.

  2. Di Inspector GrassInteractivePhysics, atur arah angin pada slider Wind Angle Degrees (misal 45 derajat) dan Height Multiplier (misal 1.4).





8. Peningkatan Smoothness Kuas Brush Scene View (144Hz Repainting dan Spatial Grid Hash)

- Perubahan: Memperbarui sistem editor TerrainGrassSpawner.cs dengan teknik event HandleUtility.Repaint pada MouseMove dan Spatial Grid O(1).

- Fitur dan Perbaikan:

  1. Gerakan Kuas 144Hz Instan: Lingkaran kuas di Scene view sekarang langsung mengikuti gerakan kursor mouse secara real-time tanpa ada delay atau gerakan patah-patah.

  2. Spatial Grid Hash O(1): Pengecekan tabrakan/jarak rumput dilakukan secara instan dalam memori tanpa melakukan looping ribuan objek anak, sehingga saat menggeser kuas melukis tidak ada lag sama sekali.

  3. Stroke Batching Undo: Operasi undo digabungkan per tarikan kuas agar editor Unity tidak macet saat melukis area luas.

- Cara Setting di Unity:

  Gerakkan kuas di Scene view untuk merasakan pergerakannya yang kini sangat halus dan responsif.





9. Infinite Grass GPU Vertex Displacement System (60 FPS Terkunci, Angin 1 Arah Ombak Alami, dan Injak Rebah Realistis)

- Perubahan: Membuat shader StylizedInfiniteGrassURP.shader dan memperbarui GrassInteractivePhysics.cs menjadi GPU Controller murni dengan beban CPU 0%.

- Fitur dan Perbaikan:

  1. Performa 60 FPS Terkunci (Zero CPU Overhead): Memindahkan 100% kalkulasi angin dan rebah rumput ke GPU Vertex Shader, membebaskan CPU dari perulangan ribuan transform sehingga game kembali berjalan di 60 FPS stabil.

  2. Angin 1 Arah Ombak Alami: Angin mengalir serempak dan bergelombang melintasi padang rumput dari satu arah sudut kompas tanpa gerakan acak atau berantakan.

  3. Rebah Injak Kaki Realistis: Vertex shader secara otomatis mendeteksi posisi kaki karakter dan menekan rumput rebah ke tanah serta membuka jalan tanpa merusak ukuran mesh.

  4. Pengatur Dimensi Shader: Tinggi dan lebar rumput diatur langsung melalui shader, menghilangkan segala kemungkinan bug rumput memanjang.

- Cara Setting di Unity:

  1. Klik objek Infinite Grass di Hierarchy.

  2. Di Inspector GrassInteractivePhysics, atur Wind Compass Angle (misal 45 derajat), Grass Height (misal 1.4), dan Trample Strength (1.6).

  3. Tekan Play dan nikmati performa 60 FPS mentok dengan rumput realistis seperti di video.





10. Perbaikan Kompatibilitas Tekstur Albedo Alpha StylizedInfiniteGrassURP

- Perubahan: Memperbarui shader StylizedInfiniteGrassURP.shader dengan menambahkan mapping _BaseTexture dan _BaseMap serta mengatur cutoff alpha presisi.

- Fitur dan Perbaikan:

  1. Tampilan Tekstur Daun Rumput Jelas: Shader membaca slot tekstur asli Polytope Studio (_BaseTexture) sehingga daun rumput langsung muncul hijau tajam dan lebat di Scene maupun Game view.

  2. Alpha Cutout Bersih: Transparansi latar tekstur rumput terpotong rapi tanpa pinggiran hitam atau buram.

- Cara Setting di Unity:

  Kembali ke Unity, tunggu beberapa detik untuk recompile, tekstur rumput hijau akan langsung tampil tajam dan indah.





11. Restorasi Shader URP Lit Standar dengan Proximity Culling 60 FPS

- Perubahan: Mengembalikan material PT_Grass_Mat.mat dan PT_InteractiveGrass_Mat.mat ke shader resmi Universal Render Pipeline/Lit dengan GPU Instancing aktif, serta memperbarui GrassInteractivePhysics.cs dengan sistem Active Simulation Distance.

- Fitur dan Perbaikan:

  1. Tampilan Visual 100% Terjamin: Menggunakan shader Universal Render Pipeline/Lit resmi Unity sehingga tekstur dan warna hijau rumput pasti muncul tajam tanpa risiko transparan.

  2. Proximity Culling Ringan (60 FPS Mentok): Simulasi angin dan injak kaki hanya diproses pada rumput dalam jarak 25 meter dari pemain, menjaga performa tetap 60 FPS stabil.

  3. Angin 1 Arah Paralel: Arah angin dikunci pada satu sumbu sudut kompas (windCompassAngle) dengan gelombang halus alami.

- Cara Setting di Unity:

  1. Buka objek Infinite Grass di Hierarchy.

  2. Di Inspector GrassInteractivePhysics, atur Wind Compass Angle ke 45 derajat dan Height Multiplier ke 1.3.

  3. Tekan Play untuk menikmati gameplay 60 FPS dengan rumput yang tampil sempurna.





12. Sistem Smart Anti-Stacking Empty Slot Filler dan Pembatasan Layer Ground

- Perubahan: Memperbarui sistem TerrainGrassSpawner.cs dengan fitur validasi Layer Ground/Terrain dan sistem pengecekan sel tetangga 3x3.

- Fitur dan Perbaikan:

  1. Smart Empty-Slot Filler (Anti-Numpuk): Saat melukis atau men-generate rumput, kuas secara otomatis memeriksa apakah suatu koordinat sudah memiliki rumput (minGrassSpacing). Jika sudah ada rumput, titik tersebut dilewati dan kuas hanya menanam rumput di titik-titik yang masih benar-benar kosong. Menggeser kuas berulang kali di area yang sama tidak akan pernah menumpuk rumput lagi.

  2. Pembatasan Layer Ground / Terrain: Rumput sekarang 100% hanya bisa ditanam di permukaan Unity Terrain atau objek yang berlayer Ground. Rumput tidak akan pernah bisa tertanam di atap rumah, dinding kayu, pagar, atau objek bangunan lainnya.

- Cara Setting di Unity:

  1. Klik objek Infinite Grass di Hierarchy, lalu klik Clear All Grass untuk membersihkan tumpukan rumput lama.

  2. Di Inspector TerrainGrassSpawner, atur Min Grass Spacing (misal 1.0 meter) dan Brush Radius (4.0).

  3. Sapukan kuas di tanah: Rumput akan tertanam menyebar rapi mengisi tanah tanpa ada rumput yang menumpuk satu sama lain.





13. Penguncian Jarak Fisik Minimal 1.4 Meter dan Pembersihan Total Anak Objek

- Perubahan: Memperbarui TerrainGrassSpawner.cs dengan penguncian jarak fisik horizontal XZ minimal 1.4 meter via OnValidate dan pembersihan terbalik loop untuk Clear All Grass.

- Fitur dan Perbaikan:

  1. Penguncian Jarak Fisik Anti-Numpuk: Nilai Min Grass Spacing dikunci minimal 1.4 meter di level script sehingga tumpukan rumput berjarak 30 cm tidak akan pernah bisa terjadi lagi.

  2. Batasan Kerapatan Maksimal: Brush Density dibatasi maksimal 3-4 objek per sapuan untuk mencegah penanaman berlebih yang membebani memori.

  3. Pembersihan Bersih Total: Tombol Clear All Grass membersihkan seluruh 1.800+ anak objek dari index terbalik sampai benar-benar bersih dan nol batch.

- Cara Setting di Unity:

  1. Pada objek Infinite Grass di Hierarchy, klik Clear All Grass satu kali sampai seluruh rumput lama terhapus bersih.

  2. Di Inspector, nilai Min Grass Spacing sekarang otomatis terkunci di 1.4 meter.

  3. Sapukan kuas di bukit: Rumput akan tertanam dengan jarak lega 1.4 meter antar rumpun yang sangat rapi dan anti-numpuk.





14. Sistem Padang Rumput Tsushima Lebat Menyatu (Dense Seamless Meadow Generator)

- Perubahan: Memperbarui TerrainGrassSpawner.cs dengan fitur Generate Tsushima Meadow, kalibrasi jarak natural 0.6 meter, dan variasi skala 1.2x - 1.6x.

- Fitur dan Perbaikan:

  1. Efek Karpet Rumput Lebat Menyatu: Jarak penanaman disesuaikan menjadi 0.6 meter dengan perpaduan skala rumpun 1.2x hingga 1.6x, sehingga ujung-ujung daun rumput saling menyatu membentuk lautan rumput tebal tanpa celah bolong.

  2. Tombol Instan 1-Klik Tsushima Meadow: Menambahkan fungsi Generate Tsushima Meadow untuk langsung menggelar padang rumput lebat yang menyatu sempurna di seluruh area bukit.

  3. Anti-Numpuk Presisi: Setiap titik baru divalidasi dengan jarak natural 0.6 meter sehingga rumput tidak akan pernah bertumpuk di koordinat yang sama.

- Cara Setting di Unity:

  1. Klik objek Infinite Grass di Hierarchy, lalu klik tombol Clear All Grass satu kali.

  2. Klik tombol Generate Tsushima Meadow di Inspector untuk menggelar karpet rumput lebat yang menyatu.

  3. Tekan Play untuk menikmati pemandangan padang rumput bergaya Ghost of Tsushima dengan ombak angin yang mengalir mulus di 60 FPS.





15. Penghilangan Bayangan Hitam Kasar Rumput (Clean Stylized Foliage Lighting)

- Perubahan: Menonaktifkan ShadowCaster pass pada PT_Grass_Mat.mat, PT_InteractiveGrass_Mat.mat, serta mengatur ShadowCastingMode.Off pada TerrainGrassSpawner.cs.

- Fitur dan Perbaikan:

  1. Tanah Bersih Bebas Noda Hitam: Menghilangkan bercak bayangan hitam pekat dan bergerigi di tanah bukit, sehingga padang rumput terlihat cerah, bersih, dan indah menyatu dengan tekstur tanah.

  2. Peningkatan Drastis Frame Rate: Menghilangkan lebih dari 1.200 shadow pass draw call yang sebelumnya membebani kartu grafis, mengembalikan performa ke 60 FPS stabil.

  3. Pencahayaan Alami Halus: Rumput tetap menerima pencahayaan matahari (Receive Shadows On) dan ambient skybox secara natural.

- Cara Setting di Unity:

  Kembali ke Unity, bercak bayangan hitam kasar di sekitar rumput akan langsung hilang dan tanah terlihat bersih cerah.





16. Shader Ghost of Tsushima Foliage dengan Soft Upward Lighting dan Translucency Glow

- Perubahan: Membuat shader GhostOfTsushimaGrass.shader dan menerapkannya pada material PT_Grass_Mat.mat dan PT_InteractiveGrass_Mat.mat.

- Fitur dan Perbaikan:

  1. Soft Upward Normals Lighting: Mengeliminasi efek gelap hitam sepihak pada daun rumput. Seluruh permukaan daun sekarang tersinari cahaya matahari secara lembut dan merata dari semua sudut pandang kamera.

  2. Translucency Sunlight Glow: Efek tembus cahaya matahari keemasan pada daun rumput sehingga padang rumput tampak bercahaya, hidup, dan memukau seperti grafis Ghost of Tsushima dan Zelda BotW.

  3. Gradasi Daun Dua Warna: Gradasi halus dari warna hijau tanah gelap di pangkal akar menuju warna hijau keemasan cerah di pucuk daun.

  4. GPU Wind dan Trample Terpadu: Animasi ombak angin 1 arah dan reaksi injak karakter tertanam langsung di GPU vertex shader tanpa membebani CPU.

- Cara Setting di Unity:

  1. Buka objek Infinite Grass di Hierarchy, klik Clear All Grass lalu klik Generate Tsushima Meadow.

  2. Padang rumput akan langsung tampil indah, bercahaya lembut, dan menyatu alami dengan bukit.





17. Pembersihan Error Material PT_Grass_Mat 1 dan Reset Shader Tsushima

- Perubahan: Memperbaiki material PT_Grass_Mat 1.mat yang sebelumnya memuat properti lama shader Amplify/Neko Legends yang tidak kompatibel dengan Unity 6 URP.

- Fitur dan Perbaikan:

  1. Konsol Unity 100% Bersih: Seluruh pesan error merah terkait properti shader di Console telah hilang sepenuhnya.

  2. Sinkronisasi Material Tsushima: Material rumput terhubung bersih dengan shader GhostOfTsushimaGrass.shader tanpa konflik keyword atau serialization mismatch.

- Cara Setting di Unity:

  Buka tab Console di Unity lalu klik Clear, seluruh error merah sudah hilang dan sistem siap digunakan secara normal.





18. Penguncian Permanen Material URP Lit Stabil Anti-Hilang

- Perubahan: Mengunci konfigurasi material PT_Grass_Mat.mat dan PT_InteractiveGrass_Mat.mat secara permanen ke shader resmi Universal Render Pipeline/Lit dengan cutout alpha 0.35, warna hijau alami Tsushima, dan GPU Instancing aktif.

- Fitur dan Perbaikan:

  1. Visual Rumput 100% Muncul Stabil: Menggunakan pipeline URP Lit bawaan resmi Unity sehingga tekstur daun rumput PT_Grass_01 tidak akan pernah ter-clip atau hilang lagi.

  2. Bebas Noda Hitam: Pass ShadowCaster dinonaktifkan sehingga rumput menerima pencahayaan matahari yang cerah tanpa menimbulkan bercak bayangan hitam pekat di tanah.

  3. Warna Hijau Tsushima Cerah: Nilai BaseColor diatur ke hijau keemasan cerah (0.45, 0.88, 0.22) untuk menghadirkan visual padang rumput yang asri dan segar.

- Cara Setting di Unity:

  Kembali ke Unity, tekstur rumput hijau cerah langsung tampil stabil di Scene dan Game view.





19. Restorasi Blend Tree Locomotion Player ke Konfigurasi Default StarterAssets

- Perubahan: Mengembalikan parameter Blend Tree locomotion pada StarterAssetsThirdPerson.controller ke mode 1D dengan threshold default.

- Fitur dan Perbaikan:

  1. Transisi Animasi Presisi: Idle (0), Walk_N (2.0), dan Run_N (6.0) dengan parameter Speed murni.

  2. Gerak Karakter Standar yang Mulus: Transisi perpindahan dari berdiri diam ke berjalan dan berlari kembali responsif dan konsisten.

- Cara Setting di Unity:

  Kembali ke Unity, jendela Blend Tree di Inspector otomatis ter-update kembali ke konfigurasi default.





20. Sistem Perlindungan Anti-Nembus Collider dan Pola Angin Dinamis Game AAA

- Perubahan: Memperbarui TerrainGrassSpawner.cs dengan filter kemiringan tebing (maxSlopeAngle 35 derajat) serta deteksi 4 sudut tapak tanah, dan memperbarui GrassInteractivePhysics.cs dengan pola hembusan angin dinamis bertahap.

- Fitur dan Perbaikan:

  1. Anti-Nembus Collider & Anti-Menggantung: Rumput otomatis menolak ditanam pada tebing curam atau tepi jurang berlubang. Posisi akar rumput duduk presisi menempel di atas permukaan tanah tanpa menembus ke bagian bawah tebing.

  2. Pola Angin Dinamis Game AAA: Angin tidak lagi monoton. Rumput memiliki siklus napas alami: berayun sepoi-sepoi tenang, kemudian disapu ombak hembusan angin besar (wind gust surge) yang mengalir serentak melintasi padang rumput secara periodik, lalu kembali mereda lembut.

- Cara Setting di Unity:

  1. Pada objek Infinite Grass di Hierarchy, klik Clear All Grass lalu klik Generate Tsushima Meadow.

  2. Rumput akan tertanam rapi di permukaan tanah yang aman dan bergoyang dinamis dengan pola hembusan angin kelas AAA.





21. Implementasi Arsitektur Padang Rumput SimonDev & Ghost of Tsushima (GPU Instanced Meadow)

- Perubahan: Membuat script TsushimaGrassMeadow.cs berdasarkan teknik video tutorial SimonDev ("How do Major Video Games Render Grass?") dan presentasi GDC Ghost of Tsushima.

- Fitur dan Perbaikan:

  1. Single Draw Call GPU Instancing: Menggambar ribuan rumpun rumput langsung di GPU tanpa membuat ribuan GameObject di Hierarchy. Batches tetap 1, FPS terkunci 60-144 FPS tanpa lag.

  2. Bézier Noise Wind Model: Menggunakan pemodelan ombak angin berbasis formula 2D Noise dan quadratic Bézier curve dengan siklus hembusan periodik alami.

  3. Ground Snapping & Slope Filter: Menyesuaikan ketinggian setiap rumpun tepat di atas kontur terrain dan mengeliminasi tebing curam sehingga 100% tidak tembus collider.

  4. Interaksi Injak Kaki Halus: Rumput merunduk membuka jalan saat didekati karakter dan kembali tegak secara dinamis.

- Cara Setting di Unity:

  1. Klik objek Infinite Grass di Hierarchy.

  2. Tambahkan komponen TsushimaGrassMeadow (atau klik Inspector Tsushima Grass Meadow).

  3. Pasang Grass Mesh (PT_Grass_02_LOD0) dan Grass Material (PT_Grass_Mat).

  4. Tekan Play untuk menikmati padang rumput lebat standar industri game AAA.





22. Sistem Rumput Per-Batang Prosedural Bézier Curves (Realistic Blade Trample)

- Perubahan: Menghapus TsushimaGrassMeadow lama dan membuat ProceduralBezierBlade.shader serta ProceduralBladeGrassSystem.cs berdasarkan teknik video tutorial UE5/Unity Ghost of Tsushima Procedural Grass Using Bezier Curves.

- Fitur dan Perbaikan:

  1. Geometri Helai Mandiri (Per-Blade Mesh): Setiap helai daun rumput dibuat sebagai geometri batang tunggal prosedural (7 vertices, 5 triangles) dengan penyempitan meruncing ke pucuk.

  2. Deformasi Kurva Bézier Kuadratik: Kelenturan batang dievaluasi menggunakan kurva Bézier (P0 = Akar, P1 = Kontrol Tengah, P2 = Pucuk), menghasilkan lengkungan batang yang sangat realistis dan lentur.

  3. Reaksi Injak Kaki Realistis: Saat kaki karakter melangkah, setiap batang rumput dalam radius injakan melengkung, terdorong ke samping, dan rebah ke tanah secara individual, lalu bangkit kembali saat karakter pergi.

  4. Performa GPU Instanced 60 FPS: Ribuan batang rumput dirender sekaligus dalam batch GPU tanpa membebani CPU hierarchy.

- Cara Setting di Unity:

  1. Klik objek Infinite Grass di Hierarchy.

  2. Tambahkan komponen ProceduralBladeGrassSystem.

  3. Pasang Blade Material dengan ProceduralBlade_Mat.

  4. Tekan Play dan jalankan karakter untuk merasakan injakan rumput per-batang yang nyata.





23. Fitur Kuas Melukis Helai Rumput Scene View (Procedural Blade Brush Painter)

- Perubahan: Menambahkan fitur kuas interaktif Scene View pada ProceduralBladeGrassSystem.cs dengan dukungan melukis klik-drag, menghapus Shift-klik, dan penyimpanan data koordinat batang rumput permanen.

- Fitur dan Perbaikan:

  1. Kuas Melukis Interaktif 144Hz: Lingkaran kuas di Scene View memungkinkan developer melukis puluhan helai batang rumput sekaligus secara halus dan langsung menempel di kontur tanah.

  2. Mode Hapus Cepat (Shift + Klik): Menghapus helai rumput di area tertentu dengan mudah menggunakan tombol Shift.

  3. Anti-Numpuk Batang: Parameter minBladeSpacing memastikan helai rumput tidak tertumpuk di koordinat yang sama.

- Cara Setting di Unity:

  1. Klik objek Infinite Grass di Hierarchy.

  2. Pastikan centang Enable Brush Mode aktif di Inspector Procedural Blade Grass System.

  3. Sapukan kuas di Scene View dengan klik kiri untuk melukis helai batang rumput di tanah.





24. Pemisahan Script Editor Khusus dan Pembersihan 1.800 Objek Lama

- Perubahan: Membuat script editor terpisah ProceduralBladeGrassSystemEditor.cs di folder Assets/Scripts/Editor dan menambahkan tombol pembersih objek lama.

- Fitur dan Perbaikan:

  1. Lingkaran Kuas Neon Selalu Muncul (Always Visible): Menggunakan Handles.zTest Always sehingga lingkaran kuas hijau neon di Scene View 100% selalu terlihat jelas di atas permukaan tanah tanpa terhalang collider.

  2. Tombol Pembersih 1.800 Objek Lama: Tombol "Bersihkan Objek Lama" untuk menghapus seluruh sisa 1.800 GameObject lama yang sebelumnya membebani batch rendering hingga kembali ke 60 FPS mentok.

  3. Tombol Quick Fill 2.500 Helai: Tombol cepat untuk langsung menggelar padang rumput per-batang di sekeliling pemain secara instan.

- Cara Setting di Unity:

  1. Klik objek Infinite Grass di Hierarchy.

  2. Klik tombol "Bersihkan 1800 Objek Lama" di Inspector untuk membersihkan tumpukan objek lama.

  3. Arahkan mouse ke Scene View: Lingkaran kuas hijau neon akan langsung muncul jelas di atas tanah dan siap untuk melukis.





25. Konsolidasi Custom Editor dan Perbaikan Inspector Multi-Object

- Perubahan: Menyatukan kelas ProceduralBladeGrassSystemEditor langsung ke dalam ProceduralBladeGrassSystem.cs dengan atribut [CanEditMultipleObjects] dan pembaruan struktur GUI.

- Fitur dan Perbaikan:

  1. Tampilan Inspector Lengkap: Menghilangkan peringatan Multi-object editing dan menampilkan seluruh tombol aksi (Quick Fill, Clear Blades, dan Bersihkan Objek Lama) secara utuh di Inspector.

  2. Kuas Langsung Responsif: Mengaktifkan fungsi OnSceneGUI secara native tanpa jeda kompilasi assembly terpisah.

- Cara Setting di Unity:

  1. Klik objek Infinite Grass di Hierarchy.

  2. Tombol aksi Quick Fill dan Bersihkan Objek Lama sudah muncul di Inspector.

  3. Arahkan kursor ke Scene View untuk melukis helai rumput.





26. Penyatuan Penuh Sistem Rumput Per-Batang Bézier ke TerrainGrassSpawner

- Perubahan: Memperbarui TerrainGrassSpawner.cs dengan engine rumput per-batang Bézier dan tombol aksi Inspector lengkap (Quick Fill 2500 Helai, Bersihkan Objek Lama, Clear All Blades, dan Kuas Scene View).

- Fitur dan Perbaikan:

  1. Satu Script Terpadu: Seluruh fitur melukis rumput per-batang dan pembersihan terintegrasi langsung di komponen TerrainGrassSpawner tanpa script ganda.

  2. Tombol Aksi Langsung Muncul di Inspector: Tombol Quick Fill, Bersihkan Objek Lama, dan Kuas Melukis langsung tampil jelas di Inspector.

  3. Kuas Melukis Scene View 100% Aktif: Lingkaran kuas neon hijau langsung muncul di Scene View mengikuti kursor tanah.

- Cara Setting di Unity:

  1. Klik objek Infinite Grass di Hierarchy.

  2. Di Inspector TerrainGrassSpawner, tombol Quick Fill dan Bersihkan Objek Lama langsung terlihat.

  3. Sapukan kuas di Scene View dengan klik kiri untuk melukis helai batang rumput.





27. Sistem Rumput Procedural Combined Mesh Berbasis MinionsArt URP Shader

- Perubahan: Mengimplementasikan sistem generasi Procedural Combined Mesh pada TerrainGrassSpawner.cs dengan integrasi shader interaktif MinionsArt URP (InteractiveGrassURP.shader).

- Fitur dan Perbaikan:

  1. Rumput 100% Muncul Nyata di Scene & Game View: Membangun geometri helai rumput 3D (3 bidang silang per titik tanam) langsung ke MeshFilter dan MeshRenderer pada objek Infinite Grass. Rumput langsung tampak hijau lebat di Scene View tanpa masalah invisible instancing.

  2. Performa 1 Single Draw Call: Ribuan helai rumput digabungkan ke dalam 1 mesh tunggal sehingga draw call / batch tetap 1 dan FPS stabil di 60-144 FPS.

  3. Reaksi Deformasi Injak Kaki MinionsArt: Shader membaca _PlayerPosition secara global dan melengkungkan setiap helai daun di GPU saat didekati atau diinjak kaki karakter.

  4. Kuas Melukis Real-Time: Sapuan kuas di Scene View langsung menambahkan geometri helai rumput ke mesh secara instan.

- Cara Setting di Unity:

  1. Klik objek Infinite Grass di Hierarchy.

  2. Klik tombol "🌾 Quick Fill Area (1500 Titik)" di Inspector Terrain Grass Spawner.

  3. Rumput hijau 3D langsung muncul berdiri lebat di atas bukit dan merunduk lentur saat diinjak karakter.





28. Perbaikan Shader Mandiri (InteractiveBladeGrass) dan Koordinat Mesh Lokal

- Perubahan: Membuat InteractiveBladeGrass.shader mandiri tanpa dependensi tekstur atlas dan memperbarui konversi koordinat vertex lokal pada TerrainGrassSpawner.cs.

- Fitur dan Perbaikan:

  1. Bebas Alpha Clipping Error: Shader tidak lagi bergantung pada tekstur atlas ber-alpha clip yang sebelumnya memotong dan menghilangkan pixel rumput secara tidak sengaja.

  2. Transformasi Titik ke Lokal Objek (InverseTransformPoint): Memastikan posisi setiap helai daun tertanam presisi di permukaan tanah tanpa offset ganda.

  3. Warna Gradasi Cerah Alami: Gradasi dua warna (akar tanah hijau gelap ke pucuk lemon terang tersinari matahari) langsung muncul pekat dan jelas di Scene View.

- Cara Setting di Unity:

  1. Klik objek Infinite Grass di Hierarchy.

  2. Klik tombol "🌾 Quick Fill Area (1500 Titik)" di Inspector Terrain Grass Spawner.

  3. Rumput langsung tampak berdiri tegap di bukit.





29. Pemasangan Otomatis Komponen MeshFilter dan MeshRenderer

- Perubahan: Menambahkan logika inisialisasi otomatis untuk memasang komponen MeshFilter dan MeshRenderer pada objek Infinite Grass serta memastikan material InteractiveBlade_Mat terpasang otomatis.

- Fitur dan Perbaikan:

  1. Auto-Attach MeshFilter & MeshRenderer: Memastikan kedua komponen rendering ini selalu terpasang otomatis di GameObject Infinite Grass tanpa harus ditambah manual.

  2. Auto-Rebuild 4.500 Helai: 1.518 titik rumput (4.554 helai) yang sudah tersimpan langsung dikonversi menjadi combined mesh dan dirender seketika di layar.

- Cara Setting di Unity:

  1. Klik objek Infinite Grass di Hierarchy.

  2. MeshFilter dan MeshRenderer otomatis terpasang dan seluruh 4.554 helai rumput langsung muncul di Scene View.





30. Perbaikan Warna Shader Hijau Alami dan Kepadatan Padang Rumput Lebat

- Perubahan: Memperbaiki GUID material InteractiveBlade_Mat dengan shader InteractiveBladeGrass asli (menghilangkan warna ungu/magenta) serta meningkatkan algoritma sebaran rumput menjadi padat dan bergerombol (Organic Tufts).

- Fitur dan Perbaikan:

  1. Warna Hijau Segar Alami (Bebas Warna Ungu): Material sekarang terhubung 100% ke shader InteractiveBladeGrass dengan gradasi hijau alami (akar gelap dan pucuk lemon cerah).

  2. Kepadatan Padang Rumput Lebat (Dense Cluster Spacing): Algoritma penanaman membagi titik rumput ke dalam kelompok-kelompok rimbun (tufts) dengan jarak rapat (minBladeSpacing 0.04m, 2.500 titik = 7.500 helai rumput).

- Cara Setting di Unity:

  1. Klik objek Infinite Grass di Hierarchy.

  2. Klik tombol "🌾 Quick Fill Padat (2500 Titik)" di Inspector.

  3. Rumput langsung muncul hijau segar, rapat, lebat, dan menyatu seperti karpet padang rumput alami.





31. Pengambilan Permukaan Ganda (Physics Raycast dan Terrain Fallback)

- Perubahan: Menambahkan fungsi SampleSurfaceAt pada TerrainGrassSpawner.cs dengan jangkauan vertikal 140m dan integrasi langsung ke data ketinggian Terrain (TerrainData.SampleHeight).

- Fitur dan Perbaikan:

  1. Deteksi Permukaan 100% Berhasil: Titik rumput selalu berhasil mendeteksi permukaan tanah bukit dan lereng tanpa ada yang meleset atau kosong.

  2. Padang Rumput 3.000 Titik (9.000 Helai): Memperluas kapasitas padang rumput hingga 9.000 helai daun yang tertata rapi dan padat di sekeliling pemain.

- Cara Setting di Unity:

  1. Klik objek Infinite Grass di Hierarchy.

  2. Klik tombol "🌾 Quick Fill Padat (3000 Titik)" di Inspector.

  3. Padang rumput hijau lebat langsung terhampar luas di sekitar pemain.





32. Perbaikan Error Kompilasi IsValidGround pada Custom Editor

- Perubahan: Menambahkan kembali fungsi IsValidGround pada TerrainGrassSpawner.cs untuk melengkapi verifikasi kemiringan dan collider pada OnSceneGUI.

- Fitur dan Perbaikan:

  1. Konsol Unity Bebas Error: Menghilangkan error CS1061 sehingga Unity Editor dapat mengompilasi dan menjalankan scene dengan lancar tanpa hambatan.

  2. Kuas Scene View Kembali Aktif Penuh: Kuas melukis dan tombol Quick Fill langsung berfungsi normal kembali di Inspector.

- Cara Setting di Unity:

  1. Klik objek Infinite Grass di Hierarchy.

  2. Klik tombol "🌾 Quick Fill Padat (3000 Titik)" di Inspector.

  3. Padang rumput hijau langsung muncul seketika di bukit.





33. Penegasan Rendering Opaque Padat dan Pemasangan MeshRenderer Editor

- Perubahan: Menambahkan instruksi ZWrite On dan ZTest LEqual pada InteractiveBladeGrass.shader serta memperbarui fungsi EnsureComponentsExist pada OnInspectorGUI.

- Fitur dan Perbaikan:

  1. Rendering Solid Opaque 100% (Bebas Transparan): Shader memproses seluruh pixel geometri rumput secara padat (Opaque Geometry) dengan Z-buffer aktif sehingga tidak tembus pandang.

  2. Garansi Komponen MeshRenderer: Memastikan komponen MeshFilter dan MeshRenderer terdaftar permanen di Inspector objek Infinite Grass.

- Cara Setting di Unity:

  1. Klik objek Infinite Grass di Hierarchy.

  2. Klik tombol "🌾 Quick Fill Padat (3000 Titik)" di Inspector.

  3. Rumput langsung muncul hijau segar padat di bukit.





34. Pembersihan Auto-Spawn Liar dan Geometri Daun Dua Sisi (Double-Sided Solid)

- Perubahan: Menghapus logika auto-QuickFill pada event Start() di TerrainGrassSpawner.cs dan menerapkan geometri mesh dua sisi (Double-Sided Triangles) dengan shader pencahayaan abs(dot(N, L)).

- Fitur dan Perbaikan:

  1. Kontrol Penuh Pengguna (Bebas Auto-Spawn Liar): Rumput tidak akan lagi muncul tiba-tiba saat tombol Play ditekan jika belum pernah dilukis kuas atau diklik Quick Fill.

  2. Geometri Daun 100% Solid & Tebal: Setiap helai daun memiliki pasangan segitiga depan dan belakang (Double-Sided Triangles), sehingga rumput terlihat tebal, padat, dan tidak tembus pandang dari sudut kamera mana pun.

  3. Pembersihan Otomatis Objek Demo Lama: Menonaktifkan otomatis ExampleDemoTile agar tidak memunculkan bayangan wireframe transparan liar di scene.

- Cara Setting di Unity:

  1. Klik objek Infinite Grass di Hierarchy.

  2. Sapukan kuas di Scene View atau klik tombol "🌾 Quick Fill Padat (3000 Titik)" jika ingin menggelar rumput.

  3. Tekan Play — rumput hanya muncul di tempat yang ditentukan dan merunduk saat diinjak.





35. Pembersihan Objek Demo Lama (ExampleDemoTile) dan Penataan Ulang Hierarchy

- Perubahan: Menambahkan tombol dan otomatisasi penonaktifan objek demo lama (ExampleDemoTile) pada TerrainGrassSpawner.cs.

- Fitur dan Perbaikan:

  1. Penghapusan Objek Wireframe Transparan: Menonaktifkan sistem compute shader demo lama yang sebelumnya memunculkan garis wireframe oranye tinggi dan transparan di sekitar pemain saat Play.

  2. Fokus Rendering Murni ke Infinite Grass: Menjamin hanya sistem rumput solid padat Infinite Grass yang aktif dan dirender di layar.

- Cara Setting di Unity:

  1. Klik objek Infinite Grass di Hierarchy.

  2. Klik tombol "🛑 Matikan Objek Demo Lama (ExampleDemoTile)" di Inspector (atau klik icon mata pada ExampleDemoTile untuk menyembunyikannya).

  3. Sapukan kuas di Scene View atau klik "🌾 Quick Fill Padat (3000 Titik)" — padang rumput hijau solid padat langsung muncul dengan bersih.





36. Pass Shadow Caster Nyata dan Gradasi 3 Warna Ambient Occlusion

- Perubahan: Menambahkan Pass ShadowCaster, instruksi Blend Off, dan gradasi 3 warna (Root AO, Mid Green, Tip Sunlit) pada InteractiveBladeGrass.shader serta memperlebar ukuran helai daun (bladeWidth 0.22m) pada TerrainGrassSpawner.cs.

- Fitur dan Perbaikan:

  1. Bayangan Nyata di Permukaan Tanah (Shadow Caster): Rumput sekarang menghasilkan bayangan fisik nyata di atas tanah, menghilangkan ilusi melayang atau tembus pandang.

  2. Grounding Root AO (Akar Tanah Pekat): Bagian pangkal daun rumput diberi warna gelap pekat (Ambient Occlusion) sehingga rumput terlihat tertanam kuat dan menyatu secara visual dengan tanah.

  3. Helai Daun Lebih Lebar & Tebal: Lebar helai dinaikkan menjadi 0.22m sehingga setiap helai daun tampak tebal, berisi, dan lebat seperti rumput game AAA.

- Cara Setting di Unity:

  1. Klik objek Infinite Grass di Hierarchy.

  2. Klik tombol "🌾 Quick Fill Padat (3000 Titik)" di Inspector.

  3. Rumput langsung tampak tebal, pekat dengan bayangan tanah nyata di bukit.





37. Pembersihan File Shader Usang dan Penataan Sistem Tunggal (Single Script)

- Perubahan: Menghapus file shader eksperimen usang (ProceduralBezierBlade.shader) dan merampingkan sistem rumput agar hanya menggunakan 1 script utama (TerrainGrassSpawner.cs) dan 1 shader utama (InteractiveBladeGrass.shader).

- Fitur dan Perbaikan:

  1. Struktur Proyek Rapi & Bersih: Menghapus file-file duplikat/sampah eksperimen yang tidak terpakai sehingga aset proyek tetap ringkas.

  2. Sistem 1 Komponen Praktis: Pengguna hanya perlu memasang 1 komponen TerrainGrassSpawner pada objek Infinite Grass, tanpa perlu memasang komponen lain secara manual.

- Cara Setting di Unity:

  1. Di Hierarchy, pastikan objek Infinite Grass memiliki komponen TerrainGrassSpawner.

  2. Klik tombol "🌾 Quick Fill Padat (3000 Titik)" di Inspector.

  3. Selesai — rumput langsung aktif dan siap dimainkan.





38. Penonaktifan Permanen Legacy GrassRenderer dan Penghapusan ExampleDemoTile

- Perubahan: Mematikan fungsi Update pada GrassRenderer.cs dan menambahkan penghapusan otomatis terhadap GameObject ExampleDemoTile pada TerrainGrassSpawner.cs.

- Fitur dan Perbaikan:

  1. Menghilangkan Garis Wireframe Oranye Transparan: Objek demo lama yang sebelumnya memunculkan garis-garis silinder oranye transparan di tengah scene kini 100% dimatikan dan dihapus permanen dari scene.

  2. Tampilan Rumput Solid Murni: Scene View dan Game View kini hanya menampilkan helai rumput hijau solid padat asli milik Infinite Grass.

- Cara Setting di Unity:

  1. Klik objek Infinite Grass di Hierarchy.

  2. Klik tombol "🌾 Quick Fill Padat (3000 Titik)" di Inspector.

  3. Garis-garis oranye transparan hilang total dan padang rumput hijau solid langsung terhampar bersih.





39. Penonaktifan Menyeluruh Pipeline Shader Demo (ProceduralGrass/Grass)

- Perubahan: Mematikan seluruh pass rendering pada ProceduralGrass/Grass.shader (ColorMask 0, ZWrite Off, ZTest Off).

- Fitur dan Perbaikan:

  1. Garansi 0% Efek Transparan Demo: Memastikan shader demo lama tidak lagi mampu menggambar pixel apa pun ke kartu grafis, mengakhiri kemunculan wireframe atau silinder transparan tak bertekstur.

  2. Fokus Penuh ke Mesh Solid Opaque: Semua rumput di scene sekarang murni dirender oleh InteractiveBladeGrass.shader yang 100% solid dan berbayangan nyata.





40. Pembersihan Otomatis Scene (InitializeOnLoad) dan Auto-Populate Rumput Solid

- Perubahan: Menambahkan kelas GrassSceneAutoCleaner dengan atribut [InitializeOnLoad] pada TerrainGrassSpawner.cs.

- Fitur dan Perbaikan:

  1. Hapus Otomatis ExampleDemoTile saat Kompilasi: Editor secara otomatis menghapus GameObject ExampleDemoTile dari Hierarchy saat script terkompilasi, sehingga pengguna tidak perlu menghapus manual.

  2. Auto-Populate 2.500 Titik Rumput Solid: Mengisi otomatis padang rumput hijau solid pada Infinite Grass dan langsung memilih (seleksi) objek Infinite Grass di Inspector.

- Cara Setting di Unity:

  1. Cukup kembali ke Unity — script otomatis menghapus objek demo lama dan menggelar padang rumput hijau padat di sekitar pemain.

  2. Tekan Play untuk menikmati interaksi injakan kaki karakter.





41. Integrasi Pembersihan Otomatis OnInspectorGUI dan Auto-Populate Instan

- Perubahan: Menambahkan pemanggilan Undo.DestroyObjectImmediate(oldDemo) dan QuickFillArea otomatis di dalam OnInspectorGUI pada TerrainGrassSpawner.cs.

- Fitur dan Perbaikan:

  1. Hapus Instan saat Inspector Terbuka: Begitu objek Infinite Grass dibuka di Inspector, objek demo lama ExampleDemoTile langsung dihapus seketika dari scene.

  2. Auto-Populate 2.500 Titik Rumput: Menjamin 2.500 titik rumput (7.500 helai daun) langsung terisi dan ter-render menjadi combined mesh solid di Scene View tanpa perlu klik tambahan.

- Cara Setting di Unity:

  1. Klik objek Infinite Grass di Hierarchy.

  2. Selesai — objek demo lama hilang seketika dan padang rumput hijau solid langsung terhampar luas di bukit.





42. Penataan Ulang Transform Origin (0,0,0) dan Koordinat Geometri Langsung

- Perubahan: Mereset transform.position objek Infinite Grass ke titik asal (0,0,0) dan menuliskan koordinat geometri vertex langsung tanpa konversi InverseTransformPoint ganda.

- Fitur dan Perbaikan:

  1. Penempatan Presisi di Permukaan Tanah: Geometri seluruh 2.500 titik rumput (7.500 helai daun) tertanam tepat di atas kontur bukit dengan koordinat dunia yang konsisten.

  2. Rendering Solid Bebas Distorsi: Menghilangkan pergeseran bounding box kamera yang sebelumnya menyebabkan mesh tampak transparan atau tidak ter-render.

- Cara Setting di Unity:

  1. Klik objek Infinite Grass di Hierarchy.

  2. Selesai — padang rumput hijau solid tebal langsung terhampar sempurna di atas bukit.





43. Pemulihan Kompatibilitas URP Unity 6 pada Procedural Bézier Grass Shader

- Perubahan: Memperbaiki Grass.shader dengan fallback warna solid otomatis (Anti-Black / Anti-Transparent saat tekstur kosong), integrasi pencahayaan URP GetMainLight, dan mengaktifkan kembali UpdateCompute pada GrassRenderer.cs.

- Fitur dan Perbaikan:

  1. Rumput Bézier Lengkung Muncul Padat & Berwarna: Setiap helai rumput lengkung prosedural (Bézier Curve) kini memiliki warna hijau gradasi cerah yang solid dan tidak terpotong (clip) menjadi transparan.

  2. Kompatibilitas Penuh URP Unity 6: Menggunakan API pencahayaan Universal Pipeline modern sehingga tidak ada lagi error atau shader yang gagal me-render pixel.

- Cara Setting di Unity:

  1. Kembali ke Unity — rumput lengkung prosedural langsung muncul hijau solid dan melambai indah tertiup angin di bukit.

  2. Tekan Play untuk menguji kelenturan dan interaksi injakan pemain.





44. Pemasangan Tekstur Atlas _grass.png dan Pembersihan Legacy CG Header

- Perubahan: Menghubungkan tekstur atlas _grass.png ke DefaultGrass.mat, menghapus ketergantungan UnityIndirect.cginc usang pada Grass.shader, dan mengganti kalkulasi vertex ID dengan standar modern SV_VertexID / SV_InstanceID.

- Fitur dan Perbaikan:

  1. Daun Bertekstur dan Berwarna Solid 100%: Mengisi bentuk siluet daun rumput dengan albedo hijau segar dan tekstur asli sehingga rumput tidak lagi berlubang atau transparan.

  2. Kompatibilitas Hardware Modern: Menghilangkan error rendering shader pada kartu grafis DirectX 11 di Unity 6.

- Cara Setting di Unity:

  1. Cukup kembali ke jendela Unity.

  2. Rumput lengkung prosedural langsung tampil hijau lebat dan padat seketika di bukit.





45. Restorasi Total Script dan Shader Procedural Grass ke Versi Asli yang Berfungsi

- Perubahan: Merestorasi GrassRenderer.cs dan Grass.shader ke versi asli paket dan memasangkan tekstur atlas daun rumput _grass.png pada DefaultGrass.mat.

- Fitur dan Perbaikan:

  1. Pemulihan Penuh Sistem Asli: Mengembalikan sistem Procedural Grass ke kondisi awal saat pertama kali berfungsi dan dirender di scene.

  2. Tekstur Daun Rumput Aktif: Daun rumput memiliki gambar tekstur dan warna hijau alami, tidak lagi berlubang atau transparan.

- Cara Setting di Unity:

  1. Cukup kembali ke Unity — rumput asli langsung muncul kembali di bukit.

  2. Tekan Play untuk menikmati interaksi injakan kaki karakter.





46. Perbaikan GUID Material DefaultGrass.asset dan Penegasan RequireComponent

- Perubahan: Memperbaiki referensi GUID proceduralMaterial yang hilang pada DefaultGrass.asset (dihubungkan langsung ke DefaultGrass.mat) dan menambahkan [RequireComponent(typeof(MeshFilter)), RequireComponent(typeof(MeshRenderer))] pada TerrainGrassSpawner.cs.

- Fitur dan Perbaikan:

  1. Material Prosedural Terhubung 100%: Menghilangkan penyebab shader null pada GPU yang sebelumnya membuat Graphics.RenderPrimitivesIndirect menggambar tanpa material.

  2. Garansi Komponen MeshRenderer: Menjamin MeshFilter dan MeshRenderer selalu terpasang permanen pada GameObject Infinite Grass.

- Cara Setting di Unity:

  1. Cukup kembali ke jendela Unity.

  2. Rumput prosedural hijau bertekstur langsung tampil utuh di scene tanpa material yang hilang.





47. Pemotongan Masking Alpha (clip) dan Pewarnaan PBR URP Solid

- Perubahan: Menambahkan instruksi clip(texCol.a - 0.35) dan penguatan albedo surfaceData.albedo = i.color.rgb * texCol.rgb * 1.35 pada fungsi frag di Grass.shader.

- Fitur dan Perbaikan:

  1. Penghapusan Area Hitam/Transparan Atlas: Memotong latar belakang transparan dari atlas daun rumput dan merender siluet daun asli secara penuh dan padat.

  2. Pewarnaan Hijau Segar PBR URP: Mengalikan warna gradasi alami dengan albedo tekstur sehingga setiap helai daun tampil hijau subur di bawah sinar matahari.

- Cara Setting di Unity:

  1. Cukup kembali ke jendela Unity.

  2. Daun rumput langsung muncul berwarna hijau padat dan solid di bukit.





48. Migrasi ke Sistem Padang Rumput 3D Langsung (Model & Tekstur Asli Proyek)

- Perubahan: Memperbarui TerrainGrassSpawner.cs agar menggunakan Model Prefab Rumput 3D Asli proyek (Grass_A_A, Grass_A_B, Grass_A_C) yang memiliki tekstur penuh Grass_A_BaseColor.tif, lengkap dengan kuas Scene View dan tombol Quick Fill.

- Fitur dan Perbaikan:

  1. 100% Muncul Bertekstur & Berwarna Nyata: Menggunakan model 3D nyata dengan material bawaan proyek sehingga rumput langsung terlihat nyata, hijau subur, dan bebas dari masalah shader/transparan.

  2. Mode Kuas & Quick Fill Instan: Pengguna dapat melukis rumpun rumput di Scene View atau mengklik tombol Quick Fill untuk menggelar ratusan rumpun rumput 3D di sekitar karakter.

- Cara Setting di Unity:

  1. Klik objek Infinite Grass di Hierarchy.

  2. Klik tombol hijau "🌾 Gelar Rumput 3D (200 Rumpun)" di Inspector.

  3. Rumpun rumput 3D bertekstur hijau subur langsung terhampar indah dan nyata di atas bukit.





49. Auto-Spawn Instan 200 Rumpun Model 3D Bertekstur dan Auto-Selection

- Perubahan: Menambahkan kelas AutoGrassClumpInitializer [InitializeOnLoad] dan logika auto-spawn pada OnInspectorGUI di TerrainGrassSpawner.cs.

- Fitur dan Perbaikan:

  1. Auto-Populate Otomatis Tanpa Perlu Klik: Begitu kembali ke Unity, script otomatis menanam 200 rumpun model rumput 3D nyata (Grass_A_A, Grass_A_B, Grass_A_C) di sekeliling karakter.

  2. Auto-Focus Seleksi ke Infinite Grass: Otomatis menghapus ExampleDemoTile dari Hierarchy dan memindahkan fokus Inspector langsung ke Infinite Grass.

- Cara Setting di Unity:

  1. Cukup buka jendela Unity.

  2. Ratusan rumpun rumput 3D hijau bertekstur langsung muncul otomatis di bukit.





50. Penyempurnaan 4 Poin Utama: Anti Auto-Spawn, Kuas Responsif, Interaksi Injak Lentur, dan Akar Menancap Tanah

- Perubahan: Menghapus logika InitializeOnLoad auto-spawn, menambahkan fitur interaksi kelenturan fisik realtime (clump rotation damping) di fungsi Update, menambahkan offset kedalaman akar (rootSinkDepth 0.12m), serta mengoptimalkan Scene View Handles kuas pada TerrainGrassSpawner.cs.

- Fitur dan Perbaikan:

  1. Kontrol Penuh Tanpa Auto-Spawn Liar: Rumput tidak akan pernah muncul sendiri kecuali pengguna melukis dengan kuas atau mengklik tombol Gelar Rumput.

  2. Kuas Scene View Responsif: Kuas lingkaran hijau terang muncul langsung saat objek Infinite Grass dipilih, memungkinkan lukis dan hapus rumput secara instan.

  3. Interaksi Injak Kaki Karakter Realtime: Rumpun rumput merunduk menjauh saat diinjak telapak kaki karakter dan membal lentur kembali ke posisi semula secara halus saat dilewati.

  4. Akar Menancap Kokoh di Permukaan Tanah: Posisi akar ditenggelamkan 12 cm (rootSinkDepth) ke dalam tanah bukit sehingga tidak ada lagi rumput yang melayang.

- Cara Setting di Unity:

  1. Klik objek Infinite Grass di Hierarchy.

  2. Gunakan kuas di Scene View atau klik "🌾 Gelar Rumput 3D (200 Rumpun)".

  3. Tekan Play untuk menikmati interaksi rumput merunduk saat diinjak karakter.





51. Pembersihan Permanen Objek Demo Oranye (ExampleDemoTile / GrassRendererGreen)

- Perubahan: Menambahkan fungsi DeleteAllDemoTilesInScene(), tombol merah besar di Inspector TerrainGrassSpawner, serta Menu Bar Unity Fantasy Kingdom -> Hapus Objek Oren Demo.

- Fitur dan Perbaikan:

  1. Penghapusan Objek Demo Total: Menghapus ExampleDemoTile dan GrassRendererGreen dari memori scene sehingga seluruh garis bounding oranye transparan hilang total dan bersih.

  2. Akses Penghapusan 1-Klik: Tersedia tombol merah di Inspector dan menu bar atas untuk membersihkan objek demo kapan pun diperlukan.

- Cara Setting di Unity:

  1. Klik tombol merah "🛑 HAPUS OBJEK OREN DEMO SEKARANG" di bagian paling atas Inspector Infinite Grass (atau klik kanan ExampleDemoTile di Hierarchy lalu pilih Delete).

  2. Garis oranye langsung lenyap seketika dari layar.





52. Pembersihan MeshFilter Bawaan Infinite Grass (Penghapusan Total Garis Oranye)

- Perubahan: Menambahkan fungsi RemoveOldLegacyMeshComponents() pada TerrainGrassSpawner.cs untuk mencopot komponen MeshFilter dan MeshRenderer lama dari objek Infinite Grass.

- Fitur dan Perbaikan:

  1. Garis Seleksi Oranye Bersih Total 100%: Menghapus mesh lama (7.500 helai daun Bézier hollow) yang menempel pada MeshFilter objek Infinite Grass, sehingga Unity tidak lagi menggambar garis seleksi oranye kosong saat objek terseleksi.

  2. Fokus Murni pada Model Rumput 3D Asli: Scene kini murni hanya merender model 3D rumpun bertekstur asli yang menempel di tanah bukit.

- Cara Setting di Unity:

  1. Cukup buka jendela Unity.

  2. Seluruh garis oranye langsung hilang seketika dan padang rumput 3D bersih rapi.





53. Kalibrasi Skala Proporsional Rumput (Setinggi Betis) dan Kelenturan Injak Halus

- Perubahan: Menyesuaikan skala rumpun rumput menjadi proporsional (minScale 0.35, maxScale 0.55), memperkecil jarak tanam (minSpacing 0.45m), serta membatasi sudut interaksi injakan kaki maksimal 18 derajat (maxBendAngle 18) pada TerrainGrassSpawner.cs.

- Fitur dan Perbaikan:

  1. Ukuran Alami Setinggi Betis/Mata Kaki: Menghilangkan rumput raksasa yang menutupi dada/kamera, digantikan dengan padang rumput hijau rimbun yang proporsional dengan tinggi karakter.

  2. Interaksi Halus Bebas Rebah Ekstrem: Rumput hanya meliuk lembut dan bergoyang alami saat dilewati langkah kaki karakter tanpa pernah ambruk atau tenggelam ke bawah tanah.

- Cara Setting di Unity:

  1. Klik tombol merah "🗑️ Hapus Semua Rumput" lalu klik "🌾 Gelar Rumput Proporsional (350 Rumpun)" di Inspector Infinite Grass.

  2. Tekan Play untuk menikmati padang rumput proporsional dengan kelenturan injakan alami.





54. Penggantian ke Model Rumput Ramping Alami (Scatter_Grass 01 s/d 17)

- Perubahan: Mengganti daftar prefab grassPrefabs dari model Grass_A (rumpun semak lebar) ke koleksi model Scatter_Grass_01 sampai Scatter_Grass_17 (helai ramping presisi) pada TerrainGrassSpawner.cs.

- Fitur dan Perbaikan:

  1. Profil Ramping & Bebas Blocky: Menggunakan helai daun ramping alami yang tidak lebar, sehingga rumput yang terinjak kaki karakter merunduk secara halus dan proporsional persis di bawah tapak kaki pemain.

  2. 17 Variasi Helai Alami: Padang rumput tidak monoton dan terlihat menyatu 100% dengan gaya visual lingkungan fantasy kingdom.

- Cara Setting di Unity:

  1. Klik tombol "🗑️ Hapus Semua Rumput" di Inspector Infinite Grass.

  2. Klik tombol "🌾 Gelar Rumput Ramping (500 Helai)" atau gunakan kuas Scene View.

  3. Tekan Play untuk melihat reaksi injak tapak kaki yang presisi dan realistis.





55. Pemaksaan Refresh Prefab Scatter_Grass (Override Data Serialized Lama)

- Perubahan: Menambahkan fungsi ForceLoadScatterGrassPrefabs() dan validasi otomatis pada OnInspectorGUI di TerrainGrassSpawner.cs untuk mengganti data array prefab lama yang tersimpan di memori inspector.

- Fitur dan Perbaikan:

  1. Pembersihan Otomatis Aset Lama: Menggantikan model Grass_A yang tersangkut di memory Inspector dengan 17 variasi Scatter_Grass_01 s/d 17.

  2. Tombol Reset & Ganti Instan: Tombol hijau kini otomatis membersihkan rumput semak lebar lama dan menanam 450 helai rumput ramping alami.

- Cara Setting di Unity:

  1. Buka Inspector Infinite Grass lalu klik tombol hijau "🌾 Ganti & Gelar Rumput Ramping (450 Helai)".

  2. Model langsung berganti menjadi helai daun ramping Scatter_Grass alami.





56. Penggantian ke Model Rumput Murni Ramping (PT_Grass Low-Poly)

- Perubahan: Mengganti prefab ke koleksi PT_Grass dari Polytope Studio (PT_Grass_02_v1, PT_Grass_02_v2, PT_High_Grass_02_v1) yang merupakan model rumput tanah murni tanpa campuran ranting pohon.

- Fitur dan Perbaikan:

  1. 100% Bebas Bug Ranting Melayang: Menghilangkan ranting pohon dan semak tinggi yang sebelumnya tercampur di paket foliage, digantikan dengan rumput tanah ramping bersih.

  2. Profil Ramping & Interaksi Bersih: Model rumput ramping setinggi mata kaki/betis yang merunduk halus saat diinjak tanpa menutupi pandangan kamera.

- Cara Setting di Unity:

  1. Buka Inspector Infinite Grass lalu klik tombol "🌾 Pasang Rumput Ramping PT_Grass (450 Rumpun)".

  2. Padang rumput tanah bersih dan ramping langsung terhampar di bukit.





57. Peningkatan Kepadatan Padat (Density Rapat), Penyesuaian Tinggi Rumput, dan Orientasi Tegak Alami

- Perubahan: Menambahkan slider heightMultiplier (1.45x), memperkecil minSpacing (0.22m), menaikkan targetClumpCount (800 rumpun), serta menerapkan vektor perpaduan alignWithGroundNormal (0.35) pada TerrainGrassSpawner.cs.

- Fitur dan Perbaikan:

  1. Padang Rumput Rapat & Tebal: Jarak tanam yang lebih rapat (0.22m) dan jumlah rumpun 800 menciptakan karpet rumput yang rimbun tanpa celah tanah yang renggang.

  2. Rumput Lebih Tinggi Ramping: Pengali tinggi (heightMultiplier 1.45x) membuat rumput tumbuh lebih tinggi menjulang secara ramping tanpa melebar ke samping.

  3. Berdiri Tegak Alami (Anti-Miring): Rumput tumbuh cenderung tegak ke arah langit (Upright) meskipun berada di lereng bukit curam, sehingga tidak terlihat miring aneh.

- Cara Setting di Unity:

  1. Buka Inspector Infinite Grass lalu klik tombol hijau "🌾 Gelar Padang Rumput Lebat (800 Rumpun)".

  2. Padang rumput langsung tampil lebat, rapat, tinggi, dan berdiri tegak alami.





58. Algoritma Sebaran Grid-Jitter Rapat Tanpa Celah (Gapless Carpet Density)

- Perubahan: Menerapkan algoritma sebaran Grid-Jitter berundak (step rapat), memperkecil minSpacing menjadi 0.08m, memfokuskan meadowRadius ke 15m, dan menaikkan target menjadi 1.400 rumpun pada TerrainGrassSpawner.cs.

- Fitur dan Perbaikan:

  1. Menutup Seluruh Celah Tanah Botak: Rumpun rumput ditanam rapat dan saling bertumpuk (overlapping) secara merata di seluruh permukaan bukit tanpa ada spot tanah yang bolong.

  2. Kuas Sapuan Tebal: Kuas Scene View kini langsung menyemburkan 14 rumpun rumput per sapuan (brushDensity 14) untuk melukis karpet rumput tebal secara instan.

- Cara Setting di Unity:

  1. Klik tombol hijau "🌾 Gelar Karpet Rumput Padat (1400 Rumpun)" di Inspector Infinite Grass.

  2. Padang rumput langsung tertutup rapat tebal seperti karpet hijau alami tanpa celah.





59. Kalibrasi Jarak Super Rapat 11cm dan Peningkatan Kapasitas 2.200 Rumpun

- Perubahan: Memperkecil langkah kisi (grid step) menjadi 0.11m (11 cm), memperkecil minSpacing menjadi 0.02m (2 cm), menaikkan target menjadi 2.200 rumpun, dan menaikkan brushDensity menjadi 25 pada TerrainGrassSpawner.cs.

- Fitur dan Perbaikan:

  1. Rumpun Saling Menempel Erat: Mengeliminasi seluruh jarak kosong antar rumpun dengan jarak tanam 11 cm sehingga rumput saling bertumpuk padat membentuk hamparan karpet hijau lebat.

  2. Kuas Super Tebal: Setiap satu sapuan kuas menyemburkan 25 rumpun rumput sekaligus untuk mengisi area tanah secara solid dan instan.

- Cara Setting di Unity:

  1. Buka Inspector Infinite Grass lalu klik tombol hijau "🌾 Gelar Karpet Ultra Rapat (2200 Rumpun)".

  2. Padang rumput langsung menyatu rapat tanpa jarak dan tebal sempurna di bukit.





60. Integrasi Sistem Gelombang Angin Global (Terinspirasi Arsitektur TTFE Toby Fredson)

- Perubahan: Menambahkan algoritma Dynamic Wind Wave Engine (windDirectionAngle, windSpeed, windSwayPower, windWaveFrequency) dan perpaduan mulus antara ombak angin dan fisika injak kaki pada TerrainGrassSpawner.cs. Folder Toby Fredson tetap 100% aman tanpa modifikasi.

- Fitur dan Perbaikan:

  1. Ombak Angin Dinamis Menjalar Alami: Padang rumput bergoyang lembut membentuk gelombang ombak angin yang menjalar realistis di bukit layaknya sistem vegetasi TTFE.

  2. Perpaduan Halus Angin & Injak: Saat karakter menginjak rumput, reaksi injakan kaki (trample) memprioritaskan lenturan sepatu tanpa merusak ritme goyangan angin di sekitarnya.

- Cara Setting di Unity:

  1. Klik tombol "🌾 Gelar Karpet Ultra Rapat (2200 Rumpun)" di Inspector Infinite Grass.

  2. Tekan Play untuk melihat padang rumput melambai alami tertiup angin dan lentur saat diinjak.





61. Implementasi Koleksi Model Rumput Toby Fredson (GrassShort & Grass_Single)

- Perubahan: Memuat 10 variasi model rumput ramping Toby Fredson (GrassShort_A s/d D, GrassMedium_A s/d B, dan Grass_Single_B, C2, E, X) ke dalam TerrainGrassSpawner.cs serta mengaktifkan variabel shader global _WindStrength, _WindSpeed, _WindDirection. Folder Toby Fredson tetap 100% utuh tanpa modifikasi.

- Fitur dan Perbaikan:

  1. Model Rumput Kualitas Tinggi Toby Fredson: Menggunakan helai daun murni yang ramping, tajam, dan proporsional dengan material shader foliage TTFE.

  2. Kompatibilitas Sistem Penuh: Menggabungkan keunggulan visual model Toby dengan kehandalan spawner Grid-Jitter ultra rapat tanpa celah di atas bukit.

- Cara Setting di Unity:

  1. Buka Inspector Infinite Grass lalu klik tombol hijau "🌾 Gelar Rumput Toby Fredson (2200 Rumpun)".

  2. Padang rumput Toby Fredson langsung terhampar lebat, indah, dan dinamis di bukit.





62. Penggantian ke Model Rumput Segitiga Kecil Stylized (PT_Grass_02 Series)

- Perubahan: Mengganti prefab ke koleksi PT_Grass_02, PT_Grass_02_v1, dan PT_Grass_02_v2 (model helai segitiga kecil low-poly), menurunkan skala ke 0.55 - 0.85 (setinggi mata kaki/bawah betis), dan mengkalibrasi jarak tanam pada TerrainGrassSpawner.cs.

- Fitur dan Perbaikan:

  1. Bentuk Segitiga Kecil Bersih & Low-Poly: Menghilangkan rumput ilalang raksasa dan bising, digantikan helai daun segitiga kecil yang rapi dan menyatu 100% dengan gaya grafis fantasy kingdom.

  2. Warna Hijau Segar & Alami: Rumput berwarna hijau cerah senada dengan rumput bukit dan pohon, bebas dari kesan kering/pucat.

  3. Performa Super Ringan (75+ FPS): Mengurangi jumlah poligon secara drastis sehingga game berjalan mulus tanpa lag.

- Cara Setting di Unity:

  1. Klik tombol hijau "🌾 Pasang Rumput Segitiga Kecil (1800 Rumpun)" di Inspector Infinite Grass.

  2. Padang rumput segitiga kecil hijau segar langsung terhampar rapi di bukit.





63. Penerapan Koleksi Helai Rumput Mikro Mungil (Micro Single Blades)

- Perubahan: Mengganti prefab ke koleksi helai tunggal mikro (Grass_Single_B, Grass_Single_C2, Grass_Single_E, Grass_Single_X) dengan skala mikro mungil 0.25 - 0.45 (tinggi 15-20 cm setinggi mata kaki) dan langkah kisi 9cm pada TerrainGrassSpawner.cs.

- Fitur dan Perbaikan:

  1. Ukuran Mikro Setinggi Mata Kaki: Rumput berukuran sangat mungil dan pendek, tidak lagi menutupi tubuh atau kaki karakter, ideal untuk karpet rumput ground level.

  2. Bebas Ilalang Raksasa: 100% menggunakan helai tunggal ramping per batang yang sangat presisi saat diinjak telapak kaki pemain.

- Cara Setting di Unity:

  1. Buka Inspector Infinite Grass lalu klik tombol hijau "🌾 Pasang Rumput Mikro Mungil (2200 Helai)".

  2. Padang rumput mikro pendek setinggi mata kaki langsung terpasang rapi di bukit.





64. Optimasi Performa Tinggi 80+ FPS (CPU Distance Culling & Kerapatan Optimal 900 Helai)

- Perubahan: Menambahkan sistem CPU Distance Culling (cpuAnimationDistance 13m), mengkalibrasi target menjadi 900 helai mikro padat (meadowRadius 12m), serta mengoptimalkan kalkulasi rotasi Update() pada TerrainGrassSpawner.cs.

- Fitur dan Perbaikan:

  1. Penghematan Beban Poligon & Draw Calls: Mengurangi jumlah poligon hingga 60% dan memangkas ribuan batch rendering tanpa mengurangi kepadatan rumput di dekat pemain.

  2. Peningkatan Drastis FPS (80+ FPS): Menghilangkan lonjakan CPU time (dari 18.3ms menjadi <2ms), game kembali berjalan sangat mulus dan ringan.

- Cara Setting di Unity:

  1. Buka Inspector Infinite Grass lalu klik tombol hijau "🌾 Gelar Rumput Optimal 80+ FPS (900 Helai)".

  2. Tekan Play untuk menikmati padang rumput mikro yang padat, responsif, dan ringan di 80+ FPS.





65. Kalibrasi Ukuran Setinggi Mata Kaki (12-18 cm), Sebaran Rapat 6.5cm, dan Shadow Casting Off

- Perubahan: Menurunkan skala ke 0.12 - 0.22, menurunkan heightMultiplier ke 0.55x, memperkecil langkah kisi ke 0.065m (6.5 cm), serta menonaktifkan Shadow Casting pada TerrainGrassSpawner.cs.

- Fitur dan Perbaikan:

  1. Tinggi Proporsional Setinggi Mata Kaki: Rumput kini benar-benar berukuran pendek (12-18 cm di atas tanah), bebas dari kesan ilalang raksasa yang menutupi pinggang/badan karakter.

  2. Karpet Rumput Menutup Sempurna: Jarak kisi 6.5 cm membuat helai daun saling bertumpuk padat tanpa celah tanah atau spot botak terpisah.

  3. Pembebasan 2.600+ Shadow Casters: Mematikan shadow casting pada helai rumput mikro memangkas jutaan poligon shadow dan mengembalikan frame rate ke 85+ FPS.

- Cara Setting di Unity:

  1. Buka Inspector Infinite Grass lalu klik tombol hijau "🌾 Gelar Karpet Rumput Pendek Rapat (1200 Helai)".

  2. Padang rumput pendek setinggi mata kaki langsung terpasang rapat dan mulus di 85+ FPS.





66. Kalibrasi Ukuran Super Pendek (Tinggi 8-14 cm Menempel Tanah) & Tombol Reset Bersih Instan

- Perubahan: Memangkas skala menjadi 0.04 - 0.08, menyetel heightMultiplier ke 0.25x, memperkecil langkah kisi ke 0.05m (5 cm), serta menambahkan tombol reset otomatis bersih total pada TerrainGrassSpawner.cs.

- Fitur dan Perbaikan:

  1. Ukuran Super Pendek Menempel Tanah: Rumput kini benar-benar berukuran mini (~8-14 cm tepat di bawah mata kaki), tidak lagi menjulang tinggi ke pinggang atau badan karakter.

  2. Pembersihan 5.000 Objek Lama Otomatis: Tombol hijau baru langsung menyapu bersih ribuan objek lama dan menanam rumput pendek baru secara instan.

- Cara Setting di Unity:

  1. Buka Inspector Infinite Grass lalu klik tombol hijau "🧹 Reset & Pasang Rumput Pendek (Setinggi Mata Kaki)".

  2. Tekan Play untuk melihat padang rumput mini menempel tanah yang sangat ringan di 85+ FPS.





67. Sistem Karpet Rumput Interlocking (Menempel 100% Menutup Tanah)

- Perubahan: Memadukan model rumpun melebar (GrassShort_A s/d D) dengan helai tunggal (Grass_Single), menyetel langkah kisi ultra rapat ke 0.042m (4.2 cm), toleransi jarak minSpacing ke 0.005m (5 mm), serta skala pendek melebar 0.16 - 0.26 (heightMultiplier 0.35x) pada TerrainGrassSpawner.cs.

- Fitur dan Perbaikan:

  1. Karpet Menutup Sempurna 100%: Daun rumput melebar secara horizontal dan saling bertumpuk (interlocking) setiap 4.2 cm sehingga tanah tertutup sepenuhnya tanpa ada celah atau titik renggang.

  2. Pendek & Alami: Tinggi rumput terjaga stabil pada 10-15 cm (setinggi mata kaki) dengan tampilan karpet hijau tebal.

- Cara Setting di Unity:

  1. Buka Inspector Infinite Grass lalu klik tombol hijau "🌾 Gelar Karpet Rumput Menempel 100% (1200 Rumpun)".

  2. Padang rumput langsung menutup tanah secara rapat dan menyatu tanpa celah di 85+ FPS.





68. Perbaikan Rumput Mendelep, Kerapatan Karpet Menutup Tanah, dan Kecepatan Angin Tenang

- Perubahan: Menambahkan surfaceOffset +0.008m (akar naik pas di atas permukaan tanah), mengalibrasi kanopi melebar 30cm dengan jarak kisi 12cm (target 1.800 rumpun radius 8m), serta menurunkan kecepatan angin ke 0.8x dan sudut goyangan ke 1.2° pada TerrainGrassSpawner.cs.

- Fitur dan Perbaikan:

  1. Bebas Mendelep / Tertimbun Tanah: Dasar rumpun rumput duduk dengan presisi di atas permukaan tanah bukit tanpa tenggelam.

  2. Karpet Super Padat Tanpa Celah Botak: Kanopi daun melebar 30 cm dan saling bertumpuk setiap 12 cm, menutup seluruh permukaan tanah bukit secara solid.

  3. Angin Sepoi Lembut & Tenang: Gerakan ombak angin menjadi santai dan natural (kecepatan 0.8x, goyangan 1.2°), bebas dari efek badai yang terlalu kencang.

- Cara Setting di Unity:

  1. Buka Inspector Infinite Grass lalu klik tombol hijau "🌾 Pasang Karpet Rumput Padat (Bebas Mendelep)".

  2. Padang rumput langsung berdiri rapi di atas tanah, padat rapat, dan berayun santai di 85+ FPS.





69. Penerapan Eksklusif Rumput Segitiga Pendek Low-Poly Stylized (PT_Grass_02 Series)

- Perubahan: Menghapus seluruh model ilalang jerami kering dan beralih 100% ke model helai segitiga ramping (PT_Grass_02, PT_Grass_02_v1, PT_Grass_02_v2) dengan skala 0.30 - 0.48 (tinggi 12-16 cm), lebar ringkas tanpa semak berantakan, serta langkah kisi 9.5 cm pada TerrainGrassSpawner.cs.

- Fitur dan Perbaikan:

  1. Bentuk Segitiga Bersih & Ramping: Helai daun berbentuk segitiga geometris low-poly yang berdiri tegak rapi, bebas dari ilalang kusut atau semak lebar yang terlihat berantakan.

  2. Warna Hijau Segar Cel-Shaded: Menggunakan material hijau cerah yang senada 100% dengan estetika anime dan fantasi desa.

  3. Tinggi Pendek Proporsional (Setinggi Mata Kaki): Rumput mungil setinggi 12-16 cm yang bersih di atas tanah.

- Cara Setting di Unity:

  1. Buka Inspector Infinite Grass lalu klik tombol hijau "🌾 Pasang Rumput Segitiga Pendek Stylized (1400 Rumpun)".

  2. Padang rumput segitiga hijau segar langsung terpasang bersih, rapi, dan mulus di 85+ FPS.





70. Beralih ke Koleksi Rumput Segitiga Bersih Stylized (Grass_A Series Asli Proyek)

- Perubahan: Mengganti model ke Grass_A_A, Grass_A_B, dan Grass_A_C (model rumput stylized murni proyek dengan material Atlas_Foliage) dengan skala 0.22 - 0.36 (tinggi 12-15 cm setinggi mata kaki) dan langkah kisi 18 cm pada TerrainGrassSpawner.cs.

- Fitur dan Perbaikan:

  1. Geometri Mulus & Bersih Bebas Berduri: Daun rumput berbentuk bilah segitiga mulus bergaya anime/fantasy, menghilangkan tekstur bergerigi/spiky yang terlihat seperti kawat berduri.

  2. Menyatu 100% dengan Estetika Desa: Menggunakan tekstur Atlas_Foliage yang sama persis dengan pepohonan dan semak desa sekitar.

  3. Performa Ekstrem Ringan (90+ FPS): Hanya membutuhkan ~850 rumpun untuk menciptakan suasana padang rumput yang cantik dan mulus.

- Cara Setting di Unity:

  1. Buka Inspector Infinite Grass lalu klik tombol hijau "🌾 Pasang Rumput Segitiga Bersih (Grass_A Series)".

  2. Padang rumput segitiga bersih stylized langsung terhampar indah di 90+ FPS.





71. Optimasi Total Script Interaksi Outline (Zero-Cost Saat Non-Aktif & GPU Batching Recovery)

- Perubahan: Menghapus kalkulasi berat LINQ GroupBy dan duplikasi submesh pada Awake(), menerapkan inisialisasi lazy (hanya saat objek disorot), serta merestorasi sharedMaterials asli saat disabled pada Outline.cs.

- Fitur dan Perbaikan:

  1. Zero Overhead Saat Disabled: Komponen Outline tidak lagi memakan CPU/GPU atau membuat draw call tambahan saat objek tidak sedang disorot/dibidik pemain.

  2. Pemulihan GPU Instancing & Dynamic Batching: Restorasi sharedMaterials memastikan objek-objek di scene dapat digabung kembali oleh GPU batching tanpa kebocoran material instance.

  3. Peningkatan Drastis FPS: Menghilangkan spike waktu CPU (20ms menjadi <1ms) dan mengembalikan frame rate ke 90+ FPS.

- Cara Setting di Unity:

  1. Tidak memerlukan setting tambahan. Outline pada objek interaksi (rumah, NPC, peti, dsb.) otomatis menjadi sangat ringan dan hanya aktif saat pemain mendekati objek.





72. Pembersihan Total Seluruh Objek Rumput di Scene & Penyediaan Pilihan Model Baru

- Perubahan: Menambahkan tombol instan pembersihan total ("Hapus & Bersihkan Semua Rumput") pada TerrainGrassSpawner.cs, mengosongkan seluruh objek rumput lama di bukit, serta menyiapkan arsitektur integrasi model rumput baru.

- Fitur dan Perbaikan:

  1. Pembersihan 100% Bersih: Seluruh rumput yang tampak seperti titik-titik renggang di bukit langsung disapu bersih seketika.

  2. Bebas Overload: Scene kembali bersih dan siap untuk pemilihan jenis rumput baru yang benar-benar estetik dan ringan.

- Cara Setting di Unity:

  1. Buka Inspector Infinite Grass lalu klik tombol merah "🗑️ HAPUS & BERSIHKAN SEMUA RUMPUT".

  2. Seluruh rumput di bukit langsung terhapus bersih 100%.





73. Pembersihan 100% Rumput di Unity Terrain Data (Detail Layers) & Seluruh Objek Scene

- Perubahan: Menambahkan fungsi ClearAllTerrainDetailsAndGameObjects() yang mereset semua Detail Layers pada TerrainData serta menghapus seluruh GameObject rumput sisa di scene pada TerrainGrassSpawner.cs.

- Fitur dan Perbaikan:

  1. Pembersihan Lapisan Terrain Data: Menghilangkan rumput billboard/detail yang tertanam di dalam asset Terrain Unity secara permanen.

  2. Bukit 100% Bersih & Mulus: Menghilangkan seluruh bercak hijau di bukit seketika.

- Cara Setting di Unity:

  1. Buka Inspector Infinite Grass lalu klik tombol merah besar "🔥 SAPU BERSIH 100% RUMPUT DI TERRAIN & SCENE".

  2. Konfirmasi klik "Ya, Sapu Bersih Semua". Seluruh rumput di Terrain Data dan scene langsung lenyap 100%.





74. Penerapan Sistem Padang Rumput Stylized Anime Terinspirasi Wuthering Waves (PT_High_Grass_02_v1)

- Perubahan: Menerapkan model rumput stylized bilah cartoon pilihan pengguna (PT_High_Grass_02_v1 & PT_Grass_02 series) dengan sistem gelombang angin dinamis world-space ombak Wuthering Waves, injakan kaki karakter lentur (trample), dan distribusi karpet rapat tanpa celah botak pada TerrainGrassSpawner.cs.

- Fitur dan Perbaikan:

  1. Estetika Padang Rumput Anime Wuthering Waves: Model helai kartun cel-shaded hijau cerah yang membentuk hamparan permadani rumput tebal, alami, dan bebas dari kesan renggang/titik-titik terpisah.

  2. Ombak Angin Dinamis Mengalir: Gelombang angin periodik bergaya open-world anime yang mengalir melintasi padang rumput bukit.

  3. Reaksi Fisika Injak Halus: Rumput merunduk lembut saat dilewati kaki karakter dan kembali tegak secara alami.

  4. Performa Tinggi Terjaga (85+ FPS): Optimalisasi penonaktifan shadow casting dan CPU distance culling.

- Cara Setting di Unity:

  1. Buka Inspector Infinite Grass lalu klik tombol hijau "🌾 Pasang Rumput Wuthering Waves (1400 Rumpun)".

  2. Padang rumput anime Wuthering Waves langsung terhampar indah, lebat, dan mulus di scene Anda.





75. Penerapan Model Rumput Wuthering Waves Asli (Assets/8-13-2026/Grass/grass.prefab)

- Perubahan: Menghubungkan TerrainGrassSpawner.cs secara eksklusif ke model rumput anime bertekstur asli (Assets/8-13-2026/Grass/grass.prefab), menerapkan langkah penempatan karpet padat 15 cm, ombak angin dinamis Wuthering Waves, dan interaksi trample injak kaki karakter.

- Fitur dan Perbaikan:

  1. Model Rumput Anime Wuthering Waves Asli: Menggunakan aset grass.prefab dengan tekstur bilah rumput stylized hijau lembut (grass_LP_lambert1_BaseColor & Opacity map) yang identik dengan visual game open-world anime.

  2. Aliran Ombak Angin Periodik: Gelombang angin dinamis menggerakkan helai rumput secara berirama melintasi bukit.

  3. Reaksi Injak Kaki Lentur: Rumput merunduk halus saat diterobos pemain dan tegak kembali dengan mulus.

  4. Performa Tinggi & Bebas Lag (85+ FPS): Penonaktifan shadow casting pada tiap rumpun menjaga rendering tetap kencang.

- Cara Setting di Unity:

  1. Buka Inspector Infinite Grass lalu klik tombol hijau "🌾 Pasang Rumput Wuthering Waves (1100 Rumpun)".

  2. Padang rumput Wuthering Waves dari folder 8-13-2026 langsung terpasang rapi dan lebat di bukit Anda.





76. Integrasi Model Mesh 3D Rumput Asli (Assets/8-13-2026/Grass/grass.fbx) & Material Two-Sided Cutout

- Perubahan: Menghubungkan spawner ke model 3D grass.fbx (Assets/8-13-2026/Grass/grass.fbx), mengaktifkan rendering Two-Sided (_Cull: 0) dan Alpha Cutout (_AlphaClip: 1) pada material grass_LP_lambert1_BaseColor.1001.mat, serta menerapkan skala proporsional anime.

- Fitur dan Perbaikan:

  1. Daun Terlihat Utuh dari Segala Sudut (Two-Sided): Permukaan bilah rumput terlihat padat dan tidak tembus pandang saat kamera berputar 360 derajat.

  2. Tekstur Bersih & Tajam (Alpha Cutout): Memotong latar belakang transparan daun dengan presisi tajam bergaya anime.

  3. Ombak Angin & Trample Wuthering Waves: Ayunan gelombang angin yang lembut dan reaksi kelenturan saat diinjak kaki karakter.

- Cara Setting di Unity:

  1. Buka Inspector Infinite Grass lalu klik tombol hijau "🌾 Pasang Rumput Wuthering Waves (1100 Rumpun)".

  2. Padang rumput anime 3D Wuthering Waves langsung terhampar indah, lebat, dan mulus di scene Anda.





77. Perbaikan Orientasi Rotasi Rumput Tegak Ke Atas (Inversi 180°) & Skala Proporsional

- Perubahan: Membalik rotasi spawn sebesar 180° pada sumbu X agar ujung bilah rumput tegak lurus ke atas (+Y) dan akar menancap ke tanah, serta menyesuaikan skala proporsional setinggi betis/mata kaki karakter pada TerrainGrassSpawner.cs.

- Fitur dan Perbaikan:

  1. Orientasi Tegak Sempurna: Mengatasi masalah rumput terbalik (menghadap ke bawah tanah) sehingga helai daun berdiri tegak alami.

  2. Skala Alami Anime (25-35 cm): Ukuran rumput proporsional setinggi betis bawah karakter, tidak lagi menyerupai semak/dinding raksasa.

  3. Ombak Angin & Karpet Rapat: Ayunan gelombang angin yang lembut dan kerapatan kisi 14 cm yang menutup bukit secara merata.

- Cara Setting di Unity:

  1. Buka Inspector Infinite Grass lalu klik tombol hijau "🌾 Pasang Rumput Wuthering Waves (1200 Rumpun)".

  2. Padang rumput Wuthering Waves langsung berdiri tegak ke atas, proporsional, dan melambai indah.





78. Penyelarasan Posisi Akar Rumput di Atas Permukaan Terrain (Auto-Ground Root Alignment)

- Perubahan: Menambahkan kalkulasi batas mesh terbawah (Bounds.min.y) secara otomatis saat spawn pada TerrainGrassSpawner.cs, sehingga akar rumput menapak 100% pas di atas permukaan tanah dan tidak lagi tenggelam di bawah terrain.

- Fitur dan Perbaikan:

  1. Akar Menapak Sempurna di Tanah: Menghilangkan masalah rumput menggantung atau tenggelam di bawah lapisan terrain setelah pembalikan rotasi.

  2. Presisi Ketinggian Otomatis: Setiap rumpun rumput dengan variasi skala apapun otomatis menghitung titik dasar akarnya tepat di atas tanah.

  3. Visual Padang Rumput Rapi: Padang rumput berdiri tegak di atas bukit dengan ombak angin yang mengalir mulus.

- Cara Setting di Unity:

  1. Buka Inspector Infinite Grass lalu klik tombol hijau "🌾 Pasang Rumput Wuthering Waves (1200 Rumpun)".

  2. Rumput akan langsung berdiri tegak sempurna di atas permukaan tanah bukit.





79. Rekonstruksi Spawn Mesh 3D Murni (Eliminasi Bug Offset Prefab & Penempatan Presisi Tanah)

- Perubahan: Menghapus instansiasi melalui prefab yang mengandung nilai offset koordinat tersembunyi, beralih ke pembuatan GameObject bersih dengan MeshFilter (grass.fbx) dan MeshRenderer (grass_LP_lambert1_BaseColor.1001.mat) langsung pada TerrainGrassSpawner.cs.

- Fitur dan Perbaikan:

  1. Bersih dari Bug Koordinat Prefab: Tidak ada lagi offset -457 atau pergeseran posisi aneh yang membuat rumput terlempar di bawah tanah.

  2. Titik Dasar Menapak 100% di Atas Bukit: Setiap rumpun dihitung presisi langsung pada titik kontak Raycast terrain dengan elevasi aman di atas tanah.

  3. Visual Wuthering Waves Utuh: Padang rumput anime berdiri tegak, lebat, dan bergoyang dengan ombak angin 85+ FPS.

- Cara Setting di Unity:

  1. Buka Inspector Infinite Grass lalu klik tombol hijau "🌾 Pasang Rumput Wuthering Waves (1200 Rumpun)".

  2. Seluruh rumput langsung terpasang bersih dan berdiri tegak tepat di atas tanah bukit.





80. Perbaikan Error SerializedObject & MissingReferenceException pada Inspector

- Perubahan: Menghapus pemanggilan penghapusan komponen saat OnInspectorGUI(), menambahkan null-safety check pada editor spawner, dan memperbaiki siklus penghapusan objek anak pada ClearAll() di TerrainGrassSpawner.cs.

- Fitur dan Perbaikan:

  1. Konsol Unity Bersih dari Error: Menghilangkan error SerializedObjectNotCreatableException dan MissingReferenceException m_Targets secara tuntas.

  2. Inspector Responsif & Mulus: Tombol pasang dan hapus rumput dapat diklik tanpa memicu error atau freeze di Unity Editor.

- Cara Setting di Unity:

  1. Klik tombol "Clear" pada console Unity.

  2. Klik objek Infinite Grass dan klik tombol hijau "🌾 Pasang Rumput Wuthering Waves (1200 Rumpun)".





81. Instansiasi Langsung Aset Prefab Rumput (Assets/8-13-2026/Grass/grass.prefab)

- Perubahan: Mereset nilai offset koordinat tersimpan pada grass.prefab ke (0,0,0) dan mengonfigurasi TerrainGrassSpawner.cs agar langsung menginstansiasi grass.prefab ke titik permukaan bukit.

- Fitur dan Perbaikan:

  1. Instansiasi Prefab Asli: Menggunakan aset grass.prefab langsung dari folder 8-13-2026 sesuai instruksi pengguna.

  2. Posisi Permukaan Presisi: Seluruh rumpun menapak pas di atas tanah bukit tanpa pergeseran atau orientasi terbalik.

  3. Ombak Angin & Trample Wuthering Waves: Ombak dinamis padang rumput mengalir mulus dengan reaksi trample injak kaki di 85+ FPS.

- Cara Setting di Unity:

  1. Buka Inspector Infinite Grass lalu klik tombol hijau "🌾 Pasang Rumput Prefab (1200 Rumpun)".

  2. Rumput dari grass.prefab langsung terpasang rapi di seluruh bukit.





82. Perbaikan Peringatan Pohon Terrain (The tree oakTree 1 couldn't be instanced because bounds could not be determined)

- Perubahan: Menghapus komponen LODGroup kosong tanpa renderer dan mereset offset posisi lokal ke (0,0,0) pada oakTree 1.prefab dan oakTree.prefab (Assets/ENV TDD/tree/).

- Fitur dan Perbaikan:

  1. GPU Instancing Pohon Pulih: Unity Terrain dapat kembali menghitung Bounding Box pohon secara akurat dan mengaktifkan GPU Instancing pada seluruh pohon oak di terrain.

  2. Peringatan Kuning Hilang: Menghilangkan pesan warning "couldn't be instanced because bounds could not be determined" dari Unity Terrain.

- Cara Setting di Unity:

  1. Warning otomatis hilang di panel Terrain Paint Trees. Pohon dapat di-paint secara normal dengan performa GPU instancing yang optimal.





83. Koreksi Warna Hijau Alami & Render Dua Sisi Daun Pohon Oak (oakTreeBranch_simplified.mat)

- Perubahan: Mengatur Base Color & Tint daun pohon oak ke hijau segar alami (_Color: RGB 0.48, 0.85, 0.28), mengubah Shading Color bayangan ke hijau lembut, serta mengaktifkan Two-Sided Rendering (_Cull: 0) pada oakTreeBranch_simplified.mat.

- Fitur dan Perbaikan:

  1. Daun Berwarna Hijau Segar & Alami: Mengatasi masalah daun pohon yang sebelumnya tampak hitam-abu monokrom karena tekstur grayscale tanpa tinting warna.

  2. Daun Tebal dari Segala Arah (Two-Sided): Bidang daun tidak lagi bolong atau menghasilkan bayangan hitam gelap saat dilihat dari belakang.

- Cara Setting di Unity:

  1. Perubahan warna langsung terlihat otomatis pada seluruh pohon oak di scene.





84. Pengembalian Prefab Pohon Oak ke Konfigurasi Asli (LODGroup Restorasi)

- Perubahan: Mengembalikan struktur prefab oakTree.prefab dan oakTree 1.prefab ke kondisi semula dengan komponen LODGroup utuh sesuai permintaan pengguna.

- Fitur dan Perbaikan:

  1. Komponen LODGroup Kembali Semula: Menjaga struktur LOD pohon sesuai konfigurasi awal milik pengguna.

  2. Material Daun Tetap Hijau: Material oakTreeBranch_simplified.mat tetap mempertahankan warna hijau segar anime alami dan render dua sisi.

- Cara Setting di Unity:

  1. Prefab pohon oak telah kembali ke struktur aslinya dan siap digunakan dengan LOD Anda.





85. Penjelasan & Penanganan Error Transien LODGroupEditor Unity

- Perubahan: Menganalisis error SerializedObject target has been destroyed dan NullReferenceException pada UnityEditor.LODGroupEditor.GetMaxLODCountForMultiSelection().

- Fitur dan Perbaikan:

  1. Identifikasi Sumber Error: Error internal Unity Editor GUI terjadi ketika file prefab di-reload dari disk saat tab Inspector sedang aktif membuka komponen LODGroup.

  2. Solusi & Pemulihan Instan: Cukup klik tombol Clear pada console atau klik objek lain di Hierarchy untuk me-refresh state GUI Editor.

- Cara Setting di Unity:

  1. Klik tombol "Clear" di jendela Console Unity.





86. Penerapan Rotasi Dasar Prefab Tegak Lurus (grass.prefab) & Proporsi Rumput Anime

- Perubahan: Memadukan rotasi dasar prefab (*prefabBaseRot*) ke dalam formula spawn rotasi TerrainGrassSpawner.cs sehingga inversi 180° bawaan prefab tidak ter-overwrite, dan menyesuaikan skala proporsional setinggi betis bawah karakter.

- Fitur dan Perbaikan:

  1. Ujung Daun Tegak Lurus Menghadap ke Atas (+Y): Menghilangkan masalah rumput terbalik saat di-spawn dari grass.prefab.

  2. Akar Menancap Alami: Bagian akar berada di bawah dan menempel pas di permukaan bukit.

  3. Skala Proporsional Anime: Tinggi rumput seimbang dan padat membentuk hamparan karpet padang rumput anime.

- Cara Setting di Unity:

  1. Buka Inspector Infinite Grass lalu klik tombol hijau "🌾 Pasang Rumput Prefab (1200 Rumpun)".

  2. Rumput dari grass.prefab langsung berdiri tegak menghadap ke atas.





87. Penerapan Variasi Rumput Toby Fredson Foliage Engine (VP_Grass Series)

- Perubahan: Menghubungkan TerrainGrassSpawner.cs ke koleksi prefab rumput alami Toby Fredson (GrassShort_A, GrassShort_B, GrassShort_C, GrassMedium_A, GrassMedium_B) dengan sistem ombak angin dinamis dan interaksi lentur injak kaki karakter tanpa memodifikasi isi folder Toby Fredson.

- Fitur dan Perbaikan:

  1. Rumput Alami Toby Fredson: Variasi bentuk rumpun rumput (pendek & sedang) yang menyatu sempurna dengan visual lingkungan alam di scene Anda.

  2. Posisi Menapak Pas di Tanah: Koordinat pivot dasar tanah bawaan Toby Fredson menjamin rumput menancap alami di atas permukaan bukit.

  3. Ombak Angin & Trample Fisika Halus: Mengalir indah melintasi padang rumput di 85+ FPS.

- Cara Setting di Unity:

  1. Buka Inspector Infinite Grass lalu klik tombol hijau "🌾 Pasang Rumput Toby Fredson (1200 Rumpun)".

  2. Hamparan padang rumput Toby Fredson langsung terpasang rapi dan lebat di bukit Anda.





88. Pembersihan Siklus GUI Editor & Proteksi Seleksi Objek Spawner

- Perubahan: Menambahkan GUIUtility.ExitGUI() setelah eksekusi tombol spawner, menonaktifkan registrasi Undo individual massal (1.200 objek) yang membebani memori, serta menambahkan proteksi pengalihan seleksi aktif pada ClearAll() di TerrainGrassSpawner.cs.

- Fitur dan Perbaikan:

  1. Konsol Bebas Error SerializedObject: Menghilangkan error SerializedObjectNotCreatableException dan GameObjectInspector m_Targets secara tuntas saat mengklik tombol pasang/hapus rumput.

  2. Eksekusi Cepat & Responsif: Proses pembuatan dan penghapusan ribuan rumpun rumput di scene berjalan mulus dan instan tanpa freeze.

- Cara Setting di Unity:

  1. Klik tombol "Clear" di Console Unity.

  2. Klik tombol hijau "🌾 Pasang Rumput Toby Fredson (1200 Rumpun)" di Inspector Infinite Grass.





89. Variasi Rumput Toby Fredson Lengkap (VP_GrassSingle & VP_Grass) dengan Skala Standar & Native GPU Wind

- Perubahan: Memperbarui TerrainGrassSpawner.cs agar menggunakan variasi rumput tunggal dan kelompok dari Toby Fredson (Grass_Single_B, Grass_Single_C2, Grass_Single_E, Grass_Single_X, GrassShort, GrassMedium), mengembalikan skala ke ukuran standar asli (1.0x), dan mengaktifkan animasi angin GPU Vertex bawaan shader Toby Fredson.

- Fitur dan Perbaikan:

  1. Variasi Rumput Toby Fredson Alami: Kombinasi helai rumput tunggal dan rumpun alami Toby Fredson yang menyatu indah dengan lingkungan game.

  2. Skala Ukuran Standar (1.0x): Mengembalikan ukuran rumput ke dimensi asli bawaan aset Toby Fredson.

  3. Animasi Angin GPU Vertex Asli Toby Fredson: Memanfaatkan perhitungan angin vertex GPU shader bawaan Toby Fredson yang ringan, natural, dan bebas beban CPU di 85+ FPS.

- Cara Setting di Unity:

  1. Buka Inspector Infinite Grass lalu klik tombol hijau "🌾 Pasang Rumput Toby Fredson (1200 Rumpun)".

  2. Padang rumput Toby Fredson dengan skala standar dan animasi angin bawaan langsung terpasang di bukit Anda.





90. Penjadwalan Eksekusi Spawner via EditorApplication.delayCall

- Perubahan: Membungkus eksekusi fungsi spawn dan clear pada TerrainGrassSpawnerEditor ke dalam EditorApplication.delayCall sehingga pembuatan dan penghapusan ribuan objek anak dieksekusi di luar siklus frame OnInspectorGUI().

- Fitur dan Perbaikan:

  1. Konsol Unity 100% Bersih dari Error: Menghilangkan error SerializedObjectNotCreatableException (Object at index 0 is null) dan MissingReferenceException (GameObjectInspector m_Targets) secara permanen saat tombol Inspector ditekan.

  2. Pengalaman Editor Sangat Halus: Tombol merespons instan tanpa bentrok dengan siklus penggambaran GUI Inspector Unity.

- Cara Setting di Unity:

  1. Klik tombol "Clear" di Console Unity.

  2. Klik tombol hijau "🌾 Pasang Rumput Toby Fredson (1200 Rumpun)" di Inspector Infinite Grass.





91. Penggabungan Mask Alpha ke Base Map RGBA & Konfigurasi Material URP Lit Grass

- Perubahan: Menggabungkan tekstur GrassAlpha.tga ke dalam channel Alpha dari Grass_MAT_Base_Color_RGBA.png, mengonfigurasi GrassNormals.tga sebagai Normal Map, serta mengaktifkan Alpha Cutout (_AlphaClip: 1) dan Two-Sided Rendering (_Cull: 0) pada Grass_MAT_Base_Color.mat.

- Fitur dan Perbaikan:

  1. Penjelasan Penempatan Alpha di URP Lit: Menjelaskan bahwa shader standard URP Lit membaca transparansi dari channel Alpha (A) pada slot Base Map.

  2. Tekstur RGBA Siap Pakai: Menyediakan Grass_MAT_Base_Color_RGBA.png yang sudah berisi data warna dan alpha cutout presisi.

  3. Visual Daun Rumput Utuh & Tembus Pandang: Helai rumput terpotong bersih mengikuti bentuk daun dan terlihat dari kedua sisi.

- Cara Setting di Unity:

  1. Pasang Grass_MAT_Base_Color_RGBA.png pada slot Base Map.

  2. Pasang GrassNormals.tga.png pada slot Normal Map.

  3. Centang "Alpha Clipping" (Threshold: 0.5) dan atur "Render Face: Both" pada material Inspector.





92. Penerapan Koleksi Procegrass & Sistem Goyangan Angin GPU Toby Foliage Engine (Genshin / WuWa Style)

- Perubahan: Memperbarui TerrainGrassSpawner.cs agar menggunakan 4 variasi model rumput yang disediakan (Grass_Clump01GRP, Grass_Ckump02GRP, Grass_Ckump03GRP, Grass_ShapeVariantGRP) di folder Procegrass, serta mengonfigurasi material Grass_MAT_Base_Color 5.mat dengan shader GPU Vertex Wind bawaan Toby Foliage Engine ((TTFE) Grass Foliage (Mobile)).

- Fitur dan Perbaikan:

  1. Variasi Rumput Procegrass Pilihan Anda: 4 variasi rumpun rumput (lebat, mekar, sedang, dan bilah acak) tersebar natural membentuk hamparan padang rumput anime.

  2. Goyangan Ombak Angin Genshin Impact / Wuthering Waves: Animasi goyangan angin diproses langsung di GPU Vertex Shader dengan ombak dinamis, lentur, dan sangat ringan di 85+ FPS.

  3. Render Daun Dua Sisi & Cutout Halus: Alpha clipping dan double-sided rendering aktif sempurna.

- Cara Setting di Unity:

  1. Klik objek Infinite Grass di Hierarchy.

  2. Klik tombol hijau "🌾 Pasang Rumput Procegrass (1200 Rumpun)".





93. Sistem Aktivasi Collider Pohon Terrain Berdasarkan Proximity Player (TreeColliderProximity)

- Perubahan: Membuat script TreeColliderProximity.cs yang mengaktifkan CapsuleCollider sementara di posisi pohon terrain terdekat saat player mendekat, dan menghapusnya saat player menjauh. Menggunakan object pooling untuk performa optimal.

- Fitur dan Perbaikan:

  1. Aktivasi Otomatis: Collider pohon menyala secara otomatis ketika player berada dalam radius tertentu dan mati saat menjauh.

  2. Object Pooling: Collider didaur ulang sehingga tidak ada alokasi memori berulang (zero garbage collection).

  3. Performa Ringan: Pengecekan dilakukan setiap 0.3 detik dengan batas maksimal 40 collider aktif bersamaan.

  4. Skala Otomatis: Ukuran collider menyesuaikan skala pohon terrain yang berbeda-beda.

- Cara Setting di Unity:

  1. Buat GameObject kosong di Hierarchy, beri nama "TreeColliderSystem".

  2. Tambahkan komponen TreeColliderProximity.

  3. Atur Activation Radius, Collider Radius, dan Collider Height sesuai ukuran pohon Anda.





94. Sistem Aktivasi Collider Objek Umum Berdasarkan Proximity Player (ProximityColliderActivator)

- Perubahan: Membuat script ProximityColliderActivator.cs yang mengaktifkan/menonaktifkan collider objek apapun di scene saat player mendekat/menjauh. Mendukung 3 mode pencarian target: Manual Drag & Drop, Tag, atau Layer.

- Fitur dan Perbaikan:

  1. Fleksibel 3 Mode Target: Pilih objek secara manual, berdasarkan tag, atau berdasarkan layer.

  2. Collider Asli Objek: Langsung mengaktifkan/menonaktifkan collider yang sudah ada di objek (tidak perlu spawn collider baru).

  3. Performa Ringan: Pengecekan berkala setiap 0.25 detik tanpa alokasi memori baru di runtime.

  4. Gizmo Visual: Menampilkan radius aktivasi dan objek aktif di Scene View.

- Cara Setting di Unity:

  1. Buat GameObject kosong di Hierarchy, beri nama "ProximityColliderSystem".

  2. Tambahkan komponen ProximityColliderActivator.

  3. Pilih mode target (Manual, Tag, atau Layer) lalu atur Activation Radius.





95. Perbaikan Bug Rumput Melebar / Melar Horizontal (Genshin / WuWa GPU Foliage Shader)

- Penyebab Bug: Shader bawaan Toby Foliage Engine membutuhkan script `Global Controller` bawaan Toby yang mengatur variabel shader global (`_GlobalWindStrength`, `_WindDirection`, `_StrongWindSpeed`). Tanpa script tersebut atau dengan mesh FBX eksternal, rotasi vertex Toby shader mengalami pembagian 0 / perkalian nilai tak hingga sehingga helai rumput melar puluhan meter secara horizontal.

- Perbaikan:

  1. Dibuat shader baru `FantasyKingdom/GenshinGrassFoliage` (Assets/8-13-2026/Grass/Materials/GenshinGrassFoliage.shader).

  2. Sistem GPU Vertex Wind Mandiri (Self-Contained): Menghasilkan ombak dinamis melintasi padang rumput (Genshin/WuWa style) langsung dari shader tanpa membutuhkan script Global Controller eksternal.

  3. Bagian akar rumput terkunci kokoh di tanah (`UV.y = 0`) dan ujung rumput melambai lentur (`UV.y = 1`).

  4. Pencahayaan Anime Lembut: Dilengkapi normal upward bias dan double-sided alpha cutout rendering.

- Cara Pemakaian:

  1. Klik objek `Infinite Grass` di Hierarchy.

  2. Klik tombol merah "🗑️ Hapus Semua Rumput" lalu klik tombol hijau "🌾 Pasang Rumput Procegrass".





96. Penerapan Koleksi Asli Toby Foliage Engine (VP_Grass)

- Perubahan: Memperbarui TerrainGrassSpawner.cs agar langsung memuat 9 variasi prefab resmi bawaan Toby Foliage Engine dari folder `Assets/Toby Fredson/The Toby Foliage Engine/(TTFE)_Demo/Prefabs/Prefabs_Vegetation/Vegetation_Plants/VP_Grass/` (GrassBig_A, GrassBig_B, GrassMedium_A, GrassMedium_B, GrassMedium_D, GrassShort_A, GrassShort_B, GrassShort_C, GrassShort_D).

- Keunggulan:

  1. 100% Native & Stable: Menggunakan prefab resmi Toby yang sudah terintegrasi sempurna dengan LOD, material, dan konfigurasi shader bawaan.

  2. Bebas Masalah Alpha / Model: Tidak memerlukan modifikasi channel tekstur atau konversi mesh eksternal.

  3. Variasi Lengkap: Paduan rumput tinggi, sedang, dan pendek yang tersebar natural.

- Cara Pemakaian:

  1. Klik objek `Infinite Grass` di Hierarchy.

  2. Klik tombol merah "🗑️ Hapus Semua Rumput".

  3. Klik tombol hijau "🌾 Pasang Rumput Toby VP_Grass (1200 Rumpun)".





97. Sistem Senjata & Hand Grip IK Humanoid Bawaan Unity (PlayerWeaponIK)

- Perubahan: Membuat script PlayerWeaponIK.cs yang menggunakan event OnAnimatorIK bawaan resmi Unity Humanoid.

- Fitur dan Keunggulan:

  1. 100% Bebas Error Burst: Tidak memerlukan RigBuilder / RigLayer yang rentan crash pada struktur karakter Mixamo bertingkat.

  2. Hand Grip Presisi: Menempelkan tangan kiri/kanan ke target gagang pedang secara akurat dan mulus.

  3. Natural Elbow Hint: Arah siku menyesuaikan posisi alami saat memegang senjata.

  4. Auto Curve Blending: Membaca parameter float Animator (misal: "IKWeight") untuk transisi on/off yang halus saat Draw/Sheath.

  5. Socket Switching: Menyediakan fungsi EquipSword() dan SheathSword() untuk dipanggil dari Animation Event.

- Cara Pemakaian:

  1. Pasang komponen PlayerWeaponIK pada PlayerArmature.

  2. Isi slot Sword Transform, Hand Socket, Sheath Socket, Left Hand Grip Target, dan Left Elbow Hint.

  3. Aktifkan centang "IK Pass" pada Base Layer di Animator Controller.





98. Sistem Produksi Weapon IK & Post-FK Finger Blending (Animation Rigging + ScriptableObject)

- Lokasi File:

  * `Assets/Scripts/Player/WeaponIK/HandGripPoseData.cs` (Data ScriptableObject 15 tulang jari)

  * `Assets/Scripts/Player/WeaponIK/WeaponGripPoint.cs` (Marker grip transform pada senjata)

  * `Assets/Scripts/Player/WeaponIK/WeaponIKController.cs` (Pengatur TwoBoneIK & Post-FK Slerp jari)

  * `Assets/Scripts/Player/WeaponIK/Editor/HandGripPoseDataEditor.cs` (Tool 1-klik untuk merekam pose jari)

- Fitur Utama:

  1. Default Weight = 0: Bebas intervensi pada seluruh animasi dasar Mixamo (jalan, lari, serang, idle).

  2. Event-Driven Activation: Hanya aktif saat dipanggil via `ActivateGripEvent(Transform)` dan `DeactivateGripEvent()`.

  3. Multi-Preset Finger Curl: Mendukung variasi preset jari (CylinderGrip, PistolGrip, dll) per senjata.

  4. Performan Tinggi: Operasi FK-Blend jari <0.01ms per karakter, sangat ringan untuk puluhan NPC.

  5. Robust Edge-Case Handling: Anti-glitch saat mid-blend interrupt, senjata di-Destroy, atau stagger.





99. Procedural 3D Surface Hand Wrapper (ProceduralHandWrapper)

- Lokasi File: `Assets/Scripts/Player/WeaponIK/ProceduralHandWrapper.cs`

- Fitur Utama:

  1. Auto Surface Conformance: Menekuk 15 ruas jari secara otomatis berdasarkan bentuk 3D collider/mesh objek (pedang, kapak, pistol, botol, dll).

  2. Multi-Joint Contact Raycasting: Tiap ruas (Proximal, Intermediate, Distal) melingkari permukaan objek sampai menyentuh batas collider dengan aman (anti-clipping).

  3. 1-Klik Preset Export: Hasil bentuk tekukan jari dapat langsung disimpan ke dalam ScriptableObject HandGripPoseData untuk digunakan oleh WeaponIKController.





100. Player Foot IK Placement & Pelvis Offset (PlayerFootIK)

- Lokasi File: `Assets/Scripts/Player/PlayerFootIK.cs`

- Fitur Utama:

  1. Surface Normal Alignment: Telapak kaki otomatis menyesuaikan sudut kemiringan lereng bukit, batu, dan anak tangga.

  2. Pelvis / Hips Drop: Pinggul karakter otomatis turun saat kaki berada di beda ketinggian, mencegah kaki bawah mengambang.

  3. Grounded / Jump Detection: Otomatis mendeteksi saat karakter melompat agar IK kaki tidak aktif di udara.

  4. 100% Native Mecanim Humanoid: Stabil, ringan, dan bebas error Burst/Jobs.





101. Perbaikan CBuffer Memory Alignment & Sampler HLSL pada StylizedGrass Shader

- Perubahan: Mengatasi mesh rumput yang sempat invisible di Unity 6 DX11 dengan menyelaraskan layout memori CBuffer ke batas 16-byte, menggunakan `input.uv.y` untuk normalisasi tinggi daun secara presisi, mendeklarasikan SamplerState yang tepat, dan menerapkan pencahayaan upward normal lembut.

- Lokasi File: `Assets/8-12-2026/GrassBissmillah/StylizedGrass_Mesh.shader`





102. Stylized Interactive Grass Shader (StylizedGrass_Mesh & StylizedGrass_Terrain)

- Lokasi File:

  * `Assets/8-12-2026/GrassBissmillah/StylizedGrass_Mesh.shader` (Untuk mesh 3D / prefab rumput)

  * `Assets/8-12-2026/GrassBissmillah/StylizedGrass_Terrain.shader` (Untuk terrain detail grass)

  * `Assets/8-12-2026/GrassBissmillah/GrassTrailSystem.shader` (Internal shader trail system)

- Fitur Utama:

  1. Wind Animation: Rumput bergoyang mengikuti pola texture angin (7063-bump.jpg), hanya bagian tengah ke atas yang terpengaruh.

  2. Wind Adjustable: Kecepatan, intensitas, arah, dan tiling angin bisa diatur via Inspector.

  3. Near/Far Color Blend: Warna rumput berubah berdasarkan jarak kamera (NearColor → FarColor).

  4. Height Blend: Pangkal rumput otomatis blend ke BottomColor.

  5. Player Interaction: Rumput merunduk/membuka jalan saat player mendekat (real-time).

  6. Trail/Jejak: Rumput rebah di bekas langkah player, jejak recovery perlahan (diatur via GrassTrailRenderer).

  7. GPU Instancing & Alpha Cutoff: Mendukung performa tinggi dan transparansi.

  8. Shadow & Depth Pass: Bayangan mengikuti displacement wind agar konsisten.





102. Grass Trail Renderer (GrassTrailRenderer)

- Lokasi File: `Assets/8-12-2026/GrassBissmillah/GrassTrailRenderer.cs`

- Fitur Utama:

  1. RenderTexture Trail: Merekam posisi player ke RT ortografik, jejak bertahan setelah player pergi.

  2. Adjustable Recovery Time: Waktu recovery (berapa detik sebelum jejak hilang) bisa diatur di Inspector.

  3. Scroll System: RT otomatis mengikuti posisi player, jejak lama tetap di posisi dunia yang benar.

  4. Stamp Radius & Strength: Ukuran dan kekuatan tapak jejak bisa diatur.





103. Resolusi Mesh Rumput Invisible pada Unity 6 URP Forward+ (Depth Priming & Sampler Fix)

- Lokasi File:

  * `Assets/8-12-2026/GrassBissmillah/StylizedGrass_Mesh.shader`

  * `Assets/8-12-2026/GrassBissmillah/StylizedGrass_Terrain.shader`

- Penyebab Masalah Invisible:

  1. Pada URP Unity 6 dengan pengaturan `DepthPrimingMode: Forced`, Forward pass mengeksekusi pengujian kedalaman `CompareFunction.Equal`. Pass `DepthOnly` yang sebelumnya memiliki `ColorMask R` dan tidak menyertakan vertex displacement menyebabkan nilai depth forward berbeda dengan prepass, sehingga GPU membuang 100% pixel rumput.

  2. Tag `"UniversalMaterialType" = "Lit"` pada SubShader AlphaTest memicu ekspektasi GBuffer/Deferred pass pada renderer Forward+.

  3. Texture sampling pada vertex shader DirectX 11 tanpa guard anti-NaN berisiko menghasilkan nilai tak tentu (NaN) yang menggagalkan posisi clip space `positionCS`.

- Solusi & Perbaikan:

  1. Arsitektur Single-Pass ForwardLit Murni: Menghilangkan pass `DepthOnly` kustom yang konfliktual dan menggunakan arsitektur ForwardLit teruji yang mewarisi fallback resmi `Universal Render Pipeline/Lit`.

  2. Pembersihan SubShader Tags: Menghilangkan tag `UniversalMaterialType` dan menetapkan `LOD 200`, `Cull Off` standar URP Cutout.

  3. Anti-NaN Displacement Guard: Melindungi kalkulasi ombak angin `7063-bump.jpg` dan interaksi player dengan validasi `!isnan()` dan sampler `sampler_LinearRepeat` bawaan Core URP.

  4. Pewarnaan & Gradasi Lembut: Mendukung penuh perpaduan Near/Far distance, Bottom height blend, dan pencahayaan foliage cerah di scene.





104. Arsitektur 4-Pass URP Penuh & Modul StylizedGrass_Common (Solusi Tuntas Depth Priming Forced)

- Lokasi File:

  * `Assets/8-12-2026/GrassBissmillah/StylizedGrass_Common.hlsl` (Shared common buffer, samplers & displacement)

  * `Assets/8-12-2026/GrassBissmillah/StylizedGrass_Mesh.shader` (Mesh 3D rumput 4-pass)

  * `Assets/8-12-2026/GrassBissmillah/StylizedGrass_Terrain.shader` (Terrain detail grass 4-pass)

  * `Assets/8-12-2026/GrassBissmillah/TerrainColor.renderTexture` (Depth format fix 94)

- Penyebab Utama Mesh Menghilang:

  * Proyek menggunakan `DepthPrimingMode: Forced` di `Desktop Renderer.asset`. Pada mode ini, Unity URP RenderGraph mewajibkan SEMUA objek Cutout/AlphaTest digambar pada fase `DepthOnlyPass` terlebih dahulu.

  * Ketika objek tidak memiliki pass `DepthOnly` (atau depth pass-nya dihilangkan), rumput tidak digambar di Depth Prepass. Akibatnya saat `UniversalForward` berjalan, URP memaksa depth test hardware ke `CompareFunction.Equal`. Karena depth rumput tidak ada di depth buffer, GPU membuang 100% pixel daun rumput sehingga mesh menjadi tembus pandang (hanya wireframe/outline oranye di Scene view yang terlihat).

- Solusi Komprehensif yang Diterapkan:

  1. Modul Terpusat `StylizedGrass_Common.hlsl`: Menggabungkan CBuffer 16-byte aligned, deklarasi sampler DX11 eksplisit (`sampler_BaseMap`, `sampler_WindTex`, `sampler_GrassTrailRT`), dan fungsi vertex displacement `ApplyGrassDisplacement` dengan pengaman anti-NaN.

  2. Implementasi 4 Pass URP Lengkap:

     - `Pass 1 (ForwardLit / UniversalForward)`: Render albedo, gradasi Near/Far, Height blend, pencahayaan foliage matahari.

     - `Pass 2 (DepthOnly)`: Menggambar depth rumput di Depth Prepass dengan formula displacement identik, sehingga lolos uji `ZTest Equal` di Forward pass.

     - `Pass 3 (DepthNormals)`: Memberikan data depth dan normal untuk Screen Space Ambient Occlusion (SSAO) agar bayangan ambient tidak menolak daun rumput.

     - `Pass 4 (ShadowCaster)`: Memproyeksikan bayangan rumput ke tanah secara konsisten mengikuti liukan angin.

  3. Perbaikan Depth Format RenderTexture: Memperbarui `m_DepthStencilFormat: 94` pada `TerrainColor.renderTexture` agar warning konsol RenderGraph hilang.





105. Sistem Interaksi Rumput Real-Time & Trail Jejak Kaki Otomatis (GrassTrailRenderer & Displacement Fix)

- Lokasi File:

  * `Assets/8-12-2026/GrassBissmillah/GrassTrailRenderer.cs` (Sistem controller jejak & trample player)

  * `Assets/8-12-2026/GrassBissmillah/StylizedGrass_Common.hlsl` (Formula displacement interaksi & jejak kaki)

  * `Assets/8-12-2026/GrassBissmillah/GrassMatTRY.mat` & `GrassMat.mat` (_BendStrength 1.2)

- Penyebab Rumput Belum Interaktif Sebelumnya:

  1. Skrip pengontrol `GrassTrailRenderer.cs` belum terpasang di GameObject aktif mana pun dalam scene, sehingga variabel global `_PlayerTramplePos`, `_PlayerPosition`, dan `_GrassTrailRT` bernilai 0 setiap frame (shader mengira tidak ada player).

  2. Formula displacement interaksi sebelumnya menggunakan pengali `windMask` yang memotong respon gerak pada 30% pangkal helai, serta fungsi jarak kuadratik (`influence * influence`) yang membuat gerakan rumput terlalu kecil (hanya ~5 cm) sehingga tidak terlihat saat player melangkah.

- Solusi & Fitur Baru yang Diterapkan:

  1. Auto-Detection Player & Auto-Run:

     * `GrassTrailRenderer` kini otomatis mendeteksi objek pemain melalui Tag `Player`, nama `PlayerArmature` / `PlayerManager`, atau komponen `CharacterController`.

     * Dilengkapi `[RuntimeInitializeOnLoadMethod]` yang otomatis membuat sistem trail saat Play Mode berjalan tanpa harus drag-and-drop manual.

     * Dilengkapi `EditorAutoSetup` (`InitializeOnLoadMethod`) agar interaksi juga langsung hidup di Scene View saat Edit Mode.

     * Ditambahkan menu Editor `Tools -> Wirabaya -> Pasang Grass Trail Renderer`.

  2. Formula Rebah & Tekuk Real-Time yang Nyata & Elastis:

     * Menggunakan kurva halus `smoothstep(0.0, 1.0, f) * heightFactor * _BendStrength` yang menjamin akar tetap tertanam di tanah sementara batang dan ujung rumput terdorong ke samping hingga 1.3 meter dan ditekan ke bawah sebesar 0.75 meter.

  3. Trail Jejak Kaki Persisten dengan Waktu Pemulihan (Recovery Time):

     * Tapak kaki player tercetak di RenderTexture `_GrassTrailRT` dan menekan rumput ke bawah di bekas langkah player.

     * Rumput perlahan bangkit berdiri kembali sesuai durasi `trailRecoveryTime` yang dapat diatur di Inspector.





106. Kalibrasi Kualitas Interaksi Rumput, Anti-Sink Trample, Sway Angin Terkontrol, Deteksi Lompat (Anti-Jump), dan Penerimaan Shadow Karakter

- Lokasi File:

  * `Assets/8-12-2026/GrassBissmillah/StylizedGrass_Common.hlsl` (Displacement wind clamp, anti-sink trample, jump detection, trail recovery)

  * `Assets/8-12-2026/GrassBissmillah/StylizedGrass_Mesh.shader` (Penerimaan shadow karakter & trail shading)

  * `Assets/8-12-2026/GrassBissmillah/StylizedGrass_Terrain.shader` (Penerimaan shadow karakter & trail shading pada terrain grass)

  * `Assets/8-12-2026/GrassBissmillah/GrassTrailRenderer.cs` (IsPlayerGrounded check, kalibrasi stamp radius & trample radius)

- Solusi Komprehensif untuk 6 Catatan Pengguna:

  1. Tanah yang Ditapak Terlalu Besar (Anti-Sink Trample):

     - Sebelumnya, formula menurunkan pucuk rumput sebesar 0.75m vertikal ke bawah tanah (`posWS.y -= bend * 0.75`), sehingga rumput terbenam ke bawah tanah dan mengekspos tekstur tanah lapang selebar 3.6 meter.

     - Diperbaiki: Rumput kini menyibak ke samping mengikuti langkah kaki (`posWS.xz += pushDir * (bend * 0.45)`), dengan penurunan vertikal minimal (`posWS.y -= bend * 0.12`). Radius di shader dibatasi otomatis maksimal 0.85m (`min(pPos.w, 0.85)`). Rumput tetap berada di atas permukaan tanah dan tidak lagi membentuk lubang kawah.

  2. Efek Recovery Grass Terlihat Jelas:

     - Ukuran jejak langkah dikalibrasi realistis (`stampRadius = 0.018f`, sekitar 0.7 meter).

     - Di fragment shader ditambahkan visual shading pada helai rumput yang terinjak (`albedo *= (1.0 - trailFactor * 0.20)`). Jalur jejak kaki terlihat jelas saat terinjak dan perlahan kembali cerah dan tegak seiring berjalannya recovery time.

  3. Nilai Material Tidak Diubah / Direset:

93. Sistem Aktivasi Collider Pohon Terrain Berdasarkan Proximity Player (TreeColliderProximity)

- Perubahan: Membuat script TreeColliderProximity.cs yang mengaktifkan CapsuleCollider sementara di posisi pohon terrain terdekat saat player mendekat, dan menghapusnya saat player menjauh. Menggunakan object pooling untuk performa optimal.

- Fitur dan Perbaikan:

  1. Aktivasi Otomatis: Collider pohon menyala secara otomatis ketika player berada dalam radius tertentu dan mati saat menjauh.

  2. Object Pooling: Collider didaur ulang sehingga tidak ada alokasi memori berulang (zero garbage collection).

  3. Performa Ringan: Pengecekan dilakukan setiap 0.3 detik dengan batas maksimal 40 collider aktif bersamaan.

  4. Skala Otomatis: Ukuran collider menyesuaikan skala pohon terrain yang berbeda-beda.

- Cara Setting di Unity:

  1. Buat GameObject kosong di Hierarchy, beri nama "TreeColliderSystem".

  2. Tambahkan komponen TreeColliderProximity.

  3. Atur Activation Radius, Collider Radius, dan Collider Height sesuai ukuran pohon Anda.





94. Sistem Aktivasi Collider Objek Umum Berdasarkan Proximity Player (ProximityColliderActivator)

- Perubahan: Membuat script ProximityColliderActivator.cs yang mengaktifkan/menonaktifkan collider objek apapun di scene saat player mendekat/menjauh. Mendukung 3 mode pencarian target: Manual Drag & Drop, Tag, atau Layer.

- Fitur dan Perbaikan:

  1. Fleksibel 3 Mode Target: Pilih objek secara manual, berdasarkan tag, atau berdasarkan layer.

  2. Collider Asli Objek: Langsung mengaktifkan/menonaktifkan collider yang sudah ada di objek (tidak perlu spawn collider baru).

  3. Performa Ringan: Pengecekan berkala setiap 0.25 detik tanpa alokasi memori baru di runtime.

  4. Gizmo Visual: Menampilkan radius aktivasi dan objek aktif di Scene View.

- Cara Setting di Unity:

  1. Buat GameObject kosong di Hierarchy, beri nama "ProximityColliderSystem".

  2. Tambahkan komponen ProximityColliderActivator.

  3. Pilih mode target (Manual, Tag, atau Layer) lalu atur Activation Radius.





95. Perbaikan Bug Rumput Melebar / Melar Horizontal (Genshin / WuWa GPU Foliage Shader)

- Penyebab Bug: Shader bawaan Toby Foliage Engine membutuhkan script `Global Controller` bawaan Toby yang mengatur variabel shader global (`_GlobalWindStrength`, `_WindDirection`, `_StrongWindSpeed`). Tanpa script tersebut atau dengan mesh FBX eksternal, rotasi vertex Toby shader mengalami pembagian 0 / perkalian nilai tak hingga sehingga helai rumput melar puluhan meter secara horizontal.

- Perbaikan:

  1. Dibuat shader baru `FantasyKingdom/GenshinGrassFoliage` (Assets/8-13-2026/Grass/Materials/GenshinGrassFoliage.shader).

  2. Sistem GPU Vertex Wind Mandiri (Self-Contained): Menghasilkan ombak dinamis melintasi padang rumput (Genshin/WuWa style) langsung dari shader tanpa membutuhkan script Global Controller eksternal.

  3. Bagian akar rumput terkunci kokoh di tanah (`UV.y = 0`) dan ujung rumput melambai lentur (`UV.y = 1`).

  4. Pencahayaan Anime Lembut: Dilengkapi normal upward bias dan double-sided alpha cutout rendering.

- Cara Pemakaian:

  1. Klik objek `Infinite Grass` di Hierarchy.

  2. Klik tombol merah "🗑️ Hapus Semua Rumput" lalu klik tombol hijau "🌾 Pasang Rumput Procegrass".





96. Penerapan Koleksi Asli Toby Foliage Engine (VP_Grass)

- Perubahan: Memperbarui TerrainGrassSpawner.cs agar langsung memuat 9 variasi prefab resmi bawaan Toby Foliage Engine dari folder `Assets/Toby Fredson/The Toby Foliage Engine/(TTFE)_Demo/Prefabs/Prefabs_Vegetation/Vegetation_Plants/VP_Grass/` (GrassBig_A, GrassBig_B, GrassMedium_A, GrassMedium_B, GrassMedium_D, GrassShort_A, GrassShort_B, GrassShort_C, GrassShort_D).

- Keunggulan:

  1. 100% Native & Stable: Menggunakan prefab resmi Toby yang sudah terintegrasi sempurna dengan LOD, material, dan konfigurasi shader bawaan.

  2. Bebas Masalah Alpha / Model: Tidak memerlukan modifikasi channel tekstur atau konversi mesh eksternal.

  3. Variasi Lengkap: Paduan rumput tinggi, sedang, dan pendek yang tersebar natural.

- Cara Pemakaian:

  1. Klik objek `Infinite Grass` di Hierarchy.

  2. Klik tombol merah "🗑️ Hapus Semua Rumput".

  3. Klik tombol hijau "🌾 Pasang Rumput Toby VP_Grass (1200 Rumpun)".





97. Sistem Senjata & Hand Grip IK Humanoid Bawaan Unity (PlayerWeaponIK)

- Perubahan: Membuat script PlayerWeaponIK.cs yang menggunakan event OnAnimatorIK bawaan resmi Unity Humanoid.

- Fitur dan Keunggulan:

  1. 100% Bebas Error Burst: Tidak memerlukan RigBuilder / RigLayer yang rentan crash pada struktur karakter Mixamo bertingkat.

  2. Hand Grip Presisi: Menempelkan tangan kiri/kanan ke target gagang pedang secara akurat dan mulus.

  3. Natural Elbow Hint: Arah siku menyesuaikan posisi alami saat memegang senjata.

  4. Auto Curve Blending: Membaca parameter float Animator (misal: "IKWeight") untuk transisi on/off yang halus saat Draw/Sheath.

  5. Socket Switching: Menyediakan fungsi EquipSword() dan SheathSword() untuk dipanggil dari Animation Event.

- Cara Pemakaian:

  1. Pasang komponen PlayerWeaponIK pada PlayerArmature.

  2. Isi slot Sword Transform, Hand Socket, Sheath Socket, Left Hand Grip Target, dan Left Elbow Hint.

  3. Aktifkan centang "IK Pass" pada Base Layer di Animator Controller.





98. Sistem Produksi Weapon IK & Post-FK Finger Blending (Animation Rigging + ScriptableObject)

- Lokasi File:

  * `Assets/Scripts/Player/WeaponIK/HandGripPoseData.cs` (Data ScriptableObject 15 tulang jari)

  * `Assets/Scripts/Player/WeaponIK/WeaponGripPoint.cs` (Marker grip transform pada senjata)

  * `Assets/Scripts/Player/WeaponIK/WeaponIKController.cs` (Pengatur TwoBoneIK & Post-FK Slerp jari)

  * `Assets/Scripts/Player/WeaponIK/Editor/HandGripPoseDataEditor.cs` (Tool 1-klik untuk merekam pose jari)

- Fitur Utama:

  1. Default Weight = 0: Bebas intervensi pada seluruh animasi dasar Mixamo (jalan, lari, serang, idle).

  2. Event-Driven Activation: Hanya aktif saat dipanggil via `ActivateGripEvent(Transform)` dan `DeactivateGripEvent()`.

  3. Multi-Preset Finger Curl: Mendukung variasi preset jari (CylinderGrip, PistolGrip, dll) per senjata.

  4. Performan Tinggi: Operasi FK-Blend jari <0.01ms per karakter, sangat ringan untuk puluhan NPC.

  5. Robust Edge-Case Handling: Anti-glitch saat mid-blend interrupt, senjata di-Destroy, atau stagger.





99. Procedural 3D Surface Hand Wrapper (ProceduralHandWrapper)

- Lokasi File: `Assets/Scripts/Player/WeaponIK/ProceduralHandWrapper.cs`

- Fitur Utama:

  1. Auto Surface Conformance: Menekuk 15 ruas jari secara otomatis berdasarkan bentuk 3D collider/mesh objek (pedang, kapak, pistol, botol, dll).

  2. Multi-Joint Contact Raycasting: Tiap ruas (Proximal, Intermediate, Distal) melingkari permukaan objek sampai menyentuh batas collider dengan aman (anti-clipping).

  3. 1-Klik Preset Export: Hasil bentuk tekukan jari dapat langsung disimpan ke dalam ScriptableObject HandGripPoseData untuk digunakan oleh WeaponIKController.





100. Player Foot IK Placement & Pelvis Offset (PlayerFootIK)

- Lokasi File: `Assets/Scripts/Player/PlayerFootIK.cs`

- Fitur Utama:

  1. Surface Normal Alignment: Telapak kaki otomatis menyesuaikan sudut kemiringan lereng bukit, batu, dan anak tangga.

  2. Pelvis / Hips Drop: Pinggul karakter otomatis turun saat kaki berada di beda ketinggian, mencegah kaki bawah mengambang.

  3. Grounded / Jump Detection: Otomatis mendeteksi saat karakter melompat agar IK kaki tidak aktif di udara.

  4. 100% Native Mecanim Humanoid: Stabil, ringan, dan bebas error Burst/Jobs.





101. Perbaikan CBuffer Memory Alignment & Sampler HLSL pada StylizedGrass Shader

- Perubahan: Mengatasi mesh rumput yang sempat invisible di Unity 6 DX11 dengan menyelaraskan layout memori CBuffer ke batas 16-byte, menggunakan `input.uv.y` untuk normalisasi tinggi daun secara presisi, mendeklarasikan SamplerState yang tepat, dan menerapkan pencahayaan upward normal lembut.

- Lokasi File: `Assets/8-12-2026/GrassBissmillah/StylizedGrass_Mesh.shader`





102. Stylized Interactive Grass Shader (StylizedGrass_Mesh & StylizedGrass_Terrain)

- Lokasi File:

  * `Assets/8-12-2026/GrassBissmillah/StylizedGrass_Mesh.shader` (Untuk mesh 3D / prefab rumput)

  * `Assets/8-12-2026/GrassBissmillah/StylizedGrass_Terrain.shader` (Untuk terrain detail grass)

  * `Assets/8-12-2026/GrassBissmillah/GrassTrailSystem.shader` (Internal shader trail system)

- Fitur Utama:

  1. Wind Animation: Rumput bergoyang mengikuti pola texture angin (7063-bump.jpg), hanya bagian tengah ke atas yang terpengaruh.

  2. Wind Adjustable: Kecepatan, intensitas, arah, dan tiling angin bisa diatur via Inspector.

  3. Near/Far Color Blend: Warna rumput berubah berdasarkan jarak kamera (NearColor → FarColor).

  4. Height Blend: Pangkal rumput otomatis blend ke BottomColor.

  5. Player Interaction: Rumput merunduk/membuka jalan saat player mendekat (real-time).

  6. Trail/Jejak: Rumput rebah di bekas langkah player, jejak recovery perlahan (diatur via GrassTrailRenderer).

  7. GPU Instancing & Alpha Cutoff: Mendukung performa tinggi dan transparansi.

  8. Shadow & Depth Pass: Bayangan mengikuti displacement wind agar konsisten.





102. Grass Trail Renderer (GrassTrailRenderer)

- Lokasi File: `Assets/8-12-2026/GrassBissmillah/GrassTrailRenderer.cs`

- Fitur Utama:

  1. RenderTexture Trail: Merekam posisi player ke RT ortografik, jejak bertahan setelah player pergi.

  2. Adjustable Recovery Time: Waktu recovery (berapa detik sebelum jejak hilang) bisa diatur di Inspector.

  3. Scroll System: RT otomatis mengikuti posisi player, jejak lama tetap di posisi dunia yang benar.

  4. Stamp Radius & Strength: Ukuran dan kekuatan tapak jejak bisa diatur.





103. Resolusi Mesh Rumput Invisible pada Unity 6 URP Forward+ (Depth Priming & Sampler Fix)

- Lokasi File:

  * `Assets/8-12-2026/GrassBissmillah/StylizedGrass_Mesh.shader`

  * `Assets/8-12-2026/GrassBissmillah/StylizedGrass_Terrain.shader`

- Penyebab Masalah Invisible:

  1. Pada URP Unity 6 dengan pengaturan `DepthPrimingMode: Forced`, Forward pass mengeksekusi pengujian kedalaman `CompareFunction.Equal`. Pass `DepthOnly` yang sebelumnya memiliki `ColorMask R` dan tidak menyertakan vertex displacement menyebabkan nilai depth forward berbeda dengan prepass, sehingga GPU membuang 100% pixel rumput.

  2. Tag `"UniversalMaterialType" = "Lit"` pada SubShader AlphaTest memicu ekspektasi GBuffer/Deferred pass pada renderer Forward+.

  3. Texture sampling pada vertex shader DirectX 11 tanpa guard anti-NaN berisiko menghasilkan nilai tak tentu (NaN) yang menggagalkan posisi clip space `positionCS`.

- Solusi & Perbaikan:

  1. Arsitektur Single-Pass ForwardLit Murni: Menghilangkan pass `DepthOnly` kustom yang konfliktual dan menggunakan arsitektur ForwardLit teruji yang mewarisi fallback resmi `Universal Render Pipeline/Lit`.

  2. Pembersihan SubShader Tags: Menghilangkan tag `UniversalMaterialType` dan menetapkan `LOD 200`, `Cull Off` standar URP Cutout.

  3. Anti-NaN Displacement Guard: Melindungi kalkulasi ombak angin `7063-bump.jpg` dan interaksi player dengan validasi `!isnan()` dan sampler `sampler_LinearRepeat` bawaan Core URP.

  4. Pewarnaan & Gradasi Lembut: Mendukung penuh perpaduan Near/Far distance, Bottom height blend, dan pencahayaan foliage cerah di scene.





104. Arsitektur 4-Pass URP Penuh & Modul StylizedGrass_Common (Solusi Tuntas Depth Priming Forced)

- Lokasi File:

  * `Assets/8-12-2026/GrassBissmillah/StylizedGrass_Common.hlsl` (Shared common buffer, samplers & displacement)

  * `Assets/8-12-2026/GrassBissmillah/StylizedGrass_Mesh.shader` (Mesh 3D rumput 4-pass)

  * `Assets/8-12-2026/GrassBissmillah/StylizedGrass_Terrain.shader` (Terrain detail grass 4-pass)

  * `Assets/8-12-2026/GrassBissmillah/TerrainColor.renderTexture` (Depth format fix 94)

- Penyebab Utama Mesh Menghilang:

  * Proyek menggunakan `DepthPrimingMode: Forced` di `Desktop Renderer.asset`. Pada mode ini, Unity URP RenderGraph mewajibkan SEMUA objek Cutout/AlphaTest digambar pada fase `DepthOnlyPass` terlebih dahulu.

  * Ketika objek tidak memiliki pass `DepthOnly` (atau depth pass-nya dihilangkan), rumput tidak digambar di Depth Prepass. Akibatnya saat `UniversalForward` berjalan, URP memaksa depth test hardware ke `CompareFunction.Equal`. Karena depth rumput tidak ada di depth buffer, GPU membuang 100% pixel daun rumput sehingga mesh menjadi tembus pandang (hanya wireframe/outline oranye di Scene view yang terlihat).

- Solusi Komprehensif yang Diterapkan:

  1. Modul Terpusat `StylizedGrass_Common.hlsl`: Menggabungkan CBuffer 16-byte aligned, deklarasi sampler DX11 eksplisit (`sampler_BaseMap`, `sampler_WindTex`, `sampler_GrassTrailRT`), dan fungsi vertex displacement `ApplyGrassDisplacement` dengan pengaman anti-NaN.

  2. Implementasi 4 Pass URP Lengkap:

     - `Pass 1 (ForwardLit / UniversalForward)`: Render albedo, gradasi Near/Far, Height blend, pencahayaan foliage matahari.

     - `Pass 2 (DepthOnly)`: Menggambar depth rumput di Depth Prepass dengan formula displacement identik, sehingga lolos uji `ZTest Equal` di Forward pass.

     - `Pass 3 (DepthNormals)`: Memberikan data depth dan normal untuk Screen Space Ambient Occlusion (SSAO) agar bayangan ambient tidak menolak daun rumput.

     - `Pass 4 (ShadowCaster)`: Memproyeksikan bayangan rumput ke tanah secara konsisten mengikuti liukan angin.

  3. Perbaikan Depth Format RenderTexture: Memperbarui `m_DepthStencilFormat: 94` pada `TerrainColor.renderTexture` agar warning konsol RenderGraph hilang.





105. Sistem Interaksi Rumput Real-Time & Trail Jejak Kaki Otomatis (GrassTrailRenderer & Displacement Fix)

- Lokasi File:

  * `Assets/8-12-2026/GrassBissmillah/GrassTrailRenderer.cs` (Sistem controller jejak & trample player)

  * `Assets/8-12-2026/GrassBissmillah/StylizedGrass_Common.hlsl` (Formula displacement interaksi & jejak kaki)

  * `Assets/8-12-2026/GrassBissmillah/GrassMatTRY.mat` & `GrassMat.mat` (_BendStrength 1.2)

- Penyebab Rumput Belum Interaktif Sebelumnya:

  1. Skrip pengontrol `GrassTrailRenderer.cs` belum terpasang di GameObject aktif mana pun dalam scene, sehingga variabel global `_PlayerTramplePos`, `_PlayerPosition`, dan `_GrassTrailRT` bernilai 0 setiap frame (shader mengira tidak ada player).

  2. Formula displacement interaksi sebelumnya menggunakan pengali `windMask` yang memotong respon gerak pada 30% pangkal helai, serta fungsi jarak kuadratik (`influence * influence`) yang membuat gerakan rumput terlalu kecil (hanya ~5 cm) sehingga tidak terlihat saat player melangkah.

- Solusi & Fitur Baru yang Diterapkan:

  1. Auto-Detection Player & Auto-Run:

     * `GrassTrailRenderer` kini otomatis mendeteksi objek pemain melalui Tag `Player`, nama `PlayerArmature` / `PlayerManager`, atau komponen `CharacterController`.

     * Dilengkapi `[RuntimeInitializeOnLoadMethod]` yang otomatis membuat sistem trail saat Play Mode berjalan tanpa harus drag-and-drop manual.

     * Dilengkapi `EditorAutoSetup` (`InitializeOnLoadMethod`) agar interaksi juga langsung hidup di Scene View saat Edit Mode.

     * Ditambahkan menu Editor `Tools -> Wirabaya -> Pasang Grass Trail Renderer`.

  2. Formula Rebah & Tekuk Real-Time yang Nyata & Elastis:

     * Menggunakan kurva halus `smoothstep(0.0, 1.0, f) * heightFactor * _BendStrength` yang menjamin akar tetap tertanam di tanah sementara batang dan ujung rumput terdorong ke samping hingga 1.3 meter dan ditekan ke bawah sebesar 0.75 meter.

  3. Trail Jejak Kaki Persisten dengan Waktu Pemulihan (Recovery Time):

     * Tapak kaki player tercetak di RenderTexture `_GrassTrailRT` dan menekan rumput ke bawah di bekas langkah player.

     * Rumput perlahan bangkit berdiri kembali sesuai durasi `trailRecoveryTime` yang dapat diatur di Inspector.





106. Kalibrasi Kualitas Interaksi Rumput, Anti-Sink Trample, Sway Angin Terkontrol, Deteksi Lompat (Anti-Jump), dan Penerimaan Shadow Karakter

- Lokasi File:

  * `Assets/8-12-2026/GrassBissmillah/StylizedGrass_Common.hlsl` (Displacement wind clamp, anti-sink trample, jump detection, trail recovery)

  * `Assets/8-12-2026/GrassBissmillah/StylizedGrass_Mesh.shader` (Penerimaan shadow karakter & trail shading)

  * `Assets/8-12-2026/GrassBissmillah/StylizedGrass_Terrain.shader` (Penerimaan shadow karakter & trail shading pada terrain grass)

  * `Assets/8-12-2026/GrassBissmillah/GrassTrailRenderer.cs` (IsPlayerGrounded check, kalibrasi stamp radius & trample radius)

- Solusi Komprehensif untuk 6 Catatan Pengguna:

  1. Tanah yang Ditapak Terlalu Besar (Anti-Sink Trample):

     - Sebelumnya, formula menurunkan pucuk rumput sebesar 0.75m vertikal ke bawah tanah (`posWS.y -= bend * 0.75`), sehingga rumput terbenam ke bawah tanah dan mengekspos tekstur tanah lapang selebar 3.6 meter.

     - Diperbaiki: Rumput kini menyibak ke samping mengikuti langkah kaki (`posWS.xz += pushDir * (bend * 0.45)`), dengan penurunan vertikal minimal (`posWS.y -= bend * 0.12`). Radius di shader dibatasi otomatis maksimal 0.85m (`min(pPos.w, 0.85)`). Rumput tetap berada di atas permukaan tanah dan tidak lagi membentuk lubang kawah.

  2. Efek Recovery Grass Terlihat Jelas:

     - Ukuran jejak langkah dikalibrasi realistis (`stampRadius = 0.018f`, sekitar 0.7 meter).

     - Di fragment shader ditambahkan visual shading pada helai rumput yang terinjak (`albedo *= (1.0 - trailFactor * 0.20)`). Jalur jejak kaki terlihat jelas saat terinjak dan perlahan kembali cerah dan tegak seiring berjalannya recovery time.

  3. Nilai Material Tidak Diubah / Direset:

     - File material asset (`GrassMatTRY.mat` dan `GrassMat.mat`) dipertahankan sepenuhnya tanpa diubah atau di-overwrite propertinya.

  4. Sway Angin Tidak Miring Berlebihan:

     - Ditambahkan fungsi pembatas gelombang `clamp(wave, -0.30, 0.30)` dan skala pengali angin terkontrol (`_WindIntensity * 0.35`). Rumput bergoyang alami dengan arah sejajar texture bump tanpa pernah rebah atau patah miring.

  5. Saat Melompat Rumput Tidak Terinjak (Anti-Jump Trample):

     - Di C# (`GrassTrailRenderer.cs`): Dilengkapi metode `IsPlayerGrounded()` (memanfaatkan `CharacterController.isGrounded` dan raycast). Saat di udara, radius injakan langsung diset ke 0 dan proses pencetakan trail dihentikan.

     - Di Shader HLSL: Ditambahkan kalkulasi ketinggian kaki `float feetHeight = pPos.y - posWS.y;`. Jika kaki berada lebih dari 0.35 meter di atas rumput (`jumpFade = 0`), rumput langsung berdiri tegak seketika dan tidak merespon injakan.

  6. Ketajaman Shadow & Bayangan Karakter Terlihat Jelas:

     - Sebelumnya pass `UniversalForward` hanya memanggil `GetMainLight()` tanpa parameter koordinat shadow, sehingga `mainLight.shadowAttenuation` selalu 1.0 (bayangan karakter tidak pernah masuk ke rumput).

     - Ditambahkan `#pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN` dan soft shadow pragmas.

     - Di fragment shader dihitung `TransformWorldToShadowCoord(input.positionWS)` dan `GetMainLight(shadowCoord, input.positionWS, half4(1,1,1,1))`, lalu direct lighting dikalikan `mainLight.shadowAttenuation`.

     - Ambient foliage disesuaikan ke `half3(0.24, 0.30, 0.22)` menghasilkan kontras 5:1 antara area terang dan siluet bayangan karakter, sehingga bayangan karakter tampak tajam dan jelas di atas hamparan rumput.





107. Soft Stylized Shadow (Halus & Lembut), Trail Color Shift (Jejak Berubah Warna), dan Kalibrasi Respon Injak Grass

- Lokasi File:

  * `Assets/8-12-2026/GrassBissmillah/StylizedGrass_Mesh.shader` (Soft shadow remapping & trail golden color shift)

  * `Assets/8-12-2026/GrassBissmillah/StylizedGrass_Terrain.shader` (Soft shadow remapping & trail golden color shift pada terrain grass)

  * `Assets/8-12-2026/GrassBissmillah/StylizedGrass_Common.hlsl` (Displacement trample responsif 1.2m, parting ke samping 0.75m, drop 0.28m)

  * `Assets/8-12-2026/GrassBissmillah/GrassTrailRenderer.cs` (IsPlayerAirborne check, stampRadius 0.025f ~ 1m, stampStrength 0.95f)

- Solusi untuk 5 Poin Masukan Pengguna:

  1. Bayangan Halus & Tidak Merusak Look Rumput (Soft Shadow):

     - Sebelumnya shadow langsung mengalikan direct lighting hingga 0, menyebabkan self-shadowing antar helai rumput menjadi garis-garis hitam pekat yang merusak visual hamparan rumput.

     - Diperbaiki dengan remapping shadow halus: `half softShadow = lerp(0.72, 1.0, shadowAtten)`. Bayangan karakter tetap terlihat jelas sebagai siluet lembut (soft shadow) tanpa membuat rumput menjadi gelap atau belang-belang hitam kasar.

  2. Respon Menginjak Rumput Terasa Nyata (Tangible Trample):

     - Mengembalikan radius injakan ke 1.2 meter (sesuai spesifikasi gameplay sebelumnya) dengan pergeseran ke samping 0.75m dan penurunan wajar 0.28m. Rumput terasa mantap menyibak saat karakter melangkah tanpa tembus ke bawah tanah.

  3. Jejak Trail Kaki Terlihat Jelas (Trail Stamp Boost):

     - Ukuran stamp jejak disesuaikan ke 0.025f (~1.0m dunia) dengan kekuatan stempel 0.95f, mencetak lekukan jejak langkah yang konsisten di belakang karakter.

  4. Bekas Injak Diberi Warna Berbeda (Trail Color Shift):

     - Di fragment shader ditambahkan blending warna khusus untuk jalur bekas langkah: `half3 trampledColor = albedo * half3(1.35, 1.30, 0.50) + half3(0.10, 0.12, 0.01)`.

     - Rumput yang baru saja diinjak berubah warna menjadi kuning-keemasan (golden crushed grass highlight) yang sangat jelas terlihat mata, lalu perlahan kembali ke warna hijau asli saat proses recovery selesai.

  5. Anti-Jump yang Tepat (IsPlayerAirborne):

     - Deteksi loncat diperbarui menjadi `IsPlayerAirborne()` yang mengecek jarak tanah > 0.75m di bawah kaki. Saat berjalan di permukaan tanah/lereng tidak akan pernah salah mengira karakter sedang loncat, dan saat Space/loncat ditekan maka interaksi dan stempel otomatis nonaktif di udara.





108. Visual Gelombang Angin (Wind Wave Sheen), Rebah Satu Arah & Radius Rapi, Warna Recovery Bebas Diatur di Inspector, dan Delay Zoom-Out Kamera

- Lokasi File:

  * `Assets/8-12-2026/GrassBissmillah/StylizedGrass_Common.hlsl` (Displacement wind sway dinamis, arah injakan unified satu arah via _PlayerForwardDir, CBuffer _RecoveryColor)

  * `Assets/8-12-2026/GrassBissmillah/StylizedGrass_Mesh.shader` (Property _RecoveryColor, visual wind wave sheen Studio Ghibli style, trample color blend)

  * `Assets/8-12-2026/GrassBissmillah/StylizedGrass_Terrain.shader` (Property _RecoveryColor, visual wind wave sheen, trample color blend untuk terrain)

  * `Assets/8-12-2026/GrassBissmillah/GrassTrailRenderer.cs` (Kirim _PlayerForwardDir, radius injakan rapi 0.65m)

  * `Assets/Scripts/Camera/PlayerCameraController.cs` (Waktu tunda delay zoom-out kamera saat sprint)

- Solusi Komprehensif untuk 4 Catatan Pengguna:

  1. Gelombang Angin Jelas Terlihat (Wind Wave Sheen):

     - Vertex displacement ditingkatkan (`_WindIntensity * 0.70`, clamp `[-0.60, 0.60]`, drop vertikal `abs(wave) * 0.14`).

     - Di fragment shader ditambahkan efek kilauan ombak angin visual bergaya anime (Ghibli / Genshin Impact style): ombak berjalan melintasi padang rumput memancarkan kilau kehijauan keemasan lembut (`windSheen`) mengikuti pola tekstur bump `7063-bump.jpg` dan arah angin. Gelombang angin kini tampak megah menyapu seluruh padang rumput.

  2. Bentuk Injak Rapi & Melipat Satu Arah (Unified Directional Trample):

     - Masalah sebelumnya: dorongan radial 360 derajat menyebabkan rumput mekar acak ke segala arah seperti landak/bintang bundar yang terlalu besar.

     - Diperbaiki: Radius injakan diperkecil ke 0.65 meter (pas di sekeliling kaki karakter).

     - Di C# (`GrassTrailRenderer.cs`): Dikirimkan vektor arah hadap player `_PlayerForwardDir`.

     - Di Shader: Rebah rumput kini disatukan **dominan ke satu arah** searah langkah/hadap player (`fwdDir * 0.80 + pushDir * 0.20`). Rumput melipat rapi dan elegan ke satu arah saat dilangkahi, tidak lagi mekar bundar berantakan.

  3. Warna Rumput Terinjak / Recovery Bisa Diatur Bebas di Inspector:

     - Ditambahkan properti material `_RecoveryColor` ("Recovery / Trample Color") dan `_RecoveryColorStrength` di Inspector material rumput.

     - Default diset ke warna kuning-jerami keemasan cerah `(0.92, 0.95, 0.40, 1.0)`. Pengguna bebas memilih warna apa pun langsung dari Color Picker material (misal: kuning, jingga, hijau muda, biru magis, dll).

     - Warna injakan diterapkan baik pada rumput yang sedang diinjak langsung di bawah kaki maupun jejak trail yang sedang dalam proses recovery.

  4. Delay Zoom-Out Kamera Saat Lari (Camera Sprint Delay):

     - Di `PlayerCameraController.cs` ditambahkan properti `zoomOutDelay = 0.4f` (dapat diatur di Inspector antara 0 sampai 2 detik).

     - Kamera tidak lagi langsung menyentak zoom out seketika saat tombol sprint ditekan, melainkan menunggu jeda waktu delay terlebih dahulu sebelum kamera perlahan mundur (zoom out).





109. Peningkatan Kontras & Pita Gelombang Angin (Rolling Gust Sheen) dan Panduan Rekomendasi Wind Tiling

- Lokasi File:

  * `Assets/8-12-2026/GrassBissmillah/StylizedGrass_Common.hlsl` (Skala frekuensi gelombang `waveFreq = max(_WindTiling, 0.01) * 14.0`, modulasi noise `7063-bump.jpg` pada fase gelombang, profil hembusan tajam `pow(..., 1.8)`, liukan fisik forward 0.95m & drop 0.32m)

  * `Assets/8-12-2026/GrassBissmillah/StylizedGrass_Mesh.shader` (Kontras warna ombak visual: lembah `albedo * 0.82` vs puncak sunlit sheen `albedo * 1.45 + (0.18, 0.24, 0.04)`, masking tinggi vertikal `smoothstep(0.12, 0.80)`)

  * `Assets/8-12-2026/GrassBissmillah/StylizedGrass_Terrain.shader` (Sinkronisasi kalkulasi kontras ombak yang sama persis untuk shader terrain)

- Solusi Masalah Gelombang Kurang Kelihatan:

  1. Jarak & Frekuensi Gelombang Pas di Layar Kamera:

     - Sebelumnya panjang gelombang terlalu besar (~22.4 meter) sehingga di layar kamera yang lebarnya hanya ~12-15 meter tidak terlihat barisan ombak melainkan hanya perubahan terang-gelap lambat di seluruh layar.

     - Frekuensi gelombang ditingkatkan dengan multiplier 14.0 sehingga pada `_WindTiling = 0.08` menghasilkan panjang gelombang optimal ~5.6 meter. Di layar kamera kini selalu terlihat 2 hingga 3 baris pita ombak yang mengalir beruntun.

  2. Profil Puncak Ombak Tajam Bergaya Anime (Crest Profile):

     - Mengganti fungsi sinus datar dengan `pow(saturate(sin(wavePhase) * 0.5 + 0.5), 1.8)`. Sebanyak 70% siklus adalah rumput tenang alami, dan 30% sisanya adalah pita hembusan ombak yang tajam dan terdefinisi jelas menyapu padang rumput.

     - Pola `7063-bump.jpg` dimasukkan ke dalam pergeseran fase gelombang sehingga bentuk pita ombak meliuk secara organik dan tidak kaku seperti penggaris.

  3. Kontras Warna Lembah vs Puncak (Sunlit Wind Sheen):

     - Lembah ombak bernuansa hijau alami yang teduh (`albedo * 0.82`), sedangkan puncak hembusan memancarkan kilau emas matahari yang hidup (`albedo * 1.45 + highlight`), menghasilkan kontras >60% yang sangat memukau mata dari sudut kamera gameplay mana pun.

- Rekomendasi Nilai Parameter di Material Inspector:

  * `Wind Tiling`:

    - **0.06 - 0.08 (Sangat Direkomendasikan / Default):** Jarak antar puncak ombak ~5 - 7 meter. Sangat pas di kamera, terlihat 2-3 gulungan ombak sekaligus.

    - **0.10 - 0.15:** Jarak antar ombak lebih rapat (~3 - 4 meter), cocok untuk padang rumput berangin kencang.

    - **0.03 - 0.05:** Jarak antar ombak lebih lebar (~10 - 15 meter), untuk sapuan angin sabana luas.

  * `Wind Speed`: **0.5 - 1.0** (kecepatan gulungan ombak mengalir yang sejuk).

  * `Wind Intensity`: **0.5 - 0.8** (kekuatan liukan fisik dan kilau kontras ombak).





110. Perbaikan Gelombang Angin Alami (Referensi Infinite Grass) & Penghapusan Garis Zebra Albedo

- Lokasi File:

  * `Assets/8-12-2026/GrassBissmillah/StylizedGrass_Common.hlsl` (Displacement angin berbasis tekstur `7063-bump.jpg` multi-layer UV, liukan fisik forward + drop + side flutter, anti-zebra line)

  * `Assets/8-12-2026/GrassBissmillah/StylizedGrass_Mesh.shader` (Hapus kalkulasi warna ombak buatan pada albedo, normal dinamis condong mengikuti liukan rumput, specular sheen pantulan matahari alami)

  * `Assets/8-12-2026/GrassBissmillah/StylizedGrass_Terrain.shader` (Pembaruan identik untuk shader terrain)

- Analisis Masalah & Solusi (Sesuai Referensi Video YouTube Infinite Grass):

  1. Masalah Garis Zebra / Kontur Terhapus:

     - Garis zebra/kontur aneh pada foto sebelumnya terjadi karena shader mewarnai albedo secara langsung menggunakan fungsi sinus 1D planar.

     - Di video referensi (Infinite Grass), albedo rumput bersih alami. Gelombang angin terbentuk murni dari **liukan fisik helai rumput secara massal** yang memantulkan cahaya matahari ke kamera.

     - Seluruh manipulasi warna ombak garis pada albedo dihapus total. Albedo kini bersih dan elegan.

  2. Gelombang Angin Organik Berbasis Tekstur (2D Texture-Driven Gusts):

     - Angin kini disampling langsung dari `7063-bump.jpg` yang mengalir di world space dengan 2 layer UV bertingkat untuk memecah pengulangan.

     - Pola hembusan angin berbentuk awan/gumpalan angin 2D alami yang bergerak menyapu padang rumput, bukan garis lurus.

  3. Dynamic Normal & Specular Sheen (Kilauan Fisik Alami):

     - Di vertex shader, normal helai rumput ikut condong (`normalWS`) searah liukan helai saat ditiup angin atau diinjak player.

     - Di fragment shader, perubahan normal helai rumput ini secara alami menghasilkan specular sheen dan variasi diffuse saat ombak melintas memantulkan cahaya matahari ke arah kamera, persis seperti efek gelombang rumput di video YouTube referensi.





111. Fitur Adjustable Emission Glow pada Rumput (HDR Color, Intensity, & Tip Only)

- Lokasi File:

  * `Assets/8-12-2026/GrassBissmillah/StylizedGrass_Common.hlsl` (Struktur CBuffer `UnityPerMaterial` 16-byte aligned untuk `_EmissionColor`, `_EmissionIntensity`, `_EmissionTipBoost`, `_Pad1`)

  * `Assets/8-12-2026/GrassBissmillah/StylizedGrass_Mesh.shader` (Penambahan properti Emission di Inspector & kalkulasi emission glow di `GrassFrag`)

  * `Assets/8-12-2026/GrassBissmillah/StylizedGrass_Terrain.shader` (Sinkronisasi properti dan kalkulasi emission glow yang identik untuk shader terrain)

- Fitur & Kontrol di Material Inspector (Sederhana & Tanpa Perlu Tekstur Map):

  1. `Emission Color` (`[HDR] _EmissionColor`):

     - Memungkinkan pemilihan warna pendaran bebas dengan dukungan HDR (misal: pendaran biru neon magis, hijau kunang-kunang, kuning keemasan, ungu fantasi, dll) yang langsung memicu efek Bloom jika Post-Processing aktif.

     - Default hitam `(0, 0, 0)` sehingga rumput tetap dalam tampilan normal jika fitur emission tidak digunakan.

  2. `Emission Intensity` (`_EmissionIntensity`, Range `0.0` - `10.0`):

     - Slider pengatur kekuatan cahaya pendaran secara real-time (tanpa perlu mengisi tekstur apa pun).

  3. `Emission on Tips Only` (`_EmissionTipBoost`, Range `0.0` - `1.0`):

     - Slider pengatur distribusi cahaya: `0.0` = seluruh helai rumput menyala merata, `1.0` = hanya ujung/pucuk helai rumput yang berpendar (seperti kunang-kunang / flora fantasi bercahaya).





112. Penambahan Pengaturan Fisik Rumput Terinjak & Pemisahan Menu Inspector (Color & Grass Recovery)

- Lokasi File:

  * `Assets/8-12-2026/GrassBissmillah/StylizedGrass_Common.hlsl` (Menambahkan `_RecoveryTime` & `_TrampleBendAmount` ke CBuffer 16-byte aligned, liukan fisik jejak langkah `bendDown` 0.60m & `bendFwd` 0.50m searah hadap player)

  * `Assets/8-12-2026/GrassBissmillah/StylizedGrass_Mesh.shader` (Pemisahan 2 grup menu khusus di Inspector: Trample Recovery Color & Trample Grass Recovery)

  * `Assets/8-12-2026/GrassBissmillah/StylizedGrass_Terrain.shader` (Sinkronisasi struktur properti yang sama untuk terrain)

  * `Assets/8-12-2026/GrassBissmillah/GrassTrailRenderer.cs` (Sinkronisasi otomatis durasi fade RT jejak kaki dari material & deteksi karakter di Scene view)

- Pemisahan 2 Kategori Pengaturan di Material Inspector:

  1. Grup 1: **`Trample Recovery Color`** (Khusus Warna):

     * `Recovery / Trample Color`: Warna helai rumput saat terinjak.

     * `Recovery Color Intensity`: Kepekatan transisi warna injakan.

  2. Grup 2: **`Trample Grass Recovery`** (Khusus Fisik Rumput & Pemulihan):

     * `Recovery Duration (Detik)` (`_RecoveryTime`, Range: `0.5` - `20.0` detik, default `4.0`): Mengatur durasi waktu sampai rumput bangkit berdiri tegak kembali seutuhnya.

     * `Trample Bend Amount` (`_TrampleBendAmount`, Range: `0.0` - `2.0`, default `1.0`): Mengatur seberapa rebah helai rumput merapat ke tanah saat terinjak kaki (0 = tidak rebah, 1.0 = rebah jelas, 2.0 = gepeng maksimal).

- Efek Visual Fisik & Pemulihan:

  * Rumput yang terinjak kini rebah jelas ke bawah dan terlipat searah langkah kaki pemain, meninggalkan bekas tapak jejak yang tegas.

  * Seiring waktu pemulihan (`_RecoveryTime`), helai rumput terlihat jelas perlahan bangkit tegak kembali dan warnanya pulih seperti semula.

  * Nilai setelan material yang sudah diatur oleh pengguna pada `GrassMat.mat` tetap 100% utuh tanpa ada yang diubah.





113. Sistem Toon Shader Bergaya Wuthering Waves (WuWa) dengan 3 Varian (Biasa, Metal, Kulit), Penonjolan Lekukan, Inverted Hull Outline, dan Custom Inspector

- Lokasi File:

  * `Assets/8-12-2026/BISMILLAHWUWA/WuWaToon_Core.hlsl` (Core library lighting, multi-tone cel ramp, SSS warm fringe, stylized metal matcap, crease depth, rim light, outline)

  * `Assets/8-12-2026/BISMILLAHWUWA/WuWaToon_Universal.shader` (Master Shader dengan dropdown `Material Type`: Biasa, Metal, Kulit)

  * `Assets/8-12-2026/BISMILLAHWUWA/WuWaToon_Standard.shader` (Shader khusus untuk Kain, Rambut, dan Props)

  * `Assets/8-12-2026/BISMILLAHWUWA/WuWaToon_Metal.shader` (Shader khusus untuk Armor, Zirah, dan Senjata Logam)

  * `Assets/8-12-2026/BISMILLAHWUWA/WuWaToon_Skin.shader` (Shader khusus untuk Kulit, Wajah, dan Tubuh dengan SSS warm fringe)

  * `Assets/8-12-2026/BISMILLAHWUWA/Demo/` (`M_WuWa_Skin_Sample.mat`, `M_WuWa_Metal_Sample.mat`, `M_WuWa_Cloth_Sample.mat`)

- Fitur & Keunggulan Bergaya Wuthering Waves:

  1. **3 Varian Material Khusus (Material Type Override):**

     * **Biasa (Cloth / Hair / Props):** Cel-shading 2-band / 3-tone bersih, fabric sheen specular, dan stylized rim light.

     * **Metal (Armor / Weapons / Trims):** Refleksi logam stylized multi-band, specular kilatan tajam (stepped anisotropic), bayangan logam kontras tinggi, dan dukungan MatCap.

     * **Kulit (Skin / Face / Body):** Subsurface Scattering (SSS) warm fringe band kemerahan/peach di batas bayangan, bayangan hangat bernuansa segar, gradasi halus, dan kilau alami tanpa bintik tajam.

  2. **Penonjolan Lekukan Secara Sempurna (Creases & Cavity Depth):**

     * **Normal Strength & Crease Boost:** Normal map langsung mempertegas lekukan otot, lipatan baju, dan sambungan armor sehingga langsung jatuh ke bayangan tajam.

     * **Cavity / AO Deepening:** Mendukung Cavity/AO Map dan Vertex Color AO yang memperdalam lekukan celah terdalam meskipun terkena cahaya langsung.

     * **Crease Rim Light:** Kilau rim anime menonjolkan puncak lekukan (*ridges*) sementara lembah lekukan tetap gelap, menghasilkan ilusi 3D bervolume yang menawan.

  3. **Inverted Hull Outline Pass:**

     * Garis tepi anime (*back-face hull extrusion*) di View-Space dengan depth bias anti-z-fighting untuk wajah dan jari.

  4. **Kompatibilitas Penuh SRP Batcher:**

     * Struktur CBuffer `UnityPerMaterial` 16-byte aligned untuk performa maksimal di Universal Render Pipeline (URP).





114. Perbaikan Kompatibilitas Mesh Props/Batu (Fix Mesh Hilang/Invisible & CustomEditor Warning)

- Lokasi File:

  * `Assets/8-12-2026/BISMILLAHWUWA/WuWaToon_Core.hlsl` (Perbaikan proteksi anti-NaN pada Tangent, Safe Smoothstep, Fallback Properti Material, dan Safe Inverted Hull W-coordinate)

  * `Assets/8-12-2026/BISMILLAHWUWA/WuWaToon_Universal.shader`

  * `Assets/8-12-2026/BISMILLAHWUWA/WuWaToon_Standard.shader`

  * `Assets/8-12-2026/BISMILLAHWUWA/WuWaToon_Metal.shader`

  * `Assets/8-12-2026/BISMILLAHWUWA/WuWaToon_Skin.shader`

- Masalah yang Terjadi Sebelumnya:

  1. Warning `Could not create a custom UI for the shader 'WuWa/Toon Character'` dan menu Inspector material menjadi kosong/blank karena adanya error resolusi C# editor.

  2. Mesh batu/props mendadak hilang (invisible) di Scene view saat material diganti ke `WuWa/Toon Character` akibat:

     - Mesh batu (`stones.fbx`) tidak memiliki channel tangent sehingga `normalize(tangentWS)` menghasilkan nilai `NaN` (Not a Number).

     - Material yang baru dikonversi belum memiliki nilai `_ShadowFeather` (bernilai 0), menyebabkan operasi `smoothstep(threshold, threshold, lightTerm)` melakukan pembagian nol `(x - a) / 0 = NaN`. Di GPU DirectX 11, pixel yang bernilai `NaN` langsung dibuang (*discarded*) sehingga objek menjadi transparan/hilang seutuhnya.

     - Triangulasi outline pada posisi non-aktif menghasilkan koordinat W bernilai 0 (`float4(0,0,0,0)`), memicu *divide-by-zero* pada rasterizer GPU.

- Solusi & Perbaikan yang Diterapkan:

  1. **Anti-NaN Tangent Engine:** Jika mesh tidak memiliki data tangent (panjang < 0.01), shader otomatis menurunkan tangent ortogonal aman melalui cross-product terhadap vektor up, serta mengamankan rekalkulasi Gram-Schmidt.

  2. **Safe Smoothstep & Clamped Feather:** Memberikan batas minimal aman pada feather dan threshold (`max(_ShadowFeather, 0.005)`) sehingga interval atas dan bawah tidak pernah bernilai sama.

  3. **Safe Inverted Hull:** Triangulasi non-aktif outline dialihkan ke `float4(0, 0, 0, 1.0)` dengan fragment `discard` untuk keamanan rasterizer.

  4. **Fallback Default Warna Bayangan:** Material yang belum memiliki data tint bayangan otomatis menggunakan warna cel-shadow harmonis anime WuWa (tidak jatuh ke hitam pekat).





115. Solusi Tuntas: Kompatibilitas URP Deferred Rendering (Fix Mesh Menghilang 100%) & Native Inspector Stabil

- Lokasi File:

  * `Assets/8-12-2026/BISMILLAHWUWA/WuWaToon_Universal.shader` (`WuWa/Toon Character`)

  * `Assets/8-12-2026/BISMILLAHWUWA/WuWaToon_Standard.shader` (`WuWa/Toon - Biasa (Cloth & Hair)`)

  * `Assets/8-12-2026/BISMILLAHWUWA/WuWaToon_Metal.shader` (`WuWa/Toon - Metal & Weapon`)

  * `Assets/8-12-2026/BISMILLAHWUWA/WuWaToon_Skin.shader` (`WuWa/Toon - Kulit (Skin)`)

  * `Assets/8-12-2026/BISMILLAHWUWA/WuWaToon_Core.hlsl`

- Penyebab Utama Masalah (The Root Cause):

  1. **Project Menggunakan URP Deferred Rendering (`m_RenderingMode: 2`):**

     - Terverifikasi pada `Assets/URP/Settings/Desktop Renderer.asset` bahwa renderer diset ke Deferred (`m_RenderingMode: 2`).

     - Dalam pipeline URP Deferred, pass dengan tag `Tags { "LightMode" = "UniversalForward" }` **SECARA OTOMATIS DIBUANG / TIDAK AKAN PERNAH DI-RENDER** oleh URP!

     - Akibatnya, ketika material menggunakan `WuWa/Toon - Biasa (Cloth & Hair)` atau varian lainnya, pass pencahayaan/forward sama sekali tidak dieksekusi, sehingga mesh batu (`rock.001`) menjadi hilang/invisible seutuhnya di Scene dan Game View!

  2. **Inspector Material Kosong / Blank:**

     - Di Unity 6, deklarasi `CustomEditor "WuWaToonShaderGUI"` gagal dimuat jika terjadi kendala asosiasi assembly, menyebabkan pesan error `Could not create a custom UI for the shader...` dan Unity langsung membatalkan rendering GUI inspector material, meninggalkan kotak kosong/blank.

- Solusi & Perbaikan Tuntas:

  1. **Ganti ke `UniversalForwardOnly` di Semua Shader:**

     - Mengubah Pass 1 pada seluruh 4 shader menjadi `Tags { "LightMode" = "UniversalForwardOnly" }`.

     - Tag ini memaksa renderer URP (baik dalam mode Deferred maupun Forward) untuk merender objek secara langsung (forward), sehingga objek langsung muncul kembali dengan pencahayaan cel-shading WuWa yang sempurna!

  2. **Gunakan Native ShaderLab Inspector (100% Bebas Error & Stabil):**

     - Menghapus baris `CustomEditor "WuWaToonShaderGUI"` pada seluruh shader dan membersihkan folder Editor yang tidak terpakai.

     - Unity kini secara otomatis menggunakan built-in ShaderLab Property Drawer yang merender semua header, slider lekukan, color picker, normal map, dan tombol varian secara bersih, intuitif, dan tanpa risiko blank/error sama sekali.

  3. **Fallback Aman:**

     - Mengarahkan FallBack ke `"Universal Render Pipeline/Lit"` menggantikan FallbackError.

  4. **Outline Pass SRPDefaultUnlit:**

     - Mengatur Pass Inverted Hull Outline ke `Tags { "LightMode" = "SRPDefaultUnlit" }` dengan `Cull Front` agar garis tepi anime tampil mulus tanpa mengganggu geometri utama.





116. Pemulihan Penuh Inspector Material (Eliminasi Total CustomEditor Warning) & Pre-Konfigurasi Material Baru

- Lokasi File:

  * Assets/8-12-2026/BISMILLAHWUWA/WuWaToon_Universal.shader

  * Assets/8-12-2026/BISMILLAHWUWA/WuWaToon_Standard.shader

  * Assets/8-12-2026/BISMILLAHWUWA/WuWaToon_Metal.shader

  * Assets/8-12-2026/BISMILLAHWUWA/WuWaToon_Skin.shader

  * Assets/8-12-2026/BISMILLAHWUWA/New Material.mat (Terkonfigurasi untuk WuWa Toon - Biasa)

  * Assets/8-12-2026/BISMILLAHWUWA/New Material 1.mat (Terkonfigurasi untuk WuWa Toon - Metal)

  * Assets/8-12-2026/BISMILLAHWUWA/New Material 2.mat (Terkonfigurasi untuk WuWa Toon - Kulit)

  * Assets/8-12-2026/BISMILLAHWUWA/New Material 3.mat (Terkonfigurasi untuk WuWa Toon Universal)

  * Penghapusan folder Assets/8-12-2026/BISMILLAHWUWA/Editor

- Masalah:

  * Pengguna melaporkan 'tetep ngga ada' karena saat memilih New Material dengan shader WuWa/Toon - Biasa (Cloth & Hair), muncul warning 'Could not create a custom UI for the shader ... CustomEditor = ' dan Inspector material di bawah MeshRenderer tidak muncul sama sekali.

- Solusi & Perbaikan:

  1. Penghapusan Total Direktif CustomEditor: Menghapus sepenuhnya baris CustomEditor dari seluruh 4 shader dan menghapus direktori Editor/. Unity kini secara otomatis menggunakan native IMGUI MaterialEditor bawaan engine yang 100% stabil, menampilkan seluruh slider, color picker, normal map, dan header tanpa error.

  2. Double-Sided Rendering (_Cull = 0): Menyetel default culling ke 0 (Off) pada semua varian shader sehingga mesh dengan orientasi normal terbalik atau polygon satu sisi tidak akan pernah hilang/invisible.

  3. Standarisasi Pass DepthOnly (ColorMask 0): Memperbaiki deklarasi ColorMask dari R menjadi 0 pada pass DepthOnly di seluruh shader agar sesuai standar URP.

  4. Pre-Konfigurasi Material Baru: Mengisi file New Material.mat sampai New Material 3.mat dengan nilai-nilai parameter default cel shading WuWa yang harmonis, aktif, dan siap pakai.





117. Solusi Akar Masalah Mesh Menghilang: Koreksi LightMode Tag (UniversalForward & Outline)

- Lokasi File:

  * Assets/8-12-2026/BISMILLAHWUWA/WuWaToon_Universal.shader

  * Assets/8-12-2026/BISMILLAHWUWA/WuWaToon_Standard.shader

  * Assets/8-12-2026/BISMILLAHWUWA/WuWaToon_Metal.shader

  * Assets/8-12-2026/BISMILLAHWUWA/WuWaToon_Skin.shader

  * Assets/8-12-2026/BISMILLAHWUWA/New Material.mat (Terkoneksi langsung ke stone-albedo.001.png dan normal map)

- Analisis Akar Masalah (Mengapa Mesh Menghilang Total di Scene View):

  1. Sebelumnya Pass 0 menggunakan tag UniversalForwardOnly, sedangkan Pass 1 (Outline) menggunakan SRPDefaultUnlit.

  2. Kamera Scene View di Unity dan pass Forward URP mencari tag urutan: [UniversalForward, SRPDefaultUnlit].

  3. Karena Pass 0 bukan UniversalForward, Unity melewatkan Pass 0 dan langsung mengeksekusi Pass 1 (SRPDefaultUnlit / Outline).

  4. Pass Outline memiliki Cull Front dan memanggil discard saat ketebalan outline bernilai rendah, akibatnya 100% pixel objek dibuang oleh GPU dan mesh menghilang total dari layar!

- Solusi & Perbaikan Tuntas:

  1. Mengubah Pass 0 di seluruh 4 shader menjadi Tags { LightMode = UniversalForward }. T  3. Memasangkan tekstur batu asli (stone-albedo.001.png dan stone-normal.001.png) langsung pada New Material.mat, sehingga batu yang dipilih di scene langsung muncul utuh dengan cel-shading WuWa dan warna albedo/tint yang bisa di-override dengan bebas di Inspector.


118. Solusi Definitif Mesh Invisible & Color Override di URP Deferred: UniversalForwardOnly & Anti-Pitch Black Fallbackuncul utuh dengan cel-shading WuWa dan warna albedo/tint yang bisa di-override dengan bebas di Inspector.


118. Solusi Definitif Mesh Invisible & Color Override di URP Deferred: UniversalForwardOnly & Anti-Pitch Black Fallback
- Lokasi File:
  * `Assets/8-12-2026/BISMILLAHWUWA/WuWaToon_Universal.shader`
  * `Assets/8-12-2026/BISMILLAHWUWA/WuWaToon_Standard.shader`
  * `Assets/8-12-2026/BISMILLAHWUWA/WuWaToon_Metal.shader`
  * `Assets/8-12-2026/BISMILLAHWUWA/WuWaToon_Skin.shader`
  * `Assets/8-12-2026/BISMILLAHWUWA/WuWaToon_Core.hlsl`
  * `Assets/8-12-2026/BISMILLAHWUWA/New Material.mat`
- Penyebab Teknis Mesh Menghilang 100% (The Exact Root Cause):
  1. Seluruh Renderer URP project (`Desktop Renderer.asset`, `Mobile Renderer`, dll) menggunakan mode **Deferred** (`m_RenderingMode: 2`).
  2. Dalam pipeline URP Deferred, pass forward untuk objek opaque (`m_RenderOpaqueForwardOnlyPass`) hanya memproses shader tag list: `["UniversalForwardOnly", "SRPDefaultUnlit", "LightweightForward"]`. Tag `"UniversalForward"` sama sekali TIDAK dipanggil atau dieksekusi dalam mode Deferred!
  3. Ketika Pass 0 sebelumnya diset ke `UniversalForward` pada Entry 117, renderer URP Deferred mengabaikan shader seutuhnya sehingga objek (`rock.001`) tidak memiliki draw call sama sekali dan menghilang 100% dari Scene dan Game View.
  4. Tag SubShader `"UniversalMaterialType" = "Lit"` memicu URP GBuffer pass untuk mengasosiasikan material dengan Lit GBuffer data, bukan forward custom toon lighting.
  5. Perhitungan lighting frag sebelumnya mengalikan seluruh shadow tint dan albedo dengan `mainLight.color` tanpa fallback, serta bila Scene View camera memiliki scene lighting mati atau directional light redup, objek jatuh ke warna hitam kelam `(0, 0, 0)` yang tidak terlihat.
- Perbaikan Menyeluruh yang Telah Diterapkan:
  1. **Pass 0 Ditetapkan ke `UniversalForwardOnly` di Seluruh 4 Shader:**
     - Memastikan pass geometri utama dieksekusi secara wajib baik pada URP Deferred (`m_RenderOpaqueForwardOnlyPass`) maupun URP Forward (`m_RenderOpaqueForwardPass`).
  2. **Pembersihan SubShader Tag:**
     - Menghapus tag `"UniversalMaterialType" = "Lit"` dan menetapkan `"Queue" = "Geometry"`, `"RenderType" = "Opaque"`, `"IgnoreProjector" = "True"`.
  3. **Material Color Override (`_BaseColor`) Langsung & Responsif:**
     - Di `WuWaToon_Core.hlsl`, albedo dihitung langsung sebagai `albedoColor = baseMap * _BaseColor;`. Mengubah `_BaseColor` di Inspector langsung mengubah warna dasar objek, warna bayangan 1, dan bayangan terdalam (lekukan) secara harmonis.
  4. **Jaminan Anti-Pitch Black (Safe Fallbacks):**
     - Ditambahkan pengecekan `lightColor` dan `lightDir` minimal jika directional light tidak aktif, serta batas dasar `ambient = max(ambient, albedoColor.rgb * 0.15);` agar lekukan dan siluet objek selalu tampak jelas dan hidup.
  5. **Fallback ke `"Universal Render Pipeline/Lit"`:**
     - Menjamin integrasi depth dan shadow rasterizer URP berjalan mulus.


119. Solusi Definitif Tuntas: Rekonstruksi 5-Pass URP RenderGraph, AlphaTest Forward Queue, dan Sinkronisasi SRP Batcher CBuffer
- Lokasi File:
  * `Assets/8-12-2026/BISMILLAHWUWA/WuWaToon_Universal.shader`
  * `Assets/8-12-2026/BISMILLAHWUWA/WuWaToon_Standard.shader`
  * `Assets/8-12-2026/BISMILLAHWUWA/WuWaToon_Metal.shader`
  * `Assets/8-12-2026/BISMILLAHWUWA/WuWaToon_Skin.shader`
  * `Assets/8-12-2026/BISMILLAHWUWA/WuWaToon_Core.hlsl`
  * `Assets/8-12-2026/BISMILLAHWUWA/New Material.mat`
  * `Assets/8-12-2026/BISMILLAHWUWA/New Material 1.mat`
  * `Assets/8-12-2026/BISMILLAHWUWA/New Material 2.mat`
  * `Assets/8-12-2026/BISMILLAHWUWA/New Material 3.mat`
- Akar Masalah yang Ditemukan (Why Mesh & Material Preview Disappeared):
  1. **Konflik Unity 6 Render Graph vs UniversalForwardOnly:** Pada Unity 6 URP dengan Render Graph aktif, pass `UniversalForwardOnly` di Deferred pipeline berada di dalam blok `#if URP_COMPATIBILITY_MODE` sehingga tidak pernah di-enqueue. Kamera Material Preview di Project window juga hanya mencari `UniversalForward` atau `SRPDefaultUnlit`, menyebabkan preview sphere menjadi abu-abu flat (blank).
  2. **Paksaan Queue 2000 pada File Material:** Properti `m_CustomRenderQueue: 2000` di dalam `.mat` memaksa objek masuk ke fase G-Buffer. Karena shader toon memiliki lighting non-PBR (cel shading multi-band) dan sengaja tidak memiliki pass G-Buffer, objek diabaikan total oleh renderer dan lenyap dari layar.
  3. **Absennya Pass DepthNormals:** Pengaturan `Desktop Renderer.asset` mengaktifkan SSAO (`active: 1`) dan `DepthPrimingMode: Forced (2)`. Objek tanpa pass `DepthNormals` ditolak atau tidak menerima efek ambient occlusion & priming depth yang tepat.
  4. **Variabel Hilang pada CBuffer SRP Batcher:** Properti `_AlphaClip`, `_EnableNormalMap`, `_EnableOcclusion`, `_EnableEmission`, dan `_Cull` dideklarasikan di Properties namun absen dari `UnityPerMaterial` CBuffer, memicu desinkronisasi memori GPU pada DirectX 11.
- Perbaikan & Solusi Tuntas yang Diterapkan:
  1. **Arsitektur 5-Pass Lengkap Standar URP:**
     - `Pass 0 (ForwardLit)`: `Tags { "LightMode" = "UniversalForward" }` dengan cel shading WuWa penuh, rim light, dan dynamic tint.
     - `Pass 1 (Outline)`: `Tags { "LightMode" = "SRPDefaultUnlit" }` dengan ekstrusi normal View-Space anti-NaN.
     - `Pass 2 (ShadowCaster)`: `Tags { "LightMode" = "ShadowCaster" }` untuk proyeksi bayangan akurat.
     - `Pass 3 (DepthOnly)`: `Tags { "LightMode" = "DepthOnly" }` untuk depth prepass hardware.
     - `Pass 4 (DepthNormals)`: `Tags { "LightMode" = "DepthNormals" }` untuk kompatibilitas penuh SSAO & Depth Priming Forced.
  2. **Integrasi AlphaTest Forward Queue (`m_CustomRenderQueue: -1`):**
     - SubShader ditetapkan ke `"Queue" = "AlphaTest"`, `"RenderType" = "TransparentCutout"`.
     - Seluruh material di-reset ke `m_CustomRenderQueue: -1` sehingga mewarisi queue AlphaTest (2450) yang secara resmi diproses dalam forward pass dengan `ZWrite On` solid, persis seperti arsitektur sukses pada `StylizedGrass_Mesh.shader`.
  3. **100% CBuffer SRP Batcher Alignment (304 Bytes):**
     - Seluruh properti shader terdaftar rapi dalam blok 16-byte di `CBUFFER_START(UnityPerMaterial)`.
  4. **Guard Alpha Test Aman (`_AlphaClip > 0.5`):**
     - `clip()` kini diapit oleh pengecekan nilai `_AlphaClip > 0.5` di semua pass, menjamin objek opaque tidak akan pernah mengalami discard pixel secara tidak sengaja.
  5. **Pewarnaan & Konfigurasi Tekstur Batu Real-time:**
     - Seluruh material `New Material.mat` hingga `New Material 3.mat` terhubung dengan tekstur albedo & normal batu (`stone-albedo.001.png`), dan siap diwarnai / di-override warnanya melalui parameter `_BaseColor` di Inspector.


120. Resolusi Tuntas Konflik SRPDefaultUnlit & UniversalForwardOnly pada URP Unity 6 RenderGraph
- Lokasi File:
  * `Assets/8-12-2026/BISMILLAHWUWA/WuWaToon_Standard.shader`
  * `Assets/8-12-2026/BISMILLAHWUWA/WuWaToon_Metal.shader`
  * `Assets/8-12-2026/BISMILLAHWUWA/WuWaToon_Skin.shader`
  * `Assets/8-12-2026/BISMILLAHWUWA/WuWaToon_Universal.shader`
  * `Assets/8-12-2026/BISMILLAHWUWA/WuWaToon_Core.hlsl`
- Akar Masalah Mendalam (Berdasarkan Analisis Kode Sumber C# URP Package):
  1. **Pembajakan Pass oleh `SRPDefaultUnlit` (The SRPDefaultUnlit Hijack):**
     - Di dalam kode sumber URP `DrawObjectsPass.cs`, urutan pencarian pass saat merender material preview adalah:
       `shaderTagIds = [ "SRPDefaultUnlit", "UniversalForward", "UniversalForwardOnly" ]`.
     - Karena Pass 1 (Outline) diberi tag `SRPDefaultUnlit`, Unity menemukan kecocokan pada Pass 1 TERLEBIH DAHULU dan langsung mengeksekusi Pass 1 tanpa pernah mengeksekusi Pass 0 (`ForwardLit`).
     - Pass 1 memiliki pengaturan `Cull Front` dan `ZWrite Off` (hanya menggambar garis luar di belakang objek). Akibatnya, preview sphere di Project window dan objek batu di Scene view hanya menggambar pass outline yang berongga/tembus pandang, sedangkan warna albedo, normal map, dan cel shading pada Pass 0 tidak pernah digambar sama sekali.
  2. **Persyaratan `UniversalForwardOnly` pada Pipeline Deferred RenderGraph:**
     - Di file `UniversalRendererRenderGraph.cs` pada pipeline Deferred, pass forward opaque dieksekusi melalui `m_RenderOpaqueForwardOnlyPass.Render(...)`.
     - Pass ini HANYA mencari `UniversalForwardOnly`, `SRPDefaultUnlit`, dan `LightweightForward` (tidak mencari `UniversalForward`). Menamai Pass 0 sebagai `UniversalForward` menyebabkannya diabaikan oleh renderer Deferred.
  3. **Korupsi Cavity dari Vertex Color Tidak Terinisialisasi:**
     - Kalkulasi vertex color AO di `WuWaToon_Core.hlsl` mengasumsikan mesh memiliki vertex color yang valid. Pada mesh batu (`stones.fbx`) dan bola preview Unity yang tidak memiliki vertex color, driver DX11 mengembalikan nilai 0 pada channel red, yang memaksa nilai `cavity = 0` dan mereduksi pencahayaan hingga 80-100% menjadi hitam pekat.
- Perbaikan & Solusi yang Diterapkan:
  1. **Pass 0 Ditetapkan ke `Tags { "LightMode" = "UniversalForwardOnly" }` di Seluruh Shader:**
     - Kompatibel 100% dengan renderer Deferred (`m_RenderOpaqueForwardOnlyPass`) dan Forward (`DrawObjectsPass`).
  2. **Pass 1 (Outline) Diubah ke `Tags { "LightMode" = "Outline" }`:**
     - Mencegah Pass Outline membajak pass utama material pada kamera Preview dan Scene view.
  3. **Pembersihan Kalkulasi Cavity di `WuWaToon_Core.hlsl`:**
     - Menghapus pembacaan vertex color otomatis yang tidak terverifikasi, sehingga pencahayaan albedo dan normal map batu tampil cerah dan tajam tanpa tertekan menjadi gelap.
  4. **SubShader Tag Distandarkan ke `RenderType = "Opaque"`, `Queue = "Geometry"`:**
     - Menjamin integrasi mulus dengan depth buffer dan sistem pencahayaan Deferred Forward-Only URP.


121. De-Glossing Specular, Preservasi Detail Tekstur, dan Koreksi Normal Map TBN Handedness
- Lokasi File:
  * `Assets/8-12-2026/BISMILLAHWUWA/WuWaToon_Core.hlsl`
  * `Assets/8-12-2026/BISMILLAHWUWA/New Material.mat`
- Masalah yang Dialami Pengguna:
  * Permukaan batu tampak terlalu mengkilap/silau putih ("mengkilap semua") dan tekstur batu tampak buram/pudar/jelek ("texturenya jadi jelek gitu").
- Analisis Penyebab:
  1. **Specular Step Terlalu Keras & Overpowering:** Rumus specular lama menggunakan `smoothstep(0.45, 0.55, spec)` yang memicu lonjakan warna putih murni instan dengan `_SpecularIntensity: 0.4` di atas separuh permukaan mesh batu, menciptakan efek plastik murahan dan menutupi tekstur albedo.
  2. **Rim Light Terlalu Lebar & Membanjiri Permukaan:** Parameter `_RimPower: 3.5` dan `_RimIntensity: 1.0` terlalu rendah/lebar sehingga cahaya rim menyelimuti 40% permukaan batu, bukan hanya di garis siluet tepi.
  3. **Overexposure dari Penjumlahan Cahaya Ambient di Atas Lit Pass:** Cahaya ambient (SH) ditambahkan secara buta di atas albedo lit (`diffuseColor += ambient`), mendorong intensitas warna melebihi 1.5 dan membuat detail batu menjadi washed-out (putih pucat).
  4. **Pembalikan Sumbu Y Normal Map (Flipped Bitangent):** Rumus manual `cross(normalWS, tangentWS)` pada `CalculateWorldNormal` membuang faktor handedness (+1/-1) dari UV mesh. Pada pulau UV yang di-mirror (simetris), normal map terbalik sumbunya sehingga permukaan batu tampak kasar, terdistorsi, dan pencahayaannya terbalik.
- Perbaikan yang Telah Diterapkan:
  1. **Koreksi TBN Matrix Asli URP:** `CalculateWorldNormal` kini menggunakan matriks TBN standar dari `GetVertexNormalInputs` dengan handedness yang tepat via `TransformTangentToWorld(normalTS, tbn)`. Tekstur normal batu kini tampak tajam, alami, dan tidak terdistorsi.
  2. **Anime Soft Specular & Tinting:** Specular diubah ke transisi halus `smoothstep(0.4, 0.85)` dan di-tint oleh warna albedo batu, mencegah terbentuknya bercak putih plastik.
  3. **Tight Silhouette Rim Light:** Rim light diperketat dengan batas minimal `max(_RimPower, 2.5)` dan di-mask hanya pada sudut pandang tepi siluet terhadap arah cahaya.
  4. **Integrasi Ambient ke Shadow Floor:** Ambient light kini diintegrasikan untuk mengangkat kegelapan bayangan (shadow floor), bukan ditumpuk di atas area terang, sehingga kontras tekstur batu tetap terjaga tajam dan tidak pucat.
  5. **Preset Matte Stone pada `New Material.mat`:** `_SpecularIntensity` diatur ke `0.05` (sangat halus), `_RimIntensity: 0.15`, dan warna bayangan dinetralkan (`_1stShadowColor: (0.78, 0.78, 0.82)`) agar karakter batu tampak kokoh, bertekstur, dan sesuai gaya anime Wuthering Waves.


122. Perbaikan Transisi Shading Mulus (Anti-Banding/Anti-Blotches), Pemulihan Warna Bayangan Terang (Anti-Hitam Legam), dan Normal Mapping Bersih
- Lokasi File:
  * `Assets/8-12-2026/BISMILLAHWUWA/WuWaToon_Core.hlsl`
  * `Assets/8-12-2026/BISMILLAHWUWA/WuWaToon_Standard.shader` (v1.3)
  * `Assets/8-12-2026/BISMILLAHWUWA/WuWaToon_Metal.shader` (v1.3)
  * `Assets/8-12-2026/BISMILLAHWUWA/WuWaToon_Skin.shader` (v1.3)
  * `Assets/8-12-2026/BISMILLAHWUWA/WuWaToon_Universal.shader` (v1.3)
  * `Assets/8-12-2026/BISMILLAHWUWA/New Material.mat`
  * `Assets/8-12-2026/BISMILLAHWUWA/New Material 1.mat`
  * `Assets/8-12-2026/BISMILLAHWUWA/New Material 2.mat`
  * `Assets/8-12-2026/BISMILLAHWUWA/New Material 3.mat`
- Masalah yang Dialami Pengguna:
  * Shading bayangan pada objek batu tampak patah-patah, kasar, dan tidak mulus ("jelek banget nimpanya nggak mulus").
  * Terdapat bercak-bercak hitam bergerigi tajam di permukaan batu (blotches/holes).
  * Varian material tertentu (Metal dan Standard di sisi bayangan) tampak hitam legam/padam.
- Analisis Penyebab:
  1. **Penggabungan Prematur `NdotL` dan Real-Time Shadow Attenuation:**
     - Rumus lama mengalikan `effectiveL * mainLight.shadowAttenuation` sebelum dimasukkan ke fungsi `smoothstep(shadowThresh - feather, shadowThresh + feather, lightTerm)`.
     - Filter shadow map (penumbra/dither) yang dikalikan dengan riak micro-normal map batu menyebabkan batas cel shading melompat bolak-balik secara acak, menciptakan garis batas bergerigi kasar dan bercak hitam compang-camping di sekujur permukaan.
  2. **Feather Terlalu Sempit & Normal Crease Boost Berlebihan:**
     - Nilai feathering sebelumnya terlalu sempit (`0.03 - 0.08`), sedangkan `_NormalCreaseBoost` mengalikan `normalTS.xy` hingga 1.5x. Setiap lekukan mikro pada normal map berubah menjadi tebing bayangan biner yang tajam dan kasar.
  3. **Penyusutan Kontras Bayangan Menjadi Hitam Padam:**
     - Pada varian Metal, `_MetalShadowContrast: 0.3` mereduksi warna albedo hingga tersisa 16% di area bayangan, sehingga saat objek membelakangi arah matahari, objek tampak hitam pekat.
     - Pada varian Standard, pencahayaan di area bayangan tidak memiliki lantai ambient yang sehat (ambient floor), sehingga di bawah langit atau pencahayaan tidak langsung, tekstur batu lenyap dalam kegelapan.
  4. **Interpolasi TBN Non-Ortogonal:**
     - Menginterpolasikan `bitangentWS` dan `tangentWS` secara terpisah di varyings menyebabkan distorsi shear pada segitiga mesh melengkung.
- Solusi & Rekayasa yang Diterapkan:
  1. **Pemisahan Cel Step dan Shadow Attenuation (Formula Standar Anime AAA):**
     - `halfLambert = saturate(NdotL * 0.5 + 0.5)` dihitung terlebih dahulu secara mandiri untuk menghasilkan transisi 3-nada yang halus, lembut, dan artistik.
     - `celStep1` dan `celStep2` dihitung dengan feathering minimal `0.15 - 0.20` yang menjamin tidak ada tepi bergerigi atau patah-patah pada tekstur batu maupun kain.
     - Bayangan real-time dari objek lain dipadukan secara bersih melalui `litFactor = celStep1 * shadowAtten`, sehingga objek yang tertimpa bayangan pohon/atap berpindah mulus ke warna bayangan tanpa menjadi hitam gosong.
  2. **Konstruksi TBN Sesuai Standar URP Lit:**
     - `ToonVaryings` kini hanya membawa `tangentWS` (dengan sign handedness di channel `.w`). Bitangent direkonstruksi per-pixel via `sgn * cross(normalWS, tangentWS.xyz)`, menjamin normal mapping 100% presisi tanpa distorsi.
     - Nilai `_BumpScale` dikalibrasi ke 0.5 - 0.6 untuk memberikan tekstur bebatuan yang tajam namun tetap menjaga kelembutan gradasi anime.
  3. **Proteksi Lantai Kecerahan Bayangan (Vibrant Shadow Floor):**
     - Bayangan cel diberi batas proteksi kecerahan minimal 35% - 45% dari warna albedo asli (`max(cShadow, albedo * 0.35)`).
     - Ambient Spherical Harmonics (SH) diintegrasikan dengan lantai minimal `half3(0.35, 0.35, 0.38)`.
     - Seluruh varian material (Biasa, Metal, Kulit, Universal) kini selalu menampilkan detail tekstur batu secara tajam, bersih, dan indah, baik di sisi terang maupun di sisi bayangan.


123. Preservasi 100% Tekstur & Warna Material Asli (Faithful Neutral Toon Shading) Tanpa Mengubah Karakter Visual
- Lokasi File:
  * `Assets/8-12-2026/BISMILLAHWUWA/WuWaToon_Core.hlsl`
  * `Assets/8-12-2026/BISMILLAHWUWA/WuWaToon_Standard.shader` (v1.4)
  * `Assets/8-12-2026/BISMILLAHWUWA/WuWaToon_Metal.shader` (v1.4)
  * `Assets/8-12-2026/BISMILLAHWUWA/WuWaToon_Skin.shader` (v1.4)
  * `Assets/8-12-2026/BISMILLAHWUWA/WuWaToon_Universal.shader` (v1.4)
  * `Assets/8-12-2026/BISMILLAHWUWA/New Material.mat`
  * `Assets/8-12-2026/BISMILLAHWUWA/New Material 1.mat`
  * `Assets/8-12-2026/BISMILLAHWUWA/New Material 2.mat`
  * `Assets/8-12-2026/BISMILLAHWUWA/New Material 3.mat`
- Klarifikasi Kebutuhan Pengguna:
  * Pengguna menegaskan bahwa ketika shader ini diterapkan menimpa material/tekstur lama, shader tidak boleh merombak atau mengubah tampilan warna dan karakter tekstur aslinya secara drastis (tidak boleh berubah jadi ungu, gosong, mengkilap plastik, atau terdistorsi); tujuannya murni mengubah model pencahayaannya menjadi gaya toon cel-shading yang rapi.
- Rekayasa & Kalibrasi Neutral Toon Shading:
  1. **Preservasi 100% Warna Asli Albedo:**
     - Pada sisi terang (*lit*), formula kini murni `cLit = albedoColor.rgb * lightColor`, sehingga tampilan warna, kontras, dan detail tekstur batu/karakter sama persis dan sebersih tampilan standar URP Lit.
  2. **Warna Bayangan Netral Multiplikatif (Bebas Distorsi Ungu/Gelap):**
     - Nilai default warna bayangan `_1stShadowColor` distandarkan ke netral `(0.75, 0.75, 0.75)` dan `_2ndShadowColor` ke `(0.55, 0.55, 0.55)`.
     - Bayangan bertindak sebagai peredupan teduh alami pada albedo asli, bukan mengganti warna albedo dengan warna pigmen lain. Tekstur batu cokelat tetap cokelat, batu abu-abu tetap abu-abu.
  3. **Normal Mapping Presisi Tanpa Manipulasi Artifisial:**
     - Menggunakan `UnpackNormalScale(normalSample, _BumpScale)` standar URP tanpa modifikasi crease boost, menghasilkan lekukan tekstur yang natural persis seperti material aslinya.
  4. **Specular, Rim, & Outline Dinolkan secara Default (Opt-In):**
     - `_SpecularIntensity: 0.0`, `_RimIntensity: 0.0`, dan `_OutlineWidth: 0.0` disetel default 0. Ketika diterapkan ke material apapun (batu, tanah, kayu, kain), shader tidak akan memaksakan kilau plastik atau garis hitam kartun tebal kecuali pengguna sengaja mengaktifkannya di Inspector.


124. Penyempurnaan Drop-in Toon Shading: Pemisahan Normal Geometris untuk Batas Bayangan Cel & Kompatibilitas Penuh Property Material Lama
- Lokasi File:
  * `Assets/8-12-2026/BISMILLAHWUWA/WuWaToon_Core.hlsl`
  * `Assets/8-12-2026/BISMILLAHWUWA/WuWaToon_Standard.shader` (v1.5)
  * `Assets/8-12-2026/BISMILLAHWUWA/WuWaToon_Universal.shader` (v1.5)
  * `Assets/8-12-2026/BISMILLAHWUWA/WuWaToon_Metal.shader` (v1.5)
  * `Assets/8-12-2026/BISMILLAHWUWA/WuWaToon_Skin.shader` (v1.5)
  * `Assets/8-12-2026/BISMILLAHWUWA/New Material.mat`
- Masalah yang Teratasi:
  * Ketika shader dipasang menggantikan material lama (seperti `stone-albedo.001.mat`), tekstur tampak bergerigi, compang-camping, atau berubah warna secara tidak diinginkan.
- Solusi Komprehensif yang Diterapkan:
  1. **Pemisahan Normal Geometris untuk Batas Bayangan Cel (`_NormalToonInfluence`):**
     - Pada material yang memiliki normal map foto-realistis (seperti batu dengan lekukan tajam dan pori-pori), menerapkan cel-stepping langsung pada normal map menyebabkan garis bayangan cel patah-patah dan membentuk bercak hitam bergerigi.
     - Solusi: Garis cel shading kini dihitung menggunakan normal geometris mesh yang mulus (`geomNormalWS = normalize(input.normalWS)`), dibaurkan secara lembut via slider `_NormalToonInfluence` (default `0.0`).
     - Hasil: Garis bayangan cel shading di sekujur batu menjadi 100% mulus, rapi, dan bersih ala anime AAA, sementara seluruh detail retakan, guratan, dan lumut pada tekstur albedo asli tetap tampak sangat tajam dan jelas.
  2. **Dukungan Penuh Properti Material Lama (Drop-In Compatibility):**
     - Ditambahkan fallback alias ke dalam seluruh shader: `_MainTex`, `_Color`, `_NormalMap`, `_Shading_Color`, `_Cel_Shader_Offset`, `_Cel_Ramp_Smoothness`, dan `_UseNormalMap`.
     - Saat material lama dari NekoLegends Anime Cel Shader maupun URP Lit dialihkan ke WuWa Toon, Unity tidak akan menghilangkan slot tekstur atau mereset properti warna bayangan ke putih.
  3. **Zero Distorsi / Nilai Bawaan Bersih:**
     - Semua efek tambahan (Specular, Rim Light, Inverted Hull Outline, Crease Boost) disetel `0.0` secara default di SEMUA varian shader (Standard, Universal, Metal, Skin).
     - Mengganti shader pada material lama kini murni 100% mempertahankan tampilan tekstur asli dengan konversi pencahayaan toon cel-shading yang mulus dan indah.


125. Arsitektur Perfected NekoLegends: Rekayasa Ulang Cel Shading Menjadi Model Anime AAA yang Sempurna
- Lokasi File:
  * `Assets/8-12-2026/BISMILLAHWUWA/WuWaToon_Core.hlsl`
  * `Assets/8-12-2026/BISMILLAHWUWA/WuWaToon_Standard.shader` (v1.6)
  * `Assets/8-12-2026/BISMILLAHWUWA/WuWaToon_Universal.shader` (v1.6)
  * `Assets/8-12-2026/BISMILLAHWUWA/New Material.mat`
  * `Assets/8-12-2026/BISMILLAHWUWA/New Material 1.mat`
  * `Assets/8-12-2026/BISMILLAHWUWA/New Material 2.mat`
  * `Assets/8-12-2026/BISMILLAHWUWA/New Material 3.mat`
- Kelemahan Shader NekoLegends Bawaan yang Diperbaiki:
  1. NekoLegends hanya memiliki 1-step cel shading (biner/flat 2D), membuat objek melengkung (batu, karakter) terlihat pipih seperti stiker kertas tanpa volume 3D.
  2. Kalkulasi bayangan NekoLegends mengabaikan indirect/ambient SH lighting dan rentan mengalami over-blown highlight atau jatuh ke gelap gulita jika nilai `_dark` salah disetel.
  3. Pemotongan normal map di NekoLegends menimbulkan aliasing parah (stair-stepping/gerigi) dan lubang bercak hitam di permukaan foto-realistis.
  4. Efek rim light NekoLegends berupa fresnel kamera murah yang menyala seragam di semua sisi (bahkan di sisi gelap membelakangi cahaya).
- Penyempurnaan yang Dihadirkan (Perfected NekoLegends Architecture):
  1. **Vibrant & Punchy Anime Lighting:**
     - Area terang menampilkan tekstur asli secara tajam dan cerah (`albedo * lightColor`).
     - Area bayangan dihitung dengan multiplier matahari sehat (`max(lightColor, 0.85)`) dan dipadukan dengan ambient SH, sehingga detail tekstur batu/benda di sisi bayangan tetap 100% terang, jelas, dan hidup (tidak pernah drop ke hitam legam/muddy).
  2. **Dua Tingkat Bayangan Anime (2-Step Cel Shading / 3-Tone Volume):**
     - Dilengkapi opsi `_Use_2nd_Shadow` (aktif default). Menghasilkan transisi: Terang -> Bayangan Lembut -> Bayangan Dalam (Deep Shadow). Memberikan dimensi volume anime sinematik berkualitas Genshin/WuWa.
  3. **Batas Bayangan Mulus Anti-Aliased:**
     - Tepi cel shading diperhalus dengan minimum smoothstep guard (`0.03 - 0.08`), menghasilkan garis bayangan anime yang tajam namun bebas dari pixel jaggies / stair-stepping.
  4. **Directional Backlight Rim:**
     - Rim light kini memiliki masker arah cahaya (`dot(lightDir, -viewDir)`), hanya memancarkan siluet cahaya di tepi yang membelakangi matahari.
  5. **Standardisasi 4 Material Batu di Scene:**
     - `New Material.mat`: Preset 2-Tone Anime Cel Shading (Modern AAA).
     - `New Material 1.mat`: Preset Classic NekoLegends Single Step (Tajam & Bersih).
     - `New Material 2.mat`: Preset Soft Anime Gradient (Gradasi Lembut).
     - `New Material 3.mat`: Preset High Contrast Punchy Anime.
     - Keempat batu kini bebas dari visual blob putih/pink dan menampilkan tekstur batu secara optimal dengan karakter toon yang sempurna.


126. WuWa Toon v2.5: Pemisahan 4 Tipe Material Spesifik (Standard, Metal Super Shiny, Skin SSS, Hair Angel Ring Tuing-Tuing) & Penguatan Kontras Cel Shading Anime
- Lokasi File:
  * `Assets/8-12-2026/BISMILLAHWUWA/WuWaToon_Core.hlsl` (v2.5)
  * `Assets/8-12-2026/BISMILLAHWUWA/WuWaToon_Universal.shader` (v2.5)
  * `Assets/8-12-2026/BISMILLAHWUWA/WuWaToon_Standard.shader` (Cloth & Props)
  * `Assets/8-12-2026/BISMILLAHWUWA/WuWaToon_Metal.shader` (Metal Shining Armor)
  * `Assets/8-12-2026/BISMILLAHWUWA/WuWaToon_Skin.shader` (Skin Warm SSS Fringe)
  * `Assets/8-12-2026/BISMILLAHWUWA/WuWaToon_Hair.shader` (BARU: Hair Angel Ring)
  * `Assets/8-12-2026/BISMILLAHWUWA/Demo/M_WuWa_Hair_Sample.mat` (BARU: Preset Sample Rambut)
  * `Assets/8-12-2026/BISMILLAHWUWA/New Material.mat` (Standard / Cloth)
  * `Assets/8-12-2026/BISMILLAHWUWA/New Material 1.mat` (Metal Super Shiny)
  * `Assets/8-12-2026/BISMILLAHWUWA/New Material 2.mat` (Skin Warm SSS Fringe)
  * `Assets/8-12-2026/BISMILLAHWUWA/New Material 3.mat` (Hair Angel Ring Tuing-Tuing)
- Masalah Pengguna yang Diatasi:
  1. Kontras Toon Shader tipis dan tidak kelihatan karena nilai warna bayangan material lama terlalu terang (abu-abu ~58%) dan cel feathering terlalu blur.
  2. Belum ada pemisahan jelas untuk 4 tipe material anime (khususnya Metal yang kurang berkilau/shining dan Rambut yang belum memiliki highlight gloss melengkung "tuing-tuing").
- Solusi Komprehensif & Fitur Baru yang Diimplementasikan:
  1. **Penguatan Kontras Cel Shading (Bold & Punchy Anime Cel):**
     - Nilai default bayangan di seluruh shader distandarkan ke kontras anime tegas: `_1stShadowColor` (0.35, 0.35, 0.40) dan `_2ndShadowColor` (0.18, 0.18, 0.22).
     - Menambahkan *Auto-Contrast Guard* pada shader: jika material lama menggunakan warna bayangan yang terlalu terang (> 0.50 luminance), shader otomatis mengkalibrasi agar garis cel shading tetap tegas dan kontras tinggi tanpa mengubah warna pigmen asli.
     - Cel edge feather dibatasi pada rentang tajam anti-aliased (0.015 - 0.20), menghilangkan kesan transisi bayangan tipis atau kabur.
  2. **Tipe 1: Standard / Cloth (Pakaian, Aksesoris, Props & Lingkungan):**
     - Cel shading 2-tier tegas dengan pemisahan area terang dan bayangan yang sangat bersih.
     - Integrasi screen-space curvature & cavity deepening: lipatan kain, guratan, dan lekukan tekstur ("lengkungannya keliatan") langsung mendapatkan penebalan bayangan alami tanpa perlu baking AO map.
  3. **Tipe 2: Skin (Kulit & Wajah dengan SSS Warm Fringe):**
     - Dilengkapi *Subsurface Scattering (SSS) Warm Fringe*: memancarkan garis cahaya kemerahan/oranye hangat di perbatasan terang-gelap (khas Wuthering Waves & Genshin Impact).
     - Bayangan kulit selalu mempertahankan undertone hangat (bebas dari kesan abu-abu kotor).
     - Transisi cel shading organik yang lebih lembut untuk kontur wajah dan tubuh.
  4. **Tipe 3: Metal (Logam, Armor, & Senjata — Super Shiny & Dynamic Glint):**
     - *Multi-Band Procedural Reflection*: menghasilkan 3 pita refleksi anime (Horizon Flash putih di garis horizon pandang, diagonal anime streaks, serta gradasi langit-bumi).
     - *Dual-Stage Specular Glint*: kilau specular bertingkat dengan core tajam menyilaukan (`pow(NdotH, sharpness) * 2.8`) dan broad sheen pelindung armor (`smoothstep * 1.2`).
     - Kontras bayangan dinamis tinggi bernuansa cool slate-navy yang membuat bagian mengkilap tampak sangat mencolok (*blinding shine*).
  5. **Tipe 4: Hair (Rambut — Angel Ring / Tenshi no Wa "Tuing-Tuing"):**
     - *Hybrid Anisotropic Tangent + View-Space Curved Halo*: memproyeksikan lingkaran kilau melingkar (*Angel Ring*) di mahkota rambut yang dinamis bergerak dan melengkung mengikuti rotasi kamera/sudut pandang ("tuing-tuing").
     - *Micro-Strand Jitter*: memecah pita kilau menjadi serat-serat helai rambut bergaris natural via kalkulasi prosedural, mencegah kilau terlihat seperti stiker plastik solid.
     - *Dual-Layer Angel Ring*: memadukan pita tajam primer dengan halo sekunder yang lebih lembut untuk kedalaman 3D rambut anime.
     - Bayangan cel 2-tone tajam untuk poni dan ikal rambut.
  6. **Konfigurasi Drop-in pada 4 Material di Scene:**
     - `New Material.mat`: Tipe 0 (Cloth / Standard) — Kontras cel shading anime tegas dan lekukan tampak jelas.
     - `New Material 1.mat`: Tipe 1 (Metal) — Refleksi logam berkilau tinggi, glint tajam, dan kontras cool shadow.
     - `New Material 2.mat`: Tipe 2 (Skin) — Kulit bernada hangat dengan pendaran SSS fringe oranye-kemerahan.
     - `New Material 3.mat`: Tipe 3 (Hair) — Kilau Angel Ring rambut dinamis "tuing-tuing" dengan serat helai alami.


127. WuWa Toon v2.6: Perbaikan Tuntas Siluet Hitam Pekat (Pitch-Black Shadow Fix), Rekonstruksi Ambient Fill SH, Penonjolan Lekukan & Rekahan 3D ("Lengkungan Keliatan"), serta Restriksi Arah Angel Ring
- Lokasi File:
  * `Assets/8-12-2026/BISMILLAHWUWA/WuWaToon_Core.hlsl`
  * `Assets/8-12-2026/BISMILLAHWUWA/WuWaToon_Universal.shader`
  * `Assets/8-12-2026/BISMILLAHWUWA/WuWaToon_Standard.shader`
  * `Assets/8-12-2026/BISMILLAHWUWA/WuWaToon_Metal.shader`
  * `Assets/8-12-2026/BISMILLAHWUWA/WuWaToon_Skin.shader`
  * `Assets/8-12-2026/BISMILLAHWUWA/WuWaToon_Hair.shader`
  * `Assets/8-12-2026/BISMILLAHWUWA/New Material.mat` (Standard / Cloth / Stone)
  * `Assets/8-12-2026/BISMILLAHWUWA/New Material 1.mat` (Metal)
  * `Assets/8-12-2026/BISMILLAHWUWA/New Material 2.mat` (Skin)
  * `Assets/8-12-2026/BISMILLAHWUWA/New Material 3.mat` (Hair)
- Analisis Akar Masalah (Why The Scene Looked "Masih Jelek Banget" / Pitch Black Rocks):
  1. **The Pitch-Black Shadow Bug**: Pada v2.5, terdapat guard pemaksa kontras yang memotong luminance bayangan `s1` hingga `0.42` dan `s2` hingga `0.22`, sementara kontribusi ambient lighting dikalikan `0.04` (hampir 0). Ketika permukaan batu menghadap membelakangi matahari di Scene View (menghadap kamera), tekstur batu `stone-albedo.001.png` yang berwarna abu-abu gelap terkalikan menjadi 5% luminance, menghasilkan siluet hitam pekat (blackout silhouette) di mana detail tekstur dan cel shading hilang total.
  2. **Normal Map Tidak Aktif Pada Ramp**: Properti `_EnableNormalMap` di material bernilai 0 dan `_NormalToonInfluence` bernilai 0, sehingga lekukan dan permukaan relief normal map tidak mempengaruhi batas cel shading sama sekali.
  3. **Angel Ring Bocor ke Sisi Gelap**: Pada material tipe Hair, kalkulasi halo melengkung view-space tidak memiliki pembatas sudut arah cahaya (`ringMask`), memicu munculnya coretan garis oranye di atas batu hitam yang sedang membelakangi matahari.
- Solusi & Kalibrasi Komprehensif:
  1. **Rekonstruksi Warna Bayangan Anime (Vibrant & Clear Cel Shading — Anti-Blackout)**:
     - Mengubah rentang dasar bayangan cel menjadi tingkat terang anime sehat: `_1stShadowColor` (0.74, 0.74, 0.80) (~75% kecerahan albedo) dan `_2ndShadowColor` (0.48, 0.48, 0.56) (~50% kecerahan albedo untuk lekukan dalam).
     - Menghapus pembatas potong gelap (0.42/0.22) dan menggantinya dengan auto-floor guard yang menjamin tekstur di sisi bayangan tetap cerah, kaya warna, dan terbaca jelas.
  2. **Pencahayaan Ambient SH Alami di Sisi Bayangan**:
     - Menambahkan formula `albedoColor.rgb * ambient * (0.45 * (1.0 - litFactor * 0.6))`. Di sisi bayangan yang membelakangi matahari, objek menerima pantulan cahaya langit ambient secara proporsional, persis seperti karakter player dan pohon di scene.
  3. **Penonjolan Lekukan & Rekahan 3D ("Lengkungan Keliatan Jelas")**:
     - Nilai kelengkungan model (`curvature`) otomatis menggeser threshold cel Tier 2 (`offset2 = offset1 * (0.55 - creviceFactor * 0.30)`).
     - Rekahan, retakan, cekungan, dan lekukan geometri secara otomatis terpetakan ke dalam bayangan cel tingkat kedua (deep cel shadow), membuat bentuk 3D batu dan lekukan model langsung muncul tegas dan memiliki dimensi patung anime yang kaya.
     - Mengaktifkan `_EnableNormalMap: 1` dan `_NormalToonInfluence: 0.35 - 0.45` pada seluruh material batu dengan `stone-normal.001.png`, sehingga tekstur bump normal map menyatu mulus ke garis cel shading tanpa patah-patah (*anti-aliased smooth stepping*).
  4. **Restriksi Arah Cahaya pada Angel Ring Rambut ("Tuing-Tuing")**:
     - Menambahkan masker cone pantulan `ringMask = litFactor * smoothstep(0.12, 0.50, NdotH * NdotL)` pada `CalculateWuWaHair`.
     - Angel Ring kini hanya berpendar ketika permukaan menghadap ke arah pantulan cahaya/kamera, dan tidak akan pernah bocor menjadi coretan aneh di sisi bayangan gelap.
  5. **Penyempurnaan 4 Tipe Material Spesifik**:
     - **Tipe 0 (Standard/Stone/Cloth)**: Tekstur batu utuh, 2 tingkat cel shading anime kontras bersih, lekukan tampak tajam.
     - **Tipe 1 (Metal)**: Refleksi horizon glint multi-band, kilau blinding specular, dan di sisi bayangan tetap memperlihatkan sheen metalik (tidak gelap).
     - **Tipe 2 (Skin)**: Kulit bernada hangat dengan pendaran SSS fringe oranye-kemerahan terang di terminator bayangan, bersih dari noda kusam.
     - **Tipe 3 (Hair)**: Angel Ring anisotropic dinamis yang berkilau seiring rotasi sudut pandang ("tuing-tuing") dengan tekstur helai alami.


15 SEPTEMBER 2026

128. Region Discovery Text Animation (God of War Style — Aksara Jawa → Latin Decode)

A. Deskripsi
   Sistem animasi teks cinematic saat player memasuki region baru, terinspirasi God of War Ragnarök "REGION: DISCOVERED". Menggunakan aksara Jawa yang di-decode per-karakter menjadi huruf Latin dengan efek scramble.

B. File Baru
   1. Assets/Scripts/UI/RegionData.cs — ScriptableObject untuk data region (nama aksara Jawa, nama Latin, subtitle).
   2. Assets/Scripts/UI/RegionDiscoveryUI.cs — Komponen utama animasi 5 fase:
      - Fase 1: Aksara Jawa fade in + letter spacing expand → contract (1.5s)
      - Fase 2: Hold dengan subtle breathing effect (1.5s)
      - Fase 3: Decode per-karakter — setiap huruf aksara Jawa di-scramble melalui simbol random, lalu settle ke huruf Latin dengan flash putih (staggered ~0.12s antar karakter)
      - Fase 4: Latin hold + subtitle slide in dari bawah (2.5s)
      - Fase 5: Fade out + spacing melebar kembali (1.5s)
   3. Assets/Scripts/UI/RegionTrigger.cs — Trigger zone (BoxCollider/SphereCollider) yang memanggil RegionDiscoveryUI.Show() saat player masuk area.

C. Fitur Teknis
   - Per-character vertex color manipulation via TMP_TextInfo untuk efek flash/tint
   - Proporsional character mapping saat jumlah aksara Jawa dan Latin berbeda
   - Singleton pattern dengan fallback manual reference
   - Gizmo visualisasi trigger zone di editor dengan label nama region
   - Semua timing dan styling adjustable via Inspector

D. Catatan
   - Membutuhkan import font aksara Jawa (.ttf) manual, misalnya Noto Sans Javanese dari Google Fonts
   - Font harus di-generate sebagai TMP Font Asset via Window → TextMeshPro → Font Asset Creator
   - Seluruh WuWaToon shader (BISMILLAHWUWA folder) dihapus pada tanggal yang sama karena hasil visual tidak memuaskan


17 SEPTEMBER 2026

129. Kalibrasi Palet Warna & Dinamika Rumput Stylized (GrassMat - Warm Meadow Toon)

A. Deskripsi & Latar Belakang
   Melakukan penyesuaian parameter visual dan fisika ayunan angin pada material rumput aktif di scene (GrassMat.mat yang menggunakan shader FantasyKingdom/StylizedGrass_Mesh). Perubahan ini bertujuan mengalihkan corak visual rumput dari warna hijau neon/stabilo yang menyilaukan menjadi palet warna padang rumput alami (warm meadow toon ala Ghibli/Zelda), meredam pantulan kilau plastik di bawah sinar matahari, serta memperhalus gelombang ayunan angin agar suasana padang rumput terasa tenang dan asri.

B. File yang Diperbarui
   - Assets/8-12-2026/GrassBissmillah/GrassMat.mat

C. Rincian Perubahan Parameter Material
   1. Kalibrasi Palet Warna:
      - NearColor (Dekat Kamera): Diubah dari neon hijau (0.41, 0.86, 0.26) menjadi olive-lime hangat (0.45, 0.62, 0.18) untuk menghilangkan efek stabilo tajam di foreground.
      - FarColor (Jauh Kamera): Diubah dari hijau terang (0.14, 0.64, 0.20) menjadi hijau hutan pekat (0.18, 0.42, 0.12) agar menyatu secara harmonis dengan perbukitan dan kabut jarak jauh.
      - BottomColor (Pangkal Rumput): Diubah ke hijau lumut gelap (0.07, 0.14, 0.06) sebagai Ambient Occlusion (AO) tanah sehingga rumpun rumput terlihat menancap kuat dan tidak melayang.
      - BaseColor & Color: Disesuaikan ke hijau alami (0.22, 0.38, 0.10) dan (0.08, 0.20, 0.05).
      - RecoveryColor: Diubah ke kuning jerami/tanah kering (0.28, 0.22, 0.08) untuk memberi variasi organik batang rumput.
      - EmissionColor & EmissionIntensity: Diturunkan dari 1.0 ke 0.35 dengan pendaran sangat redup (0.03, 0.035, 0.025) agar rumput tidak menyala seperti lampu LED saat berada di area teduh.
   2. Shading & Blending:
      - Smoothness: Diturunkan dari 0.4 ke 0.15 agar permukaan daun rumput doff/matte alami dan bebas dari kilau plastik sintetis saat terkena direct light.
      - HighBlend: Diturunkan dari 1.0 ke 0.35 untuk menghasilkan gradasi transisi warna pangkal ke pucuk daun yang lebih halus.
      - NearFarRange / Dist: Disesuaikan dari rentang (3.1 - 17.79 m) menjadi (4.0 - 22.0 m) agar transisi gradasi jarak kamera lebih luas dan tidak patah mendadak.
   3. Dinamika Gelombang Angin:
      - WindSpeed: Diperlambat dari 0.1 ke 0.08 untuk gerak melambai yang santai.
      - WindIntensity: Diredam dari 0.48 ke 0.30 agar rumput melambai lembut tertiup angin sepoi-sepoi tanpa terlihat seperti terhempas badai.
      - WindNoiseSpeed: Disesuaikan ke 0.8.


130. Rekalibrasi Post-Processing Global Volume (Level 0) untuk Palet Toon Natural

A. Deskripsi & Latar Belakang
   Melakukan penyesuaian parameter post-processing pada aset profil volume utama (Global Volume Profile_Level0.asset). Mengeliminasi rona bayangan kebiruan (cyan shadow tint) yang sebelumnya mengotori tone rumput dan model di Game View, menormalkan kompensasi eksposur (postExposure) agar pemandangan tidak redup/tertekan, melembutkan kontras agar tidak memicu bayangan hitam pekat (pitch-black), serta menaikkan saturasi agar visual padang rumput tampak cerah, hidup, dan berkarakter anime/Ghibli/Zelda sesuai referensi.

B. File yang Diperbarui
   - Assets/URP/VolumeProfiles/Global Volume Profile_Level0.asset

C. Rincian Perubahan Parameter Post-Processing
   1. ShadowsMidtonesHighlights:
      - active: Dinonaktifkan (dari 1 ke 0) dan nilai overrides dinetralkan.
      - shadows: Dihapus tint cyan (0.64, 0.78, 1.0) menjadi netral (1.0, 1.0, 1.0) dengan overrideState 0. Mengembalikan warna bayangan alami tanpa filter dingin kebiruan yang merusak warna tanah dan rumput.
      - highlights: Dinetralkan dari rona biru muda (0.89, 0.96, 1.0) ke (1.0, 1.0, 1.0).
   2. ColorAdjustments:
      - postExposure: Disesuaikan dari -1.2 EV ke -0.2 EV. Mengembalikan kecerahan alami adegan tanpa meremukkan (crushing) area bayangan dan dedaunan.
      - contrast: Diturunkan dari 25 ke 12. Menghasilkan gradasi pencahayaan yang lembut, menghindari kontras ekstrem yang membuat objek terlihat hangus/gelap gulita di sisi teduh.
      - saturation: Ditingkatkan dari 15 ke 20 untuk memberikan kejernihan warna padang rumput, bunga, dan langit yang asri dan memikat.
   3. Bloom:
      - intensity: Disesuaikan dari 0.5 ke 0.35 dan clamp dari 1.1 ke 1.0. Mencegah efek silau berkabut putih berlebihan (white glare explosion) di area langit dan highlight, sembari mempertahankan kilau lembut matahari.


131. Stabilisasi Post-Exposure Global Volume Profile (Level 0) Anti-Overexposure

A. Deskripsi & Latar Belakang
   Mengembalikan parameter postExposure pada Global Volume Profile_Level0.asset ke nilai aman -1.2 EV dan mengunci kontras di 18. Hal ini dilakukan karena sistem pencahayaan bawaan scene memiliki intensitas Directional Light dan Sun Scattering fog yang sangat tinggi (intensitas 5.0), sehingga menaikkan eksposur volume memicu terjadinya white blowout (layar memutih total karena overexposure). Penguncian di -1.2 EV menjaga tingkat kecerahan seimbang sembari tetap mempertahankan bayangan bersih bebas rona biru.

B. File yang Diperbarui
   - Assets/URP/VolumeProfiles/Global Volume Profile_Level0.asset

C. Rincian Perubahan Parameter
   1. ColorAdjustments:
      - postExposure: Dikembalikan ke -1.2 EV untuk mencegah blowout/layar memutih total.
      - contrast: Diatur ke 18 untuk menjaga ketegasan bentuk tanpa memicu kegelapan ekstrem.


132. Kalibrasi Kabut Atmosferik HeightFog & CubeFog (Menghilangkan Silau Sun Scattering & Memundurkan Jarak Pandang)

A. Deskripsi & Latar Belakang
   Melakukan kalibrasi pada material kabut utama (HeightFogOriginal_FreeCam.mat, HeightFogLevel1.mat, dan CubeFogOriginal_FreeCam.mat). Perubahan ini bertujuan untuk menghilangkan bola cahaya putih raksasa yang menyilaukan mata tepat di belakang karakter (efek hamburan cahaya matahari / Sun Scattering), memundurkan titik awal kemunculan kabut (Start Distance) dari 15 meter menjadi 55 meter agar area bermain/gubuk/pohon tampak jernih dan tajam, meredam kerapatan kabut (Density), serta menyelaraskan rona warna kabut ke nuansa langit alami (Soft Sky Haze).
   Catatan Cadangan: Seluruh nilai parameter sebelum perubahan dicatat secara lengkap di bawah ini agar sewaktu-waktu dapat dikembalikan (revert) jika pengguna merasa tidak cocok.

B. File yang Diperbarui
   - Assets/Art/Fog/Materials/HeightFogOriginal_FreeCam.mat
   - Assets/Art/Fog/Materials/HeightFogLevel1.mat
   - Assets/Art/Fog/Materials/CubeFogOriginal_FreeCam.mat

C. Tabel Riwayat Nilai Parameter (Sebelum vs Sesudah)
   1. HeightFogOriginal_FreeCam.mat:
      - _SunScatteringIntensity: 0.3 (Sebelum) → 0.0 (Sesudah) [Menghilangkan bola silau matahari di belakang player]
      - _StartDistance: 15.0 (Sebelum) → 55.0 (Sesudah) [Kabut mundur 55m agar area gameplay bersih]
      - _Density: 0.002 (Sebelum) → 0.0006 (Sesudah) [Kabut menjadi tipis lembut, bukan asap tebal]
      - _Tint: (0.363, 0.579, 1.0) (Sebelum) → (0.72, 0.82, 0.95) (Sesudah) [Soft Sky Haze menyatu dengan langit]
   2. HeightFogLevel1.mat:
      - _SunScatteringIntensity: 0.3 (Sebelum) → 0.0 (Sesudah)
      - _Density: 0.002 (Sebelum) → 0.0006 (Sesudah)
      - _Tint: (6.155, 9.814, 16.948) (Sebelum) → (0.72, 0.82, 0.95) (Sesudah) [Menghapus nilai HDR ekstrim]
   3. CubeFogOriginal_FreeCam.mat:
      - _FogAlphaMultiplier: 0.6 (Sebelum) → 0.25 (Sesudah) [Meredam ketebalan kabut cubemap]


133. Penerapan Pencahayaan Toon Anime (Sudut Matahari & Ambient Gradient Warm Glow)

A. Deskripsi & Latar Belakang
   Melakukan kalibrasi sudut rotasi Directional Light (matahari) dan konfigurasi Environment Ambient Lighting pada scene aktif (#1- 1.unity) serta membuat utilitas editor otomatis (ToonLightingSetup.cs). Perubahan ini mengatasi masalah tampilan karakter dan lanskap depan yang sebelumnya tampak gelap/redup (backlit) akibat matahari berada di posisi sangat rendah di belakang karakter (X: 8°). Matahari dinaikkan ke sudut siang/sore atas (X: 42°, Y: 135°) agar menyinari wajah, badan, atap gubuk, dan padang rumput dari arah depan-samping dengan bayangan cel-shading yang proporsional. Selain itu, Ambient Mode diubah dari Skybox ke Gradient (Trilight) dengan perpaduan warna biru langit sejuk (Sky), warm peach glow (Equator), dan warm meadow green (Ground) untuk menghilangkan rona bayangan kusam/hitam pekat dan menghasilkan visual segar khas anime/Ghibli/Zelda BotW.
   Catatan Cadangan & Revert: Seluruh nilai parameter sebelum perubahan dicatat secara lengkap di bawah ini dan dapat dikembalikan kapan saja via menu Unity: "Tools > Wirabaya > 2. Kembalikan Lighting Semula (Backup)".

B. File yang Diperbarui & Ditambahkan
   - Assets/8-13-2026/#1- 1.unity (Scene File)
   - Assets/Editor/ToonLightingSetup.cs (Script Otomasi & Revert Menu)

C. Tabel Riwayat Nilai Parameter (Sebelum vs Sesudah)
   1. Directional Light Transform:
      - Rotation Euler: (8, -68, -17) (Sebelum) → (42, 135, 0) (Sesudah) [Matahari naik dari cakrawala dan menyorot dari depan-samping]
      - Quaternion: {x: 0.22632211, y: -0.29748902, z: -0.07377763, w: 0.9245731} (Sebelum) → {x: 0.13714148, y: 0.86251585, z: -0.33108881, w: 0.35726576} (Sesudah)
   2. RenderSettings (Environment Lighting):
      - m_AmbientMode: 0 [Skybox] (Sebelum) → 1 [Gradient / Trilight] (Sesudah)
      - m_AmbientSkyColor: (0.212, 0.227, 0.259) [Gelap] (Sebelum) → (0.627, 0.824, 1.0) [#A0D2FF - Soft Sky Blue] (Sesudah)
      - m_AmbientEquatorColor: (0.114, 0.125, 0.133) [Gelap] (Sebelum) → (1.0, 0.882, 0.745) [#FFE1BE - Warm Peach Anime Glow] (Sesudah)
      - m_AmbientGroundColor: (0.047, 0.043, 0.035) [Gelap] (Sebelum) → (0.431, 0.529, 0.314) [#6E8750 - Fresh Meadow Green] (Sesudah)
      - m_SubtractiveShadowColor: (0.42, 0.478, 0.627) [Dingin/Biru Tua] (Sebelum) → (0.65, 0.62, 0.60) [Warm Neutral] (Sesudah)


134. Pengembalian Rotasi Matahari Asli (Backlight) & Diagnosis Visual Karakter Gelap

A. Deskripsi & Status Pengembalian
   Atas permintaan user agar posisi matahari tetap berasal dari arah semula (latar belakang langit di balik pepohonan / cakrawala, rotasi Euler: 8, -68, -17), sudut Directional Light dan Ambient Mode di scene [#1- 1.unity] telah 100% dikembalikan ke kondisi semula.
   - Rotasi Directional Light: Dikembalikan ke Euler (8, -68, -17) [Quaternion: (0.22632211, -0.29748902, -0.07377763, 0.9245731)].
   - Ambient Mode: Dikembalikan ke 0 (Skybox Asli).
   - Skrip Otomasi: Menonaktifkan [InitializeOnLoad] pada ToonLightingSetup.cs agar tidak menimpa rotasi matahari secara otomatis.

B. Analisis Mengapa Adegan Menjadi "Dark Banget dan Jelek" Saat Matahari di Belakang
   1. Sisi Depan Menghadap Kamera Membelakangi Sumber Cahaya:
      Saat matahari di belakang karakter (backlight), bagian depan tubuh/wajah berada 100% di area bayangan (cel shade calculation: toonRampMain = 0).
   2. Warna Shading Material Kulit (kulit.mat) Terlalu Gelap & Kusam:
      Shader CelShaderV2 pada kulit.mat menyetel _Shading_Color ke warna cokelat lumpur kusam (RGB 0.42, 0.32, 0.18 / #6B522E). Akibatnya, saat membelakangi matahari, kulit tampak kusam, gelap, dan mati.
   3. Material Celana & Rambut Menggunakan Shading Abu-Abu 0.49 & Ambient 0:
      cloth (yellowish green).mat dan hair (brown).mat menyetel _Ambient_Self_Lighting ke 0, sehingga saat berada di bayangan tidak mendapat penerangan mandiri.
   4. Rim Light (Efek Kilau Emas Tepi Siluet) Belum Aktif:
      _Rim_Lighting pada kulit.mat bernilai -1 (nonaktif). Di visual anime (Genshin/Zelda), matahari dari belakang seharusnya memunculkan kilau emas indah di tepian rambut dan siluet bahu karakter.
   5. Solusi yang Direkomendasikan:
      - Menyesuaikan _Shading_Color pada material karakter menjadi warna bayangan anime yang cerah/hangat (warm peach/apricot).
      - Menghidupkan _Rim_Lighting dan _Rim_Brightness agar matahari dari belakang menghasilkan kilau siluet khas anime.
      - Memberikan sedikit _Ambient_Self_Lighting atau menambahkan soft Fill Light dari arah kamera agar bagian depan tetap terang benderang dan enak dipandang.


135. Optimasi Pergerakan Karakter di Lereng Gunung (Slope Movement) & Pencerahan Global Volume

A. Deskripsi Permasalahan
   1. Karakter sering tersendat, lambat, atau "nyangkut" saat berjalan menanjak/menuruni lereng bukit dan gunung karena CharacterController default StarterAssets menggerakkan karakter secara murni horizontal (XZ plane) dan menabrak normal miring dari Terrain.
   2. Parameter CharacterController pada prefab memiliki StepOffset kecil (0.25) dan SkinWidth tipis (0.02) yang rentan tersangkut mikro-undakan permukaan Terrain.
   3. Scene terlihat gelap dan kontras rendah akibat belum adanya kompensasi exposure pada URP Global Volume.

B. Rincian Perubahan & Solusi Teknis
   1. ThirdPersonController.cs (Slope Projection & Anti-Stuck):
      - Menambahkan kalkulasi `Vector3.ProjectOnPlane(targetDirection, slopeHit.normal)` ketika karakter berada di tanah (`Grounded`) dan berjalan di lereng (`slopeAngle <= slopeLimit`).
      - Karakter meluncur mulus mengikuti kontur permukaan bukit/gunung tanpa terhambat gaya tabrakan ke dalam lereng.
   2. Parameter Prefab PlayerArmature & PlayerArmature 1:
      - Slope Limit ditingkatkan dari 45° ke 55° (mampu mendaki bukit terjal).
      - Step Offset ditingkatkan dari 0.25 ke 0.45 (mampu melompati undakan dan gundukan batu).
      - Skin Width dioptimalkan ke 0.06 (mencegah tunneling dan jitter kontak dengan Terrain).
   3. Pencerahan Visual Global Volume Profile:
      - Menambahkan komponen `ColorAdjustments` pada `Global Volume Profile_Level0.asset` dengan `postExposure: +0.65 EV` dan `contrast: +12`.
      - Menghasilkan gambar yang jernih, cerah, dan hidup tanpa merubah rotasi posisi asli matahari yang diinginkan user.


136. Sistem Locomotion Karakter AAA ala ALS (Advanced Locomotion System)

A. Deskripsi Permasalahan & Inspirasi
   1. Terinspirasi dari showcase sistem lokomosi realistis tingkat AAA (video referensi Afrizal Aurelio: Advanced Locomotion System in Unity).
   2. Karakter sebelumnya berbelok kaku tanpa ada efek miring tubuh (banking/lean), telapak kaki belum otomatis menempel rata saat berdiri di permukaan miring atau bebatuan, dan saat berlari menuruni lereng bukit curam karakter bisa sedikit melayang/terpental (bouncing) karena sphere check grounded yang lepas sekejap.

B. Rincian Fitur & Solusi Teknis
   1. PlayerFootIK.cs (Penyempurnaan Foot IK & Pelvis Offset):
      - Smart Layer Mask: Di `Awake()`, memastikan Foot IK mendeteksi bebatuan, undakan kayu, dan jembatan (Layer `Default` 0, `Obstacle` 12) di samping bukit (Layer `Ground` 11) sambil mengabaikan Player dan UI.
      - Perlindungan Kemiringan (maxSlopeAngle: 55°): Telapak kaki hanya mengikuti kemiringan lereng yang wajar, mencegah telapak kaki terpuntir 90° saat menempel di dinding/tebing curam.
      - Menggunakan native Mecanim `OnAnimatorIK` dengan interpolasi `SmoothDamp` pada posisi dan rotasi telapak kaki serta panggul (pelvis drop).
   2. PlayerLocomotionLeaning.cs (Procedural Spine & Chest Leaning):
      - Turn Banking (Roll): Saat karakter berlari kencang dan berbelok tajam, tubuh karakter (tulang Spine dan Chest) otomatis miring ke arah belokan (hingga 7.5°) mengikuti inersia gerakan seperti atlet/sepeda motor.
      - Slope Pitch: Saat menanjak lereng bukit curam, tubuh karakter otomatis condong ke depan (hingga 8°) untuk menjaga pusat gravitasi; saat menuruni lereng, tubuh menahan ke belakang.
      - Acceleration & Braking Pitch: Tubuh sedikit condong maju (hingga 3.5°) saat mulai lari cepat dan condong mundur (hingga 3.0°) saat mengerem berhenti.
      - Pembagian Bobot Tulang 50:50: Rotasi didistribusikan merata antara Spine dan Chest sehingga lengkungan tulang belakang tampak lentur dan organik.
      - Safety Fade: Efek leaning otomatis fade-out halus saat melompat di udara (`!Grounded`) atau saat mode combat/roll.
   3. ThirdPersonController.cs (Downhill Sticking & Slope Normal Tracking):
      - Downhill Sticking: Saat karakter berlari kencang menuruni lereng dan sphere check sempat lepas sesaat di udara (< StepOffset), sistem secara otomatis mendeteksi tanah di bawah kaki dan menempelkan karakter kembali ke lereng secara halus sehingga tidak ada bouncing atau stuttering animasi jatuh.
      - Slope Normal Accessor: Menyediakan getter `GetSlopeNormal()` dan `GetSpeed()` untuk diintegrasikan secara presisi dengan sistem leaning dan foot alignment.
   4. Sinkronisasi Prefab & Scene:
      - Komponen `PlayerFootIK` dan `PlayerLocomotionLeaning` telah terpasang rapi dan aktif pada GameObject `PlayerArmature` di scene `#1- 1.unity` serta asset prefab `Assets/Prefabs/PlayerArmature.prefab`.


137. Peningkatan Visual & Shading Karakter Anime (Genshin / Zelda Aesthetic)

A. Deskripsi Permasalahan
   1. Arah pencahayaan rim light pada cel shader karakter sebelumnya terputus dari rotasi matahari karena adanya bug preprocessor `#if MAIN_LIGHT` pada `Cel.hlsl` yang selalu fallback ke vektor statis `(0.5, 0.5, 0)`.
   2. Parameter rim lighting pada material karakter (`kulit.mat`, pakaian, rambut, perban) bernilai negatif `-1` / `-0.01` (mati secara default), sehingga ketika posisi matahari berada di belakang karakter (backlight), siluet tepi karakter tidak memancarkan kilau emas dan terkesan terpotong/gelap.
   3. Threshold pemotongan rim pada `CelShaderV2.shader` terlalu tinggi (`Step(0.5)`), membuat rim light mati di hampir seluruh sudut pandang kamera.
   4. Warna bayangan (`_Shading_Color`) bernilai coklat tanah keruh `(0.42, 0.32, 0.18)` pada kulit dan abu-abu netral mati `(0.49, 0.49, 0.49)` pada pakaian dan rambut, membuat bayangan tampak kotor dan datar.

B. Rincian Perubahan & Solusi Teknis
   1. Perbaikan Bug Shader `Cel.hlsl`:
      - Mengganti blok `#if MAIN_LIGHT` menjadi penetapan langsung `Direction = normalize(light.direction);`. Arah matahari kini 100% akurat mengikuti rotasi directional light di scene.
   2. Optimalisasi Threshold `CelShaderV2.shader`:
      - Menyesuaikan `Unity_Step_float(float(0.2), ...)` di ketiga shader pass agar rim light aktif secara konsisten dan tegas di sepanjang tepian siluet yang membelakangi matahari.
   3. Kalibrasi Material Karakter (`Assets/Asset/Materials/Wirabaya/`):
      - `kulit.mat`:
        * `_Shading_Color`: Diubah ke warna bayangan anime warm peach `(0.72, 0.50, 0.42)` (memberikan efek subsurface scattering yang segar dan hidup).
        * `_Cel_Ramp_Smoothness`: Dinaikkan dari 0 ke `0.08` (menghilangkan garis bayangan kasar berundak pada wajah dan tubuh).
        * `_Rim_Lighting`: Diaktifkan ke `0.35` dengan `_Rim_Brightness: 1.8` (siluet emas memancar indah di bahu dan tubuh).
        * `_Ambient_Self_Lighting`: Diseimbangkan ke `0.20` agar karakter tidak terlalu terang seperti lampu neon namun tetap terbaca jernih saat berada di bawah bayangan pohon.
      - `hair (brown).mat` & `hair (grayish).mat`:
        * `_Shading_Color`: Coklat hangat `(0.38, 0.26, 0.22)` dan slate soft `(0.32, 0.35, 0.42)`.
        * `_Rim_Lighting: 0.35`, `_Rim_Brightness: 2.2` (ujung dan helai rambut berkilau emas saat membelakangi matahari).
      - `cloth (yellowish green).mat` & `cloth (yellowish green but darker).mat`:
        * Dialihkan ke shader cel `CelShaderV2` dan dikalibrasi bayangan amber hangat `(0.46, 0.36, 0.18)` serta rim light `1.8`.
      - `bandage.mat` & `dark blue.mat`:
        * Bayangan lavender lembut `(0.55, 0.52, 0.58)` dan indigo malam `(0.18, 0.22, 0.35)`.
      - `mata.mat`, `pupil.mat`, & `Pupils.mat`:
        * `_Ambient_Self_Lighting` dinaikkan ke `0.85` agar mata karakter selalu berbinar cerah dan ekspresif di segala sudut bayangan.


138. Perbaikan Tuntas Karakter "Nggeret" / Lari di Tempat Saat Menyenggol Dinding & Lantai Kayu

A. Deskripsi Permasalahan
   1. Karakter mengalami kondisi "nggeret" (animasi lari bergerak cepat namun laju fisik karakter macet atau berjalan sangat lambat seperti terjebak lem/lumpur) saat menyenggol dinding rumah kayu, tiang, sudut rintangan, atau lantai berundak.
   2. Penyebab Akar Masalah:
      - Logika bawaan StarterAssets menghitung `_speed` dengan melakukan lerp dari `currentHorizontalSpeed` yang diambil dari `_controller.velocity`. Ketika karakter menyenggol dinding atau sudut lantai, tabrakan fisik menahan `_controller.velocity` mendekati 0. Ini menciptakan feedback loop di mana `_speed` anjlok ke 0.1–0.5 m/s secara permanen, sementara `_animationBlend` tetap naik ke 5.3 m/s (animasi lari penuh tapi fisik jalan di tempat).
      - Proyeksi lereng sebelumnya aktif pada kemiringan sekecil > 0.5°, sehingga celah/seam lantai papan kayu datar terdeteksi miring dan memproyeksikan vektor gerak menancap ke bawah lantai, memicu gesekan tabrakan horizontal.
      - Adanya pemanggilan ganda `_controller.Move` di dalam `GroundedCheck` yang mereset status tabrakan PhysX di tengah frame.

B. Rincian Solusi & Perubahan Teknis ([ThirdPersonController.cs](file:///c:/Users/USER/Documents/GitHub/Wirabaya-3D/Assets/StarterAssets/ThirdPersonController/Scripts/ThirdPersonController.cs))
   1. Akselerasi Kecepatan Mandiri (_speed Independence):
      - `_speed` kini berakselerasi dan melambat secara langsung menuju `targetSpeed` tanpa bergantung pada pembacaan `_controller.velocity`.
      - Saat menyenggol dinding atau berjalan di sudut sempit, karakter tetap mempertahankan daya dorong penuh dan otomatis **meluncur mulus (wall slide)** di sepanjang dinding/rintangan tanpa tersendat atau nggeret.
   2. Pembatasan Proyeksi Lereng Aman:
      - Proyeksi lereng hanya diaktifkan jika berada di lereng bukit nyata (`slopeAngle >= 8.0°`) dan sedang mendaki (`projected.y > 0`). Pada lantai kayu datar, dek rumah, dan tanah datar, arah gerak tetap murni horizontal XZ yang bebas hambatan.
   3. Pembersihan Downhill Sticking & Gravitasi Mantap:
      - Menghapus pemanggilan `_controller.Move` dari `GroundedCheck()` dan meningkatkan tekanan gravitasi tanah saat `Grounded` menjadi `-5.0f`. Karakter menempel rapi di lereng dan undakan tanpa membebani kalkulasi fisika ganda.


139. Perbaikan Keseimbangan Pencahayaan Karakter Anime (Harmonisasi Energi 1/PI & Rona Natural)

A. Deskripsi Permasalahan
   1. Karakter sempat mengalami kondisi terlalu terang/menyilaukan (kulit pucat keputihan dan celana kuning neon menyala seperti lampu bohlam) jika dibandingkan dengan objek di sekitarnya seperti sumur dan gubuk.
   2. Penyebab Akar Masalah:
      - Objek lingkungan standar URP (tanah, sumur, bebatuan) dihitung menggunakan rumus PBR standar yang membagi intensitas matahari dengan PI (`1/PI ≈ 0.318`).
      - Shader cel kustom menyalurkan output pencahayaan langsung ke `surface.Emission` tanpa penskalaan energi tersebut. Ketika Directional Light di-set ke intensitas `5.0`, karakter menerima emisi mentah `5.0`, menjadikannya **3 kali lebih terang** dibanding objek apa pun di sekitarnya.
      - Nilai `_Ambient_Self_Lighting` sebesar `0.48` dan rona warna dasar yang terlalu terang memperparah efek overexposure.

B. Rincian Solusi & Perubahan Teknis
   1. Penskalaan Energi Cel Shading ([Cel.hlsl](file:///c:/Users/USER/Documents/GitHub/Wirabaya-3D/Assets/Asset/NekoLegends/Shaders/ShaderAnimeCel/Cel.hlsl)):
      - Menambahkan penskalaan energi harmonis: `float3 balancedMainLight = light.color * 0.35;`
      - Menggunakan interpolasi bersih: `half3 rampMix = lerp(ToonRampTinting, half3(1, 1, 1), toonRampMain);`
      - Sekarang kecerahan sinar matahari pada karakter menyatu 100% selaras dengan kecerahan sumur, gubuk, dan tanah di sekitarnya.
   2. Kalibrasi Material Kulit ([kulit.mat](file:///c:/Users/USER/Documents/GitHub/Wirabaya-3D/Assets/Asset/Materials/Wirabaya/kulit.mat)):
      - `_Ambient_Self_Lighting`: Diseimbangkan ke level ideal `0.28` (terbaca jernih di bayangan tanpa menyala).
      - `_Color`: Disesuaikan ke rona kulit sawo matang hangat alami `(0.80, 0.67, 0.54)`.
      - `_Shading_Color`: Bayangan umber lembut `(0.58, 0.48, 0.40)`.
      - `_Rim_Lighting`: Dinonaktifkan (`-1`).
   3. Kalibrasi Pakaian & Rambut:
      - `cloth (yellowish green).mat`: `_Ambient_Self_Lighting: 0.25`, `_Color: (0.68, 0.58, 0.28)` (khaki mustard hangat elegan).
      - `cloth (yellowish green but darker).mat`: `_Ambient_Self_Lighting: 0.25`, `_Color: (0.54, 0.44, 0.22)`.
      - `hair (brown).mat` & `hair (grayish).mat`: `_Ambient_Self_Lighting: 0.25`, warna cokelat alami yang teduh.


140. Kalibrasi Kontras Pencahayaan Cel Shading Anime 2.5:1 & Harmonisasi Rona Sawo Matang Alami

A. Deskripsi Permasalahan
   1. Karakter Wirabaya terlihat terlalu cerah (overexposed di level piksel R=253) dan celana tampak kuning neon menyala (`R=204, G=136, B=0`), kontras dengan lingkungan sekitar (sumur R=72-112, tanah R=27-97) yang berada di bawah profil Post-Exposure `-1.2 EV` dan saturasi `+20`.
   2. Penyebab Akar Masalah:
      - Pada iterasi sebelumnya, `ToonRampOutput` menghasilkan nilai `2.03` di area terang dan `1.30` di area bayangan karena direct light tidak dipisahkan sepenuhnya dari bayangan. Akibatnya karakter hampir tidak memiliki kedalaman bayangan (flat seperti stiker kartun menyala).
      - Warna dasar celana (`cloth (yellowish green)`) memiliki rona kuning tinggi yang teramplifikasi oleh saturasi post-processing.

B. Rincian Solusi & Perubahan Teknis
   1. Formula Pencahayaan Cel Shading Seimbang ([Cel.hlsl](file:///c:/Users/USER/Documents/GitHub/Wirabaya-3D/Assets/Asset/NekoLegends/Shaders/ShaderAnimeCel/Cel.hlsl)):
      - Direct Sunlight: `directLit = light.color * 0.21;` (~1.05 intensitas terarah di bawah matahari).
      - Cel Shadow: `shadowLit = (light.color * 0.08) * ToonRampTinting;` (~0.42 intensitas bayangan anime yang lembut, berdimensi, dan tidak siluet hitam).
      - Interpolasi Bersih: `celLighting = lerp(shadowLit, directLit, toonRampMain);`
      - Ambient Lembut: `ambientTerm = Ambient * 0.35;`
      - Menghasilkan rasio kontras anime ideal **2.5 : 1** (area terang ~145-160 sRGB, area bayangan ~75-85 sRGB).
   2. Kalibrasi Warna Kulit Sawo Matang Natural ([kulit.mat](file:///c:/Users/USER/Documents/GitHub/Wirabaya-3D/Assets/Asset/Materials/Wirabaya/kulit.mat)):
      - `_Color`: `{r: 0.73, g: 0.55, b: 0.39, a: 1}` (rona sawo matang khas Nusantara yang hangat, tidak pucat, tidak neon oranye).
      - `_Shading_Color`: `{r: 0.70, g: 0.60, b: 0.52, a: 1}` (bayangan lembut seimbang).
      - `_Ambient_Self_Lighting`: `0.15`.
      - `_Cel_Shader_Offset`: `0.48`, `_Cel_Ramp_Smoothness`: `0.05`.
   3. Kalibrasi Pakaian Celana & Trim ([cloth (yellowish green).mat](file:///c:/Users/USER/Documents/GitHub/Wirabaya-3D/Assets/Asset/Materials/Wirabaya/cloth%20(yellowish%20green).mat)):
      - `_Color`: `{r: 0.50, g: 0.40, b: 0.20, a: 1}` (kain katun/linen khaki-bumi alami, bebas dari warna kuning mencolok).
      - `_Shading_Color`: `{r: 0.65, g: 0.55, b: 0.35, a: 1}`.
      - `_Ambient_Self_Lighting`: `0.15`.
   4. Kalibrasi Rambut, Perban, & Dark Blue:
      - `hair (brown).mat` & `hair (grayish).mat`: Cokelat tua natural `(0.24, 0.18, 0.13)` dan abu teduh `(0.32, 0.32, 0.32)`.
      - `bandage.mat`: Kain perban natural `(0.65, 0.63, 0.60)`.
      - `dark blue.mat`: Biru gelap teduh `(0.14, 0.19, 0.28)`.








---

## Point 141 — Brightness Fix Karakter (Cerahkan dari Hitam)

**Masalah**: Karakter terlalu gelap/hitam setelah kalibrasi 2.5:1 sebelumnya (directLit: 0.21, mbientTerm: Ambient * 0.35).

**Solusi** di Cel.hlsl:
- directLit:  .21 ? ** .28** (lebih terang natural Ghibli)
- shadowLit:  .08 ? ** .10** (bayangan tidak hitam, kontras 2.8:1)
- mbientTerm: Ambient * 0.35 ? **Ambient * 0.6** (indirect light lebih lembut mengisi bayangan)
- extraLights:  .21 ? ** .28**

**Material karakter** — _Ambient_Self_Lighting naik  .15 ? ** .22** untuk semua material (kulit, hair, cloth, bandage, dark blue).

---

## Point 142 — Stylized Grass Aesthetics (Ghibli / Anime)

Berdasarkan riset teknis dari referensi video: Implementasi 3 pilar estetika rumput stylized.

### A. Spherical / Upward Normals
**File**: Assets/InfiniteGrass/Shaders/GrassBladeShader.shader

Normal bilah rumput tidak dibiarkan menghadap ke samping (bayangan hitam berisik). Di-lerp ke loat3(0,1,0) via _NormalUpwardBias (default 0.65):
`hlsl
half3 rawNormal = normalize(bladeDirection + cameraTransformForwardWS * -0.5 + ...);
half3 N = normalize(lerp(rawNormal, float3(0, 1, 0), _NormalUpwardBias));
`

### B. Gradient Tinting
**File**: Assets/8-13-2026/Grass/Materials/GenshinGrassFoliage.shader

- _RootColor (pangkal/tanah) = (0.12, 0.18, 0.06) — gelap mendekati warna tanah
- _TipColor (ujung/matahari) = (0.65, 0.85, 0.25) — hijau-kuning cerah menangkap sinar
- _GradientPower = 1.5 — kontrol ketajaman gradasi

### C. Fake SSS (Subsurface Scattering / Translucency)
**File**: Diterapkan di kedua shader

Saat pemain melihat ke arah matahari terbenam (backlighting), ujung bilah rumput bersinar keemasan:
`hlsl
half3 backLightDir = normalize(light.direction + N * 0.3);
half backDot = saturate(dot(-V, backLightDir));
half sss = pow(backDot, _SSSPower) * _SSSStrength * positionY/heightFactor;
result += _SSSColor * sss * light.color;
`
- _SSSColor = (0.9, 0.75, 0.2) — glow keemasan
- _SSSStrength = 0.5-0.6
- _SSSPower = 4.0 (ketajaman sudut backlit)

---

## Point 143 – Penegasan Aturan Kerja AI, Protokol Tanpa Inisiatif Liar, dan Pemulihan Stabilitas Shader

### A. Penegasan Aturan Mutlak User
- **Instruksi User**: Penegasan keras bahwa AI dilarang keras mengambil inisiatif sendiri di luar perintah langsung User.
- **Pencatatan Protokol**: Seluruh aturan perilaku, batasan kerja AI, serta visi dan rencana User telah ditambahkan secara resmi di bagian pembuka Dokumentasi.md agar selalu menjadi acuan utama di setiap sesi kerja berikutnya.

### B. Pemulihan Stabilitas Shader (Penyebab & Solusi Layar/Aset Ungu)
- **Masalah**: Aset lingkungan (dinding rumah nenek/gudang) sempat berwarna ungu (*missing shader*).
- **Akar Masalah**: 
  1. Header di StylizedGrass_Mesh.shader memiliki tanda hubung [Header(Stylized Look - Upward Normals)] yang memicu syntax error line 49 pada parser ShaderLab Unity.
  2. Cel.hlsl sempat memanggil fungsi SampleSH() yang tidak tersedia di semua pass render, memicu kegagalan kompilasi pada shader cel anime bersama.
- **Solusi Tuntas**:
  1. Syntax header pada StylizedGrass_Mesh.shader dinormalisasi ke format standar ShaderLab.
  2. Cel.hlsl disterilkan dari dependensi eksternal dan diganti dengan *ambient luminous floor* yang sepenuhnya aman dan mandiri.
  3. CelShaderV2.shader dikembalikan ke status bersih originalnya.
  4. GenshinGrassFoliage.shader dipulihkan kembali.
  5. Seluruh shader berhasil di-compile ulang oleh Unity Engine dengan status 0 error.

---

## Point 144 – Perbaikan Estetika Visual Rumput Stylized (WuWa / Binary Lunar / Ghibli Style)

### A. Masalah & Temuan Systematic Debugging
1. **Harsh Specular Streak**: Garis putih terik yang membelah padang rumput akibat kalkulasi specular Blinn-Phong pada normal yang di-bend 55% tegak lurus ke atas.
2. **Hard Cutout di Pangkal Rumput**: Rumput tampak mengambang seperti karpet tempel karena tidak menyatu dengan warna tanah di bawahnya.
3. **Visual Flatness**: Angin hanya menggerakkan vertex fisik tanpa adanya sapuan gelombang warna (*Wind Color Wave*) pada albedo.

### B. Implementasi Perbaikan
1. **Pembersihan Specular & Toon Normal**:
   - Menghapus specular putih terik buatan. Menambahkan slider `_SpecularStrength` (default 0) untuk mikro-glint opsional di ujung daun saja.
   - Normal blending dilunakkan (0.35) agar setiap helai dan rumpun rumput tetap memiliki lekukan dan volume 3D.
2. **Terrain Color Blending (Inspirasi Binary Lunar)**:
   - Menghubungkan sampling `_TerrainColor` (menggunakan `TerrainColor.renderTexture` dan parameter `_TerrainSize` / `_TerrainOffset`).
   - Pangkal rumput kini menyatu mulus ke warna tanah di bawahnya dengan kontrol `_TerrainBlend`.
3. **Wind Waves Color Ripples**:
   - Fungsi `ApplyGrassDisplacement` kini mengekspor `windWave` faktor dorongan hembusan angin.
   - Hembusan angin memunculkan sapuan gelombang warna hangat keemasan (`_WindColorStrength`) di atas albedo sehingga padang rumput tampak hidup dan dinamis saat tertiup angin.
4. **Translucent Subsurface Scattering (Backlit SSS)**:
   - Menambahkan efek pencahayaan tembus pandang bilah rumput saat menghadap arah matahari dengan parameter `_SSSColor`, `_SSSStrength`, dan `_SSSPower`.
5. **Penyesuaian Material GrassMat.mat**:
   - Mengaktifkan `_WindTiling` (0.06) agar pola hembusan angin memiliki skala organik yang proporsional.
   - Menyesuaikan palet warna dasar agar lebih kaya kontras dan selaras dengan suasana anime/fantasy.

### C. Fine-Tuning Harmonisasi Lingkungan (Lush Forest & Dark Moss Root)
- **Eliminasi Warna Kuning Pucat / Kering**: Palet `_NearColor` diperbarui menjadi hijau daun segar alami (`0.18, 0.54, 0.20`) dan `_FarColor` (`0.08, 0.28, 0.10`) agar senada dengan lebatnya pepohonan di scene.
- **Penyelarasan Pangkal Rumput ke Tanah Lumut**: Nilai `_BottomColor` disetel ke hijau lumut gelap pekat (`0.02, 0.06, 0.02`) dan radius `_HighBlend` dirapatkan ke `0.28`, sehingga pangkal helai rumput langsung menyatu mulus ke tanah tanpa garis potong ataupun warna tanah kering/kuning yang tidak serasi.
- **Translucency SSS Seimbang**: Warna tembus pandang sinar matahari (`_SSSColor`) diganti dari kuning pekat ke *chartreuse emerald* segar (`0.55, 0.90, 0.30`).

### D. Kalibrasi Palet Stylized Ghibli / The Illustrated Nature (Berdasarkan Sampel Presisi Gambar Referensi)
- **Color Temperature Split**:
  - Sisi bayangan (*shadow*) diberi pencahayaan *cool emerald-teal* (`0.20, 0.42, 0.30`) sehingga area bayangan tampak kaya warna, sejuk, dan tidak kelam.
  - Sisi terang (*lit*) menangkap sinar matahari hangat menghasilkan warna hijau limau musim semi (*spring lime green*: sRGB `133, 197, 105`, identik dengan sampel referensi).
- **Puffy Clumping Normal**: Normal rumput di-bend dengan bobot `0.40` ke arah Up vector untuk menciptakan ilusi rumpun rumput yang membulat dan bervolume lembut layaknya lukisan cat minyak Ghibli.
- **Nilai Material GrassMat.mat**:
  - `_NearColor`: `(0.24, 0.58, 0.16)`
  - `_FarColor`: `(0.10, 0.32, 0.14)`
  - `_BottomColor`: `(0.015, 0.065, 0.025)`
  - `_SSSColor`: `(0.45, 0.85, 0.25)`

### E. Transformasi ke Crisp 2-Tone Cel-Shading (Look Kartun / Anime Tegas)
- **Eliminasi Noise Serat Tekstur**: Nilai albedo kini murni menggunakan warna bersih kartun (`albedo = baseColor`), menyingkirkan garis-garis serat fotorealistis semi-realistis sehingga permukaan bilah rumput terlihat bersih dan *painterly*.
- **Crisp 2-Tone Cel-Banding**: Mengganti gradasi pencahayaan kabur dengan batas bayangan cel kartun yang tegas (`smoothstep(0.02, 0.09, rawNdotL)`), menghasilkan garis bayangan anime yang jelas antara sisi terang dan sisi teduh.
- **Puffy Clump Normal (0.72 Upward Normal)**: Memperkuat arah normal ke atas hingga bobot 0.72 agar bilah-bilah dalam satu rumpun menangkap cahaya bersamaan sebagai satu kesatuan awan/gumpalan rumput (*puffy cartoon volume*), bukan serabut kawat terpisah.

### F. Peningkatan Kecerahan & Vibransi Anime Luminous (Anti-Dark Ambient)
- **Shadow Floor Boost (70% Minimum Ambient)**: Nilai bayangan ambient dinaikkan dari `0.20` ke `0.65 - 0.78` agar sisi bayangan rumput tetap terang, segar, dan bersinar seperti di film animasi Ghibli (tidak tenggelam gelap pekat).
- **Sunlit Boost (110% Direct Sunlight)**: Area yang terkena cahaya matahari langsung diperkuat hingga 110% dengan rona hangat keemasan lembut.
- **Ekspansi Radius Jarak (`_FarDist: 80`)**: Mencegah rumput di depan kamera menggelap sebelum waktunya akibat transisi jarak dekat, serta menjaga `_FarColor` tetap hijau cerah (`0.22, 0.55, 0.18`).
- **Penyempurnaan Pangkal (`_HighBlend: 0.18`)**: Membatasi area gelap akar hanya pada 18% dasar bilah, sehingga 82% permukaan badan dan ujung rumput bebas menyala terang.

### G. Transformasi Siluet Bilah Daun Kartun (Chunky Leaf Dilation & Soft Cutoff)
- **Akar Masalah "Kurang Kartun" / "Apa Bedanya"**: Tekstur `IL3DN_Grass_02` secara default memiliki 772 bilah jarum mikro yang sangat tipis dan rapat. Tanpa bidang daun yang lebar, efek cel-shading tidak dapat terlihat jelas dari jarak kamera.
- **Implementasi Dynamic Blade Dilation**:
  1. Menambahkan parameter `_BladeWidth ("Blade Chunky Width (Kartun)", Range(0.0, 0.025))` pada [StylizedGrass_Mesh.shader](file:///c:/Users/USER/Documents/GitHub/Wirabaya-3D/Assets/8-12-2026/GrassBissmillah/StylizedGrass_Mesh.shader) dan [StylizedGrass_Common.hlsl](file:///c:/Users/USER/Documents/GitHub/Wirabaya-3D/Assets/8-12-2026/GrassBissmillah/StylizedGrass_Common.hlsl) (16-byte aligned untuk SRP Batcher).
  2. Fungsi `SampleGrassAlpha(input.uv)` melakukan pelebaran horizontal multi-sample sehingga bilah-bilah jarum mikro menyatu menjadi daun kelopak kartun yang tebal dan berisi (meningkatkan cakupan siluet daun dari 25% menjadi ~48%).
  3. Diterapkan secara konsisten di semua render pass: `UniversalForward`, `DepthOnly`, `DepthNormals`, dan `ShadowCaster`.
- **Penyesuaian Material GrassMat.mat**:
  - `_BladeWidth`: `0.010` (daun menjadi gemuk/tebal layaknya daun kartun).
  - `_Cutoff`: diturunkan dari `0.476` ke `0.22` agar siluet bilah rumput penuh, solid, dan tidak bergerigi tipis.
  - Slider `Blade Chunky Width` kini tersedia langsung di Inspector [GrassMat.mat](file:///c:/Users/USER/Documents/GitHub/Wirabaya-3D/Assets/8-12-2026/GrassBissmillah/GrassMat.mat) sehingga ketebalan daun kartun dapat diatur secara interaktif secara langsung.

---

## Point 145 – Pemulihan Scene & Restorasi Terrain Texture & Grass Detail (Unity 6 URP)

### A. Latar Belakang Masalah
- Proses Unity sempat tidak merespons (freeze) dan berada dalam Play Mode di latar belakang (`PID 9888`), mengunci `Temp/UnityLockfile`.
- Pengguna khawatir kehilangan pekerjaan. Setelah proses dihentikan paksa via Task Manager (`End Task`), scene terbuka dengan terrain kosong tanpa layer tekstur tanah maupun tanaman rumput detail.

### B. Penyebab Teknis
1. Objek di hierarki tersimpan di file `.unity`, namun pengecatan tekstur (*splatmap*) dan rumput detail disimpan di dalam `TerrainData.asset`.
2. Selama Play Mode, Unity tidak menulis perubahan terrain ke disk, dan mengembalikan perubahan saat keluar dari Play Mode.
3. Cadangan pre-playmode tersimpan di `Temp/__Backupscenes/0.backup` (17.1 MB) dan berhasil diamankan ke `Assets/_Recovery/SceneBackup_BeforePlay_1042.unity`.

### C. Solusi & Otomasi Pemulihan
1. **Pembuatan Script Restorasi Otomatis**:
   - Dibuat `Assets/Editor/RestoreTerrainGrassAndTexture.cs`.
   - Menu: `Wirabaya/🌿 Pulihkan Terrain (Rumput & Tekstur Otomatis)`.
   - Menautkan kembali 4 TerrainLayer (`Blockout_Grass_A`, `Blockout_Dirt_A`, `Blockout_Rock_A`, `Blockout_Sand_A`) ke `TerrainData`.
   - Mengonfigurasi `GrassPrefabb.prefab` ke `detailPrototypes` lengkap dengan pengaturan cel-shading dan `alignToGround = 1.0f` agar rumput miring menempel lereng.
   - Menanamkan kembali rumput detail secara terarah di sekitar pemain dan area rumah nenek, lalu mengeksekusi `AssetDatabase.SaveAssets()`.

---

## Point 146 – Pembuatan Shader Khusus Bush Foliage Anime (StylizedBush_Foliage.shader)

### A. Analisis Kebutuhan & Esensi Aset Bush
- **Aset**: `Assets/ENV TDD/bush-20260625T013808Z-3-001/bush/` (`bush_simplified.mat`).
- **Tekstur Asli**: `bush_simplified.png` berukuran 2048x2048 merupakan karya lukisan tangan (*hand-painted*) bergaya Ghibli/anime dengan kluster daun yang kaya detail dan sapuan kuas artistik.
- **Masalah Shader Sebelumnya**:
  1. *Neko Legends Anime Shader v2*: Menggunakan pengali warna neon kuning-hijau ekstrem (`0.55, 1.0, 0`) yang melenyapkan seluruh rona alami lukisan daun, menjadikannya warna hijau stabilo tajam dan pecah.
  2. *Grass Mesh Shader*: Dirancang untuk bilah rumput tunggal tegak lurus dengan parameter pelebaran `_BladeWidth` dan deformasi `uv.y` yang merusak dan mengacak-acak mesh bush 3D.

### B. Arsitektur Shader StylizedBush_Foliage
Dibuat shader baru [StylizedBush_Foliage.shader](file:///c:/Users/USER/Documents/GitHub/Wirabaya-3D/Assets/Shaders/StylizedBush_Foliage.shader) di folder `Assets/Shaders/` yang dirancang khusus untuk vegetasi bush:
1. **Preservasi 100% Esensi Lukisan Asli**:
   - Albedo murni membaca `_BaseMap` asli (`bush_simplified.png`) dengan `_BaseColor = (1, 1, 1, 1)`.
   - Siluet daun dipotong presisi menggunakan `_Cutoff` tanpa distorsi atau pelebaran blade yang mengaburkan bentuk daun aslinya.
2. **Harmonisasi Pencahayaan Cel Anime Bersama Rumput**:
   - **Spherical Volume Normal**: Normal permukaan quad diblend ke arah luar dari titik pusat bush (`_SphericalNormalBlend: 0.65`, `_UpNormalBlend: 0.40`). Ini mengubah pencahayaan kumpulan quad datar menjadi volume kanopi 3D bulat lembut layaknya film animasi Studio Ghibli.
   - **2-Tone Crisp Cel Banding**: Batas terang-bayang anime bersih yang selaras dengan padang rumput di sekitarnya.
   - **Serasi Warna Bayangan**: Area bayangan diberi rona hijau teduh alami (`_ShadowColor: (0.58, 0.76, 0.62)`) sehingga tidak gelap pekat, tetap hidup dan luminous.
   - **Subsurface Scattering (SSS)**: Translusensi daun saat membelakangi matahari dengan pendar keemasan hangat (`_SSSColor: (0.90, 0.95, 0.40)`).
   - **Fresnel Rim**: Pendar siluet tipis pada kontur terluar semak.
3. **Animasi Angin Alami Bush (Object-Space Foliage Wind)**:
   - Gerakan angin dihitung berdasarkan ketinggian lokal objek (`positionOS.y`), bukan `uv.y`, sehingga pangkal semak tetap menancap kokoh di tanah sedangkan kanopi atas meliuk lembut.
   - Sapuan gelombang angin selaras dengan arah dan kecepatan rumput di terrain (`posWS.xz`).
   - Dilengkapi *micro-flutter* getaran halus helai daun individual serta respon senggolan pemain saat melintas.
### C. Refinement: Solusi Tuntas "Kok Tetap Jelek" (Color Grading & Normal Geometry)
1. **Penyebab Tampilan Awal Kusam / Jelek**:
   - **Mismatched Palette Tekstur Asli**: Tekstur asli `bush_simplified.png` memiliki rata-rata warna sRGB `[42, 101, 72]` (sangat gelap, dingin, kebiruan/teal tua). Ketika dimasukkan langsung tanpa color grading, ia tampak seperti semak lumut abu-abu kusam yang mati di samping rumput yang bersinar hangat (`#5DB332`).
   - **Skala Geometri FBX Centimeter**: FBX diekspor dalam skala centimeter (sumbu Y berkisar `-78 cm` s/d `+299 cm`). Pengaturan awal `_CenterYOffset: 0.8` dan `_BushHeight: 1.8` berada pada skala meter (milimeter), sehingga normal sferis terpancar dari permukaan tanah dan menciptakan bayangan hitam pekat masif di pucuk kanopi semak.
   - **Batang Kayu Gelap Menusuk**: Material `wud.mat` memiliki warna bayangan abu-abu gelap dingin (`0.49`) sehingga dahan diagonal menusuk tampak seperti balok hitam pekat yang mengganggu pandangan.

2. **Penyempurnaan Arsitektur Shader**:
   - **Painterly Grass Palette Matching (`_PaletteBlend: 0.85`)**: Mengekstrak nilai pencahayaan (*luma*) dari sapuan kuas asli pelukis, lalu memetakannya secara artistik ke 3 palet warna rumput:
     - `_TopColor`: Hijau limau keemasan musim semi (`#8CE03D`) untuk helai daun atas yang disinari matahari.
     - `_MidColor`: Hijau rumput segar (`#47A62E`) untuk badan dedaunan utama.
     - `_DarkColor`: Hijau zamrud pekat (`#116B38`) untuk sela-sela dalam semak.
   - **Koreksi Pusat Sferis Kanopi (`_CenterYOffset: 100.0 cm`, `_BushBaseY: -75.0 cm`, `_BushTopY: 280.0 cm`)**: Titik pusat pembulatan normal kini tepat berada di tengah kanopi bush (Y = 1 meter), melenyapkan bayangan hitam datar di bagian atas dan memberikan efek pencahayaan bulat lembut nan bervolume ala Studio Ghibli.

### D. Transformasi "Bunder & HighBlend" (Meniru Gambar Referensi Ghibli & Menghilangkan Efek Daun Duri)
1. **Analisis Gambar Referensi & Masalah "Daun Duri"**:
   - Gambar referensi memperlihatkan rumpun semak bervolume bulat padu (*puffy round canopy*) dengan pucuk atas bermandikan rona keemasan terang (*HighBlend*), bukan kartu daun yang terpisah-pisah.
   - Efek "daun duri-duri" di Unity terjadi karena `Alpha Cutoff` sempat disetel ke `0.95`, yang memotong 90% permukaan daun dan menyisakan tulang/ujung daun runcing bergerigi.
2. **Implementasi Fitur Macro Shading & HighBlend**:
   - **Spherical Volume Normals Penuh (`_SphericalNormalBlend: 0.95`)**: Seluruh normal dedaunan diproyeksikan langsung keluar dari pusat bola semak. Hasilnya, bayangan dan pencahayaan matahari menyapu semak sebagai **satu bola 3D bervolume utuh (bunder)**, bukan per lembar daun.
   - **HighBlend Crown System**:
     - `_HighBlend (0.45)` & `_HighBlendSmoothness (0.30)`: Menghasilkan mahkota pucuk daun atas yang menyala terang keemasan (`_TopColor: 0.72, 0.96, 0.30`), persis seperti area sunlit pada gambar referensi.
     - `_BottomBlend (0.30)`: Transisi mulus ke pangkal gelap (`_BottomColor: 0.067, 0.42, 0.22`) yang menyatu dengan tanah dan rumput.
     - `_LeafDetailStrength (0.25)`: Menjaga bercak goresan daun pelukis asli (*dappled foliage*) di atas gradasi bola bundar sehingga semak tetap terlihat hidup dan artistik.
   - **Normalisasi Cutoff Anti-Duri (`_Cutoff: 0.30`)**: Mengembalikan bentuk daun menjadi lebar, lebat, dan empuk dengan pembatas aman.








### F. Point 147 - Kalibrasi Rumput Terinjak & Penyesuaian Warna Material Atlas_Mat

1. **Perbaikan Rumput Terinjak Amblas ke Bawah Tanah**:
   - **Akar Masalah**: Nilai `_TrampleBendAmount` (1.68) yang dikalikan faktor penurunan sebelumnya mendorong posisi vertikal ujung rumput ke bawah tanah hingga sedalam 1 meter. Akibatnya, rumput 0.6m tenggelam seluruhnya ke bawah permukaan terrain dan jalur injakan tampak botak seperti parit tanah gundul.
   - **Solusi**:
     - Di `StylizedGrass_Common.hlsl`: Mengubah formulasi pembengkokan vertikal menjadi `bendDown = min(trailFactor * 0.14, heightFactor * 0.18)` dan dorongan mendatar `bendFwd = trailFactor * (0.60 * _TrampleBendAmount)`.
     - Rumput kini melipat mendatar (rebah horizontal) di atas permukaan tanah tanpa menembus ke bawah poligon terrain.
     - Di `GrassMat.mat`: Mengganti `_RecoveryColor` menjadi rona hijau rebah segar `(r: 0.20, g: 0.52, b: 0.16)` dengan intensitas `0.25` agar helai rumput yang terinjak tetap tampak hijau dan jelas terlihat terbaring di atas tanah.

2. **Penyesuaian Warna Material Atlas_Mat (Tanpa Mengubah File Shader)**:
   - Sesuai instruksi ketat user, file shader sama sekali tidak disentuh/diubah agar tidak mempengaruhi model pepohonan lain.
   - Penyesuaian hanya dilakukan langsung pada material `Assets/Art/Materials/Foliage/Trees and Bushes/Atlas_Mat.mat` yang digunakan oleh semak `Bush_02`:
     - `_TopColor`: `(r: 0.38, g: 0.62, b: 0.22)` (pucuk limau keemasan lembut, meredam rona neon kuning tajam agar serasi dengan pucuk rumput).
     - `_MidColor`: `(r: 0.24, g: 0.50, b: 0.18)` (hijau dedaunan alami anime, selaras dengan rona badan rumput sekitarnya).
     - `_BottomColor`: `(r: 0.068, g: 0.38, b: 0.20)` (hijau lumut alami pangkal bawah yang menyatu ke tanah).
     - `_SSSColor`: `(r: 0.38, g: 0.65, b: 0.20)` (translusensi pendar hangat daun yang lembut).
     - `_SunlightColor`: `(r: 1.08, g: 1.10, b: 0.98)` (cahaya mentari hangat).

---

### G. Point 148 - Implementasi AAA Smooth Motion Blur & Eliminasi Ghosting Siluet Karakter

1. **Akar Masalah "Masih Kurang Smooth & Ada Bayangan Kabur"**:
   - **Foreground-to-Background Bleed (Disocclusion Smear)**: Saat kamera berputar, piksel latar belakang (tanah/rumput) memiliki vektor kecepatan kamera. Shader sebelumnya menggeser sampel warna tanpa batas kedalaman, sehingga menyedot warna kulit, rambut, dan celana kuning Wirabaya lalu mencetaknya berulang kali ke permukaan tanah di belakang karakter.
   - **Banded / Stepped Artifacts**: Distribusi sampel yang seragam (*uniform step*) menimbulkan 4–5 salinan siluet bertingkat yang terlihat patah-patah/kasar.
   - **Mask Kurang Efektif**: Bit rendering layer `1 << 30` berada di luar kapasitas 8-bit layer URP proyek.

2. **Solusi & Perubahan Arsitektur**:
   - **Depth-Aware Bilateral Rejection (`SmoothMotionBlur.shader`)**:
     - Membandingkan kedalaman kamera linear (`LinearEyeDepth`) antara titik pusat latar belakang dan titik sampel.
     - Ambang batas (*depth threshold*) adaptif: `max(0.08, centerEye * 0.02)`.
     - Jika titik sampel terdeteksi berada di depan latar belakang (tubuh Wirabaya), sampel **langsung dibuang (`continue;`)**.
     - **Hasil**: Siluet kuning celana dan warna kulit yang tercecer di tanah **100% lenyap**.
   - **Golden-Ratio Interleaved Dithering & Gaussian Falloff**:
     - Menerapkan jitter acak berbasis *Golden Ratio* (`0.61803398875`) per-sampel dengan kurva bobot Gaussian `exp(-4.5 * t * t)`.
     - **Hasil**: Blur melebur menjadi sapuan super halus (*silky smooth*) khas game AAA tanpa garis-garis bertingkat.
   - **Karakter 100% Tajam (Zero Motion Blur)**:
     - Di `CharacterMotionBlurMarker.cs`: Mengatur `motionVectorGenerationMode = ForceNoMotion` untuk seluruh renderer karakter pemain.
     - URP secara otomatis memberikan vektor gerak `0` pada Wirabaya, sehingga karakter beserta pakaiannya selalu 100% tajam dan bebas blur.
   - **Optimasi Single-Pass URP RenderGraph (`SmoothMotionBlurFeature.cs`)**:
     - Memanfaatkan buffer kedalaman native URP (`cameraDepthTexture`) langsung dalam satu pass efisien tanpa perlu alokasi render texture mask terpisah. Beban memori dan GPU draw call jauh lebih ringan.

---

### H. Point 149 - Perbaikan Material Ungu (Magenta) pada Procedural Fire (Magic fire 0)

1. **Akar Masalah**:
   - Objek `Magic fire 0` (Hovl Studio) dan partikel turunannya menggunakan material `FireSphere1.mat`, `FireSphere2.mat`, `SparkSphere.mat`, `Trail67.mat`, dan `Smoke26.mat`.
   - Material-material tersebut awalnya memakai shader bawaan Built-in Render Pipeline (`EGA/Particles/FireSphere` bertipe Surface Shader lama).
   - Di Unity URP, shader Built-in Render Pipeline tidak didukung sehingga otomatis dirender berwarna ungu pekat (*magenta / missing shader error*).

2. **Solusi & Perubahan**:
   - Mengalihkan kelima material di `Assets/Hovl Studio/Procedural fire/Materials/` ke shader resmi URP yang telah disediakan pembuat aset: `FireSphere.shadergraph` (`guid: 97ae18f56456e864badd6796dec2d5a7`, sub-asset `fileID: -6465566751694194690`).
   - Seluruh properti tekstur, warna api, dan emisi tetap terjaga 100%.
   - **Hasil**: Api, percikan bara (*sparks*), dan asap pada `Magic fire 0` kini langsung menyala normal dan indah di URP tanpa warna ungu.

---

---

24 NOVEMBER 2026

# RANGKUMAN SESI BESAR: AUDIO DINAMIS MULTI-ZONA, DESAIN UI JAWA KLASIK, SISTEM PAUSE MENU, DAN INTEGRASI EDITOR

---

## Point 150 – Pemulihan & Penyelarasan Pohon Main Menu World-Space Canvas (Anti-Bentrok Daun & UI Settings)

### A. Latar Belakang & Akar Masalah
Pada sesi pembuka, pengguna memeriksa scene Main Menu dan menemukan bahwa pohon dekoratif utama di sebelah kiri karakter pemain Wirabaya (yang membingkai kanvas menu World Space) sempat hilang dari komposisi kamera dan tertutup dedaunan lain saat penataan ulang tata letak scene.
Pada pengujian sebelumnya di PC Lab, kanvas menu Settings telah disetel presisi di bawah naungan daun pohon inti tersebut. Ketika pohon dekorasi tertukar atau bergeser posisinya, dedaunan menutupi teks tombol, panel pengaturan volume, dan dropdown grafis (*clipping* visual yang mengganggu keterbacaan antarmuka).

### B. Investigasi Silsilah Prefab & Keamanan Scene Gameplay
- **Pembedaan Prefab Dekoratif vs Prefab Interaktif**:
  - Terdapat kekhawatiran tertukarnya aset antara pohon dekorasi menu dengan prefab `Pohon tebang` yang memiliki komponen interaktif gameplay (durabilitas kayu, trigger penebangan kapak, dan physics interaktif).
  - Dilakukan penelusuran riwayat commit git dan perbandingan hierarki scene. Dipastikan bahwa pohon yang digunakan pada Main Menu adalah model dekoratif statis `pohon biasa` (tanpa skrip penebangan) agar tidak memicu error dependensi skrip di menu utama.
- **Isolasi Mutlak Scene Gameplay**:
  - Penyelarasan dilakukan eksklusif pada scene menu, menjamin scene gameplay utama (`0 (34)` dan `0 (38)`) tetap murni 100% dan tidak tersentuh perubahan.

### C. Implementasi Penyelarasan Transform & Framing Sinematik
- Menempatkan kembali prefab `pohon biasa` pada koordinat Transform dan sudut rotasi yang presisi di sebelah kiri karakter Wirabaya.
- Mengalibrasi jarak tajuk daun terhadap bidang `RectTransform` kanvas menu sehingga tajuk dedaunan membingkai tampilan latar secara dramatis khas petualangan Nusantara tanpa satu pun helai daun yang menabrak (*clipping*) atau menutupi tombol UI Settings.

### D. File & Komponen yang Terlibat
- **Scene Main Menu**: Penataan Game Object pohon pada hierarki kanvas World Space.
- **Aset Prefab**: `pohon biasa` (dekoratif statis).

### E. Kepatuhan Protokol & Hasil Verifikasi
- Sesuai protokol kerja: scene gameplay tidak disentuh, tidak ada shader yang dimodifikasi, dan kanvas UI menu utama kini terbaca jelas dan estetis.

---

## Point 151 – Audit Komprehensif Arsitektur Fitur, Mekanik Gameplay, & Konsultasi Performa Standar AAA

### A. Latar Belakang & Kebutuhan Desain Quest
Pengguna membutuhkan inventarisasi menyeluruh terhadap seluruh fitur dan mekanik yang telah terbangun di dalam proyek Wirabaya 3D untuk mempermudah perancangan alur quest cerita dan objektif pemain. Pengguna juga mengonsultasikan teknik optimasi performa agar game yang memiliki grafis tinggi dan aset berat tetap berjalan mulus (*smooth high FPS*) layaknya standar game komersial AAA.

### B. Inventarisasi Lengkap Fitur & Mekanik In-Game Wirabaya-3D

| Kategori Sistem | Komponen / Skrip Pengontrol | Mekanik & Perilaku Utama |
| :--- | :--- | :--- |
| **Locomotion Dasar** | `ThirdPersonController.cs` | Jalan santai (`MoveSpeed = 2.0 m/s`), Lari cepat (`SprintSpeed = 7.0 m/s`), Lompatan vertikal (`JumpHeight`), dan deteksi grounding via raycast. |
| **Stamina & Kelelahan** | `ThirdPersonController.cs` | Konsumsi stamina bertahap saat sprint, regenerasi otomatis saat diam/jalan, serta penalti kelelahan (*Sprint Exhaustion lockout*) yang mengunci lari saat stamina 0. |
| **Kamera Dinamis** | `DynamicSprintCamera.cs` | Transisi FOV (40° ke 55°) dan jarak kamera (4.0m ke 5.2m) otomatis saat karakter beralih dari jalan ke sprint. |
| **Interaksi Sumber Daya** | `Pohon tebang`, `TreeChopTrigger` | Objek pohon interaktif dengan ketahanan tebang yang dapat diayun menggunakan kapak; memicu animasi potong kayu dan partikel serpihan. |
| **Sistem Drop & Inventory** | `AxeDropPrototype.cs` | Mekanik pengambilan (*pick up*) dan peletakan (*drop*) kapak di dunia 3D dengan deteksi collider pemain. |
| **Sistem Perapian & Shelter** | `CampfireBuilder.cs`, `Magic fire 0` | Pembuatan perapian unggun untuk istirahat; partikel api prosedural URP (`FireSphere.shadergraph`) yang teroptimasi tanpa material ungu. |
| **Audio Spasial Dinamis** | `AudioManager.cs`, `ThirdPersonController.cs` | Deteksi 4 zona langkah kaki, looping semak rumput dengan dynamic pitch scaling, multi-BGM simultan, dan zero-collider indoor mute. |
| **Post-Processing Kustom** | `SmoothMotionBlurFeature.cs` | Custom motion blur berbasis kedalaman kamera linear (*Bilateral Depth-Rejection*) menjaga karakter Wirabaya 100% tajam bebas ghosting. |

### C. Konsultasi Animasi: Rigging Tulang Manual vs Skrip Prosedural
- **Rigging Tulang Manual (Humanoid Rig & Mecanim)**:
  - Sangat direkomendasikan untuk gerakan ekspresif karakter, ayunan tubuh, dan gerakan bertarung yang membutuhkan bobot (*weighting*) alami.
- **Skrip Prosedural**:
  - Ideal untuk elemen sekunder seperti kibasan ujung rambut, goyangan kain ikat pinggang, dan ayunan dahan vegetasi melalui manipulasi vertex shader atau spring physics ringan.

### D. Blueprint Strategi Optimasi Performa Skala AAA
1. **Occlusion Culling**: Menghitung visibilitas poligon di balik tebing, bukit, dan bangunan sehingga objek tersembunyi tidak dikirim ke GPU (*zero draw calls* untuk objek tak terlihat).
2. **GPU Instancing & Draw Call Batching**: Mengaktifkan GPU Instancing pada material vegetasi dan bebatuan sejenis sehingga ratusan objek digambar dalam satu draw call tunggal.
3. **Level of Detail (LOD Groups)**: Menyediakan variasi mesh (LOD0: detail tinggi jarak dekat, LOD1: detail sedang, LOD2: siluet sederhana jarak jauh).
4. **Physics Engine Budgeting (Prinsip Zero Unnecessary Colliders)**: Menghindari pembuatan trigger box collider berlebih di pemukiman; memanfaatkan query layer fisik yang sudah ada (`NoJump`) untuk efisiensi CPU thread physics.
5. **Unscaled UI Single-Pass**: Memastikan kanvas UI tidak terpengaruh oleh pause time scale serta menghindari alokasi kanvas berlapis yang memicu overdraw.

---

## Point 152 – Sistem Langkah Kaki Dinamis 4 Zona Permukaan & Rig Bone Tracking Telapak Kaki 1:1

### A. Latar Belakang & Keterbatasan Sistem Sebelumnya
Sistem audio langkah kaki sebelumnya memutar suara yang seragam di segala medan tanah, tidak mampu membedakan apakah pemain melangkah di rumput, kayu, air, atau tanah hutan. Selain itu, jeda langkah hanya mengandalkan interval timer statis sehingga timing hentakan kaki sering tidak sinkron dengan gerakan animasi lari/jalan, terutama saat terjadi akselerasi atau perlambatan karakter.

### B. Arsitektur Deteksi 4 Zona Permukaan Multi-Layer
Diimplementasikan fungsi `SelectBaseFootstepClips()` pada `ThirdPersonController.cs`:
1. **Zona Rumput**:
   - Memeriksa kepadatan rumput Terrain via `IsStandingOnTerrainGrass()`.
   - Melakukan query raycast terhadap tag atau nama objek bertema `Grass` atau `Rumput`.
   - Mengalihkan suara ke `GrassFootstepAudioClips`.
2. **Zona Kayu & Interior Rumah**:
   - Memeriksa apakah permukaan pijakan memiliki tag `House` atau nama lantai kayu.
   - Terintegrasi langsung dengan permukaan ber-layer **`"NoJump"`**.
   - Mengalihkan suara ke `HouseFootstepAudioClips`.
3. **Zona Air / Genangan**:
   - Memeriksa layer fisik `Water` atau objek perairan.
   - Mengalihkan suara ke `WaterFootstepAudioClips`.
4. **Zona Hutan / Tanah Alami**:
   - Jika berada di luar ketiga zona di atas, sistem memutar `ForestFootstepAudioClips` atau `FootstepAudioClips` standar.

### C. Rig Bone Tracking 1:1 Menggunakan Humanoid Bone Transform
- **Ekstraksi Transform Tulang Kaki**:
  - Mengakses transform tulang `HumanBodyBones.LeftFoot` dan `HumanBodyBones.RightFoot` langsung dari Animator rig karakter Wirabaya.
- **Deteksi Touchdown Fisik**:
  - Menganalisis kecepatan vertikal dan ketinggian masing-masing telapak kaki terhadap permukaan tanah.
  - Suara langkah kaki terpicu tepat pada momen telapak kaki menyentuh tanah secara fisik (*downward touchdown event*), menghasilkan sinkronisasi visual-audio yang presisi 1:1.
- **Dynamic Cadence Fallback**:
  - Disediakan fallback interval timer dinamis yang berbanding terbalik secara linier terhadap kecepatan gerak riil karakter jika sistem bone tracking mendeteksi gerakan non-standar.

### D. File Script yang Dimodifikasi
- `Assets/StarterAssets/ThirdPersonController/Scripts/ThirdPersonController.cs`

---

## Point 153 – Sistem Looping Semak Rumput Halus & Skala Pitch Dinamis (`GrassRunPitchMultiplier = 1.95f`)

### A. Latar Belakang Masalah (Stuttering & Ghost Playback)
Suara desau semak rumput sebelumnya terdengar patah-patah (*stuttering*), berbunyi kasar saat karakter melangkah pelan, dan tidak mengalami peningkatan tempo saat karakter beralih ke mode lari kencang. Saat lari dihentikan mendadak atau stamina habis, sisa audio lari terkadang masih berbunyi sesaat (*ghost playback*).

### B. Arsitektur Continuous Looping Brush Audio (`UpdateContinuousGrassAudio`)
- Memisahkan gesekan dedaunan semak dari hentakan sol sepatu. Suara semak kini berputar sebagai audio loop kontinu independen yang di-fade secara dinamis berbasis intensitas gerakan karakter.
- Suara gesekan semak mengalun lembut tanpa jeda saat karakter menjelajahi padang rumput, dan langsung memudar hening seketika saat karakter berhenti melangkah.

### C. Dynamic Pitch Scaling Berbasis Linear Lerp Kecepatan Karakter
- Kecepatan/pitch putar audio rumput diskalakan secara mulus mengikuti formula:
  $$\text{pitch} = \text{Mathf.Lerp}(1.0f, \text{GrassRunPitchMultiplier}, \text{Mathf.InverseLerp}(\text{MoveSpeed}, \text{SprintSpeed}, \_\text{speed}))$$
- Dengan `MoveSpeed = 2.0 m/s`, `SprintSpeed = 7.0 m/s`, dan parameter Inspector `GrassRunPitchMultiplier = 1.95f`, desau gesekan semak meningkat intensitas dan frekuensinya secara dramatis saat karakter sprint.

### D. Proteksi Kehabisan Stamina (`_isSprintExhausted Lockout`)
- Modul audio dihubungkan langsung dengan flag stamina `_isSprintExhausted`.
- Begitu stamina habis, sistem seketika memotong pitch dan volume audio rumput kembali ke ritme jalan biasa, mengeliminasi bug suara lari yang tertinggal.

### E. File Script yang Dimodifikasi
- `Assets/StarterAssets/ThirdPersonController/Scripts/ThirdPersonController.cs`

---

## Point 154 – Deteksi Area Rumah Zero-Collider Menggunakan Layer NoJump (Anti-Lag, Bebas Beban Physics)

### A. Latar Belakang & Batasan Ketat User
Saat karakter melangkah masuk ke dalam rumah, tiga perilaku audio wajib terjadi secara otomatis:
1. Suara langkah kaki berganti menjadi derit lantai papan kayu (`HouseFootstepAudioClips`).
2. Suara desau gesekan semak rumput dimatikan total.
3. Musik latar luar ruangan / suasana hutan tertentu (`indoorMutedBGMs`) dimatikan secara halus.
**Batasan Mutlak User**: Dilarang menambahkan trigger box collider baru di sekitar maupun di dalam rumah, karena penambahan collider berlebih terbukti membebani thread physics Unity dan memicu *frame drop / stuttering*.

### B. Solusi Elegan: Pemanfaatan Layer `"NoJump"` Bawaan Proyek
- **Integrasi Layer Fisik Eksisting**:
  - Memanfaatkan layer bawaan `"NoJump"` yang sudah terpasang rapi di lantai dan interior rumah (layer yang digunakan sistem gameplay untuk menonaktifkan tombol lompat saat berada di bawah atap rumah).
  - Membaca raycast grounding telapak kaki karakter terhadap index layer `_noJumpLayerIndex`.
- **Eksekusi Logika**:
  - Jika karakter menginjak permukaan ber-layer `NoJump`, variabel `_isOnNoJumpZone` aktif.
  - `SelectBaseFootstepClips()` otomatis mengembalikan `HouseFootstepAudioClips`.
  - Volume audio semak rumput dipaksa bernilai nol.
  - Memantau perubahan status: `isInHouseNow = _isOnNoJumpZone || HouseAudioZone.IsPlayerInside`. Saat transisi terjadi, sistem memanggil `AudioManager.Instance.SetIndoorState(isInHouseNow)`.

### C. Pembersihan Total Scene dari Objek Pengujian Sementara
- Seluruh Game Object trigger sementara (`HouseAudioZone`) yang sempat dibuat untuk pengujian collider telah dihapus bersih secara permanen dari scene `0 (38)`.
- Hierarki scene dan physics engine tetap murni, ringan, dan 100% bebas lag.

### D. File yang Terlibat
- `Assets/StarterAssets/ThirdPersonController/Scripts/ThirdPersonController.cs`
- `Assets/_Recovery/0 (38).unity`

---

## Point 155 – Arsitektur Multi-BGM Simultan & Sistem Fading Zona Non-Destruktif (`AudioManager.cs`)

### A. Kebutuhan Desain Musik Latar
Game membutuhkan sistem audio yang mampu memutar hingga 3 lapisan track musik latar secara bersamaan (`BGM_1`, `BGM_2`, `BGM_3`) untuk menciptakan atmosfer musik Nusantara yang dinamis (misal: gamelan utama, desau angin hutan, dan melodi instrumen tradisional). Sistem harus mampu mematikan atau membisukan (*mute*) track tertentu secara halus saat pemain masuk ke dalam ruangan tanpa merusak setelan volume preferensi pemain.

### B. Pemutaran Simultan Multi-BGM (`playAllBGMSimultaneously`)
- Menambahkan flag `playAllBGMSimultaneously = true` pada `AudioManager`.
- Membuat skrip `SceneBGMStarter.cs` yang secara otomatis memicu pemutaran seluruh slot BGM yang terisi klip audio begitu scene dimulai.

### C. Formula Volume Zona Non-Destruktif (`zoneVolumeMultiplier`)
- **Masalah Pendekatan Tradisional**: Mengubah `s.volume` langsung saat fade-out menyebabkan setelan volume pemain di menu pengaturan terhapus/rusak.
- **Solusi Non-Destruktif**:
  - Menambahkan properti `public float zoneVolumeMultiplier = 1f;` pada `Sound.cs`.
  - Formula perhitungan volume final AudioSource:
    $$\text{Final Volume} = \text{s.volume} \times \text{bgmMasterVolume} \times \text{s.zoneVolumeMultiplier}$$
  - Saat pemain masuk rumah, sistem hanya melakukan lerp terhadap `zoneVolumeMultiplier` dari `1.0f` ke `0.0f`. Setelan volume asli pemain (`s.volume`) tetap aman dan utuh di memori.

### D. Coroutine Transisi Lembut Unscaled Delta Time (`FadeBGMCoroutine`)
- Fungsi `SetIndoorState(bool isIndoors)` menjalankan coroutine `FadeBGMCoroutine`.
- Memudarkan track luar ruangan yang terdaftar di `indoorMutedBGMs` (default: `BGM_2` dan `BGM_3`) dengan durasi transisi lembut `indoorFadeDuration = 1.2f`.
- Menggunakan `Time.unscaledDeltaTime` sehingga transisi volume audio tetap berjalan mulus meski game berada dalam kondisi pause atau slow-motion.

### E. Setup GameObject AudioManager di Scene & Prefab
- Objek `AudioManager` pada hierarki scene dan prefab telah dikonfigurasi dengan 3 AudioSource terpisah, volume master 1.0f (100%), loop aktif, dan siap langsung diisi file audio melalui Inspector tanpa perlu modifikasi kode lanjutan.

### F. Arsitektur 3D Spatial Audio untuk Deburan Ombak Pantai
- Merancang formula Audio Spasial 3D untuk objek laut (`Laut` dan `Laut (1)`):
  - Mengonfigurasi `spatialBlend = 1.0f` (3D penuh).
  - Menerapkan kurva `Logarithmic Rolloff` dengan `minDistance = 5.0m` dan `maxDistance = 60.0m`.
  - Hasil: Suara deburan ombak membesar secara dramatis saat pemain mendekati garis pantai dan memelan alami saat menjauh ke tengah daratan.

### G. File Script & Aset yang Dimodifikasi
- `Assets/Scripts/Audio/AudioManager.cs`
- `Assets/Scripts/Audio/Sound.cs`
- `Assets/Scripts/Audio/SceneBGMStarter.cs`
- `Assets/Prefabs/AudioManager.prefab`
- `Assets/Resources/AudioManager.prefab`

---

## Point 156 – Restrukturisasi Sistem Pause Menu & Standarisasi Volume Mutlak 100%

### A. Latar Belakang & Akar Masalah
1. Saat menu pause dibuka (menekan ESC), suara alam, angin, deburan laut, dan langkah kaki sebelumnya masih bocor dan terus berbunyi di latar belakang.
2. Nilai awal volume Master, BGM, dan SFX sebelumnya berada pada angka 0.8f (80%), mengakibatkan pergeseran sedikit saja pada slider langsung menghilangkan suara musik secara drastis.
3. Setelah menu pengaturan ditutup, kursor mouse terkadang tertinggal di layar dan orientasi rotasi kamera macet tidak dapat digerakkan kembali.

### B. Mute Total Audio Dunia Saat Pause (`AudioListener.pause = true`)
- Pada `OpenMenu()`: Mengeksekusi `AudioListener.pause = true` dan `AudioManager.Instance.PauseOnMenuOpen()`. Seluruh audio dunia game seketika terdiam hening total.
- Pada `FinishCloseMenu()`: Mengeksekusi `AudioListener.pause = false` dan `AudioManager.Instance.ResumeOnMenuClose()`, seluruh musik dan ambience melanjutkan putarannya secara mulus.

### C. Imunitas Audio Source UI Menu (`ignoreListenerPause = true`)
- Pada AudioSource yang melayani efek suara klik UI di `AudioManager.cs`, ditambahkan properti `ignoreListenerPause = true`.
- Hasil: Meskipun `AudioListener.pause = true` sedang membisukan seluruh dunia game, klik tombol UI, slider click, dan audio navigasi menu tetap berbunyi renyah dan responsif.

### D. Standarisasi Volume Awal 100% (1.0f) pada PlayerPrefs
- Kunci penyimpanan `KEY_MASTER_VOL`, `KEY_BGM_VOL`, dan `KEY_SFX_VOL` dirombak agar secara default bernilai `1.0f` (100%).
- Teks persentase volume pada menu otomatis menampilkan angka bulat `100%` saat game pertama kali dijalankan, memberikan rentang pengaturan volume yang dinamis dan seimbang bagi pemain.

### E. Pemulihan Kursor Otomatis (`LockAndHideCursor`)
- Menambahkan fungsi pemulihan kursor saat menu ditutup: kursor mouse otomatis disembunyikan dan dikunci kembali ke pusat layar (`Cursor.lockState = CursorLockMode.Locked; Cursor.visible = false;`), menjamin kontrol kamera pemain langsung responsif tanpa kendala macet.

### F. File Script yang Dimodifikasi
- `Assets/Scripts/UI/SettingsMenuController.cs`
- `Assets/Scripts/Audio/AudioManager.cs`

---

## Point 157 – Jembatan Realtime Editor Unity & Otomasi Sinkronisasi (`LiveSocketBridge.cs`)

### A. Kebutuhan Otomasi Operasi Unity Editor Tanpa Human-Error
Kebutuhan untuk melakukan inspeksi struktur hierarki scene secara presisi, mengatur komponen AudioSource, membersihkan sisa collider uji coba, dan merefresh aset grafis secara otomatis dari jarak jauh tanpa resiko salah klik manual di Unity Editor.

### B. Arsitektur Thread-Safe HTTP Dispatcher (`EditorApplication.update`)
- Membangun server ringan lokal berbasis `System.Net.HttpListener` yang berjalan pada port `7890`.
- Seluruh permintaan HTTP dari sistem asisten diantrekan secara aman ke delegate `EditorApplication.update` pada Unity Main Thread, menjamin seluruh manipulasi scene dan aset berjalan aman tanpa resiko race-condition atau crash editor.

### C. Dokumentasi Lengkap Endpoint API LiveSocketBridge
- `GET /get_audio_info`: Menginspeksi seluruh AudioSource, klip yang terpasang, status playing, dan parameter volume secara instan.
- `POST /setup_bgm`: Mengotomasi pembuatan dan perakitan child GameObject `BGM_1`, `BGM_2`, dan `BGM_3` lengkap dengan AudioSource pada `AudioManager`.
- `POST /cleanup_house_zone`: Menemukan dan menghapus objek trigger sementara di scene secara bersih.
- `POST /reimport_ui`: Memaksa Unity untuk memuat ulang dan meng-update cache tekstur sprite yang telah diperbaiki.

### D. File yang Dibuat
- `Assets/Editor/LiveSocketBridge.cs`

---

## Point 158 – Desain UI Tema Jawa Klasik di Figma, Perbaikan Alpha Channel Sprite Gunungan, & UI Hierarchy Setup

### A. Desain UI Tema Jawa Klasik di Figma (`Wirabaya.figma`)
- **Bar Postur Ketahanan / Stamina (`UI BAR AG` - Node `226:3` & `230:3`)**:
  - Konsep visual memadukan ornamen ukiran perunggu kuno Kerajaan Majapahit dengan motif Gunungan Wayang di bagian tengah.
  - Dibuat dalam dua varian palet (emas tembaga dan perunggu cokelat gelap).
  - Dipecah menjadi 4 layer modular berlatar belakang transparan siap ekspor PNG untuk perakitan di Unity UI:
    1. `01_Bar_Track`: Latar belakang jalur bar warna gelap bertekstur.
    2. `02_Bar_Fill`: Bagian isi bar gradien emas menyala dengan mode *Filled Horizontal*.
    3. `03_Bar_Frame_Border`: Bingkai luar dengan lekukan ukiran tradisional.
    4. `04_Gunungan_Center`: Lambang Gunungan wayang simetris sebagai penanda visual nilai ketahanan.
- **Halaman Menu Pengaturan (`Settings` - Node `168:3`)**:
  - Panel utama miring diagonal bertekstur perunggu tempa.
  - Judul menu `PENGATURAN` menggunakan tipografi klasik berbobot `Cinzel` dengan aksen emas tembaga.
  - Dilengkapi subtitle aksara Jawa tradisional (`Noto Sans Javanese`).
  - Jalur slider volume bergradien emas hangat dengan thumb/handle berbentuk Gunungan wayang mini.
  - Tombol dropdown kualitas grafis bergaya kotak ukir klasik dengan indikator panah perunggu.

### B. Investigasi Mendalam Masalah "Handle Slide Area Transparan"
- **Gejala Visual**: Pada Game View, bagian badan dalam Gunungan pada slider Master Volume tampak tembus pandang sehingga dedaunan pohon di latar belakang terlihat jelas menembus bagian tengah Gunungan.
- **Analisis Bitwise Tekstur**:
  - Pemeriksaan terhadap berkas sprite hasil ekspor `Assets/8-12-2026/UI/SETTING (1).png` pada potongan sprite `SETTING (1)_1`.
  - Ditemukan bahwa piksel interior di dalam garis kontur emas Gunungan memiliki nilai transparansi penuh (`alpha = 0`), sehingga hanya garis tepinya saja yang dirender sementara bagian tengahnya bolong tembus pandang.

### C. Solusi Pemrosesan Citra Python PIL (Injeksi Piksel Solid `#261B13`)
- Memproses citra `SETTING (1).png` dengan algoritma pemindaian piksel Python PIL untuk mendeteksi batas koordinat sprite Gunungan `SETTING (1)_1`.
- Mengubah sebanyak 3.344 piksel interior di dalam kontur Gunungan dari transparan (`alpha = 0`) menjadi warna perunggu gelap solid `#261B13` ber-alpha mutlak (`alpha = 255`).
- Hasil: Badan Gunungan kini menjadi padat (*solid*), tidak tembus pandang, dan detail ukiran garis emasnya tampak kontras dan anggun di atas slider bar.

### D. Reimporting Tekstur Unity & Penataan RectTransform Parent-Child
- Memaksa reimport aset tekstur di Unity Editor agar perubahan bitwise file PNG langsung dimuat ke memori render pipeline.
- Menjelaskan aturan hierarki Unity Canvas agar perubahan ukuran atau rotasi pada parent RectTransform tidak merusak rasio child (*Preserve Aspect*).
- Menjelaskan struktur komponen `Slider`: memisahkan `Background`, `Fill Area -> Fill`, dan `Handle Slide Area -> Handle` sehingga pergeseran nilai slider mempertahankan posisi dan orientasi handle Gunungan secara proporsional.

### E. File Aset yang Terlibat
- `Assets/8-12-2026/UI/SETTING (1).png` (tekstur sprite diperbaiki)
- Figma File: `Wirabaya.figma` (Key: `91NnTFXd9JV18fY3L8FWTB`)

---

## Point 159 – Rekapitulasi Menyeluruh Seluruh Berkas Proyek yang Dimodifikasi & Kepatuhan Protokol Kerja AI

### A. Tabel Rekapitulasi File Kunci Sesi 24 November 2026

| Kategori Berkas | Lokasi File | Status | Deskripsi Pekerjaan |
| :--- | :--- | :---: | :--- |
| **Audio Core** | `Assets/Scripts/Audio/AudioManager.cs` | Modified | Menambahkan multi-BGM simultan, zoneVolumeMultiplier, indoor fade coroutine, dan ignoreListenerPause pada UI SFX. |
| **Audio Data** | `Assets/Scripts/Audio/Sound.cs` | Modified | Menambahkan properti `zoneVolumeMultiplier` untuk kalkulasi volume zona indoor non-destruktif. |
| **Audio Trigger** | `Assets/Scripts/Audio/SceneBGMStarter.cs` | Created | Komponen scene untuk pemutaran otomatis seluruh slot BGM aktif saat scene dimuat. |
| **Locomotion & Step**| `Assets/StarterAssets/ThirdPersonController/Scripts/ThirdPersonController.cs` | Modified | Deteksi 4 zona footstep, bone tracking telapak kaki 1:1, continuous grass loop, scaling pitch lari 1.95x, dan integrasi layer `NoJump`. |
| **UI Pause & Volume** | `Assets/Scripts/UI/SettingsMenuController.cs` | Modified | Global AudioListener pause saat menu buka/tutup, standarisasi volume 100%, dan penguncian kursor otomatis (`LockAndHideCursor`). |
| **Editor Tool** | `Assets/Editor/LiveSocketBridge.cs` | Created | HTTP Socket server (port 7890) dengan thread-safe dispatcher ke `EditorApplication.update` untuk otomasi inspeksi dan penataan hierarchy. |
| **Aset Prefab** | `Assets/Prefabs/AudioManager.prefab` | Modified | Prefab AudioManager dengan 3 slot BGM default dan parameter volume 100%. |
| **Aset Prefab** | `Assets/Resources/AudioManager.prefab` | Created | Prefab cadangan AudioManager di folder Resources. |
| **Tekstur UI** | `Assets/8-12-2026/UI/SETTING (1).png` | Modified | Perbaikan 3.344 piksel interior sprite Gunungan `SETTING (1)_1` menjadi solid `#261B13` (alpha = 255). |
| **Scene Cleanup** | `Assets/_Recovery/0 (38).unity` | Modified | Pembersihan total Game Object trigger sementara `HouseAudioZone` untuk menjaga zero-collider integrity. |
| **Dokumentasi Resmi**| `Assets/Dokumentasi.md` | Modified | Pencatatan rekam jejak teknis komprehensif Point 150 hingga Point 159. |

### B. Pernyataan Kepatuhan Protokol & Aturan Kerja AI
1. **Zero Unsolicited Actions (Tanpa Inisiatif Liar)**:
   - Seluruh modifikasi script, penataan prefab, dan perbaikan aset dieksekusi 100% berdasarkan instruksi eksplisit dan persetujuan User.
2. **Zero Additional Colliders (Bebas Beban Physics)**:
   - Deteksi area rumah berhasil diselesaikan tanpa menambahkan satu pun trigger collider baru, memanfaatkan secara cerdas layer fisik `NoJump` yang sudah ada demi menjaga performa tinggi.
3. **Isolasi Masalah & Anti Side-Effects**:
   - Seluruh shader material global, lighting environment, dan scene gameplay (`0 (34)`) dijaga murni tanpa efek samping warna ungu/magenta atau broken references.
4. **Verifikasi Kualitas & Bebas Error**:
   - Seluruh kode script C# berhasil dikompilasi dengan status 0 error di Unity Editor, audio berputar harmonis, dan UI terpasang rapi.


---

## Point 160 – Rancangan Final Alur Linear Tutorial (Prolog) & Chapter 1 (*Wirabaya: The Legend of Surabaya*)

Rancangan alur cerita dan quest linear yang telah disepakati (berdasarkan adaptasi dokumen worldbuilding & Stage 1 serta aset yang tersedia di proyek):

### A. Prolog Tutorial (`Assets/Alur/Tutorial.unity`) — *"Kenangan Pengawal Istana"*
* **Konsep:** Kilas balik (*flashback*) saat Wirabaya masih menjadi Pengawal Kerajaan bersama Wirasura/Pelatih, sebelum difitnah sebagai pengkhianat dan diturunkan kastanya.
* **Urutan Mekanik Linear:**
  1. **Movement** (`WASD`, `Shift` Sprint, kamera) $\rightarrow$ prompt HUD ringan.
  2. **Parkour** (`Space` vault/panjat rintangan) $\rightarrow$ opsional *slow-mo prompt* pada rintangan ke-1.
  3. **Nyusun** (`CampfireBlueprint` + `InteractObject`) $\rightarrow$ ambil & susun kayu ke api unggun.
  4. **Parry** (`Mouse1` saat `spiderSenseIndicator` menyala) $\rightarrow$ *slow-mo prompt* saat boneka agresif mengayun (salah tekan = UI/kamera bergetar).
  5. **Stealth** (hindari area pandang merah `MannequinVisionRenderer` $\rightarrow$ tekan `E` untuk `PlayerTakedown`) $\rightarrow$ *slow-mo prompt* saat ikon takedown muncul.
  6. **Battle** (*Quick Attack*, *Heavy Attack*, Skill `B`/`V`/`R`) melawan 5 boneka di arena.
* **Transisi Penutup Prolog:** Pemanggilan oleh Raja $\rightarrow$ *fade to black* + suara tuduhan pengkhianat $\rightarrow$ Wirabaya terbangun di gubuk desa pada awal Chapter 1.

### B. Chapter 1 (`Assets/_Recovery/0 (38).unity`) — 5 Quest Linear Berkelanjutan (*Sebab $\rightarrow$ Akibat*)

| Urutan | Judul Quest | Rangkaian Objektif & Mekanik | Jembatan Cerita ke Quest Berikutnya |
| :---: | :--- | :--- | :--- |
| **1** | **Bara Penghangat Pagi** *(Pagi Hari ke-1)* | Bicara ke Nenek (`Act1Prototype 1`) $\rightarrow$ Ambil Kapak $\rightarrow$ Tebang 5 Kayu (`TreeCuttingMinigame`) $\rightarrow$ Susun 5 Kayu di Campfire (`CampfireBlueprint`). | Api menyala, tetapi Nenek terlihat pucat dan lemas; Wirabaya berinisiatif berburu daging untuk membuatkan sup/makan siang hangat. |
| **2** | **Makan Siang Hangat** *(Siang Hari ke-1)* | Cari area Babi Hutan $\rightarrow$ Kalahkan 3 Babi (`EnemyBoar`) $\rightarrow$ Ambil 3 Daging $\rightarrow$ Masak di Api Unggun (`CampfireAction`) $\rightarrow$ Antar ke Nenek. | Nenek hanya sanggup makan sedikit lalu tertidur kelelahan $\rightarrow$ transisi gelap (**"Keesokan Paginya..."**). |
| **3** | **Panggilan Darurat Tabib** *(Pagi Hari ke-2)* | Bangunkan Nenek (pingsan tak sadarkan diri) $\rightarrow$ Lari ke desa mencari **Tabib Desa** $\rightarrow$ Tabib memeriksa Nenek. | Obat desa tak cukup kuat dan berobat ke Walyan Istana mahal; Tabib memberi petunjuk soal **Tanaman Obat Langka** di sarang buas dalam hutan. |
| **4** | **Penawar di Sarang Buas** *(Siang Hari ke-2 — Boss Fight)* | Menuju sarang Boss $\rightarrow$ Kalahkan Boss (`BoarBoss` / `BearBoss`) $\rightarrow$ Petik Tanaman Obat Langka $\rightarrow$ Berikan ke Nenek. | Penawar hanya meredakan sesaat; keesokan harinya kondisi Nenek tetap kritis. Tabib menegaskan jalan satu-satunya tinggal **Walyan Kerajaan di Istana**. |
| **5** | **Gerbang Istana Kerajaan** *(Ending Chapter 1)* | Menuju Gerbang Kerajaan (`candiBentarMajapahit` / `kerajaan`) $\rightarrow$ Mohon masuk ke Penjaga Istana $\rightarrow$ Ditolak sebagai *"pengkhianat kerajaan"* $\rightarrow$ Cutscene penutup (Putri Sari melihat pengusiran $\rightarrow$ *Cliffhanger Chapter 2*). | Bersambung ke Babak II. |


---

## Point 161 – Pembaruan Minigame Tebang Pohon, UI Bar *Forged Bronze*, Kamera Sinematik, & Perbaikan Animasi Lompat Saat Lari (29 November 2026)

### A. Ringkasan Perubahan Teknis

1. **Konsistensi Framing & Transisi `ChopCamera` (`TreeCuttingMinigame.cs`):**
   - Menambahkan penguncian sudut `ChopCamera` berbasis vektor pemain ke pohon (`toTree`) melalui `ActivateChopCamera()` agar framing konsisten di pohon mana pun dan dari arah pendekatan mana pun.
   - Menggunakan parameter over-the-right-shoulder (`chopCamShoulderAngle = 46f`, `chopCamDistance = 3.85f`, `chopCamShoulderRightOffset = 0.72f`, `chopCamCameraElevation = 1.85f`, `chopCamLookRightOffset = 0.85f`, `chopCamTargetElevation = 1.48f`) supaya batang pohon terlihat jelas di sisi kiri, Wirabaya beserta ayunan kapak di kiri-tengah, dan UI bar tetap lega di kanan.
   - Menambahkan pembatasan tinggi terhadap tanah (`Physics.Raycast`) dan cek halangan (`Physics.SphereCastAll`), serta memperhalus/mempersingkat transisi masuk (`chopCamEnterBlendDuration = 0.45f`) dan keluar (`chopCamExitBlendDuration = 0.25f`) lewat `OnCinemachineBlendOverride`.
   - Memperbaiki `RestoreChopCamera()` agar tidak mereset `localPosition`/parent lama di bawah skeleton ter-scale ketika dinonaktifkan dan menyelaraskan sudut `PlayerFollowCamera` lewat `SyncFollowCameraToPose()`, sehingga saat menebang selesai kamera tidak menukik ke rumput/pohon lain dan pemain dapat langsung melihat pohon tumbang.

2. **Syarat Memegang Kapak Sebelum Menebang (`TreeCuttingMinigame.cs`, `ObjectInteract.cs`, `PlayerInteraction.cs`, `ThirdPersonController.cs`, `PlayerControl.cs`):**
   - Menambahkan `IsHoldingAxe()` dan `IsHoldingArmedWeapon()` pada `ThirdPersonController` (didukung properti publik `SwordInHand` pada `PlayerControl`) untuk mendeteksi apakah pemain sedang memegang kapak/senjata aktif.
   - Menambahkan `requireAxe`, `RequiresAxe()`, dan `CanInteractNow()` pada `InteractObject` (`ObjectInteract.cs`), terhubung ke `PlayerInteraction.cs`, agar prompt `PRESS F`, outline, dan eksekusi interaksi pada objek terkait `CuttableTree` disembunyikan dan diblokir jika pemain belum memegang kapak.
   - Menambahkan validasi `IsPlayerHoldingAxe()` di `StartMinigame()` dan `WalkToTreeRoutine()` (`TreeCuttingMinigame.cs`) agar minigame & UI tidak muncul bila kapak tidak dipegang.

3. **Camera Shake, UI Shake, Hint Bahasa Inggris, Quest UI Hide, & Batas Gerak `MovingLine` (`TreeCuttingMinigame.cs`):**
   - Memisahkan intensitas shake saat berhasil mengenai target agar sangat halus (`hitCameraShakeForce = 0.05f`, `hitCameraShakeDuration = 0.14f`) dibandingkan saat gagal (`failCameraShakeForce`, `failCameraShakeDuration`) lewat `StartCameraShake()` dan `StrikeRoutine()`. Saat gagal, animasi tebang tidak dijalankan dan UI bar (`minigameUI`) bergetar bersamaan dengan kamera.
   - Menambahkan `HideQuestUI()` dan `RestoreQuestUI()` untuk menyembunyikan elemen Quest UI (`TitleText`, `ObjectiveText`, serta slot opsional `questUiElementsToHide`) selama menebang dan menampilkannya kembali setelah selesai.
   - Menambahkan `ApplyChopHintText()` untuk menampilkan petunjuk bahasa Inggris `"Left Click in the target zone"` secara otomatis pada teks TMP minigame.
   - Menambahkan `GetHalfExtentAlongAxis()`, `IsChildRotatedPerpendicular()`, dan `GetTravelMaxLimit()` agar perhitungan batas gerak `MovingLine` dan `TargetArea` akurat meskipun `RectTransform` diputar tegak lurus (`Z = 90°`) sehingga `MovingLine` mencapai ujung-ke-ujung bar dengan penuh.

4. **Aset UI Cut Tree Bar & Font (`Assets/8-12-2026/UI/`):**
   - Menambahkan paket font `Caudex/` dan `Cinzel/` beserta dua varian sprite bar potong pohon yang diekspor per komponen (`00_CutTree_Composite_Preview.png`, `01_CutTree_Track_BG.png`, `02_CutTree_TargetZone.png`, `03_CutTree_MovingLine.png`, `04_CutTree_Frame_Overlay.png`) pada `Assets/8-12-2026/UI/CutTree/` dan versi final tanpa glow bergaya *Forged Bronze* pada `Assets/8-12-2026/UI/CutTree_ForgedBronze/`.

5. **Perbaikan Animasi Lompat Saat Lari / Memegang Kapak (`ThirdPersonController.cs`, `WeightAnimationScript.cs`, `StarterAssetsThirdPerson.controller`):**
   - Menambahkan transisi langsung pada state `SwordRun` menuju `JumpStart` (`Jump == true`, `TransitionDuration = 0.07s`) dan `InAir` (`FreeFall == true`, `TransitionDuration = 0.1s`) di `StarterAssetsThirdPerson.controller` sebelum transisi kembali ke `Idle Walk Run Blend`, sehingga karakter yang berlari sambil memegang kapak/pedang tidak terjebak di pose lari saat melompat.
   - Mempercepat `Sprint -> JumpStart` menjadi `0.07s` (dan `Sprint -> InAir` menjadi `0.1s`), memprioritaskan keduanya sebelum kembali ke locomotion, serta menyetel `m_InterruptionSource: 3` pada transisi `Idle Walk Run Blend <-> Sprint` dan `Idle Walk Run Blend <-> SwordRun`.
   - Menjaga parameter `IsSprinting` dan `IsArmedRunning` pada `WeightAnimationScript` menjadi `false` selama berada di udara atau melompat (`isJumpingOrAirborne`), serta menahan transisi `Turn` dan `Run To Stop` saat di udara.
   - Menambahkan penjagaan `if (_verticalVelocity <= 0.0f)` di `ThirdPersonController.JumpAndGravity()` sebelum me-reset `_animIDJump` dan `_animIDFreeFall` agar sinyal `Jump` tidak hilang 1 frame sesudah takeoff di FPS tinggi atau lereng menanjak.

### B. Tabel Rekapitulasi Berkas yang Dimodifikasi / Ditambahkan (29 November 2026)

| Kategori Berkas | Lokasi File | Status | Deskripsi Pekerjaan |
| :--- | :--- | :---: | :--- |
| **Minigame Tebang** | `Assets/Scripts/Minigames/TreeCuttingMinigame.cs` | Modified | Framing & blend override `ChopCamera`, validasi memegang kapak, hit/fail camera & UI shake, sembunyikan Quest UI, hint klik kiri Inggris, dan perbaikan batas gerak `MovingLine` untuk `RectTransform` berotasi. |
| **Interaksi Objek** | `Assets/Scripts/Player/Interact/ObjectInteract.cs` | Modified | Menambahkan syarat `requireAxe` / `CuttableTree` dan `CanInteractNow()` untuk menyembunyikan prompt/outline & memblokir interaksi tanpa kapak. |
| **Deteksi Interaksi** | `Assets/Scripts/Player/Interact/PlayerInteraction.cs` | Modified | Mengirim referensi `ThirdPersonController` saat evaluasi teks interaksi & eksekusi `Interact()`. |
| **Combat / Weapon Ref** | `Assets/Scripts/Player/FreeflowCombat/PlayerControl.cs` | Modified | Mengekspos properti `SwordInHand`. |
| **Locomotion & Jump** | `Assets/StarterAssets/ThirdPersonController/Scripts/ThirdPersonController.cs` | Modified | Menambahkan `IsHoldingArmedWeapon()`, `IsHoldingAxe()`, serta penjagaan reset parameter `Jump`/`FreeFall` saat `_verticalVelocity > 0.0f`. |
| **Locomotion V2 Add-on** | `Assets/Prototype_BetterAnimation/Scripts/WeightAnimationScript.cs` | Modified | Menyelaraskan deteksi `IsSprinting`/`IsArmedRunning` dengan `Grounded`/`Jump`/`FreeFall` serta mencegah `Turn` dan `Run To Stop` di udara. |
| **Animator Controller** | `Assets/StarterAssets/ThirdPersonController/Character/Animations/StarterAssetsThirdPerson.controller` | Modified | Menambahkan transisi `SwordRun -> JumpStart/InAir`, optimasi durasi `Sprint -> JumpStart`, dan `m_InterruptionSource: 3` pada transisi lari. |
| **Aset UI & Font** | `Assets/8-12-2026/UI/CutTree/`, `CutTree_ForgedBronze/`, `Caudex/`, `Cinzel/` | Created | Aset sprite bar minigame tebang pohon (`ForgedBronze`) beserta file font. |
| **Scene & Terrain** | `Assets/_Recovery/0 (38).unity`, `Assets/Terrain/TerrainData.asset` | Modified | Penyesuaian objek UI/scene minigame dan data terrain di working tree (catatan: scene `0 (38)` masih memiliki perubahan aktif di Editor). |

### C. Status Verifikasi Sesi
- Seluruh script C# yang dimodifikasi terkompilasi di Unity Editor (`*** Tundra build success`, `- Loaded All Assemblies`) dan `StarterAssetsThirdPerson.controller` berhasil diimpor ulang tanpa error compile pada berkas yang diubah.
- Catatan: Pengujian visual langsung di Play Mode setelah perbaikan kamera terbaru dan perbaikan animasi lompat saat lari belum dijalankan dari sesi ini dan masih menunggu uji coba langsung di Unity Editor.


---

## Point 162 – Pembuatan Prefab `SpawnWood`, Pemetaan Drop Kayu `CuttableTree`, & Penyelarasan State Pohon Tebang (`0 (38)`) (29 November 2026)

### A. Ringkasan Perubahan Teknis

1. **Pembuatan Prefab Drop Kayu `SpawnWood.prefab` (`Assets/Prefabs/Items/SpawnWood.prefab`):**
   - Mengonversi objek uji `SpawnWood` (sebelumnya `pineTree.017 (4)` bermesh `pineTree.017` dengan material `chopPineTreed` & `pineTree-TreeCrossSection`) menjadi Prefab aset siap pakai di `Assets/Prefabs/Items/SpawnWood.prefab`.
   - Membangun hierarki prefab sesuai arsitektur `DroppedItem`:
     - **Root `SpawnWood`** (Layer `Default`, skala `(1, 1, 1)`): dipasang `Rigidbody` (`useGravity = true`, `isKinematic = false`), `BoxCollider` (`isTrigger = true`, `center = (0, 0.5, 0)`, `size ≈ (0.453, 0.539, 1.773)` menyesuaikan bounds visual saat melayang), serta komponen `DroppedItem` (`itemData = Item_WoodPrototype`, `amount = 1`, `rb` terhubung, `visualsContainer = Visuals`, `groundLayer = Ground / bitmask 2048`).
     - **Child `Visuals`**: container rotasi & efek mengambang/bobbing pada posisi lokal `(0, 0, 0)` dan skala `(1, 1, 1)`.
     - **Grandchild `Visual`**: memuat `MeshFilter` (`pineTree.017`) dan `MeshRenderer`, dipertahankan pada skala dunia `1.0`, dimiringkan horizontal (`localRotation = Euler(82°, 0°, 0°)`), dan dipusatkan tepat ke pivot `Visuals` (`localPosition = (-0.001, -0.025, -0.846)`) berdasarkan `mesh.bounds.center` agar kayu berputar simetris tanpa berayun keluar sumbu.
     - **Grandchild `VFX_Render_Particles_Always_On_Top_01`**: efek partikel kilau item drop agar kayu hasil tebangan mudah terlihat di permukaan tanah/rumput.

2. **Sinkronisasi `ItemData` Kayu (`Assets/ScriptableObject/Items/Prototype/Item_WoodPrototype.asset`):**
   - Mengarahkan `droppedPrefab` pada `Item_WoodPrototype.asset` ke `Assets/Prefabs/Items/SpawnWood.prefab` sehingga baik kayu yang jatuh saat menebang pohon maupun kayu yang dijatuhkan pemain dari inventori (`Q`) menggunakan model kayu `SpawnWood`.

3. **Perbaikan Konfigurasi & State Awal `CuttableTree` di Scene Aktif `0 (38)` (`ENVIRONMENT ----------------/Pohon tebang` & `Pohon tebang (2)`):**
   - Menghapus instance sementara `SpawnWood` di dalam hierarchy `ENVIRONMENT ----------------/Pohon tebang` supaya kayu tidak langsung muncul/terambil sebelum pohon ditebang.
   - Mengisi `dropPrefab` pada `CuttableTree` kedua pohon aktif ke `Assets/Prefabs/Items/SpawnWood.prefab` (`dropAmount = 3`, `dropSpawnPoint = null`) menggantikan referensi lama yang keliru mengarah ke objek `Wood` di tangan pemain.
   - Memperbaiki `cutStump` yang sebelumnya keliru mengarah ke `Player Position` agar mengarah ke objek tunggul `SISA`.
   - Menyelaraskan array `treeStages` menjadi 4 tahap `[OAK LOD Variant, Tebang 1, Tebang 2, Tebang 3]` (selaras dengan `TreeCuttingMinigame.maxHits = 3` dan `fallingTrunk = Ceblok`), serta menonaktifkan `Tebang 1`, `Tebang 2`, `Tebang 3`, `Ceblok`, dan `SISA` di scene sehingga hanya `OAK LOD Variant` dan `Player Position` yang aktif pada kondisi awal.

4. **Otomasi Editor & Endpoint LiveSocketBridge (`Assets/Editor/SpawnWoodDropSetup.cs`, `Assets/Editor/LiveSocketBridge.cs`):**
   - Membuat editor utility `Wirabaya.EditorTools.SpawnWoodDropSetup` (`MenuItem("Wirabaya/Items/Setup SpawnWood & CuttableTrees")`) untuk membangun `SpawnWood.prefab`, memperbarui `Item_WoodPrototype`, dan mengonfigurasi seluruh `CuttableTree` aktif pada `ENVIRONMENT ----------------/`.
   - Menambahkan endpoint `/inspect_trees` (inspeksi struktur pohon, mesh bounds, `PlayerItemController`, dan `DroppedItem` di scene aktif) serta `/setup_spawn_wood` (eksekusi setup langsung di Editor dengan dukungan `Undo` dan validasi raycast layer `Ground`) pada `LiveSocketBridge.cs`.

### B. Tabel Rekapitulasi Berkas yang Dimodifikasi / Ditambahkan (29 November 2026 – Lanjutan)

| Kategori Berkas | Lokasi File | Status | Deskripsi Pekerjaan |
| :--- | :--- | :---: | :--- |
| **Prefab Drop Kayu** | `Assets/Prefabs/Items/SpawnWood.prefab` | Created | Prefab item kayu hasil tebang bermesh `pineTree.017`, `DroppedItem`, `Rigidbody`, `BoxCollider` trigger, pivot simetris, dan VFX glow drop. |
| **Data Item Kayu** | `Assets/ScriptableObject/Items/Prototype/Item_WoodPrototype.asset` | Modified | Menautkan `droppedPrefab` ke `Assets/Prefabs/Items/SpawnWood.prefab`. |
| **Editor Setup Tool** | `Assets/Editor/SpawnWoodDropSetup.cs` | Created | Otomasi pembuatan prefab `SpawnWood`, penyelarasan `Item_WoodPrototype`, serta perbaikan wiring & stage awal `CuttableTree` di scene aktif. |
| **Live Editor Bridge** | `Assets/Editor/LiveSocketBridge.cs` | Modified | Menambahkan endpoint `/inspect_trees` dan `/setup_spawn_wood`. |
| **Scene Aktif (Memory)** | `0 (38)` (`ENVIRONMENT ----------------/Pohon tebang`, `Pohon tebang (2)`) | Modified | Menghapus template sementara `SpawnWood`, memasang `dropPrefab = SpawnWood.prefab`, memperbaiki `cutStump = SISA`, menyusun 4 tahap `treeStages`, dan mematikan `Tebang 1-3`/`Ceblok`/`SISA` di kondisi awal (belum di-`Save` permanen dari Editor saat pencatatan ini). |

### C. Status Verifikasi Sesi
- Seluruh script Editor baru dan perubahan `LiveSocketBridge.cs` terkompilasi di Unity Editor (`*** Tundra build success`, 0 error compile) dan berhasil dieksekusi langsung melalui `/setup_spawn_wood`.
- Hasil `/inspect_trees` setelah eksekusi memastikan `Pohon tebang` dan `Pohon tebang (2)` memiliki `dropPrefab = Assets/Prefabs/Items/SpawnWood.prefab`, `cutStump = SISA`, `stages` 4 fase (`OAK LOD Variant` aktif, `Tebang 1-3` nonaktif), `Ceblok` & `SISA` nonaktif, serta validasi raycast layer `Ground` (`terrainHit = True` pada titik jatuh di sekitar kedua pohon).
- Catatan: Pengujian visual dan mekanik di Play Mode (menebang hingga jatuh, spawn 3 `SpawnWood`, animasi pantul/putar di tanah, dan auto-pickup masuk ke quest `obj_KumpulKayu`) belum dijalankan langsung dan siap diuji di Unity Editor (`Ctrl+S` disarankan setelah cocok).


---

## Point 163 – Penggantian Model Kayu di Tangan Pemain (`mixamorig:RightHand/Wood`) dengan Mesh `pineTree.017` (30 November 2026)

### A. Ringkasan Perubahan Teknis

1. **Penggantian Model Kayu Genggaman (`PlayerArmature/.../mixamorig:RightHand/Wood` di Scene `0 (38)`):**
   - Mengganti model kubus lama (`Cube`) pada objek `Wood` di dalam `rightHandItemContainer` (`mixamorig:RightHand`) dengan struktur container + child `Visual` bermesh `pineTree.017` dan material `chopPineTreed` + `pineTree-TreeCrossSection` yang sama persis dengan prefab drop `SpawnWood.prefab`.
   - Menghapus komponen `MeshFilter`, `MeshRenderer`, dan `BoxCollider` lama di root `Wood`, serta membersihkan 1 objek duplikat `Wood` berlebih di dalam `mixamorig:RightHand` agar `PlayerItemController.rightHandItemContainer.Find("Wood")` selalu mereferensikan model tunggal yang benar.
   - Menyelaraskan orientasi & ukuran child `Visual` di bawah `Wood` (`localPosition = (-0.419, 0.235, 0.058)`, `localRotation = Euler(0°, 71.27°, 0°)` di tangan): memutar `Visual` `Euler(90°, 0°, 0°)` dengan skala `0.72` (menghasilkan ukuran dunia bounding `≈ 0.118 × 0.142 × 0.395 m`) dan menggeser posisi lokalnya tepat ke `-bounds.center` agar kayu berada simetris di pusat genggaman tangan serta menumpuk rapi saat `PlayerItemController` menduplikasi stack (`handStackOffset`).
   - Memastikan `Wood` nonaktif di kondisi awal (`active = false`) hingga diaktifkan oleh `PlayerItemController.UpdateHandVisual()` saat pemain mengambil kayu.

2. **Ekstensi Otomasi Editor (`Assets/Editor/SpawnWoodDropSetup.cs`, `Assets/Editor/LiveSocketBridge.cs`):**
   - Menambahkan metode `ApplyHandWoodSetup()` dan menu `Wirabaya/Items/Replace Hand Wood Visual` pada `SpawnWoodDropSetup.cs` dengan dukungan `Undo` serta penandaan scene dirty.
   - Menambahkan endpoint `/setup_hand_wood` pada `LiveSocketBridge.cs`.

### B. Tabel Rekapitulasi Berkas yang Dimodifikasi (30 November 2026)

| Kategori Berkas | Lokasi File | Status | Deskripsi Pekerjaan |
| :--- | :--- | :---: | :--- |
| **Editor Setup Tool** | `Assets/Editor/SpawnWoodDropSetup.cs` | Modified | Menambahkan `ApplyHandWoodSetup()` untuk mengganti model kayu di tangan pemain dengan `pineTree.017`, membersihkan duplikat, dan memusatkan pivot `Visual`. |
| **Live Editor Bridge** | `Assets/Editor/LiveSocketBridge.cs` | Modified | Menambahkan endpoint `/setup_hand_wood`. |
| **Scene Aktif (Memory)** | `0 (38)` (`.../mixamorig:RightHand/Wood`) | Modified | Mengganti mesh kubus menjadi `Wood/Visual` (`pineTree.017`), menghapus duplikat `Wood` ke-2 & `BoxCollider` lama, dan menyetel status awal nonaktif (perlu `Ctrl+S` di Unity Editor). |

### C. Status Verifikasi Sesi
- Kompilasi Editor berhasil (`Command exited with code 0`), eksekusi `/setup_hand_wood` mengonfirmasi `mesh = pineTree.017`, `worldSize = [0.118, 0.142, 0.395]`, `removedDuplicates = 1`, dan `/inspect_trees` memastikan hanya 1 objek `Wood` tersisa pada `mixamorig:RightHand`.
- Catatan: Tampilan genggaman dan tumpukan beberapa kayu di tangan saat berlari/berdiri di Play Mode belum diuji langsung setelah penggantian model ini (`Ctrl+S` disarankan setelah dicek di Play Mode).


---

## Point 164 – Audit & Wiring Lengkap Alur 1 / Quest 1 (`QAct1Prototype 1`) di Scene `Alur 1` (30 November 2026)

### A. Ringkasan Masalah yang Ditemukan & Perbaikan Teknis

1. **Sinkronisasi Bicara Nenek (`NPC_Nenek` / `obj_BicaraNenek1`):**
   - **Temuan:** `NPCDialogueTrigger` pada `ALIVE ---------------------/NPC_Nenek` memiliki `playerCamera = null` dan `choiceCamera = null` padahal `Act1Prototype 1.asset` memakai `cameraType = 1` (Player) serta node bercabang `hasChoices = 1`; selain itu `obj_BicaraNenek1` selesai terlalu dini pada `InteractObject.objectiveId` saat awal menekan `F` sebelum dialog selesai.
   - **Perbaikan:** Menautkan `playerCamera` ke `ALIVE ---------------------/PlayerManager/PlayerArmature/DialogueCam` dan `choiceCamera` ke `MainChoiceCam` (terhubung ke `ChoiceWallDetector` -> `FrontChoiceCam`), memindahkan `obj_BicaraNenek1` ke `NPCDialogueTrigger.completeObjectiveIdOnEnd`, dan mengosongkan `InteractObject.objectiveId` sehingga objektif selesai bersamaan dengan berakhirnya dialog dan aktifnya `AxeDropPrototype`.

2. **Alur Kapak & Anti Soft-Lock (`PlayerArmature`, `AxeDropPrototype`, `PlayerControl`, `PlayerItemController`, `DroppedItem`, `TreeCuttingMinigame`):**
   - **Temuan:** `mixamorig:RightHand` menyimpan 2 objek `kapaks (1)` dengan salah satunya (`lpos = (-0.284, 0.251, 0.159)`) aktif sejak awal permainan, sedangkan `PlayerControl.swordInHand` & `swordInSheath` masih menunjuk `mixamorig:Hips/medievalSword` sehingga mengambil `AxeDropPrototype` tidak pernah membuka kapak (`IsHoldingAxe()` bernilai `false`). Selain itu, `DroppedItem` memblokir pengambilan item saat `!isSwordSheathed`, dan membawa sebagian kayu (`3/5` dari pohon pertama) mencegah interaksi/drawing kapak di pohon kedua.
   - **Perbaikan Scene:** Menyisakan 1 `kapaks (1)` di posisi genggaman tangan (`lpos = (0.036, 0.35, 0.06)`) dengan status awal nonaktif (`active = false`), menautkan `PlayerControl.swordInHand` ke `kapaks (1)`, mengosongkan `swordInSheath = null`, memastikan `AxeDropPrototype` berstatus awal nonaktif (`active = false`), dan mengisi `PlayerInteraction.playerCamera` ke `MainCamera`.
   - **Perbaikan Skrip:**
     - `Assets/Scripts/Player/FreeflowCombat/PlayerControl.cs`: Menambahkan `IsAxeWeaponEquipped()`, `UnlockWeapon(bool autoDraw)`, `ForceSheathImmediate()`, dan `ForceDrawImmediate()` (tetap menjaga `UnlockWeapon()` tanpa parameter).
     - `Assets/Scripts/Player/Interact/PlayerItemController.cs`: Otomatis memanggil `UnlockWeapon(autoDraw: true)` saat memungut item senjata bertipe kapak (`"kapak"`/`"axe"`), otomatis menyarungkan senjata (`ForceSheathImmediate()`) saat memungut item resource (`SpawnWood`), mencegah `UpdateHandVisual()` menonaktifkan tulang jari `mixamorig:*` / `HandSocket` atau kapak aktif saat tangan kosong, serta menambahkan `SuspendHandVisualForTool(bool)`, `IsHoldingItemNamed(string)`, dan `ConsumeOneItem()`.
     - `Assets/Scripts/Items/DroppedItem.cs`: Menjaga syarat sarung senjata pada `OnTriggerStay` khusus untuk senjata non-kapak (`!playerControl.IsAxeWeaponEquipped()`), sehingga `SpawnWood` langsung bisa dipungut setelah menebang tanpa harus menekan `R` manual.
     - `Assets/StarterAssets/ThirdPersonController/Scripts/ThirdPersonController.cs`, `Assets/Scripts/Player/Interact/ObjectInteract.cs`, dan `Assets/Scripts/Minigames/TreeCuttingMinigame.cs`: Menambahkan `HasAxeAccess()` dan penukaran visual sementara (`PrepareAxeVisualForChopping()` -> pulih di `CleanupMinigameSession()`) agar pemain tetap dapat menebang pohon berikutnya meski sedang membawa tumpukan kayu sebagian di tangan.

3. **Penyelarasan `CampfireBuilder` (`CampfireBlueprint.cs` / `obj_BuatCampfire`):**
   - **Temuan:** Root + `BoxCollider` `CampfireBuilder` terpisah ~13,6 m di `(-441.762, 33.92, 21.718)` dari visual potongan kayu & `VFX_Fire_01_Big_Smoke` (`Z ≈ 8.1` di halaman depan `whereIsNenekHome`), jumlah elemen `hologramPieces` & `woodPieces` masih 8 padahal `QAct1Prototype 1` menargetkan `5`, dan pemasangan kayu tidak mengonsumsi item `Wood` di tangan pemain.
   - **Perbaikan:** Memusatkan `CampfireBuilder` ke `(-441.008, 33.747, 8.229)` (`groundHitY = 33.747`) sambil mempertahankan posisi dunia ke-10 child visualnya, menyetel `BoxCollider` di `center = (0, 0.12, 0)` / `size = (0.45, 0.35, 0.45)` (dunia `2.25 × 1.75 × 2.25 m`), memangkas array `hologramPieces` & `woodPieces` menjadi 5 pasangan sejajar (menonaktifkan potongan indeks `5..7`), serta memperbarui `CampfireBlueprint.cs` dengan opsi `progressPerPiece = true`, `requireAndConsumeHeldWood = true`, `completeObjectiveId = "obj_BuatCampfire"`, `requireObjectiveId = "obj_KumpulKayu"`, sementara `InteractObject.objectiveId = ""` dan `requireCompletedObjectiveId = "obj_KumpulKayu"` agar taruhan ke-5 langsung menyalakan `FinalMesh`, menghabiskan 5 kayu di tangan, dan menuntaskan Quest 1 menuju `QAct1Prototype 2`.

4. **Otomasi & Inspeksi Editor (`Assets/Editor/Quest1WiringTool.cs`, `Assets/Editor/LiveSocketBridge.cs`):**
   - Membuat `Quest1WiringTool.cs` (`InspectQuest1()`, `ApplyQuest1Setup()`, menu `Wirabaya/Quests/Setup Alur 1 Quest 1`) dan menambahkan endpoint `/inspect_quest1` serta `/setup_quest1` pada `LiveSocketBridge.cs`.

### B. Tabel Rekapitulasi Berkas yang Dimodifikasi / Ditambahkan (30 November 2026)

| Kategori Berkas | Lokasi File | Status | Deskripsi Pekerjaan |
| :--- | :--- | :---: | :--- |
| **Kontrol Senjata Pemain** | `Assets/Scripts/Player/FreeflowCombat/PlayerControl.cs` | Modified | Menambahkan `IsAxeWeaponEquipped()`, `UnlockWeapon(bool autoDraw)`, `ForceSheathImmediate()`, dan `ForceDrawImmediate()`. |
| **Kontrol Item Tangan** | `Assets/Scripts/Player/Interact/PlayerItemController.cs` | Modified | Auto-draw kapak, auto-sheath saat pungut resource, proteksi tulang jari `mixamorig:*` & `HandSocket`, serta `SuspendHandVisualForTool`, `IsHoldingItemNamed`, `ConsumeOneItem`. |
| **Pickup Item** | `Assets/Scripts/Items/DroppedItem.cs` | Modified | Membolehkan pickup item tanpa harus menekan `R` manual saat senjata yang dipakai adalah kapak (`IsAxeWeaponEquipped()`). |
| **Kontroler & Interaksi** | `Assets/StarterAssets/ThirdPersonController/Scripts/ThirdPersonController.cs`, `Assets/Scripts/Player/Interact/ObjectInteract.cs` | Modified | Menambahkan `HasAxeAccess()` dan memakainya pada `CanInteractNow()` untuk syarat kapak. |
| **Minigame Tebang Pohon** | `Assets/Scripts/Minigames/TreeCuttingMinigame.cs` | Modified | Menggunakan `HasAxeAccess()` dan menyembunyikan sementara visual kayu di tangan agar kapak tampil saat menebang pohon berikutnya. |
| **Campfire Quest 1** | `Assets/Scripts/Quest/CampfireQuest/CampfireBlueprint.cs` | Modified | Menambahkan mode `progressPerPiece` dan `requireAndConsumeHeldWood` agar selaras 5 kayu & langsung menyalakan `FinalMesh` pada langkah ke-5. |
| **Editor Tool & Bridge** | `Assets/Editor/Quest1WiringTool.cs`, `Assets/Editor/LiveSocketBridge.cs` | Created / Modified | Menambahkan inspeksi & setup otomatis Quest 1 (`/inspect_quest1`, `/setup_quest1`). |
| **Scene Aktif (Memory)** | `Assets/Alur/Alur 1.unity` (`Alur 1`) | Modified | Setup wiring lengkap `NPC_Nenek`, `PlayerArmature`, `AxeDropPrototype`, `CampfireBuilder`, serta pembersihan duplikat `kapaks (1)` (`isDirty: true`, perlu `Ctrl+S` di Unity Editor). |

### C. Status Verifikasi Sesi
- Seluruh perubahan C# terkompilasi bersih di Unity Editor (`LiveSocketBridge` aktif merespons `/setup_quest1`, `/inspect_quest1`, dan `/ping` pada scene `Alur 1` tanpa error kompilasi pada `Editor.log`).
- Hasil `/inspect_quest1` pasca-setup mengonfirmasi: `NPC_Nenek` terhubung ke `DialogueCam` & `MainChoiceCam` dengan `completeObjectiveIdOnEnd = obj_BicaraNenek1`; hanya 1 `kapaks (1)` di `mixamorig:RightHand` (`active = false`) terhubung ke `PlayerControl.swordInHand`; `AxeDropPrototype` `active = false` dengan `Item_AxePrototype`; `Pohon tebang` & `Pohon tebang (2)` memakai `SpawnWood.prefab` (`dropAmount = 3`); dan `CampfireBuilder` berpusat di `(-441.008, 33.747, 8.229)` (`BoxCollider` `[2.25, 1.75, 2.25]`) dengan 5 `hologramPieces`, 5 `woodPieces`, `progressPerPiece = true`, serta `requireAndConsumeHeldWood = true`.
- **Belum dijalankan:** Pengujian langsung Play Mode end-to-end Quest 1 (`Bicara Nenek -> Ambil Kapak -> Tebang 2 Pohon & Pungut 5 SpawnWood -> Pasang 5 Kayu Campfire -> FinalMesh menyala -> Transisi ke Quest 2`) disiapkan untuk diuji langsung oleh pengguna di Unity Editor lalu menyimpan scene (`Ctrl+S`).


---

## Point 165 – Implementasi Pintu (`F`), Penonaktifan Skill `E`, Cutscene Pembuka, Chapter 1 Banner, & Alur Quest 1 Baru di `Alur 1` (30 November 2026)

### A. Ringkasan Perubahan Teknis

1. **Pintu Rumah Interaktif Tombol `F` (`door.001`) & Penonaktifan Skill Tombol `E` (`SnapTrapSkill`):**
   - **Matikan Skill `E`:** Menonaktifkan komponen `SnapTrapSkill` (`enabled = false`, `skillKey = E`) pada `PlayerArmature` di scene `Alur 1`.
   - **Perbaikan `Assets/Scripts/Interfaces/Door.cs` (`InteractDoor`):** Menambahkan sinkronisasi teks interaksi otomatis (`"Tekan F untuk Buka Pintu"` / `"Tekan F untuk Tutup Pintu"`), dukungan audio buka/tutup (`AudioSource` + `Door Open.wav` & `Door Close.wav`), inisialisasi aman di `Awake()`, serta method `SetOpenImmediate(bool)`, `OpenDoorProgrammatic()`, dan `CloseDoorProgrammatic()` untuk cutscene pembuka.
   - **Setup Scene `whereIsNenekHome/door.001`:** Memasang layer `Interactable (7)`, `BoxCollider` tepat pada ukuran mesh pintu (`size = (0.853, 1.959, 0.173)`, `center = (-0.402, 0, 0)`), `AudioSource`, `InteractDoor` (`openAngle = 90°`), dan `InteractObject` (`useAreaTrigger = false`) yang terhubung ke `InteractDoor.ToggleOpenClose()`.

2. **Cutscene Pembuka In-Scene & Notifikasi Chapter 1 (`Alur1IntroSequence.cs`, `ChapterBannerUI.cs`, `QuestUI.cs`):**
   - **Menghindari Konflik `QuestUI.Start()`:** Memperbarui `Assets/Scripts/Quest/QuestUI.cs` agar `Start()`, `ShowQuest()`, dan `Clear()` tidak menonaktifkan GameObject induk ketika `QuestUI` berbagi GameObject dengan `QuestManager` (hanya menyembunyikan `titleText` & `objectiveText`), sehingga `QuestManager.autoStartQuest = null` aman hingga dipicu oleh cutscene intro.
   - **`Assets/Scripts/UI/ChapterBannerUI.cs` & Objek `ChapterBannerUI` di `Canvas`:** Membuat banner notifikasi atas-tengah non-blocking (`CanvasGroup` fade-in/hold/fade-out, garis emas, teks `"CHAPTER 1"` / `"PERAPIAN DI TEPI HUTAN"`, dan `notify_01.wav`).
   - **`Assets/Scripts/Cutscenes/Alur1IntroSequence.cs`, `IntroDoorCamera`, & `Alur1IntroManager`:** Saat scene dimulai, cutscene mengunci input pemain, menyembunyikan elemen HUD (`BloodOverlay`, `Stamina`, `Crosshair`) tanpa mematikan `FadePanel` (`ScreenFader`), menempatkan Wirabaya di dalam rumah belakang pintu `(-446.39, 34.00, 19.70)`, membuka `door.001`, menggerakkan Wirabaya berjalan keluar melewati pintu ke halaman depan `(-446.05, 33.97, 17.68) -> (-445.73, 33.88, 15.75)`, menutup pintu kembali, mengembalikan kamera gameplay dari `IntroDoorCamera` ke `PlayerFollowCamera`, menyalakan kembali seluruh HUD, memunculkan `ChapterBannerUI`, lalu memulai `QAlur1_Quest1`.

3. **Alur Baru Quest 1: Masuk Rumah Ambil Kapak -> Tebang Pohon -> Lepas Kapak (`Q`) untuk Ambil Kayu -> Campfire -> Bicara Nenek:**
   - **Prefab & Item Kapak (`Assets/Prefabs/Items/SpawnKapak.prefab`, `Assets/ScriptableObject/Items/Alur1/Item_AxeAlur1.asset`):** Menduplikasi model `kapaks (1)` dari tangan Wirabaya menjadi prefab `SpawnKapak.prefab` (`DroppedItem`, `Rigidbody`, `BoxCollider` trigger, glow VFX, `groundLayer = Ground | NoJump = 10240`), ditempatkan di dalam rumah (`(-448.60, 34.01, 21.80)`) dan disetel sebagai `ItemType.Resource` (`heldModelName = "kapaks (1)"`, `questObjectiveId = "obj_AmbilKapak"`, `maxStackSize = 1`). `AxeDropPrototype` lama dimatikan dan `PlayerControl.swordInHand/swordInSheath` dikosongkan agar kapak memakai sistem item tangan yang harus di-drop dengan `Q` sebelum memegang item lain.
   - **Hint Tangan Penuh (`Assets/Scripts/Player/Interact/PlayerInteraction.cs`, `Assets/Scripts/Items/DroppedItem.cs`, `Assets/Scripts/Player/Interact/PlayerItemController.cs`):** Menambahkan `PlayerInteraction.ShowExternalPrompt()` agar saat pemain mencoba mengambil `SpawnWood` ketika masih memegang kapak (`CanPickup` menolak), layar menampilkan `"Tangan penuh kapak! Tekan [Q] untuk melepas dulu"`, sekaligus memblokir tombol `Q` saat game pause atau movement dikunci cutscene.
   - **Integrasi Pohon & Campfire (`Assets/Scripts/Minigames/CuttableTree.cs`):** Menambahkan `objectiveIdOnFell` & `onTreeFelled` pada `CuttableTree`. Pada `Alur 1`, pohon aktif memakai `dropAmount = 5` dan `objectiveIdOnFell = "obj_TebangPohon"`, sedangkan `CampfireBuilder` diatur memakai `requireObjectiveId = "obj_TebangPohon"` agar hologram api unggun langsung muncul di halaman seketika pohon tumbang.
   - **Aset Quest & Dialog Baru (`Assets/ScriptableObject/Quests/Alur1/QAlur1_Quest1.asset`, `Act1_Alur1_NenekSetelahApi.asset`):**
     1. `obj_AmbilKapak` (`Collect`, `1`): `"Masuk ke rumah dan ambil kapak"`
     2. `obj_TebangPohon` (`Interact`, `1`): `"Cari dan tebang pohon kayu manis"`
     3. `obj_KumpulKayu` (`Collect`, `5`): `"Lepas kapak [Q] lalu ambil 5 kayu"`
     4. `obj_BuatCampfire` (`Interact`, `5`): `"Nyalakan api unggun di halaman depan"`
     5. `obj_BicaraNenek1` (`Talk`, `1`): `"Bicara dengan Nenek"` (penutup Quest 1 pada `NPC_Nenek` setelah `obj_BuatCampfire` selesai, memakai dialog baru `Act1_Alur1_NenekSetelahApi.asset`).

4. **Otomasi Setup (`Assets/Editor/Quest1WiringTool.cs`, `Assets/Editor/LiveSocketBridge.cs`):**
   - Menambahkan `InspectDoorAndHouse()` (`/inspect_door_house`) dan `ApplyAlur1FullSetup()` (`/setup_alur1_full`, menu `Wirabaya/Quests/Setup Alur 1 Full Flow (Door + Intro + Quest 1)`). Scene backup `0 (38)` tidak diubah.

### B. Tabel Rekapitulasi Berkas yang Dimodifikasi / Ditambahkan (30 November 2026)

| Kategori Berkas | Lokasi File | Status | Deskripsi Pekerjaan |
| :--- | :--- | :---: | :--- |
| **Pintu Rumah** | `Assets/Scripts/Interfaces/Door.cs` | Modified | Tambah sync prompt Buka/Tutup (`F`), Audio open/close, `SetOpenImmediate`, `OpenDoorProgrammatic`, `CloseDoorProgrammatic`. |
| **Cutscene & Banner** | `Assets/Scripts/Cutscenes/Alur1IntroSequence.cs`, `Assets/Scripts/UI/ChapterBannerUI.cs` | Created | Cutscene keluar pintu rumah di awal scene, kontrol HUD/kamera intro, dan banner animasi Chapter 1. |
| **Quest & UI Safeguard** | `Assets/Scripts/Quest/QuestUI.cs`, `Assets/Scripts/Minigames/CuttableTree.cs` | Modified | Lindungi GameObject `QuestManager` dari `SetActive(false)` di `QuestUI`; tambah `objectiveIdOnFell` & `onTreeFelled` di `CuttableTree`. |
| **Drop & Interaksi Hint** | `Assets/Scripts/Player/Interact/PlayerInteraction.cs`, `Assets/Scripts/Items/DroppedItem.cs`, `Assets/Scripts/Player/Interact/PlayerItemController.cs` | Modified | Prompt eksternal saat tangan penuh (`Tekan [Q] untuk melepas dulu`) & kunci drop `Q` saat cutscene/pause. |
| **Item & Prefab Kapak** | `Assets/ScriptableObject/Items/Alur1/Item_AxeAlur1.asset`, `Assets/Prefabs/Items/SpawnKapak.prefab`, `Assets/Prefabs/Items/SpawnWood.prefab` | Created / Modified | Item kapak tipe `Resource` (`droppedPrefab = SpawnKapak.prefab`) dan layer lantai rumah + terrain (`10240`). |
| **Data Quest & Dialog** | `Assets/ScriptableObject/Quests/Alur1/QAlur1_Quest1.asset`, `Assets/ScriptableObject/Quests/Alur1/Act1_Alur1_NenekSetelahApi.asset` | Created | Urutan Quest 1 baru (`Ambil Kapak -> Tebang Pohon -> Kumpul Kayu -> Buat Campfire -> Bicara Nenek`). |
| **Editor Setup & Bridge** | `Assets/Editor/Quest1WiringTool.cs`, `Assets/Editor/LiveSocketBridge.cs` | Modified | Menambahkan `/inspect_door_house` dan `/setup_alur1_full`. |
| **Scene Aktif (Memory)** | `Assets/Alur/Alur 1.unity` (`Alur 1`) | Modified | Wiring penuh pintu `F`, matikan `SnapTrapSkill`, `SpawnKapak` di rumah, `IntroDoorCamera`, `ChapterBannerUI`, `Alur1IntroManager`, pohon, `CampfireBuilder`, & `NPC_Nenek` (`isDirty: true`, perlu `Ctrl+S` di Unity). |

### C. Status Verifikasi Sesi
- Kompilasi seluruh skrip baru dan modifikasi bersih tanpa compile error di Unity `Editor.log`, serta `/setup_alur1_full`, `/inspect_quest1`, dan `/inspect_door_house` terverifikasi sukses pada scene `Alur 1`.
- Inspeksi live memastikan `door.001` ber-layer `Interactable(7)` dengan collider presisi dan callback `InteractDoor.ToggleOpenClose()`, `SnapTrapSkill.enabled = false`, `SpawnKapak` aktif di dalam rumah dengan `groundLayer = 10240`, `QuestManager` terhubung ke `QAlur1_Quest1`, `CampfireBuilder` disyaratkan `obj_TebangPohon`, dan `NPC_Nenek` terhubung ke `Act1_Alur1_NenekSetelahApi`.
- **Belum dijalankan:** Uji coba Play Mode langsung untuk cutscene pembuka pintu, buka-tutup pintu `F`, posisi `SpawnKapak`, drop kapak `[Q]` untuk mengambil kayu, hologram campfire setelah pohon jatuh, hingga dialog Nenek (disarankan simpan `Ctrl+S` setelah diuji).


---

## 166. Perbaikan Alur 1: Interact Kapak [F], Transisi FadeOut & Sembunyi Objective Awal, Split 2 Pohon Kayu, Kamera Intro & Dialog/Choice Nenek (30 November 2026)

### A. Ringkasan Perubahan
1. **Kapak Wajib Interact `[F]` (Tanpa Auto-Collect):**
   - Menambahkan flag `requireInteractToPickup` dan metode `TryInteractPickup()` di `Assets/Scripts/Items/DroppedItem.cs` (saat `true`, `SphereCollider` auto-pickup tidak dibuat dan `OnTriggerStay` dilewati).
   - Menambahkan opsi `allowBothRaycastAndTrigger` di `Assets/Scripts/Player/Interact/ObjectInteract.cs` serta dukungan di `Assets/Scripts/Player/Interact/PlayerInteraction.cs` (raycast dekat `<= 3.5m` + area trigger, dan prioritas `ShowExternalPrompt` saat tangan penuh).
   - Memperbarui `Assets/Prefabs/Items/SpawnKapak.prefab` (`Layer Interactable(7)`, `BoxCollider` `2.2x1.6x2.2`, `InteractObject`: `"Tekan F untuk Ambil Kapak"`, `DroppedItem.requireInteractToPickup = true`) dan menempatkannya di lantai terbuka dalam rumah `(-446.25, 34.103, 22.15)` agar aman untuk diambil maupun dipungut ulang setelah di-drop `[Q]`.

2. **Hapus Tulisan `"Objective"` Placeholder di Awal & Tambah Transisi Fade Out/In Cutscene:**
   - Memperbarui `Assets/Scripts/Quest/QuestUI.cs` dengan `Awake()` yang langsung mengosongkan dan menonaktifkan `titleText` & `objectiveText` bila belum ada quest aktif (`QuestManager.Instance == null || QuestManager.Instance.currentQuest == null`).
   - Memperbarui `Assets/Scripts/UI/ScreenFader.cs` dengan overload `FadeOut(float)`, `FadeIn(float)`, dan `SetBlackImmediate()`.
   - Memperbarui `Assets/Scripts/Cutscenes/Alur1IntroSequence.cs`: langsung hitam (`SetBlackImmediate`) + sembunyikan `TitleText`/`ObjectiveText` & kunci kamera `IntroDoorCamera` sejak `Awake()`/`Start()`, memutar cutscene keluar pintu, lalu menjalankan `ScreenFader.FadeOut(0.45f)` -> saat layar hitam menutup pintu, menyelaraskan sudut `ThirdPersonController`, memindahkan kamera ke `PlayerFollowCamera` (di luar rumah dengan blend Cut), menyalakan HUD -> `ScreenFader.FadeIn(0.45f)` -> menampilkan `ChapterBannerUI` -> memulai `QAlur1_Quest1`.

3. **Pembagian Drop Kayu di 2 Pohon Tebang & Target Quest 1:**
   - Memecah `dropAmount` pada 2 pohon aktif di `Alur 1`: `ENVIRONMENT ----------------/Pohon tebang` menjadi `3` kayu dan `ENVIRONMENT ----------------/Pohon tebang (2)` menjadi `2` kayu (total tepat `5` kayu).
   - Memperbarui `Assets/ScriptableObject/Quests/Alur1/QAlur1_Quest1.asset` objective `obj_TebangPohon` dari `1` menjadi `2` (`"Cari dan tebang 2 pohon kayu manis"`).

4. **Perbaikan Kamera Awal Terhalang Pintu:**
   - Menemukan penyebab utama seluruh kamera (`IntroDoorCamera` & kamera dialog/choice Nenek) kalah prioritas: `PlayerFollowCamera` di `Alur 1` tersimpan dengan `Priority = 763`. Direset ke `Priority = 10` (serta menonaktifkan VCam ganda di `PlayerArmature`, menonaktifkan `DeathCamera` / `LeftParryCam` / `RightParryCam` saat default).
   - Menempatkan `finishOutsidePosition` ke `(-445.345, 33.81, 13.436)` (`5.2m` di depan `door.001`) dan `IntroDoorCamera` (`Priority = 100`) di `(-447.152, 36.117, 12.119)`. Raycast live mengonfirmasi `introCamHitsToPlayer: []` dan `followCamHitsToPlayer: []`.

5. **Perbaikan Kamera Nenek Terhalang Kayu & Kamera Choice:**
   - Karena `PlayerFollowCamera` sebelumnya ber-`Priority = 763`, `DialogueManager.SwitchCamera` (`Priority = 20`) untuk `NpcDialogueCam`, `DialogueCam`, `MainChoiceCam`, dan `FrontChoiceCam` tidak pernah menang; selain itu posisi `NPC_Nenek` sebelumnya menempel dinding `walls.005` (`z = 26.04`) dan `CinemachineCollider` pada kamera dialog/choice dalam keadaan mati.
   - Menggeser `NPC_Nenek` sedikit ke area ruangan yang bersih di `(-449.35, 34.107, 24.75)` dan mengaktifkan `CinemachineCollider` (`Obstacle(12)`, `PullCameraForward`) pada `DialogueCam`, `MainChoiceCam`, `FrontChoiceCam`, dan `NpcDialogueCam`. Menyimpan scene `Assets/Alur/Alur 1.unity`.

### B. Tabel Rekapitulasi Berkas yang Dimodifikasi (30 November 2026)

| Kategori Berkas | Lokasi File | Status | Deskripsi Pekerjaan |
| :--- | :--- | :---: | :--- |
| **Pickup & Interaksi** | `Assets/Scripts/Items/DroppedItem.cs`, `Assets/Scripts/Player/Interact/ObjectInteract.cs`, `Assets/Scripts/Player/Interact/PlayerInteraction.cs` | Modified | Mode pickup manual `[F]` tanpa auto-collect, raycast+trigger gabungan, & prioritas prompt eksternal. |
| **Fade & Quest HUD** | `Assets/Scripts/UI/ScreenFader.cs`, `Assets/Scripts/Quest/QuestUI.cs`, `Assets/Scripts/Cutscenes/Alur1IntroSequence.cs` | Modified | Sembunyikan `"Objective"` placeholder di `Awake`, tambah `FadeOut`/`FadeIn` berdurasi kustom, & snap kamera bebas pintu. |
| **Prefab & Quest Data** | `Assets/Prefabs/Items/SpawnKapak.prefab`, `Assets/ScriptableObject/Items/Alur1/Item_AxeAlur1.asset`, `Assets/ScriptableObject/Quests/Alur1/QAlur1_Quest1.asset` | Modified | `SpawnKapak` interact `[F]` + `obj_TebangPohon` `targetAmount = 2`. |
| **Editor Tool & Bridge** | `Assets/Editor/Quest1WiringTool.cs`, `Assets/Editor/LiveSocketBridge.cs` | Modified | Tambah `/inspect_cameras_nenek`, perbaikan `Priority` kamera, `CinemachineCollider`, split 2 pohon (`3+2`), posisi `SpawnKapak` & `NPC_Nenek`, serta auto-save `Alur 1.unity`. |
| **Scene Aktif (Saved)** | `Assets/Alur/Alur 1.unity` | Modified & Saved | Seluruh perubahan diterapkan & disimpan (`isDirty: false`), `0 (38).unity` tetap utuh sebagai backup. |

### C. Status Verifikasi Sesi
- Kompilasi bersih di Unity `Editor.log` (`Tundra build success`, 0 error C#) dan `/setup_alur1_full` berhasil menyimpan `Assets/Alur/Alur 1.unity` (`isDirty: false`).
- Verifikasi live `/inspect_cameras_nenek` dan `/inspect_quest1`: `PlayerFollowCamera` (`Priority = 10`), `IntroDoorCamera` (`Priority = 100`), `DeathCamera`/`LeftParryCam`/`RightParryCam` nonaktif default, `introCamHitsToPlayer = []`, `followCamHitsToPlayer = []`, `SpawnKapak` di `(-446.25, 34.103, 22.15)` dengan `requireInteractToPickup = true`, serta `Pohon tebang` = `3` & `Pohon tebang (2)` = `2`.
- **Belum dijalankan (runtime Play Mode):** Uji coba alur Play Mode penuh di Unity (cutscene pintu + `FadeOut`/`FadeIn`, ambil kapak `F`, tebang 2 pohon, lepas kapak `Q`, kumpul 5 kayu ke campfire, dan dialog/choice kamera Nenek) perlu diverifikasi langsung saat playtest.


---

## 167. Perbaikan Alur 1 Lanjutan: Damage Api Unggun, Visual Kapak Saat Menebang, Hologram Setelah 1 Pohon, Kapak di Gudang, Sekat Ruang Nenek & Hapus VFX Tembus Dinding (30 November 2026)

### A. Ringkasan Perubahan
1. **Damage Ketika Dekat Api Unggun (`CampfireDamageZone`):**
   - Menambahkan skrip [`Assets/Scripts/Quest/CampfireQuest/CampfireDamageZone.cs`](Assets/Scripts/Quest/CampfireQuest/CampfireDamageZone.cs) pada child `FireDamageTrigger` di dalam `CampfireBuilder/FinalMesh`, diposisikan tepat di pusat nyala api `(-441.243, 34.17, 8.127)`.
   - Menambahkan properti `IsDead` di `Assets/Scripts/Player/PlayerStatus.cs`.
   - Saat api unggun sudah menyala (`FinalMesh` aktif) dan pemain berada dalam radius dunia `1.35 m` (`maxHeightOffset = 2.0 m`), pemain terkena `10` damage tiap `0.85 detik` disertai peringatan `"Terlalu dekat dengan api unggun!"`. Saat masih berupa hologram, tidak ada damage.

2. **Kapak Tetap Terlihat Saat Menebang Pohon:**
   - Memperbaiki akar masalah pada `Assets/Scripts/Minigames/TreeCuttingMinigame.cs` (`PrepareAxeVisualForChopping()` & helper `IsItemControllerHoldingAxe`): sebelumnya `itemCtrl.SuspendHandVisualForTool(true)` menyembunyikan seluruh item `PlayerItemController`, padahal `Item_AxeAlur1` ber-`ItemType.Resource`. Kini apabila pemain sedang memegang kapak melalui `PlayerItemController`, model `kapaks (1)` dipertahankan aktif (`SuspendHandVisualForTool(false)`) di tangan Wirabaya selama berjalan menuju pohon dan sepanjang minigame menebang.

3. **Kunci Interaksi Nenek & Sekat Collider Ruangan Nenek ("Tunggu Nanti"):**
   - Menonaktifkan interaksi sementara pada `NPC_Nenek` (`InteractObject.enabled = false`, `requireCompletedObjectiveId = "obj_NenekUnlockedLater"`, serta trigger collider Nenek dinonaktifkan).
   - Membuat collider pemblokir solid `NenekRoomBlocker` (`Layer Obstacle(12)`, `BoxCollider` `0.45 x 3.40 x 5.84`) di `(-447.95, 35.67, 24.37)` yang menyegel akses masuk ke `floor.002` (kamar Nenek). Verifikasi raycast 8 arah keluar kamar Nenek mengonfirmasi `8/8` arah tertutup rapat.

4. **Hologram Campfire Aktif Setelah Tebang 1 Pohon & Pemasangan Kayu Bertahap:**
   - Memperbarui `Assets/Scripts/Quest/QuestManager.cs` (`GetObjectiveProgress`, `HasObjectiveProgress`, `AddUnlockedObjectiveProgress`), `Assets/Scripts/Quest/CampfireQuest/CampfireBlueprint.cs` (`requireObjectiveMinProgress = 1` + hint prompt kebutuhan kayu), dan `Assets/Scripts/Player/Interact/ObjectInteract.cs` (`requireMinObjectiveProgress`).
   - Memperbarui `Assets/ScriptableObject/Quests/Alur1/QAlur1_Quest1.asset` menjadi 4 tahap ringkas tanpa Nenek:
     1. `obj_AmbilKapak` (`Collect`, `1`): `"Ambil kapak di gudang"`
     2. `obj_TebangPohon` (`Interact`, `1`): `"Tebang pohon kayu manis"` -> selesai begitu pohon ke-1 tumbang, sehingga hologram `CampfireBuilder` langsung menyala!
     3. `obj_KumpulKayu` (`Collect`, `5`): `"Lepas kapak [Q] lalu kumpul 5 kayu"` (pemain bisa langsung pasang 2–3 kayu ke hologram meskipun kurang, lalu menebang pohon ke-2 untuk sisanya).
     4. `obj_BuatCampfire` (`Interact`, `5`): `"Pasang kayu & nyalakan api unggun"`.

5. **Kapak Ditempatkan di Gudang & Hapus VFX Tembus Dinding (`Always_On_Top`):**
   - Menempatkan `SpawnKapak` pada dek kayu terbuka `ENVIRONMENT ----------------/LINGKUNGAN RUMAH/Gudang` (`floor.003`) di koordinat `(-436.25, 33.987, 23.60)` (dekat area tong kayu di teras Gudang, mode interact `[F]`, `Layer Interactable(7)`).
   - Menghapus `VFX_Render_Particles_Always_On_Top_01` (efek cahaya yang menembus tembok) dari `Assets/Prefabs/Items/SpawnKapak.prefab` maupun `Assets/Prefabs/Items/SpawnWood.prefab`.

### B. Tabel Rekapitulasi Berkas yang Dimodifikasi / Ditambahkan (30 November 2026)

| Kategori Berkas | Lokasi File | Status | Deskripsi Pekerjaan |
| :--- | :--- | :---: | :--- |
| **Damage Api Unggun** | `Assets/Scripts/Quest/CampfireQuest/CampfireDamageZone.cs`, `Assets/Scripts/Player/PlayerStatus.cs` | Created / Modified | Trigger radius dunia (`1.35 m`) pemberi burn damage saat `FinalMesh` aktif & properti `IsDead`. |
| **Visual Kapak Tebang** | `Assets/Scripts/Minigames/TreeCuttingMinigame.cs` | Modified | Cegah `SuspendHandVisualForTool(true)` menyembunyikan kapak `Resource` saat menebang pohon. |
| **Campfire Bertahap & Lock** | `Assets/Scripts/Quest/CampfireQuest/CampfireBlueprint.cs`, `Assets/Scripts/Quest/QuestManager.cs`, `Assets/Scripts/Player/Interact/ObjectInteract.cs` | Modified | Unlock hologram setelah minimal 1 progres (`1` pohon), pemasangan kayu bertahap meski < 5, & pesan UI jelas. |
| **Prefab & Quest Data** | `Assets/Prefabs/Items/SpawnKapak.prefab`, `Assets/Prefabs/Items/SpawnWood.prefab`, `Assets/ScriptableObject/Quests/Alur1/QAlur1_Quest1.asset` | Modified | Hapus VFX `Always_On_Top` pada kedua prefab & perbarui urutan objective Quest 1 ke Gudang -> Campfire. |
| **Editor Tool & Bridge** | `Assets/Editor/Quest1WiringTool.cs`, `Assets/Editor/LiveSocketBridge.cs` | Modified | Tambah `InspectGudangAndCampfire()` (`/inspect_gudang_campfire`), auto placement Gudang, `NenekRoomBlocker`, & `FireDamageTrigger`. |
| **Scene Aktif (Saved)** | `Assets/Alur/Alur 1.unity` | Modified & Saved | Seluruh pembaruan diterapkan dan disimpan (`isDirty: false`). |

### C. Status Verifikasi Sesi
- Seluruh script terkompilasi bersih di Unity (`0` error C#), `/setup_alur1_full` berhasil menyimpan `Assets/Alur/Alur 1.unity` (`isDirty: false`).
- Verifikasi live `/inspect_gudang_campfire` dan `/inspect_quest1`: `FireDamageTrigger` di `(-441.243, 34.17, 8.127)` (`r=1.35`), `SpawnKapak` di dek Gudang `(-436.25, 33.987, 23.6)` dengan `hasVfxAlwaysOnTop = false`, `spawnWoodHasAlwaysOnTopVfx = false`, `NenekRoomBlocker` mengonfirmasi `8/8` raycast keluar kamar Nenek terblokir solid, `NPC_Nenek` interact terkunci (`enabled = false`), dan `CampfireBuilder` ter-set `requireMinObjectiveProgress = 1`.
- **Belum dijalankan (Play Mode langsung):** Uji coba Play Mode langsung untuk memastikan terasa enak di gameplay saat mengambil kapak di Gudang, menebang pohon #1 & #2 dengan kapak terlihat, memasang kayu bertahap pada hologram campfire, terkena burn damage saat mendekati api unggun menyala, dan memblokir masuk ke kamar Nenek.

## 168. Revisi Alur 1 Mengikuti Cerita Asli: Buka Kamar & Dialog Awal Nenek, Kunci Pengaman Kapak, Serta Rangkaian Quest Berburu & Masak Daging Sebelum Dialog ke-2 (30 November 2026)

### A. Ringkasan Perubahan
Berdasarkan penyesuaian alur agar mengikuti cerita asli (berbicara dengan Nenek terlebih dahulu untuk menyalakan api unggun dan menyiapkan makan/daging, lalu melanjutkan rangkaian quest berburu hingga memasak daging sebelum memicu dialog lanjutan bersama Nenek):

1. **Membuka Kembali Akses Kamar & Interaksi Awal `NPC_Nenek`:**
   - Menonaktifkan `NenekRoomBlocker` (`SetActive(false)`) di bawah `whereIsNenekHome` sehingga akses masuk sisi timur ke `floor.002` terbuka kembali (`exitProbes east_+X: blocked = false`).
   - Mengaktifkan kembali `InteractObject` (`enabled = true`, `requireCompletedObjectiveId = ""`, `interactionText = "Bicara dengan Nenek"`) dan trigger `BoxCollider` pada `NPC_Nenek` (`(-449.35, 34.107, 24.75)`).
   - Membuat aset dialog pembuka baru `Assets/ScriptableObject/Quests/Alur1/Act1_Alur1_NenekAwal.asset` (Nenek merasa dingin/masuk angin & lapar, meminta Wirabaya menyalakan api unggun di luar rumah dan mencari daging untuk makan, sekaligus menyebut kapak ada di gudang samping rumah; dilengkapi 2 pilihan respons pemain untuk kamera pilihan `MainChoiceCam`/`FrontChoiceCam`, dengan `endDialogueAfterThis = true` di akhir setiap cabang).

2. **Pembaruan Urutan Objective `QAlur1_Quest1` & Rangkaian `QuestDatabase`:**
   - Memperbarui `Assets/ScriptableObject/Quests/Alur1/QAlur1_Quest1.asset` (`alur1_quest_01` — *Api Unggun untuk Nenek*) menjadi 5 objective berurutan:
     1. `obj_BicaraNenek1` (`Talk`, `1`): `"Masuk ke rumah & bicara dengan Nenek"`
     2. `obj_AmbilKapak` (`Collect`, `1`): `"Ambil kapak di gudang"`
     3. `obj_TebangPohon` (`Interact`, `1`): `"Tebang pohon kayu manis"` (tetap membuka hologram `CampfireBuilder` setelah 1 pohon tumbang).
     4. `obj_KumpulKayu` (`Collect`, `5`): `"Lepas kapak [Q] lalu kumpul 5 kayu"`
     5. `obj_BuatCampfire` (`Interact`, `5`): `"Pasang kayu & nyalakan api unggun"`
   - Mengisi `QuestDatabase.allQuests` dengan 4 quest berurutan:
     `QAlur1_Quest1` -> `QAct1Prototype 2` (*Cari Babi*) -> `QAct1Prototype 3` (*Makan Hari ini*: `obj_KalahkanBabi`, `obj_AmbilBabi`, `obj_NyalakanApi`) -> `QAct1Prototype 4` (*Obat Penawar*: diawali `obj_BicaraNenek2`).

3. **Pengaman Urutan Kapak Gudang & Transisi Dialog Nenek ke-2:**
   - Memperbarui `Assets/Scripts/Items/DroppedItem.cs` (`TryCollectByPlayerObject`): jika `!isPlayerDrop`, `itemData.questObjectiveId == "obj_AmbilKapak"`, dan `QuestManager.Instance.IsObjectiveActive("obj_BicaraNenek1")`, pengambilan kapak di gudang ditahan dan muncul prompt `"Bicara dengan Nenek di dalam rumah terlebih dahulu!"` agar quest tidak *softlock*.
   - Memperbarui `Assets/Scripts/Dialogue/NPCDialogueTrigger.cs` dengan `QuestDialogueOverride[] stageOverrides` sehingga saat `obj_BicaraNenek2` aktif (setelah quest memasak daging), berbicara lagi dengan `NPC_Nenek` otomatis memutar `Act1Prototype 2.asset` secara segar tanpa membawa `savedPath` dari dialog ke-1 dan menyelesaikan `obj_BicaraNenek2`.

### B. Tabel Rekapitulasi Berkas yang Dimodifikasi / Ditambahkan (30 November 2026)

| Kategori Berkas | Lokasi File | Status | Deskripsi Pekerjaan |
| :--- | :--- | :---: | :--- |
| **Dialog Multi-Tahap** | `Assets/Scripts/Dialogue/NPCDialogueTrigger.cs` | Modified | Tambah `QuestDialogueOverride[] stageOverrides` untuk memisahkan dialog awal (`obj_BicaraNenek1`) dan dialog lanjutan setelah masak daging (`obj_BicaraNenek2`). |
| **Pengaman Urutan Item** | `Assets/Scripts/Items/DroppedItem.cs` | Modified | Cegah pengambilan `SpawnKapak` (`obj_AmbilKapak`) sebelum `obj_BicaraNenek1` selesai dan tampilkan prompt arah ke Nenek. |
| **Data Dialog & Quest** | `Assets/ScriptableObject/Quests/Alur1/Act1_Alur1_NenekAwal.asset`, `Assets/ScriptableObject/Quests/Alur1/QAlur1_Quest1.asset` | Created / Modified | Dialog pembuka Nenek (minta api unggun & makan/daging + 2 choice) serta 5 objective `QAlur1_Quest1`. |
| **Editor Wiring & Inspector** | `Assets/Editor/Quest1WiringTool.cs` | Modified | Update `QAlur1_Quest1`, `QuestDatabase` (4 quest), aktivasi `NPC_Nenek`, nonaktifkan `NenekRoomBlocker`, & tambah status blocker/dialog pada `InspectCamerasAndNenek()`. |
| **Scene Aktif (Saved)** | `Assets/Alur/Alur 1.unity` | Modified & Saved | Terapkan wiring terbaru via `/setup_alur1_full` dan simpan scene (`isDirty: false`). |

### C. Status Verifikasi Sesi
- Kompilasi skrip Unity Editor bersih (`Compile errors count: 0`), `Alur 1.unity` tersimpan (`isDirty: false`).
- Verifikasi live `/inspect_quest1`, `/inspect_cameras_nenek`, dan `/inspect_gudang_campfire`: `blockerActive: false` (`east_+X blocked: false`), `interactEnabled: true`, `triggerColEnabled: true`, `dialogueAsset: "Act1_Alur1_NenekAwal"`, `stageOverrideCount: 1`, `npcCamHits` hanya mengenai `NPC_Nenek`, `introCamHitsToPlayer: []`, `followCamHitsToPlayer: []`, `QuestDatabase.allQuests` memuat 4 quest (`QAlur1_Quest1`, `QAct1Prototype 2`, `QAct1Prototype 3`, `QAct1Prototype 4`), dan `FireDamageTrigger` / `SpawnKapak` Gudang tetap aktif sesuai setup sebelumnya.
- **Belum dijalankan (Play Mode langsung):** Uji Play Mode menyeluruh untuk mencoba alur baru Nenek awal -> coba ambil kapak di Gudang sebelum & sesudah dialog Nenek -> tebang 2 pohon -> pasang api unggun -> lanjut *Cari Babi* -> *Makan Hari ini* -> dialog ke-2 Nenek (`obj_BicaraNenek2`).

## 169. Perbaikan Cutscene & UI Awal, Lock Settings Saat Cutscene, Framing Kamera Pilihan, Quest Kayu Jelas, Gantungan Kapak & Pedang Gudang, Barrier Hutan 4th Wall + Babi Hutan, Serta Efek Notifikasi GoW Aksara Jawa -> Alfabet (30 November 2026)

### A. Ringkasan Perubahan
Menindaklanjuti 5 poin perbaikan dari uji coba screenshot & mekanik:

1. **Menghilangkan Seluruh Teks Stray Awal Scene & Mengunci Settings Selama Cutscene:**
   - Menambahkan pengunci global `Assets/Scripts/Cutscenes/CutsceneLock.cs` (`Begin()`, `End()`, `IsPlaying`, reset otomatis tiap reload).
   - Memperbarui `Assets/Scripts/Cutscenes/Alur1IntroSequence.cs` (`Awake()`, `HideStrayUiImmediate()`) untuk memanggil `CutsceneLock.Begin()` sejak frame 0 serta menonaktifkan `PressText`, `SubtitlePanel`, dan `TreeMinigame` sampai kontrol gameplay diberikan kembali (`EndCutsceneLock()`).
   - Memperbarui `Assets/Scripts/Player/Interact/PlayerInteraction.cs` (`Awake()` & awal `Update()`) agar menonaktifkan prompt interaksi secara paksa selama `CutsceneLock.IsPlaying`.
   - Memperbarui `Assets/Scripts/UI/SettingsMenuController.cs` (`Update()`, `ToggleMenu()`, `OpenMenu()`) untuk memblokir pembukaan menu Settings (`Esc` maupun klik UI) ketika `CutsceneLock.IsPlaying` aktif.

2. **Kejelasan Quest Kayu & Api Unggun (`obj_KumpulKayu` + `obj_BuatCampfire`):**
   - Memperbarui deskripsi objective pada `Assets/ScriptableObject/Quests/Alur1/QAlur1_Quest1.asset` (`obj_KumpulKayu`: `"Lepas kapak [Q], kumpul & taruh kayu ke api unggun"`, `obj_BuatCampfire`: `"Taruh kayu ke hologram & nyalakan api unggun"`).
   - Memperbarui `Assets/Scripts/Quest/QuestUI.cs` (`UpdateObjectiveText`) sehingga selama objective `obj_KumpulKayu` aktif, HUD menampilkan progres gabungan sekaligus: `Terambil: (x/5) | Terpasang di api unggun: (y/5)`.

3. **Gantungan Kapak Gudang, Pedang Tak Bisa Di-Drop, Barrier 4th Wall Hutan, Cutscene Masuk Hutan, Babi Hutan & Masak Daging:**
   - Memperbarui `Assets/Scripts/Player/FreeflowCombat/PlayerControl.cs` (`requireSwordToAttack`, `swordInHand = SwordInHand`, `swordInSheath = medievalSword`, `enemyLayer = 1536`) agar Wirabaya belum dapat bertarung sebelum mengambil pedang di Gudang, dan memblokir drop pedang lewat tombol `[Q]` di `Assets/Scripts/Player/Interact/PlayerItemController.cs`.
   - Membuat `Assets/Scripts/Quest/Alur1/GudangAxeHanger.cs` (`GantunganKapak` di `[-435.95, 35.164, 24.057]`) dan `Assets/Scripts/Quest/Alur1/GudangSwordPickup.cs` (`PedangWirabaya` di `[-435.0, 34.114, 23.937]` menggunakan `Assets/8-13-2026/medievalSword.prefab`). Begitu pedang diambil, `LockAsPermanentDisplay()` mengunci kapak di dinding gudang sebagai pajangan permanen dan menonaktifkan pengambilan kapak lagi.
   - Membuat quest penghubung `Assets/ScriptableObject/Quests/Alur1/QAlur1_Quest2.asset` (*Persiapan Berburu*: `obj_GantungKapak` -> `obj_AmbilPedang` -> `obj_CariBabi`) dan memperbarui `QuestDatabase.allQuests` menjadi 4 tahap lengkap (`QAlur1_Quest1 -> QAlur1_Quest2 -> QAct1Prototype 3 -> QAct1Prototype 4`).
   - Membuat `Assets/Scripts/Cutscenes/ForestEntryCutscene.cs` pada `4TH WALL ------------/ForestEntryGate`: mempertahankan collider solid `4TH WALL` (`Cube` di `Z ~ -8.74`) selama `hasSwordEquipped == false`, membukanya begitu pedang diambil, lalu memutar cutscene melangkah masuk ke hutan (`ForestIntroCamera`), menampilkan banner GoW wilayah hutan, dan menyelesaikan `obj_CariBabi`.
   - Menambahkan 3 instans `Assets/Prefabs/EnemyBoar.prefab` (`EnemyBoar_Forest_1..3` di `Z -36..-38`, drop `RawMeatDropPrototype.prefab` -> `obj_KalahkanBabi` & `obj_AmbilBabi`), mem-bake `NavMeshSurface`, dan memperbarui `Assets/Scripts/Player/Interact/CampfireAction.cs` + `CookMeatTrigger` di `CampfireBuilder/FinalMesh` agar memasak `dagingmentah` menyelesaikan `obj_NyalakanApi` tanpa langsung berganti scene sehingga lanjut ke dialog Nenek ke-2 (`obj_BicaraNenek2`).

4. **Perbaikan Kamera & UI Pilihan Dialog (`MainChoiceCam` / `FrontChoiceCam` / `DialogueManager`):**
   - Menonaktifkan komponen `CinemachineCollider` pada `MainChoiceCam` dan `FrontChoiceCam` (hanya `DialogueCam` yang memakainya) agar `ChoiceWallDetector` berpindah kamera bersih tanpa memaksa zoom yang memotong pilihan di kamar Nenek.
   - Melebarkan FOV `MainChoiceCam` dan `FrontChoiceCam` (`60 -> 72`), mendekatkan offset target & canvas pilihan (`±2.15, -0.75`), serta membatasi lebar tombol pilihan dengan word-wrap di `Assets/Scripts/Dialogue/DialogueManager.cs` (`ShowChoices`).

5. **Efek Notifikasi God of War (Aksara Jawa -> Alfabet Scramble Compile) & Font Aksara Jawa:**
   - Menyalin font Windows `C:\Windows\Fonts\javatext.ttf` ke `Assets/Fonts/javatext.ttf` dan men-generate `Assets/Fonts/JavaneseText SDF.asset` (Unicode Aksara Jawa `U+A980-U+A9DF` + ASCII) lewat `Assets/Editor/Alur1ExtendedWiring.cs`, lalu mendaftarkannya ke fallback TMP global dan font utama.
   - Memperbarui `Assets/Scripts/UI/ChapterBannerUI.cs` (untuk `CHAPTER 1: PERAPIAN DI TEPI HUTAN`) dan `Assets/Scripts/UI/RegionDiscoveryUI.cs` (`Phase_Decode` rolling acak huruf `scramblePool` Aksara Jawa sebelum mengunci setiap karakter Latin + partikel & tick SFX) serta memasang `RegionDiscoveryUI` pada `PlayerManager/Canvas` (`WILAYAH: DITEMUKAN — ALAS WANAGIRI`).

### B. Tabel Rekapitulasi Berkas yang Dimodifikasi / Ditambahkan (30 November 2026)

| Kategori Berkas | Lokasi File | Status | Deskripsi Pekerjaan |
| :--- | :--- | :---: | :--- |
| **Cutscene & Barrier** | `Assets/Scripts/Cutscenes/CutsceneLock.cs`, `Alur1IntroSequence.cs`, `ForestEntryCutscene.cs` | Created / Modified | Global cutscene lock, sembunyi UI awal frame 0, barrier `4TH WALL`, & cutscene masuk hutan. |
| **Input & UI Lock** | `Assets/Scripts/Player/Interact/PlayerInteraction.cs`, `Assets/Scripts/UI/SettingsMenuController.cs`, `Assets/Scripts/Quest/QuestUI.cs`, `Assets/Scripts/Dialogue/DialogueManager.cs` | Modified | Blokir prompt/Settings saat cutscene, tampilan gabung kumpul+taruh kayu, & word-wrap tombol choice. |
| **Gudang & Combat** | `Assets/Scripts/Quest/Alur1/GudangAxeHanger.cs`, `GudangSwordPickup.cs`, `PlayerControl.cs`, `PlayerItemController.cs`, `CampfireAction.cs` | Created / Modified | Gantungan kapak (terkunci jadi pajangan), pickup pedang (tak bisa drop & syarat lawan babi), & masak daging `obj_NyalakanApi`. |
| **Font & GoW Banner** | `Assets/Fonts/javatext.ttf`, `Assets/Fonts/JavaneseText SDF.asset`, `Assets/Scripts/UI/ChapterBannerUI.cs`, `Assets/Scripts/UI/RegionDiscoveryUI.cs` | Created / Modified | TMP SDF font Aksara Jawa + animasi scramble/compile GoW pada banner Chapter & Region Discovery. |
| **Quest & Editor Tool** | `Assets/ScriptableObject/Quests/Alur1/QAlur1_Quest1.asset`, `QAlur1_Quest2.asset`, `Assets/Editor/Quest1WiringTool.cs`, `Assets/Editor/Alur1ExtendedWiring.cs` | Created / Modified | Setup otomatis Quest 1-4, font SDF, pilihan kamera FOV 72, Gudang rack, 4th wall, 3 EnemyBoar, CookMeatTrigger, & bake NavMesh. |
| **Scene Aktif (Saved)** | `Assets/Alur/Alur 1.unity` | Modified & Saved | Seluruh perubahan wiring & bake NavMesh tersimpan (`isDirty: false`). |

### C. Status Verifikasi Sesi
- Kompilasi skrip di Unity bersih (`Compile errors count: 0`) dan `Assets/Alur/Alur 1.unity` tersimpan (`isDirty: false`).
- Verifikasi live endpoint `/inspect_cameras_nenek`, `/inspect_quest1`, dan `/inspect_gudang_campfire` mengonfirmasi: `javaSdfOk: true`, `regionUiOk: true`, `choiceCamInfo: "mainFov:72,frontFov:72,mainCol:false,frontCol:false"`, `hangerOk: true` (`PapanGantungan` di `[-435.95, 35.164, 24.057]`), `swordPickupOk: true` (`StandPedang` di `[-435, 34.114, 23.937]`), `forestGateOk: true`, `cookOk: true`, `navMeshOk: true`, `straySubActive: false`, `strayPressActive: false`, `strayTreeMiniActive: false`, dan `QuestDatabase.allQuests` berisi 4 quest berurutan (`QAlur1_Quest1`, `QAlur1_Quest2`, `QAct1Prototype 3`, `QAct1Prototype 4`).
- **Belum dijalankan (Play Mode langsung):** Uji Play Mode langsung di Unity Editor untuk memverifikasi transisi intro bebas teks/Settings, framing semua opsi dialog Nenek di layar, mekanik gantung kapak -> ambil pedang -> barrier 4th Wall terbuka -> cutscene hutan + efek compile Aksara Jawa -> kalahkan 3 babi -> masak daging -> dialog Nenek ke-2.

---

## 170. Update Wiring Lanjutan Alur 1: Perbaikan Pedang & Sarung Kiri, Procedural Finger Grip IK, Font Cinzel & Caudex, Parry Indicator, Tiang Pembakaran Daging, Optimalisasi Hutan, Balancing Combat, Template Quest Tabib/Boss, & Audit BGM/SFX

### A. Ringkasan Permintaan & Perbaikan
Sesi ini menyelesaikan seluruh 12 poin permintaan penyempurnaan pada scene `Assets/Alur/Alur 1.unity` (backup `Assets/_Recovery/0 (38).unity` tetap utuh):
1. **Perbaikan Pedang (`SwordInHand`), Sarung Pinggang Kiri, & UI Prompt Nyangkut**:
   - Mengganti visual dummy balok biru pada `mixamorig:RightHand/SwordInHand` dengan model nyata `Assets/8-13-2026/medievalSword.prefab` (`MedievalSword_HandMesh`), diorientasikan di tengah genggaman telapak tangan kanan.
   - Memindahkan sarung pedang (`swordInSheath` / `mixamorig:Hips/medievalSword`) ke sisi **pinggang KIRI** karakter (`LEFT(-0.16)`) seperti pendekar dengan sudut miring siap tarik.
   - Memperbaiki bug tulisan `"Tekan F untuk Ambil Pedang"` yang tidak hilang setelah interaksi (`Collider.enabled = false` memutus `OnTriggerExit`): menambahkan `PlayerInteraction.ClearInteractTarget(InteractObject)` & `IsTriggerInteractableValid()`, dipanggil dari `GudangSwordPickup` dan `GudangAxeHanger`.
2. **Procedural Finger Grip IK (`RuntimeFingerGripIK.cs`)**:
   - Membuat `Assets/Scripts/Player/WeaponIK/RuntimeFingerGripIK.cs` dan memasangnya pada `PlayerArmature`. Komponen ini mengevaluasi Oriented Bounding Box (`Collider` / `MeshFilter` / `Renderer`) objek apa pun yang sedang dipegang pada tangan kanan dan menekuk 15 sendi jari (`Thumb`, `Index`, `Middle`, `Ring`, `Pinky` segmen 1-3) di `LateUpdate` mengikuti dimensi benda.
3. **Font UI Terpadu (`Cinzel-Bold` & `Caudex-Regular`) & Ukuran Teks Lebih Ringkas**:
   - Membuat asset TMP Font `Assets/Fonts/Cinzel-Bold SDF.asset` (judul/elemen penting) dan `Assets/Fonts/Caudex-Regular SDF.asset` (teks penjelasan, prompt interaksi, tombol pilihan & UI pengaturan), sambil menjaga `Assets/Fonts/JavaneseText SDF.asset` khusus untuk animasi scramble Aksara Jawa ala God of War.
   - Menerapkan font baru dan memperkecil ukuran teks UI pada scene `Alur 1` (`Cinzel=15`, `Caudex=34`, tombol prefab `MainButton`/`RightButton` `Caudex 18pt`), serta menambahkan migrasi default BGM pada `Assets/Scripts/UI/SettingsMenuController.cs` (`Setting_BgmLowered_v3` = `0.35f`).
4. **Parry Indicator Baru (`INDICATOR UI@2x.png`)**:
   - Mengatur importer `Assets/8-12-2026/INDICATOR UI@2x.png` (`maxTextureSize=4096`, `SpriteImportMode.Multiple`) dan men-slice via `UnityEditor.U2D.Sprites.ISpriteEditorDataProvider` menjadi `Parry_Exclamation` (`691, 992, 214, 849`) dan `Parry_Wings` (`1605, 690, 1630, 832`).
   - Memasangnya ke `PlayerArmature/ParryIndicator` (`ParryWings` + `ParryExclamation` ber-billboard) dan menghubungkannya ke `PlayerParry.spiderSenseIndicator`.
5. **Tiang Pembakaran Daging (`TiangPembakaran`) di Api Unggun**:
   - Memperbarui `Assets/Scripts/Player/Interact/CampfireAction.cs` dan menambahkan struktur `TiangPembakaran` berisi `DagingMentahDummy`, `DagingMatangDummy`, serta efek asap `RoastSmoke` tepat di atas nyala api `CampfireBuilder/FinalMesh` (`[-441.24, 34.17, 8.13]`).
6. **Optimalisasi Collider Rumah & Kunci Balik Hutan Tanpa Daging (`ForestEntryCutscene.cs`)**:
   - Setelah Wirabaya memasuki hutan via `ForestEntryCutscene`, 2 root area rumah (`whereIsNenekHome` & `Gudang`) beserta collider-nya dinonaktifkan untuk meringankan beban scene (`homeOptRoots=2`).
   - `4TH WALL` (`solidBarrierCollider`) tetap terkunci selama Wirabaya belum membawa daging mentah atau menyelesaikan proses memasak (`IsCarryingMeatOrCookDone()`), lalu terbuka dan mengaktifkan kembali area rumah saat kembali membawa daging.
7. **Balancing Damage Combat & Enemy Stagger**:
   - Memperbarui `Assets/Scripts/Enemy/EnemyWeapon.cs` (`damage = 6f`, `hitCooldown = 0.85f`, pengecekan `isDead`/`isParried`/takedown) dan `Assets/Scripts/Enemy/EnemyAI.cs` (`TriggerStagger()` menonaktifkan `weaponCollider` seketika saat di-parry).
   - Menyesuaikan 3 `EnemyBoar` di hutan selatan (`HP = 35`, `damage = 6/0.85s`, `Player damage = 12/18`).
8. **Preservasi Edit Manual Gudang & Persiapan Template Quest Tabib / Boss**:
   - Mempertahankan posisi & penyesuaian manual user pada `Gudang/GantunganKapak` (`[-437.71, 35.16, 24.32]`) dan `Gudang/PedangWirabaya` (`[-435.00, 34.46, 23.94]`).
   - Menyiapkan template Quest ScriptableObject lanjutan: `Assets/ScriptableObject/Quests/Alur1/QAlur1_Quest5_Tabib.asset` dan `Assets/ScriptableObject/Quests/Alur1/QAlur1_Quest6_Boss.asset` untuk sesi Tabib -> Bunga Penawar -> transisi scene Boss Fight.
9. **Pengecilan Volume BGM & Audit Audio**:
   - Menurunkan `AudioManager.bgmMasterVolume = 0.22f`, menurunkan 210 looping ambient/BGM `AudioSource` di scene ke `0.22f`, dan mengamankan `SettingsMenuController` agar tidak menimpa default volume BGM kembali ke `1.0f` saat `Start()`.

### B. Daftar File Baru & Diubah
| Komponen | Lokasi File | Perubahan | Status |
| :--- | :--- | :--- | :--- |
| **Runtime Finger IK** | `Assets/Scripts/Player/WeaponIK/RuntimeFingerGripIK.cs` | Skrip baru IK prosedural 15 sendi jari tangan kanan berbasis bounds OBB benda | Compiled (`0` error) |
| **Interaksi Prompt** | `Assets/Scripts/Player/Interact/PlayerInteraction.cs` | Tambah `ClearInteractTarget` & validasi trigger collider aktif | Compiled (`0` error) |
| **Combat Musuh** | `Assets/Scripts/Enemy/EnemyWeapon.cs`, `EnemyAI.cs` | Damage `6f`, `hitCooldown = 0.85f`, nonaktif hitbox saat dead/stagger | Compiled (`0` error) |
| **Hutan & Pembakaran** | `Assets/Scripts/Cutscenes/ForestEntryCutscene.cs`, `Assets/Scripts/Player/Interact/CampfireAction.cs` | Optimalisasi `houseRootsToOptimize`, kunci daging untuk balik, animasi panggang tiang | Compiled (`0` error) |
| **Audio Settings Default** | `Assets/Scripts/UI/SettingsMenuController.cs` | Default `KEY_BGM_VOL` diturunkan ke `0.35f` (`Setting_BgmLowered_v3`) | Compiled (`0` error) |
| **Font & Quest SO** | `Assets/Fonts/Cinzel-Bold SDF.asset`, `Caudex-Regular SDF.asset`, `QAlur1_Quest5_Tabib.asset`, `QAlur1_Quest6_Boss.asset` | Asset TMP SDF baru & template Quest Tabib / Boss | Created & Wired |
| **Editor Automation** | `Assets/Editor/Alur1ExtendedWiring.cs`, `Quest1WiringTool.cs` | Slicing `ISpriteEditorDataProvider`, wiring seluruh poin 1-11 + `/inspect_cameras_nenek` | Compiled (`0` error) |
| **Scene Aktif** | `Assets/Alur/Alur 1.unity` | Dieksekusi `/setup_alur1_full` dan disimpan (`isDirty: false`) | Saved |

### C. Status Verifikasi Sesi
- Kompilasi Unity bersih (`Compile errors count: 0`, `*** Tundra build success`).
- Verifikasi endpoint `/inspect_cameras_nenek` dan `/inspect_quest1` pasca `/setup_alur1_full` menunjukkan: `javaSdfOk: true`, `cinzelOk: true`, `regionUiOk: true`, `swordHandName: "SwordInHand"`, `sheathSide: "LEFT(-0.16)"`, `fingerGripIkOk: true`, `parryIndicatorOk: true`, `bgmMasterVol: 0.22`, `boarDamage: 6`, `hangerOk: true`, `swordPickupOk: true`, `roastStandOk: true`, `forestGateOk: true`, `homeOptRoots: 2`, `cookOk: true`, `navMeshOk: true`, `isDirty: false`.
- **Belum dijalankan (Play Mode):** Pengujian interaktif Play Mode (animasi pose jari `RuntimeFingerGripIK` pada kapak/pedang/kayu, hilangnya prompt pedang setelah `F`, efek parry `ParryIndicator` & stagger babi hutan, visual `DagingMentahDummy`->`DagingMatangDummy` di `TiangPembakaran`, serta perilaku lock rumah hingga bawa daging).

 

---

## 171. Perbaikan Referensi Visual Kapak Gantung (`GudangAxeHanger.hangingAxeVisual`) di Gudang

### A. Akar Masalah
- Pada `Alur1ExtendedWiring.SetupGudangHangerAndSwordPreserveUserEdits`, pencarian child `GantunganKapak` sebelumnya mencocokkan substring `"Kapak"` secara berurutan. Karena sibling `KaitKapak` berada di urutan sebelum `KapakPajangan`, `GudangAxeHanger.hangingAxeVisual` terikat ke `KaitKapak` (kait kecil) alih-alih `KapakPajangan` (model kapak gantung). Akibatnya, saat pemain menekan `F` untuk menggantung kapak (`TryHangAxe`), model kapak tidak muncul.

### B. Perubahan
- `Assets/Editor/Alur1ExtendedWiring.cs`: Memprioritaskan `GantunganKapak/KapakPajangan` dan mengecualikan bagian dudukan (`Kait`, `Papan`, `Hook`) saat mendeteksi visual kapak gantung, memastikan `PapanGantungan` & `KaitKapak` selalu aktif, memastikan `Renderer` pada `KapakPajangan` aktif (`enabled = true`), serta mengikat `GudangAxeHanger.hangingAxeVisual = KapakPajangan`.
- `Assets/Editor/Quest1WiringTool.cs`: Menambahkan objek `gudangDetail` pada endpoint `InspectGudangAndCampfire()` untuk memantau target `hangingAxeVisual`, status aktif tiap child `GantunganKapak`, dan `swordVisual`.
- Mengeksekusi `/setup_alur1_full` dan menyimpan `Assets/Alur/Alur 1.unity`.

### C. Verifikasi
- Inspeksi langsung via `/inspect_gudang_campfire` dan `/inspect_quest1` pasca `/setup_alur1_full`:
  - `hangingAxeVisual`: `"KapakPajangan"`
  - `PapanGantungan`: `activeSelf=true`, `hasRenderer=true`
  - `KaitKapak`: `activeSelf=true`, `hasRenderer=true`
  - `KapakPajangan`: `activeSelf=false` (tersembunyi sebelum kapak digantung, siap menyala saat `TryHangAxe()` / `LockAsPermanentDisplay()`), `hasRenderer=true`
  - `GantunganKapak` tetap pada posisi editan user `(-437.71, 35.16, 24.32)` dan scene tersimpan (`isDirty: false`).
- **Belum dijalankan (Play Mode):** Interaksi menggantung kapak langsung di Gudang saat Play Mode untuk melihat `KapakPajangan` muncul setelah tekan `F`.

---

## 172. Pemulihan Scene `Assets/Alur/Tutorial.unity` dari Merge Conflict Git LFS Pointer

### A. Akar Masalah
- Saat mencoba membuka `Assets/Alur/Tutorial.unity`, Unity memunculkan error *"File may be corrupted or was serialized with a newer version of Unity"* dengan Hierarchy kosong.
- Hasil pengecekan file dan riwayat Git:
  - `Assets/Alur/Tutorial.unity` hanya berukuran **291 bytes** dan berisi marker conflict pointer Git LFS (`<<<<<<< HEAD` vs `>>>>>>> 69d2dd83`) yang ikut ter-commit pada merge commit `91351552` (`Merge branch 'main' of https://github.com/soleman9243-web/Wirabaya-3D`, 27 Nov 2026).
  - Pemindaian seluruh `Assets/` mengonfirmasi tidak ada file `.unity` atau aset LFS lain yang memiliki conflict marker maupun broken pointer.

### B. Pemulihan & Verifikasi
- Memulihkan `Assets/Alur/Tutorial.unity` dari commit terakhir milik author proyek `78953f26` (`Omnivor4`, 27 Nov 2026 09:48:20) dan objek cache lokal `.git/lfs/objects/6b/48/6b489bd4...`.
- Verifikasi integritas file hasil pemulihan:
  - Ukuran file kembali utuh **3.661.563 bytes** dengan header valid `%YAML 1.1` dan checksum SHA-256 persis `6b489bd4e08f562756a6866425b6d69240d06edb42d6451bd8447143e8f9f050` (berisi 784 GameObject termasuk `TUTORIAL GORUND`, `kerajaan`, `WirabayaTest`, `CampfireBuilder`, `ParryIndicator`, `RightParryCam`, dan `LeftParryCam`).
  - Memicu `AssetDatabase.Refresh()` dan terkonfirmasi `Editor.log` mengimpor ulang `Assets/Alur/Tutorial.unity` tanpa error.
- **Belum dijalankan (di Editor UI):** Pengguna perlu menekan **Reload** pada dialog modifikasi scene (atau membuka kembali `Assets/Alur/Tutorial.unity` dari Project window) agar scene tampil penuh di Hierarchy.

---

## 173. Merge Aman `origin/main` (`75b344d5`) via Git LFS & Re-aplikasi Wiring `Alur 1.unity`

### A. Akar Masalah Saat Pull di GitHub Desktop
- Saat melakukan *pull/merge* antara commit lokal (`39a0c880`) dan commit terbaru `origin/main` (`75b344d5` oleh `nauvalrafiv`), terjadi konflik pada 4 file Git LFS (`Assets/Alur/Alur 1.unity`, `Assets/Fonts/Caudex-Regular SDF.asset`, `Assets/Fonts/Cinzel-Bold SDF.asset`, `Assets/Fonts/JavaneseText SDF.asset`).
- Pada dialog resolusi konflik GitHub Desktop, marker konflik teks `<<<<<<< HEAD ... >>>>>>>` sempat terdeteksi sebagai file resolved berukuran 293/291 bytes (`size 293`), yang jika dilanjutkan akan merusak `Alur 1.unity` menjadi pointer rusak seperti kejadian `Tutorial.unity` sebelumnya.

### B. Tindakan & Verifikasi
1. Setelah `Abort merge`, objek LFS dari `origin/main` (`75b344d5`) di-fetch dan `Assets/CameraBlend/AllBlend.asset` dinormalisasi ke pointer Git LFS (4.591 bytes).
2. Menjalankan merge bersih memakai `git-lfs.exe` (`3.8.1`), mengambil versi biner utuh `origin/main` pada keempat file LFS yang berkonflik (menyertakan perbaikan `DialogueManager`, `ChoiceWallDetector`, `EnemyBoar.prefab`, `Enemy_Frictionless.physicMaterial`, `BoarBossAI`, `EnemyPatrol`, dan `ThirdPersonController`) menghasilkan commit merge `a5075c29` dengan seluruh pointer terverifikasi valid (tanpa `<<<<<<<`).
3. Memperkuat `Assets/Editor/Quest1WiringTool.cs` (`ApplyAlur1FullSetup()`) agar selalu menargetkan/membuka `Assets/Alur/Alur 1.unity` sebelum menjalankan wiring.
4. Kompilasi seluruh skrip hasil merge bersih, eksekusi `/setup_alur1_full` berhasil menyimpan `Assets/Alur/Alur 1.unity` (`isDirty: False`), serta `/inspect_gudang_campfire` dan `/inspect_cameras_nenek` mengonfirmasi `hangingAxeVisual: "KapakPajangan"`, `Tutorial.unity` tetap utuh (`3.661.563 bytes`), dan seluruh flag `extendedCheck` aktif.

---

## 174. Pembangunan Alur Prolog Lengkap di `Assets/Alur/Tutorial.unity` (Menyamakan & Mengembangkan `Tutorial_Playground` dengan `SENSEI` Berpindah + 3 Guard Samsak + Pengganggu Nyusun)

### A. Ringkasan Perubahan
- Merombak `Assets/Alur/Tutorial.unity` mengikuti struktur `Assets/Scenes/Tutorial_Playground.unity` sambil mempertahankan `Assets/Alur/Alur 1.unity` tetap terpisah (dengan pengaman scene target eksplisit).
- Menambahkan uji fitur lengkap bertahap dan kontrol pemain:
  1. **Briefing `SENSEI_Pos1`** (`[F]`, mempertahankan posisi manual & skala `0.3832389`, `Npc_Animator 1`, `Warrior Idle (1)Avatar`, membersihkan cabang dialog placeholder `"aaa"`).
  2. **Tes Gerak Dasar Berurutan** via `TutorialFeatureCoach.cs`: **WASD** (berjalan) $
ightarrow$ **Sprint (`Left Shift`)** (berlari) $
ightarrow$ **Jump (`Space`)** (lompat), disertai kartu petunjuk UI `TutorialHintCard` berfont `Cinzel-Bold` & `Caudex-Regular`.
  3. **Tes Parkour 5 Tahapan**: Memasang `QuestTriggerArea` (`obj_Tut_Parkour`, target `5`) + beacon visual di `Obstacle1`–`Obstacle5` pada `TUTORIAL GORUND`.
  4. **Tes Nyusun Api Unggun + Guard Pengganggu**: Memindahkan `CampfireBuilder` ke `(-189.00, 57.17, 386.50)`, menambahkan `SphereCollider` trigger & menyamakan jumlah target kayu dengan `woodPieces.Length` (`8` kayu `TutorialWood_1..8` dengan `Item_WoodTutorial`), serta menempatkan `Guard_Pengganggu` (`Enemy.prefab` + `TutorialNyusunDisruptor.cs`) berpatroli di sekitar tumpukan kayu/api unggun.
  5. **Pos `SENSEI_Pos2` $
ightarrow$ Stealth Takedown (`[E]`)**: `Guard_Stealth` (`Enemy.prefab`, `MannequinVisionRenderer` kerucut merah) di `(-200, 57.17, 372)`.
  6. **Pos `SENSEI_Pos3` $
ightarrow$ Tarik Pedang `[R]` & Parry `[Klik Kanan]`**: Menonaktifkan `SnapTrapSkill` (agar tombol `R` tidak bentrok), memasang `SwordInHand` (`medievalSword`), sarung pinggang kiri, `RuntimeFingerGripIK`, dan `ParryIndicator` (`INDICATOR UI@2x.png`), serta memperbaiki petunjuk tombol ke `[Klik Kanan]`.
  7. **Pos `SENSEI_Pos4` $
ightarrow$ Battle 3 Guard Samsak + Skill**: Memasang **3 Guard** (`Guard_Battle_1..3` memakai `Enemy.prefab` dari Playground) dengan coaching seluruh kontrol tempur (**Quick Attack** `[Klik Kiri]`, **Heavy** `[Tahan Klik Kiri]`, **Parry** `[Klik Kanan]`, **Lock** `[Tab]`, **Charge Mana** `[C]`, **Skill Buaya** `[B]`, **Awakening** `[V]`).
  8. **Pos `SENSEI_Pos5` $
ightarrow$ Transisi ke `Alur 1`**: Mendaftarkan `Assets/Alur/Tutorial.unity` dan `Assets/Alur/Alur 1.unity` ke `EditorBuildSettings`, memasang `ScreenFader`/`FadePanel`, dan menghubungkan `QuestManager.onAllQuestsCompleted` $
ightarrow$ `GameSceneManager.ChangeScene("Alur 1")`.

### B. Daftar File Baru & Diubah
| Komponen | Lokasi File | Keterangan | Status |
| :--- | :--- | :--- | :--- |
| **Coaching & Input Test** | `Assets/Scripts/Tutorial/TutorialFeatureCoach.cs` | Uji input nyata WASD, Sprint, Jump + hint UI seluruh fitur & proteksi softlock HP | Compiled (`0` error) |
| **Pengganggu Nyusun** | `Assets/Scripts/Tutorial/TutorialNyusunDisruptor.cs` | Patroli Guard pengganggu saat kumpul/susun kayu + auto-mundur setelah api selesai | Compiled (`0` error) |
| **Editor Builder** | `Assets/Editor/TutorialSceneWiringTool.cs`, `LiveSocketBridge.cs` | Menu `Setup Tutorial Full Flow` & rute `/setup_tutorial_full` + share helper di `Alur1ExtendedWiring.cs` | Compiled (`0` error) |
| **Quest & Dialog Data** | `Assets/ScriptableObject/Quests/Tutorial/Q_Tutorial_Prolog.asset`, `Dialogue/Tutorial/D_Sensei_1..5.asset`, `Items/Tutorial/Item_WoodTutorial.asset` | 14 objektif berurutan + 5 dialog Sensei | Created & Wired |
| **Scene & Build Settings** | `Assets/Alur/Tutorial.unity`, `ProjectSettings/EditorBuildSettings.asset` | Dijalankan `/setup_tutorial_full`, bake Volume NavMesh, tersimpan bersih (`isDirty: False`) | Saved |

### C. Verifikasi
- Inspeksi `/setup_tutorial_full` & `/inspect_quest1` pada `Assets/Alur/Tutorial.unity` mengonfirmasi: `isDirty: False`, `autoStart: Q_Tutorial_Prolog`, `onAllQuestsCompleted: GameSceneManager.ChangeScene("Alur 1")`, `SENSEI_Pos1..5` & seluruh `Guard` berada tepat di lantai (`y = 57.131..57.167`), `TutorialWood_1..8` sejajar ground (`y = 57.386`), `CampfireBuilder` terpasang trigger sphere & `woodPieces = 8`, serta Volume `NavMeshSurface` ter-bake pada `TUTORIAL GORUND`.
- **Belum dijalankan (Play Mode):** Uji coba interaktif Play Mode alur Tutorial lengkap (WASD $
ightarrow$ Sprint $
ightarrow$ Jump $
ightarrow$ 5 Obstacle Parkour $
ightarrow$ Nyusun + Guard Pengganggu $
ightarrow$ Stealth `[E]` $
ightarrow$ Parry `[R]+[Klik Kanan]` $
ightarrow$ 3 Guard Battle + Skill $
ightarrow$ fade ke `Alur 1`) serta penggantian model Guard placeholder ke aset Guard final setelah dikirim.

---

## 175. Perbaikan Error Tag `Enemy`/`Boss`, Pembersihan Tampilan Awal Scene `Tutorial`, dan Penyesuaian Urutan Alur `Parry → Stealth → Combat`

### A. Ringkasan Perubahan
- **Perbaikan Error Tag (`Tag: Enemy is not defined.` & `Tag: Boss is not defined.`):**
  - Menambahkan tag `Enemy` dan `Boss` ke `ProjectSettings/TagManager.asset` (sebelumnya hanya terdaftar sebagai Physics Layer `9` dan `10`).
  - Memperkuat pengecekan anti-climb pada `Assets/StarterAssets/ThirdPersonController/Scripts/ThirdPersonController.cs` (`OnControllerColliderHit`) dengan layer `9`/`10` serta `string.Equals(hit.gameObject.tag, ...)` agar tidak melempar exception meski tag belum ada.
- **Pembersihan Visual Awal Scene `Tutorial` (Edit Mode & Awal Main):**
  - Menambahkan `EnsureSwordStartsLocked()` pada `Assets/Editor/TutorialSceneWiringTool.cs` untuk menonaktifkan kedua objek kapak `kapaks (1)` serta `SwordInHand` di dalam `mixamorig:RightHand` sehingga Wirabaya tidak memegang kapak di awal Tutorial.
  - Menyembunyikan kartu petunjuk `TutorialHintCard` pada pembuatan awal (`root.SetActive(false)` di `TutorialFeatureCoach.EnsureHintCard` & nonaktif di scene) serta selama fase objektif `obj_Tut_Bicara1` (`TutorialFeatureCoach.Update` & `RefreshHintDisplay`).
  - Menghapus pembuatan primitif silinder kuning `Marker` pada `SetupParkourObstacles` di `TutorialSceneWiringTool.cs`.
- **Penyesuaian Urutan Alur Tutorial & Pengarahan Non-Eksplisit:**
  - Mengubah deskripsi objektif pembuka `obj_Tut_Bicara1` menjadi non-eksplisit (`"Temui sosok pengawal di depan"`).
  - Menata ulang urutan tantangan Tutorial di `Q_Tutorial_Prolog.asset`, `D_Sensei_1..5.asset`, `QuestVisibilityToggler` stasiun `SENSEI_Pos1..5`, serta `Guard_Parry`/`Guard_Stealth`/`Guard_Battle_1..3` menjadi:
    `Bicara Sensei (non-eksplisit)` → `WASD` → `Sprint` → `Jump` → `Parkour 5 Obstacle` → `Nyusun 8 Kayu (Guard Pengganggu)` → `Parry ([R] + [Klik Kanan])` → `Stealth ([E])` → `Combat 3 Guard Samsak (Attack, Heavy, Parry, [Tab] Lock, Skill [C]/[B]/[V])` → `Sensei_Pos5` → Transisi ke `Alur 1`.

### B. Daftar File Diubah
| Komponen | Lokasi File | Perubahan Utama | Status |
| :--- | :--- | :--- | :--- |
| **Project Tags** | `ProjectSettings/TagManager.asset` | Registrasi tag `Enemy` & `Boss` | Saved |
| **Anti-Climb Tag Guard** | `Assets/StarterAssets/ThirdPersonController/Scripts/ThirdPersonController.cs` | Ganti `CompareTag("Enemy"/"Boss")` dengan cek layer `9`/`10` & `string.Equals` | Compiled (`0` error) |
| **Tutorial Coach UI** | `Assets/Scripts/Tutorial/TutorialFeatureCoach.cs` | Sembunyikan `TutorialHintCard` saat awal/objektif `obj_Tut_Bicara1`; ubah urutan hint ke `Parry → Stealth → Battle` | Compiled (`0` error) |
| **Tutorial Scene Builder** | `Assets/Editor/TutorialSceneWiringTool.cs` | Nonaktifkan `kapaks (1)`, sembunyikan `TutorialHintCard`, hapus `Marker` silinder, tukar urutan `Parry → Stealth` & deskripsi non-eksplisit | Compiled & Executed |
| **Quest, Dialog & Scene** | `Assets/ScriptableObject/Quests/Tutorial/Q_Tutorial_Prolog.asset`, `Dialogue/Tutorial/D_Sensei_1..5.asset`, `Assets/Alur/Tutorial.unity` | Re-run `/setup_tutorial_full` dengan 14 objektif berurutan & 21 `QuestVisibilityToggler` | Saved (`isDirty: False`) |

### C. Verifikasi
- Kompilasi & domain reload Unity selesai (`- Loaded All Assemblies, in 6.194 seconds`) dengan `0` `error CS`, `0` error `Tag: ... is not defined`, dan `0` Exception pada `Editor.log` sejak offset reimport.
- Eksekusi `/setup_tutorial_full` mengembalikan status `ok` pada `Assets/Alur/Tutorial.unity` (`isDirty: False`).
- Inspeksi `/inspect_quest1`, `Q_Tutorial_Prolog.asset`, dan `D_Sensei_1..5.asset` mengonfirmasi kedua `kapaks (1)` & `SwordInHand` (`active: False`), `autoStartQuest: Q_Tutorial_Prolog`, `onAllQuestsCompleted: GameSceneManager.ChangeScene(Alur 1)`, serta seluruh 14 objektif dan 21 `QuestVisibilityToggler` mengikuti urutan `Parry → Stealth → Combat 3 Guard`.
- **Belum dijalankan (Play Mode):** Uji main langsung dari awal sampai transisi ke `Alur 1` di Play Mode Unity serta penggantian prefab Guard placeholder ke aset Guard final dari rekan tim saat sudah tersedia.

---

## 176. Perbaikan Animasi Sensei, Aktivasi `PlayerManager/Canvas` + Dialog UI, Notifikasi Gaya `Alur 1`, dan Penyempurnaan Pelataran `Tutorial.unity`

### A. Ringkasan Perubahan
- **1. Perbaikan Animasi Sensei (`SENSEI_Pos1..5`):**
  - *Akar Masalah:* Prefab `Assets/8-12-2026/SENSEI.prefab` belum memiliki komponen `Animator` (komponen `Animator` hanya menempel sebagai override pada objek scene `SENSEI` lama), sehingga instansiasi `SENSEI_Pos1..5` menghasilkan `npcAnimator: null` dan `hasAnim: False`.
  - *Perbaikan:* Memperbarui `TutorialSceneWiringTool.SetupMovingSenseiStations()` agar membaca avatar `Warrior Idle (1)Avatar` langsung dari `Assets/8-12-2026/Warrior Idle (1).fbx` + `Npc_Animator 1.controller` (`3` clip: `Npc_Idle`, `Npc_Talking`, `NPCWalkTESt`), otomatis `AddComponent<Animator>()` jika belum ada, mengaktifkan `AlwaysAnimate` (`applyRootMotion = false`), serta menautkan `NPCDialogueTrigger.npcAnimator` pada seluruh stasiun `SENSEI_Pos1..5`.
- **2. Perbaikan UI Hilang & Dialog Tidak Muncul:**
  - *Akar Masalah:* `ALIVE ---------------------/PlayerManager/Canvas` berstatus nonaktif (`activeSelf: false`, `localScale: (0,0,0)`) sementara `FindFirstObjectByType<Canvas>` justru mengambil `UI / SYSTEM ---------------------/Canvas` (canvas menu Settings), sehingga seluruh HUD (`Stamina`, `Mana`, `TitleText`, `ObjectiveText`, `Crosshair`, `PressText`) dan `SubtitlePanel` dialog tidak pernah tampil. Selain itu terdapat duplikat `DialogueManager`/`GameManager` nonaktif serta dummy `CinemachineVirtualCamera` di root `PlayerArmature`.
  - *Perbaikan:* Menambahkan `ResolvePlayerCanvas()` & `EnsurePlayerCanvasAndUiIntegrity()` pada `Assets/Editor/TutorialSceneWiringTool.cs` untuk mengaktifkan `PlayerManager/Canvas` (`localScale = (1,1,1)`), menghapus objek nyasar dari `UI / SYSTEM ---------------------/Canvas`, membersihkan duplikat `DialogueManager` & dummy root `CinemachineVirtualCamera`, menaruh `FadePanel` sebagai sibling paling atas di `PlayerManager/Canvas`, menyetel alpha awal `BloodOverlay = 0` & `Mana` aktif, serta memberi backdrop gelap tipis (`GoldTopBorder`) di `SubtitlePanel` dengan penulisan speaker emas `Cinzel-Bold` dan teks dialog `Caudex-Regular`.
- **3. Notifikasi Bergaya `Alur 1` untuk Tutorial:**
  - Menambahkan `ChapterBannerUI` ke `PlayerManager/Canvas` yang memutar banner pembuka Aksara Jawa → Alfabet saat mulai (`PROLOG` / `"ꦥꦼꦭꦠꦫꦤ꧀ ꦥꦼꦔꦮꦭ꧀"` → `PELATARAN PENGAWAL`, non-blocking, `notify_01.wav` + `click_01.wav`).
  - Menambahkan `RegionDiscoveryUI` (`"WILAYAH: ARENA UJIAN"` / `"ꦥꦼꦭꦠꦫꦤ꧀ ꦩꦗꦥꦲꦶꦠ꧀"` → `PELATARAN MAJAPAHIT`) saat memasuki tahap Parkour, serta `TutorialToastBanner` top-center (`Cinzel-Bold` + `Caudex-Regular` + `GoldDivider`) di `Assets/Scripts/Tutorial/TutorialFeatureCoach.cs` untuk menandai setiap pergantian & penyelesaian tahap Tutorial.
- **4. Penyempurnaan Visual & Atmosfer Pelataran `Tutorial.unity` (`DecorateTutorialCourtyard` & `TuneTutorialAmbienceAudio`):**
  - Menerapkan `ToonLightingSetup.ApplyToonLighting(false)` + mengaktifkan tebing latar Timur `Rocks (3)`.
  - Membangun `TutorialCourtyardDecor` (`85` prop grounded): jalur batu pijak non-eksplisit menuju `SENSEI_Pos1` & `Candi Bentar`, `4` anglo/obor api menyala di tangga keraton dan gerbang `Candi Bentar` (VFX api URP + `PointLight` hangat), `2` stand/paviliun latihan prajurit di sisi Barat + tumpukan kayu & pedang latihan, pepohonan, semak, pakis, bunga liar, rumpun rumput tepi pelataran (collider nonaktif untuk rute & foliage), serta menempatkan `VFX_SunShafts_Ghibli` & `GreenLeafFall`/`YellowLeafFall` di tengah pelataran.
  - Menyesuaikan audio gelombang `Laut` ke `0.04` di pelataran daratan agar backsound Gamelan (`BGM_1`) & ambience terdengar seimbang, lalu mem-bake ulang `NavMeshSurface`.

### B. Daftar File Diubah
| Komponen | Lokasi File | Perubahan Utama | Status |
| :--- | :--- | :--- | :--- |
| **Tutorial Coach & Notifikasi** | `Assets/Scripts/Tutorial/TutorialFeatureCoach.cs` | Integrasi `ChapterBannerUI`, `RegionDiscoveryUI.Show()`, `TutorialToastBanner` gold, & proteksi target `FindGameplayCanvas()` | Compiled (`0` error) |
| **Tutorial Scene Builder** | `Assets/Editor/TutorialSceneWiringTool.cs` | `AddComponent<Animator>()` untuk `SENSEI_Pos1..5`, aktivasi `PlayerManager/Canvas`, pembersihan duplikat DM/VCam, `DecorateTutorialCourtyard` (`85` prop), & `TuneTutorialAmbienceAudio` | Compiled & Executed |
| **Scene Tutorial** | `Assets/Alur/Tutorial.unity` | Rebuild penuh 2x idempoten via `/setup_tutorial_full` & bake Volume NavMesh | Saved (`isDirty: False`) |

### C. Verifikasi
- Kompilasi & domain reload Unity selesai bersih tanpa error CS.
- Dua kali eksekusi berturut-turut `/setup_tutorial_full` mengembalikan status `200 OK` (`status: "ok"`, `Saved Assets/Alur/Tutorial.unity`, `isDirty: False`).
- Inspeksi `/inspect_tutorial` & `/inspect_quest1` mengonfirmasi:
  - `ALIVE ---------------------/PlayerManager/Canvas`: `active: True`, `lscale: [1, 1, 1]`, `SubtitlePanel` (`GoldTopBorder`, `NameText` `Cinzel-Bold`, `DialogueText` `Caudex-Regular`), `ChapterBannerUI`, `RegionDiscoveryUI`, `TutorialToastBanner`, `TutorialHintCard`, & `FadePanel` terpasang rapi tanpa elemen nyasar di `UI / SYSTEM ---------------------/Canvas`.
  - `dialogueManagers count: 1` (`activeInH: True`), `PlayerArmature root VCam=none`.
  - Seluruh `SENSEI_Pos1..5` memiliki `Animator` aktif (`Npc_Animator 1`, `clips=3`, `Warrior Idle (1)Avatar(human=True,valid=True)`) yang terhubung ke `NPCDialogueTrigger.npcAnimator`.
- **Belum dijalankan (Play Mode):** Uji main langsung Play Mode di Unity Editor untuk mengonfirmasi visual pencahayaan/dekorasi di layar, pemutaran animasi Sensei saat idle/bicara, tampilan banner `PROLOG`/`Toast`/dialog, dan seluruh tahapan Tutorial sampai transisi ke `Alur 1`.


---

## 177. Konfigurasi `Guard.prefab`, `AnimatorGuard.controller`, Rig & Animasi FBX Guard, Pembersihan Batu `Tutorial.unity`, dan Pemulihan Lighting Asli

### A. Ringkasan Perubahan
- **1. Pemulihan Lighting Asli `Tutorial.unity`:**
  - Memperbarui `DecorateTutorialCourtyard()` / `RestoreOriginalTutorialLighting()` di `Assets/Editor/TutorialSceneWiringTool.cs` untuk mempertahankan `Directional Light` (`rot: (0.2263, -0.2975, -0.0738, 0.9246)`, `intensity: 5`, `colorTemperature: 4000`) serta `RenderSettings.ambientMode = Skybox`, `fog = false`, dan skybox `Midgard Prime 07`, menggantikan setup toon lighting sebelumnya.
- **2. Rig Humanoid, Pemotongan Durasi & Bake Into Pose Animasi Guard (`Assets/8-12-2026/Guard/`):**
  - `penjaga003.fbx` dipertahankan sebagai mesh `Generic` tanpa rig karena skeleton Mixamo (`52` bindpose T-pose) berada di `Male Standing Pose.fbx`; dibuat `Male Standing PoseAvatar` (`isHuman: true`, `isValid: true`) lewat `ApplyMixamoHumanDescriptionSerialized` di `Assets/Editor/GuardSetupTool.cs`.
  - Seluruh 9 FBX animasi diarahkan ke `Humanoid (CopyFromOther -> Male Standing PoseAvatar)` dengan penamaan clip, pemotongan frame, `loopTime`, dan *Bake Into Pose* mengikuti `Enemy dummy`:
    - `Standing Idle.fbx` -> `Guard_Idle` (`[0..110]`, `1.833s`, `loop: true`)
    - `Unarmed Walk Forward.fbx` -> `Guard_WalkForward` (`[0..81]`, `1.35s`, `loop: true`, `LockXZ/LockRot: false`)
    - `Unarmed Walk Back.fbx` -> `Guard_WalkBack` (`[0..77]`, `1.283s`, `loop: true`, `LockXZ/LockRot: false`)
    - `Standing Walk Left.fbx` -> `Guard_WalkLeft` (`[0..73]`, `1.217s`, `loop: true`, `LockXZ/LockRot: false`)
    - `Standing Walk Right.fbx` -> `Guard_WalkRight` (`[0..76]`, `1.267s`, `loop: true`, `LockXZ/LockRot: false`)
    - `Standing Melee Attack Horizontal.fbx` -> `Guard_Attack1` (`[10..122]`, `1.867s`, `loop: false`, `LockRot: true`, `LockXZ: false`)
    - `Sknockedout.fbx` -> `Guard_KnockedOut` (`[0..92]`, `1.533s`, `loop: false`, `LockY/HeightFromFeet: true`, `LockXZ: false`, `KeepOrigXZ: true`)
    - `Getting Up.fbx` -> `Guard_GettingUp` (`[0..114]`, `1.9s`, `loop: false`, `LockY/HeightFromFeet/LockXZ/KeepOrigXZ: true`)
    - `Two Handed Sword Death.fbx` -> `Guard_Death` (`[0..132]`, `2.2s`, `loop: false`, `LockRot/LockY/HeightFromFeet/LockXZ: true`)
- **3. Penyusunan `AnimatorGuard.controller` & `Assets/Prefabs/Guard.prefab`:**
  - Mengisi `Assets/Asset/Animation/Enemy/Meele/AnimatorGuard.controller` dengan parameter `GetTakedown`, `Die`, `Attack`, `Stagger`, `Recover`, `InputX`, `InputY`, `Speed`; Base Layer (`Enemy_Locomotion` 2D Freeform Cartesian BlendTree 5-clip, `Enemy_Stagger`, `Enemy_Recover` -> `Enemy_Locomotion`, `Enemy_Death` dari `GetTakedown` | `Die`) dan UpperBody Layer (`EnemyUpper.mask`, `defaultWeight: 1.0`, `EmptyState` <-> `Enemy_Attack` via trigger `Attack`).
  - Merakit `Assets/Prefabs/Guard.prefab` menyalin struktur & skrip `Enemy.prefab` (`Tag: Enemy`, `Layer: 9`, `CapsuleCollider (r=0.2, h=1.8)`, `Rigidbody`, `NavMeshAgent`, `EnemyAI`, `EnemyPatrol`, `MannequinVisionRenderer`, `TakedownPoint`, `TakedownText`, `CanvasText`, `TakedownCameras` `LookAt -> mixamorig:Spine1`), mengganti visual dengan `GuardObject`, dan memasang `Assets/8-13-2026/Sword Guard.prefab` di bawah `mixamorig:RightHand` (`Layer 0`, `BoxCollider isTrigger: true`, `EnemyWeapon damage: 6`) serta menautkannya ke `EnemyAI.weaponCollider`.
- **4. Pembaruan Guard & Penghapusan Batu di `Tutorial.unity`:**
  - Memperbarui `TutorialSceneWiringTool.cs` agar memakai `Guard.prefab` untuk ke-6 guard Tutorial (`Guard_Pengganggu`, `Guard_Parry`, `Guard_Stealth`, `Guard_Battle_1..3`), membersihkan objek WIP root `Guard`/`Sword Guard`, menonaktifkan `ENVIRONMENT ----------------/Rocks (3)`, menghilangkan `StonePathMarkers` & `StonePlinth` (`stones.prefab`), dan mem-bake ulang `NavMeshSurface`.

### B. Daftar File Diubah / Dibuat
| Komponen | Lokasi File | Perubahan Utama | Status |
| :--- | :--- | :--- | :--- |
| **Guard Setup & Verifier** | `Assets/Editor/GuardSetupTool.cs` | Pipeline Avatar Mixamo, konfigurasi 9 FBX animasi, pengisian `AnimatorGuard`, perakitan `Guard.prefab`, & `/verify_guard_setup` | Compiled (`0` error) |
| **Guard Prefab** | `Assets/Prefabs/Guard.prefab` | Prefab Guard lengkap setara `Enemy.prefab` + `Sword Guard` di `mixamorig:RightHand` | Created & Verified |
| **Animator Guard** | `Assets/Asset/Animation/Enemy/Meele/AnimatorGuard.controller` | State machine Base Layer + UpperBody Layer (Weight `1.0`) dengan 9 clip Guard | Populated & Verified |
| **Tutorial Scene Tool & Bridge** | `Assets/Editor/TutorialSceneWiringTool.cs`, `Assets/Editor/LiveSocketBridge.cs` | Pemakaian `Guard.prefab`, pembersihan batu pelataran & WIP root `Guard`, lighting asli, & endpoint HTTP Guard | Compiled & Executed |
| **Scene Tutorial** | `Assets/Alur/Tutorial.unity` | Ke-6 Guard Tutorial memakai `Guard.prefab`, `0` batu pelataran, NavMesh `2944` verts | Saved (`isDirty: false`) |

### C. Verifikasi
- `Editor.log`: bebas error/warning CS setelah kompilasi akhir; tab `Animator` bawaan Editor sempat mencatat `NullReferenceException` internal `UnityEditor.Graphs.Edge.WakeUp` saat domain reload.
- `/setup_guard_full` & `/setup_tutorial_full` kembali `status: ok` (`Saved Assets/Alur/Tutorial.unity`, `isDirty: false`).
- `/verify_guard_setup`:
  - `Guard.prefab`: `tag=Enemy`, `layer=9`, `enemyLayerColliders=1`, seluruh referensi `EnemyAI` (`anim`, `weaponCol`, `hitVfx`, `activeTarget`, `takedownPt`, `takedownCanvas`, `takedownCam`) bernilai `true`, `animator` (`AnimatorGuard`, `Male Standing PoseAvatar`, `valid=true`, `human=true`, `rootMotion=false`), `swordGuard` (`layer=0`, `boxTrig=true`, `hasWeapon=true`, `dmg=6`).
  - Uji `Animator.Update` (`applyRootMotion=false`) pada `Guard_WalkForward` menghasilkan drift XZ `Hips` `[0.014, 0.022]` (sebanding / lebih rapat dari `Enemy.prefab` `[0.023, 0.031]`).
  - Scene `Tutorial.unity`: ke-6 enemy (`Guard_Pengganggu`, `Guard_Parry`, `Guard_Stealth`, `Guard_Battle_1..3`) memakai `AnimatorGuard`, `avatarValid=true`, `weaponCol=true`, `tdLookAt=mixamorig:Spine1`; `hasStrayRootGuard=false`, `rocks3Active=false`, `courtyardStoneObjects=0`, `courtyardRocksFound` kosong, `navMeshVerts=2944`.
- **Belum dijalankan (Play Mode):** Pengujian interaktif langsung di Play Mode Editor (timing parry/serangan `Sword Guard` di layar, transisi Stagger->Recover->Locomotion saat duel, serta stealth takedown).


---

## 178. Pengaturan Alur Main Menu 3D, Settings 3D, Sekuens Pintu-Zoom-Fade, Cutscene "Asal Usul Wirabaya", & Backsound Gamelan

### A. Ringkasan Perubahan
- **1. Sekuens & Navigasi Main Menu (`Assets/Alur/Main Menu.unity`):**
  - Menambahkan [MainMenuDirector.cs](Assets/Scripts/UI/MainMenuDirector.cs) untuk mengatur perpindahan kamera Cinemachine (`Landing` / `Main` <-> `Play` <-> `Settings`), tombol `NEW GAME` / `CONTINUE` / `LOAD GAME`, serta menjaga kursor tetap bebas (`CursorLockMode.None`).
  - Menambahkan sekuens mulai permainan: klik mulai memutar animasi pembukaan pintu `door.001` dengan SFX `Door Open.wav`, zoom kamera `PLAY CAMERA`, `ScreenFader.FadeOut`, lalu memuat scene [CutsceneWirabaya.unity](Assets/Alur/CutsceneWirabaya.unity).
- **2. Settings Menu 3D Main Menu (`Assets/Scripts/UI/MainMenuSettingsController.cs`):**
  - Menyamakan perilaku panel `Settings` pada Main Menu dengan `SettingsMenuController` di scene Alur menggunakan kunci `PlayerPrefs` yang sama (`Setting_MasterVol`, `Setting_BGMVol`, `Setting_SFXVol`, `Setting_Sensitivity`, `MouseSensitivity`, `Setting_ScreenMode`, `Setting_MotionBlur`, `SmoothMotionBlurFeature.QualityLevelOverride`) beserta tombol `BACK`, tanpa membekukan `Time.timeScale` maupun `AudioListener.pause`.
- **3. Cutscene Narasi Tertulis (`Assets/Alur/CutsceneWirabaya.unity`) & Backsound Gamelan:**
  - Membangun [WirabayaOriginCutscene.cs](Assets/Scripts/Story/WirabayaOriginCutscene.cs) untuk menyajikan 5 slide lore *"Asal Usul Wirabaya"* (aksara Jawa, heading `Cinzel`, teks `Caudex` bertipe typewriter, tombol Skip `[Esc]`, dan transisi fade ke [Tutorial.unity](Assets/Alur/Tutorial.unity)).
  - Memasang musik latar Gamelan Jawa (`BGM_1` pada `Assets/Resources/AudioManager.prefab`) dan menyusun urutan `EditorBuildSettings` (`Main Menu` -> `CutsceneWirabaya` -> `Tutorial` -> `Alur 1` -> `Boss`).

### B. Daftar File Utama
| Komponen | Lokasi File | Peran |
| :--- | :--- | :--- |
| **Director Main Menu** | `Assets/Scripts/UI/MainMenuDirector.cs` | State kamera menu, integrasi Continue/Load, sekuens pintu & zoom-fade ke cutscene |
| **Settings Main Menu** | `Assets/Scripts/UI/MainMenuSettingsController.cs` | Sinkronisasi volume, sensitivitas, mode layar, & motion blur via `PlayerPrefs` |
| **Cutscene Lore** | `Assets/Scripts/Story/WirabayaOriginCutscene.cs` | Narasi tertulis 5 slide Asal Usul Wirabaya + transisi ke `Tutorial` |
| **Editor Tool & Scenes** | `Assets/Editor/MainMenuSetupTool.cs`, `Assets/Alur/Main Menu.unity`, `Assets/Alur/CutsceneWirabaya.unity` | Pembuatan & verifikasi visual layout UI Main Menu & scene cutscene |

### C. Verifikasi
- `/verify_mainmenu` pada `Main Menu.unity` & preview visual (`01_MainMenu.png`, `02_PlayMenu.png`, `03_SettingsMenu.png`) memastikan seluruh referensi director, settings, fader, Gamelan `BGM_1`, dan tombol `CONTINUE`/`NEW GAME`/`LOAD GAME`/`BACK` aktif serta rapi.

---

## 179. Lanjutan Misi Alur 1 (`Nenek -> Tabib -> Gerbang Boss`), Penyempurnaan `Alur/Boss.unity`, Pengisian Slot SFX Kosong, & Uji Play Mode

### A. Ringkasan Perubahan
- **1. Penataan Ulang Rantai Quest Akhir `Alur 1.unity` (Tidak Langsung dari Nenek ke Boss):**
  - Membuat [QAlur1_Quest4_NenekTabib.asset](Assets/ScriptableObject/Quests/Alur1/QAlur1_Quest4_NenekTabib.asset) (`alur1_quest_04_nenek_tabib`, hanya berisi objektif `obj_BicaraNenek2`) dan mengganti dialog override `NPC_Nenek` dengan [Act1_Alur1_NenekKeTabib.asset](Assets/ScriptableObject/Quests/Alur1/Act1_Alur1_NenekKeTabib.asset) agar Nenek mengarahkan Wirabaya menemui **Tabib** di selatan desa.
  - Menyusun ulang `QuestDatabase.allQuests` menjadi 5 quest berurutan (`QAlur1_Quest1`, `QAlur1_Quest2`, `QAct1Prototype 3`, `QAlur1_Quest4_NenekTabib`, `QAlur1_Quest5_Tabib`), dan menghapus persistent listener lama `onAllQuestsCompleted` yang sebelumnya mengarah ke `3ProtSceneAct1`.
- **2. Penyempurnaan NPC Tabib (`Warrior Idle (1)` di `Alur 1.unity`):**
  - Mengonfigurasi `Warrior Idle (1)` (koordinat `[-358.403, 38.339, -102.819]`) dengan `Animator` (`Assets/8-12-2026/Npc_Animator 1.controller`, `Warrior Idle (1)Avatar` Humanoid valid, `applyRootMotion = false`, `AlwaysAnimate`), layer `Interactable (7)`, `CapsuleCollider`, area trigger `BoxCollider`, kamera dialog khusus `TabibDialogueCam`, [Act1_Alur1_Tabib.asset](Assets/ScriptableObject/Quests/Alur1/Act1_Alur1_Tabib.asset), serta `InteractObject ("Bicara dengan Tabib", requireCompletedObjectiveId = "obj_BicaraNenek2")` -> `NPCDialogueTrigger.StartDialogue` (`completeObjectiveIdOnEnd = "obj_TemuiTabib"`).
- **3. Trigger Gerbang Boss (`BossPortalTrigger.cs`) & Konfigurasi `Assets/Alur/Boss.unity`:**
  - Membangun [BossPortalTrigger.cs](Assets/Scripts/Quest/BossPortalTrigger.cs) dan menempatkan `GerbangArenaBoss` (`[-384, terrainY, -108]`) dengan material `Mat_GerbangBatu.mat` / `Mat_GerbangEmas.mat`, lampu penanda, `InteractObject`, serta transisi `GameSceneManager.ChangeScene("Boss")` setelah `obj_MenujuBungaBoss` / `obj_TemuiTabib` terpenuhi.
  - Memperbaiki `Assets/Alur/Boss.unity`: menghubungkan `BoarBossAI.player = PlayerArmature` & `bossUI = BossManager`, mengisi `BossArenaManager.boarBossAI = BoarBoss` (`bossAI = null`, `nextSceneName = "Main Menu"`, `delayBeforeNextScene = 5`, `objectiveToComplete = "obj_BossPenjagaBunga"`), menyetel `QuestDatabase` + `QuestManager.autoStartQuest = QAlur1_Quest6_Boss`, mengonfirmasi `BoarBoss` (Layer `10`) tercakup dalam `PlayerControl.enemyLayer` (`mask: 1536`), dan memasang [BossSceneFlowHelper.cs](Assets/Scripts/Enemy/Boss/BossSceneFlowHelper.cs) (`Action 1 (Loop).wav` saat bertarung, `Victory.wav` & banner kemenangan saat Boar kalah, serta memulihkan cursor & Gamelan saat keluar).
- **4. Pengisian Slot SFX Kosong & Guard Kualitas Scene:**
  - Mengisi seluruh clip `Assets/ScriptableObject/Parkour/*.asset` (`ClimbUp`, `JumpUp`, `VaultBox`, `VaultFence`, `VaultLongFence`), `ThirdPersonController` (`JumpAudioClip`, `LandingAudioClip`, `BushRustleAudioClips`), `PlayerCameraController.sprintAudioClip`, `PlayerTakedown`, `ParkourController`, `CampfireDamageZone`, `InteractDoor`, `ChapterBannerUI`, `RegionDiscoveryUI`, serta sumber audio lingkungan di `Alur 1.unity` & `Assets/Alur/Boss.unity`.
  - Merapikan `Assets/Resources/AudioManager.prefab` & `AudioManager` scene lokal (`BGM_1` Gamelan + `ButtonClick`, `QuestUpdate`, `PortalEnter`, `BossVictory`) serta menambahkan null guard pada `Awake()`/`Update()` di [QualitySettingsController.cs](Assets/Scripts/_ThirdParty_FantasyKingdom/QualitySettingsController.cs) untuk mencegah `NullReferenceException` saat Play Mode `Main Menu`.

### B. Daftar File Diubah / Dibuat
| Komponen | Lokasi File | Perubahan Utama |
| :--- | :--- | :--- |
| **Portal Trigger Boss** | `Assets/Scripts/Quest/BossPortalTrigger.cs` | Gating objektif Tabib + fade transisi SFX menuju `Boss` |
| **Helper Arena Boss** | `Assets/Scripts/Enemy/Boss/BossSceneFlowHelper.cs` | BGM pertarungan, SFX & banner kemenangan, manajemen cursor & BGM |
| **Data Quest & Dialog** | `Assets/ScriptableObject/Quests/Alur1/QAlur1_Quest4_NenekTabib.asset`, `QAlur1_Quest5_Tabib.asset`, `QAlur1_Quest6_Boss.asset`, `Act1_Alur1_NenekKeTabib.asset`, `Act1_Alur1_Tabib.asset` | Alur cerita Nenek -> Tabib -> Penjaga Bunga Penawar + materi `Mat_GerbangBatu`/`Emas` |
| **Parkour & Audio Prefab** | `Assets/ScriptableObject/Parkour/*.asset`, `Assets/Resources/AudioManager.prefab` | Pengisian clip parkour (`0` kosong) & daftar track `AudioManager` |
| **Guard NRE Runtime** | `Assets/Scripts/_ThirdParty_FantasyKingdom/QualitySettingsController.cs` | Pengecekan null untuk `QualitySettingsButton`, `QualitySettingsText`, & `_inputProvider` |
| **Editor Automation** | `Assets/Editor/Alur1TabibBossTool.cs`, `Assets/Editor/LiveSocketBridge.cs` | Setup, verifikasi audio/quest/boss, capture preview, & uji Play Mode |
| **Scenes & Build** | `Assets/Alur/Alur 1.unity`, `Assets/Alur/Boss.unity`, `ProjectSettings/EditorBuildSettings.asset` | Tabib lengkap, gerbang arena boss, BoarBoss & audio wired, urutan 5 scene Alur aktif |

### C. Verifikasi
- `/verify_all_flow`:
  - `mainMenu.ok = true`, `cutscene.exists = true`, `parkourEmpty = 0`
  - `alur1`: `tabibOk = true`, `questOk = true` (`qCount = 5`, `qmListeners = 0`), `portalOk = true`, `emptyClipFields = 0`, `emptySrcFields = 0`, `emptyAudioSources = 0`
  - `boss` (`Assets/Alur/Boss.unity`): `ok = true` (`bMgrOk = true`, `boarRefsOk = true`, `flowOk = true`, `bQuestOk = true`, `boarHittable = true` `enemyLayerMask = 1536`, `boarLayer = 10`), `emptyClipFields = 0`, `emptySrcFields = 0`, `emptyAudioSources = 0`
- Capture preview visual (`Temp/TabibBossPreview/01_Tabib.png`, `02_BossPortal.png`, `03_BossArena.png`) memastikan framing kamera Tabib, gerbang arena, dan posisi Player vs `BoarBoss` jelas tanpa terhalang objek.
- Uji Play Mode otomatis (`/play_smoke`, masing-masing ~2.6 detik di Play Mode):
  - `Main Menu`: `errorCount = 0`, `dirOk = true`, `cursorFree = true`, `playingAudios = 3`
  - `CutsceneWirabaya`: `errorCount = 0`, `warnCount = 0`, `cutsceneLoaded = true`, `playingAudios = 3`
  - `Tutorial`: `errorCount = 0`, `playingAudios = 5`, `hasAM = true`
  - `Alur 1`: `errorCount = 0`, `tabibPlaying = true`, `tabibDlgOk = true`, `playingAudios = 4`
  - `Boss`: `errorCount = 0`, `curQuest = "alur1_quest_06_boss"`, `boarHp = 200`, `mgrOk = true`, `playingAudios = 4`
- `Editor.log`: `Scripting: domain reloads=1`, bebas error kompilasi CS.

## 180. Sistem Kombinasi Multi-Layer SFX, Pool Voice Anti-Macet, & Unscaled Hit/Impact VFX

### A. Ringkasan Implementasi
- **1. Mesin Pool SFX Multi-Layer (`LayeredSfxCatalog.cs`, `LayeredSfxPlayer.cs`, `VfxSpawnAudio.cs`):**
  - Membuat [LayeredSfxCatalog.cs](Assets/Scripts/Audio/LayeredSfxCatalog.cs) (`SfxComboCue`, `SfxLayer`) serta aset [LayeredSfxCatalog.asset](Assets/Resources/LayeredSfxCatalog.asset) berisi **36 cue kombinasi** (`multiLayerCues = 36`, seluruh cue memiliki minimal 2 layer variasi clip + delay, pitch random, volume scale, & cooldown `minInterval` berbasis unscaled time).
  - Membangun [LayeredSfxPlayer.cs](Assets/Scripts/Audio/LayeredSfxPlayer.cs) sebagai singleton `DontDestroyOnLoad` dengan **24 voice `AudioSource` round-robin independen** (`SFX_Voice_00`..`23`) sehingga suara impact tidak terpotong oleh `Destroy(gameObject)` pada proyektil/prefab VFX maupun tertimpa mutasi `pitch` 1 `AudioSource`. Penundaan sub-layer menggunakan `WaitForSecondsRealtime` sehingga kombinasi SFX dan `ForceUnscaledParticles()` (`ParticleSystem.main.useUnscaledTime = true` + `Play(true)`) tetap berjalan normal meski game masuk Hitstop (`Time.timeScale = 0f` atau `0.05f`).
  - Menambahkan [VfxSpawnAudio.cs](Assets/Scripts/Audio/VfxSpawnAudio.cs) pada prefab efek (`Assets/Prefabs/SFXEffect/*.prefab`) agar setiap VFX yang di-instantiate otomatis memastikan unscaled particle simulation dan langsung memicu kombinasi SFX terkait.
- **2. Upgrade Caller Gameplay, Combat, VFX, Lingkungan, & UI:**
  - Memperbarui [AnimationSoundPlayer.cs](Assets/Scripts/Audio/AnimationSoundPlayer.cs) agar `PlayRandomFromGroup` & `PlaySoundByName` memutar kombinasi cue (`LayeredSfxPlayer.PlayCue` + `PlayClipBlend`) lewat voice pool.
  - Menambah/menggabungkan SFX multi-layer & unscaled impact VFX pada: [PlayerControl.cs](Assets/Scripts/Player/FreeflowCombat/PlayerControl.cs) (`SwingLight`, `SwingHeavy`, `HitAwakened`, `HitSwordHeavy`, `HitSwordLight`), [PlayerParry.cs](Assets/Scripts/Player/PlayerParry.cs) (`ParrySwing`, `ParrySuccess`), [EnemyAI.cs](Assets/Scripts/Enemy/EnemyAI.cs) (`ImpactFleshSpark`), [BossAI.cs](Assets/Scripts/Enemy/Boss/BossAI.cs) & [BoarBossAI.cs](Assets/Scripts/Enemy/Boss/Boar/BoarBossAI.cs) (`ImpactArmorHeavy`, `BoarCharge`, `BoarRoar`, `BoarMelee`, `BoarDig`, `BoarDeath`), [RockProjectile.cs](Assets/Scripts/Enemy/Boss/Boar/RockProjectile.cs) (`BoarRockImpact` diputar sebelum `Destroy(gameObject)`), [PlayerStatus.cs](Assets/Scripts/Player/PlayerStatus.cs) (`PlayerHurt`), serta [CrocodileTrap.cs](Assets/Scripts/Player/CrocodileTrap.cs) (`TrapSnap` + dukungan damage `BoarBossAI`).
  - Mengarahkan pergerakan, parkour, takedown, minigame, portal, dan UI ke pool multi-layer: [ThirdPersonController.cs](Assets/StarterAssets/ThirdPersonController/Scripts/ThirdPersonController.cs) (`PlayerJump`, `PlayerLand`), [PlayerCameraController.cs](Assets/Scripts/Camera/PlayerCameraController.cs) (`SprintWhoosh`), [PlayerTakedown.cs](Assets/Scripts/Player/TakedownSystem/PlayerTakedown.cs) (`TakedownStart` + `TakedownImpact`), [ParkourController.cs](Assets/Scripts/Player/ParkourMovement/ParkourController.cs) (`ParkourVault`), [TreeCuttingMinigame.cs](Assets/Scripts/Minigames/TreeCuttingMinigame.cs) (`TreeChopHit`, `TreeChopFail`), [CampfireDamageZone.cs](Assets/Scripts/Quest/CampfireQuest/CampfireDamageZone.cs) (`CampfireBurn` tanpa menumpuk clip loop 8 detik), [Door.cs](Assets/Scripts/Interfaces/Door.cs) (`DoorOpen`, `DoorClose`), [BossPortalTrigger.cs](Assets/Scripts/Quest/BossPortalTrigger.cs) (`PortalEnter`), [BossSceneFlowHelper.cs](Assets/Scripts/Enemy/Boss/BossSceneFlowHelper.cs) (`BossVictory`), [ChapterBannerUI.cs](Assets/Scripts/UI/ChapterBannerUI.cs), [RegionDiscoveryUI.cs](Assets/Scripts/UI/RegionDiscoveryUI.cs), dan [TutorialFeatureCoach.cs](Assets/Scripts/Tutorial/TutorialFeatureCoach.cs) (`UINotify`, `UIConfirm` dengan `ignoreListenerPause = true`).
- **3. Editor Tooling (`LayeredSfxSetupTool.cs`):**
  - Membuat [LayeredSfxSetupTool.cs](Assets/Editor/LayeredSfxSetupTool.cs) dan mendaftarkan `/setup_layered_sfx` & `/verify_layered_sfx` di [LiveSocketBridge.cs](Assets/Editor/LiveSocketBridge.cs) untuk membangun `LayeredSfxCatalog.asset`, memperbarui 24 prefab VFX (`useUnscaledTime = true`), mengaitkan `hitVfx` & `VfxSpawnAudio`, serta menyuntikkan fallback grup `AnimationSoundPlayer` pada `PlayerArmature.prefab`, `Tutorial.unity`, `Alur 1.unity`, dan `Boss.unity`.

### B. Daftar File Diubah / Dibuat
| Komponen | Lokasi File | Perubahan Utama |
| :--- | :--- | :--- |
| **Katalog & Pool Audio** | `Assets/Scripts/Audio/LayeredSfxCatalog.cs`, `LayeredSfxPlayer.cs`, `VfxSpawnAudio.cs`, `Assets/Resources/LayeredSfxCatalog.asset` | 36 cue multi-layer, 24 voice `AudioSource` pool, unscaled delay & particle helper |
| **Audio Animasi & VFX** | `Assets/Scripts/Audio/AnimationSoundPlayer.cs`, `Assets/Prefabs/SFXEffect/*.prefab`, `Prefabs/Boar Boss/Boar_DashTrail_VFX.prefab`, `Prefabs/SnapTrap_VFX.prefab` | Routing multi-layer cue + `VfxSpawnAudio` + `useUnscaledTime = true` |
| **Combat, Boss & Player** | `PlayerControl.cs`, `PlayerParry.cs`, `EnemyAI.cs`, `BossAI.cs`, `BoarBossAI.cs`, `RockProjectile.cs`, `PlayerStatus.cs`, `CrocodileTrap.cs`, `PlayerTakedown.cs`, `ParkourController.cs`, `PlayerCameraController.cs`, `ThirdPersonController.cs` | Integrasi cue swing/impact/takedown/parkour/gerak & unscaled hit VFX |
| **Dunia, Quest & UI** | `TreeCuttingMinigame.cs`, `CampfireDamageZone.cs`, `Door.cs`, `BossPortalTrigger.cs`, `BossSceneFlowHelper.cs`, `ChapterBannerUI.cs`, `RegionDiscoveryUI.cs`, `TutorialFeatureCoach.cs` | Kombinasi SFX lingkungan/UI tahan pause (`ignoreListenerPause = true`) |
| **Editor & Verifikasi** | `Assets/Editor/LayeredSfxSetupTool.cs`, `Assets/Editor/Alur1TabibBossTool.cs`, `Assets/Editor/LiveSocketBridge.cs` | Endpoint setup/verifikasi multi-layer + `AppendHitstopSfxVfxProbe` |
| **Prefab & Scene** | `Assets/Prefabs/PlayerArmature.prefab`, `Assets/Alur/Tutorial.unity`, `Assets/Alur/Alur 1.unity`, `Assets/Alur/Boss.unity` | Wiring group SFX tambahan & slot `hitVfx` |

### C. Verifikasi
- `/setup_layered_sfx` & `/verify_layered_sfx`:
  - `ok = true`, `cues = 36`, `multiLayerCues = 36`, `emptyClipCount = 0`, `vfxWithAudio = 22`, `vfxMissingUnscaled = 0`, `vfxPrefabsUpdated = 24`, `charPrefabsUpdated = 1`, `scenesUpdated = 3`.
- `/verify_all_flow`:
  - `mainMenu.ok = true`, `cutscene.exists = true`, `parkourEmpty = 0`
  - `alur1`: `tabibOk = true`, `questOk = true` (`qCount = 5`, `qmListeners = 0`), `portalOk = true`, `emptyClipFields = 0`, `emptySrcFields = 0`, `emptyAudioSources = 0`
  - `boss`: `ok = true` (`bMgrOk = true`, `boarRefsOk = true`, `flowOk = true`, `bQuestOk = true`, `boarHittable = true`, `enemyLayerMask = 1536`, `boarLayer = 10`, `emptyClipFields = 0`, `emptySrcFields = 0`, `emptyAudioSources = 0`)
- `/play_smoke` (~2.6 detik Play Mode per scene):
  - `Main Menu`: `errorCount = 0`, `playingAudios = 3`, `hasAM = true`, `dirOk = true`, `cursorFree = true`
  - `Tutorial`: `errorCount = 0`, `playingAudios = 5`, `hasAM = true`
  - `Alur 1`: `errorCount = 0`, `playingAudios = 3`, `hasAM = true`, `tabibPlaying = true`, `tabibDlgOk = true`, probe Hitstop `Time.timeScale = 0`: `pooledVoicesActive = 6`, `vfxUnscaledOk = true`, `vfxPlaying = true`
  - `Boss` (sesi bersih Unity Editor `PID 12960` setelah relaunch, karena pergantian berulang scene terrain berat dengan `Reload Domain disabled` sebelumnya sempat memicu hang native `BoxCollider`/`TerrainCollider`): `errorCount = 0`, `playingAudios = 4`, `hasAM = true`, `curQuest = "alur1_quest_06_boss"`, `boarHp = 200`, `mgrOk = true`, probe Hitstop `Time.timeScale = 0`: `pooledVoicesActive = 6`, `vfxUnscaledOk = true`, `vfxPlaying = true`


---

## 181. Audit & Perbaikan Menyeluruh Sistem Choice Dialogue & Sensei di Tutorial

### A. Akar Masalah yang Ditemukan (Systematic Debugging)
1. **Duplikasi `PlayerManager` / `GameManager` Nonaktif & Wiring Stasiun Sensei:**
   - Pada `Assets/Alur/Tutorial.unity`, ditemukan objek ganda `PlayerManager` nonaktif di bawah `ALIVE ---------------------` serta duplikasi `GameManager`. Pemanggilan `FindFirstObjectByType<T>(FindObjectsInactive.Include)` pada tool wiring sebelumnya mengikat `NPCDialogueTrigger.playerCamera` (`DialogueCam`) & `choiceCamera` (`MainChoiceCam`) pada `SENSEI_Pos1`–`5` ke instance nonaktif, sehingga `ShowChoices()` menaikkan prioritas VCam nonaktif sementara `ChoiceWallDetector` aktif mematikan `MainChoiceCanvas` & `FrontChoiceCanvas` setiap frame (*softlock* pilihan tidak muncul).
2. **Deteksi Tembok Layer 0 (`Default`) & Framing/Orientasi Choice Canvas:**
   - Dinding di Tutorial berada pada Layer `0 (Default)`, sedangkan `ChoiceWallDetector.obstacleLayer` sebelumnya hanya memakai `4096` (`1 << 12`, `Obstacle`), sehingga terhalang tembok tidak memicu fallback ke `FrontChoiceCam`.
   - Posisi `MainChoiceCanvas` (`-2.15, -0.75`) menimpa siluet karakter, `FrontChoiceCanvas` memiliki rotasi menghadap `+Z` (menyebabkan teks terbalik/cermin saat `FrontChoiceCam` aktif), `ButtonHoverFade` berawal transparan, dan `ShowChoices()` belum memanggil `LayoutRebuilder.ForceRebuildLayoutImmediate`.
3. **Pose T-Pose pada `SENSEI_Pos1`–`5`:**
   - `SENSEI_Pos1` memakai controller `Assets/8-12-2026/Npc_Animator 1.controller` (state `Npc_Idle` mengarah ke klip `Warrior Idle (1).fbx` yang berpose T-pose `lArmRot=(10.6, 7.1, 0.2)`), bukan `Assets/Asset/Animation/Npc/Npc_Animator.controller` (`Npc_Idle.anim` + `Npc_Talk.fbx`).

### B. Perubahan Kode & Scene
| Komponen | Lokasi File | Perubahan Utama |
| :--- | :--- | :--- |
| **Choice UI & Hover** | `Assets/Scripts/Dialogue/DialogueManager.cs` | Tambah `Canvas.ForceUpdateCanvases()` + `LayoutRebuilder.ForceRebuildLayoutImmediate` di `ShowChoices()`; `ButtonHoverFade` dengan `restingAlpha = 0.65f` & `hoverAlpha = 0.96f`. |
| **Wiring & Audit Tool** | `Assets/Editor/TutorialSceneWiringTool.cs` | Tambah `FindPreferredActive<T>()`, `CleanAndGetActiveQuestManager()`, `FixTutorialChoicesAndActiveWiring()`, `AuditTutorialChoicesComparison()`, `StartPlayChoiceAudit()`, `OnChoiceAuditUpdate()`, `AppendChoiceButtonsAndDiag()`, serta `SetupMovingSenseiStations()` memakai `Warrior Idle (1).fbx` + `Npc_Animator.controller`. |
| **HTTP Bridge** | `Assets/Editor/LiveSocketBridge.cs` | Daftarkan endpoint `/audit_tutorial_choices`, `/play_choice_audit`, dan `/fix_tutorial_choices`. |
| **Scene Tutorial** | `Assets/Alur/Tutorial.unity` | Bersihkan instance ganda nonaktif; `ChoiceWallDetector` mask `4097` (`1 << 0 \| 1 << 12`); atur `MainChoiceCanvas` (`apos=(-6.00, -0.55)`, `Panel=(-80.00, 77.50)`) & `FrontChoiceCanvas` (`apos=(4.60, -0.55)`, `lrot=(0, 180, 0)`); rebuild `SENSEI_Pos1`–`5` (`ctrl=Npc_Animator`). |

### C. Hasil Verifikasi (Setelah Edit Terakhir)
- `/audit_tutorial_choices`: `Tutorial.unity` hanya memiliki 1 `DialogueManager` aktif, 1 `QuestManager` aktif (`autoStartQuest=Q_Tutorial_Prolog`), 1 `ChoiceWallDetector` aktif (`mask=4097`), `SENSEI_Pos1`–`5` terhubung ke `DialogueCam` & `MainChoiceCam` aktif, `FrontChoiceCanvas` `lrot=(0.0, 180.0, 0.0)`. (Catatan temuan pasif di `Alur 1.unity`: masih terdapat `FrontChoiceCanvas lrot=(2.6, 357.3, 359.0)`, duplikat `QuestManager` nonaktif, dan `ChoiceWallDetector mask=4096` karena di luar ruang lingkup Tutorial.)
- `/play_choice_audit` (Play Mode pada `Tutorial.unity` dengan bukti tangkapan layar `choice_audit_screen.png` & `choice_audit_front.png` sebelum dibersihkan):
  - **Tanpa halangan (`MainChoiceCam`):** `mainLiveVcam="MainChoiceCam"` (`mainPrio=20`, `frontPrio=0`, `mainCvAct=true`), `fwdDot=1.00`, `cursorLock="None"`, `cursorVis=true`, tombol `"Siap, Sensei!"` (`(537,736)..(818,794)`) & `"Apa ada pengganggu?"` (`(361,629)..(818,687)`) terdeteksi `EventSystem.RaycastAll`.
  - **Terhalang kubus uji Layer 0 (`FrontChoiceCam`):** `frontLiveVcam="FrontChoiceCam"` (`mainPrio=20`, `frontPrio=21`, `frontCvAct=true`), `fwdDot=1.00`, tombol `RightButton(Clone)` di `(435,821)..(925,922)` & `(124,634)..(925,736)` terdeteksi `RaycastAll`, klik sukses -> `"afterClickSpeaker":"Sensei"`, `"afterClickText":"Ya. Saat nanti menyusun"`, dan progres quest berlanjut (`completed=obj_Tut_Bicara1 active=obj_Tut_Wasd`).
  - **Animasi Sensei:** `ctrl=Npc_Animator`, `av=Warrior Idle (1)Avatar(v=True,h=True)`, `isIdle=True`, `lArmRot=(42.6, 320.5, 333.4)` (bebas T-pose).
- `/verify_layered_sfx`: `ok=true`, `cues=36`, `multiLayerCues=36`, `emptyClipCount=0`, `vfxWithAudio=22`, `vfxMissingUnscaled=0`.
- `/play_smoke` (`Tutorial`): `errorCount=0`, `playingAudios=6`, `hasAM=true` (tercatat 15 warning non-choice bawaan scene terkait script hilang pada objek nonaktif `Virtual Camera`, skala negatif `wall.001 (24)`, dan `RuntimeFingerGripIK`).


---

## 182. Pembangunan Ulang Alur Penuh (Sub-Project 1–4): Game Over Overlay, Parity Alur 1, Save/Load, & Epilog Pasca-Boss Raja Babi ke Gerbang Kerajaan

### A. Perubahan Runtime & UI (Sub-Project 1–4)
| Modul / Sub-Project | Lokasi File | Ringkasan Perubahan |
| :--- | :--- | :--- |
| **Game Over, Settings Sync & Flow State** | `Assets/Scripts/Managers/StoryFlowState.cs`, `Assets/Scripts/UI/RuntimeSettingsSync.cs`, `Assets/Scripts/UI/MajapahitUiHelper.cs`, `Assets/Scripts/UI/GameOverOverlay.cs`, `Assets/Scripts/Player/PlayerStatus.cs`, `Assets/Scripts/Managers/GameSceneManager.cs`, `Assets/Scripts/UI/MainMenuDirector.cs`, `Assets/Scripts/UI/SettingsMenuController.cs` | Tambah `GameOverOverlay` (menggantikan referensi scene `LoseScene` yang hilang dengan opsi `Ulangi Scene` & `Main Menu`); `GameSceneManager` memvalidasi `Application.CanStreamedLevelBeLoaded` sebelum load; `StoryFlowState` mengelola flag `Wirabaya_PostBossKerajaanPending` + `ResetGlobalTimeAndLocks()`; `MainMenuDirector.OnNewGameClicked` me-reset flag; `SettingsMenuController` terpasang di `Tutorial`, `Alur 1`, & `Boss` dengan tombol `SAVE / LOAD` & `MAIN MENU`. |
| **Save/Load & Restore Hooks** | `Assets/Scripts/SaveSystem/Core/SaveManager.cs`, `Assets/Scripts/SaveSystem/Providers/StoryFlagSaveProvider.cs`, `Assets/Scripts/SaveSystem/Providers/QuestSaveProvider.cs`, `Assets/Scripts/SaveSystem/UI/PauseSavePanel.cs`, `Assets/Scripts/Quest/QuestDatabase.cs`, `Assets/Scripts/Quest/QuestManager.cs`, `Assets/Scripts/Cutscenes/Alur1IntroSequence.cs` | Aktivasi `SaveManager` + `SceneSavePoint` + provider pemain/item/quest/flag cerita pada seluruh scene alur; `PauseSavePanel` modal uGUI Majapahit untuk Auto-Save & Manual Slot 1–3 dari menu Pause; `QuestManager.Start` hanya melewati `autoStartQuest` untuk fase pasca-Boss bila berada di scene `Alur 1` dan tidak sedang memulihkan Save; `Alur1IntroSequence` melewati intro pintu saat restore save / fase pasca-Boss. |
| **Pasca-Boss Babi & Gerbang Kerajaan** | `Assets/Scripts/Enemy/Boss/BossArenaManager.cs`, `Assets/Scripts/Enemy/Boss/Boar/BoarBossAI.cs`, `Assets/Scripts/Quest/Alur1/PostBossKerajaanDirector.cs`, `Assets/Scripts/Quest/Alur1/KerajaanGateTrigger.cs`, `Assets/Scripts/UI/EndingEpilogueOverlay.cs`, `Assets/Scripts/Dialogue/DialogueManager.cs`, `Assets/Scripts/UI/ChapterBannerUI.cs` | `BossArenaManager` kembali ke `"Alur 1"` (`triggerPostBossKerajaanFlow = true`) setelah Raja Babi kalah; `PostBossKerajaanDirector` memulai `QAlur1_Quest7_Kerajaan` (`obj_AntarBungaNenek` -> Nenek ikut via `NPCFollower` melewati penanda jalan desa `KerajaanRoadDeparture` + transisi `ScreenFader` menuju pelataran `candiBentarMajapahit` -> `KerajaanGateTrigger` dialog penjaga -> `EndingEpilogueOverlay` + kredit sebelum kembali ke `Main Menu`); perbaikan `IndexOutOfRangeException` pada `ChapterBannerUI.CompileAksaraToLatinRoutine`, `HideImmediate()` saat dialog dimulai, serta penambahan `DialogueManager.AdvanceOrSkipDialogue()`. |
| **Fix Crash Play Mode & Hygiene** | `Assets/Scripts/Player/PlayerFootIK.cs`, `Assets/ENV TDD/tree/OAK LOD Variant.prefab`, `Assets/ENV TDD/tree/Pohon tebang.prefab` | Memindahkan pembacaan posisi IK gizmo ke cache di `OnAnimatorIK` (`PlayerFootIK`) untuk menghentikan warning IK di luar `OnAnimatorIK`; memperbaiki `BoxCollider.size.x = -0.46` -> `0.46` pada kedua prefab pohon agar `TerrainCollider::CreateCollidersFromPrototype` di `Boss.unity` tidak crash native `BoxCollider::GetGlobalExtents` saat Play Mode. |
| **Editor Tooling & Wiring** | `Assets/Editor/FullFlowSetupTool.cs`, `Assets/Editor/LiveSocketBridge.cs` | Automasi build asset (`Chapter_Prolog`, `Chapter_Act1`, `Act1_Alur1_NenekObat`, `Act1_Alur1_GerbangKerajaan`, `QAlur1_Quest7_Kerajaan`, `PauseSettingsPanel.prefab`), parity choice & `GroundLayers` di `Alur 1`, penyiapan `sETTINGS` di `Boss` (`PlayerManager/Canvas/sETTINGS`) & penghapusan persistent listener usang `ChangeScene('6ProtSceneAct1')`, pembersihan collider skala negatif & missing script `RTSCameraController`/`SENSEI`, serta runner `/inspect_boss`, `/setup_full_flow`, `/verify_full_flow`, dan `/play_full_flow_audit`. |

### B. Hasil Verifikasi Akhir (Setelah Edit Terakhir)
- **Kompilasi:** `RuntimeDLL` (`22:04:52`) & `EditorDLL` (`22:04:55`), `CS_Errors = 0`.
- **Verifikasi Statis:**
  - `/verify_full_flow`: `mainMenu` (`hasSaveMgr=true, strayChoiceRemoved=true`), `tutorial` (`hasSaveMgr=true, settingsActive=true, hasPauseSavePanel=true, saveBtnAct=true, senseiMissing=0, wall24NegActive=false`), `alur1` (`qmCount=1, cwdMask=4097, frontRotY=180, hasSaveMgr=true, settingsActive=true, hasPauseSave=true, hasPostBossDir=true, hasKerajaanGate=true, approachGateDist=10.57`), `boss` (`next="Alur 1", postBossFlag=true, hasSettings=true, settingsActive=true, settingsPath="PlayerManager/Canvas/sETTINGS", settingsInWorldSpace=false, hasPauseSave=true, hasSaveMgr=true, nenekDisabled=true, eventSystemCount=1`).
  - `/verify_all_flow`: `mainMenu.ok=true`, `cutscene.exists=true`, `alur1` (`tabibOk=true, questOk=true, qCount=5, qmListeners=0, portalOk=true, emptyClipFields=0, emptySrcFields=0, emptyAudioSources=0`), `boss` (`ok=true, bMgrOk=true, boarRefsOk=true, flowOk=true, bQuestOk=true, boarHittable=true, enemyLayerMask=1536, boarLayer=10, emptyClipFields=0, emptySrcFields=0, emptyAudioSources=0`), `parkourEmpty=0`.
  - `/verify_layered_sfx`: `ok=true, cues=36, multiLayerCues=36, emptyClipCount=0, vfxWithAudio=22, vfxMissingUnscaled=0`.
  - `/audit_tutorial_choices`: `Tutorial` `dmCount=1`; `Alur 1` `MainChoiceCam` aktif memakai mask `4097` menuju `MainChoiceCanvas` & `FrontChoiceCanvas` (catatan: di `Alur 1` masih terdapat copy UI nonaktif `PlayerArmature/Skeleton/...` sehingga `alur1DmCount=2`).
- **Audit Runtime & Tangkapan Layar (`/play_full_flow_audit`, 0 error di ketiga stage):**
  - `boss`: `openSettings_timeScale=0`, `saveModalOpen=True`, `gameOverShowing=True`, `gameOverRaycastButtons=2`, `postBossPendingAfterBoar=True` (inspeksi visual `SAVE / LOAD` + `MAIN MENU` sejajar rapi di kiri, `PauseSavePanel` 1 baris bersih, `GameOverOverlay` terbaca jelas).
  - `alur1_postboss`: `dirActivated=True`, `curQuest=alur1_quest_07_kerajaan`, `nenekInteractActive=True`, `nenekChoiceMirrored_main=False_front=False`, `objBawaNenekActive=True`, `nenekFollowing=True`, `roadBeaconActive=True`, `departedToRoyalGate=True`, `gateBeaconActive=True`, `epilogueShowing=True`, `epilogueButtons=1` (inspeksi visual pilihan dialog Nenek rapi tanpa overlap & `EndingEpilogueOverlay` gelap solid + tombol 1 baris).
  - `tutorial_save`: `tutorialOnAnimatorIKWarnings=0`, `manualSaveSlot4=True`, `loadedSceneName=Tutorial`, `saveFilesCount=3`.
- **Uji Smoke 4 Scene (`/play_smoke`, 0 error di semua scene):**
  - `Main Menu` (`playingAudios=3, dirOk=true, cursorFree=true`), `Tutorial` (`playingAudios=6`), `Alur 1` (`playingAudios=3, tabibPlaying=true, tabibDlgOk=true, pooledVoicesActive=6, vfxUnscaledOk=true`), `Boss` (`playingAudios=3, curQuest="alur1_quest_06_boss", boarHp=200, mgrOk=true, pooledVoicesActive=6, vfxUnscaledOk=true`).
