using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

public class MaxIncreasingSubArraySolver
{
    /// <summary>
    /// Verilen sayı listesinde ardışık artan alt dizilerden toplamı en yüksek olanı bulur ve JSON formatında string olarak döndürür.
    /// </summary>
    /// <param name="numbers">Tamsayı listesi</param>
    /// <returns>En büyük toplamlı artan alt diziyi JSON formatında string olarak döndürür.</returns>
    public static string MaxIncreasingSubArrayAsJson(List<int> numbers)
    {
        if (numbers == null || numbers.Count == 0)
            return JsonSerializer.Serialize(new List<int>());

        List<int> bestSubarray = new List<int>();
        List<int> currentSubarray = new List<int>();

        bestSubarray.Add(numbers[0]);
        currentSubarray.Add(numbers[0]);

        for (int i = 1; i < numbers.Count; i++)
        {
            if (numbers[i] > numbers[i - 1])
            {
                currentSubarray.Add(numbers[i]);
            }
            else
            {
                if (currentSubarray.Sum() > bestSubarray.Sum())
                {
                    bestSubarray = new List<int>(currentSubarray);
                }
                currentSubarray.Clear();
                currentSubarray.Add(numbers[i]);
            }
        }

        if (currentSubarray.Sum() > bestSubarray.Sum())
        {
            bestSubarray = currentSubarray;
        }

        return JsonSerializer.Serialize(bestSubarray);
    }
}
