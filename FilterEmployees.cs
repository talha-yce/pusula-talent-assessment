using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

public class FilterEmployeesSolver
{
    /// <summary>
    /// Statik bir tuple listesi üzerinde filtreleme ve hesaplamalar yapar: Yaşı 25-40 arasında, departmanı IT veya Finance, maaşı 5000-9000 arası, işe giriş tarihi 2017 sonrası.
    /// Sonuç: İsimler sıralı, toplam maaş, ortalama, min, max ve çalışan sayısı JSON olarak döndürülür.
    /// </summary>
    /// <param name="employees">Tuple listesi</param>
    /// <returns>Filtrelenmiş verileri JSON olarak döndürür</returns>
    public static string FilterEmployees(IEnumerable<(string Name, int Age, string Department, decimal Salary, DateTime HireDate)> employees)
    {
        if (employees == null)
            return JsonSerializer.Serialize(new
            {
                Names = new List<string>(),
                TotalSalary = 0,
                AverageSalary = 0,
                MinSalary = 0,
                MaxSalary = 0,
                Count = 0
            });

        var filtered = employees
            .Where(e =>
                e.Age >= 25 && e.Age <= 40 &&
                (e.Department == "IT" || e.Department == "Finance") &&
                e.Salary >= 5000 && e.Salary <= 9000 &&
                e.HireDate.Year > 2017
            )
            .ToList();

        var names = filtered
            .OrderByDescending(e => e.Name.Length)
            .ThenBy(e => e.Name)
            .Select(e => e.Name)
            .ToList();

        decimal totalSalary = filtered.Sum(e => e.Salary);
        decimal averageSalary = filtered.Count > 0 ? Math.Round(filtered.Average(e => e.Salary), 2) : 0;
        decimal minSalary = filtered.Count > 0 ? filtered.Min(e => e.Salary) : 0;
        decimal maxSalary = filtered.Count > 0 ? filtered.Max(e => e.Salary) : 0;
        int count = filtered.Count;

        var result = new
        {
            Names = names,
            TotalSalary = totalSalary,
            AverageSalary = averageSalary,
            MinSalary = minSalary,
            MaxSalary = maxSalary,
            Count = count
        };

        return JsonSerializer.Serialize(result);
    }
}
