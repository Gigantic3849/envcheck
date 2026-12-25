using envcheck.Enums;
using envcheck.Models;

namespace envcheck
{
    internal class Comparer
    {
        public static void Compare(EnvFile actual, EnvFile template)
        {

            var actualEntries = actual.Entries.Where(e => e.Key != null)
                .GroupBy(e => e.Key!).ToDictionary(g => g.Key, g => g.Last());

            var templateEntries = template.Entries.Where(e => e.Key != null)
                .GroupBy(e => e.Key!).ToDictionary(g => g.Key, g => g.Last());

            foreach (var (key, tEntry) in templateEntries)
            {
                if (!actualEntries.TryGetValue(key, out var aEntry))
                    actual.AddFinding(key, tEntry.LineNumber, Severity.Error, Category.Missing, "missing from file");

                else if (aEntry.Value != tEntry.Value)
                    actual.AddFinding(key, aEntry.LineNumber, Severity.Info, Category.Changed,
                                      $"{tEntry.Value} -> {aEntry.Value}");
            }

            foreach (var (key, aEntry) in actualEntries)
                if (!templateEntries.ContainsKey(key))
                    actual.AddFinding(key, aEntry.LineNumber, Severity.Warning, Category.Extra, "not in template");

        }
    }
}