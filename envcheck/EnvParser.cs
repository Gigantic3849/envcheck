using envcheck.Enums;
using envcheck.Models;
using System.Text.RegularExpressions;

namespace envcheck
{

    internal class EnvParser
    {
        private static readonly Regex LinePattern = new(
            @"^\s*(?<key>[A-Za-z_][A-Za-z0-9_]*)\s*=\s*(?<value>.*)$",
            RegexOptions.Compiled);

        public static EnvFile ParseEnv(string[] file, string filePath)
        {
            var envFile = new EnvFile{ Name = Path.GetFileName(filePath) };
            foreach (var line in file)
            {
                string trimmed = line.Trim();
                if (trimmed.Length == 0) 
                { 
                    envFile.AddEntry(null, "", isBlank: true);
                    continue;
                }
                if (trimmed.StartsWith("#")) 
                {
                    envFile.AddEntry(null, trimmed, isComment: true);
                    continue;
                }

                var m = LinePattern.Match(line);
                if (!m.Success)
                {
                    string reason =
                        !trimmed.Contains('=') ? "missing '=' separator"
                      : trimmed.StartsWith('=') ? "missing key (left side empty)"
                      : "invalid key format";

                    envFile.AddEntry(null, trimmed);
                    envFile.AddFinding("", envFile.GetCount(), Severity.Warning, Category.Malformed, reason);
                    continue;
                }

                string rawValue = m.Groups["value"].Value.Trim();

                if (rawValue.Length == 0)
                {                   
                    envFile.AddEntry(null, trimmed);
                    envFile.AddFinding("", envFile.GetCount(), Severity.Warning, Category.Malformed, "missing value (KEY=)");
                    continue;
                }

                if (rawValue.Length >= 2 &&
                    (rawValue[0] == '"' || rawValue[0] == '\'') &&
                    rawValue[^1] == rawValue[0])
                {
                    rawValue = rawValue[1..^1];
                }

                envFile.AddEntry(m.Groups["key"].Value, rawValue);
            }

            return envFile;
        }
    }
}