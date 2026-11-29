# Roll-a-Ball Plus

Proyek ini dibuat dari tutorial Unity Learn [Roll-a-Ball](https://learn.unity.com/course/roll-a-ball), lalu ditambah **2 modifikasi**: bola bisa melompat, dan ada batas waktu dengan kondisi kalah serta restart.

![Screenshot](Docs/screenshot.png)

- **Unity:** 6000.6.0f1 (Unity 6), template Universal 3D (URP)
- **Scene:** `Assets/Scenes/MiniGame.unity`
- **Kontrol:** WASD / panah = gerak, **Space** = lompat, **R** = restart

## Bagian dari tutorial (dasar)

| Script | Fungsi |
|---|---|
| `PlayerController.cs` | Menggerakkan bola dengan `Rigidbody.AddForce` dari action `Move` (Input System, `PlayerInput` mode *Send Messages*). Pick up dihitung di `OnTriggerEnter`. |
| `CameraController.cs` | Kamera mengikuti bola dengan offset tetap (`LateUpdate`). |
| `Rotator.cs` | Memutar pick up. |

Arena (plane 20×20 + 4 dinding), 12 pick up bertag `PickUp`, teks `Count`, dan teks menang dibuat sama seperti di tutorial.

---

## Modifikasi 1: Lompat (dengan *ground check*)

**Bagian yang diubah:** `Assets/Scripts/PlayerController.cs` dan susunan pick up di scene.

**Masalah di versi tutorial:** bola hanya bisa bergerak di bidang datar (sumbu X–Z). Tidak ada gerakan vertikal, jadi permainannya terlalu sederhana.

**Cara kerjanya:**
1. Action `Jump` (Space / tombol A gamepad) dari `InputSystem_Actions` memanggil `OnJump()`. Fungsi ini hanya menyalakan flag `jumpRequested`.
2. Di `FixedUpdate()` (karena memakai physics), flag diperiksa. Jika bola **sedang menyentuh tanah**, diberi gaya ke atas:
   ```csharp
   rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
   ```
3. Pengecekan tanah (`IsGrounded()`) memakai `Physics.Raycast` dari tengah bola ke bawah sejauh `jari-jari + 0.1`. Kalau raycast mengenai collider, berarti bola ada di tanah. Ini mencegah **lompat berkali-kali di udara** (*infinite jump*).
4. Supaya lompat benar-benar berguna, **4 dari 12 pick up dibuat melayang** (y = 1.6, nama `PickUp (Jump) 1–4`). Tanpa lompat, keempatnya tidak bisa diambil, jadi pemain tidak bisa menang.

Nilai `jumpForce` (default 5) bisa diatur dari Inspector.

## Modifikasi 2: Batas waktu, kondisi kalah, dan restart

**Bagian yang ditambah:** script baru `Assets/Scripts/GameManager.cs`, teks `TimerText` dan `LoseText` di Canvas.

**Masalah di versi tutorial:** tidak ada tantangan karena pemain tidak mungkin kalah, dan setelah menang permainan tidak bisa diulang tanpa keluar dari Play Mode.

**Cara kerjanya:**
1. **Countdown:** `GameManager` mengurangi `timeLeft` (default 45 detik) setiap frame dengan `Time.deltaTime`, lalu menampilkannya di `TimerText`. Saat sisa waktu ≤ 10 detik, teks berubah **merah** sebagai peringatan.
2. **Bonus waktu:** setiap pick up yang diambil menambah **+2 detik** (`bonusTimePerPickUp`). `PlayerController` memanggil `GameManager.Instance.OnPickUpCollected(count)`.
3. **Menang / kalah:**
   - Semua pick up terambil → teks *You Win!*
   - Waktu habis, **atau** bola jatuh keluar arena (y < -5, bisa terjadi karena sekarang bola bisa melompat) → teks *Game Over!*
   - Di kedua kondisi, bola dibekukan (`Rigidbody.isKinematic = true`) dan timer berhenti.
4. **Restart:** tombol **R** (atau Start di gamepad) memuat ulang scene dengan `SceneManager.LoadScene(...)`.
5. Jumlah total pick up tidak di-hardcode 12, tapi dihitung otomatis dengan `FindGameObjectsWithTag("PickUp")`. Jadi kalau pick up ditambah atau dikurangi di scene, kondisi menang tetap benar.

Semua angka (`timeLimit`, `bonusTimePerPickUp`, `lowTimeWarning`, `fallLimitY`) bisa diubah dari Inspector pada objek `GameManager`.

---

## Struktur folder

```
Assets/
├── Scenes/MiniGame.unity
├── Scripts/            PlayerController, CameraController, Rotator, GameManager
├── Prefabs/PickUp.prefab
├── Materials/          Background, Wall, Player, PickUp
├── Editor/SceneBuilder.cs   (Tools > Roll-a-Ball > Build Scene: membangun ulang scene)
└── Tests/GameplayTests.cs   (PlayMode test)
```

## Pengujian

Ada 5 PlayMode test (`Window > General > Test Runner > PlayMode`) dan semuanya lulus:
- bola naik ketika lompat, dan tidak bisa lompat lagi saat di udara;
- action `Jump` terhubung ke tombol Space;
- pick up melayang tidak bisa diambil tanpa lompat;
- waktu habis → Game Over;
- semua pick up terambil → You Win, dan setiap pick up menambah waktu.

## Cara menjalankan

1. Buka folder ini lewat Unity Hub (*Add project from disk*) dengan Unity 6000.6.
2. Buka `Assets/Scenes/MiniGame.unity`, lalu tekan **Play**.
