using System;
using System.Collections.Generic;
using System.Linq;

namespace ScoreLibrary
{
    public record ScoreRecord(string Key, int Value);

    public class ScoreService
    {
        public const int PassThreshold = 60;

        public void ValidateRecord(ScoreRecord record)
        {
            if (record is null)
                throw new ArgumentNullException(nameof(record));
            if (string.IsNullOrWhiteSpace(record.Key))
                throw new ArgumentException("Ключ категории не может быть пустым.", nameof(record));
            if (record.Value < 0 || record.Value > 100)
                throw new ArgumentOutOfRangeException(nameof(record), "Баллы должны быть в диапазоне 0..100.");
        }

        public string EvaluateRecord(ScoreRecord record)
        {
            ValidateRecord(record);
            if (record.Value >= PassThreshold)
                return "Passed";
            return "Failed";
        }

        public (int Count, int Sum) Summarize(ScoreRecord[] records)
        {
            if (records is null)
                throw new ArgumentNullException(nameof(records));

            int count = 0, sum = 0;
            foreach (var r in records)
            {
                ValidateRecord(r);
                if (r.Value >= PassThreshold)
                {
                    count++;
                    sum += r.Value;
                }
            }
            return (count, sum);
        }

        public (string Key, int Sum)[] GroupSums(ScoreRecord[] records)
        {
            if (records is null)
                throw new ArgumentNullException(nameof(records));

            var order = new List<string>();
            var sums = new Dictionary<string, int>(StringComparer.Ordinal);

            foreach (var r in records)
            {
                ValidateRecord(r);
                if (!sums.ContainsKey(r.Key))
                {
                    sums[r.Key] = 0;
                    order.Add(r.Key);
                }
                sums[r.Key] += r.Value;
            }

            return order.Select(k => (k, sums[k])).ToArray();
        }

        public string? BestCategory(ScoreRecord[] records)
        {
            if (records is null)
                throw new ArgumentNullException(nameof(records));

            var groups = GroupSums(records);
            if (groups.Length == 0)
                return null;

            var best = groups[0];
            foreach (var g in groups.Skip(1))
            {
                if (g.Sum > best.Sum ||
                    (g.Sum == best.Sum && StringComparer.Ordinal.Compare(g.Key, best.Key) < 0))
                {
                    best = g;
                }
            }
            return best.Key;
        }
    }
}