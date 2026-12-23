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
            int lineCount = 0;
            var envFile = new EnvFile();
            foreach (var line in file)
            {
                string trimmed = line.Trim();
                if (trimmed.Length == 0) continue;
                if (trimmed.StartsWith("#")) continue;

                var m = LinePattern.Match(line);

                if (!m.Success) {
                    envFile.AddEntry(trimmed, null);
                    int currentLine = envFile.GetCount();
                    envFile.AddWarning("Warning malformed line");
                    continue; }  

                string key = m.Groups["key"].Value;
                string value = m.Groups["value"].Value.Trim();

                envFile.AddEntry(key, value);
            }
            return envFile;
        }
    }
}
