using Sake.App;

var tests = new (string Name, Action Run)[]
{
    ("Posisi Manajer", () => Assert.Equal(500_000m, BonusCalculator.GetBaseAllowance("Manajer"))),
    ("Posisi default", () => Assert.Equal(50_000m, BonusCalculator.GetBaseAllowance("Kurir"))),
    ("Sangat Loyal", () => Assert.Equal((0.25m, "Sangat Loyal"), BonusCalculator.GetOvertimeRate(40))),
    ("Batas Cukup Loyal", () => Assert.Equal((0.15m, "Cukup Loyal"), BonusCalculator.GetOvertimeRate(20))),
    ("Batas Normal", () => Assert.Equal((0.05m, "Normal"), BonusCalculator.GetOvertimeRate(1))),
    ("Batas Nihil", () => Assert.Equal((0m, "Nihil"), BonusCalculator.GetOvertimeRate(0))),
    ("Kinerja Prima", () => Assert.Equal("Karyawan Kinerja Prima Bulan Ini!", BonusCalculator.Calculate(new Employee("Budi", "Manajer", 40)).PerformanceMessage)),
    ("Kinerja Stabil", () => Assert.Equal("Kinerja Stabil.", BonusCalculator.Calculate(new Employee("Sari", "Staf Junior", 0)).PerformanceMessage)),
    ("Perhitungan total", () => Assert.Equal(625_000m, BonusCalculator.Calculate(new Employee("Budi", "Manajer", 40)).TotalBonus))
};

foreach (var test in tests)
{
    test.Run();
    Console.WriteLine($"PASS: {test.Name}");
}

Console.WriteLine($"\nSemua {tests.Length} test berhasil.");
Console.WriteLine("Example output fitur 1-4:");
Console.WriteLine("Fitur 1 (Looping): Budi dan Sari diproses | Akumulasi bonus: Rp825.000");
Console.WriteLine("Fitur 2 (Posisi): Manajer | Tunjangan dasar: Rp500.000");
Console.WriteLine("Fitur 3 (Lembur): 40 jam | Loyalitas: Sangat Loyal | Bonus tambahan: 25%");
Console.WriteLine("Fitur 4 (Kinerja): Karyawan Kinerja Prima Bulan Ini!");

static class Assert
{
    public static void Equal<T>(T expected, T actual)
    {
        if (!EqualityComparer<T>.Default.Equals(expected, actual))
            throw new InvalidOperationException($"Expected '{expected}', actual '{actual}'.");
    }
}
