# Aplikasi Penggajian Karyawan

Aplikasi desktop untuk mengelola data karyawan dan sistem penggajian menggunakan VB.NET dan SQL Server.

## 📋 Fitur Utama

- **Manajemen Karyawan**: CRUD data karyawan lengkap dengan validasi
- **Manajemen HRD**: Pengelolaan data staff HRD
- **Sistem Penggajian**: Entry dan perhitungan gaji karyawan
- **Laporan**: Laporan karyawan, HRD, dan entri gaji
- **Database Integration**: Koneksi dengan SQL Server

## 🛠️ Teknologi

- **Framework**: .NET Framework 4.7.2
- **Bahasa**: Visual Basic .NET
- **UI**: Windows Forms
- **Database**: SQL Server
- **IDE**: Visual Studio

## 📦 Dependencies

- System.Data.SqlClient 4.8.3
- System.Drawing.Common 6.0.0
- BouncyCastle 1.8.9
- Google.Protobuf 3.19.1

## 🚀 Instalasi

### Prerequisites
- Visual Studio 2017 atau lebih baru
- SQL Server (Express/LocalDB/Full)
- .NET Framework 4.7.2

### Setup Database
1. Buat database baru dengan nama `db_penggajian`
2. Buat tabel `karyawan` dengan struktur:
   ```sql
   CREATE TABLE karyawan (
       NIP VARCHAR(20) PRIMARY KEY,
       namaKar VARCHAR(100),
       Jenkel VARCHAR(20),
       alamat TEXT,
       no_hp VARCHAR(15),
       tgl_lahir DATE,
       agama VARCHAR(20),
       status VARCHAR(20),
       tgl_masuk DATE,
       jabatan VARCHAR(50),
       gajiPokok DECIMAL(15,2)
   );
   ```
3. Buat tabel `hrd` dengan struktur:
   ```sql
   CREATE TABLE hrd (
       no_hrd INT PRIMARY KEY,
       namaHrd VARCHAR(100),
       jenkel_hrd VARCHAR(20),
       tglLhr DATE,
       agamaHrd VARCHAR(20),
       statusHrd VARCHAR(20),
       tgl_msk DATE
   );
   ```

### Setup Aplikasi
1. Clone repository ini
2. Buka `Penggajian_1.sln` di Visual Studio
3. Update connection string di `Module1.vb`:
   ```vb
   Conn = New SqlConnection("data source=YOUR_SERVER; database=db_penggajian; integrated security=true;")
   ```
4. Restore NuGet packages
5. Build dan jalankan aplikasi

## 📱 Cara Penggunaan

1. **Login**: Pilih role (Karyawan/HRD) di menu utama
2. **Data Karyawan**: Tambah, edit, hapus data karyawan
3. **Data HRD**: Kelola informasi staff HRD
4. **Entry Gaji**: Input data penggajian karyawan
5. **Laporan**: Lihat berbagai laporan data

## 👥 Tim Pengembang

**Paralel D - Kelompok 4**
- Aplikasi Penggajian Karyawan

## 📄 Lisensi

Proyek ini dibuat untuk keperluan akademik.

## 🤝 Kontribusi

Silakan buat issue atau pull request untuk perbaikan dan pengembangan aplikasi.

## 📞 Support

Jika ada pertanyaan atau masalah, silakan buat issue di repository ini.