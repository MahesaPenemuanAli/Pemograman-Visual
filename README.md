# 💻 Catatan & Log Praktikum: Pemrograman Visual (Visual Basic .NET)






Dokumentasi komprehensif, catatan materi, contoh kode, dan log implementasi praktikum **Pemrograman Visual** menggunakan platform **Visual Studio (.NET / Windows Forms — Visual Basic .NET)** pada Program Studi **D3 Teknik Informatika, Universitas Sumatera Utara**.

- **Nama:** Mahesa Penemuan Ali
- **NIM:** `241712064`
- **Bahasa & Framework:** Visual Basic .NET (Windows Forms, .NET 10)

---

## 📝 Daftar Isi

- [Struktur Repositori](#-struktur-repositori)
- [Pertemuan 01: Pengantar Pemrograman Visual & Setup Environment](#pertemuan-01-pengantar-pemrograman-visual--setup-environment)
  - [Konsep Dasar Visual Programming](#konsep-dasar-visual-programming)
  - [Karakteristik & Paradigma](#karakteristik--paradigma)
  - [Komparasi Kelebihan dan Keterbatasan](#komparasi-kelebihan-dan-keterbatasan)
  - [Ekosistem & Platform Populer](#ekosistem--platform-populer)
  - [Panduan Instalasi Visual Studio Community](#panduan-instalasi-visual-studio-community)
- [Pertemuan 02: Arsitektur GUI, Komponen Dasar, dan Event Handling](#pertemuan-02-arsitektur-gui-komponen-dasar-dan-event-handling)
  - [Konsep Antarmuka Grafis (GUI)](#konsep-antarmuka-grafis-gui)
  - [Komponen Dasar & Konvensi Penamaan (Prefix)](#komponen-dasar--konvensi-penamaan-prefix)
  - [Daftar Properti Esensial](#daftar-properti-esensial)
  - [Mekanisme Event-Driven Programming](#mekanisme-event-driven-programming)
  - [Alur Pembuatan Project Windows Forms (VB)](#alur-pembuatan-project-windows-forms-vb)
  - [Sintaks Dasar & Contoh Implementasi](#sintaks-dasar--contoh-implementasi)
- [Pertemuan 03: Operator, Struktur Kendali, dan Validasi Input](#pertemuan-03-operator-struktur-kendali-dan-validasi-input)
  - [Konsep Dasar Operator](#konsep-dasar-operator)
  - [Struktur Percabangan `If...Then`](#struktur-percabangan-ifthen)
  - [Contoh Implementasi Penilaian](#contoh-implementasi-penilaian)
  - [Validasi Input dengan `Integer.TryParse` & Rentang Nilai](#validasi-input-dengan-integertryparse--rentang-nilai)
  - [Pembatasan Input Menggunakan `KeyPress`](#pembatasan-input-menggunakan-keypress)
  - [Komponen yang Digunakan](#komponen-yang-digunakan-pertemuan-03)
- [Pertemuan 04: Struktur Percabangan dan Perulangan](#pertemuan-04-struktur-percabangan-dan-perulangan)
  - [Konsep Perulangan](#konsep-perulangan)
  - [Perulangan Menaik & Menurun (`Step -1`)](#perulangan-menaik--menurun-step--1)
  - [Implementasi Lengkap & Struktur Logika Program](#implementasi-lengkap--struktur-logika-program)
  - [Komponen yang Digunakan](#komponen-yang-digunakan-pertemuan-04)
- [Pertemuan 05: Modul, Fungsi, dan Array](#pertemuan-05-modul-fungsi-dan-array)
  - [Konsep Modul & Modularisasi](#konsep-modul--modularisasi)
  - [Procedure (`Sub`) vs Function (`Function`)](#procedure-sub-vs-function-function)
  - [Konsep Array 1D, 2D & Perulangan Array](#konsep-array-1d-2d--perulangan-array)
- [Pertemuan 06: Koneksi Database PostgreSQL dan CRUD Dasar](#pertemuan-06-koneksi-database-postgresql-dan-crud-dasar)
  - [Konsep Database & Npgsql](#konsep-database--npgsql)
  - [Connection String & Membuka Koneksi](#connection-string--membuka-koneksi)
  - [Mengambil Data (`SELECT`) & Menjalankan `INSERT`](#mengambil-data-select--menjalankan-insert)
  - [Menampilkan Data ke `DataGridView` & Alur CRUD](#menampilkan-data-ke-datagridview--alur-crud)
  - [Struktur File & Pembagian Tanggung Jawab](#struktur-file--pembagian-tanggung-jawab-pertemuan-06)
- [Pertemuan 07: Validasi Input, Error Handling & Naming Convention](#pertemuan-07-validasi-input-error-handling--naming-convention)
  - [Naming Convention Kontrol & Kesalahan Umum Penamaan](#naming-convention-kontrol--kesalahan-umum-penamaan)
  - [Tiga Jenis Error & Daftar Exception Umum](#tiga-jenis-error--daftar-exception-umum)
  - [Cara Kerja `Try...Catch...Finally` & Catch Bertingkat](#cara-kerja-trycatchfinally--catch-bertingkat)
  - [`CInt`, `Val`, atau `TryParse`? & Jebakan Desimal](#cint-val-atau-tryparse--jebakan-desimal)
  - [`ErrorProvider`, `ValidasiInput()`, dan Alur Simpan](#errorprovider-validasiinput-dan-alur-simpan)
  - [Kesalahan Umum & Struktur File `FormPendaftaran`](#kesalahan-umum--struktur-file-formpendaftaran)
- [Pertemuan 08: DataGridView, Array & Koleksi Data](#pertemuan-08-datagridview-array--koleksi-data)
  - [Mengenal `DataGridView`: Unbound vs Bound (`DataSource`)](#mengenal-datagridview-unbound-vs-bound-datasource)
  - [Mengisi Grid dari Array 2D](#mengisi-grid-dari-array-2d)
  - [Class + `List(Of T)`, `DataTable`, dan `BindingSource`](#class--listof-t-datatable-dan-bindingsource)
  - [Memilih Sumber Data & Merapikan Kolom](#memilih-sumber-data--merapikan-kolom)
  - [Pencarian Data: `BindingSource.Filter` vs Perulangan](#pencarian-data-bindingsourcefilter-vs-perulangan)
  - [Kesalahan Umum & Struktur File `DataMahasiswa`](#kesalahan-umum--struktur-file-datamahasiswa)
- [Pertemuan 09–10: Evaluasi, Latihan & Perbaikan Responsi](#pertemuan-0910-evaluasi-latihan--perbaikan-responsi)
  - [Latihan Responsi: Pengelolaan Nilai Mahasiswa](#latihan-responsi-pengelolaan-nilai-mahasiswa)
  - [Perbaikan Responsi: Aplikasi Kasir Layanan](#perbaikan-responsi-aplikasi-kasir-layanan)
- [Pertemuan 11: Pemanggilan Windows API (P/Invoke & Global HotKey)](#pertemuan-11-pemanggilan-windows-api-pinvoke--global-hotkey)
  - [Konsep Windows API & P/Invoke](#konsep-windows-api--pinvoke)
  - [Fungsi Windows API yang Digunakan (`ModWindowsApi.vb`)](#fungsi-windows-api-yang-digunakan-modwindowsapivb)
  - [Implementasi Global HotKey & Override `WndProc`](#implementasi-global-hotkey--override-wndproc)
  - [Fitur & Struktur File `Pertemuan11`](#fitur--struktur-file-pertemuan11)
- [Pertemuan 12: Multiple Document Interface (MDI)](#pertemuan-12-multiple-document-interface-mdi)
  - [Konsep SDI vs MDI](#konsep-sdi-vs-mdi)
  - [MDI Parent, MDI Child & Pola Single-Instance](#mdi-parent-mdi-child--pola-single-instance)
  - [Struktur File `AdministrasiMahasiswaMdi`](#struktur-file-administrasimahasiswamdi)
- [Dokumentasi Tugas, Kuis & Proyek Akhir](#-dokumentasi-tugas-kuis--proyek-akhir)
- [Referensi Shortcut Visual Studio](#-referensi-shortcut-visual-studio)

---

## 📂 Struktur Repositori

Berikut pemetaan lengkap seluruh folder yang ada di repositori ini:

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
└── README.md                                        # Dokumentasi lengkap praktikum
```

---

## Pertemuan 01: Pengantar Pemrograman Visual & Setup Environment

> **Materi:** Pengenalan paradigma pemrograman visual dan instalasi Visual Studio (tanpa folder proyek kode).

### Konsep Dasar Visual Programming
Pemrograman visual adalah metode pengembangan perangkat lunak yang memungkinkan pengembang merancang antarmuka pengguna (*Graphical User Interface* / GUI) secara langsung melalui elemen grafis (*drag-and-drop*) menggunakan pendekatan **WYSIWYG** (*What You See Is What You Get*), lalu menghubungkan setiap komponen dengan logika kode program.

### Karakteristik & Paradigma
- **Event-Driven Programming:** Alur eksekusi tidak berjalan lurus dari atas ke bawah seperti program konsol, melainkan menunggu dan merespons kejadian (*event*) dari pengguna atau sistem (klik tombol, ketikan keyboard, perubahan pilihan).
- **Object-Oriented Programming (OOP):** Setiap Form, tombol, dan kotak teks adalah sebuah *Object* yang memiliki *Properties* (atribut), *Methods* (aksi), dan *Events* (kejadian).
- **Rapid Application Development (RAD):** Mempercepat pembuatan prototipe dan aplikasi desktop bisnis.

### Komparasi Kelebihan dan Keterbatasan
| Aspek | Kelebihan | Keterbatasan |
|---|---|---|
| Produktivitas | Desain UI cepat lewat *Designer* tanpa menulis kode koordinat manual | Tampilan *default* relatif kaku jika tidak dikustomisasi |
| Kurva Belajar | Sintaks Visual Basic .NET mudah dibaca dan ramah pemula | Ketergantungan tinggi pada ekosistem Windows (untuk WinForms) |
| Integrasi | Terhubung mulus dengan .NET SDK, database, dan Windows API | Ukuran *runtime* lebih besar dibanding aplikasi native C/C++ |

### Ekosistem & Platform Populer
- **Windows Forms (VB.NET / C#):** Fokus utama mata kuliah ini; stabil dan cepat untuk aplikasi desktop bisnis di Windows.
- **WPF (Windows Presentation Foundation):** Berbasis XAML dengan dukungan grafis vektor dan data binding modern.
- **.NET MAUI / Electron / Qt (PyQt):** Alternatif pengembangan aplikasi lintas platform (*cross-platform*).

### Panduan Instalasi Visual Studio Community
1. Unduh **Visual Studio Community** melalui situs resmi Microsoft.
2. Pada Visual Studio Installer, centang workload **`.NET desktop development`**.
3. Pastikan komponen **.NET SDK** (target **.NET 10**) ikut terpasang.
4. Setelah instalasi selesai, buat proyek baru menggunakan template **Windows Forms App** dengan bahasa **Visual Basic** (bukan *Windows Forms App (.NET Framework)*).

---

## Pertemuan 02: Arsitektur GUI, Komponen Dasar, dan Event Handling

> **Folder Proyek:** [Pertemuan2-Komponen-visual/](https://www.google.com/search?q=.%2FPertemuan2-Komponen-visual)

### Konsep Antarmuka Grafis (GUI)
Dalam Windows Forms VB.NET, satu form dipisahkan menjadi dua file utama agar desain visual dan logika bisnis tetap rapi:
- **`Form1.Designer.vb`:** Kode yang dihasilkan otomatis oleh Windows Forms Designer untuk posisi, ukuran, dan deklarasi komponen.
- **`Form1.vb`:** Kode logika yang ditulis oleh programmer untuk menangani event dan pemrosesan data.

### Komponen Dasar & Konvensi Penamaan (Prefix)
| Kontrol | Fungsi Utama | Prefix | Contoh Nama |
|---|---|---|---|
| `Form` | Jendela utama aplikasi | `frm` | `frmUtama` |
| `Label` | Menampilkan teks statis / keterangan | `lbl` | `lblJudul` |
| `TextBox` | Menerima input teks satu/multi baris | `txt` | `txtNama` |
| `Button` | Tombol pemicu aksi | `btn` | `btnProses` |
| `ComboBox` | Daftar pilihan *dropdown* | `cbo` | `cboJurusan` |
| `CheckBox` | Pilihan centang (bisa lebih dari satu) | `chk` | `chkSetuju` |
| `RadioButton` | Pilihan tunggal dalam satu grup | `rdo` | `rdoLakiLaki` |
| `PictureBox` | Menampilkan gambar/ikon | `pic` | `picLogo` |

### Daftar Properti Esensial
- **`(Name)`:** Nama variabel objek yang dipanggil di dalam kode (bukan teks yang tampil di layar).
- **`Text`:** Teks yang terlihat oleh pengguna pada kontrol atau judul jendela.
- **`Font`, `BackColor`, `ForeColor`:** Pengaturan tipografi dan warna.
- **`Enabled` & `Visible`:** Mengatur apakah kontrol aktif/bisa diklik dan ditampilkan/disembunyikan.
- **`StartPosition` & `FormBorderStyle`:** Mengatur posisi awal form (`CenterScreen`) dan apakah ukuran form bisa diubah (`FixedSingle`).

### Mekanisme Event-Driven Programming
Event dihubungkan ke prosedur menggunakan kata kunci **`Handles`**:
- `Click`: Dijalankan saat tombol diklik.
- `Load`: Dijalankan satu kali saat form pertama kali dimuat.
- `TextChanged`: Dijalankan setiap kali isi `TextBox` berubah.
- `SelectedIndexChanged`: Dijalankan saat pilihan pada `ComboBox` atau `ListBox` berubah.

### Alur Pembuatan Project Windows Forms (VB)
1. Buka Visual Studio → **Create a new project** → pilih **Windows Forms App (Visual Basic)**.
2. Seret kontrol dari **Toolbox** ke permukaan **Form Designer**.
3. Ubah properti `(Name)` dan `Text` melalui jendela **Properties** (`F4`) **sebelum** membuat event.
4. Klik ganda kontrol untuk menghasilkan *event handler* di `Form1.vb`, lalu tulis logikanya.

### Sintaks Dasar & Contoh Implementasi
```vb
Private Sub btnSapa_Click(sender As Object, e As EventArgs) Handles btnSapa.Click
    Dim nama As String = txtNama.Text.Trim()
    If nama = "" Then
        MessageBox.Show("Nama tidak boleh kosong!", "Peringatan",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning)
        txtNama.Focus()
    Else
        lblHasil.Text = "Halo, " & nama & "! Selamat datang di Pemrograman Visual."
    End If
End Sub
```

---

## Pertemuan 03: Operator, Struktur Kendali, dan Validasi Input

> **Folder Proyek:** [Pertemuan3-Operator-Struktur-Kendali/](https://www.google.com/search?q=.%2FPertemuan3-Operator-Struktur-Kendali)

### Konsep Dasar Operator
| Kategori | Operator di VB.NET | Keterangan |
|---|---|---|
| Aritmatika | `+`, `-`, `*`, `/`, `\`, `Mod`, `^` | `/` pembagian desimal, `\` pembagian bulat, `Mod` sisa bagi |
| Penggabungan Teks | `&` | Menggabungkan `String` secara aman |
| Perbandingan | `=`, `<>`, `<`, `>`, `<=`, `>=` | Menghasilkan nilai `Boolean` (`True` / `False`) |
| Logika | `AndAlso`, `OrElse`, `Not` | `AndAlso`/`OrElse` mendukung *short-circuit evaluation* |

### Struktur Percabangan `If...Then`
Digunakan untuk menentukan cabang eksekusi berdasarkan kondisi logika:
```vb
If nilai >= 85 Then
    grade = "A"
ElseIf nilai >= 75 Then
    grade = "B"
ElseIf nilai >= 65 Then
    grade = "C"
ElseIf nilai >= 50 Then
    grade = "D"
Else
    grade = "E"
End If
```

### Contoh Implementasi Penilaian
Program membaca input nilai angka, memvalidasi tipe dan rentangnya, lalu menentukan huruf mutu serta status kelulusan (`Lulus` jika nilai $\ge 65$).

### Validasi Input dengan `Integer.TryParse` & Rentang Nilai
```vb
Dim nilai As Integer
If Not Integer.TryParse(txtNilai.Text, nilai) Then
    MessageBox.Show("Masukkan bilangan bulat yang valid!", "Input Salah")
    txtNilai.Focus()
    Return
End If

If nilai < 0 OrElse nilai > 100 Then
    MessageBox.Show("Nilai harus berada pada rentang 0 sampai 100.", "Rentang Salah")
    txtNilai.Focus()
    Return
End If
```

### Pembatasan Input Menggunakan `KeyPress`
Mencegah pengguna mengetik karakter non-angka sejak awal:
```vb
Private Sub txtNilai_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtNilai.KeyPress
    If Not Char.IsDigit(e.KeyChar) AndAlso Not Char.IsControl(e.KeyChar) Then
        e.Handled = True
    End If
End Sub
```

### Komponen yang Digunakan (Pertemuan 03)
`Label`, `TextBox` (input nilai), `Button` (hitung/reset), dan `MessageBox` untuk umpan balik validasi.

---

## Pertemuan 04: Struktur Percabangan dan Perulangan

> **Folder Proyek:** [Pertemuan4-Struktur Percabangan/](https://www.google.com/search?q=.%2FPertemuan4-Struktur%2520Percabangan)

### Konsep Perulangan
Perulangan (*looping*) digunakan untuk mengeksekusi blok kode berulang kali secara terstruktur tanpa menulis kode yang sama berulang-ulang:
- **`For...Next`:** Jumlah iterasi sudah diketahui pasti.
- **`For Each...Next`:** Mengiterasi seluruh elemen dalam array atau koleksi.
- **`Do While...Loop` / `While...End While`:** Berjalan selama kondisi bernilai `True`.

### Perulangan Menaik & Menurun (`Step -1`)
```vb
' Perulangan menaik (1 sampai 10)
lstHasil.Items.Clear()
For i As Integer = 1 To 10
    lstHasil.Items.Add("Baris ke-" & i.ToString())
Next

' Perulangan menurun dengan Step -1 (10 turun ke 1)
For i As Integer = 10 To 1 Step -1
    lstHasil.Items.Add("Hitung mundur: " & i.ToString())
Next
```

### Implementasi Lengkap & Struktur Logika Program
Kombinasi percabangan di dalam perulangan (*conditional inside loop*) maupun perulangan bersarang (*nested loop*) dipakai untuk memfilter angka genap/ganjil, menyusun deret, atau mengisi matriks:
```vb
For i As Integer = awal To akhir
    If i Mod 2 = 0 Then
        lstGenap.Items.Add(i)
    Else
        lstGanjil.Items.Add(i)
    End If
Next
```

### Komponen yang Digunakan (Pertemuan 04)
`TextBox` (batas awal & akhir), `Button` (jalankan loop & bersihkan), `ListBox` (menampilkan hasil iterasi), dan `RadioButton`/`ComboBox` (pemilihan mode perulangan).

---

## Pertemuan 05: Modul, Fungsi, dan Array

> **Folder Proyek:** [Pertemuan5-Modul-Fungsi-Array/](https://www.google.com/search?q=.%2FPertemuan5-Modul-Fungsi-Array)

### Konsep Modul & Modularisasi
`Module` adalah wadah untuk mengelompokkan fungsi, prosedur, dan konstanta yang bersifat global/reusable sehingga kode pada Form tetap ringkas dan mudah dirawat (*Separation of Concerns*).

### Procedure (`Sub`) vs Function (`Function`)
| Aspek | Procedure (`Sub`) | Function (`Function`) |
|---|---|---|
| Nilai Kembalian | Tidak mengembalikan nilai | Wajib mengembalikan nilai (`Return`) |
| Deklarasi Tipe | Tidak punya `As TipeData` | Memiliki tipe kembalian `As TipeData` |
| Penggunaan | Menjalankan aksi (bersihkan form, tampilkan pesan) | Menghitung/memvalidasi lalu mengembalikan hasil |

```vb
Public Module ModPerhitungan
    Public Function HitungRataRata(nilai() As Double) As Double
        Dim total As Double = 0
        For Each n As Double In nilai
            total += n
        Next
        Return If(nilai.Length > 0, total / nilai.Length, 0)
    End Function

    Public Sub BersihkanTextBox(ParamArray kotak() As TextBox)
        For Each tb As TextBox In kotak
            tb.Clear()
        Next
    End Sub
End Module
```

### Konsep Array 1D, 2D & Perulangan Array
- **Array 1 Dimensi:** Ukuran tetap sejak dideklarasikan (`Dim nilai(4) As Integer` memiliki 5 elemen, indeks `0` s.d. `4`). Pengubahan ukuran tanpa menghapus data lama memakai `ReDim Preserve`.
- **Array 2 Dimensi:** Menyimpan data berbentuk baris dan kolom; diakses menggunakan `GetUpperBound(0)` (indeks baris terakhir) dan `GetUpperBound(1)` (indeks kolom terakhir):
```vb
Dim data(1, 2) As String
data(0, 0) = "241712064" : data(0, 1) = "Mahesa" : data(0, 2) = "D3 TI"

For i As Integer = 0 To data.GetUpperBound(0)
    For j As Integer = 0 To data.GetUpperBound(1)
        ' Akses elemen data(i, j)
    Next
Next
```

---

## Pertemuan 06: Koneksi Database PostgreSQL dan CRUD Dasar

> **Folder Proyek:** [Pertemuan6/](https://www.google.com/search?q=.%2FPertemuan6)

### Konsep Database & Npgsql
Aplikasi desktop menyimpan data secara persisten menggunakan **PostgreSQL**. Untuk menghubungkan VB.NET dengan PostgreSQL digunakan driver resmi **`Npgsql`** yang dipasang melalui NuGet Package Manager.

### Connection String & Membuka Koneksi
```vb
Imports Npgsql

Public Module ModKoneksi
    Private ReadOnly ConnStr As String =
        "Host=localhost;Port=5432;Username=postgres;Password=password;Database=db_mahasiswa"

    Public Function BukaKoneksi() As NpgsqlConnection
        Dim conn As New NpgsqlConnection(ConnStr)
        conn.Open()
        Return conn
    End Function
End Module
```

### Mengambil Data (`SELECT`) & Menjalankan `INSERT`
Gunakan blok `Using` agar koneksi selalu tertutup otomatis, dan gunakan **Parameterized Query** (`@nim`, `@nama`) untuk mencegah *SQL Injection*:
```vb
Public Function AmbilData(query As String) As DataTable
    Dim dt As New DataTable()
    Using conn As NpgsqlConnection = BukaKoneksi()
        Using da As New NpgsqlDataAdapter(query, conn)
            da.Fill(dt)
        End Using
    End Using
    Return dt
End Function

Public Sub TambahMahasiswa(nim As String, nama As String, jurusan As String)
    Dim sql As String = "INSERT INTO mahasiswa (nim, nama, jurusan) VALUES (@nim, @nama, @jurusan)"
    Using conn As NpgsqlConnection = BukaKoneksi()
        Using cmd As New NpgsqlCommand(sql, conn)
            cmd.Parameters.AddWithValue("@nim", nim)
            cmd.Parameters.AddWithValue("@nama", nama)
            cmd.Parameters.AddWithValue("@jurusan", jurusan)
            cmd.ExecuteNonQuery()
        End Using
    End Using
End Sub
```

### Menampilkan Data ke `DataGridView` & Alur CRUD
1. **Load Data (`SELECT`):** `dgvMahasiswa.DataSource = AmbilData("SELECT * FROM mahasiswa ORDER BY nim")`
2. **Create (`INSERT`):** Validasi input → eksekusi `TambahMahasiswa(...)` → muat ulang grid.
3. **Update (`UPDATE`) & Delete (`DELETE`):** Pilih baris pada `DataGridView` → konfirmasi pengguna → eksekusi query berparameter → refresh grid.

### Struktur File & Pembagian Tanggung Jawab (Pertemuan 06)
- **Modul Koneksi / Database:** Menyimpan *connection string*, membuka koneksi, dan menyediakan helper eksekusi query (`SELECT`, `INSERT`, `UPDATE`, `DELETE`).
- **Form Utama:** Menangani interaksi UI (`TextBox`, `Button`, `DataGridView`), validasi awal, dan memanggil fungsi dari modul database.

---

## Pertemuan 07: Validasi Input, Error Handling & Naming Convention

> **Folder Proyek:** [FormPendaftaran/](https://www.google.com/search?q=.%2FFormPendaftaran) (Proyek .NET 10, `Option Strict On`)  
> **Tugas Terkait:** [Form Peminjaman Buku/](https://www.google.com/search?q=.%2FForm%2520Peminjaman%2520Buku) (Tugas 07)

### Naming Convention Kontrol & Kesalahan Umum Penamaan
Nama kontrol mengikuti pola **`prefix` (3 huruf kecil) + `NamaFungsi` (PascalCase)**, tanpa spasi dan tidak diawali angka:

| Kontrol | Prefix | Contoh | Kontrol | Prefix | Contoh |
|---|---|---|---|---|---|
| Form | `frm` | `frmPendaftaran` | CheckBox | `chk` | `chkSetuju` |
| Label | `lbl` | `lblJudul` | RadioButton | `rdo` | `rdoLakiLaki` |
| TextBox | `txt` | `txtNama` | GroupBox | `grp` | `grpDataDiri` |
| Button | `btn` | `btnSimpan` | DataGridView | `dgv` | `dgvData` |
| ComboBox | `cbo` | `cboJurusan` | DateTimePicker | `dtp` | `dtpTanggalLahir` |
| ListBox | `lst` | `lstMahasiswa` | ErrorProvider | `err` | `errInput` |

**Kesalahan umum penamaan yang harus dihindari:**
1. Mengganti `(Name)` setelah *double-click* (nama Sub terlanjur `Button1_Click`).
2. Mengubah properti `Text` dikira mengubah `(Name)`.
3. Prefix tidak cocok dengan jenis kontrol (misalnya `txtJurusan` untuk `ComboBox`).
4. Mencampur bahasa dalam satu form (`btnSave` dan `btnHapus`).

### Tiga Jenis Error & Daftar Exception Umum
- **Syntax Error:** Salah ketik kode (ditandai garis merah; program tidak bisa dijalankan).
- **Runtime Error (Exception):** Muncul saat program berjalan; ditangani dengan `Try...Catch`.
- **Logic Error:** Program berjalan normal tetapi hasilnya keliru; dicari lewat pengujian.

| Exception | Penyebab Umum |
|---|---|
| `FormatException` | `Integer.Parse("abc")`: teks bukan angka |
| `InvalidCastException` | `CInt("abc")`: konversi gaya VB gagal |
| `OverflowException` | Angka melebihi batas tipe data |
| `DivideByZeroException` | Bilangan bulat dibagi nol (`\` atau `Mod`) |
| `IndexOutOfRangeException` | Indeks array di luar batas |
| `NullReferenceException` | Objek masih `Nothing` (belum diinstansiasi dengan `New`) |
| `IOException` | File sedang dipakai program lain atau gagal ditulis |

### Cara Kerja `Try...Catch...Finally` & Catch Bertingkat
- **Prinsip utama:** *Cegah dengan validasi apa yang bisa dicegah. Tangkap dengan `Try...Catch` apa yang tidak bisa dicegah* (seperti operasi file I/O atau jaringan).
- Letakkan `Catch` yang paling spesifik di atas dan `Catch ex As Exception` di paling bawah.
- Blok **`Finally`** selalu dijalankan (ada error maupun tidak), ideal untuk menutup file (`StreamWriter.Close()`).

```vb
' Contoh Catch Bertingkat (FrmUjiKonversi.vb)
Try
    Dim angka As Integer = Integer.Parse(txtInput.Text)
    Dim hasil As Integer = 1000 \ angka
    lblHasil.Text = "1000 \ " & angka.ToString() & " = " & hasil.ToString()
Catch ex As FormatException
    lblHasil.Text = "Format salah: input bukan bilangan bulat."
Catch ex As OverflowException
    lblHasil.Text = "Angka terlalu besar untuk tipe Integer."
Catch ex As DivideByZeroException
    lblHasil.Text = "Pembagian dengan nol tidak diperbolehkan."
Catch ex As Exception
    lblHasil.Text = "Error lain: " & ex.Message
End Try
```

```vb
' Contoh Finally pada Ekspor CSV (FrmPendaftaran.vb)
Dim penulis As StreamWriter = Nothing
Try
    penulis = New StreamWriter(lokasiEkspor)
    For Each baris As Object In lstMahasiswa.Items
        penulis.WriteLine(baris.ToString().Replace(" | ", ";"))
    Next
    lblStatus.Text = "Data diekspor ke " & lokasiEkspor
Catch ex As IOException
    MessageBox.Show("File sedang dipakai program lain atau tidak bisa ditulis." &
                    vbCrLf & ex.Message, "Ekspor Gagal")
Finally
    If penulis IsNot Nothing Then penulis.Close()
End Try
```

### `CInt`, `Val`, atau `TryParse`? & Jebakan Desimal
| Input | `CInt(teks)` | `Val(teks)` | `Integer.TryParse` |
|---|---|---|---|
| `"abc"` | `InvalidCastException` | `0` | `False` |
| `"12abc"` | `InvalidCastException` | `12` *(berbahaya!)* | `False` |
| `"3,5"` | `35` atau `4` | `3` | `False` |
| `"99999999999"` | `OverflowException` | `99999999999` | `False` |
| `""` (kosong) | `InvalidCastException` | `0` | `False` |

Untuk menangani perbedaan pengaturan koma/titik desimal pada Windows berbahasa Indonesia vs. Inggris (`ModValidasi.vb`):
```vb
Public Function CobaDesimal(teks As String, ByRef hasil As Decimal) As Boolean
    Dim teksTitik As String = teks.Trim().Replace(",", ".")
    Return Decimal.TryParse(teksTitik, NumberStyles.AllowDecimalPoint,
                            CultureInfo.InvariantCulture, hasil)
End Function
```

### `ErrorProvider`, `ValidasiInput()`, dan Alur Simpan
- `ErrorProvider` menampilkan ikon merah di samping kontrol yang salah sehingga seluruh kesalahan terlihat sekaligus tanpa `MessageBox` beruntun.
- Pola tombol Simpan (*periksa dulu, keluar jika gagal*): jika `Not ValidasiInput()` maka tampilkan status dan `Return`. Setelah lolos, konversi pasti aman tanpa `Try...Catch`.
- Jika menggunakan event `Validating` per kontrol, hindari `e.Cancel = True` agar fokus tidak terkunci saat pengguna ingin menekan tombol *Bersihkan* atau menutup form.

### Kesalahan Umum & Struktur File `FormPendaftaran`
**Kesalahan umum:** `Catch` kosong yang menelan error, memakai `Val()` untuk validasi, lupa memanggil `errInput.Clear()`, `TryParse` tanpa cek rentang, menampilkan `ex.ToString()` mentah ke pengguna, dan meletakkan `Catch Exception` paling atas.

| File | Peran |
|---|---|
| `FrmUtama.vb` | Form pembuka dengan tombol akses ke form praktik |
| `FrmUjiKonversi.vb` | Demo perbandingan `CInt`, `Val`, `TryParse`, `Try...Catch`, dan `Catch` bertingkat |
| `FrmPendaftaran.vb` | Form pendaftaran mahasiswa (validasi NIM 9 digit & unik, Nama, Jurusan, Angkatan 2015–sekarang, IPK 0,00–4,00, `ErrorProvider`, ekspor `data-mahasiswa.csv`) |
| `ModValidasi.vb` | Modul helper validasi (`Kosong`, `SemuaDigit`, `CobaDesimal`) |

---

## Pertemuan 08: DataGridView, Array & Koleksi Data

> **Folder Proyek:** [DataMahasiswa/](https://www.google.com/search?q=.%2FDataMahasiswa) (Proyek .NET 10, `Option Strict On`)  
> **Tugas Terkait:** [Inventaris Buku Perpustakaan\_Tugas8/](https://www.google.com/search?q=.%2FInventaris%2520Buku%2520Perpustakaan_Tugas8) (Tugas 08)

### Mengenal `DataGridView`: Unbound vs Bound (`DataSource`)
`DataGridView` (prefix `dgv`) menampilkan data tabular seperti lembar kerja Excel; satu sel diakses melalui `Rows(baris).Cells(kolom).Value` (indeks mulai dari 0).
- **Cara 1 — Manual (Unbound):** Kolom dibuat sendiri dan baris diisi dengan `Rows.Add()`. Cocok untuk data sedikit dan statis.
- **Cara 2 — Lewat `DataSource` (Bound):** Grid mengikuti sumber data (`List(Of T)` atau `DataTable`) dan kolom dibuat otomatis. **Jangan dicampur:** memanggil `Rows.Add()` saat `DataSource` terisi memicu `InvalidOperationException`.

### Mengisi Grid dari Array 2D
```vb
dgvMahasiswa.Rows.Clear()
For i As Integer = 0 To dataMahasiswa.GetUpperBound(0)
    Dim indeksBaris As Integer = dgvMahasiswa.Rows.Add()
    For j As Integer = 0 To dataMahasiswa.GetUpperBound(1)
        dgvMahasiswa.Rows(indeksBaris).Cells(j).Value = dataMahasiswa(i, j)
    Next
Next
```
*Keterbatasan Array 2D:* semua elemen bertipe `String`, ukuran tetap (`ReDim Preserve` hanya bisa mengubah dimensi terakhir), perubahan di array tidak otomatis memperbarui grid, dan indeks kolom mudah tertukar.

### Class + `List(Of T)`, `DataTable`, dan `BindingSource`
- **Satu Baris = Satu Objek (`Mahasiswa.vb`):** Setiap `Public Property` otomatis menjadi satu kolom pada grid.
- **`DataTable`:** Tabel di memori dengan definisi kolom bertipe (`Columns.Add("Ipk", GetType(Decimal))`) dan baris (`Rows.Add(...)`) yang mendukung `Sort` dan `Filter` bawaan.
- **`BindingSource` (prefix `bs`):** Perantara antara sumber data dan `DataGridView`:
  ```vb
  bsMahasiswa.DataSource = daftarMahasiswa
  dgvMahasiswa.DataSource = bsMahasiswa
  ' Tambah data lewat BindingSource agar grid langsung terbarui:
  bsMahasiswa.Add(mahasiswaBaru)
  ```

### Memilih Sumber Data & Merapikan Kolom
| Aspek | Array 2D | `List(Of T)` + Class | `DataTable` |
|---|---|---|---|
| Ukuran | Tetap | Dinamis | Dinamis |
| Tipe per kolom | Satu tipe (`String`) | Sesuai `Property` | Sesuai kolom |
| Mengisi grid | `Rows.Add` | `DataSource` | `DataSource` |
| Urut lewat header | Ya (sebagai teks) | Tidak | Ya |
| `BindingSource.Filter` | Tidak | Tidak (diabaikan) | Ya |
| Cocok untuk | Data kecil, tetap | Data diolah di kode | Butuh filter & sort |

Pengaturan kolom otomatis wajib ditulis **setelah** `DataSource` diisi:
```vb
Private Sub AturKolom()
    dgvMahasiswa.Columns("Nim").HeaderText = "NIM"
    dgvMahasiswa.Columns("Ipk").HeaderText = "IPK"
    dgvMahasiswa.Columns("Ipk").DefaultCellStyle.Format = "N2"
    dgvMahasiswa.Columns("Ipk").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
    dgvMahasiswa.Columns("Angkatan").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
    dgvMahasiswa.Columns("Nama").FillWeight = 200
    dgvMahasiswa.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
End Sub
```

### Pencarian Data: `BindingSource.Filter` vs Perulangan
- **Pada `DataTable` (`BindingSource.Filter`):**
  ```vb
  Dim kata As String = AmankanTeksFilter(txtCari.Text.Trim())
  If kata = "" Then
      bsMahasiswa.RemoveFilter()
  Else
      bsMahasiswa.Filter = "Nama LIKE '%" & kata & "%' OR Nim LIKE '%" & kata & "%'"
  End If
  ```
  *(Karakter `' [ ] * %` harus diamankan agar pencarian seperti `Ma'ruf` tidak error.)*
- **Pada `List(Of T)` (Perulangan `For Each`):** Kumpulkan objek yang cocok ke `List(Of Mahasiswa)` baru lalu pasang ke `bsMahasiswa.DataSource = hasil`.

### Kesalahan Umum & Struktur File `DataMahasiswa`
**Kesalahan umum:** `Rows.Add` saat `DataSource` terisi, `Columns("...")` diatur sebelum `DataSource` diisi (`NullReferenceException`), memakai `daftar.Add` tanpa `bsMahasiswa.Add`/`ResetBindings`, memasang `Filter` pada sumber `List`, lupa mengamankan tanda kutip, memakai `List(Of String)` sebagai `DataSource` (hanya muncul kolom `Length`), serta membiarkan `AllowUserToAddRows = True` sehingga baris kosong `*` ikut terhitung.

| File | Peran |
|---|---|
| `FrmUtama.vb` | Form menu pembuka menuju 4 form demonstrasi |
| `FrmDariArray.vb` | Mengisi `DataGridView` secara manual dari Array 2 dimensi |
| `FrmDariList.vb` | Menampilkan dan menambah `List(Of Mahasiswa)` melalui `BindingSource` |
| `FrmDataTable.vb` | Pengelolaan `DataTable`, `AturKolom()`, dan pencarian `BindingSource.Filter` |
| `FrmCariList.vb` | Pencarian pada `List(Of Mahasiswa)` menggunakan perulangan `For Each` |
| `Mahasiswa.vb` & `ModDataContoh.vb` | Model class `Mahasiswa` dan penyedia data contoh |

---

## Pertemuan 09–10: Evaluasi, Latihan & Perbaikan Responsi

Evaluasi praktikum tengah semester yang menguji integrasi validasi input, modularisasi, class/koleksi, `DataTable`, `BindingSource`, dan `DataGridView`.

### Latihan Responsi: Pengelolaan Nilai Mahasiswa
> **Folder Proyek:** [Latihan Responsi/](https://www.google.com/search?q=.%2FLatihan%2520Responsi) (.NET 10)

- **Fitur Utama:**
  - Menghitung nilai akhir berbobot (**Tugas 30% + UTS 30% + UAS 40%**) dan menentukan **Grade A–E**.
  - Mengelola data mahasiswa dan tabel rekap menggunakan `BindingSource` (`bsMahasiswa`, `bsRekap`), `DataTable` (`tabelRekap`), dan `DataGridView`.
  - Mendukung filter berdasarkan jurusan (`cboFilterJurusan`), pencarian teks, dan penghapusan data.
- **File Utama:** `Form1.vb`, `Materi.vb`, `Latihan Responsi.vbproj`, `README.md`.

### Perbaikan Responsi: Aplikasi Kasir Layanan
> **Folder Proyek:** [241712064\_Mahesa Penemuan Ali\_PerbaikanResponsi/](https://www.google.com/search?q=.%2F241712064_Mahesa%2520Penemuan%2520Ali_PerbaikanResponsi)

- **Fitur Utama:**
  - Aplikasi kasir layanan dengan tarif terpusat pada modul `ModTarif.vb` dan model objek `Pesanan.vb`.
  - Mengelola daftar transaksi melalui `List(Of Pesanan)`, `BindingSource` (`bsPesanan`), dan `DataGridView` (`dgvPesanan`), lengkap dengan kalkulasi total pesanan.
- **File Utama:** `FrmKasir.vb`, `ModTarif.vb`, `Pesanan.vb`, `241712064_Mahesa Penemuan Ali_PerbaikanResponsi.vbproj`.

---

## Pertemuan 11: Pemanggilan Windows API (P/Invoke & Global HotKey)

> **Folder Proyek:** [Pertemuan11/](https://www.google.com/search?q=.%2FPertemuan11) *(referensi demo: [DemoWindowsApi/](https://www.google.com/search?q=.%2FDemoWindowsApi))*  
> **Target Framework:** `net10.0-windows` (`StartupObject: Pertemuan11.Program`)

### Konsep Windows API & P/Invoke
Tidak semua fitur sistem operasi Windows (seperti pintasan keyboard global saat jendela tidak aktif, pengukuran tick presisi tinggi, atau kontrol *z-order* jendela tingkat OS) tersedia langsung sebagai properti WinForms standar. Melalui **Platform Invoke (P/Invoke)** pada namespace `System.Runtime.InteropServices` (`<DllImport(...)>`), aplikasi VB.NET dapat memanggil fungsi native langsung dari pustaka DLL milik Windows (`kernel32.dll`, `user32.dll`).

### Fungsi Windows API yang Digunakan (`ModWindowsApi.vb`)
| Fungsi API | DLL | Konstanta / Parameter Kunci | Kegunaan |
|---|---|---|---|
| `GetTickCount64` | `kernel32.dll` | — | Menghitung selang waktu presisi tinggi dalam milidetik |
| `MessageBeep` | `user32.dll` | `MB_ICONINFORMATION` | Memutar suara notifikasi sistem saat timer selesai |
| `SetWindowPos` | `user32.dll` | `HWND_TOPMOST`, `HWND_NOTOPMOST`, `SWP_NOSIZE`, `SWP_NOMOVE`, `SWP_NOACTIVATE` | Mengatur jendela agar selalu berada di atas (*Always on Top*) tanpa mencuri fokus |
| `RegisterHotKey` | `user32.dll` | `WM_HOTKEY` (`&H312`), modifier `Ctrl+Alt` | Mendaftarkan pintasan keyboard global di tingkat OS |
| `UnregisterHotKey` | `user32.dll` | Handle jendela & ID hotkey | Melepas pendaftaran hotkey saat form ditutup agar tidak membocorkan resource OS |

### Implementasi Global HotKey & Override `WndProc`
Saat pengguna menekan pintasan global di aplikasi mana pun, Windows mengirim pesan `WM_HOTKEY` ke jendela aplikasi yang ditangkap melalui override **`WndProc`**:
```vb
Protected Overrides Sub WndProc(ByRef m As Message)
    If m.Msg = WM_HOTKEY Then
        Dim idHotkey As Integer = m.WParam.ToInt32()
        ' Ctrl+Alt+F9 -> Mulai / Jeda Timer
        ' Ctrl+Alt+F10 -> Ulangi Timer
    End If
    MyBase.WndProc(m)
End Sub
```

### Fitur & Struktur File `Pertemuan11`
- **Fitur Timer Presentasi (`FrmDemoApi.vb`):** Pengaturan durasi menit (`nudMenit`) dan detik (`nudDetik`), kontrol mulai/jeda dan ulangi melalui tombol maupun global hotkey (`Ctrl+Alt+F9` & `Ctrl+Alt+F10`), opsi bunyi (`chkBunyi`), *Always on Top* (`chkTeratas`), serta peralihan mode tampilan ringkas vs. ukuran lengkap (`ukuranLengkap`).

| File | Peran |
|---|---|
| `ModWindowsApi.vb` | Deklarasi P/Invoke (`kernel32.dll` & `user32.dll`) beserta konstanta flag Windows |
| `FrmDemoApi.vb` | Antarmuka dan logika Timer Presentasi, `WndProc`, pin jendela, dan mode ringkas |
| `Program.vb` | Titik masuk aplikasi (`StartupObject: Pertemuan11.Program`) |

---

## Pertemuan 12: Multiple Document Interface (MDI)

> **Folder Proyek:** [kode/AdministrasiMahasiswaMdi/](https://www.google.com/search?q=.%2Fkode%2FAdministrasiMahasiswaMdi)

### Konsep SDI vs MDI
| Aspek | SDI (*Single Document Interface*) | MDI (*Multiple Document Interface*) |
|---|---|---|
| Struktur Jendela | Setiap form berdiri sendiri di taskbar | Satu jendela induk (*Parent*) menampung banyak jendela anak (*Child*) |
| Navigasi | Berpindah antar jendela terpisah | Menu terpusat di *MDI Parent* (misal `MenuStrip`) |
| Contoh Kasus | Form login, kalkulator sederhana | Sistem administrasi akademik, ERP, aplikasi kasir multi-modul |

### MDI Parent, MDI Child & Pola Single-Instance
Untuk menjadikan `FrmUtama` sebagai wadah MDI, aktifkan **`IsMdiContainer = True`**. Agar form anak tidak terbuka ganda saat menu diklik berulang kali, gunakan pola **single-instance** dengan memeriksa `Me.MdiChildren`:

```vb
Private Sub BukaFormAnak(Of T As {Form, New})()
    For Each anak As Form In Me.MdiChildren
        If TypeOf anak Is T Then
            anak.Activate()
            Return
        End If
    Next

    Dim frmBaru As New T()
    frmBaru.MdiParent = Me
    frmBaru.Show()
End Sub
```

### Struktur File `AdministrasiMahasiswaMdi`
| File | Peran |
|---|---|
| `FrmUtama.vb` | Form MDI Parent (`IsMdiContainer = True`) yang mengelola menu dan *single-instance* child form |
| `FrmMahasiswa.vb` | Child form untuk modul pengelolaan data mahasiswa |
| `FrmJurusan.vb` | Child form untuk modul pengelolaan data jurusan |
| `FrmTentang.vb` | Child form informasi mengenai aplikasi |
| `Program.vb` | Titik masuk aplikasi |

---

## 🗂️ Dokumentasi Tugas, Kuis & Proyek Akhir

### 1. Tugas 01 — Aplikasi Login dan Perhitungan Pajak
- **Folder:** [Tugas1\_241712064\_Mahesa Penemuan Ali/](https://www.google.com/search?q=.%2FTugas1_241712064_Mahesa%2520Penemuan%2520Ali)
- **Ringkasan:** Aplikasi desktop dua form (`FrmLogin` dan `FrmPajak`) tanpa database. `FrmLogin` memvalidasi pengguna berdasarkan role (*Manager* / *Staff*), nama, dan NIM menggunakan `TextBox`, `ComboBox`, `PictureBox`, dan percabangan `If...ElseIf...Else`, lalu membuka `FrmPajak` untuk menghitung besaran pajak berdasarkan jumlah pendapatan.

### 2. Tugas 05 — Aplikasi Perhitungan Harga Laundry
- **Folder:** [Mahesa Penemuan Ali\_24712064\_B\_Tugas5/](https://www.google.com/search?q=.%2FMahesa%2520Penemuan%2520Ali_24712064_B_Tugas5)
- **Ringkasan:** Menghitung total harga layanan laundry berdasarkan pilihan jenis layanan (`Cuci Kering`, `Cuci Setrika`, dll.) dan berat pakaian yang divalidasi menggunakan `Decimal.TryParse` serta percabangan `If...ElseIf...Else`.

### 3. Tugas 07 — Form Peminjaman Buku
- **Folder:** [Form Peminjaman Buku/](https://www.google.com/search?q=.%2FForm%2520Peminjaman%2520Buku)
- **Ringkasan:** Aplikasi perpustakaan satu form (`Form1.vb`, `ModValidasi.vb`) dengan validasi `ErrorProvider` (`errPinjam`):
  - Kode buku berformat `BK` + 4 digit angka (otomatis huruf kapital) dan dicek agar buku yang sedang dipinjam tidak bisa dipinjam lagi.
  - Judul & kategori (`Fiksi`, `Nonfiksi`, `Referensi`, `Majalah`) wajib diisi, nama peminjam minimal 3 karakter, lama pinjam 1–14 hari (`Integer.TryParse`).
  - Menyimpan data ke `List(Of String())` dan `ListBox` (`lstPeminjaman`) lengkap dengan perhitungan tanggal kembali, serta ekspor ke `peminjaman.csv` menggunakan `Try...Catch...Finally` (`IOException` & `UnauthorizedAccessException`).

### 4. Tugas 08 — Inventaris Buku Perpustakaan
- **Folder:** [Inventaris Buku Perpustakaan\_Tugas8/](https://www.google.com/search?q=.%2FInventaris%2520Buku%2520Perpustakaan_Tugas8)
- **Ringkasan:** Aplikasi inventaris perpustakaan berbasis `DataTable` (`Buku`), `BindingSource` (`bsBuku`), dan `DataGridView` (`dgvBuku`) tanpa database (`Form1.vb`, `ModValidasi.vb`, `ModPencarian.vb`):
  - Memuat minimal 10 data buku awal dan merapikan kolom setelah `DataSource` terisi.
  - Tambah buku baru dengan validasi gaya Pertemuan 7 dan pengecekan kode buku unik di dalam `DataTable`.
  - Pencarian gabungan teks (judul/penulis) dan filter kategori dalam satu ekspresi `BindingSource.Filter`, serta penghitungan otomatis `lblJumlah` dan `lblTotalStok` dari baris yang sedang tampil.

### 5. Kuis — Aplikasi CRUD Inventaris Data Barang
- **Folder:** [Kuis-PemogramanVisual/](https://www.google.com/search?q=.%2FKuis-PemogramanVisual) *(salinan identik di [kuis/](https://www.google.com/search?q=.%2Fkuis))*
- **Ringkasan:** Aplikasi manajemen data barang berbasis `DataGridView` (`dgvBarang`) dengan input Kode (`txtKode`), Nama (`txtNama`), Kategori (`cmbKategori`), Harga (`txtHarga`), dan Stok (`txtStok`), dilengkapi fungsi `ValidasiInput` serta operasi CRUD data barang.

### 6. Tugas Akhir Pemrograman Visual
- **Folder:** [Tugas-Akhir-Vispro/](https://www.google.com/search?q=.%2FTugas-Akhir-Vispro)
- **Ringkasan:** Berisi referensi submodule Git menuju proyek akhir **`Vispro-Final-Project`**.

---

## ⌨️ Referensi Shortcut Visual Studio

| Shortcut | Fungsi |
|---|---|
| `F5` | Menjalankan aplikasi dengan Debugging |
| `Ctrl + F5` | Menjalankan aplikasi tanpa Debugging |
| `Shift + F5` | Menghentikan Debugging |
| `F7` | Berpindah dari Form Designer ke jendela Kode |
| `Shift + F7` | Berpindah dari jendela Kode ke Form Designer |
| `F4` | Membuka jendela Properties |
| `Ctrl + Alt + X` | Membuka jendela Toolbox |
| `Ctrl + K, Ctrl + D` | Merapikan format indentasi kode (*Format Document*) |
| `Ctrl + K, Ctrl + C` | Memberi komentar pada baris terpilih |
| `Ctrl + K, Ctrl + U` | Menghapus komentar pada baris terpilih |
| `Ctrl + .` | Membuka *Quick Actions & Refactorings* |
| `F9` | Memasang / melepas Breakpoint |
| `F10` / `F11` | *Step Over* / *Step Into* saat Debugging |
| `Ctrl + Shift + B` | Melakukan *Build Solution* |
