using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

public class LongestVowelSubsequenceSolver
{
    /// <summary>
    /// Verilen kelime listesinde her kelimenin ardışık sesli harflerinden oluşan en uzun alt diziyi bulur.
    /// JSON formatında kelime ile birlikte alt diziyi ve uzunluğunu döndürür.
    /// </summary>
    /// <param name="words">Kelime listesi</param>
    /// <returns>JSON string formatında her kelime için en uzun sesli harf alt dizisi ve uzunluğu</returns>
    public static string LongestVowelSubsequenceAsJson(List<string> words)
    {
        if (words == null || words.Count == 0)
            return JsonSerializer.Serialize(new List<object>());

        HashSet<char> vowels = new HashSet<char> { 'a', 'e', 'i', 'o', 'u' };
        var result = new List<object>();

        foreach (var word in words)
        {
            string currentSeq = "";
            string longestSeq = "";

            foreach (char c in word)
            {
                if (vowels.Contains(char.ToLower(c)))
                {
                    currentSeq += c;
                    if (currentSeq.Length > longestSeq.Length)
                        longestSeq = currentSeq;
                }
                else
                {
                    currentSeq = "";
                }
            }

            result.Add(new
            {
                word = word,
                sequence = longestSeq,
                length = longestSeq.Length
            });
        }

        return JsonSerializer.Serialize(result);
    }
}
