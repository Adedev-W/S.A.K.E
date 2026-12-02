namespace Sake.App;

/// <summary>Data karyawan yang diperlukan untuk audit bonus bulanan.</summary>
public sealed record Employee(string Name, string Position, int OvertimeHours);

/// <summary>Hasil perhitungan lengkap untuk satu karyawan.</summary>
public sealed record BonusResult(Employee Employee, decimal BaseAllowance, decimal OvertimeBonus,
    decimal TotalBonus, string LoyaltyCategory, string PerformanceMessage);

/// <summary>Mesin aturan bonus yang tidak bergantung pada console sehingga mudah dites.</summary>
public static class BonusCalculator
{
    public static BonusResult Calculate(Employee employee)
    {
        ArgumentNullException.ThrowIfNull(employee);
        if (employee.OvertimeHours < 0)
            throw new ArgumentOutOfRangeException(nameof(employee), "Jam lembur tidak boleh negatif.");

        var baseAllowance = GetBaseAllowance(employee.Position);
        var (rate, loyalty) = GetOvertimeRate(employee.OvertimeHours);
        var overtimeBonus = baseAllowance * rate;
        var total = baseAllowance + overtimeBonus;

        // IF sederhana sesuai soal hanya total di atas Rp600.000 yang prima.
        var message = total > 600_000m ? "Karyawan Kinerja Prima Bulan Ini!" : "Kinerja Stabil.";
        return new BonusResult(employee, baseAllowance, overtimeBonus, total, loyalty, message);
    }

    public static decimal GetBaseAllowance(string? position)
    {
        // Switch memetakan posisi struktural; posisi lain memakai tarif default.
        return position?.Trim().ToUpperInvariant() switch
        {
            "MANAJER" => 500_000m,
            "STAF SENIOR" => 350_000m,
            "STAF JUNIOR" => 200_000m,
            _ => 50_000m
        };
    }

    public static (decimal Rate, string Category) GetOvertimeRate(int hours)
    {
        // Ambang terbesar dicek dahulu agar aturan IF-ELSE-IF eksplisit.
        if (hours >= 40) return (0.25m, "Sangat Loyal");
        else if (hours >= 20) return (0.15m, "Cukup Loyal");
        else if (hours >= 1) return (0.05m, "Normal");
        else return (0m, "Nihil");
    }
}
