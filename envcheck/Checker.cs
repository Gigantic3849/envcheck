using envcheck.Enums;
using envcheck.Models;
using System.Text.RegularExpressions;

namespace envcheck
{

    internal class Checker
    {
        private static readonly Regex SecretKeyPattern = new(
            @"(PASSWORD|SECRET|TOKEN|API_?KEY|CREDENTIAL|PRIVATE)",
            RegexOptions.IgnoreCase | RegexOptions.Compiled);

        private static readonly Regex LiveSecretPattern = new(
            @"^(sk_live_|sk-[A-Za-z0-9]{16,}|ghp_[A-Za-z0-9]{20,}|AKIA[0-9A-Z]{16})",
            RegexOptions.Compiled);

        private static readonly string[] Placeholders =
            { "changeme", "xxx", "todo", "your_", "<", "replace_me", "sk_test_" };

        public static void Check(EnvFile file)
        {
            var validEntries = file.Entries
                .Where(e => !e.IsComment && !e.IsBlank && !e.IsMalformed)
                .ToList();

            if (validEntries.Count == 0)
            {
                file.AddFinding("", 0, Severity.Error, Category.Empty, "file has no valid entries");
                return;
            }

            foreach (var group in validEntries
                         .GroupBy(e => e.Key!, StringComparer.Ordinal)
                         .Where(g => g.Count() > 1))
            {
                var lines = string.Join(", ", group.Select(e => e.LineNumber));
                file.AddFinding(
                    group.Key!,
                    group.First().LineNumber,
                    Severity.Warning,
                    Category.Duplicate,
                    $"key appears {group.Count()} times (lines {lines}); last value wins");
            }

            foreach (var entry in validEntries)
            {
                string key = entry.Key!;
                string value = entry.Value;

                if (value.Length == 0)
                {
                    file.AddFinding(key, entry.LineNumber, Severity.Error, Category.Empty, "empty value");
                    continue;
                }

                if (LiveSecretPattern.IsMatch(value))
                {
                    file.AddFinding(key, entry.LineNumber, Severity.Error, Category.Sensitive,
                                    "value looks like a live secret");
                }
                else if (SecretKeyPattern.IsMatch(key) && IsPlaceholder(value))
                {
                    file.AddFinding(key, entry.LineNumber, Severity.Warning, Category.Sensitive,
                                    "secret key has a placeholder value");
                }
            }
        }

        private static bool IsPlaceholder(string value) =>
            Placeholders.Any(p => value.StartsWith(p, StringComparison.OrdinalIgnoreCase));
    }
}