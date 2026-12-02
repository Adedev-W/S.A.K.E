# S.A.K.E

Sistem Audit dan Kesejahteraan Karyawan berbasis console dengan C#/.NET 10.

## Menjalankan

```bash
dotnet run --project src/Sake.App/Sake.App.csproj
```

Masukkan nama, posisi, dan jam lembur. Ketik `EXIT` pada prompt nama untuk mengakhiri program.

## Test ringan

Project test sengaja berupa executable C# tanpa framework test eksternal agar startup dan compile CI tetap cepat:

```bash
dotnet run --project tests/Sake.Tests/Sake.Tests.csproj
```

Test mencetak example output untuk posisi Manajer, kategori Sangat Loyal, dan status Kinerja Prima.

## Aturan bonus

- Manajer: Rp500.000; Staf Senior: Rp350.000; Staf Junior: Rp200.000; posisi lain: Rp50.000.
- Lembur >=40 jam: 25%; >=20 jam: 15%; >=1 jam: 5%; 0 jam: 0%.
- Total bonus > Rp600.000: `Karyawan Kinerja Prima Bulan Ini!`; selain itu: `Kinerja Stabil.`.
