using System;
using System.Linq;
using System.Xml.Linq;
using System.Text.Json;
using System.Collections.Generic;

public class FilterPeopleFromXmlSolver
{
    /// <summary>
    /// Verilen XML verisi içerisinden, yaşı 30'dan büyük, departmanı IT, maaşı 5000'den fazla ve işe giriş tarihi 2019'dan önce olan kişileri filtreler.
    /// JSON formatında isimler, toplam maaş, ortalama maaş, en yüksek maaş ve kişi sayısını döndürür.
    /// </summary>
    /// <param name="xmlData">XML formatında People verisi</param>
    /// <returns>Filtrelenmiş bilgileri JSON formatında string olarak döndürür</returns>
    public static string FilterPeopleFromXml(string xmlData)
    {
        if (string.IsNullOrWhiteSpace(xmlData))
            return JsonSerializer.Serialize(new
            {
                Names = new List<string>(),
                TotalSalary = 0,
                AverageSalary = 0,
                MaxSalary = 0,
                Count = 0
            });

        XDocument doc = XDocument.Parse(xmlData);

        var filtered = doc.Descendants("Person")
                          .Where(p =>
                          {
                              int age = int.Parse(p.Element("Age")?.Value ?? "0");
                              string department = p.Element("Department")?.Value ?? "";
                              decimal salary = decimal.Parse(p.Element("Salary")?.Value ?? "0");
                              DateTime hireDate = DateTime.Parse(p.Element("HireDate")?.Value ?? "1900-01-01");

                              return age > 30 && 
                                     department == "IT" && 
                                     salary > 5000 && 
                                     hireDate.Year < 2019;
                          })
                          .Select(p => new
                          {
                              Name = p.Element("Name")?.Value ?? "",
                              Salary = decimal.Parse(p.Element("Salary")?.Value ?? "0")
                          })
                          .ToList();

        var names = filtered.Select(f => f.Name).OrderBy(n => n).ToList();
        decimal totalSalary = filtered.Sum(f => f.Salary);
        decimal averageSalary = filtered.Count > 0 ? filtered.Average(f => f.Salary) : 0;
        decimal maxSalary = filtered.Count > 0 ? filtered.Max(f => f.Salary) : 0;
        int count = filtered.Count;

        var result = new
        {
            Names = names,
            TotalSalary = totalSalary,
            AverageSalary = averageSalary,
            MaxSalary = maxSalary,
            Count = count
        };

        return JsonSerializer.Serialize(result);
    }
}
