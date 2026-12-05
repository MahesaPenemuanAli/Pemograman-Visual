# 💻 Catatan & Log Praktikum: Pemrograman Visual (Visual Basic .NET)






Dokumentasi komprehensif, catatan materi, dan implementasi kode praktikum **Pemrograman Visual** menggunakan platform **Visual Studio (.NET / Windows Forms — Visual Basic .NET)** pada Program Studi **D3 Teknik Informatika, Universitas Sumatera Utara** (Mahesa Penemuan Ali — `241712064`).

---

## 📝 Daftar Isi

- [Struktur Repositori](#-struktur-repositori)
- [Pertemuan 01: Pengantar Pemrograman Visual & Setup Environment](#pertemuan-01-pengantar-pemrograman-visual--setup-environment)
- [Pertemuan 02: Arsitektur GUI, Komponen Dasar, dan Event Handling](#pertemuan-02-arsitektur-gui-komponen-dasar-dan-event-handling)
- [Pertemuan 03: Operator, Struktur Kendali, dan Validasi Input](#pertemuan-03-operator-struktur-kendali-dan-validasi-input)
- [Pertemuan 04: Struktur Percabangan dan Perulangan](#pertemuan-04-struktur-percabangan-dan-perulangan)
- [Pertemuan 05: Modul, Fungsi, dan Array](#pertemuan-05-modul-fungsi-dan-array)
- [Pertemuan 06: Koneksi Database PostgreSQL dan CRUD Dasar](#pertemuan-06-koneksi-database-postgresql-dan-crud-dasar)
- [Pertemuan 07: Validasi Input, Error Handling & Naming Convention](#pertemuan-07-validasi-input-error-handling--naming-convention)
- [Pertemuan 08: DataGridView, Array & Koleksi Data](#pertemuan-08-datagridview-array--koleksi-data)
- [Pertemuan 09–10: Evaluasi, Latihan & Perbaikan Responsi](#pertemuan-0910-evaluasi-latihan--perbaikan-responsi)
- [Pertemuan 11: Pemanggilan Windows API (P/Invoke & Global HotKey)](#pertemuan-11-pemanggilan-windows-api-pinvoke--global-hotkey)
- [Pertemuan 12: Multiple Document Interface (MDI)](#pertemuan-12-multiple-document-interface-mdi)
- [Daftar Tugas, Kuis & Proyek Akhir](#-daftar-tugas-kuis--proyek-akhir)
- [Referensi Shortcut Visual Studio](#-referensi-shortcut-visual-studio)

---

## 📂 Struktur Repositori

Berikut pemetaan lengkap folder yang ada di repositori ini sesuai urutan pertemuan, tugas, responsi, dan proyek akhir:

```text
Pemograman-Visual/
├── Visual pemograman/                               # Slide materi kuliah PDF (Pertemuan 1–8)
│
├── Pertemuan2-Komponen-visual/                      # Pertemuan 02: Komponen Dasar & Event Handling
├── Pertemuan3-Operator-Struktur-Kendali/            # Pertemuan 03: Operator, If...Then & Validasi
├── Pertemuan4-Struktur Percabangan/                 # Pertemuan 04: Percabangan & Perulangan
├── Pertemuan5-Modul-Fungsi-Array/                   # Pertemuan 05: Modul, Sub/Function & Array
├── Pertemuan6/                                      # Pertemuan 06: Koneksi PostgreSQL (Npgsql) & CRUD
├── FormPendaftaran/                                 # Pertemuan 07: Validasi, ErrorProvider & Try...Catch
├── DataMahasiswa/                                   # Pertemuan 08: DataGridView, Array, List & DataTable
├── Pertemuan11/                                     # Pertemuan 11: Windows API (Timer Presentasi, P/Invoke)
├── DemoWindowsApi/                                  # Referensi/Demo Pertemuan 11 (Windows API)
├── kode/AdministrasiMahasiswaMdi/                   # Pertemuan 12: Multiple Document Interface (MDI)
│
├── Tugas1_241712064_Mahesa Penemuan Ali/            # Tugas 01: Aplikasi Login & Perhitungan Pajak
├── Mahesa Penemuan Ali_24712064_B_Tugas5/           # Tugas 05: Perhitungan Harga Laundry
├── Form Peminjaman Buku/                            # Tugas 07: Form Peminjaman Buku + CSV
├── Inventaris Buku Perpustakaan_Tugas8/             # Tugas 08: Inventaris Buku Perpustakaan
│
├── Latihan Responsi/                                # Latihan Responsi: Pengelolaan Nilai Mahasiswa
├── 241712064_Mahesa Penemuan Ali_PerbaikanResponsi/ # Perbaikan Responsi: Aplikasi Kasir Layanan
├── Kuis-PemogramanVisual/                           # Kuis: Aplikasi CRUD Inventaris Data Barang
├── kuis/                                            # Salinan proyek Kuis (Kuis-PemogramanVisual)
├── Tugas-Akhir-Vispro/                              # Submodule Git: Vispro-Final-Project (Tugas Akhir)
└── README.md                                        # Dokumentasi utama repositori
```

---

## Pertemuan 01: Pengantar Pemrograman Visual & Setup Environment

> **Materi:** Konsep dasar & instalasi lingkungan pengembangan (tanpa folder proyek kode).

### Ringkasan Materi
- **Konsep Dasar Visual Programming:** Pendekatan pengembangan aplikasi desktop berbasis antarmuka grafis (*WYSIWYG* — *What You See Is What You Get*) di mana komponen visual disusun di Designer lalu diberi logika melalui event.
- **Karakteristik & Paradigma:** Berbasis *Event-Driven Programming* dan *Object-Oriented Programming (OOP)* di atas ekosistem **.NET**.
- **Kelebihan & Keterbatasan:** Mempercepat pembuatan antarmuka desktop Windows dan mudah dipelajari, namun Windows Forms utamanya menargetkan sistem operasi Windows.
- **Setup Environment:** Instalasi **Visual Studio Community** dengan workload **.NET desktop development** (template **Windows Forms App — Visual Basic**).

---

## Pertemuan 02: Arsitektur GUI, Komponen Dasar, dan Event Handling

> **Folder Proyek:** [Pertemuan2-Komponen-visual/](https://www.google.com/search?q=.%2FPertemuan2-Komponen-visual)

### Ringkasan Materi
- **Arsitektur GUI Windows Forms:** Memisahkan file desain antarmuka (`Form1.Designer.vb`) dengan file logika program (`Form1.vb`).
- **Komponen Dasar:** `Form`, `Label`, `TextBox`, `Button`, `ComboBox`, `CheckBox`, `RadioButton`, dan `PictureBox`.
- **Properti Esensial:** `(Name)`, `Text`, `Font`, `BackColor`, `ForeColor`, `Enabled`, `Visible`, `StartPosition`, dan `ReadOnly`.
- **Event-Driven Programming:** Program bereaksi terhadap aksi pengguna seperti `Click`, `TextChanged`, `SelectedIndexChanged`, dan `Load` melalui prosedur `Private Sub ... Handles ...`.

---

## Pertemuan 03: Operator, Struktur Kendali, dan Validasi Input

> **Folder Proyek:** [Pertemuan3-Operator-Struktur-Kendali/](https://www.google.com/search?q=.%2FPertemuan3-Operator-Struktur-Kendali)

### Ringkasan Materi
- **Operator:** Aritmatika (`+`, `-`, `*`, `/`, `\`, `Mod`), perbandingan (`=`, `<>`, `<`, `>`, `<=`, `>=`), dan logika (`AndAlso`, `OrElse`, `Not`).
- **Struktur Percabangan:** Penggunaan `If...Then...ElseIf...Else` dan `Select Case` untuk klasifikasi nilai dan logika keputusan.
- **Validasi Input Dasar:**
  - Konversi aman menggunakan `Integer.TryParse` agar tidak crash saat input bukan angka.
  - Validasi rentang nilai (misalnya 0–100).
  - Pembatasan karakter input secara langsung melalui event `KeyPress` (`e.Handled = True`).

---

## Pertemuan 04: Struktur Percabangan dan Perulangan

> **Folder Proyek:** [Pertemuan4-Struktur Percabangan/](https://www.google.com/search?q=.%2FPertemuan4-Struktur%2520Percabangan)

### Ringkasan Materi
- **Konsep Perulangan:** Menjalankan blok kode berulang kali secara otomatis untuk memproses deret angka atau kumpulan data.
- **Struktur Perulangan di VB.NET:**
  - `For...Next` dengan nilai menaik maupun menurun (`Step -1`).
  - `For Each...Next` untuk iterasi koleksi/array.
  - `Do While...Loop` / `While...End While` untuk perulangan berbasis kondisi.
- **Kombinasi Percabangan & Perulangan:** Menerapkan kondisi `If` di dalam loop serta nested loop untuk menyusun pola atau mengisi daftar output.

---

## Pertemuan 05: Modul, Fungsi, dan Array

> **Folder Proyek:** [Pertemuan5-Modul-Fungsi-Array/](https://www.google.com/search?q=.%2FPertemuan5-Modul-Fungsi-Array)

### Ringkasan Materi
- **Modularisasi (`Module`):** Memisahkan fungsi/prosedur pembantu ke file modul tersendiri agar kode bersih dan dapat dipakai ulang lintas form.
- **Perbedaan `Sub` dan `Function`:**
  - `Sub` (Procedure) menjalankan serangkaian aksi tanpa mengembalikan nilai.
  - `Function` menjalankan proses dan mengembalikan nilai bertipe tertentu menggunakan `Return`.
- **Array 1 Dimensi & 2 Dimensi:** Penyimpanan kumpulan data bertipe sama dengan ukuran tetap (`Dim arr(n) As TipeData`, pengubahan ukuran dengan `ReDim Preserve`), serta iterasi menggunakan `GetUpperBound(0)` dan `GetUpperBound(1)`.

---

## Pertemuan 06: Koneksi Database PostgreSQL dan CRUD Dasar

> **Folder Proyek:** [Pertemuan6/](https://www.google.com/search?q=.%2FPertemuan6)

### Ringkasan Materi
- **Integrasi PostgreSQL dengan `Npgsql`:** Menghubungkan aplikasi Windows Forms VB.NET ke database PostgreSQL melalui paket NuGet `Npgsql`.
- **Connection String & Manajemen Koneksi:** Menyimpan dan membaca parameter koneksi (`Host`, `Port`, `Username`, `Password`, `Database`) serta membuka/menutup `NpgsqlConnection` secara aman.
- **Alur CRUD Dasar:**
  - **Read:** Menjalankan query `SELECT` menggunakan `NpgsqlDataAdapter` ke `DataTable` lalu menampilkannya di `DataGridView`.
  - **Create / Update / Delete:** Menjalankan query `INSERT`, `UPDATE`, dan `DELETE` dengan parameter menggunakan `NpgsqlCommand` (`ExecuteNonQuery`) untuk mencegah SQL Injection.

---

## Pertemuan 07: Validasi Input, Error Handling & Naming Convention

> **Folder Proyek:** [FormPendaftaran/](https://www.google.com/search?q=.%2FFormPendaftaran)  
> **Tugas Terkait:** [Form Peminjaman Buku/](https://www.google.com/search?q=.%2FForm%2520Peminjaman%2520Buku) (Tugas 07)

### Ringkasan Materi
- **Naming Convention Kontrol:** Pola `prefix` (3 huruf kecil) + `NamaFungsi` (PascalCase), diubah pada properti `(Name)` sebelum membuat event handler:
  - `frm` (Form), `lbl` (Label), `txt` (TextBox), `btn` (Button), `cbo` (ComboBox), `lst` (ListBox), `chk` (CheckBox), `rdo` (RadioButton), `grp` (GroupBox), `dgv` (DataGridView), `dtp` (DateTimePicker), `err` (ErrorProvider).
- **Tiga Jenis Error & `Try...Catch...Finally`:**
  - *Syntax Error* (kesalahan penulisan kode), *Runtime Error / Exception* (`FormatException`, `InvalidCastException`, `OverflowException`, `DivideByZeroException`, `IOException`), dan *Logic Error*.
  - Prinsip utama: **cegah dengan validasi apa yang bisa dicegah; tangkap dengan `Try...Catch` apa yang di luar kendali program** (seperti penulisan file CSV). Letakkan `Catch` spesifik di atas, `Catch ex As Exception` paling bawah, dan bersihkan resource (misalnya `penulis.Close()`) di blok `Finally`.
- **Validasi dengan `TryParse` & `ErrorProvider`:**
  - Menghindari `Val()` karena meloloskan teks seperti `"12abc"` menjadi `12`.
  - Menangani perbedaan pemisah desimal (koma vs. titik) dengan `CultureInfo.InvariantCulture`.
  - Menampilkan semua kesalahan sekaligus melalui ikon `ErrorProvider` (`errInput.Clear()`, `errInput.SetError(...)`) dalam fungsi `ValidasiInput() As Boolean`.

### Struktur File Proyek (`FormPendaftaran`)
| File | Peran |
|---|---|
| `FrmUtama.vb` | Form pembuka dengan tombol navigasi ke form praktik |
| `FrmUjiKonversi.vb` | Perbandingan `CInt`, `Val`, `TryParse`, `Try...Catch`, dan `Catch` bertingkat |
| `FrmPendaftaran.vb` | Form pendaftaran mahasiswa dengan `Option Strict On`, validasi NIM (9 digit & unik), `ErrorProvider`, dan ekspor ke `data-mahasiswa.csv` |
| `ModValidasi.vb` | Modul helper validasi (`Kosong`, `SemuaDigit`, `CobaDesimal`) |

---

## Pertemuan 08: DataGridView, Array & Koleksi Data

> **Folder Proyek:** [DataMahasiswa/](https://www.google.com/search?q=.%2FDataMahasiswa)  
> **Tugas Terkait:** [Inventaris Buku Perpustakaan\_Tugas8/](https://www.google.com/search?q=.%2FInventaris%2520Buku%2520Perpustakaan_Tugas8) (Tugas 08)

### Ringkasan Materi
- **Mengisi `DataGridView`:**
  - **Manual (Unbound):** Membuat kolom sendiri dan menambahkan baris lewat `Rows.Add()` (contoh: nested loop dari Array 2D). Tidak boleh dicampur dengan `DataSource` karena memicu `InvalidOperationException`.
  - **Bound (`DataSource`):** Menghubungkan sumber data melalui perantara **`BindingSource`** dengan pola `List(Of T) / DataTable → BindingSource → DataGridView`.
- **Perbandingan Sumber Data:**

| Aspek | Array 2D | `List(Of T)` + Class | `DataTable` |
|---|---|---|---|
| Ukuran | Tetap | Dinamis | Dinamis |
| Tipe per kolom | Satu tipe (`String`) | Sesuai `Public Property` | Sesuai tipe kolom |
| Urut lewat header | Ya (sebagai teks) | Tidak | Ya |
| `BindingSource.Filter` | Tidak | Tidak (diabaikan) | Ya |
| Cocok untuk | Data kecil & statis | Data diolah di kode | Butuh filter & sort |

- **Merapikan Kolom & Pencarian Data:**
  - Pengaturan kolom (`HeaderText`, format `"N2"`, `Alignment`, `FillWeight`, `AutoSizeColumnsMode`) dilakukan **setelah** `DataSource` diisi.
  - Pencarian pada `DataTable` memakai `BindingSource.Filter` (dengan pengaman karakter `' [ ] * %`), sedangkan pencarian pada `List(Of T)` memakai perulangan `For Each`.

### Struktur File Proyek (`DataMahasiswa`)
| File | Peran |
|---|---|
| `FrmUtama.vb` | Menu utama menuju 4 form demonstrasi |
| `FrmDariArray.vb` | Mengisi `DataGridView` secara manual dari Array 2 dimensi |
| `FrmDariList.vb` | Menampilkan dan menambah `List(Of Mahasiswa)` melalui `BindingSource` |
| `FrmDataTable.vb` | Pengelolaan `DataTable`, perapian kolom, dan filter `BindingSource.Filter` |
| `FrmCariList.vb` | Pencarian data pada `List(Of Mahasiswa)` menggunakan perulangan |
| `Mahasiswa.vb` & `ModDataContoh.vb` | Model class `Mahasiswa` dan generator data contoh |

---

## Pertemuan 09–10: Evaluasi, Latihan & Perbaikan Responsi

> **Folder Proyek:**
> - [Latihan Responsi/](https://www.google.com/search?q=.%2FLatihan%2520Responsi)
> - [241712064\_Mahesa Penemuan Ali\_PerbaikanResponsi/](https://www.google.com/search?q=.%2F241712064_Mahesa%2520Penemuan%2520Ali_PerbaikanResponsi)

Evaluasi praktikum tengah semester yang mengintegrasikan materi validasi input, modularisasi, class/koleksi, `DataTable`, `BindingSource`, dan `DataGridView`:

- **Latihan Responsi — Pengelolaan Nilai Mahasiswa (`Latihan Responsi/`):**
  - Menghitung nilai akhir berbobot (**Tugas 30% + UTS 30% + UAS 40%**) dan menentukan **Grade A–E**.
  - Menggunakan `BindingSource` (`bsMahasiswa`, `bsRekap`), `DataTable` (`tabelRekap`), `DataGridView`, filter jurusan (`cboFilterJurusan`), pencarian, serta hapus data.
- **Perbaikan Responsi — Aplikasi Kasir Layanan (`241712064_Mahesa Penemuan Ali_PerbaikanResponsi/`):**
  - Terdiri dari `FrmKasir.vb`, `ModTarif.vb`, dan model class `Pesanan.vb`.
  - Mengelola daftar pesanan menggunakan `List(Of Pesanan)`, `BindingSource` (`bsPesanan`), dan `DataGridView` (`dgvPesanan`) beserta perhitungan total biaya layanan.

---

## Pertemuan 11: Pemanggilan Windows API (P/Invoke & Global HotKey)

> **Folder Proyek:** [Pertemuan11/](https://www.google.com/search?q=.%2FPertemuan11) *(referensi demo: [DemoWindowsApi/](https://www.google.com/search?q=.%2FDemoWindowsApi))*

### Ringkasan Materi
Memanggil fungsi native sistem operasi Windows secara langsung dari VB.NET (.NET 10 Windows Forms) menggunakan **Platform Invoke (P/Invoke)** melalui namespace `System.Runtime.InteropServices` (`DllImport`) untuk membangun aplikasi **Timer Presentasi**.

### Fungsi Windows API yang Diimplementasikan (`ModWindowsApi.vb`)
| Fungsi API | Library DLL | Fungsi dalam Aplikasi |
|---|---|---|
| `GetTickCount64` | `kernel32.dll` | Pengukuran waktu/tick presisi tinggi untuk timer |
| `MessageBeep` | `user32.dll` | Memutar notifikasi suara sistem (`MB_ICONINFORMATION`) saat waktu habis |
| `SetWindowPos` | `user32.dll` | Mengatur jendela selalu di atas (`HWND_TOPMOST` / `HWND_NOTOPMOST`, `SWP_NOSIZE`, `SWP_NOMOVE`, `SWP_NOACTIVATE`) |
| `RegisterHotKey` & `UnregisterHotKey` | `user32.dll` | Mendaftarkan dan melepas pintasan keyboard global (`WM_HOTKEY`) |

### Struktur File Proyek (`Pertemuan11`)
| File | Peran |
|---|---|
| `ModWindowsApi.vb` | Deklarasi fungsi Windows API (`kernel32.dll`, `user32.dll`) dan konstanta flag |
| `FrmDemoApi.vb` | Logika Timer Presentasi: input durasi (`nudMenit`, `nudDetik`), global hotkey `Ctrl+Alt+F9` (Mulai/Jeda) & `Ctrl+Alt+F10` (Ulangi) lewat override `WndProc`, opsi bunyi (`chkBunyi`), *Always on Top* (`chkTeratas`), dan mode tampilan ringkas vs. penuh |
| `Program.vb` | Entry point aplikasi (`StartupObject: Pertemuan11.Program`) |

---

## Pertemuan 12: Multiple Document Interface (MDI)

> **Folder Proyek:** [kode/AdministrasiMahasiswaMdi/](https://www.google.com/search?q=.%2Fkode%2FAdministrasiMahasiswaMdi)

### Ringkasan Materi
Membangun aplikasi desktop multi-jendela dengan arsitektur **MDI (Multiple Document Interface)**, di mana satu form induk (*MDI Parent*) menampung dan mengatur beberapa form anak (*MDI Children*) dalam satu ruang kerja terpadu.

- **Konsep Utama:**
  - Mengaktifkan properti `IsMdiContainer = True` pada form induk (`FrmUtama`).
  - Menetapkan `childForm.MdiParent = Me` sebelum memanggil `.Show()`.
  - Menerapkan pola **single-instance per child form** dengan memeriksa koleksi `Me.MdiChildren` agar form yang sama tidak terbuka berulang kali (cukup diaktifkan/difokuskan kembali jika sudah terbuka).

### Struktur File Proyek (`kode/AdministrasiMahasiswaMdi`)
| File | Peran |
|---|---|
| `FrmUtama.vb` | MDI Parent yang menyediakan menu navigasi dan manajemen *single-instance* child form |
| `FrmMahasiswa.vb` | Child form untuk pengelolaan data mahasiswa |
| `FrmJurusan.vb` | Child form untuk pengelolaan data jurusan |
| `FrmTentang.vb` | Child form informasi tentang aplikasi |
| `Program.vb` | Entry point aplikasi |

---

## 🗂️ Daftar Tugas, Kuis & Proyek Akhir

| Folder | Kategori | Deskripsi & Fitur Utama |
|---|---|---|
| [Tugas1\_241712064\_Mahesa Penemuan Ali/](https://www.google.com/search?q=.%2FTugas1_241712064_Mahesa%2520Penemuan%2520Ali) | **Tugas 01** | Aplikasi Login (`FrmLogin`) dengan validasi role (Manager/Staff), nama, & NIM yang terhubung ke Form Perhitungan Pajak (`FrmPajak`) menggunakan percabangan `If...ElseIf...Else`. |
| [Mahesa Penemuan Ali\_24712064\_B\_Tugas5/](https://www.google.com/search?q=.%2FMahesa%2520Penemuan%2520Ali_24712064_B_Tugas5) | **Tugas 05** | Aplikasi Perhitungan Harga Laundry berdasarkan pilihan jenis layanan (`Cuci Kering`, `Cuci Setrika`, dll.) dan validasi berat dengan `Decimal.TryParse`. |
| [Form Peminjaman Buku/](https://www.google.com/search?q=.%2FForm%2520Peminjaman%2520Buku) | **Tugas 07** | Form Peminjaman Buku dengan `ErrorProvider` (`errPinjam`) & `ModValidasi.vb` (kode `BK` + 4 digit, lama pinjam 1–14 hari, cek buku sedang dipinjam), hitung tanggal kembali ke `ListBox`, dan ekspor `peminjaman.csv` dengan `Try...Catch...Finally`. |
| [Inventaris Buku Perpustakaan\_Tugas8/](https://www.google.com/search?q=.%2FInventaris%2520Buku%2520Perpustakaan_Tugas8) | **Tugas 08** | Inventaris Buku Perpustakaan berbasis `DataTable` (`Buku`), `BindingSource`, dan `DataGridView`, dilengkapi validasi tambah buku & kode unik (`ModValidasi.vb`), filter gabungan teks + kategori (`ModPencarian.vb`), serta hitung jumlah & total stok baris yang tampil. |
| [Kuis-PemogramanVisual/](https://www.google.com/search?q=.%2FKuis-PemogramanVisual) *(dan [kuis/](https://www.google.com/search?q=.%2Fkuis))* | **Kuis** | Aplikasi CRUD Inventaris Data Barang berbasis `DataGridView` (`dgvBarang`) dengan input Kode, Nama, Kategori, Harga, Stok, serta fungsi `ValidasiInput`. |
| [Tugas-Akhir-Vispro/](https://www.google.com/search?q=.%2FTugas-Akhir-Vispro) | **Tugas Akhir** | Submodule Git yang menautkan proyek akhir **Vispro-Final-Project**. |

---

## ⌨️ Referensi Shortcut Visual Studio

| Shortcut | Fungsi |
|---|---|
| `F5` | Menjalankan aplikasi dengan Debugging |
| `Ctrl + F5` | Menjalankan aplikasi tanpa Debugging |
| `Shift + F5` | Menghentikan Debugging |
| `F7` | Berpindah dari Designer ke jendela Kode |
| `Shift + F7` | Berpindah dari jendela Kode ke Designer |
| `F4` | Membuka jendela Properties |
| `Ctrl + Alt + X` | Membuka Toolbox |
| `Ctrl + K, Ctrl + D` | Merapikan format indentasi kode (*Format Document*) |
| `Ctrl + K, Ctrl + C` / `Ctrl + U` | Memberi komentar / menghapus komentar pada baris terpilih |
| `Ctrl + .` | Membuka *Quick Actions & Refactorings* |
| `F9` | Memasang / melepas Breakpoint |
| `F10` / `F11` | *Step Over* / *Step Into* saat Debugging |
