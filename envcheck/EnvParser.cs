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
                lineCount++;
                string trimmed = line.Trim();
                if (trimmed.Length == 0) continue;
                if (trimmed.StartsWith("#")) continue;

                var m = LinePattern.Match(line);

                if (!m.Success) { continue; }  // malformed -> warning 

                string key = m.Groups["key"].Value;
                string value = m.Groups["value"].Value.Trim();

                envFile.AddEntry(key, value, lineCount);
            }
            return envFile;
        }
    }
}
