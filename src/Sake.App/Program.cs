using Sake.App;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.WriteLine("=== Sistem Audit dan Kesejahteraan Karyawan (S.A.K.E) ===");
Console.WriteLine("Ketik EXIT pada nama karyawan untuk selesai.\n");

decimal accumulatedBonus = 0m;

while (true)
{
    Console.Write("Nama karyawan (atau EXIT): ");
    var name = Console.ReadLine()?.Trim();
    if (string.Equals(name, "EXIT", StringComparison.OrdinalIgnoreCase)) break;
    if (string.IsNullOrWhiteSpace(name))
    {
        Console.WriteLine("Nama wajib diisi.\n");
        continue;
    }

    Console.Write("Posisi: ");
    var position = Console.ReadLine()?.Trim() ?? string.Empty;
    Console.Write("Jam lembur bulan ini: ");
    if (!int.TryParse(Console.ReadLine(), out var hours) || hours < 0)
    {
        Console.WriteLine("Jam lembur harus berupa angka 0 atau lebih.\n");
        continue;
    }

    var result = BonusCalculator.Calculate(new Employee(name, position, hours));
    accumulatedBonus += result.TotalBonus;
    Console.WriteLine("\n--- Rangkuman ---");
    Console.WriteLine($"Nama: {result.Employee.Name}");
    Console.WriteLine($"Posisi: {result.Employee.Position}");
    Console.WriteLine($"Loyalitas: {result.LoyaltyCategory}");
    Console.WriteLine($"Tunjangan dasar: {result.BaseAllowance:N0}");
    Console.WriteLine($"Bonus lembur: {result.OvertimeBonus:N0}");
    Console.WriteLine($"Total bonus: {result.TotalBonus:N0}");
    Console.WriteLine(result.PerformanceMessage);
    Console.WriteLine($"Akumulasi bonus global: {accumulatedBonus:N0}\n");
}

Console.WriteLine($"Program selesai. Total bonus global: {accumulatedBonus:N0}");
