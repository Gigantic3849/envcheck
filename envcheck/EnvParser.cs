using envcheck.Models;
using System.Text.RegularExpressions;

namespace envcheck
{

    internal class EnvParser
    {
        private static readonly Regex LinePattern = new(
            @"^\s*(?<key>[A-Za-z_][A-Za-z0-9_]*)\s*=\s*(?<value>.*)$",
            RegexOptions.Compiled);

        public static EnvFile ParseEnv(string[] file)
        {
            var envFile = new EnvFile();

            foreach (var line in file)
            {
                string trimmed = line.Trim();
                if (trimmed.Length == 0) continue;
                if (trimmed.StartsWith("#")) continue;

                var m = LinePattern.Match(line);
                if (!m.Success)
                {
                    string reason =
                        !trimmed.Contains('=') ? "missing '=' separator"
                      : trimmed.StartsWith('=') ? "missing key (left side empty)"
                      : "invalid key format";

                    envFile.AddWarning(reason);
                    envFile.AddEntry(null, trimmed);
                    continue;
                }

                string rawValue = m.Groups["value"].Value.Trim();

                if (rawValue.Length == 0)
                {
                    envFile.AddWarning("missing value (KEY=)");
                    envFile.AddEntry(null, trimmed);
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